using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startMenuUI;   // หน้าเมนู

    void Start()
    {
        // เปิดหน้าเมนู
        startMenuUI.SetActive(true);

        // หยุดเวลาเพื่อให้เกมไม่รัน
        Time.timeScale = 0;
    }

    // เรียกตอนกดปุ่ม Start Game
    public void StartGame()
    {
        startMenuUI.SetActive(false);
        Time.timeScale = 1;      // ให้เกมเริ่มเดิน
    }

    // ปุ่มออกเกม
    public void ExitGame()
    {
        Debug.Log("Exit Game");
        Application.Quit();
    }
}
