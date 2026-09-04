# Co-op idle RPG/clicker — Unity-проект (MVP: культивация)

Архитектурный фундамент проекта. Полное описание решений — в [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md),
кодстайл — в [`docs/CODING_STANDARDS.md`](docs/CODING_STANDARDS.md).

## Как открыть

1. Установи [Unity Hub](https://unity.com/download), через него — последнюю Unity 6 LTS.
2. В Unity Hub: **Open** → выбери эту папку (`unity-game`) целиком.
3. При первом открытии Unity сам создаст `ProjectSettings/` и `Library/` — это нормально,
   `Library/` в `.gitignore` и коммитить её не нужно.
4. Открой **Window → General → Test Runner → EditMode** и прогони `Game.Domain.Tests` —
   должны пройти `CombatMathTests` и `ProgressionMathTests` без запуска Play Mode.

## Структура

Слоистая архитектура (Domain → Application → Infrastructure/Content → Presentation) —
подробности и обоснование в `docs/ARCHITECTURE.md`. Коротко:

- `Assets/Scripts/Domain` — чистый C#, никакого `UnityEngine` (проверяется `asmdef`-флагом
  `noEngineReferences`).
- `Assets/Scripts/Application` — use case'ы, знают только про Domain.
- `Assets/Scripts/Infrastructure` — save/load, конфиг из ScriptableObject, заглушки под
  будущий мультиплеер/World Boss.
- `Assets/Scripts/Content` — ScriptableObject-определения (классы, таланты, свитки, здания,
  тема).
- `Assets/Scripts/Presentation` — MonoBehaviour: сцены, UI, инпут.

## Дальше

План первого vertical slice — последний раздел `docs/ARCHITECTURE.md` ("17. План первого
вертикального среза"), 10 шагов от открытия проекта до играбельных этажей 1-10.
