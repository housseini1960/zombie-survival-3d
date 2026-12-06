using UnityEngine;
using UnityEngine.SceneManagement;

namespace ZombieSurvival
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }
        public int Score { get; private set; }
        public int Kills { get; private set; }
        public int Wave { get; private set; } = 1;
        public bool IsGameOver { get; private set; }
        public bool HasStarted { get; private set; }
        public bool IsPaused { get; private set; }
        public string PlayerName { get; private set; } = "Survivant";

        private HUDController hud;
        private WaveManager waveManager;

        private void Awake()
        {
            Instance = this;
            Time.timeScale = 1f;
        }

        public void Initialize(HUDController hudController, WaveManager manager)
        {
            hud = hudController;
            waveManager = manager;
            hud.UpdateScore(Score, Kills);
            hud.UpdateWave(Wave, 0);
            SetCursor(false);
        }

        private void Update()
        {
            if (HasStarted && !IsGameOver && Input.GetKeyDown(KeyCode.Escape)) TogglePause();
        }

        public void StartGame(string requestedName)
        {
            if (HasStarted) return;
            PlayerName = string.IsNullOrWhiteSpace(requestedName) ? "Survivant" : requestedName.Trim();
            if (PlayerName.Length > 20) PlayerName = PlayerName.Substring(0, 20);
            PlayerPrefs.SetString("PlayerName", PlayerName);
            PlayerPrefs.Save();
            HasStarted = true;
            hud.BeginGame(PlayerName);
            SetCursor(true);
            waveManager.BeginGame();
        }

        public void TogglePause()
        {
            if (!HasStarted || IsGameOver) return;
            IsPaused = !IsPaused;
            Time.timeScale = IsPaused ? 0f : 1f;
            hud.ShowPause(IsPaused);
            SetCursor(!IsPaused);
        }

        private void SetCursor(bool locked)
        {
            Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !locked;
        }

        public void AddKill(int points)
        {
            if (IsGameOver) return;
            Kills++;
            Score += points;
            hud.UpdateScore(Score, Kills);
        }

        public void AddWaveBonus(int amount)
        {
            if (IsGameOver) return;
            Score += amount;
            hud.UpdateScore(Score, Kills);
        }

        public void SetWave(int wave, int alive)
        {
            Wave = wave;
            hud.UpdateWave(wave, alive);
        }

        public void SetAlive(int alive) => hud.UpdateWave(Wave, alive);

        public void GameOver()
        {
            if (IsGameOver) return;
            IsGameOver = true;
            IsPaused = false;
            Time.timeScale = 1f;
            SetCursor(false);
            hud.ShowGameOver(Score, Wave, Kills, PlayerName);
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
