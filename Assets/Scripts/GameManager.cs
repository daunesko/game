using UnityEngine;
using UnityEngine.InputSystem;   // новая Input System

// Главный управляющий объект: состояние игры, очки и рекорд.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;   // простой синглтон, как обычно делают студенты

    public enum GameState { Menu, Playing, GameOver }
    public GameState State { get; private set; }

    public bool IsPlaying => State == GameState.Playing;
    public float SurvivalTime { get; private set; }
    public float BestTime { get; private set; }

    private const string BestTimeKey = "BestTime";

    private void Awake()
    {
        Instance = this;
        BestTime = PlayerPrefs.GetFloat(BestTimeKey, 0f);
        Time.timeScale = 1f;
        State = GameState.Menu;   // начинаем с меню
    }

    private void Update()
    {
        if (State == GameState.Playing)
        {
            SurvivalTime += Time.deltaTime;
        }
        else if (State == GameState.GameOver)
        {
            // на экране поражения по R играем заново
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
                PlayAgain();
        }
    }

    public void StartGame()
    {
        ClearMeteors();
        ResetPlayer();
        SurvivalTime = 0f;
        State = GameState.Playing;
        Time.timeScale = 1f;
    }

    public void GameOver()
    {
        if (State != GameState.Playing) return;
        State = GameState.GameOver;

        // ВАЖНО: замораживаем игру - метеориты перестают лететь
        Time.timeScale = 0f;

        if (AudioManager.Instance != null)
            AudioManager.Instance.PlayExplosion();

        if (SurvivalTime > BestTime)
        {
            BestTime = SurvivalTime;
            PlayerPrefs.SetFloat(BestTimeKey, BestTime);
            PlayerPrefs.Save();
        }
    }

    // Сыграть заново: чистим метеориты и сразу запускаем (без перезагрузки сцены)
    public void PlayAgain()
    {
        StartGame();
    }

    // Выйти в меню
    public void GoToMenu()
    {
        ClearMeteors();
        ResetPlayer();
        Time.timeScale = 1f;
        State = GameState.Menu;
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // чтобы работало и в редакторе
#endif
    }

    // Удаляем все метеориты со сцены
    private void ClearMeteors()
    {
        Time.timeScale = 1f;   // на всякий случай снимаем паузу
        Meteor[] meteors = FindObjectsOfType<Meteor>();
        foreach (Meteor m in meteors)
            Destroy(m.gameObject);
    }

    private void ResetPlayer()
    {
        PlayerShip player = FindObjectOfType<PlayerShip>();
        if (player != null) player.ResetPosition();
    }
}
