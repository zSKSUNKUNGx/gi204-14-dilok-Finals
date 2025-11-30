using UnityEngine;

public class poopDamage : MonoBehaviour
{
    public float damage = 10f;   // ปรับตามชนิดสิ่งกีดขวาง

    // เวลา player ชน
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerHP p = collision.GetComponent<PlayerHP>();
        if (p != null)
        {
            p.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
