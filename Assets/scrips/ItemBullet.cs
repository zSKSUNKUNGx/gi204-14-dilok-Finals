using UnityEngine;

public class BulletDamage : MonoBehaviour
{
    [Header("ลาก Target (Enemy) มาใส่ตรงนี้")]
    public LivingEntity target;    // ลากมาด้วยมือใน Inspector

    [Header("Bullet Settings")]
    public float speed = 12f;
    public float damage = 10f;

    void Update()
    {
        // ไม่มีเป้าหมาย = ไม่ทำอะไร
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        // เดินไปหาเป้าหมาย
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.transform.position,
            speed * Time.deltaTime
        );

        // ถ้าชนเป้าหมาย
        if (Vector3.Distance(transform.position, target.transform.position) < 0.1f)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
