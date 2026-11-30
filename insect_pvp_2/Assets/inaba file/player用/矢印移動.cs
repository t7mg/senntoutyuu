//using System.Collections;
//using UnityEngine;
//using static UnityEngine.RuleTile.TilingRuleOutput;

//public class arrow_2P : MonoBehaviour
//{
//    // カウントダウンスクリプトを参照するための変数
//    [SerializeField] private Countdown countdownScript;

//    Rigidbody2D rbody; // Rigidbody2D型の変数
//    float axisH = 0.0f; // 入力

//    public float speed = 3.0f; // 移動速度
//    public float jump = 9.0f; // ジャンプ力
//    public LayerMask groundLayer; // 着地できるレイヤー
//    bool goJump = false; // ジャンプ開始フラグ
//    bool onGround = false; // 地面フラグ

//    public float attack_powar_2P = 5.0f; // 攻撃力
//    public float HP_2P = 100.0f; // HP
//    bool goattack_2P = false; // 攻撃開始フラグ
//    public float attack_cooltime = 60.0f; // 攻撃クールタイム
//    public bool canattack = true;

//    [Header("ダッシュ設定")]
//    public float dashSpeed = 6.0f; // ダッシュ時の移動速度
//    public float doubleTapThreshold = 0.3f; // 連打を許容する時間（秒）
//    private float currentSpeed; // 現在の適用速度
//    private bool isDashing = false; // ダッシュ中フラグ
//    private float lastLeftTime = 0f; // 左キーの前回タップ時間
//    private float lastRightTime = 0f; // 右キーの前回タップ時間
//    private KeyCode activeDashKey = KeyCode.None; // ダッシュを維持しているキー

//    [Header("成長タイマー設定")]
//    public float growthTimer = 6.0f; // 成長までの時間
//    private bool hasGrown = false; // すでに成長したかどうかのフラグ

//    [Header("ノックバック設定")]
//    public float knockbackForce = 7.0f; // ノックバックの左右への強さ
//    public float knockbackUpForce = 3.0f; // ノックバック時に少し浮き上がる強さ
//    public float knockbackDuration = 0.4f; // 空中での操作不能時間（秒）
//    public float landStunDuration = 1.0f; // 着地後の硬直時間（秒）
//    public float invincibleDuration = 3.0f; //スタン復帰後の無敵時間（秒）
//    // 操作不能・無敵フラグ
//    public bool isStopped = false;

//    [Header("ダイブ被弾時のノックバック設定")]
//    [SerializeField] private float diveKnockbackForceX = 5f;   // 横方向の吹き飛び力
//    [SerializeField] private float diveKnockbackForceY = 8f;   // 上方向の吹き飛び力
//    [SerializeField] private float diveStunDuration = 1.0f;    // 着地後の硬直時間

//    [Header("継続ダメージ設定")]
//    public int poisontimer = 3;
//    public float interval = 1.0f;
//    public int poisondamage = 5;

//    private Coroutine dotCoroutine;

//    // クモの糸による速度低下
//    private Coroutine slowCoroutine;
//    private float slowMultiplier = 1.0f;

//    // クモの糸で引き寄せられているか
//    private bool isBeingWebPulled = false;

//    void Start()
//    {
//        rbody = this.GetComponent<Rigidbody2D>();
//        UpdateCurrentSpeed();
//    }

//    void Update()
//    {
//        // もしゲームが開始されていなければ、これ以降の移動処理を実行しない
//        if (countdownScript != null && !countdownScript.isGameActive)
//        {
//            return;
//        }

//        // --- 操作不能の時は以下の入力処理をすべてスキップ ---
//        if (isStopped || isBeingWebPulled) return;

//        // タイマー処理
//        if (!hasGrown)
//        {
//            growthTimer -= Time.deltaTime;
//            if (growthTimer <= 0f)
//            {
//                growth();
//            }
//        }

//        // 地上判定
//        float currentScaleY = Mathf.Abs(transform.localScale.y);

//        //足の裏（0.5）より少し上の「体の中」からキャストをスタートさせる
//        Vector2 castOrigin = (Vector2)transform.position + Vector2.down * (0.4f * currentScaleY);

//        // これにより、足の裏から外側へ「0.1」はみ出して床を探すことになります
//        float castDistance = 0.2f * currentScaleY;

//        // 4. 横幅はプレイヤーの幅（1.0）より少し小さめ（0.8）にする
//        Vector2 boxSize = new Vector2(0.8f * Mathf.Abs(transform.localScale.x), 0.02f * currentScaleY);

//        // 5. BoxCastを実行
//        onGround = Physics2D.BoxCast(
//            castOrigin,
//            boxSize,
//            0.0f,
//            Vector2.down,
//            castDistance,
//            groundLayer
//        );

//        // ジャンプ入力（押した瞬間だけ反応）
//        if (Input.GetKeyDown(KeyCode.UpArrow))
//        {
//            goJump = true;
//        }

//        // ダッシュの入力チェック
//        HandleDashInput();

//        // 左右の入力チェック
//        if (Input.GetKey(KeyCode.LeftArrow))
//        {
//            axisH = -1.0f;
//        }
//        else if (Input.GetKey(KeyCode.RightArrow))
//        {
//            axisH = 1.0f;
//        }
//        else
//        {
//            axisH = 0.0f;
//        }

//        // 向き変更
//        Vector3 currentScale = transform.localScale;
//        if (axisH > 0.0f)
//        {
//            transform.localScale = new Vector3(-Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
//        }
//        else if (axisH < 0.0f)
//        {
//            transform.localScale = new Vector3(Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
//        }

//        // 攻撃入力
//        if (Input.GetKeyDown(KeyCode.DownArrow))
//        {
//            goattack_2P = true;
//        }
//    }

//    void FixedUpdate()
//    {
//        // 糸で引き寄せられている間は通常移動を停止
//        if (isBeingWebPulled) return;

//        if (isStopped) return;

//        // 地面の上、または空中でも左右入力がある場合のみ速度を更新する
//        if (onGround || axisH != 0)
//        {
//            rbody.linearVelocity = new Vector2(axisH * currentSpeed, rbody.linearVelocity.y);
//        }

//        // ジャンプ処理
//        if (onGround && goJump)
//        {
//            Vector2 jumpPw = new Vector2(0, jump);
//            rbody.AddForce(jumpPw, ForceMode2D.Impulse);
//            goJump = false;
//        }
//    }

//    // ダッシュの開始と終了を管理するメソッド
//    void HandleDashInput()
//    {
//        if (isDashing)
//        {
//            if (Input.GetKeyUp(activeDashKey))
//            {
//                isDashing = false;
//                activeDashKey = KeyCode.None;
//                UpdateCurrentSpeed();
//            }
//        }
//        else
//        {
//            if (Input.GetKeyDown(KeyCode.LeftArrow))
//            {
//                if (Time.time - lastLeftTime <= doubleTapThreshold)
//                {
//                    isDashing = true;
//                    activeDashKey = KeyCode.LeftArrow;
//                    UpdateCurrentSpeed();
//                }
//                lastLeftTime = Time.time;
//            }

//            if (Input.GetKeyDown(KeyCode.RightArrow))
//            {
//                if (Time.time - lastRightTime <= doubleTapThreshold)
//                {
//                    isDashing = true;
//                    activeDashKey = KeyCode.RightArrow;
//                    UpdateCurrentSpeed();
//                }
//                lastRightTime = Time.time;
//            }
//        }
//    }

//    // 2P側の物理衝突検知
//    private void OnCollisionEnter2D(Collision2D other)
//    {
//        // ぶつかった相手のタグが "Player"（1P）の場合
//        if (other.gameObject.CompareTag("Player"))
//        {
//            if (isStopped && ((1 << other.gameObject.layer) & groundLayer) != 0)
//            {
//                rbody.linearVelocity = new Vector2(0f, rbody.linearVelocity.y);
//            //}

//            PlayerController p1Script = other.gameObject.GetComponent<PlayerController>();
//            if (p1Script != null)
//            {
//                //1から3のランダムな整数を生成
//                int dice = Random.Range(1, 4);

//                // 3分の1の確率（1が出たときだけ実行）
//                if (dice == 1)
//                {
//                    Debug.Log("衝突:毒付与！");
//                    p1Script.ApplyDoT(poisondamage, interval, poisontimer);
//                }
//                else
//                {
//                    Debug.Log("衝突:NOT毒付与！");
//                }

//                // --- ノックバック処理は確率に関係なく毎回行う場合 ---
//                float directionX = other.transform.position.x - transform.position.x;
//                float knockbackDirection = directionX > 0 ? 1f : -1f;

//                p1Script.ApplyKnockback(knockbackDirection, knockbackForce, knockbackUpForce, knockbackDuration, landStunDuration, invincibleDuration);
//            }
//        }
//    }
//    private void OnCollisionStay2D(Collision2D collision)
//    {
//        if (collision.gameObject.CompareTag("Player") && goattack_2P)
//        {
//            HP_2P -= attack_powar_2P;
//            Debug.Log("1PのHP減少。残りHP: " + HP_2P);

//            if (HP_2P <= 0)
//            {
//                Debug.Log("お前はもう死んでいる");
//                GameObject[] objects = GameObject.FindGameObjectsWithTag("enemy");
//                foreach (GameObject obj in objects)
//                {
//                    Destroy(gameObject);
//                }
//            }
//            goattack_2P = false;
//        }
//    }
//    void growth()
//    {
//        hasGrown = true;
//        float directionX = Mathf.Sign(transform.localScale.x);
//        transform.localScale = new Vector3(1.5f * directionX, 1.5f, 1.5f);
//    }
//    public void ApplyDiveHitKnockback(float directionX)
//    {
//        // すでに操作不能（スタン中）なら重複して食らわない
//        if (!isStopped)
//        {
//            StartCoroutine(DiveHitKnockbackRoutine(directionX));
//        }
//    }

//    // 2Pがノックバックして吹き飛び、着地後に硬直するコルーチン
//    private IEnumerator DiveHitKnockbackRoutine(float directionX)
//    {
//        isStopped = true; // 操作不能（スタン）状態にする
//        goJump = false;
//        goattack_2P = false;

//        // インスペクターで設定した値を使って弾き飛ばす
//        rbody.linearVelocity = Vector2.zero;
//        Vector2 force = new Vector2(directionX * diveKnockbackForceX, diveKnockbackForceY);
//        rbody.AddForce(force, ForceMode2D.Impulse);

//        // 吹き飛び中の角度は -45度 で固定
//        transform.rotation = Quaternion.Euler(0, 0, -45f);

//        // 空中にいる間は待機し、地面に触れるまでループする
//        while (isStopped && !onGround)
//        {
//            yield return null;
//        }

//        // 地面に着地したら、その場で設定された秒数だけ追加で硬直する
//        rbody.linearVelocity = new Vector2(0f, rbody.linearVelocity.y); // X軸の慣性を消す
//        yield return new WaitForSeconds(diveStunDuration);

//        // 角度を元に戻し、操作不能を解除する
//        transform.rotation = Quaternion.Euler(0, 0, 0);
//        isStopped = false;
//        Debug.Log("2P：スタンから復帰しました");
//    }

//    // 現在の状態に合わせて移動速度を更新
//    private void UpdateCurrentSpeed()
//    {
//        float baseSpeed = isDashing ? dashSpeed : speed;

//        currentSpeed = baseSpeed * slowMultiplier;
//    }

//    // クモの糸による速度低下を受ける
//    public void ApplySlow(float slowRate, float duration)
//    {
//        if (slowCoroutine != null)
//        {
//            StopCoroutine(slowCoroutine);
//        }

//        slowMultiplier = Mathf.Clamp01(slowRate);
//        slowCoroutine = StartCoroutine(SlowRoutine(duration));
//    }

//    // 速度低下の継続処理
//    private IEnumerator SlowRoutine(float duration)
//    {
//        UpdateCurrentSpeed();

//        Debug.Log("2P：糸に当たって速度低下！");

//        yield return new WaitForSeconds(duration);

//        slowMultiplier = 1.0f;
//        UpdateCurrentSpeed();

//        slowCoroutine = null;

//        Debug.Log("2P：速度低下終了！");
//    }

//    // クモの糸による引き寄せ状態を変更
//    public void SetWebPulled(bool pulled)
//    {
//        isBeingWebPulled = pulled;

//        // 引き寄せ開始時にジャンプ入力をリセット
//        if (pulled)
//        {
//            goJump = false;
//        }
//    }
//}
