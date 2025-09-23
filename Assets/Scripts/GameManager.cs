using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Player Stats")]
    [SerializeField] private int maxLives = 5;
    [SerializeField] private int currentLives;
    [SerializeField] private int score;

    [Header("UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text lifeText;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        currentLives = maxLives;
        UpdateUI();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateUI();
    }

    public void AddLife(int amount)
    {
        currentLives = Mathf.Min(currentLives + amount, maxLives);
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        currentLives -= amount;
        if (currentLives <= 0)
        {
            currentLives = 0;
            Debug.Log("Game Over!");
        }
        UpdateUI();
    }

    private void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = $"Score: {score}";

        if (lifeText != null)
            lifeText.text = $"Vida: {currentLives}/{maxLives}";
    }
}
