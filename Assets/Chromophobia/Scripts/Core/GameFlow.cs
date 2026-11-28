namespace Chromophobia.Core
{
    /// <summary>Nomes das cenas, ordem das fases e totais do jogo.</summary>
    public static class GameFlow
    {
        public const string Menu = "Menu";
        public const string Level1 = "Fase1_Rua";
        public const string Level2 = "Fase2_Parque";
        public const string Level3 = "Fase3_Estacao";
        public const string Level4 = "Fase4_Apartamento";
        public const string End = "Fim";

        /// <summary>Fragmentos de Memória no jogo todo (3 na Rua, 1 no Parque, 1 na Estação, 1 no Apartamento).</summary>
        public const int TotalFragments = 6;
    }
}
