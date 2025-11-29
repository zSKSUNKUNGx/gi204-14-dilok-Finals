using UnityEngine;

public class PlayerHP : LivingEntity
{
    public HealthBarController hpUI;

    protected override void Start()
    {
        maxHP = 150f;
        base.Start();

        if (hpUI != null)
            OnHealthChanged += hpUI.SetHP;
    }

    void Update()
    {
        
    }
}
