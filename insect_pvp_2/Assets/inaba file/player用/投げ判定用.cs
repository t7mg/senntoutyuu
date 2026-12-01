using System.Collections;
using UnityEngine;

public class PlayerThrow_1P : MonoBehaviour
{
    private Player1PController_kuwagata player1PController_kuwagata;
    private Rigidbody2D rbody;
    private Collider2D[] myColliders;

    [Header("投げ判定（OverlapBox）の設定")]
    [SerializeField] private Vector2 throwCircleOffset = new Vector2(0.8f, 0.0f);
    [SerializeField] private float throwCircleRadius = 1.0f;
    [SerializeField] private LayerMask enemyLayer;                        // 2P（敵）のレイヤーを指定

    [Header("持ち上げ・投げの性能設定")]
    public float throwDamage = 10f;          // 投げダメージ
    public float grabHoldTime = 2.0f;        // 持ち上げて移動できる時間（秒）
    public float throwWhiffRecovery = 0.5f;  // 投げ空振り時の硬直時間（秒）
    public Vector2 holdOffset = new Vector2(0.0f, 1.2f); // 持ち上げ中に2Pを固定する位置

    [Header("投げ飛ばし設定")]
    public float throwKnockbackForceX = 12f;   // 投げ飛ばす横の強さ
    public float throwKnockbackForceY = 6f;    // 投げ飛ばす縦（上）の強さ
    public float throwLandStunDuration = 0.8f; // 投げられた2Pの着地後の硬直時間（秒）

    [Header("壁衝突時の追加効果")]
    public float wallHitDamage = 15f;       // 壁にぶつかった時の追加ダメージ
    public float wallHitStunBonus = 1.5f;   // 壁にぶつかった時のスタン延長時間

    [Header("掴み中の速度設定")]
    [SerializeField] private float grabSlowAmount = 2.5f;

    [Header("投げ無敵時間")]
    [SerializeField] private float throwInvincibleTime = 2.0f;
    public float ignoreCollisionTime = 0.5f; // 投げた後の衝突無効時間



    // 投げ無敵中かどうか
    private bool isThrowInvincible = false;

    private float originalPlayerSpeed;

    // 現在掴んでいる対象とコライダーの保持
    private bool isGrabbing = false;
    private Player2PController_kuwagata currentTargetP2 = null;
    private Collider2D[] currentP2Colliders = null;
    private float targetOriginalGravity = 1f;

    private void Awake()
    {
        player1PController_kuwagata = GetComponent<Player1PController_kuwagata>();
        rbody = GetComponent<Rigidbody2D>();
        myColliders = GetComponentsInChildren<Collider2D>(); 
    }

    // TapOrHoldExampleからこのメソッドを呼び出す
    public void OnThrowInputHeld()
    {
        // 投げ無敵中なら投げられない
        if (isThrowInvincible) return;

        if (player1PController_kuwagata.isStopped || !player1PController_kuwagata.onGround || isGrabbing) return;

        StartCoroutine(ThrowRoutine());
    }

    // 投げ無敵時間を開始する
    private IEnumerator ThrowInvincibleRoutine()
    {
        isThrowInvincible = true;

        yield return new WaitForSeconds(throwInvincibleTime);

        isThrowInvincible = false;
    }

    private IEnumerator ThrowRoutine()
    {

        // 1. 掴み判定を出す瞬間だけ足を止める
        player1PController_kuwagata.isStopped = true;
        rbody.linearVelocity = Vector2.zero;

        // 2. 現在の向きを取得
        float dirX = -Mathf.Sign(transform.localScale.x);

        // 3. 投げ判定の実行
        Vector2 circleCenter = (Vector2)transform.position +
     new Vector2(throwCircleOffset.x * dirX, throwCircleOffset.y);

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            circleCenter,
            throwCircleRadius,
            enemyLayer
        );

        Player2PController_kuwagata targetP2 = null;

        foreach (var hit in hits)
        {
            if (hit.gameObject == this.gameObject) continue;

            var p2 = hit.GetComponentInParent<Player2PController_kuwagata>();
            if (p2 != null && !p2.isStopped)
            {
                targetP2 = p2;
                break;
            }
        }

        // 4. 判定結果による分岐
        if (targetP2 != null)
        {
            // --- 掴み成立 ---
            Debug.Log("掴み成立");
            isGrabbing = true;
            currentTargetP2 = targetP2;
            // 掴む前の速度を保存
            originalPlayerSpeed = player1PController_kuwagata.speed;

            // 速度低下量をPlayerControllerに渡す
            player1PController_kuwagata.grabSlowAmount = grabSlowAmount;

            // 掴み中の速度低下を有効にする
            player1PController_kuwagata.isGrabSlowed = true;

            // 移動速度を更新
            player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);

            // 1Pが動けるように硬直を解除する
            player1PController_kuwagata.isStopped = false;
            // 相手を操作不能にし、物理速度と重力を一時停止する
            targetP2.isStopped = true;
            Rigidbody2D p2Rbody = targetP2.GetComponent<Rigidbody2D>();
            if (p2Rbody != null)
            {
                p2Rbody.linearVelocity = Vector2.zero;
                targetOriginalGravity = p2Rbody.gravityScale;
                p2Rbody.gravityScale = 0f;
            }

            // 1Pと2Pのコライダー同士の衝突を一時的に無効化
            currentP2Colliders = targetP2.GetComponentsInChildren<Collider2D>();
            SetIgnoreCollision(currentP2Colliders, true);

            // 指定時間だけ持ち上げながら移動できるループ
            float timer = 0f;
            while (timer < grabHoldTime)
            {
                if (player1PController_kuwagata.isStopped || targetP2 == null)
                {
                    ReleaseGrabbedTarget();
                    yield break;
                }

                float currentDirX = -Mathf.Sign(transform.localScale.x);
                targetP2.transform.position = (Vector2)transform.position + new Vector2(holdOffset.x * currentDirX, holdOffset.y);

                timer += Time.deltaTime;
                yield return null;
            }

            float throwDirX = -Mathf.Sign(transform.localScale.x);

            // 2Pの重力を元に戻す
            if (p2Rbody != null)
            {
                p2Rbody.gravityScale = targetOriginalGravity;
            }

            // ダメージを与える
            Debug.Log("うわあああああ");

            // 掴み中の速度低下を解除
            player1PController_kuwagata.isGrabSlowed = false;

            // 移動速度を元に戻す
            player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);

            // 投げた直後に接触判定で事故らないよう、1Pに少し無敵を付与
            player1PController_kuwagata.isInvincible = true;

            // 1Pは一足先に掴み状態を解除して自由に動けるようにする
            isGrabbing = false;
            currentTargetP2 = null;

            // 2Pの吹き飛ばし＆着地スタン処理もこのスクリプト内で完結させる
            StartCoroutine(LaunchAndRecoverTargetRoutine(targetP2, p2Rbody, currentP2Colliders, throwDirX));
            currentP2Colliders = null;

            yield return new WaitForSeconds(1f);
            player1PController_kuwagata.isInvincible = false;
        }
        else
        {
            // --- 投げ空振り ---
            Debug.Log("投げ空振り");
            yield return new WaitForSeconds(throwWhiffRecovery);
            player1PController_kuwagata.isStopped = false;
        }
    }


    // 2Pを吹き飛ばして着地後に復帰させる処理
    private IEnumerator LaunchAndRecoverTargetRoutine(


        Player2PController_kuwagata targetP2,
        Rigidbody2D p2Rbody,
        Collider2D[] p2Colliders,
        float dirX)
    {


        if (targetP2 == null) yield break;

        if (p2Rbody == null)
        {
            SetIgnoreCollision(p2Colliders, false);
            targetP2.transform.rotation = Quaternion.identity;
            targetP2.isStopped = false;
            yield break;
        }

        Debug.Log("2回目の投げ処理開始");
        Debug.Log("Rigidbody Simulated：" + p2Rbody.simulated);
        Debug.Log("Rigidbody Velocity：" + p2Rbody.linearVelocity);
        Debug.Log("2P isStopped：" + targetP2.isStopped);

        // 既存の速度をリセット
        // Rigidbody2Dの速度をリセット
        targetP2.isThrown = true;
        // 吹き飛ばし
        p2Rbody.linearVelocity = Vector2.zero;

        Vector2 force = new Vector2(
            dirX * throwKnockbackForceX,
            throwKnockbackForceY
        );

        p2Rbody.AddForce(force, ForceMode2D.Impulse);

        targetP2.transform.rotation = Quaternion.Euler(0, 0, -45f);

        yield return new WaitForSeconds(ignoreCollisionTime);

        SetIgnoreCollision(p2Colliders, false);


        // 壁衝突判定用
        bool hitWall = false;
        ContactPoint2D[] wallContacts = new ContactPoint2D[16];

        float landingTimer = 0f;
        float maxLandingTime = 5f;

        // 着地するまで監視
        while (targetP2 != null && landingTimer < maxLandingTime)
        {
            if (p2Rbody == null) break;

            // 壁との衝突判定
            if (!hitWall)
            {
                int contactCount = p2Rbody.GetContacts(wallContacts);

                for (int i = 0; i < contactCount; i++)
                {
                    Collider2D colA = wallContacts[i].collider;
                    Collider2D colB = wallContacts[i].otherCollider;

                    bool isWall =
                        (colA != null && colA.CompareTag("Wall")) ||
                        (colB != null && colB.CompareTag("Wall"));

                    if (isWall)
                    {
                        hitWall = true;

                        // 追加ダメージ
                        Debug.Log("ころさないで");

                        /* Debug.Log(
                             $"2P：壁に衝突！追加ダメージ {wallHitDamage} / 残りHP {targetP2.HP_2P}"
                         );*/

                        break;
                    }
                }
            }

            Bounds bounds = new Bounds(
                targetP2.transform.position,
                Vector3.zero
            );

            bool hasCollider = false;

            if (p2Colliders != null)
            {
                foreach (Collider2D col in p2Colliders)
                {
                    if (col == null || !col.enabled) continue;

                    if (!hasCollider)
                    {
                        bounds = col.bounds;
                        hasCollider = true;
                    }
                    else
                    {
                        bounds.Encapsulate(col.bounds);
                    }
                }
            }

            if (!hasCollider)
            {
                bounds = new Bounds(
                    targetP2.transform.position,
                    Vector3.one * 0.5f
                );
            }

            float checkWidth = Mathf.Max(bounds.size.x * 0.8f, 0.2f);

            Vector2 checkSize = new Vector2(checkWidth, 0.12f);

            Vector2 checkPosition = new Vector2(
                bounds.center.x,
                bounds.min.y - 0.04f
            );

            bool hitGround = Physics2D.OverlapBox(
                checkPosition,
                checkSize,
                0f,
                player1PController_kuwagata.groundLayer
            );

            if (hitGround && p2Rbody.linearVelocity.y <= 0.1f)
            {
                break;
            }

            landingTimer += Time.deltaTime;
            yield return null;
        }

        if (targetP2 == null) yield break;

        // 着地後に横滑りを停止
        p2Rbody.linearVelocity = new Vector2(
            0f,
            p2Rbody.linearVelocity.y
        );

        // 壁にぶつかっていたらスタン時間を延長
        float finalStunTime = throwLandStunDuration;

        if (hitWall)
        {
            finalStunTime += wallHitStunBonus;
            Debug.Log($"2P：壁衝突によるスタン延長！合計 {finalStunTime} 秒");
        }

        yield return new WaitForSeconds(finalStunTime);

        // 操作不能解除
        if (targetP2 != null)
        {
            targetP2.transform.rotation = Quaternion.identity;

            // Rigidbody2Dの状態を復帰
            p2Rbody.simulated = true;
            p2Rbody.gravityScale = targetOriginalGravity;

            // 操作可能に戻す
            targetP2.isThrown = false;
            targetP2.isStopped = false;

            // 投げ無敵時間を開始
            StartCoroutine(ThrowInvincibleRoutine());
        }
    }



    private void ReleaseGrabbedTarget()
    {
        if (currentTargetP2 != null)
        {
            Rigidbody2D p2Rbody = currentTargetP2.GetComponent<Rigidbody2D>();
            if (p2Rbody != null) p2Rbody.gravityScale = targetOriginalGravity;
            currentTargetP2.isStopped = false;
        }
        if (currentP2Colliders != null)
        {
            SetIgnoreCollision(currentP2Colliders, false);
        }
        isGrabbing = false;
        currentTargetP2 = null;
        currentP2Colliders = null;

        // 掴み中の速度低下を解除
        player1PController_kuwagata.isGrabSlowed = false;

        // 移動速度を元に戻す
        player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);
    }

    private void OnDisable()
    {
        if (isGrabbing)
        {
            ReleaseGrabbedTarget();
        }
    }

    private void SetIgnoreCollision(Collider2D[] targetColliders, bool ignore)
    {
        if (myColliders == null || targetColliders == null) return;

        foreach (var myCol in myColliders)
        {
            foreach (var targetCol in targetColliders)
            {
                if (myCol != null && targetCol != null)
                {
                    Physics2D.IgnoreCollision(myCol, targetCol, ignore);
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        float dirX = Application.isPlaying
            ? -Mathf.Sign(transform.localScale.x)
            : 1f;

        Vector2 circleCenter = (Vector2)transform.position +
            new Vector2(
                throwCircleOffset.x * dirX,
                throwCircleOffset.y
            );

        Gizmos.DrawWireSphere(circleCenter, throwCircleRadius);
    }

}
