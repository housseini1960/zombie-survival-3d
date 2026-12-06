using UnityEngine;
using UnityEngine.UI;

namespace ZombieSurvival
{
    public static class CompleteUIBuilder
    {
        private static Font font;

        public static void Build(HUDController hud)
        {
            font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            Transform canvas = hud.transform;

            hud.playerLabel = MakeText(canvas, "PlayerLabel", "SURVIVANT", new Vector2(35, -35), new Vector2(330, 45), 18, TextAnchor.MiddleLeft, new Vector2(0, 1), new Color(1f, 0.45f, 0.12f));
            hud.effectsText = MakeText(canvas, "ActiveEffects", "", new Vector2(0, -92), new Vector2(650, 45), 22, TextAnchor.MiddleCenter, new Vector2(0.5f, 1), new Color(1f, 0.65f, 0.12f));
            hud.pickupText = MakeText(canvas, "PickupMessage", "", new Vector2(0, 155), new Vector2(900, 65), 26, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Color.clear);
            hud.announcementText = MakeText(canvas, "WaveAnnouncement", "", new Vector2(0, 255), new Vector2(1000, 100), 52, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Color.clear, true);

            hud.mainMenuPanel = MakePanel(canvas, "MainMenu", new Color(0.008f, 0.012f, 0.016f, 0.985f));
            MakeText(hud.mainMenuPanel.transform, "Title", "DEAD ZONE", new Vector2(0, 285), new Vector2(950, 120), 78, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Color(0.82f, 0.07f, 0.025f), true);
            MakeText(hud.mainMenuPanel.transform, "Subtitle", "SURVIE 3D • VAGUES INFINIES", new Vector2(0, 205), new Vector2(750, 55), 24, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Color(0.72f, 0.72f, 0.72f));
            MakeText(hud.mainMenuPanel.transform, "NameLabel", "NOM DU SURVIVANT", new Vector2(0, 100), new Vector2(480, 35), 18, TextAnchor.MiddleLeft, new Vector2(0.5f, 0.5f), new Color(0.82f, 0.82f, 0.82f));

            RectTransform nameRect = hud.playerNameInput.GetComponent<RectTransform>();
            hud.playerNameInput.transform.SetParent(hud.mainMenuPanel.transform, false);
            nameRect.anchorMin = nameRect.anchorMax = nameRect.pivot = new Vector2(0.5f, 0.5f);
            nameRect.anchoredPosition = new Vector2(0, 45);
            nameRect.sizeDelta = new Vector2(480, 62);

            hud.playButton = MakeButton(hud.mainMenuPanel.transform, "COMMENCER LA SURVIE", new Vector2(0, -55), new Vector2(480, 68), new Color(0.68f, 0.055f, 0.025f));
            hud.settingsButton = MakeButton(hud.mainMenuPanel.transform, "PARAMÈTRES", new Vector2(0, -142), new Vector2(480, 62), new Color(0.11f, 0.13f, 0.15f));
            MakeText(hud.mainMenuPanel.transform, "Controls", "ZQSD / WASD : bouger     •     Souris : viser     •     Clic : tirer     •     R : recharger     •     Échap : pause", new Vector2(0, -300), new Vector2(1300, 55), 17, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), new Color(0.58f, 0.6f, 0.62f));

            hud.pausePanel = MakePanel(canvas, "PauseMenu", new Color(0.01f, 0.014f, 0.018f, 0.94f));
            MakeText(hud.pausePanel.transform, "PauseTitle", "PAUSE", new Vector2(0, 190), new Vector2(600, 100), 62, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Color.white, true);
            hud.resumeButton = MakeButton(hud.pausePanel.transform, "REPRENDRE", new Vector2(0, 65), new Vector2(440, 65), new Color(0.12f, 0.55f, 0.22f));
            hud.pauseRestartButton = MakeButton(hud.pausePanel.transform, "RECOMMENCER", new Vector2(0, -20), new Vector2(440, 62), new Color(0.16f, 0.18f, 0.2f));
            hud.quitButton = MakeButton(hud.pausePanel.transform, "QUITTER LE JEU", new Vector2(0, -105), new Vector2(440, 62), new Color(0.55f, 0.06f, 0.035f));

            hud.settingsPanel = MakePanel(canvas, "SettingsMenu", new Color(0.012f, 0.016f, 0.021f, 0.995f));
            MakeText(hud.settingsPanel.transform, "SettingsTitle", "PARAMÈTRES", new Vector2(0, 260), new Vector2(700, 90), 50, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Color.white, true);
            MakeText(hud.settingsPanel.transform, "SensitivityLabel", "SENSIBILITÉ SOURIS", new Vector2(-230, 105), new Vector2(420, 50), 22, TextAnchor.MiddleLeft, new Vector2(0.5f, 0.5f), Color.white);
            hud.sensitivityValue = MakeText(hud.settingsPanel.transform, "SensitivityValue", "2.2", new Vector2(270, 105), new Vector2(130, 50), 22, TextAnchor.MiddleRight, new Vector2(0.5f, 0.5f), new Color(1f, 0.45f, 0.12f), true);
            hud.sensitivitySlider = MakeSlider(hud.settingsPanel.transform, new Vector2(0, 45), new Vector2(620, 32), 0.5f, 6f);
            MakeText(hud.settingsPanel.transform, "VolumeLabel", "VOLUME GÉNÉRAL", new Vector2(-230, -60), new Vector2(420, 50), 22, TextAnchor.MiddleLeft, new Vector2(0.5f, 0.5f), Color.white);
            hud.volumeValue = MakeText(hud.settingsPanel.transform, "VolumeValue", "80%", new Vector2(270, -60), new Vector2(130, 50), 22, TextAnchor.MiddleRight, new Vector2(0.5f, 0.5f), new Color(1f, 0.45f, 0.12f), true);
            hud.volumeSlider = MakeSlider(hud.settingsPanel.transform, new Vector2(0, -120), new Vector2(620, 32), 0f, 1f);
            hud.closeSettingsButton = MakeButton(hud.settingsPanel.transform, "RETOUR", new Vector2(0, -245), new Vector2(440, 62), new Color(0.65f, 0.055f, 0.025f));

            hud.mainMenuPanel.transform.SetAsLastSibling();
            hud.pausePanel.transform.SetAsLastSibling();
            hud.settingsPanel.transform.SetAsLastSibling();
        }

        private static GameObject MakePanel(Transform parent, string name, Color color)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            Image image = obj.AddComponent<Image>(); image.color = color;
            Stretch(image.rectTransform, 0);
            return obj;
        }

        private static Text MakeText(Transform parent, string name, string value, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, Vector2 anchor, Color color, bool bold = false)
        {
            GameObject obj = new GameObject(name); obj.transform.SetParent(parent, false);
            Text text = obj.AddComponent<Text>(); text.font = font; text.text = value; text.fontSize = fontSize; text.alignment = alignment; text.color = color; text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform rect = text.rectTransform; rect.anchorMin = rect.anchorMax = rect.pivot = anchor; rect.anchoredPosition = position; rect.sizeDelta = size;
            return text;
        }

        private static Button MakeButton(Transform parent, string label, Vector2 position, Vector2 size, Color color)
        {
            GameObject obj = new GameObject(label); obj.transform.SetParent(parent, false);
            Image image = obj.AddComponent<Image>(); image.color = color;
            RectTransform rect = image.rectTransform; rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = size;
            Button button = obj.AddComponent<Button>(); button.targetGraphic = image;
            MakeText(obj.transform, "Label", label, Vector2.zero, size, 21, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Color.white, true);
            return button;
        }

        private static Slider MakeSlider(Transform parent, Vector2 position, Vector2 size, float min, float max)
        {
            GameObject root = new GameObject("Slider"); root.transform.SetParent(parent, false);
            RectTransform rootRect = root.AddComponent<RectTransform>(); rootRect.anchorMin = rootRect.anchorMax = rootRect.pivot = new Vector2(0.5f, 0.5f); rootRect.anchoredPosition = position; rootRect.sizeDelta = size;
            Image bg = root.AddComponent<Image>(); bg.color = new Color(0.12f, 0.14f, 0.16f);
            Slider slider = root.AddComponent<Slider>(); slider.minValue = min; slider.maxValue = max;
            GameObject fill = new GameObject("Fill"); fill.transform.SetParent(root.transform, false); Image fillImage = fill.AddComponent<Image>(); fillImage.color = new Color(0.78f, 0.08f, 0.03f); Stretch(fillImage.rectTransform, 4);
            GameObject handle = new GameObject("Handle"); handle.transform.SetParent(root.transform, false); Image handleImage = handle.AddComponent<Image>(); handleImage.color = Color.white; RectTransform handleRect = handleImage.rectTransform; handleRect.sizeDelta = new Vector2(26, 42);
            slider.fillRect = fillImage.rectTransform; slider.handleRect = handleRect; slider.targetGraphic = handleImage; slider.direction = Slider.Direction.LeftToRight;
            return slider;
        }

        private static void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = Vector2.one * inset; rect.offsetMax = Vector2.one * -inset;
        }
    }
}
