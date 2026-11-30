//using Unity.VisualScripting;
//using UnityEngine;
//using System.Collections; // コルーチンを使うために必要

//public class WASD_1P : MonoBehaviour
//{
//    // カウントダウンスクリプトを参照するための変数
//    [SerializeField] private Countdown countdownScript;
//    Rigidbody2D rbody;          // Rigidbody2D型の変数
//    float axisH = 0.0f;         // 入力
//    public float speed = 3.0f;  // 移動速度
//    public float jump = 9.0f;   // ジャンプ力
//    public LayerMask groundLayer;// 着地できるレイヤー
//    public bool goJump = false;        // ジャンプ開始フラグ
//    public bool onGround = false;      // 地面フラグ
//    public float attack_powar = 5.0f;       // 攻撃力
//    public float HP_1P = 100.0f;               // HP
//    bool goattack_1P = false;                  // 攻撃開始フラグ
//    public float attack_cooltime = 60.0f;    // 攻撃クールタイム
//    public bool canattack = true;

//    [Header("ダッシュ設定")]
//    public float dashSpeed = 6.0f;             // ダッシュ時の移動速度
//    public float doubleTapThreshold = 0.3f;    // 連打を許容する時間（秒）
//    private float currentSpeed;                // 現在の適用速度
//    public bool isGrabSlowed = false;          // 掴み中かどうか
//    public float grabSlowAmount = 2.5f;        // 掴み中の速度低下量
//    private bool isDashing = false;            // ダッシュ中フラグ
//    private float lastDTime = 0f;              // Dキーの前回タップ時間
//    private float lastATime = 0f;              // Aキーの前回タップ時間
//    private KeyCode activeDashKey = KeyCode.None; // ダッシュを維持しているキー

//    [Header("成長タイマー設定")]
//    public float growthTimer = 6.0f;          // 成長までの時間
//    private bool hasGrown = false;             //すでに成長したかどうかのフラグ

//    [Header("ノックバック・スタン設定")]
//    public bool isStopped = false;             // スタン中フラグ
//    public bool isInvincible = false;          // 無敵時間フラグ
//    private bool hasLandedDuringKnockback = false; // ノックバック中の着地フラグ

//    [Header("落下攻撃設定")]
//    public float diveSpeedX = 8.0f;            // 落下攻撃の横突進速度
//    public float diveSpeedY = 12.0f;           // 落下攻撃の縦急降下速度
//    public float diveRecoveryTime = 0.4f;      // 着地時の硬直時間（秒）
//    public bool isDiving = false;              // 落下攻撃中フラグ

//    public float diveBounceForceX = 4.0f;      // 敵を踏んだあとに後ろに下がる強さ
//    public float diveBounceForceY = 6.0f;      // 敵を踏んだあとに上に跳ね上がる強さ


//    // 継続ダメージ用の管理変数
//    private Coroutine dotCoroutine;

//    // クモの糸による速度低下
//    private Coroutine slowCoroutine;
//    private float slowMultiplier = 1.0f;
//    void Start()
//    {
//        // Rigidbody2Dをとってくる
//        rbody = this.GetComponent<Rigidbody2D>();
//        currentSpeed = speed; // 初期速度は通常速度
//    }

//    // Update is called once per frame
//    void Update()
//    {
//        // もしゲームが開始されていなければ、これ以降の移動処理を実行しない
//        if (countdownScript != null && !countdownScript.isGameActive)
//        {
//            return;
//        }

//        // CharacterManagerがSetActive(false)にしている間は、このUpdate自体が実行されないため自動的にタイマーが止まります
//        if (!hasGrown)
//        {
//            growthTimer -= Time.deltaTime; // 毎フレーム時間を引いていく
//            if (growthTimer <= 0f)
//            {
//                growth();
//            }
//        }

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

//        // 落下攻撃中に着地した場合の検知
//        if (isDiving && onGround)
//        {
//            StartCoroutine(DiveLandRoutine());
//        }

//        // 操作不能中は以下の入力処理を行わない
//        if (isStopped)
//        {
//            axisH = 0f;
//            return;
//        }

//        // --- ジャンプの入力チェックのみUpdateで行う ---
//        if (onGround)
//        {
//            if (Input.GetKey(KeyCode.W))
//            {
//                goJump = true;
//            }
//        }

//        // 落下攻撃中はこれ以降のダッシュや移動入力をスキップ
//        if (isDiving) return;

//        // --- ダッシュの入力チェック ---
//        HandleDashInput();
//        // A,Dの入力をチェックする
//        if (Input.GetKey(KeyCode.A))
//        {
//            axisH = -1.0f;
//        }
//        else if (Input.GetKey(KeyCode.D))
//        {
//            axisH = 1.0f;
//        }
//        else
//        {
//            axisH = 0.0f;
//        }

//        //向き変更時にサイズがリセットされないように現在のスケールを維持
//        Vector3 currentScale = transform.localScale;

//        if (axisH > 0.0f)
//        {
//            // 右移動（元のコードの仕様に合わせてXをマイナスに反転）
//            transform.localScale = new Vector3(-Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
//        }
//        else if (axisH < 0.0f)
//        {
//            // 左移動
//            transform.localScale = new Vector3(Mathf.Abs(currentScale.x), currentScale.y, currentScale.z);
//        }
//    }

//        void FixedUpdate()
//    {
//        // 落下攻撃中の物理移動処理
//        if (isDiving)
//        {
//            // 仕様に合わせる：localScale.xがマイナスなら右向き、プラスなら左向き
//            // localScale.xの符号を反転させることで、向いている方向に正しく突っ込みます
//            float direction = -Mathf.Sign(transform.localScale.x);
//            rbody.linearVelocity = new Vector2(direction * diveSpeedX, -diveSpeedY);
//            return;
//        }

//        // 操作不能（ノックバック・スタン・着地硬直）中は、移動入力をRigidBodyに適用しない
//        if (isStopped) return;

//        if (onGround || axisH != 0)  // 地面の上or速度が0ではない
//        {
//            // 速度を更新する
//            rbody.linearVelocity = new Vector2(axisH * currentSpeed, rbody.linearVelocity.y);
//        }
//        if (goJump && onGround)      // 地面の上でジャンプキーが押された
//        {
//            // ジャンプさせる
//            Vector2 jumpPw = new Vector2(0, jump);          // ジャンプさせるベクトルを作る
//            rbody.AddForce(jumpPw, ForceMode2D.Impulse);    // 瞬間的な力を加える
//            goJump = false;                                 // ジャンプフラグを下す 
//        }
//    }

//    // 落下攻撃の着地＆硬直コルーチン
//    private IEnumerator DiveLandRoutine()
//    {
//        isDiving = false;

//        // 着地した瞬間に速度を完全にゼロにして、跳ね返りを徹底防止
//        rbody.linearVelocity = Vector2.zero;
//        rbody.angularVelocity = 0f;

//        // 硬直時間のカウント開始
//        yield return new WaitForSeconds(diveRecoveryTime);

//        // 硬直終了、操作可能に戻す
//        isStopped = false;
//    }

//    // ダッシュの開始と終了を管理するメソッド
//    void HandleDashInput()
//    {
//        if (isDashing)
//        {
//            // ダッシュのトリガーになったキーが離されたら通常速度に戻す
//            if (Input.GetKeyUp(activeDashKey))
//            {
//                isDashing = false;
//                activeDashKey = KeyCode.None;
//                UpdateCurrentSpeed();
//                Debug.Log("通常移動に戻りました");
//            }
//        }
//        else
//        {
//            // 右ダッシュ判定 Dキー
//            if (Input.GetKeyDown(KeyCode.D))
//            {
//                if (Time.time - lastDTime <= doubleTapThreshold)
//                {
//                    isDashing = true;
//                    activeDashKey = KeyCode.None; // 直後のバグ防止に一旦クリア
//                    activeDashKey = KeyCode.D;
//                    UpdateCurrentSpeed();
//                    Debug.Log("右ダッシュ開始！");
//                }
//                lastDTime = Time.time;
//            }

//            // 左ダッシュ判定 Aキー
//            if (Input.GetKeyDown(KeyCode.A))
//            {
//                if (Time.time - lastATime <= doubleTapThreshold)
//                {
//                    isDashing = true;
//                    activeDashKey = KeyCode.None;
//                    activeDashKey = KeyCode.A;
//                    UpdateCurrentSpeed();
//                    Debug.Log("左ダッシュ開始！");
//                }
//                lastATime = Time.time;
//            }
//        }
//    }

//    private void OnTriggerStay2D(Collider2D collision)
//    {
//        if (collision.gameObject.tag == "2P" && goattack_1P == true)
//        {
//            Debug.Log("HP減少");

//            if (HP_1P <= 0)
//            {
//                GameObject[] objects = GameObject.FindGameObjectsWithTag("2P");
//                foreach (GameObject obj in objects)
//                {
//                    Debug.Log("削除");
//                    Destroy(gameObject);
//                }
//            }
//            goattack_1P = false;
//        }
//    }
//    public void TakeDamage(int damage)
//    {
//    }

//    // OnDisableで消した（非アクティブになった）ときに反応する
//    void OnDisable()
//    {
//        // ダッシュ状態を完全にリセット
//        isDashing = false;
//        activeDashKey = KeyCode.None;
//        currentSpeed = speed; // 通常速度に戻す
//        isDiving = false;     // 落下フラグもリセット
//        Debug.Log("通常移動に戻りました");
//    }

//    void growth()
//    {
//        hasGrown = true; // 成長フラグを立てて、何度も大きくならないようにする
//        Debug.Log("成長！でかくなります");

//        //現在の左右の向きを維持したまま、サイズだけでかくする
//        float directionX = Mathf.Sign(transform.localScale.x); // 現在の向き（1か-1）を取得
//        transform.localScale = new Vector3(1.5f * directionX, 1.5f, 1.5f);
//    }

//    // 2Pから呼び出される継続ダメージの受付メソッド
//    public void ApplyDoT(int damagePerTick, float interval, int tickCount)
//    {
//        //すでに毒状態（コルーチンが実行中）なら、新しい付与を無視する
//        if (dotCoroutine != null)
//        {
//            Debug.Log("毒付与無し");
//            return;
//        }

//        // 毒がついていない時だけ、新しくコルーチンを開始する
//        dotCoroutine = StartCoroutine(DoTLoop(damagePerTick, interval, tickCount));
//    }

//    // 継続ダメージの内部処理（HP_1Pを減らす）
//    private IEnumerator DoTLoop(int damage, float interval, int ticks)
//    {
//        for (int i = 0; i < ticks; i++)
//        {
//            yield return new WaitForSeconds(interval);

//            HP_1P -= damage; // 1PのHPを減少させる
//            Debug.Log($"継続ダメージ: {damage} 。残りHP_1P: {HP_1P}");

//            if (HP_1P <= 0)
//            {
//                Debug.Log("die");
//                // 死亡した場合はこれ以上ダメージ処理をしないようにループを抜ける
//                break;
//            }
//        }

//        // すべてのTickが終わるか、途中でループを抜けたら変数を初期化
//        dotCoroutine = null;
//    }

//    // 2Pから呼び出されるノックバックの受付メソッド
//    public void ApplyKnockback(float directionX, float forceX, float forceY, float duration, float stunDur, float invincDur)
//    {
//        // 自分がすでに操作不能、または無敵時間中ならノックバックを無視する
//        if (!isStopped && !isInvincible)
//        {
//            // 落下攻撃中にノックバックを食らった場合は、落下攻撃状態を強制解除
//            if (isDiving) isDiving = false;
//            StartCoroutine(KnockbackRoutine(directionX, forceX, forceY, duration, stunDur, invincDur));
//        }
//    }

//    // ノックバックして一定時間操作不能＆傾けるコルーチン
//    private IEnumerator KnockbackRoutine(float directionX, float forceX, float forceY, float duration, float stunDur, float invincDur)
//    {
//        isStopped = true;
//        hasLandedDuringKnockback = false; // 着地フラグをリセット
//        axisH = 0f;
//        goJump = false;
//        goattack_1P = false;
//        // 初期ノックバック（上向きと横向きに弾き飛ばす）
//        rbody.linearVelocity = Vector2.zero;
//        Vector2 force = new Vector2(directionX * forceX, forceY);
//        rbody.AddForce(force, ForceMode2D.Impulse);
//        // プレイヤーの画像をZ軸を中心に45度傾ける
//        transform.rotation = Quaternion.Euler(0, 0, 45f);
//        // 地面に着地するか、通常の空中ノックバック時間が終わるまでループ待機
//        float timer = 0f;
//        while (timer < duration && !hasLandedDuringKnockback)
//        {
//            timer += Time.deltaTime;
//            yield return null;
//        }
//        // もし上のループが「着地」によって抜けた場合
//        if (hasLandedDuringKnockback)
//        {
//            // 着地後の硬直カウント開始
//            yield return new WaitForSeconds(stunDur);
//        }
//        // プレイヤーの角度を 0度（元通り）に戻す
//        transform.rotation = Quaternion.Euler(0, 0, 0);
//        isStopped = false; // 操作を再開
//                           // スタンから復帰した直後に無敵時間を開始する
//        StartCoroutine(InvincibleRoutine(invincDur));
//    }
//    // 一定時間スタン（ノックバック）が効かなくなるコルーチン
//    private IEnumerator InvincibleRoutine(float invincDur)
//    {
//        isInvincible = true;
//        Debug.Log("スタン無効");
//        yield return new WaitForSeconds(invincDur);
//        isInvincible = false;
//        Debug.Log("スタン有効");
//    }
//    // ノックバック中の着地検知
//    private void OnCollisionEnter2D(Collision2D other)
//    {
//        //落下攻撃中に敵当たった場合
//        if (isDiving && (other.gameObject.CompareTag("Enemy") || other.gameObject.layer == LayerMask.NameToLayer("enemy")))
//        {
//            float currentDirX = -Mathf.Sign(transform.localScale.x);

//            PlayerController_2P p2Script = other.gameObject.GetComponent<PlayerController_2P>();
//            if (p2Script != null)
//            {
//                // 1Pの向き（currentDirX）と同じ方向へ2Pを吹き飛ばす
//                float launchDirection = currentDirX;

//                // 吹き飛ばす横の力、浮かせる縦の力、着地後の硬直秒数
//                p2Script.ApplyDiveHitKnockback(launchDirection);

//                // 踏みつけ成功時に2PのHPを減らす処理
//                p2Script.HP_2P -= attack_powar;
//                Debug.Log($"2Pに落下攻撃ヒット残りHP: {p2Script.HP_2P}");
//            }

//            isDiving = false;
//            isStopped = false;

//            // ぶつかった瞬間の速度を一度完全にリセット
//            rbody.linearVelocity = Vector2.zero;

//            // 跳ね返る方向は、進んでいた方向（currentDirX）の「逆」
//            float bounceDirection = -currentDirX;

//            Vector2 bounceVector = new Vector2(bounceDirection * diveBounceForceX, diveBounceForceY);
//            rbody.AddForce(bounceVector, ForceMode2D.Impulse);

//            return;

//        }

//        // 既存のノックバック中の着地判定
//        if (isStopped && !hasLandedDuringKnockback && ((1 << other.gameObject.layer) & groundLayer) != 0)
//        {
//            hasLandedDuringKnockback = true;
//            rbody.linearVelocity = new Vector2(0f, rbody.linearVelocity.y);
//        }
//    }

//    //TapOrHoldExampleから短押しされた時に呼び出されるメソッド
//    public void OnAttackInputPressed()
//    {
//        // 操作不能（スタン中など）なら入力を受け付けない
//        if (isStopped && !isDiving) return;

//        if (onGround)
//        {
//            // 地上にいるときは通常攻撃
//            goattack_1P = true;
//            Debug.Log("地上通常攻撃");
//        }
//        else
//        {
//            // 空中にいるときは、Wキーが押されていても無視して落下攻撃を発動
//            isDiving = true;
//            isStopped = true; // 落下中は通常の左右移動やジャンプを受け付けない
//            goJump = false;   // 空中でのジャンプ予約を強制クリア
//            Debug.Log("空中落下攻撃");
//        }
//    }

//    // 移動速度を更新する
//    public void SetMoveSpeed(float newSpeed)
//    {
//        speed = newSpeed;
//        UpdateCurrentSpeed();
//    }

//    // 現在の状態に合わせて移動速度を更新する
//    private void UpdateCurrentSpeed()
//    {
//        float baseSpeed = isDashing ? dashSpeed : speed;

//        if (isGrabSlowed)
//        {
//            baseSpeed = Mathf.Max(0f, baseSpeed - grabSlowAmount);
//        }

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

//    private IEnumerator SlowRoutine(float duration)
//    {
//        UpdateCurrentSpeed();

//        Debug.Log("1P：糸に当たって速度低下");

//        yield return new WaitForSeconds(duration);

//        slowMultiplier = 1.0f;
//        UpdateCurrentSpeed();

//        slowCoroutine = null;

//        Debug.Log("1P：速度低下終了");
//    }
//}