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
            else
            {
                // 2Pに当たったか確認
                Player2PController_kumo p2 =
                    other.GetComponentInParent<Player2PController_kumo>();

                if (p2 != null)
                {
                    p2.ApplySlow(slowRate, slowDuration);
                }
            }

            Destroy(gameObject);
        }
    }
}