using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace SlotKit.Tests
{
    /// <summary>Plays the demo scenes like a player would. Set SLOTKIT_SHOTS to a folder to save pictures.</summary>
    public sealed class PlayTests
    {
        private const string BonusScene = "Fruit 5x3 Bonus";
        private const float FastTime = 6f;
        private const float MaximumSpinSeconds = 40f;

        private SlotMachine machine;

        [TearDown]
        public void ResetTime()
        {
            Time.timeScale = 1f;
        }

        [UnityTest]
        public IEnumerator EveryDemoScenePlaysSpins([Values("Classic 3x3", "Fruit 5x3", BonusScene, "Fruit 5x3 Bonus 3D")] string sceneName)
        {
            yield return LoadScene(sceneName);
            int spins = 0;
            machine.SpinStarted += context => spins++;
            for (int round = 0; round < 6; round++)
            {
                yield return PlayOneSpin();
            }

            Assert.GreaterOrEqual(spins, 6);
        }

        [UnityTest]
        public IEnumerator TheReelsShowTheResultThatIsPaid()
        {
            yield return LoadScene("Fruit 5x3");
            SpinContext paid = null;
            machine.WinPaid += context => paid = context;
            for (int round = 0; round < 5; round++)
            {
                yield return PlayOneSpin();
                for (int reel = 0; reel < machine.Definition.Reels; reel++)
                {
                    for (int row = 0; row < machine.Definition.Rows; row++)
                    {
                        string expected = machine.Definition.Symbols[paid.Outcome.Grid.SymbolAt(reel, row)].Id;
                        SymbolView view = machine.SymbolAt(new GridPosition(reel, row));
                        Assert.AreEqual(expected, view.GetComponent<Image>().sprite.name);
                        float wantedHeight = (1 - row) * 185f;
                        Assert.AreEqual(wantedHeight, view.transform.localPosition.y, 0.01f);
                    }
                }
            }
        }

        [UnityTest]
        public IEnumerator BalanceBetAndWinAreShown()
        {
            yield return LoadScene("Fruit 5x3");
            Assert.AreEqual("10,000", TextOf("Balance"));
            Press("Raise Bet");
            Assert.AreEqual("100", TextOf("Total Bet"));

            machine.ForceNextStops(FindStops(outcome => outcome.TotalWin == 0));
            Press("Spin Button");
            Assert.AreEqual("9,900", TextOf("Balance"));
            Assert.IsFalse(ButtonNamed("Spin Button").interactable);
            Assert.IsFalse(ButtonNamed("Raise Bet").interactable);
            yield return WaitUntilFree();

            int[] winningStops = FindStops(outcome => outcome.LineWins.Count >= 2);
            machine.ForceNextStops(winningStops);
            SpinContext paid = null;
            machine.WinPaid += context => paid = context;
            Press("Spin Button");
            while (paid == null)
            {
                yield return null;
            }

            Assert.AreEqual(CreditText.Format(paid.Outcome.TotalWin), TextOf("Win"));
            Time.timeScale = 1f;
            yield return new WaitForSeconds(0.4f);
            yield return SavePicture("win");
            Time.timeScale = FastTime;
            yield return WaitUntilFree();
            Assert.AreEqual(CreditText.Format(9800 + paid.Outcome.TotalWin), TextOf("Balance"));
        }

        [UnityTest]
        public IEnumerator WithoutCreditsTheSpinIsRefused()
        {
            yield return LoadScene("Classic 3x3");
            machine.Session.Wallet.TryTake(machine.Session.Wallet.Balance);
            Press("Spin Button");
            Assert.AreEqual("Not enough credits", TextOf("Message"));
            Assert.IsTrue(ButtonNamed("Spin Button").interactable);
        }

        [UnityTest]
        public IEnumerator FreeSpinsPlayByThemselves()
        {
            yield return LoadScene(BonusScene);
            var freeSpins = Object.FindFirstObjectByType<FreeSpinsAddOn>();
            machine.ForceNextStops(FindStops(outcome => outcome.ScatterWin != null && !HasSymbolOnReels(outcome, "chest", 0, 2, 4)));
            int freeSpinsPlayed = 0;
            machine.SpinStarted += context => freeSpinsPlayed += context.IsFreeSpin ? 1 : 0;
            Press("Spin Button");
            while (freeSpins.Feature.Remaining == 0)
            {
                yield return null;
            }

            StringAssert.StartsWith("FREE SPINS LEFT: 8", TextOf("Free Spins"));
            yield return SavePicture("free-spins");
            yield return WaitUntilFree(200f);
            Assert.GreaterOrEqual(freeSpinsPlayed, 8);
            Assert.AreEqual(0, freeSpins.Feature.Remaining);
        }

        [UnityTest]
        public IEnumerator TheBonusGamePaysWhatItShows()
        {
            yield return LoadScene(BonusScene);
            machine.ForceNextStops(FindStops(outcome => outcome.ScatterWin == null && HasSymbolOnReels(outcome, "chest", 0, 2, 4)));
            SpinContext paid = null;
            machine.WinPaid += context => paid = context;
            Press("Spin Button");
            while (Object.FindObjectsByType<PickBox>(FindObjectsSortMode.None).Length == 0)
            {
                yield return null;
            }

            Assert.Greater(paid.Outcome.TotalWin, paid.Outcome.VisibleWin);
            Assert.AreEqual(CreditText.Format(paid.Outcome.VisibleWin), TextOf("Win"), "The label must not give the prize away");
            yield return SavePicture("bonus-start");
            foreach (string box in new[] { "Box 5", "Box 5", "Box 1", "Box 9" })
            {
                Press(box);
            }

            yield return null;
            yield return SavePicture("bonus-end");
            long prize = paid.Outcome.TotalWin - paid.Outcome.VisibleWin;
            Assert.AreEqual($"YOU WON {CreditText.Format(prize)}!", GameObject.Find("Pick Bonus/Panel/Frame/Title").GetComponent<TMP_Text>().text);
            yield return WaitUntilFree();
            Assert.AreEqual(CreditText.Format(paid.Outcome.TotalWin), TextOf("Win"));
        }

        [UnityTest]
        public IEnumerator EveryPartCanBeRemoved()
        {
            yield return LoadScene(BonusScene, removeAllParts: true);
            Assert.IsEmpty(Object.FindObjectsByType<SlotPart>(FindObjectsSortMode.None));
            for (int round = 0; round < 3; round++)
            {
                yield return PlayOneSpin();
            }
        }

        [UnityTest]
        public IEnumerator PartsCanBeRemovedWhileTheyAreShowingAWin()
        {
            yield return LoadScene(BonusScene);
            machine.ForceNextStops(FindStops(outcome => outcome.LineWins.Count >= 1 && outcome.ScatterWin == null && HasSymbolOnReels(outcome, "chest", 0, 2, 4)));
            bool isPaid = false;
            machine.WinPaid += context => isPaid = true;
            machine.RequestSpin();
            while (!isPaid)
            {
                yield return null;
            }

            Object.Destroy(Object.FindFirstObjectByType<WinPresenter>().gameObject);
            while (Object.FindObjectsByType<PickBox>(FindObjectsSortMode.None).Length == 0)
            {
                yield return null;
            }

            Object.Destroy(Object.FindFirstObjectByType<PickBonusView>().gameObject);
            yield return WaitUntilFree();
            yield return PlayOneSpin();
        }

        [UnityTest]
        public IEnumerator TheMachineContinuesAfterItWasSwitchedOff()
        {
            yield return LoadScene("Fruit 5x3");
            machine.ForceNextStops(FindStops(outcome => outcome.LineWins.Count >= 2));
            bool isPaid = false;
            machine.WinPaid += context => isPaid = true;
            machine.RequestSpin();
            while (!isPaid)
            {
                yield return null;
            }

            machine.gameObject.SetActive(false);
            yield return null;
            machine.gameObject.SetActive(true);
            yield return WaitUntilFree();
            yield return PlayOneSpin();
        }

        [UnityTest]
        public IEnumerator AMachineWithMistakesSaysWhatToFix()
        {
            LogAssert.Expect(LogType.Error, new Regex("cannot start(.|\n)*No machine file is chosen"));
            var broken = new GameObject("Broken Machine").AddComponent<SlotMachine>();
            LogAssert.Expect(LogType.Error, new Regex("has no Slot Machine"));
            var lonelyPart = new GameObject("Lonely Part").AddComponent<SlotEvents>();
            yield return null;
            Assert.IsFalse(broken.IsReady);
            broken.RequestSpin();
            Object.Destroy(broken.gameObject);
            Object.Destroy(lonelyPart.gameObject);
        }

        [UnityTest]
        public IEnumerator PicturesOfEveryScene([Values("Classic 3x3", BonusScene, "Fruit 5x3 Bonus 3D")] string sceneName)
        {
            yield return LoadScene(sceneName);
            Time.timeScale = 1f;
            yield return null;
            yield return SavePicture(sceneName + " still");
            machine.ForceNextStops(FindStops(outcome => outcome.LineWins.Count >= 2));
            bool isPaid = false;
            machine.WinPaid += context => isPaid = true;
            machine.RequestSpin();
            yield return new WaitForSeconds(0.6f);
            yield return SavePicture(sceneName + " turning");
            while (!isPaid)
            {
                yield return null;
            }

            yield return new WaitForSeconds(0.4f);
            yield return SavePicture(sceneName + " win");
        }

        private IEnumerator LoadScene(string sceneName, bool removeAllParts = false)
        {
            yield return SceneManager.LoadSceneAsync(sceneName);
            machine = Object.FindFirstObjectByType<SlotMachine>();
            if (removeAllParts)
            {
                foreach (SlotPart part in Object.FindObjectsByType<SlotPart>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                {
                    Object.Destroy(part);
                }
            }

            yield return null;
            yield return null;
            Assert.IsTrue(machine.IsReady);
            Assert.IsNotNull(EventSystem.current);
            Time.timeScale = FastTime;
        }

        private IEnumerator PlayOneSpin()
        {
            machine.RequestSpin();
            Assert.IsTrue(machine.IsBusy);
            yield return WaitUntilFree();
        }

        // Also plays the bonus game when it opens
        private IEnumerator WaitUntilFree(float maximumSeconds = MaximumSpinSeconds)
        {
            float started = Time.time;
            while (machine.IsBusy)
            {
                foreach (PickBox box in Object.FindObjectsByType<PickBox>(FindObjectsSortMode.None))
                {
                    if (!box.IsOpen)
                    {
                        box.GetComponent<Button>().onClick.Invoke();
                    }
                }

                Assert.Less(Time.time - started, maximumSeconds, "The spin did not finish");
                yield return null;
            }
        }

        private int[] FindStops(Predicate<SpinOutcome> isWanted)
        {
            var random = new SeededRandom(9);
            var engine = new SpinEngine(machine.Definition, random);
            for (int attempt = 0; attempt < 200000; attempt++)
            {
                SpinOutcome outcome = engine.Spin(1);
                if (isWanted(outcome))
                {
                    return outcome.Stops;
                }
            }

            throw new InvalidOperationException("No such result was found");
        }

        private bool HasSymbolOnReels(SpinOutcome outcome, string symbolId, params int[] reels)
        {
            List<GridPosition> positions = outcome.Grid.PositionsOf(machine.Definition.IndexOfSymbol(symbolId));
            return Array.TrueForAll(reels, reel => positions.Exists(position => position.Reel == reel));
        }

        private static string TextOf(string objectName)
        {
            return GameObject.Find("Canvas/" + objectName).GetComponent<TMP_Text>().text;
        }

        private static Button ButtonNamed(string objectName)
        {
            return GameObject.Find(objectName).GetComponent<Button>();
        }

        // Presses like a real click: a button that is switched off does not react
        private static void Press(string objectName)
        {
            ExecuteEvents.Execute(GameObject.Find(objectName), new PointerEventData(EventSystem.current), ExecuteEvents.pointerClickHandler);
        }

        private static IEnumerator SavePicture(string pictureName)
        {
            string folder = Environment.GetEnvironmentVariable("SLOTKIT_SHOTS");
            if (string.IsNullOrEmpty(folder))
            {
                yield break;
            }

            // Tests run without a window, so the UI is drawn by a camera into a texture instead of on the screen
            Camera camera = GameObject.Find("Reel Camera")?.GetComponent<Camera>() ?? Camera.main;
            Canvas canvas = GameObject.Find("Canvas").GetComponent<Canvas>();
            var target = new RenderTexture(1920, 1080, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            camera.targetTexture = target;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            canvas.sortingOrder = 10;
            yield return null;
            yield return null;
            camera.Render();

            RenderTexture.active = target;
            var picture = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            picture.ReadPixels(new Rect(0f, 0f, target.width, target.height), 0, 0);
            File.WriteAllBytes(Path.Combine(folder, pictureName + ".png"), picture.EncodeToPNG());

            RenderTexture.active = null;
            camera.targetTexture = null;
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            Object.Destroy(target);
            Object.Destroy(picture);
        }
    }
}
