using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace NeonReels.EditorTools
{
    /// <summary>Generates Assets/NeonReels/Scenes/NeonReels.unity reproducibly from the supplied artwork.
    /// Menu: Neon Reels > Build Demo Scene.  Batch mode: -executeMethod NeonReels.EditorTools.NeonReelsSceneBuilder.BuildSceneBatch</summary>
    public static class NeonReelsSceneBuilder
    {
        public const string ArtFolder = "Assets/NeonReels/Art/";
        public const string SceneFolder = "Assets/NeonReels/Scenes";
        public const string ScenePath = SceneFolder + "/NeonReels.unity";

        /// <summary>Object names, shared with the tests. Sibling order below = draw order (back to front).</summary>
        public static class Names
        {
            public const string Canvas = "Canvas";
            public const string Camera = "Main Camera";
            public const string EventSystem = "EventSystem";
            public const string Controller = "Slot Game Controller";
            public const string Background = "Background";
            public const string Title = "Title";
            public const string CabinetBase = "Cabinet Base";
            public const string LeverUp = "Lever Up";
            public const string LeverDown = "Lever Down";
            public const string Reel1 = "Reel 1";
            public const string Reel2 = "Reel 2";
            public const string Reel3 = "Reel 3";
            public const string Payline = "Payline";
            public const string CabinetFront = "Cabinet Front Overlay";
            public const string LeverHit = "Lever Hit Area";
            public const string ScorePanel = "Score Panel";
            public const string ScoreText = "Score Text";
            public const string StatusText = "Status Text";
            public const string SpinButton = "Spin Button";
            public const string ResetButton = "New Game Button";
        }

        // Visible (opaque) bounding boxes of the padded panel sprites, measured from the PNG alpha.
        private const float PopupTexW = 1730f, PopupTexH = 873f, PopupBoxW = 1565f, PopupBoxH = 737f;
        private const float BoxTexW = 658f, BoxTexH = 277f, BoxBoxW = 566f, BoxBoxH = 206f;

        [MenuItem("Neon Reels/Build Demo Scene")]
        public static void BuildFromMenu()
        {
            BuildScene();
            if (!Application.isBatchMode)
                EditorUtility.DisplayDialog("Neon Reels", "Scene created at " + ScenePath + ". Open it and press Play.", "OK");
        }

        public static void BuildSceneBatch() { BuildScene(); }

        public static void BuildScene()
        {
            PlayerSettings.colorSpace = ColorSpace.Gamma;   // art was authored for gamma-space blending
            AssetDatabase.Refresh();
            ConfigureArt();
            Directory.CreateDirectory(SceneFolder);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera();

            var canvasGO = new GameObject(Names.Canvas, typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster), typeof(ResponsiveCanvasScaler));
            var canvas = canvasGO.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGO.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(NeonReelsLayout.ReferenceWidth, NeonReelsLayout.ReferenceHeight);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 1f;

            new GameObject(Names.EventSystem, typeof(EventSystem), typeof(StandaloneInputModule));
            Transform root = canvasGO.transform;

            // ---- back to front -----------------------------------------------------------
            var bg = CreateImage(Names.Background, root, Load("bg_gradient.png"), false);
            Stretch(bg.rectTransform);

            var title = CreateText(Names.Title, root, "NEON REELS", 64, FontStyle.Bold,
                new Color(0.62f, 0.85f, 1f), new Vector2(0f, NeonReelsLayout.TitleY), new Vector2(900f, 90f));
            var glow = title.gameObject.AddComponent<Outline>();
            glow.effectColor = new Color(0.55f, 0.2f, 1f, 0.8f);
            glow.effectDistance = new Vector2(3f, -3f);

            Vector2 cabinetPos = new Vector2(0f, NeonReelsLayout.CabinetY);
            Vector2 cabinetSize = new Vector2(NeonReelsLayout.ArtWidth, NeonReelsLayout.ArtHeight);

            var cabinet = CreateImage(Names.CabinetBase, root, Load("slot-machine1.png"), false);
            SetRect(cabinet.rectTransform, cabinetPos, cabinetSize);

            var leverUp = CreateImage(Names.LeverUp, root, Load("slot-machine2.png"), false);
            SetRect(leverUp.rectTransform, cabinetPos, cabinetSize);
            var leverDown = CreateImage(Names.LeverDown, root, Load("slot-machine3.png"), false);
            SetRect(leverDown.rectTransform, cabinetPos, cabinetSize);
            leverDown.gameObject.SetActive(false);

            Sprite[] symbols =
            {
                Load("slot-symbol1.png"), Load("slot-symbol2.png"), Load("slot-symbol3.png"), Load("slot-symbol4.png")
            };

            // Reels sit between the base and the front overlay, whose windows are transparent holes.
            string[] reelNames = { Names.Reel1, Names.Reel2, Names.Reel3 };
            var reelViews = new ReelView[3];
            SlotSymbol[] initial = { SlotSymbol.Seven, SlotSymbol.Cherries, SlotSymbol.Bell };
            for (int i = 0; i < 3; i++)
            {
                var reelGO = new GameObject(reelNames[i], typeof(RectTransform), typeof(RectMask2D), typeof(ReelView));
                reelGO.transform.SetParent(root, false);
                SetRect(reelGO.GetComponent<RectTransform>(),
                    new Vector2(NeonReelsLayout.ReelX(i), NeonReelsLayout.ReelY),
                    new Vector2(NeonReelsLayout.WindowWidth, NeonReelsLayout.WindowHeight));

                var cells = new Image[5];
                for (int k = 0; k < cells.Length; k++)
                {
                    cells[k] = CreateImage("Cell " + k, reelGO.transform, null, false);
                    SetRect(cells[k].rectTransform, Vector2.zero, new Vector2(NeonReelsLayout.SymbolSize, NeonReelsLayout.SymbolSize));
                }

                var view = reelGO.GetComponent<ReelView>();
                var so = new SerializedObject(view);
                SetObjectArray(so.FindProperty("cells"), cells);
                SetObjectArray(so.FindProperty("symbolSprites"), symbols);
                so.FindProperty("initialSymbol").enumValueIndex = (int)initial[i];
                so.ApplyModifiedPropertiesWithoutUndo();
                reelViews[i] = view;
            }

            var payline = CreateImage(Names.Payline, root, null, false);
            payline.color = new Color(1f, 0.45f, 0.2f, 0.55f);
            SetRect(payline.rectTransform,
                new Vector2(NeonReelsLayout.PaylineX, NeonReelsLayout.ReelY),
                new Vector2(NeonReelsLayout.PaylineWidth, NeonReelsLayout.PaylineThickness));

            var front = CreateImage(Names.CabinetFront, root, Load("slot-machine4.png"), false);
            SetRect(front.rectTransform, cabinetPos, cabinetSize);

            // Transparent, clickable area over the lever arm (above the front overlay so it receives clicks).
            var leverHit = CreateImage(Names.LeverHit, root, null, true);
            leverHit.color = new Color(1f, 1f, 1f, 0f);
            SetRect(leverHit.rectTransform,
                new Vector2(NeonReelsLayout.LeverX, NeonReelsLayout.LeverY),
                new Vector2(NeonReelsLayout.LeverWidth, NeonReelsLayout.LeverHeight));
            var leverButton = leverHit.gameObject.AddComponent<Button>();
            leverButton.targetGraphic = leverHit;
            leverButton.transition = Selectable.Transition.None;
            NoNavigation(leverButton);

            var scorePanel = CreateImage(Names.ScorePanel, root, Load("popup.png"), false);
            scorePanel.preserveAspect = false;
            SetVisibleSize(scorePanel.rectTransform, new Vector2(0f, NeonReelsLayout.ScorePanelY),
                new Vector2(430f, 110f), PopupTexW, PopupTexH, PopupBoxW, PopupBoxH);
            var score = CreateText(Names.ScoreText, root, SlotGameUI.ScorePrefix + SlotGameModel.StartingScore, 46, FontStyle.Bold,
                Color.white, new Vector2(0f, NeonReelsLayout.ScorePanelY), new Vector2(390f, 80f));
            var shadow = score.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.6f);
            shadow.effectDistance = new Vector2(2f, -2f);

            var status = CreateText(Names.StatusText, root, SlotGameUI.MsgReady, 30, FontStyle.Normal,
                new Color(0.72f, 0.9f, 1f), new Vector2(0f, NeonReelsLayout.StatusY), new Vector2(940f, 56f));

            var spin = CreateButton(Names.SpinButton, root, "SPIN (10 PTS)",
                new Vector2(-NeonReelsLayout.ButtonOffsetX, NeonReelsLayout.ButtonsY), Color.white);
            var reset = CreateButton(Names.ResetButton, root, "NEW GAME",
                new Vector2(NeonReelsLayout.ButtonOffsetX, NeonReelsLayout.ButtonsY), new Color(0.78f, 0.9f, 1f));

            // ---- controller & wiring -----------------------------------------------------
            var controllerGO = new GameObject(Names.Controller);
            var controller = controllerGO.AddComponent<SlotGameUI>();
            var cso = new SerializedObject(controller);
            SetObjectArray(cso.FindProperty("reels"), reelViews);
            cso.FindProperty("scoreText").objectReferenceValue = score;
            cso.FindProperty("statusText").objectReferenceValue = status;
            cso.FindProperty("spinButton").objectReferenceValue = spin;
            cso.FindProperty("resetButton").objectReferenceValue = reset;
            cso.FindProperty("leverButton").objectReferenceValue = leverButton;
            cso.FindProperty("leverUp").objectReferenceValue = leverUp.gameObject;
            cso.FindProperty("leverDown").objectReferenceValue = leverDown.gameObject;
            cso.FindProperty("paylineImage").objectReferenceValue = payline;
            cso.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }

        // ---- asset import -----------------------------------------------------------------
        /// <summary>Makes every PNG a clean UI sprite: no mipmaps, uncompressed, full-rect mesh, gamma.</summary>
        public static void ConfigureArt()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { ArtFolder.TrimEnd('/') }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".png")) continue;   // the reference .gif is not used by the game
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;

                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.sRGBTexture = true;
                importer.isReadable = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.maxTextureSize = 2048;
                importer.textureCompression = TextureImporterCompression.Uncompressed;

                var settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                settings.spriteAlignment = (int)SpriteAlignment.Center;
                importer.SetTextureSettings(settings);

                importer.SaveAndReimport();
            }
        }

        // ---- helpers ----------------------------------------------------------------------
        private static void CreateCamera()
        {
            var go = new GameObject(Names.Camera, typeof(Camera));
            go.tag = "MainCamera";
            var cam = go.GetComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.03f, 0.02f, 0.10f, 1f);
            cam.orthographic = true;
            cam.depth = -1f;
        }

        private static Sprite Load(string file)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtFolder + file);
            if (sprite == null) Debug.LogError("NeonReels: missing or non-sprite asset " + ArtFolder + file);
            return sprite;
        }

        private static Image CreateImage(string name, Transform parent, Sprite sprite, bool raycast)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.preserveAspect = true;
            image.raycastTarget = raycast;
            return image;
        }

        private static Font BuiltinFont()
        {
            // Unity 2022.2+ renamed the built-in font; "Arial.ttf" now throws.
            Font font = null;
            try { font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
            if (font == null) { try { font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { } }
            if (font == null) font = Font.CreateDynamicFontFromOSFont("Arial", 16);
            return font;
        }

        private static Text CreateText(string name, Transform parent, string value, int size, FontStyle style,
            Color color, Vector2 pos, Vector2 dimensions)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var t = go.GetComponent<Text>();
            t.text = value;
            t.font = BuiltinFont();
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            SetRect(t.rectTransform, pos, dimensions);
            return t;
        }

        private static Button CreateButton(string name, Transform parent, string label, Vector2 pos, Color tint)
        {
            var image = CreateImage(name, parent, Load("slot_machine_Middle_box.png"), true);
            image.preserveAspect = false;
            image.color = tint;
            SetVisibleSize(image.rectTransform, pos, new Vector2(300f, 84f), BoxTexW, BoxTexH, BoxBoxW, BoxBoxH);

            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.ColorTint;
            ColorBlock colors = button.colors;
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.6f);
            button.colors = colors;
            NoNavigation(button);

            var text = CreateText("Label", image.transform, label, 30, FontStyle.Bold, Color.white, Vector2.zero, new Vector2(280f, 70f));
            var shadow = text.gameObject.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0f, 0f, 0.7f);
            shadow.effectDistance = new Vector2(2f, -2f);
            return button;
        }

        private static void NoNavigation(Selectable s)
        {
            var nav = s.navigation;
            nav.mode = Navigation.Mode.None;
            s.navigation = nav;
        }

        private static void SetObjectArray(SerializedProperty array, Object[] values)
        {
            array.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
                array.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetRect(RectTransform rt, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
        }

        /// <summary>Sizes a padded sprite so that its OPAQUE part measures visibleSize.</summary>
        private static void SetVisibleSize(RectTransform rt, Vector2 pos, Vector2 visibleSize,
            float texW, float texH, float boxW, float boxH)
        {
            SetRect(rt, pos, new Vector2(visibleSize.x * texW / boxW, visibleSize.y * texH / boxH));
        }
    }
}
