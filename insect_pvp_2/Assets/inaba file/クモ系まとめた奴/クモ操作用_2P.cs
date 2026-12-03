using UnityEngine;

public class PlayerController_3P_2P : MonoBehaviour
{
    // カウントダウンスクリプトを参照するための変数
    [SerializeField] private Countdown countdownScript;
    Rigidbody2D rbody;          // Rigidbody2D型の変数
    float axisH = 0.0f;         // 入力
    public float speed = 3.0f;  // 移動速度
    public float jump = 9.0f;   // ジャンプ力
    public LayerMask groundLayer;// 着地できるレイヤー
    public bool goJump = false;        // ジャンプ開始フラグ
    public bool onGround = false;      // 地面フラグ
    public float attack_powar = 5.0f;       // 攻撃力
    public float HP_2P = 100.0f;               // HP
    public float attack_cooltime = 60.0f;    // 攻撃クールタイム
    public bool canattack = true;
    public bool isThrown = false;
    bool goattack_2P;                  //攻撃開始フラグ    
    public float Max_attack_cooltime = 300.0f;
    bool normal = false;
    public bool strong = false;


    [Header("ダッシュ設定")]
    public float dashSpeed = 6.0f;             // ダッシュ時の移動速度
    public float doubleTapThreshold = 0.3f;    // 連打を許容する時間（秒）
    private float currentSpeed;                // 現在の適用速度
    public bool isGrabSlowed = false;          // 掴み中かどうか
    public float grabSlowAmount = 2.5f;        // 掴み中の速度低下量
    private bool isDashing = false;            // ダッシュ中フラグ
    private float lastDTime = 0f;              // Dキーの前回タップ時間
    private float lastATime = 0f;              // Aキーの前回タップ時間
    private KeyCode activeDashKey = KeyCode.None; // ダッシュを維持しているキー

    [Header("成長タイマー設定")]
    public float growthTimer = 6.0f;          // 成長までの時間
    private bool hasGrown = false;             //すでに成長したかどうかのフラグ

    [Header("ノックバック・スタン設定")]
    public bool isStopped = false;             // スタン中フラグ
    public bool isInvincible = false;          // 無敵時間フラグ

    [Header("ノックバック設定")]
    public float knockbackForce = 7.0f; // ノックバックの左右への強さ
    public float knockbackUpForce = 3.0f; // ノックバック時に少し浮き上がる強さ
    public float knockbackDuration = 0.4f; // 空中での操作不能時間（秒）
    public float landStunDuration = 1.0f; // 着地後の硬直時間（秒）
    public float invincibleDuration = 3.0f; //スタン復帰後の無敵時間（秒）

    [Header("ダイブ被弾時のノックバック設定")]
    [SerializeField] private float diveKnockbackForceX = 5f;   // 横方向の吹き飛び力
    [SerializeField] private float diveKnockbackForceY = 8f;   // 上方向の吹き飛び力
    [SerializeField] private float diveStunDuration = 1.0f;    // 着地後の硬直時間

    [Header("糸移動設定")]
    public WebMove_3P webMove;
    private float lastWTime = 0f;
    public float doubleTapTime = 0.3f;

    // 継続ダメージ用の管理変数
    private Coroutine dotCoroutine;

    void Start()
    {
        // Rigidbody2Dをとってくる
        rbody = this.GetComponent<Rigidbody2D>();
        currentSpeed = speed; // 初期速度は通常速度
    }

    // Update is called once per frame
    void Update()
    {
        // もしゲームが開始されていなければ、これ以降の移動処理を実行しない
        if (countdownScript != null && !countdownScript.isGameActive)
        {
            return;
        }

        // CharacterManagerがSetActive(false)にしている間は、このUpdate自体が実行されないため自動的にタイマーが止まります
        if (!hasGrown)
        {
            growthTimer -= Time.deltaTime; // 毎フレーム時間を引いていく
            if (growthTimer <= 0f)
            {
                growth();
            }
        }

        //地上判定
        onGround = Physics2D.CircleCast(transform.position, //発射位置
                                        0.2f,               //円の半径
                                        Vector2.down,       //発射方向
                                        0.0f,               //発射距離
                                        groundLayer);            //検出するレイヤー

        // 操作不能中は以下の入力処理を行わない
        if (isStopped)
        {
            axisH = 0f;
            return;
        }

        // --- Wキー2回押しで糸移動 ---
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (Time.time - lastWTime <= doubleTapTime)
            {
                if (webMove != null)
                {
                    webMove.StartWebMove();
                }
            }

            lastWTime = Time.time;
        }

        // --- ダッシュの入力チェック ---
        HandleDashInput();
        // A,Dの入力をチェックする
        if (Input.GetKey(KeyCode.RightArrow))
        {
            axisH = -1.0f;
        }
        else if (Input.GetKey(KeyCode.LeftArrow))
        {
            axisH = 1.0f;
        }
        else
        {
            axisH = 0.0f;
        }

        //向き変更時にサイズがリセットされないように現在のスケールを維持
        // 糸を接続していないときだけ向きを変更する
        if (webMove == null || !webMove.IsWebMoving())
        {
            // 向き変更時にサイズがリセットされないように現在のスケールを維持
            Vector3 currentScale = transform.localScale;

            if (axisH > 0.0f)
            {
                // 右移動
                transform.localScale = new Vector3(
                    Mathf.Abs(currentScale.x),
                    currentScale.y,
                    currentScale.z
                );
            }
            else if (axisH < 0.0f)
            {
                // 左移動
                transform.localScale = new Vector3(
                    -Mathf.Abs(currentScale.x),
                    currentScale.y,
                    currentScale.z
                );
            }
        }
    }

    void FixedUpdate()
    {
        // 糸移動中は通常の移動処理を行わない
        if (webMove != null && webMove.IsWebMoving())
        {
            return;
        }

        // 操作不能中は移動しない
        if (isStopped) return;

        if (onGround || axisH != 0)
        {
            rbody.linearVelocity =
                new Vector2(axisH * currentSpeed, rbody.linearVelocity.y);
        }
    }

    // ダッシュの開始と終了を管理するメソッド
    void HandleDashInput()
    {
        if (isDashing)
        {
            // ダッシュのトリガーになったキーが離されたら通常速度に戻す
            if (Input.GetKeyUp(activeDashKey))
            {
                isDashing = false;
                activeDashKey = KeyCode.None;
                UpdateCurrentSpeed();
                Debug.Log("通常移動に戻りました");
            }
        }
        else
        {
            // 右ダッシュ判定 Dキー
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                if (Time.time - lastDTime <= doubleTapThreshold)
                {
                    isDashing = true;
                    activeDashKey = KeyCode.LeftArrow;
                    UpdateCurrentSpeed();
                    Debug.Log("右ダッシュ開始！");
                }
                lastDTime = Time.time;
            }

            // 左ダッシュ判定 Aキー
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                if (Time.time - lastATime <= doubleTapThreshold)
                {
                    isDashing = true;
                    activeDashKey = KeyCode.RightArrow;
                    UpdateCurrentSpeed();
                    Debug.Log("左ダッシュ開始！");
                }
                lastATime = Time.time;
            }
        }
    }

    // OnDisableで消した（非アクティブになった）ときに反応する
    void OnDisable()
    {
        // ダッシュ状態を完全にリセット
        isDashing = false;
        activeDashKey = KeyCode.None;
        UpdateCurrentSpeed();
        Debug.Log("通常移動に戻りました");
    }

    void growth()
    {
        hasGrown = true; // 成長フラグを立てて、何度も大きくならないようにする
        Debug.Log("成長！でかくなります");

        //現在の左右の向きを維持したまま、サイズだけでかくする
        float directionX = Mathf.Sign(transform.localScale.x); // 現在の向き（1か-1）を取得
        transform.localScale = new Vector3(1.5f * directionX, 1.5f, 1.5f);
    }


    // 移動速度を更新する
    public void SetMoveSpeed(float newSpeed)
    {
        speed = newSpeed;
        UpdateCurrentSpeed();
    }

    // 現在の状態に合わせて移動速度を更新する
    private void UpdateCurrentSpeed()
    {
        float baseSpeed = isDashing ? dashSpeed : speed;

        if (isGrabSlowed)
        {
            baseSpeed = Mathf.Max(0f, baseSpeed - grabSlowAmount);
        }
    }

    public WebAttack_3P webAttack;

    public void OnWebAttackInputHeld()
    {
        if (webAttack != null)
        {
            webAttack.ShootWeb();
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isStopped && ((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            rbody.linearVelocity = new Vector2(0f, rbody.linearVelocity.y);
        }

        PlayerController p1Script = this.gameObject.GetComponent<PlayerController>();


        if (collision.gameObject.layer == LayerMask.NameToLayer("Player_1") && goattack_2P == true && normal == true)
        {


            if (normal == true && hasGrown == true)
            {
                if (collision.TryGetComponent<attack_1P>(out var ToDamage))
                {
                    ToDamage.ToDamage_1P(attack_powar);
                    //Debug.Log("ダメージ成功a");

                    goattack_2P = false;
                    normal = false;
                }
            }
            else if (normal == true && hasGrown == false)
            {
                if (collision.TryGetComponent<attack_1P>(out var ToDamage))
                {
                    ToDamage.ToDamage_1P_baby(attack_powar);
                    //Debug.Log("ダメージ成功");
                    // play_SE.PlayOneShot(normal_SE);
                    goattack_2P = false;
                    normal = false;
                    //Debug.Log("omaeyowai");
                }
            }

            else
            {

                goattack_2P = false;

                //Debug.Log("敵が見つかりませんでした。");
            }
            // --- ノックバック処理は確率に関係なく毎回行う場合 ---
            float directionX = collision.transform.position.x - transform.position.x;
            float knockbackDirection = directionX > 0 ? 1f : -1f;

            if (p1Script != null)

                p1Script.ApplyKnockback(knockbackDirection, knockbackForce, knockbackUpForce, knockbackDuration, landStunDuration, invincibleDuration);
        }
    }
}
