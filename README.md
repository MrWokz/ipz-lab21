# Лабораторна робота №21. Комбінація патернів: архітектура ігрової системи

**Мета:** поєднати Singleton, Observer, Factory, State, Command та Facade в одній системі.

Сцена: `Assets/Lab21_GameArchitecture/Scenes/Lab21_GameArchitecture.unity`. `W/A/S/D` — рух гравця, `Z` — скасувати дію, кнопка `SpawnEnemy()` створює ворога.

## Схема

```mermaid
classDiagram
    class GameFacade {
        +StartGame()
        +SpawnEnemy()
        +MovePlayer(Vector3)
        +UndoLastAction()
    }
    class GameManager {
        <<Singleton>>
        +Instance
        +OnGameStarted
        +OnEnemySpawned
        +OnActionUndone
    }
    class EnemyFactory {
        <<Factory>>
        +CreateEnemy()
    }
    class Enemy {
        <<Context>>
        +SetState(IEnemyState)
    }
    class IEnemyState {
        <<interface>>
    }
    class PatrolState
    class AttackState
    class CommandInvoker {
        +ExecuteCommand(ICommand)
        +UndoLast()
    }
    class ICommand {
        <<interface>>
        +Execute()
        +Undo()
    }
    class UIManager {
        <<Observer>>
    }
    GameController --> GameFacade
    GameFacade --> GameManager
    GameFacade --> EnemyFactory
    GameFacade --> CommandInvoker
    EnemyFactory ..> Enemy : creates
    Enemy --> IEnemyState
    IEnemyState <|.. PatrolState
    IEnemyState <|.. AttackState
    CommandInvoker o--> ICommand
    ICommand <|.. MovePlayerCommand
    ICommand <|.. SpawnEnemyCommand
    UIManager ..> GameManager : підписка на події
```

## Ролі патернів
| Патерн | Клас | Задача |
|---|---|---|
| Singleton | `GameManager` | єдиний центр керування, `DontDestroyOnLoad` |
| Observer | `GameManager` (події) + `UIManager` | UI реагує на старт гри, появу ворога, скасування |
| Factory | `EnemyFactory` | єдине місце створення ворогів |
| State | `Enemy`, `PatrolState`, `AttackState` | патруль, поки гравець далеко; атака, коли він поруч |
| Command | `CommandInvoker`, `MovePlayerCommand`, `SpawnEnemyCommand` | історія дій та `UndoLastAction()` |
| Facade | `GameFacade` | простий API `StartGame()`, `SpawnEnemy()`, `UndoLastAction()` |

## Чому саме така комбінація
Гра з гравцем і ворогами потребує: одного центра подій (Singleton + Observer), керованого створення ворогів (Factory), різної поведінки залежно від ситуації (State), скасування дій (Command) і простої точки входу для клієнтського коду (Facade). Кожен патерн вирішує окрему задачу, а компоненти слабко зв'язані між собою.

## Як відкрити
Відкрити теку проєкту в Unity Hub (**Unity 6.3 LTS, 6000.3.29f1**), відкрити сцену з теки `Assets/Lab21_GameArchitecture/Scenes` і натиснути **Play**.
