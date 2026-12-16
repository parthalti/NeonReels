using System.Collections;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using UiText = UnityEngine.UI.Text;   // NUnit.Framework also defines a type called Text
using NeonReels.EditorTools;

namespace NeonReels.Tests
{
    /// <summary>Generates the scene before entering Play Mode (IPrebuildSetup runs in Edit Mode).</summary>
    public sealed class BuildSceneBeforePlayMode : IPrebuildSetup
    {
        public void Setup() { NeonReelsSceneBuilder.BuildScene(); }
    }

    /// <summary>Drives the real generated scene through its buttons, as a player would.</summary>
    [PrebuildSetup(typeof(BuildSceneBeforePlayMode))]
    public class SlotGamePlayModeTests
    {
        private const float SpinTimeoutSeconds = 12f;
        private SlotGameUI ui;

        [UnitySetUp]
        public IEnumerator LoadScene()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(
                NeonReelsSceneBuilder.ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            ui = Object.FindObjectOfType<SlotGameUI>();
            Assert.IsNotNull(ui, "SlotGameUI not found in scene");
        }

        private static Button ButtonNamed(string name)
        {
            return GameObject.Find(name).GetComponent<Button>();
        }

        private static UiText TextNamed(string name)
        {
            return GameObject.Find(name).GetComponent<UiText>();
        }

        private void Rig(params SlotSymbol[] symbols)
        {
            ui.UseRandomSource(new SequenceSymbolRandom(symbols));
        }

        private IEnumerator ClickSpinAndWait()
        {
            var spin = ButtonNamed(NeonReelsSceneBuilder.Names.SpinButton);
            Assert.IsTrue(spin.interactable, "spin button should be enabled");
            spin.onClick.Invoke();
            Assert.IsTrue(ui.IsSpinning, "spin should start immediately");
            float t = 0f;
            while (ui.IsSpinning && t < SpinTimeoutSeconds) { t += Time.unscaledDeltaTime; yield return null; }
            Assert.IsFalse(ui.IsSpinning, "spin did not finish within " + SpinTimeoutSeconds + "s");
            yield return null;
        }

        [UnityTest]
        public IEnumerator InitialState_Shows100Points_ThreeReels_ButtonsEnabled()
        {
            Assert.AreEqual("POINTS  100", TextNamed(NeonReelsSceneBuilder.Names.ScoreText).text);
            Assert.AreEqual(SlotGameUI.MsgReady, ui.StatusMessage);
            Assert.AreEqual(3, Object.FindObjectsOfType<ReelView>().Length);
            Assert.IsTrue(ButtonNamed(NeonReelsSceneBuilder.Names.SpinButton).interactable);
            Assert.IsTrue(ButtonNamed(NeonReelsSceneBuilder.Names.ResetButton).interactable);
            yield return null;
        }

        [UnityTest]
        public IEnumerator NonMatching_DeductsTenAndShowsNoMatch_ReelsShowResult()
        {
            Rig(SlotSymbol.Seven, SlotSymbol.Bell, SlotSymbol.Bar);
            yield return ClickSpinAndWait();
            Assert.AreEqual(90, ui.Score);
            Assert.AreEqual("POINTS  90", ui.ScoreLabel);
            Assert.AreEqual(SlotGameUI.MsgNoMatch, ui.StatusMessage);
            CollectionAssert.AreEqual(new[] { SlotSymbol.Seven, SlotSymbol.Bell, SlotSymbol.Bar }, ui.CenterSymbols);
        }

        [UnityTest]
        public IEnumerator Matching_AllFourSymbols_PayCorrectly()
        {
            var cases = new[]
            {
                new { s = SlotSymbol.Seven, award = 100 },
                new { s = SlotSymbol.Cherries, award = 60 },
                new { s = SlotSymbol.Bell, award = 40 },
                new { s = SlotSymbol.Bar, award = 25 },
            };
            foreach (var c in cases)
            {
                ui.ResetGame();
                yield return null;
                Rig(c.s, c.s, c.s);
                yield return ClickSpinAndWait();
                Assert.AreEqual(100 - 10 + c.award, ui.Score, c.s.ToString());
                Assert.AreEqual("POINTS  " + (90 + c.award), ui.ScoreLabel, c.s.ToString());
                Assert.AreEqual(SlotGameUI.WinMessage(c.s, c.award), ui.StatusMessage);
                CollectionAssert.AreEqual(new[] { c.s, c.s, c.s }, ui.CenterSymbols);
            }
        }

        [UnityTest]
        public IEnumerator SpinButtonIsDisabledWhileSpinning_AndScoreShowsCostImmediately()
        {
            Rig(SlotSymbol.Bar, SlotSymbol.Bell, SlotSymbol.Seven);
            ButtonNamed(NeonReelsSceneBuilder.Names.SpinButton).onClick.Invoke();
            yield return null;
            Assert.IsTrue(ui.IsSpinning);
            Assert.IsFalse(ButtonNamed(NeonReelsSceneBuilder.Names.SpinButton).interactable);
            Assert.AreEqual("POINTS  90", ui.ScoreLabel);
            Assert.IsFalse(ui.Spin(), "a second spin must be refused while spinning");
            float t = 0f;
            while (ui.IsSpinning && t < SpinTimeoutSeconds) { t += Time.unscaledDeltaTime; yield return null; }
            Assert.AreEqual(90, ui.Score, "refused second spin must not charge points");
        }

        [UnityTest]
        public IEnumerator LeverClick_StartsASpin()
        {
            Rig(SlotSymbol.Bar, SlotSymbol.Bell, SlotSymbol.Seven);
            ButtonNamed(NeonReelsSceneBuilder.Names.LeverHit).onClick.Invoke();
            yield return null;
            Assert.IsTrue(ui.IsSpinning);
            float t = 0f;
            while (ui.IsSpinning && t < SpinTimeoutSeconds) { t += Time.unscaledDeltaTime; yield return null; }
            Assert.AreEqual(90, ui.Score);
        }

        [UnityTest]
        public IEnumerator InsufficientPoints_TenLossesDisableSpinAndShowMessage()
        {
            var seq = new System.Collections.Generic.List<SlotSymbol>();
            for (int i = 0; i < 10; i++) { seq.Add(SlotSymbol.Seven); seq.Add(SlotSymbol.Bell); seq.Add(SlotSymbol.Bar); }
            ui.UseRandomSource(new SequenceSymbolRandom(seq));
            for (int i = 0; i < 10; i++) yield return ClickSpinAndWait();

            Assert.AreEqual(0, ui.Score);
            Assert.AreEqual("POINTS  0", ui.ScoreLabel);
            Assert.AreEqual(SlotGameUI.MsgOutOfPoints, ui.StatusMessage);
            Assert.IsFalse(ButtonNamed(NeonReelsSceneBuilder.Names.SpinButton).interactable);

            Assert.IsFalse(ui.Spin(), "spin must be refused with insufficient points");
            Assert.AreEqual(0, ui.Score);
            Assert.AreEqual(SlotGameUI.MsgNotEnough, ui.StatusMessage);
            Assert.IsFalse(ui.IsSpinning);

            // pulling the lever gives the same refusal and no spin
            ButtonNamed(NeonReelsSceneBuilder.Names.LeverHit).onClick.Invoke();
            yield return null;
            Assert.IsFalse(ui.IsSpinning);
            Assert.AreEqual(SlotGameUI.MsgNotEnough, ui.StatusMessage);
        }

        [UnityTest]
        public IEnumerator Reset_AfterRunningOut_Restores100AndReenablesSpin()
        {
            var seq = new System.Collections.Generic.List<SlotSymbol>();
            for (int i = 0; i < 10; i++) { seq.Add(SlotSymbol.Seven); seq.Add(SlotSymbol.Bell); seq.Add(SlotSymbol.Bar); }
            ui.UseRandomSource(new SequenceSymbolRandom(seq));
            for (int i = 0; i < 10; i++) yield return ClickSpinAndWait();
            Assert.AreEqual(0, ui.Score);

            ButtonNamed(NeonReelsSceneBuilder.Names.ResetButton).onClick.Invoke();
            yield return null;
            Assert.AreEqual(100, ui.Score);
            Assert.AreEqual("POINTS  100", ui.ScoreLabel);
            Assert.AreEqual(SlotGameUI.MsgNewGame, ui.StatusMessage);
            Assert.IsTrue(ButtonNamed(NeonReelsSceneBuilder.Names.SpinButton).interactable);
            Assert.AreEqual(Vector3.one, ButtonNamed(NeonReelsSceneBuilder.Names.ResetButton).transform.localScale);
        }

        [UnityTest]
        public IEnumerator Reset_DuringASpin_CancelsItAndRestoresState()
        {
            Rig(SlotSymbol.Bar, SlotSymbol.Bell, SlotSymbol.Seven);
            ButtonNamed(NeonReelsSceneBuilder.Names.SpinButton).onClick.Invoke();
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(ui.IsSpinning);

            ButtonNamed(NeonReelsSceneBuilder.Names.ResetButton).onClick.Invoke();
            yield return null;
            Assert.IsFalse(ui.IsSpinning);
            Assert.AreEqual(100, ui.Score);
            foreach (var reel in Object.FindObjectsOfType<ReelView>()) Assert.IsFalse(reel.IsSpinning);
            yield return new WaitForSeconds(2.5f);   // nothing left running may change the score afterwards
            Assert.AreEqual(100, ui.Score);
            Assert.AreEqual("POINTS  100", ui.ScoreLabel);
            Assert.IsTrue(ButtonNamed(NeonReelsSceneBuilder.Names.SpinButton).interactable);
        }

        [UnityTest]
        public IEnumerator ReelsStopInSequence_LeftThenMiddleThenRight()
        {
            Rig(SlotSymbol.Cherries, SlotSymbol.Bell, SlotSymbol.Bar);
            ButtonNamed(NeonReelsSceneBuilder.Names.SpinButton).onClick.Invoke();
            var reels = Object.FindObjectsOfType<ReelView>();
            float[] stoppedAt = { -1f, -1f, -1f };
            float t = 0f;
            while (ui.IsSpinning && t < SpinTimeoutSeconds)
            {
                t += Time.unscaledDeltaTime;
                for (int i = 0; i < reels.Length; i++)
                {
                    int idx = reels[i].name == "Reel 1" ? 0 : reels[i].name == "Reel 2" ? 1 : 2;
                    if (!reels[i].IsSpinning && stoppedAt[idx] < 0f) stoppedAt[idx] = t;
                }
                yield return null;
            }
            Assert.Less(stoppedAt[0], stoppedAt[1]);
            Assert.Less(stoppedAt[1], stoppedAt[2]);
        }

        [UnityTest]
        public IEnumerator NoErrorsOrWarningsAreLoggedDuringNormalPlay()
        {
            Rig(SlotSymbol.Seven, SlotSymbol.Seven, SlotSymbol.Seven,
                SlotSymbol.Bar, SlotSymbol.Bell, SlotSymbol.Seven);
            yield return ClickSpinAndWait();
            yield return ClickSpinAndWait();
            ButtonNamed(NeonReelsSceneBuilder.Names.ResetButton).onClick.Invoke();
            yield return null;
            // Any Debug.LogError/Exception would already fail the test via Unity's log handler;
            // warnings are checked explicitly:
            LogAssert.NoUnexpectedReceived();
        }
    }
}
