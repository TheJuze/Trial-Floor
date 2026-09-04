# Unity C# — стандарты кода для проекта

Свод правил, которым я буду следовать при генерации скриптов для этого проекта.
Собрано из официального Unity Manual, Unity C# Style Guide и практик по структуре Unity 6-проектов.

## Структура проекта

```
Assets/
  Scripts/
    Runtime/       — игровой код (namespace <Company>.<Project>)
    Editor/         — редакторские инструменты (свой asmdef, не попадает в билд)
    Tests/          — EditMode/PlayMode тесты
  Prefabs/
  ScriptableObjects/ — конфиги данных (уровни, характеристики предметов и т.п.)
  Scenes/
  Art/
    Sprites/
    Fonts/
    Audio/
  Resources/        — только то, что реально грузится через Resources.Load
  Settings/          — Input Actions, URP-профили и т.п.
```

Разделение через Assembly Definition Files (.asmdef): Runtime / Editor / Tests — отдельные сборки. Это ускоряет компиляцию и не даёт editor-коду попасть в билд.

## Именование (на основе Microsoft C# guidelines + Unity-адаптации)

- `PascalCase` — классы, методы, публичные поля/свойства, константы.
- `camelCase` — локальные переменные, параметры.
- `_camelCase` — приватные поля.
- Названия говорят за себя: `PlayerHealth`, не `PH` или `hp1`.
- Один класс — один файл, имя файла = имя класса.
- Интерфейсы с префиксом `I`: `IDamageable`.

## Жизненный цикл и ссылки

- Для UnityEngine.Object сравнивать через `obj == null`, а не `ReferenceEquals` — Unity переопределяет `==` для отслеживания "уничтоженных" объектов.
- Кэшировать `GetComponent<T>()` в `Awake()`/`Start()`, не вызывать в `Update()`.
- Не держать ссылки на объекты сцены в `static` полях — они переживают выгрузку сцены и мешают сборке мусора.

## Производительность

- Не аллоцировать в `Update()`/`FixedUpdate()` — избегать LINQ, `new List<>()`, конкатенации строк в горячих путях.
- Переиспользовать коллекции (кэшировать и очищать `.Clear()` вместо пересоздания).
- Не плодить активные `Update()` — по возможности стягивать логику в один менеджер, который сам раздаёт тики.
- Для async-операций использовать `Awaitable` (Unity 6+), а не `System.Threading.Tasks.Task` — он "понимает" цикл обновления движка и меньше аллоцирует.
- Не использовать финализаторы (`~ClassName()`) в игровом коде — они выполняются недетерминированно и нагружают GC.

## Архитектура

- Компонентный подход: маленькие MonoBehaviour с одной ответственностью, а не god-object на 2000 строк.
- Данные — через `ScriptableObject` (конфиги предметов, уровней, характеристик), а не хардкод в скриптах.
- События — через C# events/`UnityEvent` или паттерн наблюдателя, чтобы снизить связанность между системами (например, UI не должен напрямую лезть в логику игрока).
- Для большого количества однотипных сущностей (сотни врагов/пуль) — рассмотреть ECS/Jobs + Burst, но для прототипа/первой игры это избыточно, обычных MonoBehaviour достаточно.

## Прочее

- `#if UNITY_EDITOR` и scripting define symbols — чтобы редакторский код не попадал в билд.
- Один паблик API на класс — что не должно вызываться снаружи, помечать `private`/`protected`.
- Комментарии объясняют "почему", а не "что" (код и так читаемый за счёт именования).

## Источники

- [Unity Manual — Programming best practices](https://docs.unity3d.com/6000.3/Documentation/Manual/programming-best-practices.html)
- [Unity C# Code Style Guide (thomasjacobsen-unity)](https://github.com/thomasjacobsen-unity/Unity-Code-Style-Guide)
- [Unity 6 Project Structure — best practices](https://samuel-asher-rivello.medium.com/unity-project-structure-a694792cefed)
- [SamuelAsherRivello/unity-best-practices](https://github.com/SamuelAsherRivello/unity-best-practices)
