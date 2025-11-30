using UnityEngine;

public class PlayerHP : LivingEntity
{
    [Header("UI References")]
    public HealthBarController hpUI;
    public GameObject playerDeadUI;

    protected override void Start()
    {
        maxHP = 150f;        // ตั้งค่าเลือด player
        base.Start();

        if (hpUI != null)
            OnHealthChanged += hpUI.SetHP;

        // กำหนด event เมื่อตาย
        OnDie += PlayerDied;
    }

    void PlayerDied()
    {
        Debug.Log("PLAYER DIED!");

        if (playerDeadUI != null)
            playerDeadUI.SetActive(true);

        Time.timeScale = 0;  // หยุดเกม
    }
}
