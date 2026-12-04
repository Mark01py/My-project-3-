# Mercado Zombie

Jogo 3D de sobrevivência em Unity 6 (6000.3, URP). O jogador é um skatista preso em um mercado tomado por zumbis:
derrote todos os zumbis de cada fase, use as essências (vida, velocidade e força), pegue as chaves e avance até a vitória.

**Prova de Jogos Digitais — Entrega 2** · Faculdade de Nova Serrana (FANS)

## Integrantes

- Philipe Augusto
- Marcos Augusto

## Como jogar

| Ação | Controle |
| --- | --- |
| Mover | W A S D |
| Atacar com a garrafa | Botão esquerdo do mouse |
| Usar a essência guardada | Espaço |
| Interagir (portas, elevador) | E |
| Pausar | Esc |

Fluxo: **Splash (logo FANS) → Menu principal → Fase 1 → Fase 2 → Fase 3 → Vitória** (ou Derrota).
A dificuldade aumenta a cada fase: mais zumbis e tipos mais rápidos (verde, amarelo e roxo).

## Requisitos da entrega e onde estão

| Requisito | Onde |
| --- | --- |
| NPC com máquina de estados (Idle, Walk, Attack) | `Assets/Scripts/AI` (`EnemyBrain`, `IEnemyState` e um arquivo por estado) + `Assets/Animations/Zumbi.controller` |
| Personagem com Animator (Idle, Walk, Attack, Drink) | `Assets/Animations/SkatistaControler.controller`, `PlayerMovement`, `PlayerAttack` |
| IA com NavMesh, percepção e comportamentos | `EnemyMovement` (NavMeshAgent), `EnemySensor` (distância, ângulo e Linecast), `NoiseSystem`, `EnemyCommunication` |
| Mecânicas integradas | Interação (E), inventário, objetivos, checkpoints, objetos destrutíveis, Joints (`Assets/Scripts/Mecanicas`) |
| Modelagem 3D (cenário) | `Assets/Objects` (22 modelos: mercado, mesas, banquinho, geladeira, prateleiras, lixeiras...) |
| Menu principal em cena separada | `Assets/Scenes/MainMenu.unity` |
| Menu de pausa + volume dos efeitos e da música | `InGameController`, `AudioController` (sliders Musica e Efeitos ligados ao AudioMixer) |
| Sistema de progressão | Fases 1 → 3 (`EnemySceneChanger`), dificuldade crescente, essências e objetivos por fase |
| Logo da FANS na abertura | `Assets/Scenes/Splash.unity` + `SplashScreen` |
| Build para Windows | `Build > Build Settings > Windows`, ou menu de scripts `BuildWindows.Gerar` |

## Arquitetura da IA (resumo)

- `EnemyBrain` guarda o estado atual e os parâmetros de balanceamento; cada comportamento é uma classe independente
  que implementa `IEnemyState` (`Enter`, `Update`, `Exit`).
- Estados: Idle, Patrol (entre `PatrolPoint_A..D`), Wander, Investigate, Chase, Attack, Search, Hurt, Dead, Return.
- Percepção: distância + ângulo de visão + `Linecast` até o jogador (parede bloqueia). Barulhos (`PlayerNoise`) e
  alertas de aliados (`EnemyCommunication`) levam ao estado Investigate.
- Movimento separado da lógica: `EnemyMovement` (NavMeshAgent); animação separada: `EnemyAnimator` (Blend Tree 2D Speed x Alert,
  triggers Attack/Hurt e Animation Event no momento do golpe).
- Na morte o zumbi vira ragdoll (Character Joints).

## Abrir o projeto

Unity **6000.3.11f1**. Abra a pasta do repositório no Unity Hub e a cena `Assets/Scenes/Splash.unity`.

## Documentação da entrega (Etapa 3)

- `docs/GDD_MercadoZombie.pdf` - GDD final, com a seção de otimização (medições do Profiler antes e depois), lista de assets e integrantes.
- `docs/medicoes/` - dados brutos das medições (`A`/`AN` = antes, `C`/`CN` = depois; sufixo `N` = sem zumbis).
- `docs/itch/` - capturas de tela, capa 630x500 e `PAGINA_ITCHIO.md` (texto, tags e créditos da página do Itch.io).
- Medições: menu de scripts `MedicaoRun.Rodar` com o argumento `-medir A|AN|C|CN` (usa `ProfilerRecorder`).
