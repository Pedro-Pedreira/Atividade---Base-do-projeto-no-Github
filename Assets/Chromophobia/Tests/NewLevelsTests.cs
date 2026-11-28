using System.Collections;
using Chromophobia.Core;
using Chromophobia.Paint;
using Chromophobia.Player;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Chromophobia.Tests
{
    /// <summary>Fases 2 (Parque) e 3 (Estação): rodam, puzzles verdes, passagens escondidas e saídas.</summary>
    public class NewLevelsTests
    {
        private class Lamp : MonoBehaviour, ILightSource
        {
            public PaintColor color;
            public float radius = 1.5f;
            public PaintColor Color => color;
            public bool CanPaint => true;
            public void ConsumePaint(float a) { }
            public bool IsPointLit(Vector2 p, out float s) { s = 1f; return Vector2.Distance(p, transform.position) < radius; }
            private void OnEnable() => LightSources.Register(this);
            private void OnDisable() => LightSources.Unregister(this);
        }

        private static void PlaceLamp(Vector2 pos, PaintColor c, float radius = 1.5f)
        {
            var go = new GameObject("TestLamp");
            go.transform.position = pos;
            var l = go.AddComponent<Lamp>();
            l.color = c;
            l.radius = radius;
        }

        private static IEnumerator Load(string scene)
        {
            GameProgress.NewGame();
            SceneManager.LoadScene(scene);
            yield return null;
        }

        private static IEnumerator ExitLeadsTo(string from, string to)
        {
            yield return Load(from);
            var exit = Object.FindFirstObjectByType<LevelExit>();
            Assert.IsNotNull(exit);
            GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerController>().Teleport(exit.transform.position);
            float t = 0f;
            while (SceneManager.GetActiveScene().name != to && t < 5f) { t += Time.deltaTime; yield return null; }
            Assert.AreEqual(to, SceneManager.GetActiveScene().name);
        }

        private static IEnumerator GreenDoorOpensWith(string scene, PaintColor playerColor)
        {
            yield return Load(scene);
            var door = Object.FindFirstObjectByType<ColorDoor>();
            Assert.IsNotNull(door);
            yield return new WaitForSeconds(1f);
            Assert.IsFalse(door.IsOpen, "Só o projetor não deve abrir a porta");
            PlaceLamp(door.ReceiverPosition, playerColor);
            yield return new WaitForSeconds(1.2f);
            Assert.IsTrue(door.IsOpen, "Projetor + luz do jogador = verde deve abrir");
        }

        [UnityTest] public IEnumerator Park_Runs() { yield return Load(GameFlow.Level2); yield return new WaitForSeconds(3f); }
        [UnityTest] public IEnumerator Station_Runs() { yield return Load(GameFlow.Level3); yield return new WaitForSeconds(3f); }

        [UnityTest] public IEnumerator Park_GreenGate_BlueProjectorPlusYellow() => GreenDoorOpensWith(GameFlow.Level2, PaintColor.Yellow);
        [UnityTest] public IEnumerator Station_GreenDoor_YellowProjectorPlusBlue() => GreenDoorOpensWith(GameFlow.Level3, PaintColor.Blue);

        [UnityTest]
        public IEnumerator Park_LakeBridge_And_Station_Walkway_RevealWithYellow()
        {
            foreach (string scene in new[] { GameFlow.Level2, GameFlow.Level3 })
            {
                yield return Load(scene);
                var path = Object.FindFirstObjectByType<HiddenPath>();
                Assert.IsNotNull(path, scene);
                PlaceLamp(path.transform.position, PaintColor.Yellow, 4f);
                yield return new WaitForSeconds(1.5f);
                Assert.IsTrue(path.IsRevealed, scene);
            }
        }

        [UnityTest]
        public IEnumerator NewLevels_StartWithYellowAndBlue()
        {
            yield return Load(GameFlow.Level2);
            yield return null;
            Assert.IsTrue(GameProgress.IsUnlocked(PaintColor.Yellow));
            Assert.IsTrue(GameProgress.IsUnlocked(PaintColor.Blue));
        }

        [UnityTest] public IEnumerator Park_ExitGoesToStation() => ExitLeadsTo(GameFlow.Level2, GameFlow.Level3);
        [UnityTest] public IEnumerator Station_ExitGoesToApartment() => ExitLeadsTo(GameFlow.Level3, GameFlow.Level4);
    }
}
