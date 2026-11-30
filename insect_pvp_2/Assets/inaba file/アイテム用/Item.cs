using UnityEngine;

public class Item : MonoBehaviour
{

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // collision.gameObject ‚Å‚Ô‚Â‚©‚Á‚½‘Šè‚Ìî•ñ‚ğæ“¾‚·‚é
        if (collision.gameObject.CompareTag("1P"))
        {
            PlayerController player = collision.gameObject.GetComponent<PlayerController>();
            if (player != null)
            { 
                player.growthTimer = 0;
            }

            // ƒAƒCƒeƒ€‚ğÁ–Å‚³‚¹‚é
            Destroy(gameObject);
        }
        else if (collision.gameObject.CompareTag("2P"))
        {
            Player2PController player = collision.gameObject.GetComponent<Player2PController>();
            if (player != null)
            {
                player.growthTimer = 0;
            }
            Destroy(gameObject);
        }
    }
}
