using UnityEngine;

public abstract class LivingEntity : MonoBehaviour
{
    public float maxHP = 100f;
    protected float currentHP;

    // ส่งค่าไป UI
    public System.Action<float, float> OnHealthChanged;

    // Event เมื่อ entity ตาย
    public System.Action OnDie;

    protected virtual void Start()
    {
        currentHP = maxHP;
        OnHealthChanged?.Invoke(currentHP, maxHP);
    }

    public virtual void TakeDamage(float amount)
    {
        currentHP -= amount;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        Debug.Log($"TakeDamage: {amount}, HP now = {currentHP}");

        OnHealthChanged?.Invoke(currentHP, maxHP);

        // ถ้าตาย
        if (currentHP <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        Debug.Log($"{gameObject.name} Died!");

        OnDie?.Invoke();   // ยิง event ให้คลาสลูก
    }
}
