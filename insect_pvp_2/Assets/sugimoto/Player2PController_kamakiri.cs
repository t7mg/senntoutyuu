using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.UIElements;
using System.Collections;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Player2PController_kamakiri : MonoBehaviour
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
    public bool bind = false;
    public float bind_cooltime = 300.0f;
    public float current_bind_cooltime;
    public bool isThrown = false;
    //コルーチン実装
    public float attack_time = 2.0f;
    public float Strong_attack_time = 10.0f;
    public float attack_motion = 0.5f;
    public bool OKattack = false;
    public bool OkStrong = false;
    public bool Okattackmotion = false;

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
    private bool hasGrown = false; // すでに成長したかどうかのフラグ

    [Header("ノックバック・スタン設定")]
    public bool isStopped = false;             // スタン中フラグ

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

    //クモの糸による速度低下
    private Coroutine slowCoroutine;
    private float slowMultiplier = 1.0f;

    // クモの糸で引き寄せられているか
    private bool isBeingWebPulled = false;

    [SerializeField] private InputAction _inputAction;

    //SE
    public AudioClip normal_SE;
    public AudioClip strong_SE;

    AudioSource play_SE;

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

        if (isStopped == true)
        {
            current_stan_cooltime--;
        }
        if (current_stan_cooltime == 0)
        {
            isStopped = false;

            current_stan_cooltime = stan_cooltime;
        }

        if (bind == true)
        {
            current_bind_cooltime--;
        }
        if (current_bind_cooltime == 0)
        {
            bind = false;

            current_bind_cooltime = bind_cooltime;
        }

        //地上判定
        onGround = Physics2D.CircleCast(transform.position, //発射位置
                                        0.2f,               //円の半径
                                        Vector2.down,       //発射方向
                                        0.0f,               //発射距離
                                        groundLayer);            //検出するレイヤー

        // 落下攻撃中に着地した場合の検知
        if (onGround)
        {
            Debug.Log("ちゃくち");

            anim.SetBool("fly", false);

        }

        if (isStopped == true)
        {
            axisH = 0f;
            return;
        }

        if (bind == false)
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                goJump = true;   //ジャンプフラグを立てる
            }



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
        }
        else
        {
            axisH = 0.0f;
        }

        if (Input.GetKeyDown(KeyCode.DownArrow) && attack_cooltime == 0)
        {
            canattack = true;
            attack_cooltime = Max_attack_cooltime;

            if (canattack == true)
            {


                goattack_2P = true;
                //Debug.Log("true");
                canattack = false;
                anim.SetBool("n_attack", goattack_2P == true);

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
            anim.SetBool("n_attack", false);
        }

        if (!onGround)
        {
            anim.SetBool("n_attack", false);
        }

    }

    void FixedUpdate()
    {
        // もしゲームが開始されていなければ、これ以降の移動処理を実行しない
        if (countdownScript != null && !countdownScript.isGameActive)
        {
            return;
        }

        // 操作不能の時は物理移動の上書きをしない（ノックバックの慣性で動かすため)
        if (isStopped) return;

        if (onGround || axisH != 0)  //地面の上or速度が0ではない
        {
            //速度を更新する
            if (!isThrown)
                rbody.linearVelocity = new Vector2(axisH * currentSpeed, rbody.linearVelocity.y);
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
                    anim.SetBool("n_attack", Okattackmotion == true);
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
                    anim.SetBool("n_attack", Okattackmotion == true);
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


        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        Debug.Log("iiiii");

        if (isStopped && ((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            rbody.linearVelocity = new Vector2(0f, rbody.linearVelocity.y);
        }

        PlayerController p1Script = this.gameObject.GetComponent<PlayerController>();

        if (collision.gameObject.layer == LayerMask.NameToLayer("Player_1") && goattack_2P == true && normal == true)
        {


            if (hasGrown == true)
            {
                if (collision.TryGetComponent<attack_1P>(out var ToDamage))
                {
                    ToDamage.ToDamage_1P(attack_powar);
                    //Debug.Log("ダメージ成功");
                    play_SE.PlayOneShot(normal_SE);
                    goattack_2P = false;
                    normal = false;
                }
            }
            else if (hasGrown == false)
            {
                if (collision.TryGetComponent<attack_1P>(out var ToDamage))
                {
                    ToDamage.ToDamage_1P_baby(attack_powar);
                    //Debug.Log("ダメージ成功");
                    play_SE.PlayOneShot(normal_SE);
                    goattack_2P = false;
                    normal = false;
                }
            }
            else
            {

                goattack_2P = false;

                //Debug.Log("敵が見つかりませんでした。");
            }
        }
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player_1") && strong == true)
        {
            if (hasGrown == true)
            {
                if (collision.TryGetComponent<attack_1P>(out var ToDamage))
                {
                    ToDamage.ToStun_1P(true);
                    ToDamage.ToDamage_1P_strong(attack_powar);
                    //Debug.Log("ダメージ成功");
                    play_SE.PlayOneShot(strong_SE);
                    bind = true;
                    goattack_2P = false;
                    strong = false;
                }

            }

            else if (hasGrown == false)
            {
                if (collision.TryGetComponent<attack_1P>(out var ToDamage))
                {
                    ToDamage.ToStun_1P(true);
                    ToDamage.ToDamage_1P_strong_baby(attack_powar);
                    //Debug.Log("ダメージ成功");
                    play_SE.PlayOneShot(strong_SE);
                    bind = true;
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

    }

    void growth()
    {
        hasGrown = true;
        float directionX = Mathf.Sign(transform.localScale.x);
        transform.localScale = new Vector3(0.7f * directionX, 0.7f, 0.7f);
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

