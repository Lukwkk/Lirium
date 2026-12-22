<p align="center">
  <img src="README-assets/banner.png" alt="Banner de Lirium: uma mão de manga azul-clara se estende em direção ao título, enquanto outra mão sustenta uma pequena porta de madeira" width="100%">
</p>

<p align="center">
  <strong>Um walk simulator narrativo de terror psicológico.</strong><br>
  <em>Uma jornada introspectiva por ambientes simbólicos, melancólicos e perturbadores.</em>
</p>

<p align="center">
  <img alt="Status: em desenvolvimento" src="https://img.shields.io/badge/status-em%20desenvolvimento-2f6a6c?style=flat-square">
  <img alt="Gênero: walk simulator" src="https://img.shields.io/badge/g%C3%AAnero-walk%20simulator-242454?style=flat-square">
  <img alt="Unity 6000.3.8f1" src="https://img.shields.io/badge/Unity-6000.3.8f1-1c1d3a?style=flat-square&logo=unity&logoColor=white">
  <img alt="Idiomas: português, inglês e espanhol" src="https://img.shields.io/badge/idiomas-PT%20%C2%B7%20EN%20%C2%B7%20ES-5b4f9a?style=flat-square">
  <img alt="Versão v1.16" src="https://img.shields.io/badge/vers%C3%A3o-v1.16-8f9ea1?style=flat-square">
</p>

<p align="center">
  <a href="#sobre-o-jogo">Sobre</a> ·
  <a href="#personagens">Personagens</a> ·
  <a href="#o-mundo-de-lirium">Mundo</a> ·
  <a href="#como-jogar">Como jogar</a> ·
  <a href="#arte-animação-e-trilha">Arte e trilha</a> ·
  <a href="#como-executar-o-projeto">Executar</a> ·
  <a href="#equipe-e-créditos">Equipe</a>
</p>

<p align="center"><img src="README-assets/divider.png" alt="" width="640"></p>

## Sobre o jogo

**Lirium** é o primeiro grande projeto da **Frost Wings**: um *walk simulator* narrativo com forte inspiração filosófica, sociológica e psicológica. Em vez de sustos rápidos, o jogo procura provocar ansiedade emocional e reflexão, e conta sua história pela ambientação, pela exploração e por uma narrativa indireta, que se revela aos poucos e pede interpretação ativa.

> No **Prólogo**, Alma, uma viajante que diz vir "da Corrente", acorda caída num lugar de névoa e silêncio: o **Limbo**. Ali encontra Dymitry, que quer entender o fluxo que corta o céu e lhe propõe uma condição. Adiante, uma porta leva ao **Abismo**.

**Temas explorados:** identidade humana · isolamento · vazio existencial · percepção da realidade · memória · trauma · comportamento social · medo psicológico.

**Inspirações declaradas pelo estúdio:** *Omori* (referência central), *Silent Hill 2*, *Cry of Fear*, *Sally Face*, *Undertale* e *The Stanley Parable*.

### O que já é jogável neste repositório

O repositório contém o **Prólogo** de Lirium, do primeiro frame até a porta do Abismo:

| Etapa | O que acontece |
| :-- | :-- |
| **Abertura** | Logotipo da Frost Wings, aviso de conteúdo sensível e recomendação de fones de ouvido. |
| **Menu principal** | Novo jogo com **3 espaços de save**, opções de vídeo, áudio, controles e idioma, e créditos. |
| **Cutscene inicial** | Vídeo de abertura, exibido na primeira entrada de um save novo. |
| **Despertar** | Alma aparece caída e só se levanta quando o jogador aperta uma tecla de movimento. |
| **Limbo** | Exploração de um mapa em camadas, com dicas de controle, itens e checkpoints de save automáticos. |
| **Dymitry** | Dois blocos de diálogo entre Alma e Dym (37 falas), com retratos e voz própria. |
| **Porta e Abismo** | A porta se abre e leva à cena **Abbys**, o Abismo. |

<p align="center"><img src="README-assets/showcase/menu-principal.jpg" alt="Arte do menu principal: o título Lirium em letras luminosas sobre uma fita prateada ondulante, em fundo preto" width="78%"></p>

### Aviso de conteúdo sensível

Lirium aborda temas sensíveis e situações que podem causar desconforto emocional em alguns jogadores, e o próprio jogo avisa isso na abertura. O uso de fones de ouvido é recomendado.

<p align="center"><img src="README-assets/studio/abertura-frost-wings.png" alt="Três telas da abertura do jogo: logotipo da Frost Wings, aviso de conteúdo sensível e recomendação de uso de fones de ouvido" width="100%"></p>

<p align="center"><img src="README-assets/divider.png" alt="" width="640"></p>

## Personagens

<table>
  <tr>
    <td width="50%" valign="top">
      <img src="README-assets/characters/alma.png" alt="Ficha de Alma: protagonista, com retrato a lápis, sprite de corpo inteiro, paleta de cores e uma fala do Prólogo" width="100%">
    </td>
    <td width="50%" valign="top">
      <img src="README-assets/characters/dymitry.png" alt="Ficha de Dymitry: antagonista, com retrato a lápis, sprite sentado, paleta de cores e uma fala do Prólogo" width="100%">
    </td>
  </tr>
</table>

**Alma** é a protagonista. No menu em livro do jogo, ela é descrita com túnica, olhos azul-celeste emoldurados por cílios brancos com detalhes dourados e cabelo em corte chanel. Sua origem é "a Corrente" (*Soul Current*, em inglês) e sua idade é um mistério (`???`).

**Dymitry**, chamado de **Dym** nos diálogos, é o antagonista da história. Sua ficha no menu em livro ainda está oculta (`???`), e a primeira coisa que ele faz ao encontrar Alma é pedir licença para esclarecer uma dúvida.

<p align="center"><img src="README-assets/divider.png" alt="" width="640"></p>

## O mundo de Lirium

O cenário não é só pano de fundo: ele reage, sugere e esconde. Cada ambiente é desenhado para contar parte da história sem precisar de uma linha de diálogo.

### O Limbo

Planícies de névoa, dunas em várias camadas com *parallax*, árvores secas e rochas que flutuam. É onde Alma desperta e onde o jogador aprende a se mover, a conversar e a salvar. Cada camada do fundo acompanha a câmera em velocidade diferente, e personagens e objetos passam à frente ou atrás uns dos outros conforme a posição vertical.

<p align="center"><img src="README-assets/showcase/limbo.jpg" alt="Montagem do Limbo: dunas enevoadas, árvores secas, uma rocha flutuante, Alma caminhando, Dymitry sentado sob uma exclamação e a porta de madeira" width="100%"></p>

### O Abismo

Um céu escuro, salpicado de brasas vermelhas, sobre uma imensa rocha flutuante. O Abismo é uma cena própria (`Abbys`), carregada quando o jogador atravessa a porta do Limbo.

<p align="center"><img src="README-assets/showcase/abismo.png" alt="Montagem do Abismo: céu vermelho-escuro, uma porta aberta mostrando o vazio e Alma caminhando sobre uma rocha flutuante" width="100%"></p>

### A porta

Ao se aproximar da porta do Limbo e interagir (`E`), toca uma animação de 6 quadros e o jogo carrega o Abismo.

<p align="center"><img src="README-assets/gameplay/porta-abrindo.png" alt="Sequência de 6 quadros da porta de madeira se abrindo e revelando um vazio escuro com pontos vermelhos" width="100%"></p>

> As imagens do Limbo e do Abismo são **montagens** feitas com as artes originais do jogo (céus, camadas de relevo, objetos e sprites), recompostas para esta apresentação. Os quadros da porta são os arquivos do projeto, apenas recortados e reposicionados, sem redesenho.

<p align="center"><img src="README-assets/divider.png" alt="" width="640"></p>

## Como jogar

Lirium se joga com **teclado** ou **controle** (Xbox e PlayStation). As dicas de controle aparecem na tela quando necessário e mudam de rótulo conforme o dispositivo em uso.

<p align="center"><img src="README-assets/gameplay/controles.png" alt="Quadro de controles: WASD para mover, Shift para correr, E para interagir, F para pegar itens, Esc para abrir o menu em livro e Q e E para trocar de aba, com os equivalentes no controle" width="100%"></p>

> **Interagir × pegar itens:** conversar, avançar diálogos, salvar e abrir portas usam `E`. Recolher itens e documentos usa `F`, a tecla que aparece como *Interact* nas opções de teclado. Movimento, corrida e as teclas de interação podem ser remapeados em **Opções › Controles**.

### Sistemas do jogo

| Sistema | O que faz |
| :-- | :-- |
| **Exploração** | Movimento 2D com ordenação por profundidade, fundo em camadas com *parallax* e câmera Cinemachine com zoom de abertura. |
| **Diálogos** | Texto com efeito de máquina de escrever, paginação automática, pausas dramáticas, retratos e voz por personagem. Disparam por aproximação ou por interação. |
| **Menu em livro** | Abas **Início** (tempo de jogo, capítulo, personagem atual e fichas), **Itens**, **Inventário**, **Documentos**, **Configurações** e **Sair**. |
| **Dicas de controle** | Caixas contextuais ("Aperte `E` para interagir"), que somem sozinhas quando a ação é feita e se adaptam a teclado, Xbox e PlayStation. |
| **Saves** | 3 espaços de save, checkpoints automáticos, pontos de save por interação e save ao concluir diálogos e pegar itens. Cada espaço guarda capítulo, tempo de jogo e posição. |
| **Itens e documentos** | Itens e documentos podem ser recolhidos no mapa e consultados no menu em livro. O banco atual inclui um *Galho podre* e uma *Página de Diário*. |
| **Cutscene e introdução** | Vídeo de abertura e despertar de Alma, só na primeira entrada de um save novo. |
| **Idiomas** | Português, inglês e espanhol, com textos e diálogos em arquivos JSON. |
| **Opções** | Vídeo (resolução, modo de tela e brilho), áudio (geral, música e efeitos), controles e idioma. |

<p align="center"><img src="README-assets/divider.png" alt="" width="640"></p>

## Arte, animação e trilha

### Animações da Alma

Alma é animada quadro a quadro: **12 quadros** de caminhada e **40 quadros** da sequência em que ela se levanta ao despertar.

<p align="center"><img src="README-assets/gameplay/animacoes-alma.png" alt="Prancha com os 12 quadros da caminhada de Alma e uma amostra de 8 dos 40 quadros da animação em que ela se levanta" width="100%"></p>

### Cutscene de abertura

A cutscene inicial é um vídeo ilustrado: uma criatura voa em direção a uma grande corrente no céu, que se desfaz em fragmentos; Alma cai e o título surge. Os créditos da equipe passam em seguida.

<p align="center"><img src="README-assets/showcase/cutscene-abertura.png" alt="Quatro quadros da cutscene: uma criatura voando, uma fita azul se desfazendo em fragmentos, Alma caindo e o título Lirium" width="100%"></p>

### Trilha sonora

A música é autoral e serve para sustentar a atmosfera sem chamar atenção para si.

| Faixa | Onde toca | Arquivo |
| :-- | :-- | :-- |
| *Into the Limbo* | Menu principal | `Musics/Songs/Into_the_Limbo__SoulBorn.wav` |
| *Strangeness* | Limbo | `Musics/Songs/Strangeness.mp3` |

As vozes dos diálogos ficam em `Resources/Audio/Voices` (`alma.wav` e `dym.wav`).

<p align="center"><img src="README-assets/divider.png" alt="" width="640"></p>

## Como executar o projeto

### Requisitos

| Item | Versão |
| :-- | :-- |
| **Unity** | `6000.3.8f1` (Unity 6.3), instalado pelo [Unity Hub](https://unity.com/download) |
| **Espaço em disco** | Cerca de 430 MB para clonar o repositório, mais a pasta `Library` gerada na primeira abertura |
| **Git** | Qualquer versão recente |

### Passo a passo

1. **Clone o repositório**
   ```bash
   git clone https://github.com/Lukwkk/Lirium.git
   ```
2. **Abra o projeto no Unity Hub**: clique em **Add › Add project from disk** e selecione a pasta **`SoulBorn_project`** (é ela que contém `Assets`, `Packages` e `ProjectSettings`, e não a raiz do repositório).
3. **Use a versão `6000.3.8f1`** do editor. Se ela não estiver instalada, o Unity Hub oferece a instalação.
4. **Aguarde a importação.** A pasta `Library` não é versionada, então a primeira abertura reimporta todos os assets e pode levar alguns minutos. Os pacotes (Cinemachine, Input System, URP etc.) são baixados automaticamente.
5. **Abra a cena inicial** `Assets/Scenes/Menu/Startup.unity` e aperte **Play** ▶. O jogo segue o fluxo completo: abertura → menu → novo jogo → cutscene → Limbo → Abismo.

### Gerar uma build

Todas as 13 cenas já estão na lista de build, com `Startup` em primeiro lugar. Abra **File › Build Profiles**, escolha a plataforma desktop desejada e clique em **Build**. Na primeira execução, o jogo usa a resolução nativa do monitor, em tela cheia sem bordas.

### Onde ficam os dados do jogador

O jogo grava na pasta de dados do Unity (`Application.persistentDataPath`):

| Arquivo | Conteúdo |
| :-- | :-- |
| `save_slot1.json`, `save_slot2.json`, `save_slot3.json` | Progresso de cada espaço de save |
| `config.rpgsave` | Resolução, modo de tela, brilho e volumes de áudio |

As teclas remapeadas ficam nas `PlayerPrefs` do Unity.

### Tecnologias

| | |
| :-- | :-- |
| **Motor** | Unity 6 (`6000.3.8f1`), com **Universal Render Pipeline** (URP 17.3) e pacotes 2D |
| **Câmera** | Cinemachine 3.1 |
| **Entrada** | Input System 1.18, para teclado e controle |
| **Dados** | Newtonsoft Json e arquivos JSON para diálogos, itens, capítulos, nomes e idiomas |
| **Interface** | uGUI e TextMesh Pro |
| **Linguagem** | C#, com cerca de 100 scripts organizados por sistema |

<details>
<summary><strong>Estrutura do repositório</strong></summary>

```text
Lirium/
├── README.md
├── README-assets/              # imagens criadas para este README
│   ├── banner.png
│   ├── divider.png
│   ├── characters/
│   ├── gameplay/
│   ├── showcase/
│   └── studio/
└── SoulBorn_project/           # projeto Unity (abra esta pasta no Unity Hub)
    ├── Assets/
    │   ├── Scenes/             # Startup, StartMenu, NewGame, Settings,
    │   │                       # Cutscene_Inicial, GameplayGeneral, Abbys
    │   ├── Scripts/            # BookMenu, Camera, Chapters, Dialogue, HintBox,
    │   │                       # Interaction, Items, Keybind, Languages, Menu,
    │   │                       # Music, Player, Save, DinamicScene e outros
    │   ├── Resources/          # JSON de diálogos, itens e idiomas, vozes, vídeos
    │   ├── Musics/             # trilha sonora, mixer e AudioManager
    │   ├── Sprites/            # personagens, cenários, portas e interface
    │   └── Prefab/
    ├── Packages/
    └── ProjectSettings/
```

</details>

<details>
<summary><strong>Marcos recentes do desenvolvimento</strong></summary>

Extraídos do histórico do Git:

| Versão | Data | Marco |
| :-- | :-- | :-- |
| v1.8.7 | 30/08/2026 | Música |
| v1.8.8 | 31/08/2026 | Tela de carregamento |
| v1.9 | 22/09/2026 | Menu em livro reformulado e painel de dicas |
| v1.9.1 | 14/10/2026 | Mapa do Limbo e cena do Abismo |
| v1.10 | 18/10/2026 | Cutscene |
| v1.11 | 22/11/2026 | Novas animações e correção de fundo |
| v1.14 | 25/11/2026 | Adição do Abismo |
| v1.15 | 02/12/2026 | Abismo funcionando por mudança de cena |
| v1.16 | 21/12/2026 | Melhoria nos cenários e ajustes |

</details>

<p align="center"><img src="README-assets/divider.png" alt="" width="640"></p>

## Equipe e créditos

A **Frost Wings** é uma pequena equipe independente que acredita que videogames podem ser uma forma legítima de expressão artística e emocional. Seu lema: *uma pequena equipe tentando fazer jogos que importam.*

Funções, conforme os créditos exibidos no jogo:

| Função | Nomes |
| :-- | :-- |
| Direção de jogo | Lucas César · Bruno Otávio |
| Roteiro e narrativa | Fábio Alves · Gustavo Sanada |
| Programação | Bruno Otávio · Lucas César |
| Arte e design | Sol Graminho · Fábio Alves · Bruno Otávio |
| Áudio e música | Bruno Otávio · Lucas César |
| Game design | Fábio Alves · Gustavo Sanada · Lucas César |
| Gerenciamento de produção | Isaque Serejo · Lucas César |

A equipe, como apresentada no site do estúdio: Bruno Otavio de Oliveira, Fabio Alves da Silva, Gustavo Seiji Sanada, Isaque Serejo Dantas, Lucas Cesar Santana de Deus e Vinicius Amourim.

### Links

- **Site oficial de Lirium e da Frost Wings:** <https://portfolioeducacionalrgs.com/TCC_2026/DS/frostwing/index.php>
- **Página do jogo:** <https://portfolioeducacionalrgs.com/TCC_2026/DS/frostwing/projetos.php>
- **Repositório:** <https://github.com/Lukwkk/Lirium>

### Sobre as imagens deste README

Todas as imagens da pasta [`README-assets/`](README-assets) foram criadas a partir de materiais do próprio jogo: sprites, cenários, retratos, quadros de vídeo e o banner oficial do site. O banner é o original, apenas convertido para PNG. Os demais arquivos são recortes, montagens e pranchas que não alteram os arquivos originais do projeto. Os textos nas imagens usam as fontes Cardo e Inter, ambas sob a licença SIL OFL.

### Direitos

© 2026 Frost Wings. Todos os direitos reservados, conforme o site oficial. Este repositório não inclui um arquivo de licença de uso.

<p align="center">
  <sub>Lirium é desenvolvido pela <strong>Frost Wings</strong>.</sub>
</p>
