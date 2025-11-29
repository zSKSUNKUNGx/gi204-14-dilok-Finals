using UnityEngine;

public class Enemy : LivingEntity
{
    [Header("UI Health Bar")]
    public HealthBarController hpUI;

    protected override void Start()
    {
        maxHP = 200f;  // เลือด Enemy
        base.Start();

        if (hpUI != null)
            OnHealthChanged += hpUI.SetHP;
        else
            Debug.LogWarning("Enemy hpUI not assigned!");
    }

    void Update()
    {
      
    }

    // เรียกเมื่อโดนโจมตี
    public void GetHit(float amount)
    {
        TakeDamage(amount);
    }
}
