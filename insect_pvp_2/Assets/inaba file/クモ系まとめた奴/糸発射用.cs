
using UnityEngine;

public class WebAttack_3P : MonoBehaviour
{
    [Header("糸の設定")]
    public GameObject webPrefab;
    public Transform shootPoint;

    [Header("クールタイム設定")]
    public float coolTime = 2.0f;

    private float nextShootTime = 0f;

    public void ShootWeb()
    {
        // クールタイム中なら発射しない
        if (Time.time < nextShootTime)
        {
            return;
        }

        if (webPrefab == null || shootPoint == null)
        {
            return;
        }

        GameObject web = Instantiate(
            webPrefab,
            shootPoint.position,
            Quaternion.identity
        );

        float direction = transform.localScale.x < 0 ? 1f : -1f;

        WebProjectile_3P projectile =
            web.GetComponent<WebProjectile_3P>();

        if (projectile != null)
        {
            projectile.SetDirection(new Vector2(direction, 0));
        }

        // 次に発射できる時間を設定
        nextShootTime = Time.time + coolTime;

        Debug.Log("クールタイム開始");
    }
}
