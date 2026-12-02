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

    //ダメージ処理
    [SerializeField] private attack_2P targetAttack2P_kuwagata;
    [SerializeField] private attack_2P targetAttack2P_kabuto;
    [SerializeField] private attack_2P targetAttack2P_kama;
    [SerializeField] private attack_2P targetAttack2P_batta;
    [SerializeField] private attack_2P targetAttack2P_hati;
    [SerializeField] private attack_2P targetAttack2P_kumo;

    // 投げ無敵中かどうか
    private bool isThrowInvincible = false;

    private float originalPlayerSpeed;

    // 現在掴んでいる対象とコライダーの保持
    private bool isGrabbing = false;
    private Player2PController_kuwagata currentTargetP2 = null;
    private Collider2D[] currentP2Colliders = null;
    private float targetOriginalGravity = 1f;
    private Player2PController currentTargetP2_kabuto = null;
    private Collider2D[] currentP2Colliders_kabuto = null;
    private float targetOriginalGravity_kabuto = 1f;
    private Player2PController_kamakiri currentTargetP2_kama = null;
    private Collider2D[] currentP2Colliders_kama = null;
    private float targetOriginalGravity_kama = 1f;
    private Player2PController_batta currentTargetP2_batta = null;
    private Collider2D[] currentP2Colliders_batta = null;
    private float targetOriginalGravity_batta = 1f;
    private Player2PController_hati currentTargetP2_hati = null;
    private Collider2D[] currentP2Colliders_hati = null;
    private float targetOriginalGravity_hati = 1f;
    private Player2PController_kumo currentTargetP2_kumo = null;
    private Collider2D[] currentP2Colliders_kumo = null;
    private float targetOriginalGravity_kumo = 1f;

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

        //-----くわがた-----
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
            if (targetAttack2P_kuwagata != null)
            {
                targetAttack2P_kuwagata.ToDamage_2P(throwDamage);
            }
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


        //-----かぶとむし-----
        Player2PController targetP2_kabuto = null;

        {
            foreach (var hit in hits)
            {
                if (hit.gameObject == this.gameObject) continue;

                var p2 = hit.GetComponentInParent<Player2PController>();
                if (p2 != null && !p2.isStopped)
                {
                    targetP2_kabuto = p2;
                    break;
                }
            }

            // 4. 判定結果による分岐
            if (targetP2_kabuto != null)
            {
                // --- 掴み成立 ---
                Debug.Log("掴み成立");
                isGrabbing = true;
                currentTargetP2_kabuto = targetP2_kabuto;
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
                targetP2_kabuto.isStopped = true;
                Rigidbody2D p2Rbody = targetP2_kabuto.GetComponent<Rigidbody2D>();
                if (p2Rbody != null)
                {
                    p2Rbody.linearVelocity = Vector2.zero;
                    targetOriginalGravity_kabuto = p2Rbody.gravityScale;
                    p2Rbody.gravityScale = 0f;
                }

                // 1Pと2Pのコライダー同士の衝突を一時的に無効化
                currentP2Colliders_kabuto = targetP2_kabuto.GetComponentsInChildren<Collider2D>();
                SetIgnoreCollision(currentP2Colliders_kabuto, true);

                // 指定時間だけ持ち上げながら移動できるループ
                float timer = 0f;
                while (timer < grabHoldTime)
                {
                    if (player1PController_kuwagata.isStopped || targetP2_kabuto == null)
                    {
                        ReleaseGrabbedTarget();
                        yield break;
                    }

                    float currentDirX = -Mathf.Sign(transform.localScale.x);
                    targetP2_kabuto.transform.position = (Vector2)transform.position + new Vector2(holdOffset.x * currentDirX, holdOffset.y);

                    timer += Time.deltaTime;
                    yield return null;
                }

                float throwDirX = -Mathf.Sign(transform.localScale.x);

                // 2Pの重力を元に戻す
                if (p2Rbody != null)
                {
                    p2Rbody.gravityScale = targetOriginalGravity_kabuto;
                }

                // ダメージを与える
                if (targetAttack2P_kabuto != null)
                {
                    targetAttack2P_kabuto.ToDamage_2P(throwDamage);
                }
                Debug.Log("うわあああああ");

                // 掴み中の速度低下を解除
                player1PController_kuwagata.isGrabSlowed = false;

                // 移動速度を元に戻す
                player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);

                // 投げた直後に接触判定で事故らないよう、1Pに少し無敵を付与
                player1PController_kuwagata.isInvincible = true;

                // 1Pは一足先に掴み状態を解除して自由に動けるようにする
                isGrabbing = false;
                currentTargetP2_kabuto = null;

                // 2Pの吹き飛ばし＆着地スタン処理もこのスクリプト内で完結させる
                StartCoroutine(LaunchAndRecoverTargetRoutine(targetP2_kabuto, p2Rbody, currentP2Colliders_kabuto, throwDirX));
                currentP2Colliders_kabuto = null;

                yield return new WaitForSeconds(1f);
                player1PController_kuwagata.isInvincible = false;
            }

            //-----かまきり-----
            Player2PController_kamakiri targetP2_kama = null;

            {
                foreach (var hit in hits)
                {
                    if (hit.gameObject == this.gameObject) continue;

                    var p2 = hit.GetComponentInParent<Player2PController_kamakiri>();
                    if (p2 != null && !p2.isStopped)
                    {
                        targetP2_kama = p2;
                        break;
                    }
                }

                // 4. 判定結果による分岐
                if (targetP2_kama != null)
                {
                    // --- 掴み成立 ---
                    Debug.Log("掴み成立");
                    isGrabbing = true;
                    currentTargetP2_kama = targetP2_kama;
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
                    targetP2_kama.isStopped = true;
                    Rigidbody2D p2Rbody = targetP2_kama.GetComponent<Rigidbody2D>();
                    if (p2Rbody != null)
                    {
                        p2Rbody.linearVelocity = Vector2.zero;
                        targetOriginalGravity_kama = p2Rbody.gravityScale;
                        p2Rbody.gravityScale = 0f;
                    }

                    // 1Pと2Pのコライダー同士の衝突を一時的に無効化
                    currentP2Colliders_kama = targetP2_kama.GetComponentsInChildren<Collider2D>();
                    SetIgnoreCollision(currentP2Colliders_kama, true);

                    // 指定時間だけ持ち上げながら移動できるループ
                    float timer = 0f;
                    while (timer < grabHoldTime)
                    {
                        if (player1PController_kuwagata.isStopped || targetP2_kama == null)
                        {
                            ReleaseGrabbedTarget();
                            yield break;
                        }

                        float currentDirX = -Mathf.Sign(transform.localScale.x);
                        targetP2_kama.transform.position = (Vector2)transform.position + new Vector2(holdOffset.x * currentDirX, holdOffset.y);

                        timer += Time.deltaTime;
                        yield return null;
                    }

                    float throwDirX = -Mathf.Sign(transform.localScale.x);

                    // 2Pの重力を元に戻す
                    if (p2Rbody != null)
                    {
                        p2Rbody.gravityScale = targetOriginalGravity_kama;
                    }

                    // ダメージを与える
                    Debug.Log("うわあああああ");
                    if (targetAttack2P_kama != null)
                    {
                        targetAttack2P_kama.ToDamage_2P(throwDamage);
                    }
                    // 掴み中の速度低下を解除
                    player1PController_kuwagata.isGrabSlowed = false;

                    // 移動速度を元に戻す
                    player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);

                    // 投げた直後に接触判定で事故らないよう、1Pに少し無敵を付与
                    player1PController_kuwagata.isInvincible = true;

                    // 1Pは一足先に掴み状態を解除して自由に動けるようにする
                    isGrabbing = false;
                    currentTargetP2_kama = null;

                    // 2Pの吹き飛ばし＆着地スタン処理もこのスクリプト内で完結させる
                    StartCoroutine(LaunchAndRecoverTargetRoutine(targetP2_kama, p2Rbody, currentP2Colliders_kama, throwDirX));
                    currentP2Colliders_kama = null;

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

            //-----ばった-----
            Player2PController_batta targetP2_batta = null;

            {
                foreach (var hit in hits)
                {
                    if (hit.gameObject == this.gameObject) continue;

                    var p2 = hit.GetComponentInParent<Player2PController_batta>();
                    if (p2 != null && !p2.isStopped)
                    {
                        targetP2_batta = p2;
                        break;
                    }
                }

                // 4. 判定結果による分岐
                if (targetP2_batta != null)
                {
                    // --- 掴み成立 ---
                    Debug.Log("掴み成立");
                    isGrabbing = true;
                    currentTargetP2_batta = targetP2_batta;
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
                    targetP2_batta.isStopped = true;
                    Rigidbody2D p2Rbody = targetP2_batta.GetComponent<Rigidbody2D>();
                    if (p2Rbody != null)
                    {
                        p2Rbody.linearVelocity = Vector2.zero;
                        targetOriginalGravity_batta = p2Rbody.gravityScale;
                        p2Rbody.gravityScale = 0f;
                    }

                    // 1Pと2Pのコライダー同士の衝突を一時的に無効化
                    currentP2Colliders_batta = targetP2_batta.GetComponentsInChildren<Collider2D>();
                    SetIgnoreCollision(currentP2Colliders_batta, true);

                    // 指定時間だけ持ち上げながら移動できるループ
                    float timer = 0f;
                    while (timer < grabHoldTime)
                    {
                        if (player1PController_kuwagata.isStopped || targetP2_batta == null)
                        {
                            ReleaseGrabbedTarget();
                            yield break;
                        }

                        float currentDirX = -Mathf.Sign(transform.localScale.x);
                        targetP2_batta.transform.position = (Vector2)transform.position + new Vector2(holdOffset.x * currentDirX, holdOffset.y);

                        timer += Time.deltaTime;
                        yield return null;
                    }

                    float throwDirX = -Mathf.Sign(transform.localScale.x);

                    // 2Pの重力を元に戻す
                    if (p2Rbody != null)
                    {
                        p2Rbody.gravityScale = targetOriginalGravity_batta;
                    }

                    // ダメージを与える
                    Debug.Log("うわあああああ");
                    if (targetAttack2P_batta != null)
                    {
                        targetAttack2P_batta.ToDamage_2P(throwDamage);
                    }
                    // 掴み中の速度低下を解除
                    player1PController_kuwagata.isGrabSlowed = false;

                    // 移動速度を元に戻す
                    player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);

                    // 投げた直後に接触判定で事故らないよう、1Pに少し無敵を付与
                    player1PController_kuwagata.isInvincible = true;

                    // 1Pは一足先に掴み状態を解除して自由に動けるようにする
                    isGrabbing = false;
                    currentTargetP2_batta = null;

                    // 2Pの吹き飛ばし＆着地スタン処理もこのスクリプト内で完結させる
                    StartCoroutine(LaunchAndRecoverTargetRoutine(targetP2_batta, p2Rbody, currentP2Colliders_batta, throwDirX));
                    currentP2Colliders_batta = null;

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

            //-----はち-----
            Player2PController_hati targetP2_hati = null;

            {
                foreach (var hit in hits)
                {
                    if (hit.gameObject == this.gameObject) continue;

                    var p2 = hit.GetComponentInParent<Player2PController_hati>();
                    if (p2 != null && !p2.isStopped)
                    {
                        targetP2_hati = p2;
                        break;
                    }
                }

                // 4. 判定結果による分岐
                if (targetP2_hati != null)
                {
                    // --- 掴み成立 ---
                    Debug.Log("掴み成立");
                    isGrabbing = true;
                    currentTargetP2_hati = targetP2_hati;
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
                    targetP2_hati.isStopped = true;
                    Rigidbody2D p2Rbody = targetP2_hati.GetComponent<Rigidbody2D>();
                    if (p2Rbody != null)
                    {
                        p2Rbody.linearVelocity = Vector2.zero;
                        targetOriginalGravity_hati = p2Rbody.gravityScale;
                        p2Rbody.gravityScale = 0f;
                    }

                    // 1Pと2Pのコライダー同士の衝突を一時的に無効化
                    currentP2Colliders_hati = targetP2_hati.GetComponentsInChildren<Collider2D>();
                    SetIgnoreCollision(currentP2Colliders_hati, true);

                    // 指定時間だけ持ち上げながら移動できるループ
                    float timer = 0f;
                    while (timer < grabHoldTime)
                    {
                        if (player1PController_kuwagata.isStopped || targetP2_hati == null)
                        {
                            ReleaseGrabbedTarget();
                            yield break;
                        }

                        float currentDirX = -Mathf.Sign(transform.localScale.x);
                        targetP2_hati.transform.position = (Vector2)transform.position + new Vector2(holdOffset.x * currentDirX, holdOffset.y);

                        timer += Time.deltaTime;
                        yield return null;
                    }

                    float throwDirX = -Mathf.Sign(transform.localScale.x);

                    // 2Pの重力を元に戻す
                    if (p2Rbody != null)
                    {
                        p2Rbody.gravityScale = targetOriginalGravity_hati;
                    }

                    // ダメージを与える
                    Debug.Log("うわあああああ");
                    if (targetAttack2P_hati != null)
                    {
                        targetAttack2P_hati.ToDamage_2P(throwDamage);
                    }
                    // 掴み中の速度低下を解除
                    player1PController_kuwagata.isGrabSlowed = false;

                    // 移動速度を元に戻す
                    player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);

                    // 投げた直後に接触判定で事故らないよう、1Pに少し無敵を付与
                    player1PController_kuwagata.isInvincible = true;

                    // 1Pは一足先に掴み状態を解除して自由に動けるようにする
                    isGrabbing = false;
                    currentTargetP2_hati = null;

                    // 2Pの吹き飛ばし＆着地スタン処理もこのスクリプト内で完結させる
                    StartCoroutine(LaunchAndRecoverTargetRoutine(targetP2_hati, p2Rbody, currentP2Colliders_hati, throwDirX));
                    currentP2Colliders_hati = null;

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

            //-----くも-----
            Player2PController_kumo targetP2_kumo = null;

            {
                foreach (var hit in hits)
                {
                    if (hit.gameObject == this.gameObject) continue;

                    var p2 = hit.GetComponentInParent<Player2PController_kumo>();
                    if (p2 != null && !p2.isStopped)
                    {
                        targetP2_kumo = p2;
                        break;
                    }
                }

                // 4. 判定結果による分岐
                if (targetP2_kumo != null)
                {
                    // --- 掴み成立 ---
                    Debug.Log("掴み成立");
                    isGrabbing = true;
                    currentTargetP2_kumo = targetP2_kumo;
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
                    targetP2_kumo.isStopped = true;
                    Rigidbody2D p2Rbody = targetP2_kumo.GetComponent<Rigidbody2D>();
                    if (p2Rbody != null)
                    {
                        p2Rbody.linearVelocity = Vector2.zero;
                        targetOriginalGravity_kumo = p2Rbody.gravityScale;
                        p2Rbody.gravityScale = 0f;
                    }

                    // 1Pと2Pのコライダー同士の衝突を一時的に無効化
                    currentP2Colliders_kumo = targetP2_kumo.GetComponentsInChildren<Collider2D>();
                    SetIgnoreCollision(currentP2Colliders_kumo, true);

                    // 指定時間だけ持ち上げながら移動できるループ
                    float timer = 0f;
                    while (timer < grabHoldTime)
                    {
                        if (player1PController_kuwagata.isStopped || targetP2_kumo == null)
                        {
                            ReleaseGrabbedTarget();
                            yield break;
                        }

                        float currentDirX = -Mathf.Sign(transform.localScale.x);
                        targetP2_kumo.transform.position = (Vector2)transform.position + new Vector2(holdOffset.x * currentDirX, holdOffset.y);

                        timer += Time.deltaTime;
                        yield return null;
                    }

                    float throwDirX = -Mathf.Sign(transform.localScale.x);

                    // 2Pの重力を元に戻す
                    if (p2Rbody != null)
                    {
                        p2Rbody.gravityScale = targetOriginalGravity_kumo;
                    }

                    // ダメージを与える
                    Debug.Log("うわあああああ");
                    if (targetAttack2P_kumo != null)
                    {
                        targetAttack2P_kumo.ToDamage_2P(throwDamage);
                    }
                    // 掴み中の速度低下を解除
                    player1PController_kuwagata.isGrabSlowed = false;

                    // 移動速度を元に戻す
                    player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);

                    // 投げた直後に接触判定で事故らないよう、1Pに少し無敵を付与
                    player1PController_kuwagata.isInvincible = true;

                    // 1Pは一足先に掴み状態を解除して自由に動けるようにする
                    isGrabbing = false;
                    currentTargetP2_kumo = null;

                    // 2Pの吹き飛ばし＆着地スタン処理もこのスクリプト内で完結させる
                    StartCoroutine(LaunchAndRecoverTargetRoutine(targetP2_kumo, p2Rbody, currentP2Colliders_kumo, throwDirX));
                    currentP2Colliders_kumo = null;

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
                        if (targetAttack2P_kuwagata != null)
                        {
                            targetAttack2P_kuwagata.ToDamage_2P(wallHitDamage);
                        }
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

    //-----かぶとむし-----
    private IEnumerator LaunchAndRecoverTargetRoutine(


       Player2PController targetP2_kabuto,
       Rigidbody2D p2Rbody,
       Collider2D[] p2Colliders_kabuto,
       float dirX)
    {


        if (targetP2_kabuto == null) yield break;

        if (p2Rbody == null)
        {
            SetIgnoreCollision(p2Colliders_kabuto, false);
            targetP2_kabuto.transform.rotation = Quaternion.identity;
            targetP2_kabuto.isStopped = false;
            yield break;
        }

        Debug.Log("2回目の投げ処理開始");
        Debug.Log("Rigidbody Simulated：" + p2Rbody.simulated);
        Debug.Log("Rigidbody Velocity：" + p2Rbody.linearVelocity);
        Debug.Log("2P isStopped：" + targetP2_kabuto.isStopped);

        // 既存の速度をリセット
        // Rigidbody2Dの速度をリセット
        targetP2_kabuto.isThrown = true;
        // 吹き飛ばし
        p2Rbody.linearVelocity = Vector2.zero;

        Vector2 force = new Vector2(
            dirX * throwKnockbackForceX,
            throwKnockbackForceY
        );

        p2Rbody.AddForce(force, ForceMode2D.Impulse);

        targetP2_kabuto.transform.rotation = Quaternion.Euler(0, 0, -45f);

        yield return new WaitForSeconds(ignoreCollisionTime);

        SetIgnoreCollision(p2Colliders_kabuto, false);


        // 壁衝突判定用
        bool hitWall = false;
        ContactPoint2D[] wallContacts = new ContactPoint2D[16];

        float landingTimer = 0f;
        float maxLandingTime = 5f;

        // 着地するまで監視
        while (targetP2_kabuto != null && landingTimer < maxLandingTime)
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
                        if (targetAttack2P_kabuto != null)
                        {
                            targetAttack2P_kabuto.ToDamage_2P(wallHitDamage);
                        }
                        Debug.Log("ころさないで");

                        /* Debug.Log(
                             $"2P：壁に衝突！追加ダメージ {wallHitDamage} / 残りHP {targetP2.HP_2P}"
                         );*/

                        break;
                    }
                }
            }

            Bounds bounds = new Bounds(
                targetP2_kabuto.transform.position,
                Vector3.zero
            );

            bool hasCollider = false;

            if (p2Colliders_kabuto != null)
            {
                foreach (Collider2D col in p2Colliders_kabuto)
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
                    targetP2_kabuto.transform.position,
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

        if (targetP2_kabuto == null) yield break;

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
        if (targetP2_kabuto != null)
        {
            targetP2_kabuto.transform.rotation = Quaternion.identity;

            // Rigidbody2Dの状態を復帰
            p2Rbody.simulated = true;
            p2Rbody.gravityScale = targetOriginalGravity;

            // 操作可能に戻す
            targetP2_kabuto.isThrown = false;
            targetP2_kabuto.isStopped = false;

            // 投げ無敵時間を開始
            StartCoroutine(ThrowInvincibleRoutine());
        }
    }

    //-----かまきり-----
    private IEnumerator LaunchAndRecoverTargetRoutine(


      Player2PController_kamakiri targetP2_kama,
      Rigidbody2D p2Rbody,
      Collider2D[] p2Colliders_kama,
      float dirX)
    {


        if (targetP2_kama == null) yield break;

        if (p2Rbody == null)
        {
            SetIgnoreCollision(p2Colliders_kama, false);
            targetP2_kama.transform.rotation = Quaternion.identity;
            targetP2_kama.isStopped = false;
            yield break;
        }

        Debug.Log("2回目の投げ処理開始");
        Debug.Log("Rigidbody Simulated：" + p2Rbody.simulated);
        Debug.Log("Rigidbody Velocity：" + p2Rbody.linearVelocity);
        Debug.Log("2P isStopped：" + targetP2_kama.isStopped);

        // 既存の速度をリセット
        // Rigidbody2Dの速度をリセット
        targetP2_kama.isThrown = true;
        // 吹き飛ばし
        p2Rbody.linearVelocity = Vector2.zero;

        Vector2 force = new Vector2(
            dirX * throwKnockbackForceX,
            throwKnockbackForceY
        );

        p2Rbody.AddForce(force, ForceMode2D.Impulse);

        targetP2_kama.transform.rotation = Quaternion.Euler(0, 0, -45f);

        yield return new WaitForSeconds(ignoreCollisionTime);

        SetIgnoreCollision(p2Colliders_kama, false);


        // 壁衝突判定用
        bool hitWall = false;
        ContactPoint2D[] wallContacts = new ContactPoint2D[16];

        float landingTimer = 0f;
        float maxLandingTime = 5f;

        // 着地するまで監視
        while (targetP2_kama != null && landingTimer < maxLandingTime)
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
                        if (targetAttack2P_kama != null)
                        {
                            targetAttack2P_kama.ToDamage_2P(wallHitDamage);
                        }
                        Debug.Log("ころさないで");

                        /* Debug.Log(
                             $"2P：壁に衝突！追加ダメージ {wallHitDamage} / 残りHP {targetP2.HP_2P}"
                         );*/

                        break;
                    }
                }
            }

            Bounds bounds = new Bounds(
                targetP2_kama.transform.position,
                Vector3.zero
            );

            bool hasCollider = false;

            if (p2Colliders_kama != null)
            {
                foreach (Collider2D col in p2Colliders_kama)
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
                    targetP2_kama.transform.position,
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

        if (targetP2_kama == null) yield break;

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
        if (targetP2_kama != null)
        {
            targetP2_kama.transform.rotation = Quaternion.identity;

            // Rigidbody2Dの状態を復帰
            p2Rbody.simulated = true;
            p2Rbody.gravityScale = targetOriginalGravity;

            // 操作可能に戻す
            targetP2_kama.isThrown = false;
            targetP2_kama.isStopped = false;

            // 投げ無敵時間を開始
            StartCoroutine(ThrowInvincibleRoutine());
        }
    }

    //-----ばった-----
    private IEnumerator LaunchAndRecoverTargetRoutine(


      Player2PController_batta targetP2_batta,
      Rigidbody2D p2Rbody,
      Collider2D[] p2Colliders_batta,
      float dirX)
    {


        if (targetP2_batta == null) yield break;

        if (p2Rbody == null)
        {
            SetIgnoreCollision(p2Colliders_batta, false);
            targetP2_batta.transform.rotation = Quaternion.identity;
            targetP2_batta.isStopped = false;
            yield break;
        }

        Debug.Log("2回目の投げ処理開始");
        Debug.Log("Rigidbody Simulated：" + p2Rbody.simulated);
        Debug.Log("Rigidbody Velocity：" + p2Rbody.linearVelocity);
        Debug.Log("2P isStopped：" + targetP2_batta.isStopped);

        // 既存の速度をリセット
        // Rigidbody2Dの速度をリセット
        targetP2_batta.isThrown = true;
        // 吹き飛ばし
        p2Rbody.linearVelocity = Vector2.zero;

        Vector2 force = new Vector2(
            dirX * throwKnockbackForceX,
            throwKnockbackForceY
        );

        p2Rbody.AddForce(force, ForceMode2D.Impulse);

        targetP2_batta.transform.rotation = Quaternion.Euler(0, 0, -45f);

        yield return new WaitForSeconds(ignoreCollisionTime);

        SetIgnoreCollision(p2Colliders_batta, false);


        // 壁衝突判定用
        bool hitWall = false;
        ContactPoint2D[] wallContacts = new ContactPoint2D[16];

        float landingTimer = 0f;
        float maxLandingTime = 5f;

        // 着地するまで監視
        while (targetP2_batta != null && landingTimer < maxLandingTime)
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
                        if (targetAttack2P_batta != null)
                        {
                            targetAttack2P_batta.ToDamage_2P(wallHitDamage);
                        }
                        Debug.Log("ころさないで");

                        /* Debug.Log(
                             $"2P：壁に衝突！追加ダメージ {wallHitDamage} / 残りHP {targetP2.HP_2P}"
                         );*/

                        break;
                    }
                }
            }

            Bounds bounds = new Bounds(
                targetP2_batta.transform.position,
                Vector3.zero
            );

            bool hasCollider = false;

            if (p2Colliders_batta != null)
            {
                foreach (Collider2D col in p2Colliders_batta)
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
                    targetP2_batta.transform.position,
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

        if (targetP2_batta == null) yield break;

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
        if (targetP2_batta != null)
        {
            targetP2_batta.transform.rotation = Quaternion.identity;

            // Rigidbody2Dの状態を復帰
            p2Rbody.simulated = true;
            p2Rbody.gravityScale = targetOriginalGravity;

            // 操作可能に戻す
            targetP2_batta.isThrown = false;
            targetP2_batta.isStopped = false;

            // 投げ無敵時間を開始
            StartCoroutine(ThrowInvincibleRoutine());
        }
    }

    //-----はち-----
    private IEnumerator LaunchAndRecoverTargetRoutine(


      Player2PController_hati targetP2_hati,
      Rigidbody2D p2Rbody,
      Collider2D[] p2Colliders_hati,
      float dirX)
    {


        if (targetP2_hati == null) yield break;

        if (p2Rbody == null)
        {
            SetIgnoreCollision(p2Colliders_hati, false);
            targetP2_hati.transform.rotation = Quaternion.identity;
            targetP2_hati.isStopped = false;
            yield break;
        }

        Debug.Log("2回目の投げ処理開始");
        Debug.Log("Rigidbody Simulated：" + p2Rbody.simulated);
        Debug.Log("Rigidbody Velocity：" + p2Rbody.linearVelocity);
        Debug.Log("2P isStopped：" + targetP2_hati.isStopped);

        // 既存の速度をリセット
        // Rigidbody2Dの速度をリセット
        targetP2_hati.isThrown = true;
        // 吹き飛ばし
        p2Rbody.linearVelocity = Vector2.zero;

        Vector2 force = new Vector2(
            dirX * throwKnockbackForceX,
            throwKnockbackForceY
        );

        p2Rbody.AddForce(force, ForceMode2D.Impulse);

        targetP2_hati.transform.rotation = Quaternion.Euler(0, 0, -45f);

        yield return new WaitForSeconds(ignoreCollisionTime);

        SetIgnoreCollision(p2Colliders_hati, false);


        // 壁衝突判定用
        bool hitWall = false;
        ContactPoint2D[] wallContacts = new ContactPoint2D[16];

        float landingTimer = 0f;
        float maxLandingTime = 5f;

        // 着地するまで監視
        while (targetP2_hati != null && landingTimer < maxLandingTime)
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
                        if (targetAttack2P_hati != null)
                        {
                            targetAttack2P_hati.ToDamage_2P(wallHitDamage);
                        }
                        Debug.Log("ころさないで");

                        /* Debug.Log(
                             $"2P：壁に衝突！追加ダメージ {wallHitDamage} / 残りHP {targetP2.HP_2P}"
                         );*/

                        break;
                    }
                }
            }

            Bounds bounds = new Bounds(
                targetP2_hati.transform.position,
                Vector3.zero
            );

            bool hasCollider = false;

            if (p2Colliders_hati != null)
            {
                foreach (Collider2D col in p2Colliders_hati)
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
                    targetP2_hati.transform.position,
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

        if (targetP2_hati == null) yield break;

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
        if (targetP2_hati != null)
        {
            targetP2_hati.transform.rotation = Quaternion.identity;

            // Rigidbody2Dの状態を復帰
            p2Rbody.simulated = true;
            p2Rbody.gravityScale = targetOriginalGravity;

            // 操作可能に戻す
            targetP2_hati.isThrown = false;
            targetP2_hati.isStopped = false;

            // 投げ無敵時間を開始
            StartCoroutine(ThrowInvincibleRoutine());
        }
    }

    //-----くも-----
    private IEnumerator LaunchAndRecoverTargetRoutine(


      Player2PController_kumo targetP2_kumo,
      Rigidbody2D p2Rbody,
      Collider2D[] p2Colliders_kumo,
      float dirX)
    {


        if (targetP2_kumo == null) yield break;

        if (p2Rbody == null)
        {
            SetIgnoreCollision(p2Colliders_kumo, false);
            targetP2_kumo.transform.rotation = Quaternion.identity;
            targetP2_kumo.isStopped = false;
            yield break;
        }

        Debug.Log("2回目の投げ処理開始");
        Debug.Log("Rigidbody Simulated：" + p2Rbody.simulated);
        Debug.Log("Rigidbody Velocity：" + p2Rbody.linearVelocity);
        Debug.Log("2P isStopped：" + targetP2_kumo.isStopped);

        // 既存の速度をリセット
        // Rigidbody2Dの速度をリセット
        targetP2_kumo.isThrown = true;
        // 吹き飛ばし
        p2Rbody.linearVelocity = Vector2.zero;

        Vector2 force = new Vector2(
            dirX * throwKnockbackForceX,
            throwKnockbackForceY
        );

        p2Rbody.AddForce(force, ForceMode2D.Impulse);

        targetP2_kumo.transform.rotation = Quaternion.Euler(0, 0, -45f);

        yield return new WaitForSeconds(ignoreCollisionTime);

        SetIgnoreCollision(p2Colliders_kumo, false);


        // 壁衝突判定用
        bool hitWall = false;
        ContactPoint2D[] wallContacts = new ContactPoint2D[16];

        float landingTimer = 0f;
        float maxLandingTime = 5f;

        // 着地するまで監視
        while (targetP2_kumo != null && landingTimer < maxLandingTime)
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
                        if (targetAttack2P_kumo != null)
                        {
                            targetAttack2P_kumo.ToDamage_2P(wallHitDamage);
                        }
                        Debug.Log("ころさないで");

                        /* Debug.Log(
                             $"2P：壁に衝突！追加ダメージ {wallHitDamage} / 残りHP {targetP2.HP_2P}"
                         );*/

                        break;
                    }
                }
            }

            Bounds bounds = new Bounds(
                targetP2_kumo.transform.position,
                Vector3.zero
            );

            bool hasCollider = false;

            if (p2Colliders_kumo != null)
            {
                foreach (Collider2D col in p2Colliders_kumo)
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
                    targetP2_kumo.transform.position,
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

        if (targetP2_kumo == null) yield break;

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
        if (targetP2_kumo != null)
        {
            targetP2_kumo.transform.rotation = Quaternion.identity;

            // Rigidbody2Dの状態を復帰
            p2Rbody.simulated = true;
            p2Rbody.gravityScale = targetOriginalGravity;

            // 操作可能に戻す
            targetP2_kumo.isThrown = false;
            targetP2_kumo.isStopped = false;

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
        //-----かぶとむし-----
        if (currentTargetP2_kabuto != null)
        {
            Rigidbody2D p2Rbody = currentTargetP2_kabuto.GetComponent<Rigidbody2D>();
            if (p2Rbody != null) p2Rbody.gravityScale = targetOriginalGravity_kabuto;
            currentTargetP2_kabuto.isStopped = false;
        }
        //-----かまきり-----
        if (currentTargetP2_kama != null)
        {
            Rigidbody2D p2Rbody = currentTargetP2_kama.GetComponent<Rigidbody2D>();
            if (p2Rbody != null) p2Rbody.gravityScale = targetOriginalGravity_kama;
            currentTargetP2_kama.isStopped = false;
        }
        //-----ばった-----
        if (currentTargetP2_batta != null)
        {
            Rigidbody2D p2Rbody = currentTargetP2_batta.GetComponent<Rigidbody2D>();
            if (p2Rbody != null) p2Rbody.gravityScale = targetOriginalGravity_batta;
            currentTargetP2_batta.isStopped = false;
        }
        //-----はち-----
        if (currentTargetP2_hati != null)
        {
            Rigidbody2D p2Rbody = currentTargetP2_hati.GetComponent<Rigidbody2D>();
            if (p2Rbody != null) p2Rbody.gravityScale = targetOriginalGravity_hati;
            currentTargetP2_hati.isStopped = false;
        }
        //-----はち-----
        if (currentTargetP2_kumo != null)
        {
            Rigidbody2D p2Rbody = currentTargetP2_kumo.GetComponent<Rigidbody2D>();
            if (p2Rbody != null) p2Rbody.gravityScale = targetOriginalGravity_kumo;
            currentTargetP2_kumo.isStopped = false;
        }

        if (currentP2Colliders != null)
        {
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

        //-----かぶとむし-----
        if (currentTargetP2_kabuto != null)
        {
            if (currentP2Colliders_kabuto != null)
            {
                SetIgnoreCollision(currentP2Colliders_kabuto, false);
            }
            isGrabbing = false;
            currentTargetP2_kabuto = null;
            currentP2Colliders_kabuto = null;

            // 掴み中の速度低下を解除
            player1PController_kuwagata.isGrabSlowed = false;

            // 移動速度を元に戻す
            player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);
        }

        //-----かまきり-----
        if (currentTargetP2_kama != null)
        {
            if (currentP2Colliders_kama != null)
            {
                SetIgnoreCollision(currentP2Colliders_kama, false);
            }
            isGrabbing = false;
            currentTargetP2_kama = null;
            currentP2Colliders_kama = null;

            // 掴み中の速度低下を解除
            player1PController_kuwagata.isGrabSlowed = false;

            // 移動速度を元に戻す
            player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);
        }

        //-----ばった-----
        if (currentTargetP2_batta != null)
        {
            if (currentP2Colliders_batta != null)
            {
                SetIgnoreCollision(currentP2Colliders_batta, false);
            }
            isGrabbing = false;
            currentTargetP2_batta = null;
            currentP2Colliders_batta = null;

            // 掴み中の速度低下を解除
            player1PController_kuwagata.isGrabSlowed = false;

            // 移動速度を元に戻す
            player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);
        }

        //-----はち-----
        if (currentTargetP2_hati != null)
        {
            if (currentP2Colliders_hati != null)
            {
                SetIgnoreCollision(currentP2Colliders_hati, false);
            }
            isGrabbing = false;
            currentTargetP2_hati = null;
            currentP2Colliders_hati = null;

            // 掴み中の速度低下を解除
            player1PController_kuwagata.isGrabSlowed = false;

            // 移動速度を元に戻す
            player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);
        }
        //-----くも-----
        if (currentTargetP2_kumo != null)
        {
            if (currentP2Colliders_kumo != null)
            {
                SetIgnoreCollision(currentP2Colliders_kumo, false);
            }
            isGrabbing = false;
            currentTargetP2_kumo = null;
            currentP2Colliders_kumo = null;

            // 掴み中の速度低下を解除
            player1PController_kuwagata.isGrabSlowed = false;

            // 移動速度を元に戻す
            player1PController_kuwagata.SetMoveSpeed(originalPlayerSpeed);
        }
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
