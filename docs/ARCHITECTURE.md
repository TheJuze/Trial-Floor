# Архитектура проекта — co-op idle RPG/clicker (культивация, MVP)

Фундамент архитектуры под первый плейabl-прототип. Код в `Assets/Scripts` — не полная игра,
а скелет: реальные Domain-модели и часть use case'ов работают по-настоящему (см. тесты),
остальное — компилируемые заглушки с TODO в местах, которые зависят от ещё не принятых
геймдизайн-решений (конкретные враги, генерация этажей и т.п.).

---

## 1-3. Структура папок, asmdef, слои

```
Assets/
  Scripts/
    Domain/              [Game.Domain.asmdef]        — чистый C#, noEngineReferences: true
      Common/             ContentId, IClock
      Characters/         CharacterClass, CharacterStats, Character, Ability, AbilityCooldown
      Party/              Party, PartySlot, NpcCompanion
      Runs/               RunState, FloorState, Enemy, Boss, DeathResult, RewardResult
      Trials/             TrialScroll, TrialModifier
      Talents/            Talent, TalentNode, TalentTree
      Base/               PersonalBase, PersonalBaseBuilding
      Sect/               Sect, SectBuilding, SectContribution, SectDevelopmentVote
      Social/             Bond, MentorshipLink
      Theme/              ThemeEntry, IThemeCatalog (текстовые данные, без Sprite/AudioClip)
      Automation/         AutomationRule
      Combat/             CombatMath (чистые формулы)
      Progression/        ProgressionMath (чистые формулы)
      Profile/            PlayerProfile, SaveGameData (DTO для сохранения)

    Application/          [Game.Application.asmdef -> Domain]
      Ports/              IConfigRepository, ISaveRepository, IWorldBossService, IPartySessionService
      UseCases/           StartRunUseCase, TickRunUseCase, ChooseTrialScrollUseCase,
                          ResolveDeathUseCase, UpgradeTalentUseCase, UpgradeSectBuildingUseCase

    Infrastructure/        [Game.Infrastructure.asmdef -> Domain, Application, Content]
      Config/             UnityConfigRepository (ScriptableObject -> Domain)
      Persistence/        JsonFileSaveRepository (JSON на диск)
      WorldBoss/          LocalWorldBossService (MVP-заглушка под IWorldBossService)
      Multiplayer/        LocalPartySessionService (MVP-заглушка под IPartySessionService)
      Time/               SystemClock

    Presentation/          [Game.Presentation.asmdef -> Domain, Application, Infrastructure, Content]
      Bootstrap/          GameCompositionRoot (MonoBehaviour, ручной DI, НЕ singleton)
      CharacterSelect/    CharacterSelectController
      Combat/             (сюда ляжет экран боя)

    Content/               [Game.Content.asmdef -> Domain]
      Classes/            CharacterClassDefinition, AbilityDefinition (ScriptableObject)
      Talents/            TalentDefinition
      Trials/             TrialScrollDefinition
      SectBuildings/      SectBuildingDefinition
      Theme/              ThemeCatalogAsset (реализует IThemeCatalog + отдаёт Sprite отдельно)

    Tests/
      Domain/             [Game.Domain.Tests.asmdef, EditMode] CombatMathTests, ProgressionMathTests

  Prefabs/, Scenes/, Art/{Sprites,Fonts,Audio}/, Resources/, Settings/, Content/ (.asset-инстансы)
```

Зависимости строго в одну сторону: `Presentation -> Infrastructure -> Application -> Domain`,
`Content -> Domain`. Domain ни на что не ссылается (`noEngineReferences: true` в asmdef —
Unity физически не даст добавить туда `UnityEngine`-код).

**Важный нейминг-капкан**: слой называется `Game.Application`, а в Unity есть свой
`UnityEngine.Application` (тот самый `Application.persistentDataPath`). Это два разных типа.
В `Infrastructure/Persistence/JsonFileSaveRepository.cs` я на всякий случай обращаюсь к нему
через полное имя `UnityEngine.Application.persistentDataPath`, чтобы не словить путаницу,
если кто-то добавит `using Game.Application;` в файл.

---

## 4-5. Что pure C#, что MonoBehaviour

**Pure C# (Domain + Application, никогда не наследуются от MonoBehaviour/ScriptableObject):**
всё в `Domain/*` и `Application/*` — модели, use case'ы, интерфейсы-порты. Тестируются в
EditMode без запуска Play Mode (см. `Assets/Scripts/Tests/Domain`).

**MonoBehaviour (только Presentation):** `GameCompositionRoot`, `CharacterSelectController`
и всё, что будет добавлено под экран боя/UI/инпут. Их задача — держать сериализуемые ссылки
на сцену/префабы, слушать Unity-события (`Awake`, `OnClick` и т.п.) и одной строчкой звать
use case. Никакой бизнес-логики внутри `OnGUI`/`Update` быть не должно — это адаптер, не мозг.

**ScriptableObject (только Content):** `CharacterClassDefinition`, `TalentDefinition`,
`TrialScrollDefinition`, `SectBuildingDefinition`, `ThemeCatalogAsset` — статичные данные,
которые дизайнер крутит в инспекторе. Runtime-состояние в них не живёт (см. п.7).

---

## 6-7. ScriptableObject vs Save JSON

**В ScriptableObject (Content, только конфиг/баланс, редактируется дизайнером):**
- характеристики классов и способностей (`CharacterClassDefinition`);
- таланты, их максимальный ранг, стоимость (`TalentDefinition`);
- свитки испытаний и их модификаторы (`TrialScrollDefinition`);
- здания секты — базовая стоимость и `GrowthRate` (`SectBuildingDefinition`);
- theme-данные — названия/описания/иконки по stable id (`ThemeCatalogAsset`).

**В save JSON (Infrastructure/Persistence, через `SaveGameData` — см. `Domain/Profile`):**
```json
{
  "schemaVersion": 1,
  "playerId": "local_player",
  "permanentCurrency": 1240.0,
  "unlockedCharacterClassIds": ["class_sword_cultivator", "class_guardian"],
  "selectedCharacterClassId": "class_sword_cultivator",
  "personalBaseBuildings": [
    { "buildingId": "building_training_yard", "level": 3 }
  ],
  "highestFloorReached": 27
}
```
Правило простое: **runtime state, который меняется во время игры → JSON. Баланс/данные,
которые крутит дизайнер → ScriptableObject.** `RunState` (текущий забег) в JSON не сохраняется
в MVP вообще — при закрытии игры активный ран считается прерванным (оффлайн-прогресс идёт по
отдельной формуле, см. п.13/раздел AFK в брифе), сохраняется только то, что осталось "насовсем".

---

## 8-10. Domain-модели, use case'ы, сервисы/интерфейсы

Все модели из брифа заведены (список — см. дерево папок выше, 1:1 соответствует твоему
списку "Domain-модели, которые нужно предусмотреть"). Из системного списка:

- **В Domain (чистая логика, работает без Unity):** формулы и модели, которые ничего не
  сохраняют и ни с кем не общаются наружу — `CombatMath`, `ProgressionMath`,  все модели.
  Более "процедурные" системы из твоего списка (`CombatSystem`, `AbilitySystem`,
  `RunProgressionSystem`, `TrialFloorSystem`, `RewardSystem`, `DeathProgressionSystem`,
  `TalentSystem`, `AutomationSystem`, `NpcSystem`, `PersonalBaseSystem`, `SectSystem`,
  `SectBuildingUpgradeSystem`, `SectVotingSystem`, `MentorshipSystem`) — это не отдельный
  слой, а Domain-сервисы (статические классы вроде `CombatMath`/`ProgressionMath` или
  небольшие stateless-классы рядом с моделями), на которые опираются use case'ы.
- **В Application (оркестрация):** `StartRunUseCase`, `TickRunUseCase`,
  `ChooseTrialScrollUseCase`, `ResolveDeathUseCase`, `UpgradeTalentUseCase`,
  `UpgradeSectBuildingUseCase` — уже созданы, два (`StartRunUseCase`, `ResolveDeathUseCase`,
  `UpgradeSectBuildingUseCase`) рабочие целиком, остальные — с TODO на связке с ещё не
  написанными системами боя/этажей.
- **В Infrastructure (реальный I/O и внешние источники состояния):** `SaveLoadService`
  → `JsonFileSaveRepository`, `ConfigRepository` → `UnityConfigRepository`,
  `LocalWorldBossService`, `IWorldBossService`, `LocalPartySessionService`,
  `IPartySessionService`, `IClock`/`SystemClock`. `ThemeResolver` — по сути и есть
  `IThemeCatalog.TryGet`, отдельного класса не потребовалось.

---

## 11. Theme layer

Домен работает только с `ContentId` ("class_sword_cultivator", "building_alchemy_hall" и
т.п.) — это уже так во всех моделях. Отображение разбито на два уровня:

1. `Domain.Theme.IThemeCatalog` / `ThemeEntry` — **чистые данные без UnityEngine** (имя,
   описание, локализационный ключ и *ключи* иконки/стиля/звука — тоже просто строки).
   Этим может пользоваться даже Application, если понадобится текст в логах.
2. `Content.Theme.ThemeCatalogAsset` — ScriptableObject, который реализует `IThemeCatalog`
   для текста и отдельно отдаёт `Sprite` через `TryGetIcon(ContentId, out Sprite)` — этот
   метод не в интерфейсе специально, чтобы Domain/Application не могли даже случайно
   зависеть от `UnityEngine.Sprite`.

Theme pack на другой язык/регион — это второй `ThemeCatalogAsset` с теми же stable id, но
другими `displayName`/`icon`. Меняется ассет в композиции — не строчка кода.

---

## 12-13. Future multiplayer и World Boss

Оба заложены как порты в `Application/Ports`, реализованные MVP-заглушками в
`Infrastructure`:

- `IPartySessionService` → `LocalPartySessionService` (сейчас всегда пустой список — "кому
  бы то ни было ещё в паке нет, всё остальное NPC"). `StartRunUseCase` уже вызывает именно
  порт, а не что-то захардкоженное, так что реальный netcode-адаптер подключится без
  изменений в use case'ах и `Party`/`PartySlot`.
- `IWorldBossService` → `LocalWorldBossService` (HP босса живёт в памяти локального процесса,
  на каждый этаж генерируется по формуле). Когда появится настоящий World Boss на
  этажах 10/20/30 с общим HP на всех игроков мира — меняется только реализация порта на
  сетевую; `Boss`, `TrialFloorSystem`-логика и Presentation не трогаются.

---

## 14. Save/load

`Domain.Profile.SaveGameData` — плоский DTO с публичными полями (не свойствами — так
требует `UnityEngine.JsonUtility`, который сериализует только поля). `PlayerProfile`
(доменная модель) конвертируется в/из `SaveGameData` на границе Infrastructure —
Domain/Application никогда не работают с самим JSON. `JsonFileSaveRepository` пишет файл в
`UnityEngine.Application.persistentDataPath/save.json`. Маппинг `PlayerProfile <-> SaveGameData`
— то, что нужно дописать в `Infrastructure/Persistence` следующим шагом (сейчас есть только
чтение/запись самого DTO).

---

## 15. Минимальный набор файлов для первого коммита

Всё, что уже создано в `Assets/Scripts`, `Assets/Content`, `docs/`, плюс:
- `.gitignore` под Unity (создан, см. корень проекта);
- пустые `Assets/Scenes/CharacterSelect.unity`, `Assets/Scenes/Battle.unity` (создаются в
  Editor — пустые сцены нельзя сгенерировать текстом надёжно, это первый шаг в Unity);
- `ProjectSettings/` и `Packages/manifest.json` — тоже создаёт сам Editor при первом
  открытии/сохранении проекта.

То есть: **весь код и asmdef-структуру можно коммитить прямо сейчас**, `ProjectSettings` и
сцены появятся после первого открытия в Unity Hub.

---

## 16. C#-примеры

Смотри код — он не отдельно от документа, а уже лежит в `Assets/Scripts`:
- модели: `Domain/Runs/RunState.cs`, `Domain/Party/Party.cs`, `Domain/Sect/Sect.cs`;
- интерфейсы/порты: `Application/Ports/*`;
- use case: `Application/UseCases/StartRunUseCase.cs`, `ResolveDeathUseCase.cs`,
  `UpgradeSectBuildingUseCase.cs` (полностью рабочие);
- инфраструктурный адаптер: `Infrastructure/Config/UnityConfigRepository.cs`;
- MonoBehaviour-адаптер и композиция: `Presentation/Bootstrap/GameCompositionRoot.cs`,
  `Presentation/CharacterSelect/CharacterSelectController.cs`;
- тесты, доказывающие что Domain реально тестируется без Play Mode:
  `Tests/Domain/CombatMathTests.cs`, `ProgressionMathTests.cs`.

---

## 17. План первого вертикального среза

Из твоих 20 пунктов — конкретный порядок, чтобы к концу были играбельные первые 10 этажей:

1. **Открыть проект в Unity Hub** (LTS 6000.x), убедиться что asmdef-графа компилируется
   без ошибок, прогнать `CombatMathTests`/`ProgressionMathTests` в Test Runner.
2. **Content-ассеты для 4 классов** — создать `CharacterClassDefinition` для Sword
   Cultivator/Guardian/Alchemist/Formation Master через `[CreateAssetMenu]`, забить базовые
   статы и по 1-3 способности.
3. **Экран выбора персонажа** — простейший UGUI: 4 кнопки → `CharacterSelectController`,
   первый класс без ачивки, остальные закрыты (флаг в `PlayerProfile.UnlockedCharacterClassIds`).
4. **FloorGenerationSystem (новый Domain-сервис)** — генерирует `FloorState` на этажи 1-10,
   на этаже 10 — `Boss`. Без рандома пока не нужно — фиксированный набор врагов на этаж ок.
5. **CombatSystem (новый Domain-сервис) + доработать `TickRunUseCase`** — авто-бой между
   живыми `PartySlot.Occupant` и `FloorState.Enemies`/`Boss` через `CombatMath.CalculateDamage`,
   с учётом `EfficiencyMultiplier` у NPC-слотов.
6. **Экран боя (Presentation.Combat)** — MonoBehaviour, который раз в кадр вызывает
   `TickRunUseCase.Execute` и рисует HP/этаж; 3 кнопки активных способностей дергают
   `AbilityCooldown.Trigger` + наносят урон через тот же `CombatMath`.
7. **Trial Floor на этаже 10** — экран выбора одного из 2-3 `TrialScrollDefinition` через
   `ChooseTrialScrollUseCase`; применённые модификаторы учитываются в `CombatSystem`.
8. **Смерть пачки → `ResolveDeathUseCase`** — уже готов; повесить на экран `Party.IsWiped`.
9. **Один permanent upgrade** — простейший `UpgradeTalentUseCase`-подобный вызов, тратящий
   `PlayerProfile.PermanentCurrency` на +X% к статам следующего рана.
10. **Save/load + debug-панель** — доделать маппинг `PlayerProfile <-> SaveGameData`
    (Infrastructure), кнопка "Save"/"Load" в UI, и debug-панель (`OnGUI` или простой UGUI-текст),
    печатающая `RunState`/`PlayerProfile` в реальном времени.

Каждый пункт — самостоятельный PR/коммит поверх текущего фундамента.
