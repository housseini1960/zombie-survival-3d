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
            WaveManager waves = systems.AddComponent<WaveManager>();
            SupabaseLeaderboard online = systems.AddComponent<SupabaseLeaderboard>();

            HUDController hud = CreateHUD(online);
            FPSPlayer player = CreatePlayer(hud);
            CreateWorld();

            game.Initialize(hud, waves);
            waves.Initialize(player);
            online.Initialize(hud);
        }

        private static FPSPlayer CreatePlayer(HUDController hud)
        {
            GameObject root = new GameObject("Player");
            root.transform.position = new Vector3(0f, 1.1f, 0f);
            CharacterController cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.38f; cc.center = new Vector3(0f, 0.9f, 0f);

            GameObject cameraObject = new GameObject("FPS Camera");
            cameraObject.transform.SetParent(root.transform, false);
            cameraObject.transform.localPosition = new Vector3(0f, 1.62f, 0f);
            Camera camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 72f;
            cameraObject.AddComponent<AudioListener>();

            GameObject gun = CreateCube("Assault Rifle", cameraObject.transform, new Vector3(0.28f, -0.25f, 0.52f), new Vector3(0.16f, 0.14f, 0.65f), new Color(0.08f, 0.09f, 0.1f));
            gun.transform.localRotation = Quaternion.Euler(2f, -2f, 0f);
            Object.Destroy(gun.GetComponent<Collider>());
            GameObject barrel = CreateCube("Barrel", gun.transform, new Vector3(0f, 0.02f, 0.48f), new Vector3(0.05f, 0.05f, 0.42f), new Color(0.04f, 0.04f, 0.045f));
            Object.Destroy(barrel.GetComponent<Collider>());
            GameObject muzzle = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            muzzle.name = "MuzzleFlash";
            muzzle.transform.SetParent(barrel.transform, false);
            muzzle.transform.localPosition = new Vector3(0f, 0f, 0.62f);
            muzzle.transform.localScale = Vector3.one * 0.12f;
            muzzle.GetComponent<Renderer>().material = MakeMaterial(new Color(1f, 0.35f, 0.02f));
            Object.Destroy(muzzle.GetComponent<Collider>());
            muzzle.SetActive(false);

            FPSPlayer fps = root.AddComponent<FPSPlayer>();
            WeaponController weapon = root.AddComponent<WeaponController>();
            fps.Initialize(camera, hud);
            weapon.Initialize(camera, hud, muzzle.transform);
            return fps;
        }

        private static void CreateWorld()
        {
            RenderSettings.ambientLight = new Color(0.18f, 0.2f, 0.23f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(0.035f, 0.05f, 0.06f);
            RenderSettings.fogDensity = 0.018f;

            GameObject lightObj = new GameObject("Moonlight");
            Light light = lightObj.AddComponent<Light>();
            light.type = LightType.Directional; light.intensity = 0.7f; light.color = new Color(0.55f, 0.68f, 0.85f);
            lightObj.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            GameObject ground = CreateCube("Ground", null, new Vector3(0f, -0.5f, 0f), new Vector3(52f, 1f, 52f), new Color(0.09f, 0.11f, 0.1f));
            for (int i = 0; i < 30; i++)
            {
                Vector3 pos = new Vector3(Random.Range(-23f, 23f), 0.3f, Random.Range(-23f, 23f));
                if (pos.magnitude < 6f) continue;
                Vector3 scale = new Vector3(Random.Range(1.5f, 4f), Random.Range(1.2f, 3.5f), Random.Range(1.5f, 4f));
                CreateCube("Ruin", null, new Vector3(pos.x, scale.y * 0.5f, pos.z), scale, new Color(0.12f, 0.13f, 0.14f));
            }
            CreateCube("Wall N", null, new Vector3(0, 2.5f, 26), new Vector3(54, 5, 1), Color.black);
            CreateCube("Wall S", null, new Vector3(0, 2.5f, -26), new Vector3(54, 5, 1), Color.black);
            CreateCube("Wall E", null, new Vector3(26, 2.5f, 0), new Vector3(1, 5, 54), Color.black);
            CreateCube("Wall W", null, new Vector3(-26, 2.5f, 0), new Vector3(1, 5, 54), Color.black);
        }

        public static ZombieHealth CreateZombie(Vector3 position, FPSPlayer player, WaveManager manager, float hp, float speed, float damage)
        {
            GameObject root = new GameObject("Zombie");
            root.transform.position = position;
            CharacterController cc = root.AddComponent<CharacterController>();
            cc.height = 1.8f; cc.radius = 0.36f; cc.center = new Vector3(0f, 0.9f, 0f);
            Color skin = new Color(0.2f, 0.42f, 0.18f);
            GameObject body = CreateCube("Body", root.transform, new Vector3(0, 1.05f, 0), new Vector3(0.72f, 1.05f, 0.42f), skin);
            Object.Destroy(body.GetComponent<Collider>());
            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head_Hitbox"; head.transform.SetParent(root.transform, false); head.transform.localPosition = new Vector3(0, 1.75f, 0); head.transform.localScale = Vector3.one * 0.52f;
            head.GetComponent<Renderer>().material = MakeMaterial(skin);
            CreateLimb(root.transform, new Vector3(-0.52f, 1.08f, 0.12f), new Vector3(0.22f, 0.9f, 0.22f), new Vector3(55, 0, 8), skin);
            CreateLimb(root.transform, new Vector3(0.52f, 1.08f, 0.12f), new Vector3(0.22f, 0.9f, 0.22f), new Vector3(55, 0, -8), skin);
            CreateLimb(root.transform, new Vector3(-0.2f, 0.35f, 0), new Vector3(0.25f, 0.75f, 0.27f), Vector3.zero, new Color(0.08f, 0.09f, 0.1f));
            CreateLimb(root.transform, new Vector3(0.2f, 0.35f, 0), new Vector3(0.25f, 0.75f, 0.27f), Vector3.zero, new Color(0.08f, 0.09f, 0.1f));

            ZombieAI ai = root.AddComponent<ZombieAI>();
            ZombieHealth health = root.AddComponent<ZombieHealth>();
            ai.Initialize(player, speed, damage);
            health.Initialize(hp, ai, manager);
            return health;
        }

        private static void CreateLimb(Transform parent, Vector3 pos, Vector3 scale, Vector3 rot, Color color)
        {
            GameObject limb = CreateCube("Limb", parent, pos, scale, color);
            limb.transform.localRotation = Quaternion.Euler(rot);
            Object.Destroy(limb.GetComponent<Collider>());
        }

        private static HUDController CreateHUD(SupabaseLeaderboard online)
        {
            GameObject canvasObject = new GameObject("HUD");
            Canvas canvas = canvasObject.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasObject.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
            canvasObject.AddComponent<GraphicRaycaster>();
            HUDController hud = canvasObject.AddComponent<HUDController>();

            hud.healthText = Text(canvas.transform, "Health", "VIE 100", new Vector2(35, 35), new Vector2(300, 50), 28, TextAnchor.MiddleLeft);
            hud.ammoText = Text(canvas.transform, "Ammo", "30 / 120", new Vector2(-335, 35), new Vector2(300, 60), 34, TextAnchor.MiddleRight, true);
            hud.scoreText = Text(canvas.transform, "Score", "SCORE 0", new Vector2(-360, -110), new Vector2(330, 90), 23, TextAnchor.UpperRight);
            hud.waveText = Text(canvas.transform, "Wave", "VAGUE 1", new Vector2(0, -35), new Vector2(500, 55), 28, TextAnchor.MiddleCenter, true);

            Image healthBack = Image(canvas.transform, "HealthBack", new Vector2(35, 90), new Vector2(310, 20), new Color(0, 0, 0, 0.7f), new Vector2(0, 0));
            hud.healthFill = Image(healthBack.transform, "HealthFill", Vector2.zero, Vector2.zero, Color.green, new Vector2(0, 0));
            SetStretch(hud.healthFill.rectTransform, 3f); hud.healthFill.type = Image.Type.Filled; hud.healthFill.fillMethod = Image.FillMethod.Horizontal;

            Text crosshair = Text(canvas.transform, "Crosshair", "+", Vector2.zero, new Vector2(50, 50), 30, TextAnchor.MiddleCenter, true, new Vector2(0.5f, 0.5f));
            hud.hitMarker = crosshair.gameObject.AddComponent<Image>(); hud.hitMarker.color = new Color(1, 1, 1, 0); hud.hitMarker.raycastTarget = false;
            hud.damageOverlay = Image(canvas.transform, "DamageOverlay", Vector2.zero, Vector2.zero, Color.clear, new Vector2(0.5f, 0.5f)); SetStretch(hud.damageOverlay.rectTransform, 0f);

            GameObject panel = new GameObject("GameOverPanel"); panel.transform.SetParent(canvas.transform, false);
            Image panelImage = panel.AddComponent<Image>(); panelImage.color = new Color(0.015f, 0.018f, 0.022f, 0.96f);
            SetStretch(panelImage.rectTransform, 0f); hud.gameOverPanel = panel;
            hud.gameOverText = Text(panel.transform, "Result", "VOUS ÊTES MORT", new Vector2(-480, 170), new Vector2(700, 420), 34, TextAnchor.MiddleCenter, true, new Vector2(0.5f, 0.5f));
            hud.playerNameInput = Input(panel.transform, new Vector2(-480, -90), new Vector2(420, 60));
            hud.submitButton = Button(panel.transform, "ENREGISTRER LE SCORE", new Vector2(-480, -175), new Vector2(420, 62), new Color(0.65f, 0.06f, 0.04f));
            hud.restartButton = Button(panel.transform, "REJOUER", new Vector2(-480, -260), new Vector2(420, 62), new Color(0.12f, 0.14f, 0.16f));
            hud.statusText = Text(panel.transform, "Status", "", new Vector2(-480, -340), new Vector2(600, 50), 19, TextAnchor.MiddleCenter, false, new Vector2(0.5f, 0.5f));
            hud.leaderboardText = Text(panel.transform, "Leaderboard", "TOP 10 MONDIAL", new Vector2(430, 10), new Vector2(650, 720), 23, TextAnchor.MiddleLeft, false, new Vector2(0.5f, 0.5f));

            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            hud.Initialize(online);
            return hud;
        }

        private static Text Text(Transform parent, string name, string value, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment, bool bold = false, Vector2? anchor = null)
        {
            GameObject obj = new GameObject(name); obj.transform.SetParent(parent, false);
            Text text = obj.AddComponent<Text>(); text.font = defaultFont; text.text = value; text.fontSize = fontSize; text.alignment = alignment; text.color = Color.white; text.fontStyle = bold ? FontStyle.Bold : FontStyle.Normal;
            text.horizontalOverflow = HorizontalWrapMode.Wrap; text.verticalOverflow = VerticalWrapMode.Overflow;
            RectTransform rect = text.rectTransform; Vector2 a = anchor ?? (position.x < 0 ? new Vector2(1, position.y < 0 ? 1 : 0) : new Vector2(0, position.y < 0 ? 1 : 0));
            rect.anchorMin = a; rect.anchorMax = a; rect.pivot = a; rect.anchoredPosition = position; rect.sizeDelta = size;
            return text;
        }

        private static Image Image(Transform parent, string name, Vector2 position, Vector2 size, Color color, Vector2 anchor)
        {
            GameObject obj = new GameObject(name); obj.transform.SetParent(parent, false); Image image = obj.AddComponent<Image>(); image.color = color;
            RectTransform rect = image.rectTransform; rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = anchor; rect.anchoredPosition = position; rect.sizeDelta = size; return image;
        }

        private static InputField Input(Transform parent, Vector2 position, Vector2 size)
        {
            Image bg = Image(parent, "PlayerName", position, size, new Color(0.12f, 0.13f, 0.15f), new Vector2(0.5f, 0.5f));
            InputField input = bg.gameObject.AddComponent<InputField>();
            Text field = Text(bg.transform, "Text", "", Vector2.zero, size - new Vector2(28, 8), 24, TextAnchor.MiddleLeft, false, new Vector2(0.5f, 0.5f));
            Text placeholder = Text(bg.transform, "Placeholder", "Nom du survivant", Vector2.zero, size - new Vector2(28, 8), 24, TextAnchor.MiddleLeft, false, new Vector2(0.5f, 0.5f)); placeholder.color = new Color(1, 1, 1, 0.38f);
            input.textComponent = field; input.placeholder = placeholder; input.characterLimit = 20; return input;
        }

        private static Button Button(Transform parent, string label, Vector2 position, Vector2 size, Color color)
        {
            Image bg = Image(parent, label, position, size, color, new Vector2(0.5f, 0.5f)); Button button = bg.gameObject.AddComponent<Button>(); button.targetGraphic = bg;
            Text(bg.transform, "Label", label, Vector2.zero, size, 21, TextAnchor.MiddleCenter, true, new Vector2(0.5f, 0.5f)); return button;
        }

        private static void SetStretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one; rect.offsetMin = Vector2.one * inset; rect.offsetMax = Vector2.one * -inset;
        }

        private static GameObject CreateCube(string name, Transform parent, Vector3 position, Vector3 scale, Color color)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube); obj.name = name;
            if (parent != null) { obj.transform.SetParent(parent, false); obj.transform.localPosition = position; } else obj.transform.position = position;
            obj.transform.localScale = scale; obj.GetComponent<Renderer>().material = MakeMaterial(color); return obj;
        }

        public static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Standard");
            Material material = new Material(shader); material.color = color; material.SetFloat("_Glossiness", 0.15f); return material;
        }
    }
}
