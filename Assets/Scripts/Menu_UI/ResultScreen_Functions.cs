using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;

public class ResultScreen_Functions : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] GameObject resultScreen;
    [SerializeField] private TextMeshProUGUI timeText;
    [SerializeField] private TextMeshProUGUI resultTitleText;
    [SerializeField] private Image backgroundPanel;
    
    [Header("Buttons")] // ⭐ فصل الأزرار
    [SerializeField] private Button continueButton;   // زر "المستوى التالي" - للفوز فقط
    [SerializeField] private Button retryButton;      // زر "إعادة المحاولة" - للفوز والخسارة
    [SerializeField] private Button homeButton;       // زر "القائمة الرئيسية" - للفوز والخسارة
    
    [Header("State")]
    public bool resultScreenActive = false;
    private bool isVictory = false; // ⭐ تتبع إذا كانت النتيجة فوز
    
    [Header("Win/Lose Settings")]
    [SerializeField] private string winTitle = "VICTORY!";
    [SerializeField] private string loseTitle = "GAME OVER";
    [SerializeField] private Color winColor = Color.yellow;
    [SerializeField] private Color loseColor = Color.red;
    [SerializeField] private Color winBackgroundColor = new Color(0, 0.5f, 0, 0.8f);
    [SerializeField] private Color loseBackgroundColor = new Color(0.5f, 0, 0, 0.8f);
    
    [Header("Audio")]
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;
    
    private AudioSource audioSource;
    
    void Start()
    {
        // إخفاء الشاشة عند البدء
        if (resultScreen != null)
        {
            resultScreen.SetActive(false);
        }
        
        // إعداد AudioSource
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // ⭐ إخفاء زر Continue افتراضياً
        if (continueButton != null)
        {
            continueButton.gameObject.SetActive(false);
        }
    }
    
    // ⭐⭐ دالة لعرض شاشة Game Over ⭐⭐
    public void ShowGameOverScreen()
    {
        if (resultScreen != null)
        {
            resultScreenActive = true;
            isVictory = false; // ⭐ هذه خسارة
            
            // إيقاف المؤقت إذا موجود
            if (LevelTimer.Instance != null)
            {
                LevelTimer.Instance.StopTimer();
            }
            
            // إظهار الشاشة
            resultScreen.SetActive(true);
            
            // تعيين عنوان وخلفية Game Over
            if (resultTitleText != null)
            {
                resultTitleText.text = loseTitle;
                resultTitleText.color = loseColor;
            }
            
            if (backgroundPanel != null)
            {
                backgroundPanel.color = loseBackgroundColor;
            }
            
            // ⭐⭐⭐ إعداد الأزرار للـGame Over ⭐⭐⭐
            SetupButtonsForGameOver();
            
            // تشغيل صوت Game Over
            if (loseSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(loseSound);
            }
            
            // تحديث الوقت
            UpdateTimeText();
            
            // إيقاف الوقت
            Time.timeScale = 0;
            
            Debug.Log("💀 Game Over screen shown - Continue button HIDDEN");
        }
    }
    
    // ⭐⭐ دالة لعرض شاشة الفوز ⭐⭐
    public void ShowVictoryScreen()
    {
        if (resultScreen != null)
        {
            resultScreenActive = true;
            isVictory = true; // ⭐ هذه فوز
            
            // إيقاف المؤقت إذا موجود
            if (LevelTimer.Instance != null)
            {
                LevelTimer.Instance.StopTimer();
            }
            
            // إظهار الشاشة
            resultScreen.SetActive(true);
            
            // تعيين عنوان وخلفية الفوز
            if (resultTitleText != null)
            {
                resultTitleText.text = winTitle;
                resultTitleText.color = winColor;
            }
            
            if (backgroundPanel != null)
            {
                backgroundPanel.color = winBackgroundColor;
            }
            
            // ⭐⭐⭐ إعداد الأزرار للفوز ⭐⭐⭐
            SetupButtonsForVictory();
            
            // تشغيل صوت الفوز
            if (winSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(winSound);
            }
            
            // تحديث الوقت
            UpdateTimeText();
            
            // إيقاف الوقت
            Time.timeScale = 0;
            
            Debug.Log("🏆 Victory screen shown - Continue button VISIBLE");
        }
    }
    
    // ⭐⭐⭐ إعداد الأزرار للفوز ⭐⭐⭐
    void SetupButtonsForVictory()
    {
        // ⭐ زر Continue: يظهر للفوز فقط
        if (continueButton != null)
        {
            continueButton.gameObject.SetActive(true);
            continueButton.interactable = true;
            
            // التحقق إذا يوجد مستوى تالي
            int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
            bool hasNextLevel = nextScene < SceneManager.sceneCountInBuildSettings;
            
            continueButton.interactable = hasNextLevel;
            
            if (!hasNextLevel)
            {
                TextMeshProUGUI continueText = continueButton.GetComponentInChildren<TextMeshProUGUI>();
                if (continueText != null)
                {
                    continueText.text = "NO MORE LEVELS";
                }
            }
        }
        
        // زر Retry: يظهر دائماً
        if (retryButton != null)
        {
            retryButton.gameObject.SetActive(true);
            retryButton.interactable = true;
        }
        
        // زر Home: يظهر دائماً
        if (homeButton != null)
        {
            homeButton.gameObject.SetActive(true);
            homeButton.interactable = true;
        }
    }
    
    // ⭐⭐⭐ إعداد الأزرار للـGame Over ⭐⭐⭐
    void SetupButtonsForGameOver()
    {
        // ⭐ زر Continue: يخفي عند الخسارة
        if (continueButton != null)
        {
            continueButton.gameObject.SetActive(false);
        }
        
        // زر Retry: يظهر للخسارة
        if (retryButton != null)
        {
            retryButton.gameObject.SetActive(true);
            retryButton.interactable = true;
        }
        
        // زر Home: يظهر للخسارة
        if (homeButton != null)
        {
            homeButton.gameObject.SetActive(true);
            homeButton.interactable = true;
        }
    }
    
    // دالة متوافقة مع الكود القديم
    public void ShowResultScreen()
    {
        // الافتراضي: عرض شاشة الفوز
        ShowVictoryScreen();
    }
    
    void UpdateTimeText()
    {
        if (timeText != null && LevelTimer.Instance != null)
        {
            float finalTime = LevelTimer.Instance.GetFinalTime();
            int minutes = Mathf.FloorToInt(finalTime / 60);
            int seconds = Mathf.FloorToInt(finalTime % 60);
            timeText.text = $"{minutes:00}:{seconds:00}";
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            ShowVictoryScreen();
            Debug.Log("Player reached finish!");
        }
    }
    
    // ⭐⭐ دوال الأزرار ⭐⭐
    public void Home()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Main Menu");
    }
    
    public void Continue()
    {
        if (!isVictory)
        {
            Debug.LogWarning("Continue button should not be active in Game Over!");
            return;
        }
        
        Time.timeScale = 1;
        
        int nextScene = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextScene < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextScene);
        }
        else
        {
            Debug.Log("No more levels, returning to menu");
            SceneManager.LoadScene("Main Menu");
        }
    }
    
    public void Retry()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    
    public void HideResultScreen()
    {
        if (resultScreen != null)
        {
            resultScreen.SetActive(false);
            resultScreenActive = false;
            Time.timeScale = 1;
        }
    }
    
    // ⭐⭐ اختبار يدوي ⭐⭐
    [ContextMenu("Test Game Over")]
    public void TestGameOver()
    {
        ShowGameOverScreen();
    }
    
    [ContextMenu("Test Victory")]
    public void TestVictory()
    {
        ShowVictoryScreen();
    }
}