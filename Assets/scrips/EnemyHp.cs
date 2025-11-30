using UnityEngine;

public class Enemy : LivingEntity
{
    [Header("UI Health Bar")]
    public HealthBarController hpUI;

    [Header("Death UI (optional)")]
    public GameObject enemyDeadUI;

    protected override void Start()
    {
        maxHP = 200f;
        base.Start();

        if (hpUI != null)
            OnHealthChanged += hpUI.SetHP;

        // เมื่อศัตรูตาย → เรียก EnemyDied()
        OnDie += EnemyDied;
    }

    void Update()
    {
        // ปุ่ม K → ใช้เทสดาเมจ
        if (Input.GetKeyDown(KeyCode.K))
        {
            Debug.Log("DEBUG: Enemy takes 20 damage");
            TakeDamage(20);
        }
    }

    public void GetHit(float amount)
    {
        TakeDamage(amount);
    }

    void EnemyDied()
    {
        Debug.Log("ENEMY DIED!");

        if (enemyDeadUI != null)
            enemyDeadUI.SetActive(true);

        // หยุดเวลา (หรือจะลบ enemy ก็ได้)
        Time.timeScale = 0;
    }
}
