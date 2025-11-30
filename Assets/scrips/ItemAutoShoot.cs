using UnityEngine;

public class ItemAutoShoot : MonoBehaviour
{
    [Header("Bullet Settings")]
    public GameObject bulletPrefab;
    public Transform shootPoint;

    [Header("Damage Range")]
    public float minDamage = 10f;
    public float maxDamage = 50f;

    [Header("Target (ลาก Player มาใส่)")]
    public LivingEntity target;

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            Shoot();
            Destroy(gameObject);
        }
    }

    void Shoot()
    {
        GameObject b = Instantiate(bulletPrefab, shootPoint.position, Quaternion.identity);

        BulletDamage bd = b.GetComponent<BulletDamage>();
        bd.damage = Random.Range(minDamage, maxDamage);

        // ส่ง target ให้กระสุน
        bd.target = target;
    }
}
