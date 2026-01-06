using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject mainMenuButton;
    public TextMeshProUGUI titleText;
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }
    void Start()
    {
        GameOverUIManager.Instance.gameOverText.gameObject.SetActive(false);
        GameOverUIManager.Instance.gameObject.SetActive(false);
        ShowMainMenu(); // MainMenu只在第一次启动时显示
    }

    private void ShowMainMenu()
    {
        Time.timeScale = 0;
        mainMenuButton.SetActive(true);
        titleText.gameObject.SetActive(true);
    }
    
    public void CloseMainMenu()
    {
        Time.timeScale = 1;
        mainMenuButton.SetActive(false);
        titleText.gameObject.SetActive(false);
    }
}
