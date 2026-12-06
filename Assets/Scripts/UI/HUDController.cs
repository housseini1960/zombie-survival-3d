using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace ZombieSurvival
{
    public class HUDController : MonoBehaviour
    {
        public Text healthText, ammoText, scoreText, waveText, gameOverText, statusText, leaderboardText;
        public Image healthFill, damageOverlay, hitMarker;
        public GameObject gameOverPanel;
        public InputField playerNameInput;
        public Button submitButton, restartButton;
        private SupabaseLeaderboard leaderboard;

        public void Initialize(SupabaseLeaderboard online)
        {
            leaderboard = online;
            gameOverPanel.SetActive(false);
            damageOverlay.color = new Color(0.65f, 0f, 0f, 0f);
            hitMarker.color = new Color(1f, 1f, 1f, 0f);
            submitButton.onClick.AddListener(SubmitScore);
            restartButton.onClick.AddListener(() => GameManager.Instance.Restart());
        }

        public void UpdateHealth(float current, float max)
        {
            healthText.text = "VIE  " + Mathf.CeilToInt(current);
            healthFill.fillAmount = current / max;
            healthFill.color = Color.Lerp(new Color(0.8f, 0.08f, 0.04f), new Color(0.15f, 0.8f, 0.25f), current / max);
        }

        public void UpdateAmmo(int current, int reserve, bool reloading) => ammoText.text = reloading ? "RECHARGEMENT..." : current + " / " + reserve;
        public void UpdateScore(int score, int kills) => scoreText.text = "SCORE  " + score.ToString("N0") + "\nÉLIMINATIONS  " + kills;
        public void UpdateWave(int wave, int alive) => waveText.text = "VAGUE " + wave + "  •  " + alive + " EN VIE";

        public void FlashDamage() { StopCoroutine(nameof(DamageRoutine)); StartCoroutine(nameof(DamageRoutine)); }
        private IEnumerator DamageRoutine()
        {
            damageOverlay.color = new Color(0.7f, 0f, 0f, 0.35f);
            while (damageOverlay.color.a > 0.01f)
            {
                damageOverlay.color = Color.Lerp(damageOverlay.color, new Color(0.7f, 0f, 0f, 0f), Time.deltaTime * 7f);
                yield return null;
            }
        }

        public void ShowHitMarker(bool headshot)
        {
            hitMarker.color = headshot ? new Color(1f, 0.2f, 0.05f, 1f) : Color.white;
            StopCoroutine(nameof(HitRoutine)); StartCoroutine(nameof(HitRoutine));
        }

        private IEnumerator HitRoutine()
        {
            yield return new WaitForSeconds(0.08f);
            hitMarker.color = new Color(1f, 1f, 1f, 0f);
        }

        public void ShowGameOver(int score, int wave, int kills)
        {
            gameOverPanel.SetActive(true);
            gameOverText.text = "VOUS ÊTES MORT\n\nScore  " + score.ToString("N0") + "\nVague  " + wave + "\nÉliminations  " + kills;
            statusText.text = "Entre ton nom pour enregistrer ton score";
        }

        private void SubmitScore()
        {
            submitButton.interactable = false;
            leaderboard.Submit(playerNameInput.text, GameManager.Instance.Score, GameManager.Instance.Wave, GameManager.Instance.Kills);
        }

        public void SetOnlineStatus(string message) => statusText.text = message;

        public void ShowLeaderboard(SupabaseLeaderboard.ScoreRow[] rows)
        {
            StringBuilder text = new StringBuilder("TOP 10 MONDIAL\n");
            for (int i = 0; i < rows.Length; i++)
                text.Append((i + 1) + ". " + rows[i].player_name + "  •  " + rows[i].score.ToString("N0") + " pts  •  V" + rows[i].wave_reached + "\n");
            leaderboardText.text = text.ToString();
            statusText.text = "Score enregistré en ligne";
        }
    }
}
