using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace ZombieSurvival
{
    public class HUDController : MonoBehaviour
    {
        public Text healthText, ammoText, scoreText, waveText, gameOverText, statusText, leaderboardText;
        public Text announcementText, pickupText, effectsText, playerLabel, sensitivityValue, volumeValue;
        public Image healthFill, damageOverlay, hitMarker;
        public GameObject gameOverPanel, mainMenuPanel, pausePanel, settingsPanel;
        public InputField playerNameInput;
        public Button submitButton, restartButton, playButton, settingsButton, closeSettingsButton, resumeButton, pauseRestartButton, quitButton;
        public Slider sensitivitySlider, volumeSlider;
        private SupabaseLeaderboard leaderboard;
        private float doubleDamageUntil;
        private float speedUntil;

        public void Initialize(SupabaseLeaderboard online)
        {
            leaderboard = online;
            gameOverPanel.SetActive(false); pausePanel.SetActive(false); settingsPanel.SetActive(false); mainMenuPanel.SetActive(true);
            damageOverlay.color = new Color(0.65f, 0f, 0f, 0f); hitMarker.color = new Color(1f, 1f, 1f, 0f);
            playerNameInput.text = PlayerPrefs.GetString("PlayerName", "");
            sensitivitySlider.value = PlayerPrefs.GetFloat("MouseSensitivity", 2.2f);
            volumeSlider.value = PlayerPrefs.GetFloat("MasterVolume", 0.8f);
            AudioListener.volume = volumeSlider.value;
            RefreshSettingLabels();

            playButton.onClick.AddListener(() => GameManager.Instance.StartGame(playerNameInput.text));
            settingsButton.onClick.AddListener(() => settingsPanel.SetActive(true));
            closeSettingsButton.onClick.AddListener(() => settingsPanel.SetActive(false));
            resumeButton.onClick.AddListener(() => GameManager.Instance.TogglePause());
            pauseRestartButton.onClick.AddListener(() => GameManager.Instance.Restart());
            quitButton.onClick.AddListener(() => GameManager.Instance.QuitGame());
            submitButton.onClick.AddListener(SubmitScore);
            restartButton.onClick.AddListener(() => GameManager.Instance.Restart());
            sensitivitySlider.onValueChanged.AddListener(SetSensitivity);
            volumeSlider.onValueChanged.AddListener(SetVolume);
        }

        private void Update()
        {
            if (effectsText == null) return;
            StringBuilder b = new StringBuilder();
            if (Time.time < doubleDamageUntil) b.Append("DÉGÂTS x2  ").Append(Mathf.CeilToInt(doubleDamageUntil - Time.time)).Append("s");
            if (Time.time < speedUntil) { if (b.Length > 0) b.Append("   •   "); b.Append("VITESSE  ").Append(Mathf.CeilToInt(speedUntil - Time.time)).Append("s"); }
            effectsText.text = b.ToString();
        }

        public void BeginGame(string playerName) { mainMenuPanel.SetActive(false); playerLabel.text = playerName.ToUpperInvariant(); }
        public void ShowPause(bool visible) => pausePanel.SetActive(visible);

        private void SetSensitivity(float value)
        {
            FPSPlayer player = FindObjectOfType<FPSPlayer>();
            if (player != null) player.SetSensitivity(value);
            PlayerPrefs.SetFloat("MouseSensitivity", value); PlayerPrefs.Save(); RefreshSettingLabels();
        }

        private void SetVolume(float value) { AudioListener.volume = value; PlayerPrefs.SetFloat("MasterVolume", value); PlayerPrefs.Save(); RefreshSettingLabels(); }
        private void RefreshSettingLabels() { if (sensitivityValue != null) sensitivityValue.text = sensitivitySlider.value.ToString("0.0"); if (volumeValue != null) volumeValue.text = Mathf.RoundToInt(volumeSlider.value * 100f) + "%"; }

        public void UpdateHealth(float current, float max) { healthText.text = "VIE  " + Mathf.CeilToInt(current); healthFill.fillAmount = current / max; healthFill.color = Color.Lerp(new Color(0.8f, 0.08f, 0.04f), new Color(0.15f, 0.8f, 0.25f), current / max); }
        public void UpdateAmmo(int current, int reserve, bool reloading) => ammoText.text = reloading ? "RECHARGEMENT..." : current + " / " + reserve;
        public void UpdateScore(int score, int kills) => scoreText.text = "SCORE  " + score.ToString("N0") + "\nÉLIMINATIONS  " + kills;
        public void UpdateWave(int wave, int alive) => waveText.text = "VAGUE " + wave + "  •  " + alive + " EN VIE";
        public void SetDoubleDamage(float endTime) => doubleDamageUntil = endTime;
        public void SetSpeedBoost(float endTime) => speedUntil = endTime;

        public void FlashDamage() { StopCoroutine(nameof(DamageRoutine)); StartCoroutine(nameof(DamageRoutine)); }
        private IEnumerator DamageRoutine() { damageOverlay.color = new Color(0.7f, 0f, 0f, 0.35f); while (damageOverlay.color.a > 0.01f) { damageOverlay.color = Color.Lerp(damageOverlay.color, new Color(0.7f, 0f, 0f, 0f), Time.deltaTime * 7f); yield return null; } }
        public void ShowHitMarker(bool headshot) { hitMarker.color = headshot ? new Color(1f, 0.2f, 0.05f, 1f) : Color.white; StopCoroutine(nameof(HitRoutine)); StartCoroutine(nameof(HitRoutine)); }
        private IEnumerator HitRoutine() { yield return new WaitForSeconds(0.08f); hitMarker.color = new Color(1f, 1f, 1f, 0f); }
        public void ShowPickup(string text) { pickupText.text = text; StopCoroutine(nameof(PickupRoutine)); StartCoroutine(nameof(PickupRoutine)); }
        private IEnumerator PickupRoutine() { pickupText.color = Color.white; yield return new WaitForSeconds(2.2f); pickupText.color = Color.clear; }
        public void ShowAnnouncement(string text) { announcementText.text = text; StopCoroutine(nameof(AnnouncementRoutine)); StartCoroutine(nameof(AnnouncementRoutine)); }
        private IEnumerator AnnouncementRoutine() { announcementText.color = Color.white; yield return new WaitForSeconds(1.5f); announcementText.color = Color.clear; }

        public void ShowGameOver(int score, int wave, int kills, string playerName)
        {
            gameOverPanel.SetActive(true); playerNameInput.text = playerName;
            gameOverText.text = "VOUS ÊTES MORT\n\nScore  " + score.ToString("N0") + "\nVague  " + wave + "\nÉliminations  " + kills;
            statusText.text = "Enregistre ton score dans le classement mondial";
        }

        private void SubmitScore() { submitButton.interactable = false; leaderboard.Submit(playerNameInput.text, GameManager.Instance.Score, GameManager.Instance.Wave, GameManager.Instance.Kills); }
        public void SetOnlineStatus(string message) => statusText.text = message;
        public void ShowLeaderboard(SupabaseLeaderboard.ScoreRow[] rows)
        {
            StringBuilder text = new StringBuilder("TOP 10 MONDIAL\n");
            for (int i = 0; i < rows.Length; i++) text.Append((i + 1) + ". " + rows[i].player_name + "  •  " + rows[i].score.ToString("N0") + " pts  •  V" + rows[i].wave_reached + "\n");
            leaderboardText.text = text.ToString(); statusText.text = "Score enregistré en ligne";
        }
    }
}
