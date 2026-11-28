using Chromophobia.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Chromophobia.EditorTools
{
    /// <summary>
    /// Tools/Chromophobia/Fases/Fase 2 - Parque
    /// Parque à noite (~62 × 20), da esquerda para a direita:
    ///   A. Entrada, canteiro de flores (zona amarela), dois Doutores, vela.
    ///   B. Jardim cercado por arbustos: portão VERDE = projetor AZUL + sua luz amarela. Dentro: Fragmento 4.
    ///   C. Lago escuro com ponte escondida (amarelo) e vitórias-régias (zona azul).
    ///   D. Carrossel (zona azul), Doutores cruzando e saída para a Estação.
    /// </summary>
    public static class ParkBuilder
    {
        public const string ScenePath = EditorUtils.Scenes + "/" + GameFlow.Level2 + ".unity";
        public static readonly Rect Area = Rect.MinMaxRect(-1f, -10f, 61f, 10f);

        [MenuItem("Tools/Chromophobia/Fases/Fase 2 - Parque")]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Build()
        {
            var (scene, _) = Kit.BaseScene(new Vector2(1.5f, 0f), 0.12f, new Color(0.55f, 0.62f, 0.8f),
                "Fase 2 — O Parque\n<size=30>Eu vinha aqui desenhar. Agora só vejo sombras.</size>");
            Kit.ColorMask(new Rect(Area.xMin - 1f, Area.yMin - 1f, Area.width + 2f, Area.height + 2f));
            Kit.CameraBounds(Area);
            new GameObject("LevelStart").AddComponent<LevelStart>().Configure(PaintColor.Green, PaintColor.Yellow);

            var level = new GameObject("Level").transform;
            LevelKit.Bounds(level, Area);
            Ground();

            var props = Child(level, "Props");
            var gameplay = Child(level, "Gameplay");
            var items = Child(level, "Items");

            // --- A: entrada e canteiro ------------------------------------------------------------
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_Gate", new Vector2(2.5f, -2.8f), true);
            LevelKit.Hint(gameplay, "Hint_Start", Rect.MinMaxRect(0f, -2f, 5f, 2f),
                "O parque à noite. Você ainda tem a Lanterna Amarela (2) e a Azul (3).");
            var bed = Child(props, "FlowerBed");
            Kit.Block(bed, "Soil", new Vector2(12f, 5.5f), new Vector2(8f, 5f), new Color(0.45f, 0.32f, 0.22f), -9, null, Kit.WorldMaterial);
            LevelKit.Flowers(bed, "Flower", Rect.MinMaxRect(8.3f, 3.3f, 15.7f, 7.7f), 30, 21);
            Kit.Zone(bed, "PaintZone_FlowerBed", Rect.MinMaxRect(8f, 3f, 16f, 8f), PaintColor.Yellow);
            Trees(props, new[] { new Vector2(5f, 6.5f), new Vector2(19f, 7f), new Vector2(6f, -6f), new Vector2(14f, -7.5f), new Vector2(21f, -5.5f) });
            Kit.Prop(props, "Bench_0", new Vector2(10f, -3f), new Vector2(1.8f, 0.45f), new Color(0.55f, 0.35f, 0.2f), solid: true);
            Kit.Prop(props, "Bench_1", new Vector2(17f, -3f), new Vector2(1.8f, 0.45f), new Color(0.55f, 0.35f, 0.2f), solid: true);
            EnemyBuilder.Doctor(gameplay, "Doctor_Path", new[] { new Vector2(6f, 0f), new Vector2(22f, 0f) });
            EnemyBuilder.Doctor(gameplay, "Doctor_FlowerBed", new[]
                { new Vector2(7f, 2.6f), new Vector2(17f, 2.6f), new Vector2(17f, 9f), new Vector2(7f, 9f) });
            ItemBuilder.Candle(items, new Vector2(12f, -6f));

            // --- B: jardim cercado com portão verde ---------------------------------------------------
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_Center", new Vector2(27f, -3.5f), false);
            var garden = Child(props, "Garden");
            LevelKit.Hedge(garden, "Hedge_W", Rect.MinMaxRect(23.5f, 4f, 24.5f, 10f));
            LevelKit.Hedge(garden, "Hedge_E", Rect.MinMaxRect(33.5f, 4f, 34.5f, 10f));
            LevelKit.Hedge(garden, "Hedge_SW", Rect.MinMaxRect(24.5f, 4f, 28f, 5f));
            LevelKit.Hedge(garden, "Hedge_SE", Rect.MinMaxRect(31f, 4f, 33.5f, 5f));
            PuzzleBuilder.Door(gameplay, "Gate_Green", new Vector2(29.5f, 4.5f), new Vector2(3f, 1f), PaintColor.Green, new Vector2(29.5f, 2.8f));
            PuzzleBuilder.Projector(gameplay, "Projector_Blue", new Vector2(25f, 2.8f), new Vector2(29.5f, 2.8f), PaintColor.Blue, 7f, 30f);
            LevelKit.Hint(gameplay, "Hint_Gate", Rect.MinMaxRect(26f, -2f, 33f, 2f),
                "O portão pede VERDE. Aqui o projetor é azul... ilumine a gema com a luz amarela.");
            LevelKit.Flowers(garden, "GardenFlower", Rect.MinMaxRect(25f, 5.5f, 33f, 9.5f), 24, 33);
            Kit.Prop(garden, "Fountain", new Vector2(29.5f, 7.2f), new Vector2(1.6f, 1.6f), new Color(0.35f, 0.6f, 0.95f), circle: true, solid: true, order: 3);
            Kit.Zone(garden, "PaintZone_Garden", Rect.MinMaxRect(24.5f, 5f, 33.5f, 10f), PaintColor.Yellow);
            ItemBuilder.Fragment(items, "F4", "Um ingresso de cinema",
                "Sessão com os amigos, um ano atrás. Eu disse que ia... e não fui.", new Vector2(27f, 8.8f));
            ItemBuilder.Flask(items, new Vector2(32f, 8.8f));
            EnemyBuilder.Doctor(gameplay, "Doctor_South", new[] { new Vector2(29.5f, -9f), new Vector2(29.5f, -3f) });

            // --- C: lago com ponte escondida ------------------------------------------------------------
            LevelKit.Hint(gameplay, "Hint_Lake", Rect.MinMaxRect(35f, -3f, 37.5f, 3f),
                "Um lago escuro no caminho. Talvez a luz amarela mostre por onde passar.");
            Stage2Builder.PitWithBridge(level, 41f, new Vector2(6f, 20f), 0f, 3f, new Color(0.12f, 0.2f, 0.4f), "Lake");
            var lilies = Child(props, "Lilies");
            var rng = new System.Random(4);
            for (int i = 0; i < 14; i++)
            {
                bool top = i % 2 == 0;
                var p = new Vector2(38.6f + (float)rng.NextDouble() * 4.8f, top ? 3.5f + (float)rng.NextDouble() * 6f : -9.5f + (float)rng.NextDouble() * 6f);
                Kit.Prop(lilies, $"Lily_{i}", p, new Vector2(0.6f, 0.5f), new Color(0.3f, 0.7f, 0.35f), circle: true, order: 1);
                if (i % 3 == 0) Kit.Prop(lilies, $"LilyFlower_{i}", p, new Vector2(0.25f, 0.25f), new Color(1f, 0.6f, 0.8f), circle: true, order: 2);
            }
            Kit.Zone(lilies, "PaintZone_LakeNorth", Rect.MinMaxRect(38f, 3f, 44f, 10f), PaintColor.Blue);
            Kit.Zone(lilies, "PaintZone_LakeSouth", Rect.MinMaxRect(38f, -10f, 44f, -3f), PaintColor.Blue);
            ItemBuilder.Oil(items, new Vector2(35.5f, -6f));

            // --- D: carrossel e saída ---------------------------------------------------------------------
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_East", new Vector2(46f, -3f), false);
            var carousel = Child(props, "Carousel");
            Kit.Prop(carousel, "Base", new Vector2(53.5f, -6f), new Vector2(5f, 5f), new Color(0.25f, 0.4f, 0.9f), circle: true, solid: true, order: 2);
            Color[] horses = { new(1f, 1f, 1f), new(1f, 0.8f, 0.3f), new(0.95f, 0.4f, 0.5f), new(0.5f, 0.85f, 0.95f) };
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI * 2f / 6f;
                Kit.Prop(carousel, $"Horse_{i}", new Vector2(53.5f, -6f) + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 1.6f,
                    new Vector2(0.55f, 0.4f), horses[i % horses.Length], order: 3);
            }
            Kit.Zone(carousel, "PaintZone_Carousel", Rect.MinMaxRect(50f, -9.5f, 57f, -2.5f), PaintColor.Blue);
            EnemyBuilder.Doctor(gameplay, "Doctor_Cross", new[]
                { new Vector2(47f, 4f), new Vector2(58f, 4f), new Vector2(58f, -1.5f), new Vector2(47f, -1.5f) });
            EnemyBuilder.Doctor(gameplay, "Doctor_Kiosk", new[] { new Vector2(51f, 7.5f), new Vector2(57f, 7.5f) });
            Trees(props, new[] { new Vector2(47f, 8f), new Vector2(59f, 7.5f), new Vector2(46.5f, -8f) });
            ItemBuilder.Candle(items, new Vector2(49f, 6.5f));
            Kit.Wall(props, "GatePillar_N", new Vector2(60f, 3.2f), new Vector2(0.8f, 0.8f), new Color(0.5f, 0.48f, 0.45f), Kit.WorldMaterial);
            Kit.Wall(props, "GatePillar_S", new Vector2(60f, -3.2f), new Vector2(0.8f, 0.8f), new Color(0.5f, 0.48f, 0.45f), Kit.WorldMaterial);
            LevelKit.Exit(level, new Vector2(60.4f, 0f), new Vector2(1.2f, 5.6f), GameFlow.Level3);

            Kit.Save(scene, ScenePath);
            Debug.Log("[Chromophobia] Fase 2 (Parque) criada em " + ScenePath);
        }

        private static void Trees(Transform parent, Vector2[] spots)
        {
            for (int i = 0; i < spots.Length; i++)
            {
                Kit.Prop(parent, $"Tree_{spots[i].x}_{spots[i].y}_Trunk", spots[i], new Vector2(0.4f, 0.4f), new Color(0.45f, 0.3f, 0.2f), solid: true, order: 3);
                Kit.Prop(parent, $"Tree_{spots[i].x}_{spots[i].y}_Leaves", spots[i] + new Vector2(0f, 0.3f), new Vector2(2.2f, 2.2f),
                    new Color(0.25f, 0.55f, 0.3f), circle: true, order: 6);
            }
        }

        private static Transform Child(Transform parent, string name)
        {
            var t = new GameObject(name).transform;
            t.SetParent(parent, false);
            return t;
        }

        private static void Ground()
        {
            Tilemap g = LevelKit.Ground("Ground", -10);
            LevelKit.Fill(g, -1, -10, 61, 10, LevelKit.Tile("Grass", new Color(0.32f, 0.55f, 0.3f)));
            Tile path = LevelKit.Tile("ParkPath", new Color(0.7f, 0.62f, 0.5f));
            LevelKit.Fill(g, -1, -2, 61, 2, path);
            LevelKit.Fill(g, 28, -10, 31, 10, path);
        }
    }
}
