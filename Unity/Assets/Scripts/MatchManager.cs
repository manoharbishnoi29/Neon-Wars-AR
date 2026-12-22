using UnityEngine;
using UnityEngine.UI;

public class MatchManager : MonoBehaviour
{
    public static MatchManager Instance;

    [Header("Score")]
    public int playerScore = 0;
    public int opponentScore = 0;

    [Header("UI")]
    public Text playerScoreText;
    public Text opponentScoreText;
    public Text timerText;
    public Text resultText;

    [Header("Match Settings")]
    public float matchDuration = 180f;

    private float remainingTime;
    private bool matchRunning = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        remainingTime = matchDuration;
        UpdateScoreUI();

        if (resultText != null)
            resultText.text = "";

        StartMatch();
    }

    void Update()
    {
        if (!matchRunning)
            return;

        remainingTime -= Time.deltaTime;

        if (timerText != null)
        {
            timerText.text =
                "Time: " + Mathf.CeilToInt(remainingTime);
        }

        if (remainingTime <= 0)
            EndMatch();
    }

    public void AddPlayerScore(int points)
    {
        if (!matchRunning)
            return;

        playerScore += points;
        UpdateScoreUI();
    }

    public void AddOpponentScore(int points)
    {
        if (!matchRunning)
            return;

        opponentScore += points;
        UpdateScoreUI();
    }

    void UpdateScoreUI()
    {
        if (playerScoreText != null)
            playerScoreText.text = "YOU: " + playerScore;

        if (opponentScoreText != null)
            opponentScoreText.text = "OPPONENT: " + opponentScore;
    }

    public void StartMatch()
    {
        playerScore = 0;
        opponentScore = 0;
        remainingTime = matchDuration;
        matchRunning = true;

        if (resultText != null)
            resultText.text = "";

        UpdateScoreUI();
    }

    void EndMatch()
    {
        matchRunning = false;

        if (resultText == null)
            return;

        if (playerScore > opponentScore)
            resultText.text = "YOU WIN!";
        else if (playerScore < opponentScore)
            resultText.text = "OPPONENT WINS!";
        else
            resultText.text = "DRAW!";
    }
}
