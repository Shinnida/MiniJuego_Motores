using UnityEngine;
using UnityEngine.SceneManagement;

using TMPro; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score = 0;
    public int winScore = 100;

    [SerializeField] private TextMeshProUGUI scoreText; 

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();

        if (score >= winScore)
        {
            WinGame();
        }
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    private void WinGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Win");
    }
}
