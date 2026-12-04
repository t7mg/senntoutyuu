
using UnityEngine;

public class WebMove_2P : MonoBehaviour
{
    [Header("糸の設定")]
    public float webRange = 8.0f;          // 糸が届く最大距離
    public float webAngle = 45.0f;         // 発射角度
    public LayerMask wallLayer;            // Wallレイヤー

    [Header("移動設定")]
    public float pullSpeed = 8.0f;         // 引き寄せ速度
    public float pullDuration = 3.0f;      // 最大移動時間

    [Header("クールタイム設定")]
    public float coolTime = 3.0f;   // クールタイム
    private float nextUseTime = 0f; // 次に使用できる時間

    [Header("糸の見た目")]
    public Transform shootPoint;
    public GameObject webLinePrefab;

    private GameObject webLineObject;

    [Header("糸のサイズ調整")]
    public float webWidth = 1.0f;  // 糸の太さ
    public float webLengthMultiplier = 1.0f; // 糸の長さ倍率

    [Header("敵を引き寄せる設定")]
    public LayerMask enemyLayer;
    public float enemyPullSpeed = 8.0f;
    public float enemyPullStopDistance = 0.8f;

    private Rigidbody2D targetRigidbody;
    private bool isPullingEnemy = false;

    private Player1PController_kumo targetEnemyController;

    private Rigidbody2D rbody;
    private bool isWebMoving = false;
    private Vector2 targetPosition;
    private float pullTimer = 0f;

    private Player2PController_kumo player;

    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();
        player = GetComponent<Player2PController_kumo>();
    }

    private void Update()
    {
        if (!isWebMoving) return;

        pullTimer += Time.deltaTime;

        // 敵を引き寄せている場合
        if (isPullingEnemy)
        {
            if (targetRigidbody == null)
            {
                StopWebMove();
                return;
            }

            // 敵の現在位置に糸の先端を合わせる
            targetPosition = targetRigidbody.position;

            UpdateWebLine();

            // クモに近づいたら終了
            if (Vector2.Distance(rbody.position, targetPosition)
                <= enemyPullStopDistance
                || pullTimer >= pullDuration)
            {
                StopWebMove();
            }
        }
        else
        {
            // 壁・天井への糸移動
            UpdateWebLine();

            if (Vector2.Distance(transform.position, targetPosition) < 0.2f
                || pullTimer >= pullDuration)
            {
                StopWebMove();
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isWebMoving) return;

        // 敵を引き寄せている場合
        if (isPullingEnemy)
        {
            if (targetRigidbody == null) return;

            Vector2 direction =
                (rbody.position - targetRigidbody.position).normalized;

            targetRigidbody.linearVelocity =
                direction * enemyPullSpeed;

            return;
        }

        // 壁・天井への糸移動
        Vector2 moveDirection =
            (targetPosition - rbody.position).normalized;

        rbody.linearVelocity = moveDirection * pullSpeed;
    }

    public void StartWebMove()
    {
        // クールタイム中なら使用できない
        if (Time.time < nextUseTime) return;

        if (isWebMoving) return;

        // 発射方向
        float directionX = transform.localScale.x > 0 ? 1f : -1f;

        float radian = webAngle * Mathf.Deg2Rad;

        Vector2 direction = new Vector2(
            directionX * Mathf.Cos(radian),
            Mathf.Sin(radian)
        ).normalized;

        // 発射位置
        Vector2 origin = shootPoint != null
            ? (Vector2)shootPoint.position
            : (Vector2)transform.position;

        // 壁と敵の両方を判定
        int combinedLayer = wallLayer | enemyLayer;

        RaycastHit2D[] hits = Physics2D.RaycastAll(
            origin,
            direction,
            webRange,
            combinedLayer
        );

        // 一番近い判定結果を探す
        RaycastHit2D nearestHit = default;

        foreach (RaycastHit2D hit in hits)
        {
            if (hit.collider == null) continue;

            if (nearestHit.collider == null ||
                hit.distance < nearestHit.distance)
            {
                nearestHit = hit;
            }
        }

        // 何にも当たらなかった場合
        if (nearestHit.collider == null)
        {
            Debug.Log("糸が何にも当たらなかった！");
            return;
        }

        Debug.Log("糸が命中：" + nearestHit.collider.name);

        // 敵に当たったか確認
        targetEnemyController =
            nearestHit.collider.GetComponentInParent<Player1PController_kumo>();

        if (targetEnemyController != null)
        {
            // 敵のRigidbody2Dを取得
            targetRigidbody =
                targetEnemyController.GetComponent<Rigidbody2D>();

            if (targetRigidbody == null)
            {
                targetEnemyController = null;
                Debug.Log("敵のRigidbody2Dが見つからない！");
                return;
            }

            // 敵を引き寄せるモード
            isPullingEnemy = true;

            // targetEnemyController.SetWebPulled(true);

            targetPosition = targetRigidbody.position;

            // クモと敵のコライダー同士の衝突を無効にする
            Collider2D spiderCollider = GetComponent<Collider2D>();
            Collider2D enemyCollider = targetEnemyController.GetComponent<Collider2D>();

            if (spiderCollider != null && enemyCollider != null)
            {
                Physics2D.IgnoreCollision(spiderCollider, enemyCollider, true);
            }
        }
        else
        {
            // 壁・天井に当たった場合
            isPullingEnemy = false;

            targetRigidbody = null;

            targetPosition = nearestHit.point;

            Debug.Log("壁・天井に糸が接続！");
        }

        // 糸の表示
        pullTimer = 0f;

        webLineObject = Instantiate(webLinePrefab);

        UpdateWebLine();

        isWebMoving = true;
    }

    public void StopWebMove()
    {
        if (!isWebMoving) return;

        isWebMoving = false;

        // 敵を引き寄せていた場合
        if (isPullingEnemy)
        {
            if (targetRigidbody != null)
            {
                targetRigidbody.linearVelocity = Vector2.zero;
            }

            if (targetEnemyController != null)
            {
                //targetEnemyController.SetWebPulled(false);

                // クモと敵の衝突を再び有効にする
                Collider2D spiderCollider = GetComponent<Collider2D>();
                Collider2D enemyCollider = targetEnemyController.GetComponent<Collider2D>();

                if (spiderCollider != null && enemyCollider != null)
                {
                    Physics2D.IgnoreCollision(spiderCollider, enemyCollider, false);
                }
            }
        }

        // クモの速度を停止
        rbody.linearVelocity = Vector2.zero;

        // 敵の情報をリセット
        targetRigidbody = null;
        targetEnemyController = null;
        isPullingEnemy = false;

        // クールタイム開始
        nextUseTime = Time.time + coolTime;

        // 糸を消す
        if (webLineObject != null)
        {
            Destroy(webLineObject);
            webLineObject = null;
        }

        Debug.Log("糸の処理終了！");
    }

    public bool IsWebMoving()
    {
        return isWebMoving;
    }

    private void UpdateWebLine()
    {
        if (webLineObject == null || shootPoint == null) return;

        Vector2 start = shootPoint.position;
        Vector2 end = targetPosition;

        Vector2 center = (start + end) / 2f;
        Vector2 difference = end - start;

        webLineObject.transform.position = center;

        float angle = Mathf.Atan2(
            difference.y,
            difference.x
        ) * Mathf.Rad2Deg;

        webLineObject.transform.rotation =
            Quaternion.Euler(0, 0, angle);

        webLineObject.transform.localScale =
            new Vector3(
                difference.magnitude * webLengthMultiplier,
                webWidth,
                1f
            );
    }
}

