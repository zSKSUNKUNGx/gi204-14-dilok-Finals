using UnityEngine;
using UnityEngine.UI;

public class HealthBarController : MonoBehaviour
{
    public Image hpFill;

    public void SetHP(float current, float max)
    {
        hpFill.fillAmount = current / max;
    }
}
