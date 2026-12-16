using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UiText = UnityEngine.UI.Text;   // NUnit.Framework also defines a type called Text
using NeonReels.EditorTools;

namespace NeonReels.Tests
{
    /// <summary>Unity-only EditMode tests: generate the scene, then verify hierarchy, wiring and import settings.</summary>
    [TestFixture]
    public class SceneBuilderTests
    {
        [OneTimeSetUp]
        public void BuildAndOpen()
        {
            NeonReelsSceneBuilder.BuildScene();
            EditorSceneManager.OpenScene(NeonReelsSceneBuilder.ScenePath, OpenSceneMode.Single);
        }

        private static Transform Find(string name)
        {
            var go = GameObject.Find(name);
            if (go != null) return go.transform;
            // GameObject.Find skips inactive objects (e.g. Lever Down)
            foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
                if (t.name == name && t.gameObject.scene.IsValid()) return t;
            return null;
        }

        [Test]
        public void SceneFileExistsAndIsInBuildSettings()
        {
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<SceneAsset>(NeonReelsSceneBuilder.ScenePath));
            Assert.AreEqual(1, EditorBuildSettings.scenes.Length);
            Assert.AreEqual(NeonReelsSceneBuilder.ScenePath, EditorBuildSettings.scenes[0].path);
            Assert.IsTrue(EditorBuildSettings.scenes[0].enabled);
        }

        [Test]
        public void RequiredObjectsExist()
        {
            string[] names =
            {
                NeonReelsSceneBuilder.Names.Canvas, NeonReelsSceneBuilder.Names.Camera, NeonReelsSceneBuilder.Names.EventSystem,
                NeonReelsSceneBuilder.Names.Controller, NeonReelsSceneBuilder.Names.Background, NeonReelsSceneBuilder.Names.CabinetBase,
                NeonReelsSceneBuilder.Names.Reel1, NeonReelsSceneBuilder.Names.Reel2, NeonReelsSceneBuilder.Names.Reel3,
                NeonReelsSceneBuilder.Names.Payline, NeonReelsSceneBuilder.Names.CabinetFront, NeonReelsSceneBuilder.Names.ScoreText,
                NeonReelsSceneBuilder.Names.StatusText, NeonReelsSceneBuilder.Names.SpinButton, NeonReelsSceneBuilder.Names.ResetButton,
                NeonReelsSceneBuilder.Names.LeverUp, NeonReelsSceneBuilder.Names.LeverDown, NeonReelsSceneBuilder.Names.LeverHit
            };
            foreach (string n in names) Assert.IsNotNull(Find(n), "missing object: " + n);
        }

        [Test]
        public void DrawOrder_BaseThenReelsThenPaylineThenFrontOverlay()
        {
            int bg = Find(NeonReelsSceneBuilder.Names.Background).GetSiblingIndex();
            int baseIdx = Find(NeonReelsSceneBuilder.Names.CabinetBase).GetSiblingIndex();
            int r1 = Find(NeonReelsSceneBuilder.Names.Reel1).GetSiblingIndex();
            int r2 = Find(NeonReelsSceneBuilder.Names.Reel2).GetSiblingIndex();
            int r3 = Find(NeonReelsSceneBuilder.Names.Reel3).GetSiblingIndex();
            int line = Find(NeonReelsSceneBuilder.Names.Payline).GetSiblingIndex();
            int front = Find(NeonReelsSceneBuilder.Names.CabinetFront).GetSiblingIndex();
            int lever = Find(NeonReelsSceneBuilder.Names.LeverHit).GetSiblingIndex();
            Assert.Less(bg, baseIdx);
            Assert.Less(baseIdx, r1);
            Assert.Less(r1, r2); Assert.Less(r2, r3);
            Assert.Less(r3, line);
            Assert.Less(line, front);
            Assert.Less(front, lever, "lever hit area must be above the overlay to receive clicks");
        }

        [Test]
        public void ReelWindowsMatchMeasuredArtRectangles()
        {
            string[] reels = { NeonReelsSceneBuilder.Names.Reel1, NeonReelsSceneBuilder.Names.Reel2, NeonReelsSceneBuilder.Names.Reel3 };
            for (int i = 0; i < 3; i++)
            {
                var rt = (RectTransform)Find(reels[i]);
                Assert.AreEqual(NeonReelsLayout.ReelX(i), rt.anchoredPosition.x, 0.01f);
                Assert.AreEqual(NeonReelsLayout.ReelY, rt.anchoredPosition.y, 0.01f);
                Assert.AreEqual(NeonReelsLayout.WindowWidth, rt.sizeDelta.x, 0.01f);
                Assert.AreEqual(NeonReelsLayout.WindowHeight, rt.sizeDelta.y, 0.01f);
                Assert.IsNotNull(rt.GetComponent<RectMask2D>(), "reel window must clip its cells");
                Assert.AreEqual(5, rt.childCount);
            }
        }

        [Test]
        public void ControllerReferencesAreAllWired()
        {
            var controller = Object.FindObjectOfType<SlotGameUI>();
            Assert.IsNotNull(controller);
            var so = new SerializedObject(controller);
            foreach (string field in new[] { "scoreText", "statusText", "spinButton", "resetButton", "leverButton", "leverUp", "leverDown", "paylineImage" })
                Assert.IsNotNull(so.FindProperty(field).objectReferenceValue, field + " is not wired");
            var reels = so.FindProperty("reels");
            Assert.AreEqual(3, reels.arraySize);
            for (int i = 0; i < 3; i++) Assert.IsNotNull(reels.GetArrayElementAtIndex(i).objectReferenceValue);
        }

        [Test]
        public void EachReelPersistsItsIntendedInitialSymbol()
        {
            string[] names = { NeonReelsSceneBuilder.Names.Reel1, NeonReelsSceneBuilder.Names.Reel2, NeonReelsSceneBuilder.Names.Reel3 };
            SlotSymbol[] expected = { SlotSymbol.Seven, SlotSymbol.Cherries, SlotSymbol.Bell };
            for (int i = 0; i < names.Length; i++)
            {
                var reel = GameObject.Find(names[i]).GetComponent<ReelView>();
                var so = new SerializedObject(reel);
                Assert.AreEqual((int)expected[i], so.FindProperty("initialSymbol").enumValueIndex, names[i]);
            }
        }

        [Test]
        public void EachReelHasFourSymbolSpritesInEnumOrder()
        {
            string[] expected = { "slot-symbol1", "slot-symbol2", "slot-symbol3", "slot-symbol4" };
            foreach (var view in Object.FindObjectsOfType<ReelView>())
            {
                var so = new SerializedObject(view);
                var sprites = so.FindProperty("symbolSprites");
                Assert.AreEqual(4, sprites.arraySize);
                for (int i = 0; i < 4; i++)
                {
                    var sprite = sprites.GetArrayElementAtIndex(i).objectReferenceValue as Sprite;
                    Assert.IsNotNull(sprite, "sprite " + i);
                    Assert.AreEqual(expected[i], sprite.name);
                }
                var cells = so.FindProperty("cells");
                Assert.AreEqual(5, cells.arraySize);
                for (int i = 0; i < 5; i++) Assert.IsNotNull(cells.GetArrayElementAtIndex(i).objectReferenceValue);
            }
        }

        [Test]
        public void ButtonsHaveTargetGraphicsAndLabels()
        {
            foreach (string n in new[] { NeonReelsSceneBuilder.Names.SpinButton, NeonReelsSceneBuilder.Names.ResetButton })
            {
                var b = Find(n).GetComponent<Button>();
                Assert.IsNotNull(b);
                Assert.IsNotNull(b.targetGraphic);
                Assert.IsNotNull(b.GetComponentInChildren<UiText>());
                Assert.IsNotNull(b.GetComponentInChildren<UiText>().font, "label font missing");
            }
        }

        [Test]
        public void CameraAndCanvasAreConfigured()
        {
            Assert.IsNotNull(Camera.main, "scene needs a camera so the Game view does not say 'No cameras rendering'");
            var canvas = Find(NeonReelsSceneBuilder.Names.Canvas).GetComponent<Canvas>();
            Assert.AreEqual(RenderMode.ScreenSpaceOverlay, canvas.renderMode);
            var scaler = canvas.GetComponent<CanvasScaler>();
            Assert.AreEqual(NeonReelsLayout.ReferenceWidth, scaler.referenceResolution.x);
            Assert.AreEqual(NeonReelsLayout.ReferenceHeight, scaler.referenceResolution.y);
            Assert.IsNotNull(canvas.GetComponent<ResponsiveCanvasScaler>());
        }

        [Test]
        public void BackgroundStretchesWithoutLetterboxing()
        {
            var bg = Find(NeonReelsSceneBuilder.Names.Background).GetComponent<Image>();
            Assert.IsFalse(bg.preserveAspect);
            var rt = bg.rectTransform;
            Assert.AreEqual(Vector2.zero, rt.anchorMin);
            Assert.AreEqual(Vector2.one, rt.anchorMax);
        }

        [Test]
        public void ArtworkIsImportedAsUncompressedSprites()
        {
            foreach (string guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/NeonReels/Art" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".png")) continue;
                var ti = (TextureImporter)AssetImporter.GetAtPath(path);
                Assert.AreEqual(TextureImporterType.Sprite, ti.textureType, path);
                Assert.IsFalse(ti.mipmapEnabled, path);
                Assert.IsTrue(ti.alphaIsTransparency, path);
                Assert.AreEqual(TextureImporterCompression.Uncompressed, ti.textureCompression, path);
            }
        }

        [Test]
        public void SymbolArtIs96pxAndFitsTheReelWindow()
        {
            for (int i = 1; i <= 4; i++)
            {
                var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/NeonReels/Art/slot-symbol" + i + ".png");
                Assert.IsNotNull(sprite);
                Assert.AreEqual(96f, sprite.rect.width);
                Assert.AreEqual(96f, sprite.rect.height);
            }
        }

        [Test]
        public void UnitySymbolRandomProducesAllSymbolsRoughlyUniformly()
        {
            var rnd = new UnitySymbolRandom();
            var counts = new int[SlotSymbols.Count];
            const int draws = 4000;
            for (int i = 0; i < draws; i++) counts[(int)rnd.NextSymbol()]++;
            foreach (int c in counts)
            {
                Assert.Greater(c, draws * 0.15, "a symbol is under-represented");
                Assert.Less(c, draws * 0.35, "a symbol is over-represented");
            }
        }
    }
}
