using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject startMenuUI;   // หน้า UI Start
    public GameObject winUI;
    public GameObject loseUI;

    void Start()
    {
        ShowStartMenu();
    }

    // ========= เริ่มเกม =========
    public void StartGame()
    {
        if (startMenuUI != null)
            startMenuUI.SetActive(false);

        Time.timeScale = 1;
    }

    // ========= รีเกมทั้งฉาก =========
    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // ========= กลับหน้า Start =========
    public void GoToMainMenu()
    {
        // แสดง UI Start
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        ShowStartMenu();

        // ซ่อนปุ่มแพ้/ชนะ
        if (winUI != null) winUI.SetActive(false);
        if (loseUI != null) loseUI.SetActive(false);

        // หยุดเวลา
        Time.timeScale = 0;
        

        // 👉 ถ้าต้องการ reset player/enemy ด้วย ก็ทำในสคริปต์อื่น
        // เช่นให้คุณเขียนฟังก์ชัน Player.ResetState() แล้วเรียกเพิ่มตรงนี้ได้
    }

    // ========= ฟังก์ชันตั้งค่าหน้าเริ่มเกม =========
    private void ShowStartMenu()
    {
        if (startMenuUI != null)
            startMenuUI.SetActive(true);

        Time.timeScale = 0;
    }
}
