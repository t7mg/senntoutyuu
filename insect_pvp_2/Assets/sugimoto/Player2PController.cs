using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.UIElements;
using System.Collections;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Player2PController : MonoBehaviour
{
    [SerializeField] private Countdown countdownScript;
    Rigidbody2D rbody;          //Rigidbody2D型の変数
    Animator anim;
    float axisH = 0.0f;         //入力
    public float speed = 3.0f;  //移動速度
    public float jump = 9.0f;   //ジャンプ力
    public LayerMask groundLayer;    //着地できるレイヤー
    bool goJump = false;        //ジャンプ開始フラグ
    bool onGround = false;      //地面フラグ
    public float attack_powar = 5.0f;       //攻撃力
    //public float HP_2P = 100.0f;               //HP
    bool goattack_2P;                  //攻撃開始フラグ
    bool canattack;
    public float attack_cooltime;   //攻撃クールタイム
    public float Max_attack_cooltime = 300.0f;
    bool normal = false;
    public bool strong = false;
    public float strong_cooltime = 300.0f;
    public float stan_cooltime = 300.0f;
    public float current_stan_cooltime;
    bool getStun = false;
    public bool canstan_2P = false;
    public bool Stomp = false;
    public bool isThrown = false;

    //コルーチン実装
    public float attack_time = 2.0f;
    public float Strong_attack_time = 10.0f;
    public float attack_motion = 0.5f;
    public float fly_attack_time = 2.0f;
    public bool OKattack = false;
    public bool OkStrong = false;
    public bool Okattackmotion = false;
    public bool Okflyattack = false;

    public GameObject getstan1P;

    [Header("ダッシュ設定")]
    public float dashSpeed = 6.0f;             // ダッシュ時の移動速度
    public float doubleTapThreshold = 0.3f;    // 連打を許容する時間（秒）
    private float currentSpeed;                // 現在の適用速度
    private bool gofry = false;
    public float I_can_fry = 500.0f;
    public float frying_spped = 5.0f;
    private bool isDashing = false;            // ダッシュ中フラグ
    private float lastDTime = 0f;              // Dキーの前回タップ時間
    private float lastATime = 0f;              // Aキーの前回タップ時間
    private float lastUpTime = 0f;              // Wキーの前回タップ時間
    private KeyCode activeDashKey = KeyCode.None; // ダッシュを維持しているキー

    [Header("成長タイマー設定")]
    public float growthTimer = 60.0f; // 成長までの時間
    private bool hasGrown = false; // すでに成長したかどうかのフラグ7

    public bool getstan = true;

    [Header("ノックバック設定")]
    public float knockbackForce = 7.0f; // ノックバックの左右への強さ
    public float knockbackUpForce = 3.0f; // ノックバック時に少し浮き上がる強さ
    public float knockbackDuration = 0.4f; // 空中での操作不能時間（秒）
    public float landStunDuration = 1.0f; // 着地後の硬直時間（秒）
    public float invincibleDuration = 3.0f; //スタン復帰後の無敵時間（秒）

    [Header("ノックバック・スタン設定")]
    public bool isStopped = false;             // スタン中フラグ
    public bool isInvincible = false;          // 無敵時間フラグ
    private bool hasLandedDuringKnockback = false; // ノックバック中の着地フラグ


    [Header("落下攻撃設定")]
    public float diveSpeedX = 8.0f;            // 落下攻撃の横突進速度
    public float diveSpeedY = 12.0f;           // 落下攻撃の縦急降下速度
    public float diveRecoveryTime = 0.4f;      // 着地時の硬直時間（秒）
    public bool isDiving = false;              // 落下攻撃中フラグ

    public float diveBounceForceX = 4.0f;      // 敵を踏んだあとに後ろに下がる強さ
    public float diveBounceForceY = 6.0f;      // 敵を踏んだあとに上に跳ね上がる強さ


    [Header("ダイブ被弾時のノックバック設定")]
    [SerializeField] private float diveKnockbackForceX = 5f;   // 横方向の吹き飛び力
    [SerializeField] private float diveKnockbackForceY = 8f;   // 上方向の吹き飛び力
    [SerializeField] private float diveStunDuration = 1.0f;    // 着地後の硬直時間

    //クモの糸による速度低下
    private Coroutine slowCoroutine;
    private float slowMultiplier = 1.0f;

    // クモの糸で引き寄せられているか
    private bool isBeingWebPulled = false;


    //SE
    public AudioClip normal_SE;
    public AudioClip strong_SE;

    public AudioClip Stomp_SE;

    AudioSource play_SE;
    [SerializeField] private InputAction _inputAction;

    public attack_2P attack_stun;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Rigitbody2Dをとってくる
        rbody = this.GetComponent<Rigidbody2D>();
        play_SE = GetComponent<AudioSource>();
        anim = GetComponent<Animator>();

        goattack_2P = false;
        canattack = false;
        currentSpeed = speed; // 初期速度は通常速度
        attack_cooltime = Max_attack_cooltime;
        current_stan_cooltime = stan_cooltime;
        OKattack = true;
        OkStrong = true;
        Okattackmotion = true;
        Okflyattack = true;

    }

    // Update is called once per frame
    void Update()
    {
        // もしゲームが開始されていなければ、これ以降の移動処理を実行しない
        if (countdownScript != null && !countdownScript.isGameActive)
        {
            return;
        }



        // タイマー処理
        if (!hasGrown)
        {
            growthTimer -= Time.deltaTime;
            if (growthTimer <= 0f)
            {
                growth();
            }
        }

        if (attack_2P.canstun)
        {
            isStopped = true;
        }


        if (attack_cooltime > 0)
        {
            attack_cooltime--;
            // Debug.Log("attackNG");
        }
        else
        {
            attack_cooltime = 0;
            // Debug.Log("attackOK");
        }

        if (I_can_fry < 500.0f && gofry == false)
        {
            I_can_fry++;

        }

        if (isStopped == true)
        {
            current_stan_cooltime--;
        }
        if (current_stan_cooltime < 0)
        {
            isStopped = false;

            current_stan_cooltime = stan_cooltime;
        }

        //地上判定
        onGround = Physics2D.CircleCast(transform.position, //発射位置
                                        0.2f,               //円の半径
                                        Vector2.down,       //発射方向
                                        0.0f,               //発射距離
                                        groundLayer);            //検出するレイヤー


        // 落下攻撃中に着地した場合の検知
        if (isDiving && onGround)
        {
            StartCoroutine(DiveLandRoutine());
        }

        // 落下攻撃中に着地した場合の検知
        if (isDiving && onGround)
        {
            Debug.Log("ちゃくち");
            anim.SetBool("attack", false);
            StartCoroutine(DiveLandRoutine());
        }

        if (isDiving == true)
        {
            normal = false;
            anim.SetBool("attack", false);
            anim.SetBool("fly", true);
        }

        if (isStopped == true)
        {
            axisH = 0f;
            return;
        }


        if (Input.GetKey(KeyCode.UpArrow))
        {
            goJump = true;   //ジャンプフラグを立てる
            anim.SetBool("fly", goJump == true);
        }

        if (gofry == true && I_can_fry != 0)
        {
            rbody.linearVelocity = new Vector2(rbody.linearVelocity.x, frying_spped);
            if (I_can_fry >= 0)
                I_can_fry--;
        }

        // 落下攻撃中はこれ以降のダッシュや移動入力をスキップ
        if (isDiving) return;

        HandleDashInput();

        //水平方向の入力をチェックする
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            axisH = -1.0f;
            anim.SetBool("Walk", axisH != 0.0f);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            axisH = 1.0f;
            anim.SetBool("Walk", axisH != 0.0f);
        }
        else
        {
            axisH = 0.0f;
            anim.SetBool("Walk", false);
        }

        Vector3 currentScale = transform.localScale;
        if (axisH > 0.0f)
        {
            //右移動
            //Debug.Log("右移動");
            transform.localScale = new Vector2(1, 1);//左右反転
            transform.localScale = new Vector3(-Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
        }
        else if (axisH < 0.0f)
        {
            //右移動
            // Debug.Log("左移動");
            transform.localScale = new Vector2(-1, 1);//左右反転
            transform.localScale = new Vector3(Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) && attack_cooltime == 0)
        {
            canattack = true;
            attack_cooltime = Max_attack_cooltime;

            if (canattack == true && OKattack == true)
            {
                goattack_2P = true;
                //Debug.Log("true");
                canattack = false;


            }
        }
        else
        {
            canattack = false;

        }

        if (attack_cooltime == Max_attack_cooltime - 100)
        {
            canattack = false;
            goattack_2P = false;
        }

        if (onGround == false)
        {
            anim.SetBool("fly", onGround == false);
        }

        if (Okattackmotion == false)
        {
            anim.SetBool("attack", false);
        }

        if (gofry == true || !onGround)
        {
            anim.SetBool("attack", false);
        }
    }

    void FixedUpdate()
    {
        // もしゲームが開始されていなければ、これ以降の移動処理を実行しない
        if (countdownScript != null && !countdownScript.isGameActive)
        {
            return;
        }

        // 落下攻撃中の物理移動処理
        if (isDiving)
        {
            // 仕様に合わせる：localScale.xがマイナスなら右向き、プラスなら左向き
            // localScale.xの符号を反転させることで、向いている方向に正しく突っ込みます
            float direction = -Mathf.Sign(transform.localScale.x);
            rbody.linearVelocity = new Vector2(direction * diveSpeedX, -diveSpeedY);
            return;
        }

        if (onGround || axisH != 0)  //地面の上or速度が0ではない
        {
            //速度を更新する
            if (!isThrown)
                rbody.linearVelocity = new Vector2(axisH * currentSpeed, rbody.linearVelocity.y);
        }
        if (onGround)
        {
            gofry = false;
            anim.SetBool("fly", false);
        }
        if (onGround && goJump)      //地面の上でジャンプキーが押された
        {
            //ジャンプさせる
            Vector2 jumpPw = new Vector2(0, jump);          //ジャンプさせるベクトルを作る
            rbody.AddForce(jumpPw, ForceMode2D.Impulse);    //瞬間的な力を加える
            goJump = false;                                 //ジャンプフラグを下す
            anim.SetBool("fly", false);
        }
    }

    // 落下攻撃の着地＆硬直コルーチン
    private IEnumerator DiveLandRoutine()
    {
        isDiving = false;

        // 着地した瞬間に速度を完全にゼロにして、跳ね返りを徹底防止
        rbody.linearVelocity = Vector2.zero;
        rbody.angularVelocity = 0f;

        // 硬直時間のカウント開始
        yield return new WaitForSeconds(diveRecoveryTime);

        // 硬直終了、操作可能に戻す
        isStopped = false;
    }

    //長押し、短押し設定
    private void OnEnable()
    {
        // performedコールバックを登録
        _inputAction.performed += OnPerformed;

        // 入力を受け取るにはInputActionを有効化する必要がある
        _inputAction.Enable();
    }

    private void OnDisable()
    {
        // InputActionを無効化
        _inputAction.Disable();

        // performedコールバックの登録を解除
        _inputAction.performed -= OnPerformed;

        // ダッシュ状態を完全にリセット
        isDashing = false;
        activeDashKey = KeyCode.None;
        currentSpeed = speed; // 通常速度に戻す
        isDiving = false;     // 落下フラグもリセット
        Debug.Log("通常移動に戻りました");
    }



    // InputActionのperformedイベント
    private void OnPerformed(InputAction.CallbackContext ctx)
    {
        // 短押しか長押しかの判別
        switch (ctx.interaction)
        {
            case TapInteraction:
                // TapInteractionの場合は短押し
                //Debug.Log("短押しされたよ！");
                if (OKattack == true)
                {
                    normal = true;
                    StartCoroutine(AttackCoroutine());
                    anim.SetBool("attack", Okattackmotion == true);
                    StartCoroutine(Attackmotion());
                    StartCoroutine(Attackcancel());
                }
                break;

            case HoldInteraction:
                // HoldInteractionの場合は長押し
                //Debug.Log("長押しされたよ！");
                if (OKattack == true && OkStrong)
                {
                    strong = true;
                    StartCoroutine(AttackCoroutine());
                    StartCoroutine(StrongAttackCoroutine());
                    anim.SetBool("attack", Okattackmotion == true);
                    StartCoroutine(Attackmotion());
                    StartCoroutine(Attackcancel());
                }
                break;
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
                currentSpeed = speed;
                //Debug.Log("通常移動に戻りました");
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
                    activeDashKey = KeyCode.None; // 直後のバグ防止に一旦クリア
                    activeDashKey = KeyCode.LeftArrow;
                    currentSpeed = dashSpeed;
                    //Debug.Log("右ダッシュ開始！");
                }
                lastDTime = Time.time;
            }

            // 左ダッシュ判定 Aキー
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                if (Time.time - lastATime <= doubleTapThreshold)
                {
                    isDashing = true;
                    activeDashKey = KeyCode.None;
                    activeDashKey = KeyCode.RightArrow;
                    currentSpeed = dashSpeed;
                    //Debug.Log("左ダッシュ開始！");
                }
                lastATime = Time.time;
            }
            if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                if (Time.time - lastUpTime <= doubleTapThreshold)
                {
                    isDashing = true;
                    activeDashKey = KeyCode.None;
                    activeDashKey = KeyCode.UpArrow;

                    if (gofry == true)
                    {
                        gofry = false;
                    }
                    else
                    {
                        gofry = true;
                        anim.SetBool("fly", gofry == true);
                    }
                    //Debug.Log("飛行開始！");
                }
                lastUpTime = Time.time;
            }
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (isStopped && ((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            rbody.linearVelocity = new Vector2(0f, rbody.linearVelocity.y);
        }

        PlayerController p1Script = this.gameObject.GetComponent<PlayerController>();

        if (collision.gameObject.layer == LayerMask.NameToLayer("Player_1") && goattack_2P == true && normal == true && Stomp == false)
        {


            if (hasGrown == true)
            {
                if (collision.TryGetComponent<attack_1P>(out var ToDamage))
                {
                    ToDamage.ToDamage_1P(attack_powar);
                    //Debug.Log("ダメージ成功a");
                    play_SE.PlayOneShot(normal_SE);
                    goattack_2P = false;
                    normal = false;
                }
            }
            else if (hasGrown == false)
            {
                if (collision.TryGetComponent<attack_1P>(out var ToDamage))
                {
                    ToDamage.ToStun_1P(true);
                    ToDamage.ToDamage_1P_baby(attack_powar);
                    //Debug.Log("ダメージ成功");
                    play_SE.PlayOneShot(normal_SE);
                    goattack_2P = false;
                    normal = false;
                    //Debug.Log("omaeyowai");
                }
            }
        }


        if (collision.gameObject.layer == LayerMask.NameToLayer("Player_1") && Stomp == false)
        {

            if (hasGrown == true)
            {
                if (collision.TryGetComponent<attack_1P>(out var ToDamage))
                {
                    ToDamage.ToStun_1P(true);
                    ToDamage.ToDamage_1P_strong(attack_powar);
                    //Debug.Log("ダメージ成功");
                    play_SE.PlayOneShot(strong_SE);
                    goattack_2P = false;
                    strong = false;
                }

            }

            else if (strong == true && hasGrown == false)
            {


                if (collision.TryGetComponent<attack_1P>(out var ToDamage))
                {
                    ToDamage.ToStun_1P(true);
                    ToDamage.ToDamage_1P_strong_baby(attack_powar);
                    //Debug.Log("ダメージ成功");
                    play_SE.PlayOneShot(strong_SE);
                    goattack_2P = false;
                    strong = false;
                }
            }

            // --- ノックバック処理は確率に関係なく毎回行う場合 ---
            float directionX = collision.transform.position.x - transform.position.x;
            float knockbackDirection = directionX > 0 ? 1f : -1f;

            if (p1Script != null)
                p1Script.ApplyKnockback(knockbackDirection, knockbackForce, knockbackUpForce, knockbackDuration, landStunDuration, invincibleDuration);
        }
    }

    //通常攻撃コルーチン実装
    IEnumerator AttackCoroutine()
    {
        Debug.Log("攻撃不可");
        OKattack = false;

        yield return new WaitForSeconds(attack_time);

        Debug.Log("攻撃可能");
        OKattack = true;
    }

    //強攻撃コルーチン実装
    IEnumerator StrongAttackCoroutine()
    {
        OkStrong = false;

        yield return new WaitForSeconds(Strong_attack_time);

        OkStrong = true;
    }

    //飛行攻撃コルーチン実装
    IEnumerator FlyAttackCoroutine()
    {
        Okflyattack = false;

        yield return new WaitForSeconds(fly_attack_time);

        Okflyattack = true;
    }

    //攻撃モーションコルーチン実装
    IEnumerator Attackmotion()
    {
        yield return new WaitForSeconds(attack_motion);

        Okattackmotion = false;

        yield return new WaitForSeconds(0.1f);

        Okattackmotion = true;
    }

    //攻撃状態解除コルーチン実装
    IEnumerator Attackcancel()
    {
        yield return new WaitForSeconds(0.5f);

        goattack_2P = false;
        strong = false;
        normal = false;
        Stomp = false;
    }

    void growth()
    {
        hasGrown = true;
        float directionX = Mathf.Sign(transform.localScale.x);
        transform.localScale = new Vector3(0.7f * directionX, 0.7f, 0.7f);
    }

    // 2Pから呼び出されるノックバックの受付メソッド
    public void ApplyKnockback(float directionX, float forceX, float forceY, float duration, float stunDur, float invincDur)
    {
        // 自分がすでに操作不能、または無敵時間中ならノックバックを無視する
        if (!isStopped && !isInvincible)
        {
            // 落下攻撃中にノックバックを食らった場合は、落下攻撃状態を強制解除
            if (isDiving) isDiving = false;
            StartCoroutine(KnockbackRoutine(directionX, forceX, forceY, duration, stunDur, invincDur));
        }
    }

    // ノックバックして一定時間操作不能＆傾けるコルーチン
    private IEnumerator KnockbackRoutine(float directionX, float forceX, float forceY, float duration, float stunDur, float invincDur)
    {
        isStopped = true;
        hasLandedDuringKnockback = false; // 着地フラグをリセット
        axisH = 0f;
        goJump = false;
        goattack_2P = false;
        // 初期ノックバック（上向きと横向きに弾き飛ばす）
        rbody.linearVelocity = Vector2.zero;
        Vector2 force = new Vector2(directionX * forceX, forceY);
        rbody.AddForce(force, ForceMode2D.Impulse);
        // プレイヤーの画像をZ軸を中心に45度傾ける
        transform.rotation = Quaternion.Euler(0, 0, 45f);
        // 地面に着地するか、通常の空中ノックバック時間が終わるまでループ待機
        float timer = 0f;
        while (timer < duration && !hasLandedDuringKnockback)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        // もし上のループが「着地」によって抜けた場合
        if (hasLandedDuringKnockback)
        {
            // 着地後の硬直カウント開始
            yield return new WaitForSeconds(stunDur);
        }
        // プレイヤーの角度を 0度（元通り）に戻す
        transform.rotation = Quaternion.Euler(0, 0, 0);
        isStopped = false; // 操作を再開
                           // スタンから復帰した直後に無敵時間を開始する
        StartCoroutine(InvincibleRoutine(invincDur));
    }
    // 一定時間スタン（ノックバック）が効かなくなるコルーチン
    private IEnumerator InvincibleRoutine(float invincDur)
    {
        isInvincible = true;
        Debug.Log("スタン無効");
        yield return new WaitForSeconds(invincDur);
        isInvincible = false;
        Debug.Log("スタン有効");
    }
    // ノックバック中の着地検知
    private void OnCollisionEnter2D(Collision2D other)
    {
        //落下攻撃中に敵当たった場合
        if (isDiving && (other.gameObject.CompareTag("1P") || other.gameObject.layer == LayerMask.NameToLayer("Player_1")))
        {
            float currentDirX = -Mathf.Sign(transform.localScale.x);

            PlayerController p1Script = other.gameObject.GetComponent<PlayerController>();
            Player1PController_kamakiri p1Script_kama = other.gameObject.GetComponent<Player1PController_kamakiri>();
            Player1PController_batta p1Script_batta = other.gameObject.GetComponent<Player1PController_batta>();
            Player1PController_hati p1Script_hati = other.gameObject.GetComponent<Player1PController_hati>();
            Player1PController_kumo p1Script_kumo = other.gameObject.GetComponent<Player1PController_kumo>();
            Player1PController_kuwagata p1Script_kuwa = other.gameObject.GetComponent<Player1PController_kuwagata>();
            if (p1Script != null)
            {
                // 1Pの向き（currentDirX）と同じ方向へ2Pを吹き飛ばす
                float launchDirection = currentDirX;

                // 吹き飛ばす横の力、浮かせる縦の力、着地後の硬直秒数
                p1Script.ApplyDiveHitKnockback(launchDirection);

                // 踏みつけ成功時に2PのHPを減らす処理
                Stomp = true;
                if (other.gameObject.TryGetComponent<attack_1P>(out var ToDamage))
                {

                    ToDamage.ToDamage_1P(attack_powar);
                    Debug.Log("踏みつけ攻撃成功");
                    play_SE.PlayOneShot(Stomp_SE);
                    Stomp = false;

                }

            }
            else if (p1Script_kama != null)
            {
                // 1Pの向き（currentDirX）と同じ方向へ2Pを吹き飛ばす
                float launchDirection = currentDirX;

                // 吹き飛ばす横の力、浮かせる縦の力、着地後の硬直秒数
                p1Script_kama.ApplyDiveHitKnockback(launchDirection);

                // 踏みつけ成功時に2PのHPを減らす処理
                Stomp = true;
                if (other.gameObject.TryGetComponent<attack_1P>(out var ToDamage))
                {

                    ToDamage.ToDamage_1P(attack_powar);
                    Debug.Log("踏みつけ攻撃成功");
                    play_SE.PlayOneShot(Stomp_SE);
                    Stomp = false;

                }

            }
            else if (p1Script_batta != null)
            {
                // 1Pの向き（currentDirX）と同じ方向へ2Pを吹き飛ばす
                float launchDirection = currentDirX;

                // 吹き飛ばす横の力、浮かせる縦の力、着地後の硬直秒数
                p1Script_batta.ApplyDiveHitKnockback(launchDirection);

                // 踏みつけ成功時に2PのHPを減らす処理
                Stomp = true;
                if (other.gameObject.TryGetComponent<attack_1P>(out var ToDamage))
                {

                    ToDamage.ToDamage_1P(attack_powar);
                    Debug.Log("踏みつけ攻撃成功");
                    play_SE.PlayOneShot(Stomp_SE);
                    Stomp = false;

                }

            }
            else if (p1Script_batta != null)
            {
                // 1Pの向き（currentDirX）と同じ方向へ2Pを吹き飛ばす
                float launchDirection = currentDirX;

                // 吹き飛ばす横の力、浮かせる縦の力、着地後の硬直秒数
                p1Script_batta.ApplyDiveHitKnockback(launchDirection);

                // 踏みつけ成功時に2PのHPを減らす処理
                Stomp = true;
                if (other.gameObject.TryGetComponent<attack_1P>(out var ToDamage))
                {

                    ToDamage.ToDamage_1P(attack_powar);
                    Debug.Log("踏みつけ攻撃成功");
                    play_SE.PlayOneShot(Stomp_SE);
                    Stomp = false;

                }

            }
            else if (p1Script_hati != null)
            {
                // 1Pの向き（currentDirX）と同じ方向へ2Pを吹き飛ばす
                float launchDirection = currentDirX;

                // 吹き飛ばす横の力、浮かせる縦の力、着地後の硬直秒数
                p1Script_hati.ApplyDiveHitKnockback(launchDirection);

                // 踏みつけ成功時に2PのHPを減らす処理
                Stomp = true;
                if (other.gameObject.TryGetComponent<attack_1P>(out var ToDamage))
                {

                    ToDamage.ToDamage_1P(attack_powar);
                    Debug.Log("踏みつけ攻撃成功");
                    play_SE.PlayOneShot(Stomp_SE);
                    Stomp = false;

                }

            }
            else if (p1Script_kumo != null)
            {
                // 1Pの向き（currentDirX）と同じ方向へ2Pを吹き飛ばす
                float launchDirection = currentDirX;

                // 吹き飛ばす横の力、浮かせる縦の力、着地後の硬直秒数
                p1Script_kumo.ApplyDiveHitKnockback(launchDirection);

                // 踏みつけ成功時に2PのHPを減らす処理
                Stomp = true;
                if (other.gameObject.TryGetComponent<attack_1P>(out var ToDamage))
                {

                    ToDamage.ToDamage_1P(attack_powar);
                    Debug.Log("踏みつけ攻撃成功");
                    play_SE.PlayOneShot(Stomp_SE);
                    Stomp = false;

                }

            }
            else if (p1Script_kuwa != null)
            {
                // 1Pの向き（currentDirX）と同じ方向へ2Pを吹き飛ばす
                float launchDirection = currentDirX;

                // 吹き飛ばす横の力、浮かせる縦の力、着地後の硬直秒数
                p1Script_kuwa.ApplyDiveHitKnockback(launchDirection);

                // 踏みつけ成功時に2PのHPを減らす処理
                Stomp = true;
                if (other.gameObject.TryGetComponent<attack_1P>(out var ToDamage))
                {

                    ToDamage.ToDamage_1P(attack_powar);
                    Debug.Log("踏みつけ攻撃成功");
                    play_SE.PlayOneShot(Stomp_SE);
                    Stomp = false;

                }

            }

            isDiving = false;
            isStopped = false;

            // ぶつかった瞬間の速度を一度完全にリセット
            rbody.linearVelocity = Vector2.zero;

            // 跳ね返る方向は、進んでいた方向（currentDirX）の「逆」
            float bounceDirection = -currentDirX;

            Vector2 bounceVector = new Vector2(bounceDirection * diveBounceForceX, diveBounceForceY);
            rbody.AddForce(bounceVector, ForceMode2D.Impulse);

            return;

        }

        // 既存のノックバック中の着地判定
        if (isStopped && !hasLandedDuringKnockback && ((1 << other.gameObject.layer) & groundLayer) != 0)
        {
            hasLandedDuringKnockback = true;
            rbody.linearVelocity = new Vector2(0f, rbody.linearVelocity.y);
        }
    }

    //TapOrHoldExampleから短押しされた時に呼び出されるメソッド
    public void OnAttackInputPressed()
    {
        // 操作不能（スタン中など）なら入力を受け付けない
        if (isStopped && !isDiving) return;

        if (onGround)
        {
            // 地上にいるときは通常攻撃
            goattack_2P = true;
            Debug.Log("地上通常攻撃");
        }
        else if (gofry == true && Okflyattack == true)
        {
            // 空中にいるときは、Wキーが押されていても無視して落下攻撃を発動
            isDiving = true;
            isStopped = true; // 落下中は通常の左右移動やジャンプを受け付けない
            gofry = false;
            goJump = false;   // 空中でのジャンプ予約を強制クリア
            StartCoroutine(FlyAttackCoroutine());
        }
    }

    public void ApplyDiveHitKnockback(float directionX)
    {
        // すでに操作不能（スタン中）なら重複して食らわない
        if (!isStopped)
        {
            StartCoroutine(DiveHitKnockbackRoutine(directionX));
        }
    }

    // 2Pがノックバックして吹き飛び、着地後に硬直するコルーチン
    private IEnumerator DiveHitKnockbackRoutine(float directionX)
    {
        isStopped = true; // 操作不能（スタン）状態にする
        goJump = false;
        goattack_2P = false;

        // インスペクターで設定した値を使って弾き飛ばす
        rbody.linearVelocity = Vector2.zero;
        Vector2 force = new Vector2(directionX * diveKnockbackForceX, diveKnockbackForceY);
        rbody.AddForce(force, ForceMode2D.Impulse);

        // 吹き飛び中の角度は -45度 で固定
        transform.rotation = Quaternion.Euler(0, 0, -45f);

        // 空中にいる間は待機し、地面に触れるまでループする
        while (isStopped && !onGround)
        {
            yield return null;
        }

        // 地面に着地したら、その場で設定された秒数だけ追加で硬直する
        rbody.linearVelocity = new Vector2(0f, rbody.linearVelocity.y); // X軸の慣性を消す
        yield return new WaitForSeconds(diveStunDuration);

        // 角度を元に戻し、操作不能を解除する
        transform.rotation = Quaternion.Euler(0, 0, 0);
        isStopped = false;
        Debug.Log("2P：スタンから復帰しました");
    }


    // 現在の状態に合わせて移動速度を更新
    private void UpdateCurrentSpeed()
    {
        float baseSpeed = isDashing ? dashSpeed : speed;

        currentSpeed = baseSpeed * slowMultiplier;
    }

    // クモの糸による速度低下を受ける
    public void ApplySlow(float slowRate, float duration)
    {
        if (slowCoroutine != null)
        {
            StopCoroutine(slowCoroutine);
        }

        slowMultiplier = Mathf.Clamp01(slowRate);
        slowCoroutine = StartCoroutine(SlowRoutine(duration));
    }

    // 速度低下の継続処理
    private IEnumerator SlowRoutine(float duration)
    {
        UpdateCurrentSpeed();

        Debug.Log("2P：糸に当たって速度低下！");

        yield return new WaitForSeconds(duration);

        slowMultiplier = 1.0f;
        UpdateCurrentSpeed();

        slowCoroutine = null;

        Debug.Log("2P：速度低下終了！");
    }

    // クモの糸による引き寄せ状態を変更
    public void SetWebPulled(bool pulled)
    {
        isBeingWebPulled = pulled;

        // 引き寄せ開始時にジャンプ入力をリセット
        if (pulled)
        {
            goJump = false;
        }
    }
}