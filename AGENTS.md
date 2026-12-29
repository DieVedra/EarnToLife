# EarnToLife

Unity 2D. Точную версию редактора бери из `ProjectSettings/ProjectVersion.txt`, пакеты из `Packages/manifest.json` и `packages-lock.json`. Запускай команды из корня проекта. Сначала проверь `git status --short` и локальные правки в затронутых файлах. Новые машины, сцены и скрипты могут ещё не отслеживаться Git.

## Где начинается выполнение

Пути к коду ниже отсчитываются от `Assets/Scripts`.

- В `ProjectSettings/EditorBuildSettings.asset` стартовая сцена — `Assets/Scenes/Bootstrap.unity`. `Game/SceneBootstrap.Awake` загружает `EntryScene` через `AssetProviders/SceneAssetLoader` и Addressables в режиме Single. `Game/SceneSwitch` собирает адрес уровня из `Part` и номера уровня игрока. При возврате в гараж учитывай `GameData.StartPanelInMenu`.
- В меню `Game/EntryPoint.Initialize` готовит глобальный UI, данные игрока, аудио и гараж. После создания `LogicEntryScene` и инициализации карты запускается `StartGame`. Ищи логику панелей в `Game/UI/UIEntryScene`, общую шторку и индикатор загрузки в `Game/UI/GlobalUI`.
- В заезде `Game/Game.Initialize` создаёт UI, инициализирует `ILevel`, `TimeScaler` и `ActionAnalyzer`, затем машину, счётчики, `ResultsLevelProvider` и `LogicUILevel`. `Game.Update` и `FixedUpdate` передают управление машине только после создания UI и вне паузы. Учитывай также `GamePause`, `TimeScaler` и приостановку звука.
- Reflex связывает глобальные зависимости через `Assets/Resources/RootScope.prefab` и `Installers/GlobalInstallers`. Для меню и заезда смотри `EntryScenesInstallers` и `LevelScenesInstallers` в `Installers`. Проверяй и регистрацию типа, и ссылку на компонент в сцене или префабе. Например, `GlobalAudioInstaller` регистрирует несколько интерфейсов одного экземпляра, `SignalsInstaller` создаёт сигналы для уровня.
- `Game/Player/PlayerDataHandler` хранит состояние игрока. При включённом сохранении `Game/SaveService/SaveService.cs` пишет в `Application.dataPath + "/SaveData.dat"`. В редакторе это пользовательское сохранение в Assets. Не затирай его при проверках.

## Машина и физика

- `Game.InitCar` получает индекс выбранного места. `Game/Garage/CarConfigurationProvider` собирает характеристики из `ParkingLotConfiguration` и данных улучшений. `CarInLevelAssetProvider` грузит `CarToGame{индекс + 1}`. Для гаража проверь `GaragePrefabsAssetProvider` отдельно. Файл префаба ещё не гарантирует, что адрес зарегистрирован.
- `Game/Car/CarInLevel.cs` собирает компоненты машины и состояния `CarFSM`. Переходы из `Control/ControlCar.cs` идут через `IStateSetter`. Проверь обе стороны интерфейса. `SetKeyLastState` блокирует дальнейшие переходы. Для изменения физики проверь `FixedUpdateCar`, слои, коллайдеры, подвеску и параметры конкретной машины в `Assets/Prefabs/Cars`.
- При разрыве корпуса `BackCarHandler.DestructNow` создаёт `WheelJoint2D` и передаёт невидимое колесо через событие в `DestructionCar`, затем в `CarInLevel.CarBrokenIntoTwoParts`. Проверь флаги разрушения, заднюю подвеску, центр масс, массу и слушателей команды R3. События двух классов имеют одинаковое имя.
- Для ссылок на объекты сверяй GUID из `.meta`, локальный `fileID` и переопределения экземпляра. У адресуемых ресурсов сопоставь `m_GUID` и `m_Address` в `Assets/AddressableAssetsData/AssetGroups`. Сохраняй существующие GUID и значения Inspector при переименованиях и переносах.

## Изменения и проверка

- Следуй стилю соседнего кода и навыку `unity-code-style`, когда он доступен. Явные модификаторы доступа, `_camelCase` для закрытых полей, UniTask с отменой по владельцу, TMP для текста. Разделяй View, логику и провайдеры. Для подписок и операций Addressables проверь парные отписки, `Dispose`, `Shutdown` и `Unload` при уходе со сцены.
- Для анализа влияния есть `$earntolife-impact`, для проверки редактора и загрузки ресурсов — `$earntolife-unity-check`. Оба навыка лежат в `.agents/skills`. Если каталог навыков ещё не обновился, открой нужный `SKILL.md` напрямую.
- Быстрая проверка C# после импорта Unity требует .NET SDK 10. `dotnet run --project Tools/CodeMap -- check` проверяет `Assembly-CSharp` с параметрами из `Assembly-CSharp.rsp`. `refs CarInLevel._forceGun` и `assets CarInLevel._forceGun` вместо `check` показывают ссылки в коде и значения в Unity YAML. Для редакторских скриптов, генераторов и поведения игры проверяй саму Unity.
- Для Unity MCP сначала проверь `mcpforunity://instances`, корень проекта и `mcpforunity://editor/state`. Не меняй чужой экземпляр. После изменения дождись окончания компиляции, проверь Console и подходящий сценарий. Если редактор закрыт, различай проверки по файлам, компиляцию в batchmode и Play Mode.
- Не редактируй сгенерированные `Library`, `Temp`, файлы решения Unity и кеш пакетов как исходники. Проверяй итоговый diff, включая метафайлы, новые файлы и возможные побочные изменения после импорта.
