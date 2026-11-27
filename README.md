# Atividade — Base do projeto no GitHub

**Professor:** Stefan

## 👥 Integrantes do Grupo
* João Gabriel de Lima Moura
* Flávio J. L. Varnier
* Pedro Manoel Souza Pedreira

---

## 🎮 Detalhes do Jogo

# Chromophobia (v2)

Demo 2D de **terror psicológico / stealth / puzzle** desenvolvida na **Unity 6000.3.23f1** (URP 2D, Input System).

**Sinopse:** Emitê, um ilustrador deprimido, enxerga a cidade inteira em tons de cinza e acredita que todos ao seu redor são monstros. Utilizando lanternas coloridas e tinta, ele precisa devolver a cor ao mundo.

---

## ▶️ Como Rodar

1. Abra a pasta `C:\Dev\CromofobiaV2` através do **Unity Hub**.
2. No menu superior do editor, acesse **Tools ▸ Chromophobia ▸ Construir Tudo** *(isso recria todas as cenas e configura o Build Settings automaticamente)*.
3. Abra a cena `Assets/Chromophobia/Scenes/Menu.unity` e aperte **Play**.

---

## 🎮 Controles

| Ação | Tecla / Comando |
| :--- | :--- |
| **Mover / Correr / Abaixar a cabeça** | `WASD` · `Shift` · Segurar `C` (ou `Ctrl`) |
| **Mirar** | `Mouse` |
| **Lanterna liga/desliga · Facho concentrado** | `Clique esquerdo` · Segurar `Clique direito` |
| **Cor da lanterna (Branca / Amarela / Azul)** | `1` · `2` · `3` ou `Roda do mouse` |
| **Pausa · Debug** | `Esc` · `F1` |

---

## 🗺️ Roteiro da Demo (~5 min)

1. **Fase 1 — Rua:** Desvie o olhar dos Doutores (ou abaixe a cabeça) e segure o clique direito sobre um Doutor para revelar a pessoa real.
2. **Lanterna Amarela:** Pegue a lanterna amarela, pinte a floricultura e revele a ponte escondida.
3. **Lanterna Azul:** Pegue a lanterna azul, pinte a banca e deixe o Doutor lento.
4. **Porta Verde:** O projetor fornece a luz amarela; ilumine a gema com a luz azul para formar o verde e abrir passagem.
5. **Fase 2 — Apartamento:** Caminhe até as pessoas; o mundo inteiro recupera suas cores e leva à tela final.

---

## 🎨 Personalização (Arte, Música e Ajustes)

* **Personagens:** `Assets/Chromophobia/Settings/CharacterArt.asset` *(arraste os sprites desejados e rode **Construir Tudo**)*.
* **Músicas:** `Assets/Chromophobia/Resources/MusicTracks.asset` *(faixa abafada e piano)*.
* **Configurações Gerais:** `Assets/Chromophobia/Settings` *(ajustes de movimento, lanterna e cores)*.
* **Tiles:** Localizados na pasta `Art/Tiles`.
* **Edição de Cenas:** As cenas são geradas proceduralmente via código — edite os *builders* em `Scripts/Editor` em vez de modificar as cenas diretamente.
