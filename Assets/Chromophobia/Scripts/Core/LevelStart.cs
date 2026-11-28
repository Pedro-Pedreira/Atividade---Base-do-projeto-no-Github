using Chromophobia.Lantern;
using UnityEngine;

namespace Chromophobia.Core
{
    /// <summary>
    /// Garante as lanternas que o jogador já deveria ter ao chegar nesta fase
    /// (permite abrir a fase direto no Editor para testar). No jogo normal não muda nada.
    /// </summary>
    public class LevelStart : MonoBehaviour
    {
        [SerializeField] private PaintColor unlocked = PaintColor.Green; // Amarela + Azul
        [SerializeField] private PaintColor equip = PaintColor.Yellow;

        public void Configure(PaintColor unlock, PaintColor equipColor)
        {
            unlocked = unlock;
            equip = equipColor;
        }

        private void Start()
        {
            if (unlocked.Contains(PaintColor.Yellow)) GameProgress.Unlock(PaintColor.Yellow);
            if (unlocked.Contains(PaintColor.Blue)) GameProgress.Unlock(PaintColor.Blue);
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            var lantern = p != null ? p.GetComponentInChildren<LanternController>() : null;
            if (lantern != null && equip != PaintColor.White) lantern.SelectColor(equip);
        }
    }
}
