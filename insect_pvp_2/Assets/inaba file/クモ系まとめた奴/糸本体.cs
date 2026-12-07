using UnityEngine;

public class WebProjectile_3P : MonoBehaviour
{
    [Header("糸の設定")]
    public float moveSpeed = 8.0f;

    [Header("敵のレイヤー")]
    public LayerMask enemyLayer;

    [Header("消滅設定")]
    public float destroyTime = 3.0f;

    [Header("速度低下設定")]
    [Range(0f, 1f)]
    public float slowRate = 0.5f;

    public float slowDuration = 3.0f;

    private Vector2 moveDirection;

    void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    public void SetDirection(Vector2 direction)
    {
        moveDirection = direction.normalized;
    }

    void Update()
    {
        transform.Translate(
            moveDirection * -moveSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            Debug.Log("敵に糸が当たった！");

            // 1Pに当たったか確認
            Player1PController_kumo p1_kumo =
                other.GetComponentInParent<Player1PController_kumo>();

            if (p1_kumo != null)
            {
                p1_kumo.ApplySlow(slowRate, slowDuration);
            }

            // 2Pに当たったか確認
            Player2PController_kumo p2_kumo =
                other.GetComponentInParent<Player2PController_kumo>();

            if(p2_kumo != null)
            {
               

                if (p2_kumo != null)
                {
                    p2_kumo.ApplySlow(slowRate, slowDuration);
                }
            }


            // 1Pに当たったか確認
            PlayerController p1_kabuto =
                other.GetComponentInParent<PlayerController>();

            if (p1_kabuto != null)
            {
                p1_kabuto.ApplySlow(slowRate, slowDuration);
            }

            // 2Pに当たったか確認
            Player2PController p2_kabuto =
                other.GetComponentInParent<Player2PController>();

            if (p2_kabuto != null)
            {


                if (p2_kabuto != null)
                {
                    p2_kabuto.ApplySlow(slowRate, slowDuration);
                }
            }

            // 1Pに当たったか確認
            Player1PController_kamakiri p1_kama =
                other.GetComponentInParent<Player1PController_kamakiri>();

            if (p1_kama != null)
            {
                p1_kama.ApplySlow(slowRate, slowDuration);
            }

            // 2Pに当たったか確認
            Player2PController_kamakiri p2_kama =
                other.GetComponentInParent<Player2PController_kamakiri>();

            if (p2_kama != null)
            {


                if (p2_kama != null)
                {
                    p2_kama.ApplySlow(slowRate, slowDuration);
                }
            }

            // 1Pに当たったか確認
            Player1PController_kuwagata p1_kuwa =
                other.GetComponentInParent<Player1PController_kuwagata>();

            if (p1_kuwa != null)
            {
                p1_kuwa.ApplySlow(slowRate, slowDuration);
            }

            // 2Pに当たったか確認
            Player2PController_kuwagata p2_kuwa =
                other.GetComponentInParent<Player2PController_kuwagata>();

            if (p2_kuwa != null)
            {


                if (p2_kuwa != null)
                {
                    p2_kuwa.ApplySlow(slowRate, slowDuration);
                }
            }

            // 1Pに当たったか確認
            Player1PController_hati p1_hati =
                other.GetComponentInParent<Player1PController_hati>();

            if (p1_hati != null)
            {
                p1_hati.ApplySlow(slowRate, slowDuration);
            }

            // 2Pに当たったか確認
            Player2PController_hati p2_hati =
                other.GetComponentInParent<Player2PController_hati>();

            if (p2_hati != null)
            {


                if (p2_hati != null)
                {
                    p2_hati.ApplySlow(slowRate, slowDuration);
                }
            }

            // 1Pに当たったか確認
            Player1PController_batta p1_batta =
                other.GetComponentInParent<Player1PController_batta>();

            if (p1_batta != null)
            {
                p1_batta.ApplySlow(slowRate, slowDuration);
            }

            // 2Pに当たったか確認
            Player2PController_batta p2_batta =
                other.GetComponentInParent<Player2PController_batta>();

            if (p2_batta != null)
            {


                if (p2_batta != null)
                {
                    p2_batta.ApplySlow(slowRate, slowDuration);
                }
            }
            Destroy(gameObject);
        }
    }
}