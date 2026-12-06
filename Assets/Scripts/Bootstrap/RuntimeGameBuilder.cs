using UnityEngine;
using UnityEngine.UI;

namespace ZombieSurvival
{
    public class RuntimeGameBuilder : MonoBehaviour
    {
        private static Font defaultFont;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Build()
        {
            if (Object.FindObjectOfType<GameManager>() != null) return;
            defaultFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            GameObject systems = new GameObject("GameSystems");
            GameManager game = systems.AddComponent<GameManager>();
            GameAudio audio = systems.AddComponent<GameAudio>();
            WaveManager waves = systems.AddComponent<WaveManager>();
            SupabaseLeaderboard online = systems.AddComponent<SupabaseLeaderboard>();

            HUDController hud = CreateHUD(online);
            FPSPlayer player = CreatePlayer(hud);
            CreateWorld();

            game.Initialize(hud, waves);
            audio.Initialize();
            waves.Initialize(player);
            online.Initialize(hud);
        }

        private static FPSPlayer CreatePlayer(HUDController hud)
        {
            GameObject root = new GameObject("Player");
            root.transform.position = new Vector3(0f, 1.1f, 0f);
            CharacterController cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.38f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            GameObject cameraObject = new GameObject("FPS Camera");
            cameraObject.transform.SetParent(root.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 72f;
            camera.nearClipPlane = 0.04f;
            cameraObject.AddComponent<AudioListener>();

            Transform muzzle = AssetLibrary.CreateWeaponVisual(cameraObject.transform);

            FPSPlayer fps = root.AddComponent<FPSPlayer>();
            WeaponController weapon = root.AddComponent<WeaponController>();
            fps.Initialize(camera, hud);
            weapon.Initialize(camera, hud, muzzle);
            return fps;
        }

        private static void CreateWorld()
        {
            RenderSettings.ambientLight = new Color(0.13f, 0.15f, 0.18f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.025f, 0.035f, 0.04f);
            RenderSettings.fogDensity = 0.022f;

            GameObject lightObj = new GameObject("Moonlight");
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 0.62f;
            light.color = new Color(0.55f, 0.68f, 0.85f);
            lightObj.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            CreateCube("Ground", null, new Vector3(0f, -0.5f, 0f), new Vector3(52f, 1f, 52f), new Color(0.07f, 0.085f, 0.075f));
            CreateArenaDetails();

            CreateCube("Wall N", null, new Vector3(0, 2.5f, 26), new Vector3(54, 5, 1), Color.black);
            CreateCube("Wall S", null, new Vector3(0, 2.5f, -26), new Vector3(54, 5, 1), Color.black);
            CreateCube("Wall E", null, new Vector3(26, 2.5f, 0), new Vector3(1, 5, 54), Color.black);
            CreateCube("Wall W", null, new Vector3(-26, 2.5f, 0), new Vector3(1, 5, 54), Color.black);
        }

        private static void CreateArenaDetails()
        {
            for (int i = 0; i < 32; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-23f, 23f), 0.3f, Random.Range(-23f, 23f));
                if (pos.magnitude < 6f) continue;
                Vector3 scale = new Vector3(Random.Range(1.5f, 4.5f), Random.Range(1.2f, 4.1f), Random.Range(1.5f, 4.5f));
                CreateCube("Broken Concrete Ruin", null, new Vector3(pos.x, scale.y * 0.5f, pos.z), scale, new Color(0.11f, 0.115f, 0.12f));
            }

            for (int i = 0; i < 11; i++)
            {
                Vector3 p = new Vector3(Random.Range(-20f, 20f), 0.03f, Random.Range(-20f, 20f));
                if (p.magnitude < 5.5f) continue;
                GameObject pool = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pool.name = "Old Blood Stain";
                pool.transform.position = p;
                pool.transform.localScale = new Vector3(Random.Range(0.7f, 1.6f), 0.015f, Random.Range(0.7f, 1.6f));
                pool.GetComponent<Renderer>().material = MakeMaterial(new Color(0.12f, 0.005f, 0.005f));
                Object.Destroy(pool.GetComponent<Collider>());
            }

            for (int i = 0; i < 8; i++)
            {
                float angle = i * Mathf.PI * 2f / 8f;
                Vector3 basePos = new Vector3(Mathf.Cos(angle) * 21f, 0f, Mathf.Sin(angle) * 21f);
                CreateCube("Broken Street Light", null, basePos + Vector3.up * 2.2f, new Vector3(0.16f, 4.4f, 0.16f), new Color(0.05f, 0.055f, 0.06f));
                GameObject lamp = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                lamp.name = "Flickering Lamp";
                lamp.transform.position = basePos + Vector3.up * 4.55f + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * -0.55f;
                lamp.transform.localScale = Vector3.one * 0.34f;
                lamp.GetComponent<Renderer>().material = MakeMaterial(new Color(0.9f, 0.22f, 0.08f));
                Object.Destroy(lamp.GetComponent<Collider>());
                Light l = lamp.AddComponent<Light>();
                l.type = LightType.Point;
                l.range = 7f;
                l.intensity = 0.75f;
                l.color = new Color(1f, 0.32f, 0.12f);
            }
        }

        public static ZombieHealth CreateZombie(Vector3 position, FPSPlayer player, WaveManager manager, float hp, float speed, float damage, int variant)
        {
            GameObject root = new GameObject("Zombie Variant " + variant);
            root.transform.position = position;
            CharacterController cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f;
            cc.radius = 0.36f;
            cc.center = new Vector3(0f, 0.9f, 0f);

            ZombieVisualAnimator visual = AssetLibrary.CreateZombieVisual(root.transform, variant);
            ZombieAI ai = root.AddComponent<ZombieAI>();
            ZombieHealth health = root.AddComponent<ZombieHealth>();
            ai.Initialize(player, speed, damage, visual);
            health.Initialize(hp, ai, manager, visual);
            return health;
        }

        public static ZombieHealth CreateZombie(Vector3 position, FPSPlayer player, WaveManager manager, float hp, float speed, float damage)
        {
            return CreateZombie(position, player, manager, hp, speed, damage, Random.Range(0, 4));
        }

        private static HUDController CreateHUD(SupabaseLeaderboard online)
        {
            GameObject canvasObject = new GameObject("HUD");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObject.AddComponent<GraphicRaycaster>();
            HUDController hud = canvasObject.AddComponent<HUDController>();

            hud.healthText = Text(canvas.transform, "Health", "VIE 100", new Vector2(35, 35), new Vector2(300, 50), 28, TextAnchor.MiddleLeft);
            hud.ammoText = Text(canvas.transform, "Ammo", "30 / 120", new Vector2(-335, 35), new Vector2(300, 60), 34, TextAnchor.MiddleRight, true);
            hud.scoreText = Text(canvas.transform, "Score", "SCORE 0", new Vector2(-360, -110), new Vector2(330, 90), 23, TextAnchor.UpperRight);
            hud.waveText = Text(canvas.transform, "Wave", "VAGUE 1", new Vector2(0, -35), new Vector2(500, 55), 28, TextAnchor.MiddleCenter, true, new Vector2(0.5f, 1f));

            Image healthBack = Image(canvas.transform, "HealthBack", new Vector2(35, 90), new Vector2(310, 20), new Color(0, 0, 0, 0.7f), new Vector2(0, 0));
            hud.healthFill = Image(healthBack.transform, "HealthFill", Vector2.zero, Vector2.zero, Color.green, new Vector2(0, 0));
            SetStretch(hud.healthFill.rectTransform, 3f);
            hud.healthFill.type = UnityEngine.UI.Image.Type.Filled;
            hud.healthFill.fillMethod = UnityEngine.UI.Image.FillMethod.Horizontal;
            hud.healthFill.sprite = CreateWhiteSprite();

            Text crosshair = Text(canvas.transform, "Crosshair", "+", Vector2.zero, new Vector2(50, 50), 30, TextAnchor.MiddleCenter, true, new Vector2(0.5f, 0.5f));
            crosshair.raycastTarget = false;
            // Hit marker is its own object: a GameObject cannot hold both a Text and an Image.
            hud.hitMarker = Image(canvas.transform, "HitMarker", Vector2.zero, new Vector2(22, 22), new Color(1, 1, 1, 0), new Vector2(0.5f, 0.5f));
            hud.hitMarker.rectTransform.localRotation = Quaternion.Euler(0, 0, 45f);
            hud.hitMarker.raycastTarget = false;
            hud.damageOverlay = Image(canvas.transform, "DamageOverlay", Vector2.zero, Vector2.zero, Color.clear, new Vector2(0.5f, 0.5f));
            SetStretch(hud.damageOverlay.rectTransform, 0f);
            hud.damageOverlay.raycastTarget = false;

            GameObject panel = new GameObject("GameOverPanel");
            panel.transform.SetParent(canvas.transform, false);
            Image panelImage = panel.AddComponent<Image>();
            panelImage.color = new Color(0.015f, 0.018f, 0.022f, 0.96f);
            SetStretch(panelImage.rectTransform, 0f);
            hud.gameOverPanel = panel;
            hud.gameOverText = Text(panel.transform, "Result", "VOUS ÊTES MORT", new Vector2(-480, 140), new Vector2(700, 420), 34, TextAnchor.MiddleCenter, true, new Vector2(0.5f, 0.5f));
            // The name field is moved to the main menu by CompleteUIBuilder; the pseudo chosen there is reused here.
            hud.playerNameInput = Input(panel.transform, new Vector2(-480, -90), new Vector2(420, 60));
            hud.submitButton = Button(panel.transform, "ENREGISTRER LE SCORE", new Vector2(-480, -130), new Vector2(420, 62), new Color(0.65f, 0.06f, 0.04f));
            hud.restartButton = Button(panel.transform, "REJOUER", new Vector2(-480, -215), new Vector2(420, 62), new Color(0.12f, 0.14f, 0.16f));
            hud.statusText = Text(panel.transform, "Status", "", new Vector2(-480, -300), new Vector2(600, 50), 19, TextAnchor.MiddleCenter, false, new Vector2(0.5f, 0.5f));
            hud.leaderboardText = Text(panel.transform, "Leaderboard", "TOP 10 MONDIAL", new Vector2(430, 10), new Vector2(650, 720), 23, TextAnchor.MiddleLeft, false, new Vector2(0.5f, 0.5f));

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            hud.Initialize(online);
            return hud;
        }

        private static Sprite CreateWhiteSprite()
        {
            Texture2D tex = Texture2D.whiteTexture;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        }

        private static Text Text(Transform parent, string name, string value, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, bool bold = false, Vector2? anchor = null)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            Text text = obj.AddComponent<Text>();
            text.font = defaultFont;
            text.text = value;
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.color = Color.white;
            text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.raycastTarget = false;
            RectTransform rect = text.rectTransform;
            Vector2 a = anchor ?? (position.x < 0 ? new Vector2(1, position.y < 0 ? 1 : 0) : new Vector2(0, position.y < 0 ? 1 : 0));
            rect.anchorMin = a;
            rect.anchorMax = a;
            rect.pivot = a;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return text;
        }

        private static Image Image(Transform parent, string name, Vector2 position, Vector2 size, Color color, Vector2 anchor)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            Image image = obj.AddComponent<Image>();
            image.color = color;
            RectTransform rect = image.rectTransform;
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = anchor;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return image;
        }

        private static InputField Input(Transform parent, Vector2 position, Vector2 size)
        {
            Image bg = Image(parent, "PlayerName", position, size, new Color(0.12f, 0.13f, 0.15f), new Vector2(0.5f, 0.5f));
            InputField input = bg.gameObject.AddComponent<InputField>();
            input.targetGraphic = bg;
            Text field = Text(bg.transform, "Text", "", Vector2.zero, size - new Vector2(28, 8), 24, TextAnchor.MiddleLeft, false, new Vector2(0.5f, 0.5f));
            field.supportRichText = false;
            Text placeholder = Text(bg.transform, "Placeholder", "Nom du survivant", Vector2.zero, size - new Vector2(28, 8), 24, TextAnchor.MiddleLeft, false, new Vector2(0.5f, 0.5f));
            placeholder.color = new Color(1, 1, 1, 0.38f);
            input.textComponent = field;
            input.placeholder = placeholder;
            input.characterLimit = 20;
            return input;
        }

        private static Button Button(Transform parent, string label, Vector2 position, Vector2 size, Color color)
        {
            Image bg = Image(parent, label, position, size, color, new Vector2(0.5f, 0.5f));
            Button button = bg.gameObject.AddComponent<Button>();
            button.targetGraphic = bg;
            Text(bg.transform, "Label", label, Vector2.zero, size, 21, TextAnchor.MiddleCenter, true, new Vector2(0.5f, 0.5f));
            return button;
        }

        private static void SetStretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.one * inset;
            rect.offsetMax = Vector2.one * -inset;
        }

        private static GameObject CreateCube(string name, Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            if (parent != null)
            {
                obj.transform.SetParent(parent, false);
                obj.transform.localPosition = position;
            }
            else obj.transform.position = position;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().material = MakeMaterial(color);
            return obj;
        }

        public static Material MakeMaterial(Color color)
        {
            return AssetLibrary.MakeMaterial(color);
        }
    }
}
