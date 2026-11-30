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
            moveDirection * moveSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            Debug.Log("敵に糸が当たった！");

            // 1Pに当たったか確認
            PlayerController p1 =
                other.GetComponentInParent<PlayerController>();

           /* if (p1 != null)
            {
                p1.ApplySlow(slowRate, slowDuration);
            }
            else
            {
                // 2Pに当たったか確認
                PlayerController_2P p2 =
                    other.GetComponentInParent<PlayerController_2P>();

                if (p2 != null)
                {
                    p2.ApplySlow(slowRate, slowDuration);
                }
            }*/

            Destroy(gameObject);
        }
    }
}