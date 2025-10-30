using UnityEngine;
using UnityEngine.UI;
using System;

public class HUDController : MonoBehaviour
{
    public Text scoreText;
    public Text livesText;
    public Text timerText;
    public Text scaredTimerText;
    public Text levelNameText;
    public GameObject countdownPanel;
    public Text countdownText;
    public Text gameOverText;

    private float _scaredRemain;
    private float _scaredDur;
    private float _recoveringDur;

    void OnEnable()
    {
        GameManager.OnScoreChanged += SetScore;
        GameManager.OnLivesChanged += SetLives;
        GameManager.OnRoundTimeChanged += SetTimer;
        GameManager.OnScaredStart += HandleScaredStart;
        GameManager.OnScaredEnd += HandleScaredEnd;
    }
    void OnDisable()
    {
        GameManager.OnScoreChanged -= SetScore;
        GameManager.OnLivesChanged -= SetLives;
        GameManager.OnRoundTimeChanged -= SetTimer;
        GameManager.OnScaredStart -= HandleScaredStart;
        GameManager.OnScaredEnd -= HandleScaredEnd;
    }

    public void SetLevelName(string s)
    {
        if (levelNameText) levelNameText.text = s;
    }

    void SetScore(int v)
    {
        if (scoreText) scoreText.text = v.ToString("D6");
    }
    void SetLives(int v)
    {
        if (livesText) livesText.text = "x " + v;
    }
    void SetTimer(float sec)
    {
        if (timerText)
        {
            int m = (int)(sec / 60f);
            int s = (int)(sec % 60f);
            int ms = (int)((sec - Mathf.Floor(sec)) * 100f);
            timerText.text = $"{m:00}:{s:00}:{ms:00}";
        }
    }

    void Update()
    {
        if (_scaredRemain > 0f)
        {
            _scaredRemain -= Time.deltaTime;
            if (scaredTimerText) scaredTimerText.text = Mathf.CeilToInt(_scaredRemain).ToString();
        }
        else
        {
            if (scaredTimerText) scaredTimerText.text = "";
        }
    }

    void HandleScaredStart(float scared, float recovering)
    {
        _scaredDur = scared;
        _recoveringDur = recovering;
        _scaredRemain = scared + recovering;
    }
    void HandleScaredEnd()
    {
        _scaredRemain = 0f;
    }

    public void ShowCountdown()
    {
        if (countdownPanel) countdownPanel.SetActive(true);
    }
    public void SetCountdown(int n)
    {
        if (countdownPanel) countdownPanel.SetActive(true);
        if (countdownText) countdownText.text = (n > 0) ? n.ToString() : "GO!";
    }
    public void HideCountdown()
    {
        if (countdownPanel) countdownPanel.SetActive(false);
    }

    public void ShowGameOver(bool won, int score, float time)
    {
        if (gameOverText)
        {
            int m = (int)(time / 60f);
            int s = (int)(time % 60f);
            gameOverText.text = won ? "YOU WIN" : "GAME OVER";
            gameOverText.text += $"\nScore: {score:D6}\nTime: {m:00}:{s:00}";
            gameOverText.gameObject.SetActive(true);
        }
    }

    public void OnExitButton()
    {
        GameManager.I?.ExitToStart();
    }
}
