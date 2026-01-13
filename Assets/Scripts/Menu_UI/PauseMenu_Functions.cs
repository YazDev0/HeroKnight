using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu_Functions : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] GameObject pauseMenu;

    [Header("State Management")]
    public ResultScreen_Functions resultScreenRef; // المرجع لشاشة النتائج
    private bool isGamePaused = false;
    private bool canPause = true;

    void Start()
    {
        // إخفاء القائمة عند البدء
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
        }

        // البحث عن ResultScreen إذا لم يُعيّن
        if (resultScreenRef == null)
        {
            resultScreenRef = FindObjectOfType<ResultScreen_Functions>();
        }

        // تأكد من أن الوقت يعمل
        Time.timeScale = 1;
    }

    void Update()
    {
        // تحديث حالة الإيقاف بناءً على شاشة النتائج
        UpdatePauseState();

        // معالجة زر ESC
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            HandlePauseInput();
        }
    }

    void UpdatePauseState()
    {
        // إذا شاشة النتائج مفعلة، لا يمكن الإيقاف
        if (resultScreenRef != null && resultScreenRef.resultScreenActive)
        {
            canPause = false;

            // إذا القائمة مفتوحة، أقفلها
            if (pauseMenu != null && pauseMenu.activeSelf)
            {
                ForceResume();
            }
        }
        else
        {
            canPause = true;
        }
    }

    void HandlePauseInput()
    {
        // إذا ما ينفع نوقف، اخرج
        if (!canPause)
        {
            Debug.Log("⛔ Cannot pause: Result screen is active");
            return;
        }

        // تبديل حالة الإيقاف
        if (isGamePaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Pause()
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0;
            isGamePaused = true;
            Debug.Log("⏸️ Game Paused");
        }
    }

    public void Resume()
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
            Time.timeScale = 1;
            isGamePaused = false;
            Debug.Log("▶️ Game Resumed");
        }
    }

    void ForceResume()
    {
        if (pauseMenu != null)
        {
            pauseMenu.SetActive(false);
            Time.timeScale = 0; // ⚠️ ابق الوقت متوقف لأن شاشة النتائج مفعلة
            isGamePaused = false;
            Debug.Log("🔄 Force closed pause menu (result screen active)");
        }
    }

    public void Home()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Main Menu");
    }

    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // دالة للاختبار
    public void TestPauseState()
    {
        Debug.Log($"=== PAUSE STATE ===");
        Debug.Log($"Can Pause: {canPause}");
        Debug.Log($"Is Paused: {isGamePaused}");
        Debug.Log($"Result Screen Ref: {(resultScreenRef != null ? "Found" : "NULL")}");

        if (resultScreenRef != null)
        {
            Debug.Log($"Result Screen Active: {resultScreenRef.resultScreenActive}");
        }
    }
}