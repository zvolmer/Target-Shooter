using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.EventSystems;

public class GameManagerUI : MonoBehaviour
{
    public static GameManagerUI Instance { get; private set; }
    public static bool autoStartNextLoad = false;

    public GameObject startPanel;
    public GameObject winPanel;
    public GameObject crosshair;
    public GameObject restartButton;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI winText;
    public TargetSpawner spawner;

    int score = 0;
    int targetsRemaining = 0;
    bool gameActive = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (autoStartNextLoad)
        {
            autoStartNextLoad = false;
            if (crosshair != null) crosshair.SetActive(false);
            if (winPanel != null) winPanel.SetActive(false);
            if (restartButton != null) restartButton.SetActive(false);
            UpdateScoreUI();
            StartGame();
            return;
        }

        ShowStartPanel(true);
        if (crosshair != null) crosshair.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (restartButton != null) restartButton.SetActive(false);
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    public void TargetDestroyed()
    {
        targetsRemaining--;
        if (targetsRemaining <= 0) Win();
    }

    public void ShowStartPanel(bool show)
    {
        if (startPanel != null) startPanel.SetActive(show);
        Cursor.visible = show;
        Cursor.lockState = show ? CursorLockMode.None : CursorLockMode.Locked;
        if (!show && crosshair != null) crosshair.SetActive(true);
    }

    public void StartGame()
    {
        ShowStartPanel(false);
        score = 0;
        UpdateScoreUI();
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
        if (spawner != null) targetsRemaining = spawner.SpawnTargets();
        var ml = Camera.main != null ? Camera.main.GetComponent<MouseLook_Legacy>() : null;
        if (ml != null) ml.active = true;
        gameActive = true;
        EventSystem.current.SetSelectedGameObject(null);
    }

    void Win()
    {
        gameActive = false;
        if (winPanel != null) winPanel.SetActive(true);
        if (winText != null) winText.text = "You Win!";
        if (crosshair != null) crosshair.SetActive(false);
        var ml = Camera.main != null ? Camera.main.GetComponent<MouseLook_Legacy>() : null;
        if (ml != null) ml.active = false;
        if (restartButton != null) restartButton.SetActive(true);
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        EventSystem.current.SetSelectedGameObject(restartButton);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void RestartAndAutoStart()
    {
        autoStartNextLoad = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public bool GameActive()
    {
        return gameActive;
    }
}
