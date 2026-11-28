# Chromophobia (v2)

Demo 2D de terror psicológico / stealth / puzzle (Unity 6000.3.23f1, URP 2D, Input System).
Emitê, um ilustrador deprimido, vê a cidade cinza e acha que todos são monstros. Com **lanternas e tinta** ele devolve a cor ao mundo.

## Rodar
1. Abra `C:\Dev\CromofobiaV2` no Unity Hub.
2. **Tools ▸ Chromophobia ▸ Construir Tudo** (recria todas as cenas e o Build Settings).
3. Abra `Assets/Chromophobia/Scenes/Menu.unity` e aperte Play.

## Controles
| Ação | Tecla |
|---|---|
| Mover / correr / abaixar a cabeça | WASD · Shift · segurar C (ou Ctrl) |
| Mirar | Mouse |
| Lanterna liga/desliga · facho concentrado | Clique esquerdo · segurar clique direito |
| Cor da lanterna (Branca / Amarela / Azul) | 1 · 2 · 3 ou roda do mouse |
| Pausa · debug | Esc · F1 |

## Roteiro da demo (~8 min)
1. **Fase 1 — Rua:** desviar o olhar dos Doutores (ou abaixar a cabeça) → segurar o clique direito num Doutor revela a pessoa real.
   Pegar a **Lanterna Amarela** → pintar a floricultura → revelar a ponte escondida.
   Pegar a **Lanterna Azul** → pintar a banca → deixar o Doutor lento.
   **Porta verde:** o projetor dá o amarelo; ilumine a gema com o azul → verde.
2. **Fase 2 — Parque:** canteiro amarelo; portão verde do jardim invertido (projetor **azul** + sua luz **amarela**);
   lago escuro com ponte escondida; vitórias-régias e carrossel azuis.
3. **Fase 3 — Estação:** saguão cheio de Doutores (abaixe a cabeça), corredor estreito com um Doutor vindo;
   passarela escondida sobre os trilhos (amarelo); cartazes azuis; porta verde com o projetor do outro lado dos trilhos; o último trem.
4. **Fase 4 — Apartamento:** andar até as pessoas; o mundo inteiro se colore → tela final.

São 6 Fragmentos de Memória: 3 na Rua e 1 em cada outra fase.
Dá para abrir o Parque ou a Estação direto no Editor: as lanternas Amarela e Azul são liberadas automaticamente.

## Trocar arte e música
- Personagens: `Assets/Chromophobia/Settings/CharacterArt.asset` (arraste os sprites e rode Construir Tudo).
- Músicas: `Assets/Chromophobia/Resources/MusicTracks.asset` (faixa abafada e piano).
- Ajustes: `Assets/Chromophobia/Settings` (movimento, lanterna, cores). Tiles em `Art/Tiles`.
- As cenas são geradas por script: edite os builders em `Scripts/Editor` em vez das cenas.

## Testes
Window ▸ General ▸ Test Runner ▸ PlayMode ▸ Run All.
