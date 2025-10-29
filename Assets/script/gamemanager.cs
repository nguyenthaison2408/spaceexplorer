using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private int score = 0;
    private int currentLevel = 1;
    private bool levelCompleted = false;

    [Header("Cấu hình cấp độ")]
    public int maxLevel = 3;
    public int[] scoreToNextLevel = { 500, 1500, 3000 };

    [Header("Tham chiếu UI")]
    public TextMeshProUGUI scoreTextTMP;
    public Text scoreTextUI;
    public TextMeshProUGUI levelTextTMP;   // ✅ hiển thị Level

    [Header("Tham chiếu Gameplay")]
    public AsteroidSpawner asteroidSpawner;
    public Animator transitionAnimator;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        UpdateScoreUI();
        UpdateLevelUI(); // ✅ cập nhật level ban đầu
    }

    public void AddScore(int value)
    {
        score += value;
        if (score < 0)
            score = 0;

        UpdateScoreUI();
        CheckLevelProgress();
    }

    void UpdateScoreUI()
    {
        if (scoreTextTMP != null)
            scoreTextTMP.text = "Score: " + score.ToString();
        else if (scoreTextUI != null)
            scoreTextUI.text = "Score: " + score.ToString();
    }

    void UpdateLevelUI()
    {
        if (levelTextTMP != null)
            levelTextTMP.text = "Level: " + currentLevel;
    }

    public int GetScore()
    {
        return score;
    }

    void CheckLevelProgress()
    {
        if (!levelCompleted && currentLevel <= scoreToNextLevel.Length)
        {
            if (score >= scoreToNextLevel[currentLevel - 1])
            {
                StartCoroutine(NextLevel());
            }
        }
    }

    System.Collections.IEnumerator NextLevel()
    {
        levelCompleted = true;

        if (transitionAnimator != null)
        {
            transitionAnimator.SetTrigger("Start");
            yield return new WaitForSeconds(1f);
        }

        if (currentLevel < maxLevel)
        {
            currentLevel++;
            Debug.Log($"🚀 Qua Level {currentLevel}");

            // Tăng độ khó
            if (asteroidSpawner != null)
            {
                asteroidSpawner.spawnRate *= 0.8f;
                asteroidSpawner.asteroidSpeed += 1f;
            }

            UpdateLevelUI(); // ✅ cập nhật UI khi qua level

            yield return new WaitForSeconds(1f);
            if (transitionAnimator != null)
                transitionAnimator.SetTrigger("End");

            levelCompleted = false;
        }
        else
        {
            EndGame();
        }
    }

    public void EndGame()
    {
        PlayerPrefs.SetInt("FinalScore", score);
        PlayerPrefs.Save();

        SceneManager.LoadScene("EndScene");
    }
}
