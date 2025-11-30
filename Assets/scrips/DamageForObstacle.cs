using UnityEngine;

public class DamageOnHit : MonoBehaviour
{
    [Header("Damage Settings")]
    public float damageAmount = 10f;

    [Header("Objects that will receive damage from this hitbox")]
    public LivingEntity[] damageTargets;   // ลาก Player / Enemy มาใส่ได้เลย

    [Header("Objects that will destroy this hitbox on contact")]
    public Transform[] destroyTargets;     // ลาก object ที่ให้ชนแล้วหายมาใส่


    private void OnTriggerEnter2D(Collider2D collision)
    {
        LivingEntity entity = collision.GetComponent<LivingEntity>();

        // --------------------------
        // 1) ทำดาเมจถ้าอยู่ในลิสต์ damageTargets
        // --------------------------
        if (entity != null)
        {
            foreach (var target in damageTargets)
            {
                if (entity == target)
                {
                    entity.TakeDamage(damageAmount);
                    Debug.Log($"{gameObject.name} damaged {entity.name}");
                    break;
                }
            }
        }

        // --------------------------
        // 2) ทำลายตัวเองถ้าโดน object ใน destroyTargets
        // --------------------------
        foreach (var target in destroyTargets)
        {
            if (collision.transform == target)
            {
                Debug.Log($"{gameObject.name} destroyed by {target.name}");
                Destroy(gameObject);
                break;
            }
        }
    }
}
