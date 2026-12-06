using System.Collections;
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
        }

        public void AddKill(int points)
        {
            if (IsGameOver) return;
            Kills++;
            Score += points;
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
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            hud.ShowGameOver(Score, Wave, Kills);
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
