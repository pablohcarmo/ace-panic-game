# Ace Panic

Projeto educacional de jogo de obstáculos em **2D**, desenvolvido durante meu período de aprendizado com a Unity e C#, acompanhando o curso [Aprenda Unity](https://aprendaunity.com.br/).

## O jogo

O jogador movimenta o personagem para a esquerda e para a direita para evitar espinhos. O projeto inclui animações, geração de obstáculos e cenas de interface e partida.

| Partida | Pontuação e recorde |
| :---: | :---: |
| <img src="docs/images/gameplay.png" alt="Personagem desviando dos espinhos durante a partida de Ace Panic" width="240"> | <img src="docs/images/socre.png" alt="Tela de Ace Panic com pontuação da última partida e recorde" width="240"> |

| Plataforma | Ação | Controle |
| --- | --- | --- |
| Editor da Unity | Mover para a esquerda | Seta para a esquerda ou A |
| Editor da Unity | Mover para a direita | Seta para a direita ou D |

O movimento utiliza o eixo `Horizontal` configurado no Input Manager.

## Aprendizado e implementação

- Organização do jogo com cenas, prefabs e componentes da Unity.
- Controle do personagem com `Rigidbody2D`, mudança de direção e troca de colisores entre repouso e corrida.
- Geração de obstáculos em posições predefinidas e detecção de colisões.
- Leitura de pontuação e recorde com `PlayerPrefs`.
- Interface com Unity UI (uGUI), animações e transições entre cenas.

O projeto é uma demonstração de aprendizado, não uma implementação atualizada segundo padrões modernos de arquitetura de jogos.

## Estrutura do projeto

- `Assets/Scripts/`: código C# do jogo.
- `Assets/Scene/`: cenas da interface e da partida.
- `Assets/Prefab/` e `Assets/Animations/`: objetos reutilizáveis e animações.
- `Assets/Sprites/` e `Assets/Fonts/`: recursos gráficos e fonte.
- `ProjectSettings/`: configurações originais da Unity; `ProjectVersion.txt` registra a versão 5.3.3f1.

A interface utiliza a Unity UI integrada à Unity 5.3. O projeto mantém a pasta `Library/` e os arquivos gerados de IDE presentes no acervo local.

## Autoria, recursos e licença

Este é um projeto de estudo. Recursos gráficos, personagens e fontes podem ter origem em terceiros; a procedência e as permissões de redistribuição de cada arquivo devem ser verificadas antes de reutilização ou publicação de builds.

A licença [MIT](LICENSE) se aplica **somente ao código C# original de minha autoria em `Assets/Scripts/`**, excluindo código de terceiros, como `TimerCS.cs`, que contém um aviso de copyright de gameDev7. Ela não concede direitos sobre personagens, imagens, fontes, músicas, efeitos sonoros ou builds que os incluam. O fato de um arquivo estar neste repositório não significa que ele possa ser redistribuído ou utilizado comercialmente.
