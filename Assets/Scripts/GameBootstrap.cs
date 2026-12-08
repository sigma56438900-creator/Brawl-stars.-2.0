using UnityEngine;
using UnityEngine.UI;

namespace BrawlTwo
{
    public class GameBootstrap : MonoBehaviour
    {
        public static GameBootstrap Instance;
        public FighterController Player { get; private set; }
        public Text StatusText { get; private set; }
        public Text HealthText { get; private set; }
        public GameObject MenuPanel { get; private set; }
        public GameObject HudPanel { get; private set; }
        private Canvas canvas;
        private GameObject matchRoot;
        private int botsRemaining;
        private bool matchActive;

        private void Awake()
        {
            Instance = this;
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            CreateCamera();
            CreateLighting();
            CreateCanvas();
            ShowMainMenu();
        }

        private void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var cam = cameraObject.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.13f, 0.19f, 0.25f);
            cam.orthographic = true;
            cam.orthographicSize = 9.5f;
            cameraObject.transform.position = new Vector3(0, 18, -8);
            cameraObject.transform.rotation = Quaternion.Euler(62, 0, 0);
            cameraObject.AddComponent<AudioListener>();
        }

        private void CreateLighting()
        {
            var lightObject = new GameObject("Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            lightObject.transform.rotation = Quaternion.Euler(50, -30, 0);
            RenderSettings.ambientLight = new Color(0.72f, 0.72f, 0.72f);
        }

        private void CreateCanvas()
        {
            var root = new GameObject("Game Canvas");
            canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
        }

        private Text MakeText(Transform parent, string value, int size, Vector2 anchor, Vector2 position, Vector2 dimensions, Color color)
        {
            var go = new GameObject("Text - " + value);
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position; rect.sizeDelta = dimensions;
            var text = go.AddComponent<Text>();
            text.text = value; text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = size; text.fontStyle = FontStyle.Bold;
            text.alignment = TextAnchor.MiddleCenter; text.color = color;
            return text;
        }

        private Button MakeButton(Transform parent, string label, Vector2 anchor, Vector2 position, Vector2 size, Color color, UnityEngine.Events.UnityAction action)
        {
            var go = new GameObject(label + " Button");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = anchor; rect.anchorMax = anchor; rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position; rect.sizeDelta = size;
            var image = go.AddComponent<Image>(); image.color = color;
            var button = go.AddComponent<Button>(); button.targetGraphic = image; button.onClick.AddListener(action);
            MakeText(go.transform, label,  thirtyTwo(), new Vector2(0.5f,0.5f), Vector2.zero, size, Color.white);
            return button;
        }

        private int thirtyTwo() { return 32; }

        private void ShowMainMenu()
        {
            matchActive = false;
            if (matchRoot != null) Destroy(matchRoot);
            ClearPanels();
            MenuPanel = MakePanel("Main Menu");
            MakeText(MenuPanel.transform, "BRAWL", 94, new Vector2(0.5f, 0.78f), Vector2.zero, new Vector2(800, 120), new Color(1f, 0.82f, 0.12f));
            MakeText(MenuPanel.transform, "STARS 2.0", 58, new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(700, 85), new Color(0.8f, 0.35f, 1f));
            MakeText(MenuPanel.transform, "OFFLINE ARENA • DESERT SHOWDOWN", 24, new Vector2(0.5f, 0.56f), Vector2.zero, new Vector2(900, 50), Color.white);
            MakeButton(MenuPanel.transform, "PLAY", new Vector2(0.5f, 0.28f), Vector2.zero, new Vector2(380, 110), new Color(0.13f, 0.65f, 0.32f), StartMatch);
            MakeText(MenuPanel.transform, "FIRST PROTOTYPE", 20, new Vector2(0.5f, 0.08f), Vector2.zero, new Vector2(500, 40), new Color(0.8f,0.85f,0.9f));
        }

        private GameObject MakePanel(string name)
        {
            var go = new GameObject(name);
            go.transform.SetParent(canvas.transform, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
            var image = go.AddComponent<Image>(); image.color = new Color(0.06f, 0.09f, 0.15f, 0.78f);
            return go;
        }

        private void ClearPanels()
        {
            if (MenuPanel != null) Destroy(MenuPanel);
            if (HudPanel != null) Destroy(HudPanel);
        }

        public void StartMatch()
        {
            ClearPanels();
            if (matchRoot != null) Destroy(matchRoot);
            matchRoot = new GameObject("Match World");
            BuildArena();
            BuildFighters();
            CreateHud();
            matchActive = true;
            UpdateStatus("TAKE DOWN ALL BOTS");
        }

        private void BuildArena()
        {
            CreatePrimitive(PrimitiveType.Plane, "Desert Floor", new Vector3(0,-0.2f,0), new Vector3(2,1,2), new Color(0.78f,0.58f,0.30f));
            for (int x=-9; x<=9; x+=2)
            {
                CreatePrimitive(PrimitiveType.Cube, "Outer Wall", new Vector3(x,0.5f,10), new Vector3(1.9f,1.3f,0.8f), new Color(0.52f,0.25f,0.15f));
                CreatePrimitive(PrimitiveType.Cube, "Outer Wall", new Vector3(x,0.5f,-10), new Vector3(1.9f,1.3f,0.8f), new Color(0.52f,0.25f,0.15f));
            }
            for (int z=-8; z<=8; z+=2)
            {
                CreatePrimitive(PrimitiveType.Cube, "Outer Wall", new Vector3(-10,0.5f,z), new Vector3(0.8f,1.3f,1.9f), new Color(0.52f,0.25f,0.15f));
                CreatePrimitive(PrimitiveType.Cube, "Outer Wall", new Vector3(10,0.5f,z), new Vector3(0.8f,1.3f,1.9f), new Color(0.52f,0.25f,0.15f));
            }
            Vector3[] rocks = { new Vector3(-4,0.65f,2), new Vector3(4,0.65f,2), new Vector3(-4,0.65f,-3), new Vector3(4,0.65f,-3) };
            foreach (var p in rocks) CreatePrimitive(PrimitiveType.Cube, "Sandstone Cover", p, new Vector3(2.4f,1.3f,1.1f), new Color(0.60f,0.31f,0.18f));
            Vector3[] crates = { new Vector3(-7,0.55f,-2), new Vector3(7,0.55f,3), new Vector3(0,0.55f,7) };
            foreach (var p in crates) CreatePrimitive(PrimitiveType.Cube, "Supply Crate", p, Vector3.one, new Color(0.48f,0.27f,0.10f));
            Vector3[] bushSpots = { new Vector3(-7,0,5), new Vector3(7,0,-5), new Vector3(-1,0,-7), new Vector3(2,0,5) };
            foreach (var p in bushSpots)
            {
                var bush = CreatePrimitive(PrimitiveType.Sphere, "Desert Bush", p + Vector3.up*0.35f, new Vector3(2.1f,0.7f,1.4f), new Color(0.30f,0.55f,0.20f));
                bush.GetComponent<Collider>().isTrigger = true;
            }
        }

        private GameObject CreatePrimitive(PrimitiveType type, string name, Vector3 position, Vector3 scale, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            if (matchRoot != null) go.transform.SetParent(matchRoot.transform, true);
            go.name = name; go.transform.position = position; go.transform.localScale = scale;
            var renderer = go.GetComponent<Renderer>();
            renderer.material = new Material(Shader.Find("Standard"));
            renderer.material.color = color;
            return go;
        }

        private void BuildFighters()
        {
            var playerObject = CreateFighter("VIOLET • PLAYER", new Vector3(0,0.9f,-6), new Color(0.28f,0.55f,1f), true);
            Player = playerObject.AddComponent<FighterController>();
            Player.IsPlayer = true;
            botsRemaining = 3;
            Vector3[] starts = { new Vector3(-6,0.9f,5), new Vector3(6,0.9f,5), new Vector3(0,0.9f,7) };
            for (int i=0;i<starts.Length;i++)
            {
                var bot = CreateFighter("BOT " + (i+1), starts[i], new Color(0.90f,0.25f,0.20f), false);
                var botFighter = bot.AddComponent<FighterController>();
                botFighter.IsPlayer = false;
                var ai = bot.AddComponent<BotController>();
                ai.Target = Player;
            }
        }

        private GameObject CreateFighter(string name, Vector3 position, Color bodyColor, bool player)
        {
            var root = new GameObject(name);
            if (matchRoot != null) root.transform.SetParent(matchRoot.transform, true);
            root.transform.position = position;
            var body = CreatePrimitive(PrimitiveType.Capsule, "Body", position, new Vector3(0.9f,1.05f,0.8f), bodyColor);
            body.transform.SetParent(root.transform, true);
            var head = CreatePrimitive(PrimitiveType.Sphere, "Head", position + new Vector3(0,1.05f,0), new Vector3(0.9f,0.85f,0.85f), new Color(1f,0.72f,0.48f));
            head.transform.SetParent(root.transform, true);
            if (player)
            {
                var hair = CreatePrimitive(PrimitiveType.Sphere, "Purple Hair", position + new Vector3(0,1.48f,-0.12f), new Vector3(0.95f,0.55f,0.9f), new Color(0.48f,0.12f,0.78f));
                hair.transform.SetParent(root.transform, true);
                var gun = CreatePrimitive(PrimitiveType.Cylinder, "Shotgun", position + new Vector3(0.65f,0.65f,0.55f), new Vector3(0.16f,0.55f,0.16f), new Color(0.18f,0.18f,0.22f));
                gun.transform.rotation = Quaternion.Euler(90,0,0); gun.transform.SetParent(root.transform, true);
            }
            var collider = root.AddComponent<CapsuleCollider>();
            collider.center = new Vector3(0,0.8f,0); collider.height = 1.9f; collider.radius = 0.48f;
            return root;
        }

        private void CreateHud()
        {
            HudPanel = new GameObject("Match HUD");
            HudPanel.transform.SetParent(canvas.transform, false);
            var rect = HudPanel.AddComponent<RectTransform>();
            rect.anchorMin=Vector2.zero; rect.anchorMax=Vector2.one; rect.offsetMin=Vector2.zero; rect.offsetMax=Vector2.zero;
            HealthText = MakeText(HudPanel.transform, "HP 100", 30, new Vector2(0.13f,0.92f), Vector2.zero, new Vector2(260,60), Color.white);
            StatusText = MakeText(HudPanel.transform, "TAKE DOWN ALL BOTS", 28, new Vector2(0.5f,0.93f), Vector2.zero, new Vector2(600,60), Color.white);
            MakeButton(HudPanel.transform, "ATTACK", new Vector2(0.88f,0.18f), Vector2.zero, new Vector2(220,100), new Color(0.86f,0.25f,0.14f), () => { if(Player) Player.Fire(); });
            MakeButton(HudPanel.transform, "SUPER", new Vector2(0.73f,0.13f), Vector2.zero, new Vector2(150,75), new Color(0.45f,0.22f,0.85f), () => { if(Player) Player.UseSuper(); });
            MakeText(HudPanel.transform, "MOVE", 18, new Vector2(0.12f,0.12f), Vector2.zero, new Vector2(140,35), Color.white);
            var stick = new GameObject("Move Joystick");
            stick.transform.SetParent(HudPanel.transform,false);
            var sr = stick.AddComponent<RectTransform>(); sr.anchorMin=new Vector2(0.04f,0.03f); sr.anchorMax=new Vector2(0.04f,0.03f); sr.pivot=new Vector2(0,0); sr.anchoredPosition=Vector2.zero; sr.sizeDelta=new Vector2(210,210);
            var si=stick.AddComponent<Image>(); si.color=new Color(1,1,1,0.22f);
            var joystick=stick.AddComponent<VirtualJoystick>();
            var knob=new GameObject("Knob"); knob.transform.SetParent(stick.transform,false);
            var kr=knob.AddComponent<RectTransform>(); kr.anchorMin=new Vector2(0.5f,0.5f); kr.anchorMax=new Vector2(0.5f,0.5f); kr.sizeDelta=new Vector2(80,80);
            var ki=knob.AddComponent<Image>(); ki.color=new Color(1,1,1,0.65f);
            joystick.Knob=kr;
        }

        public void BotDefeated()
        {
            botsRemaining--;
            if (botsRemaining <= 0 && matchActive) EndMatch(true);
        }

        public void PlayerDefeated()
        {
            if (matchActive) EndMatch(false);
        }

        private void EndMatch(bool won)
        {
            matchActive=false;
            ClearPanels();
            var panel=MakePanel("Result");
            MakeText(panel.transform, won ? "VICTORY!" : "DEFEAT", 90, new Vector2(0.5f,0.62f), Vector2.zero, new Vector2(800,120), won ? new Color(1f,0.82f,0.12f) : new Color(1f,0.35f,0.3f));
            MakeButton(panel.transform, "PLAY AGAIN", new Vector2(0.5f,0.34f), Vector2.zero, new Vector2(380,100), new Color(0.13f,0.65f,0.32f), StartMatch);
            MakeButton(panel.transform, "MENU", new Vector2(0.5f,0.19f), Vector2.zero, new Vector2(260,75), new Color(0.25f,0.35f,0.5f), ShowMainMenu);
        }

        private void UpdateStatus(string value) { if (StatusText != null) StatusText.text=value; }
        public void UpdateHealth(int value) { if (HealthText != null) HealthText.text="HP " + value; }
    }
}
