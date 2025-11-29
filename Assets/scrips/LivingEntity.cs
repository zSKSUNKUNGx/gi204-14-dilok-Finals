using UnityEngine;

public abstract class LivingEntity : MonoBehaviour
{
    public float maxHP = 100f;
    protected float currentHP;

    // ส่งค่าไปอัปเดต UI (currentHP, maxHP)
    public System.Action<float, float> OnHealthChanged;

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

    }

}
