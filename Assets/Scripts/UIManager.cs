using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public GameObject mainMenuButton;
    public TextMeshProUGUI titleText;
    public bool firstLaunch = true;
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

    public void ShowMainMenu()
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
