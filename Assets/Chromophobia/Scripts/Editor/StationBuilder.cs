using Chromophobia.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Chromophobia.EditorTools
{
    /// <summary>
    /// Tools/Chromophobia/Fases/Fase 3 - Estação
    /// Estação de metrô (~66 × 14), da esquerda para a direita:
    ///   A. Saguão: bilheteria/floricultura (zona amarela), catracas, dois Doutores ("multidão").
    ///   B. Corredor estreito com um Doutor vindo na direção do Emitê (desviar o olhar / abaixar a cabeça / revelar).
    ///   C. Plataforma norte: cartazes (zona azul). Trilhos intransponíveis com passarela escondida (amarelo).
    ///   D. Plataforma sul: porta VERDE = projetor AMARELO do outro lado dos trilhos + sua luz azul. Fragmento 5.
    ///   E. O último trem: saída para o Apartamento.
    /// </summary>
    public static class StationBuilder
    {
        public const string ScenePath = EditorUtils.Scenes + "/" + GameFlow.Level3 + ".unity";
        public static readonly Rect Area = Rect.MinMaxRect(-1f, -7f, 65f, 7f);

        [MenuItem("Tools/Chromophobia/Fases/Fase 3 - Estação")]
        public static void FromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Build();
            EditorSceneManager.OpenScene(ScenePath);
        }

        public static void Build()
        {
            var (scene, _) = Kit.BaseScene(new Vector2(1.5f, 0f), 0.1f, new Color(0.6f, 0.65f, 0.75f),
                "Fase 3 — A Estação\n<size=30>Para chegar em casa, só falta o último trem.</size>");
            Kit.ColorMask(new Rect(Area.xMin - 1f, Area.yMin - 1f, Area.width + 2f, Area.height + 2f));
            Kit.CameraBounds(Area);
            new GameObject("LevelStart").AddComponent<LevelStart>().Configure(PaintColor.Green, PaintColor.Yellow);

            var level = new GameObject("Level").transform;
            LevelKit.Bounds(level, Area);
            Ground();

            var props = Child(level, "Props");
            var gameplay = Child(level, "Gameplay");
            var items = Child(level, "Items");
            Color wall = new Color(0.55f, 0.55f, 0.58f);

            // --- A: saguão ----------------------------------------------------------------------------
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_Entrance", new Vector2(2.5f, -2f), true);
            LevelKit.Hint(gameplay, "Hint_Start", Rect.MinMaxRect(0f, -2f, 5f, 2f),
                "A estação. Muita gente... muitos monstros. No meio da multidão, abaixe a cabeça (C).");
            var kiosk = Child(props, "Kiosk");
            Kit.Prop(kiosk, "Counter", new Vector2(5.5f, 5.6f), new Vector2(6f, 1f), new Color(0.75f, 0.55f, 0.3f), solid: true);
            LevelKit.Flowers(kiosk, "KioskFlower", Rect.MinMaxRect(2.6f, 3.4f, 8.4f, 4.8f), 16, 5);
            Kit.Prop(kiosk, "Sign", new Vector2(5.5f, 6.6f), new Vector2(4f, 0.5f), new Color(1f, 0.8f, 0.25f), order: 3);
            Kit.Zone(kiosk, "PaintZone_Kiosk", Rect.MinMaxRect(2f, 3f, 9f, 7f), PaintColor.Yellow);
            Kit.Wall(props, "Turnstiles_N", new Vector2(12f, 4.5f), new Vector2(1f, 5f), wall, Kit.WorldMaterial);
            Kit.Wall(props, "Turnstiles_S", new Vector2(12f, -4.5f), new Vector2(1f, 5f), wall, Kit.WorldMaterial);
            EnemyBuilder.Doctor(gameplay, "Doctor_Lobby1", new[] { new Vector2(4f, -4f), new Vector2(10f, -4f) });
            EnemyBuilder.Doctor(gameplay, "Doctor_Lobby2", new[] { new Vector2(15f, 5f), new Vector2(15f, -5f) });
            ItemBuilder.Candle(items, new Vector2(7f, -5.8f));
            ItemBuilder.Oil(items, new Vector2(16.5f, 5.8f));

            // --- B: corredor estreito ---------------------------------------------------------------------
            Kit.Wall(props, "Corridor_N", new Vector2(22f, 5.75f), new Vector2(8f, 2.5f), wall, Kit.WorldMaterial);
            Kit.Wall(props, "Corridor_S", new Vector2(22f, -2.75f), new Vector2(8f, 8.5f), wall, Kit.WorldMaterial);
            EnemyBuilder.Doctor(gameplay, "Doctor_Corridor", new[] { new Vector2(25.5f, 3f), new Vector2(18.5f, 3f) },
                new[] { "Com licença! Tudo bem com você?", "Ops, desculpa. Boa noite!" });
            LevelKit.Hint(gameplay, "Hint_Corridor", Rect.MinMaxRect(16.5f, 1.5f, 18.5f, 4.5f),
                "Alguém vem pelo corredor. Desvie o olhar, abaixe a cabeça... ou segure o clique direito.");

            // --- C: plataforma norte e trilhos ---------------------------------------------------------------
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_Platform", new Vector2(27.5f, 3f), false);
            var posters = Child(props, "Posters");
            Color[] ads = { new(0.3f, 0.5f, 0.95f), new(0.95f, 0.95f, 1f), new(0.35f, 0.75f, 0.95f), new(0.15f, 0.25f, 0.7f), new(1f, 0.8f, 0.3f) };
            for (int i = 0; i < 8; i++)
                Kit.Prop(posters, $"Poster_{i}", new Vector2(31f + i * 2f, 6.3f), new Vector2(1.6f, 1f), ads[i % ads.Length], order: 3);
            Kit.Zone(posters, "PaintZone_Posters", Rect.MinMaxRect(30f, 4.5f, 46.5f, 7f), PaintColor.Blue);
            LevelKit.TrackWithBridge(level, "Tracks", 26f, 65f, -3f, 1f, 35.5f, 38f, new Color(0.08f, 0.08f, 0.1f));
            Kit.Block(props, "PlatformEdge_N", new Vector2(45.5f, 1.1f), new Vector2(39f, 0.2f), new Color(1f, 0.85f, 0.2f), -8, null, Kit.WorldMaterial);
            Kit.Block(props, "PlatformEdge_S", new Vector2(45.5f, -3.1f), new Vector2(39f, 0.2f), new Color(1f, 0.85f, 0.2f), -8, null, Kit.WorldMaterial);
            LevelKit.Hint(gameplay, "Hint_Tracks", Rect.MinMaxRect(32f, 1f, 35f, 4f),
                "Não dá para atravessar os trilhos. A luz amarela pode mostrar uma passagem.");
            EnemyBuilder.Doctor(gameplay, "Doctor_North", new[] { new Vector2(40f, 3f), new Vector2(50f, 3f) });
            EnemyBuilder.Doctor(gameplay, "Doctor_Bench", new[] { new Vector2(55f, 5f), new Vector2(60f, 5f) });
            ItemBuilder.Flask(items, new Vector2(44f, 2.2f));

            // --- D: plataforma sul e porta verde --------------------------------------------------------------
            EnemyBuilder.CheckpointLamp(gameplay, "Checkpoint_South", new Vector2(37f, -5f), false);
            EnemyBuilder.Doctor(gameplay, "Doctor_South", new[] { new Vector2(41f, -5f), new Vector2(50f, -5f) });
            Kit.Prop(props, "Bench_S", new Vector2(46f, -6.4f), new Vector2(2.4f, 0.45f), new Color(0.55f, 0.35f, 0.2f), solid: true);
            ItemBuilder.Fragment(items, "F5", "Um bilhete de metrô",
                "Ida e volta para a escola de arte. Eu só usei a ida.", new Vector2(43.5f, -6.2f));
            PuzzleBuilder.Door(gameplay, "Door_Green", new Vector2(54f, -5f), new Vector2(0.8f, 4f), PaintColor.Green, new Vector2(52.3f, -5f));
            PuzzleBuilder.Projector(gameplay, "Projector_Yellow", new Vector2(52.3f, 2.4f), new Vector2(52.3f, -5f), PaintColor.Yellow, 9f, 25f);
            LevelKit.Hint(gameplay, "Hint_Door", Rect.MinMaxRect(48f, -7f, 50.5f, -3f),
                "Outra porta verde. O projetor do outro lado dos trilhos já dá o amarelo... o azul é com você.");

            // --- E: o último trem ------------------------------------------------------------------------------
            var train = Child(props, "Train");
            Kit.Block(train, "Body", new Vector2(60.5f, -5f), new Vector2(8f, 2.6f), new Color(0.75f, 0.78f, 0.82f), 2, null, Kit.WorldMaterial);
            Kit.Block(train, "Stripe", new Vector2(60.5f, -5.6f), new Vector2(8f, 0.35f), new Color(0.2f, 0.4f, 0.9f), 3, null, Kit.WorldMaterial);
            for (int i = 0; i < 4; i++)
                Kit.Block(train, $"Window_{i}", new Vector2(57.6f + i * 1.9f, -4.6f), new Vector2(1.2f, 0.7f), new Color(1f, 0.88f, 0.55f), 3, null, Kit.WorldMaterial);
            Kit.Glow(train, new Color(1f, 0.9f, 0.7f), 4f, 0.6f).transform.position = new Vector2(60.5f, -5f);
            LevelKit.Exit(level, new Vector2(59f, -5f), new Vector2(2f, 3f), GameFlow.Level4);

            // Luzes fracas do teto.
            foreach (float x in new[] { 30f, 42f, 54f })
            {
                Kit.Glow(props, new Color(0.85f, 0.9f, 1f), 3.5f, 0.35f).transform.position = new Vector2(x, 4f);
                Kit.Glow(props, new Color(0.85f, 0.9f, 1f), 3f, 0.3f).transform.position = new Vector2(x, -5f);
            }

            Kit.Save(scene, ScenePath);
            Debug.Log("[Chromophobia] Fase 3 (Estação) criada em " + ScenePath);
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
            LevelKit.Fill(g, -1, -7, 65, 7, LevelKit.Tile("StationTiles", new Color(0.62f, 0.6f, 0.56f)));
            LevelKit.Fill(g, -1, -7, 18, 7, LevelKit.Tile("LobbyTiles", new Color(0.7f, 0.66f, 0.58f)));
        }
    }
}
