using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using System.Collections;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class Player1PController_kuwagata : MonoBehaviour
{
    [SerializeField] private Countdown countdownScript;
    Rigidbody2D rbody;          //Rigidbody2D型の変数
    Animator anim;
    float axisH = 0.0f;         //入力
    public float speed = 3.0f;  //移動速度
    public float jump = 9.0f;   //ジャンプ力
    public LayerMask groundLayer;//着地できるレイヤー
    bool goJump = false;        //ジャンプ開始フラグ
    public bool onGround = false;      //地面フラグ
    public float attack_powar = 5.0f;       //攻撃力
    public float airNattack_powar = 10.0f;   //落下攻撃力
    //public float HP_1P = 100.0f;               //HP
    bool goattack_1P;                  //攻撃開始フラグ
    bool canattack;
    public float attack_cooltime;    //攻撃クールタイム
    public float Max_attack_cooltime = 300.0f;
    public bool normal = false;
    public bool strong = false;
    public bool aerial_attack = false;
    public float DashAttack = 30.0f;
    public bool CanMove = true;
    public float airN_cooltime = 100.0f;
    public float currentairN_cooltime = 100.0f;
    public bool cannot_airN = false;
    public float stan_cooltime = 300.0f;
    public float current_stan_cooltime;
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
    public GameObject getstan2P;

    [Header("ダッシュ、飛行設定")]
    public float dashSpeed = 6.0f;             // ダッシュ時の移動速度
    public float doubleTapThreshold = 0.3f;    // 連打を許容する時間（秒）
    private float currentSpeed;                // 現在の適用速度
    private bool isDashing = false;            // ダッシュ中フラグ
    private bool gofry = false;
    public float I_can_fry = 500.0f;
    public float frying_spped = 5.0f;
    //private bool isFrying = false;
    private float lastDTime = 0f;              // Dキーの前回タップ時間
    private float lastATime = 0f;              // Aキーの前回タップ時間
    private float lastWTime = 0f;              // Wキーの前回タップ時間
    private KeyCode activeDashKey = KeyCode.None; // ダッシュを維持しているキー
    //private KeyCode activeFryKey = KeyCode.None; // 飛行を維持しているキー
    public bool isGrabSlowed = false;          // 掴み中かどうか
    public float grabSlowAmount = 2.5f;        // 掴み中の速度低下量

    [Header("成長タイマー設定")]
    public float growthTimer = 60.0f; // 成長までの時間
    private bool hasGrown = false; // すでに成長したかどうかのフラグ

    public bool getstan = true;

    [Header("ノックバック設定")]
    public bool isStopped = false;
    public float knockbackForce = 7.0f; // ノックバックの左右への強さ
    public float knockbackUpForce = 3.0f; // ノックバック時に少し浮き上がる強さ
    public float knockbackDuration = 0.4f; // 空中での操作不能時間（秒）
    public float landStunDuration = 1.0f; // 着地後の硬直時間（秒）
    public float invincibleDuration = 3.0f; //スタン復帰後の無敵時間（秒）
    public bool isInvincible = false;          // 無敵時間フラグ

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

    public attack_1P attack_stun;

    [SerializeField] private InputAction _inputAction;
    void Start()
    {
        //Rigitbody2Dをとってくる
        rbody = this.GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        play_SE = GetComponent<AudioSource>();

        goattack_1P = false;
        canattack = false;
        currentSpeed = speed; // 初期速度は通常速度
        attack_cooltime = Max_attack_cooltime;
        currentairN_cooltime = airN_cooltime;
        getstan = GameObject.Find("kabutomusi - 2P");
        current_stan_cooltime = stan_cooltime;
        OKattack = true;
        OkStrong = true;
        Okattackmotion = true;
        Okflyattack = true;
    }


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
        if (attack_1P.canstun)
        {
            isStopped = true;
        }

        if (attack_cooltime > 0)
        {
            attack_cooltime--;

        }
        else
        {
            attack_cooltime = 0;

        }

        if (I_can_fry < 500.0f && gofry == false)
        {
            I_can_fry++;

        }
        if (cannot_airN == true)
        {

            currentairN_cooltime--;
            CanMove = false;
        }
        else if (strong == false)

        {
            CanMove = true;
        }
        if (aerial_attack == true)
        {
            normal = false;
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
                                        groundLayer);       //検出するレイヤー

        // 落下攻撃中に着地した場合の検知
        if (onGround && cannot_airN)
        {
            Debug.Log("ちゃくち");
            anim.SetBool("fly", false);
            anim.SetBool("attack", false);
        }

        if (cannot_airN == true)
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



        if (Input.GetKey(KeyCode.W))                    //キャラクターをジャンプさせる
        {
            goJump = true;   //ジャンプフラグを立てる
        }

        if (gofry == true && I_can_fry != 0)
        {
            rbody.linearVelocity = new Vector2(rbody.linearVelocity.x, frying_spped);
            if (I_can_fry >= 0)
                I_can_fry--;
        }

        HandleDashInput();


        //A,Dの入力をチェックする
        if (Input.GetKey(KeyCode.A))
        {
            axisH = -1.0f;
            anim.SetBool("Walk", axisH != 0.0f);
        }
        else if (Input.GetKey(KeyCode.D))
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
        if (axisH < 0.0f)
        {
            //右移動

            transform.localScale = new Vector2(-1, 1);//左右反転
            transform.localScale = new Vector3(-Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
        }
        else if (axisH > 0.0f)
        {
            //右移動

            transform.localScale = new Vector2(1, 1);//左右反転
            transform.localScale = new Vector3(Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
        }

        //攻撃（S）の入力チェック
        if (Input.GetKeyDown(KeyCode.S) && attack_cooltime == 0)
        {
            canattack = true;
            attack_cooltime = Max_attack_cooltime;


            if (canattack == true)
            {


                goattack_1P = true;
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
            goattack_1P = false;
        }

        if (gofry == true && Input.GetKeyDown(KeyCode.S) && cannot_airN == false && Okflyattack == true)
        {
            aerial_attack = true;
            goattack_1P = true;
            cannot_airN = true;
        }


        if (aerial_attack == true && Okflyattack == true)
        {
            gofry = false;
            this.transform.Translate(Vector3.down * Time.deltaTime * DashAttack);
            //Debug.Log("aerial");
        }
        if (currentairN_cooltime <= 0)
        {

            currentairN_cooltime = airN_cooltime;
            cannot_airN = false;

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



        if (onGround || axisH != 0)  //地面の上or速度が0ではない
        {
            //速度を更新する
            if (!isThrown)
            {
                rbody.linearVelocity = new Vector2(axisH * currentSpeed, rbody.linearVelocity.y);
            }
        }
        if (onGround)
        {

            gofry = false;
            anim.SetBool("fly", false);
        }
        if (onGround == true && aerial_attack == true)
        {
            // ぶつかった瞬間の速度を一度完全にリセット
            rbody.linearVelocity = Vector2.zero;
            gofry = false;
            aerial_attack = false;
            anim.SetBool("fly", false);
        }
        if (onGround && goJump)      //地面の上でジャンプキーが押された
        {

            //ジャンプさせる
            Vector2 jumpPw = new Vector2(0, jump);          //ジャンプさせるベクトルを作る
            rbody.AddForce(jumpPw, ForceMode2D.Impulse);    //瞬間的な力を加える
            goJump = false;                                 //ジャンプフラグを下す 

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
            if (Input.GetKeyDown(KeyCode.D))
            {
                if (Time.time - lastDTime <= doubleTapThreshold)
                {
                    isDashing = true;
                    activeDashKey = KeyCode.None; // 直後のバグ防止に一旦クリア
                    activeDashKey = KeyCode.D;
                    currentSpeed = dashSpeed;
                    //Debug.Log("右ダッシュ開始！");
                }
                lastDTime = Time.time;
            }


            // 左ダッシュ判定 Aキー
            if (Input.GetKeyDown(KeyCode.A))
            {
                if (Time.time - lastATime <= doubleTapThreshold)
                {
                    isDashing = true;
                    activeDashKey = KeyCode.None;
                    activeDashKey = KeyCode.A;
                    currentSpeed = dashSpeed;
                    //Debug.Log("左ダッシュ開始！");
                }
                lastATime = Time.time;
            }

            if (Input.GetKeyDown(KeyCode.W))
            {
                if (Time.time - lastWTime <= doubleTapThreshold)
                {
                    isDashing = true;
                    activeDashKey = KeyCode.None;
                    activeDashKey = KeyCode.W;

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
                lastWTime = Time.time;
            }
        }
    }





    private void OnTriggerStay2D(Collider2D collision)
    {
        
        if (isStopped && ((1 << collision.gameObject.layer) & groundLayer) != 0)
        {
            rbody.linearVelocity = new Vector2(0f, rbody.linearVelocity.y);
        }

        Player2PController p2Script = collision.gameObject.GetComponent<Player2PController>();

        if (collision.gameObject.layer == LayerMask.NameToLayer("Player_2") && goattack_1P == true)
        {
            Debug.Log("test");




            if (normal == true && hasGrown == true && aerial_attack == false)
            {
                if (collision.TryGetComponent<attack_2P>(out var ToDamage))
                {
                    ToDamage.ToDamage_2P(attack_powar);
                    //Debug.Log("ダメージ成功");
                    play_SE.PlayOneShot(normal_SE);
                    goattack_1P = false;
                    normal = false;
                }
            }

            else if (normal == true && hasGrown == false)
            {
                if (collision.TryGetComponent<attack_2P>(out var ToDamage))
                {
                    ToDamage.ToDamage_2P_baby(attack_powar);
                    //Debug.Log("ダメージ成功");
                    play_SE.PlayOneShot(normal_SE);
                    goattack_1P = false;
                    normal = false;

                }
            }

            else if (aerial_attack == true && hasGrown == true)
            {
                if (collision.TryGetComponent<attack_2P>(out var ToDamage))
                {
                    ToDamage.ToDamage_2P_baby(airNattack_powar);
                    Debug.Log("落下ダメージ成功");
                    play_SE.PlayOneShot(Stomp_SE);
                    goattack_1P = false;
                    aerial_attack = false;

                }
            }
            else if (aerial_attack == true && hasGrown == false)
            {
                if (collision.TryGetComponent<attack_2P>(out var ToDamage))
                {
                    ToDamage.ToDamage_2P(airNattack_powar);
                    Debug.Log("落下ダメージ成功");
                    play_SE.PlayOneShot(Stomp_SE);
                    goattack_1P = false;
                    aerial_attack = false;

                }
            }

        }
        else
        {
            goattack_1P = false;
            //Debug.Log("敵が見つかりませんでした。");
        }
        // --- ノックバック処理は確率に関係なく毎回行う場合 ---
        //float directionX = collision.transform.position.x - transform.position.x;
        //float knockbackDirection = directionX > 0 ? 1f : -1f;

        //if (p2Script != null)
        //    p2Script.ApplyKnockback(knockbackDirection, knockbackForce, knockbackUpForce, knockbackDuration, landStunDuration, invincibleDuration);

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

        goattack_1P = false;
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
        goattack_1P = false;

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

    public void OnAttackInputPressed()
    {
        // 操作不能（スタン中など）なら入力を受け付けない
        if (isStopped) return;

        if (onGround)
        {
            // 地上にいるときは通常攻撃
            goattack_1P = true;
            Debug.Log("地上通常攻撃");
        }
        else if (gofry == true)
        {
            // 空中にいるときは、Wキーが押されていても無視して落下攻撃を発動
            isStopped = true; // 落下中は通常の左右移動やジャンプを受け付けない
            goJump = false;   // 空中でのジャンプ予約を強制クリア
            gofry = false;
            Debug.Log("空中落下攻撃");
        }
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

        currentSpeed = baseSpeed * slowMultiplier;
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