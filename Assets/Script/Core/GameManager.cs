using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { RoundStart, Playing, GameOver }
public enum GhostGlobalMode { Normal = 0, Scared = 1, Recovering = 2, Dead = 3 }

public class GameManager : MonoBehaviour
{
    public static GameManager I;

    [Header("Round & Score")] public string levelName = "Level 1";
    public int score = 0;
    public int lives = 3;
    public float roundTimer = 0f; // sec
    public float startCountdown = 3f;

    [Header("Scared/Recovering Durations")]
    public float scaredDuration = 7f;

    public float recoveringDuration = 3f;

    [Header("Refs")] public AudioRouter audioRouter;
    public HUDController hud;

    public static event Action<int> OnScoreChanged;
    public static event Action<int> OnLivesChanged;
    public static event Action<float> OnRoundTimeChanged;

    // global ghost mode events
    public static event Action<float, float> OnScaredStart; // scared, recovering
    public static event Action OnScaredEnd;

    public static event Action OnPlayerDied;
    public static event Action OnRoundStarted;
    public static event Action OnRoundEnded;

    private GameState _state = GameState.RoundStart;
    private float _stateTimer = 0f;
    private float _scaredTimer = 0f; 
    private float _recoveringStartsAt = 0f;
    private bool _inScaredCycle = false;

    void Awake()
    {
        if (I != null && I != this)
        {
            Destroy(gameObject);
            return;
        }

        I = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        _state = GameState.RoundStart;
        _stateTimer = startCountdown;
        audioRouter?.PlayIntro();
        OnRoundStarted?.Invoke();
        OnLivesChanged?.Invoke(lives);
        OnScoreChanged?.Invoke(score);
        OnRoundTimeChanged?.Invoke(roundTimer);
        if (hud != null) hud.SetLevelName(levelName);
    }
    void Update()
    {
        switch (_state)
        {
            case GameState.RoundStart:
                _stateTimer -= Time.unscaledDeltaTime;
                hud?.SetCountdown(Mathf.CeilToInt(Mathf.Max(0, _stateTimer)));
                if (_stateTimer <= 0f)
                {
                    hud?.HideCountdown();
                    audioRouter?.PlayNormal();
                    _state = GameState.Playing;
                }
                break;

            case GameState.Playing:
                roundTimer += Time.deltaTime;
                OnRoundTimeChanged?.Invoke(roundTimer);

                if (_inScaredCycle)
                {
                    _scaredTimer -= Time.deltaTime;
                    float remain = Mathf.Max(0, _scaredTimer);

                    if (remain <= recoveringDuration && remain > 0f)
                    {
                        GhostController.SetGlobalMode(GhostGlobalMode.Recovering);
                    }

                    if (_scaredTimer <= 0f)
                    {
                        _inScaredCycle = false;
                        GhostController.SetGlobalMode(GhostGlobalMode.Normal);
                        audioRouter?.PlayNormal();
                        OnScaredEnd?.Invoke();
                    }
                }
                break;

            case GameState.GameOver:
                // wait for user to Exit or reload
                break;
        }
    }

    public void AddScore(int delta)
    {
        score += delta;
        OnScoreChanged?.Invoke(score);
    }

    public void OnPelletEaten()
    {
        AddScore(10);
    }

    public void OnPowerPelletEaten()
    {
        AddScore(50);
        EnterScaredCycle(scaredDuration, recoveringDuration);
    }

    public void OnCherryEaten()
    {
        AddScore(100);
    }

    public void OnGhostEaten()
    {
        AddScore(200);
        audioRouter?.PlayGhostDead();
    }

    public void EnterScaredCycle(float scared, float recovering)
    {
        _inScaredCycle = true;
        _scaredTimer = scared + recovering;
        _recoveringStartsAt = recovering;
        GhostController.SetGlobalMode(GhostGlobalMode.Scared);
        audioRouter?.PlayScared();
        OnScaredStart?.Invoke(scared, recovering);
    }

    public void KillPlayerAndRespawn(Transform player, Vector3 respawnPos)
    {
        if (_state != GameState.Playing) return;

        lives = Mathf.Max(0, lives - 1);
        OnLivesChanged?.Invoke(lives);
        OnPlayerDied?.Invoke();
        audioRouter?.PlayIntro();

        if (lives <= 0)
        {
            EndRound(false);
        }
        else
        {
            player.position = respawnPos;
            GhostController.ResetAllToHouse();
            _inScaredCycle = false;
            _scaredTimer = 0f;
            GhostController.SetGlobalMode(GhostGlobalMode.Normal);
            _state = GameState.RoundStart;
            _stateTimer = startCountdown;
            hud?.ShowCountdown();
        }
    }

    public void EndRound(bool won)
    {
        _state = GameState.GameOver;
        OnRoundEnded?.Invoke();
        // update bests
        HighScoreManager.TrySetHighScore(score);
        HighScoreManager.TrySetBestTime(roundTimer);

        // show some UI message via HUD
        hud?.ShowGameOver(won, score, roundTimer);
    }

    public void ExitToStart()
    {
        SceneManager.LoadScene("StartScene");
    }
}
