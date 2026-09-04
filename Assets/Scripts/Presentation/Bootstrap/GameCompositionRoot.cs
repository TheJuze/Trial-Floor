using UnityEngine;
using Game.Application.Ports;
using Game.Application.UseCases;
using Game.Content.Classes;
using Game.Content.SectBuildings;
using Game.Content.Trials;
using Game.Domain.Common;
using Game.Infrastructure.Config;
using Game.Infrastructure.Multiplayer;
using Game.Infrastructure.Persistence;
using Game.Infrastructure.Time;
using Game.Infrastructure.WorldBoss;

namespace Game.Presentation.Bootstrap
{
    /// <summary>
    /// Manual composition root - wires concrete Infrastructure adapters into Application use
    /// cases and hands them to whichever Presentation controller needs them. This is the ONE
    /// place allowed to know about every layer at once; everything below it depends only on
    /// interfaces/Domain types. Deliberately NOT a singleton "GameManager": it builds the
    /// dependency graph once in Awake() and passes references down explicitly, instead of
    /// scattered code reaching up through a static instance (see rule #1 in the design doc).
    /// </summary>
    public sealed class GameCompositionRoot : MonoBehaviour
    {
        [Header("Content (assign the project's ScriptableObject assets)")]
        [SerializeField] private CharacterClassDefinition[] characterClasses;
        [SerializeField] private TrialScrollDefinition[] trialScrolls;
        [SerializeField] private SectBuildingDefinition[] sectBuildings;

        [Header("Scenes/Controllers")]
        [SerializeField] private CharacterSelect.CharacterSelectController characterSelectController;

        public IClock Clock { get; private set; }
        public IConfigRepository ConfigRepository { get; private set; }
        public ISaveRepository SaveRepository { get; private set; }
        public IWorldBossService WorldBossService { get; private set; }
        public IPartySessionService PartySessionService { get; private set; }

        public StartRunUseCase StartRunUseCase { get; private set; }
        public ResolveDeathUseCase ResolveDeathUseCase { get; private set; }
        public ChooseTrialScrollUseCase ChooseTrialScrollUseCase { get; private set; }
        public UpgradeTalentUseCase UpgradeTalentUseCase { get; private set; }
        public UpgradeSectBuildingUseCase UpgradeSectBuildingUseCase { get; private set; }

        private void Awake()
        {
            Clock = new SystemClock();
            ConfigRepository = new UnityConfigRepository(characterClasses, trialScrolls, sectBuildings);
            SaveRepository = new JsonFileSaveRepository();
            WorldBossService = new LocalWorldBossService();
            PartySessionService = new LocalPartySessionService();

            StartRunUseCase = new StartRunUseCase(ConfigRepository, PartySessionService);
            ResolveDeathUseCase = new ResolveDeathUseCase();
            ChooseTrialScrollUseCase = new ChooseTrialScrollUseCase(ConfigRepository);
            UpgradeTalentUseCase = new UpgradeTalentUseCase();
            UpgradeSectBuildingUseCase = new UpgradeSectBuildingUseCase();

            if (characterSelectController != null)
                characterSelectController.Construct(this);
        }
    }
}
