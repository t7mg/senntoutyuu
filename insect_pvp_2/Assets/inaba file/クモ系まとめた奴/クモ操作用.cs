using UnityEngine;

public class PlayerController_3P : MonoBehaviour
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
    public float attackpowar = 5.0f;       // 攻撃力
    public float HP_1P = 100.0f;               // HP
    public float attack_cooltime = 60.0f;    // 攻撃クールタイム
    public bool canattack = true;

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

        float currentScaleY = Mathf.Abs(transform.localScale.y);

        //足の裏（0.5）より少し上の「体の中」からキャストをスタートさせる
        Vector2 castOrigin = (Vector2)transform.position + Vector2.down * (0.4f * currentScaleY);

        // これにより、足の裏から外側へ「0.1」はみ出して床を探すことになります
        float castDistance = 0.2f * currentScaleY;

        // 4. 横幅はプレイヤーの幅（1.0）より少し小さめ（0.8）にする
        Vector2 boxSize = new Vector2(0.8f * Mathf.Abs(transform.localScale.x), 0.02f * currentScaleY);

        // 5. BoxCastを実行
        onGround = Physics2D.BoxCast(
            castOrigin,
            boxSize,
            0.0f,
            Vector2.down,
            castDistance,
            groundLayer
        );

        // 操作不能中は以下の入力処理を行わない
        if (isStopped)
        {
            axisH = 0f;
            return;
        }

        // --- Wキー2回押しで糸移動 ---
        if (Input.GetKeyDown(KeyCode.W))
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
        if (Input.GetKey(KeyCode.A))
        {
            axisH = -1.0f;
        }
        else if (Input.GetKey(KeyCode.D))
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
                    -Mathf.Abs(currentScale.x),
                    currentScale.y,
                    currentScale.z
                );
            }
            else if (axisH < 0.0f)
            {
                // 左移動
                transform.localScale = new Vector3(
                    Mathf.Abs(currentScale.x),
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
            if (Input.GetKeyDown(KeyCode.D))
            {
                if (Time.time - lastDTime <= doubleTapThreshold)
                {
                    isDashing = true;
                    activeDashKey = KeyCode.D;
                    UpdateCurrentSpeed();
                    Debug.Log("右ダッシュ開始！");
                }
                lastDTime = Time.time;
            }

            // 左ダッシュ判定 Aキー
            if (Input.GetKeyDown(KeyCode.A))
            {
                if (Time.time - lastATime <= doubleTapThreshold)
                {
                    isDashing = true;
                    activeDashKey = KeyCode.A;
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
}