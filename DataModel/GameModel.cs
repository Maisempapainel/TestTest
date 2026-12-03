using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Audio.Music;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Map;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Player.Component;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppMonomiPark.SlimeRancher.World.Teleportation;
using Il2CppMonomiPark.UnitPropertySystem;
using Il2CppMonomiPark.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D18 RID: 3352
	public class GameModel : MonoBehaviour
	{
		// Token: 0x06011442 RID: 70722 RVA: 0x0045C9B8 File Offset: 0x0045ABB8
		// Note: this type is marked as 'beforefieldinit'.
		static GameModel()
		{
			Il2CppClassPointerStore<GameModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "GameModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModel>.NativeClassPtr);
			GameModel.NativeFieldInfoPtr__actorIdProvider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "_actorIdProvider");
			GameModel.NativeFieldInfoPtr_MAX_DIST_CLOSE_MATCH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "MAX_DIST_CLOSE_MATCH");
			GameModel.NativeFieldInfoPtr_MAX_DIST_CLOSE_MATCH_SQR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "MAX_DIST_CLOSE_MATCH_SQR");
			GameModel.NativeFieldInfoPtr_expectingPush = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "expectingPush");
			GameModel.NativeFieldInfoPtr_currGameMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "currGameMode");
			GameModel.NativeFieldInfoPtr_scarecrowIdentifiableType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "scarecrowIdentifiableType");
			GameModel.NativeFieldInfoPtr_portableScarecrowIdentifiableType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "portableScarecrowIdentifiableType");
			GameModel.NativeFieldInfoPtr_slimeDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "slimeDefinitions");
			GameModel.NativeFieldInfoPtr_resourceNodeDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "resourceNodeDefinitions");
			GameModel.NativeFieldInfoPtr_identifiables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "identifiables");
			GameModel.NativeFieldInfoPtr_identifiablesByIdent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "identifiablesByIdent");
			GameModel.NativeFieldInfoPtr_gordos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "gordos");
			GameModel.NativeFieldInfoPtr_landPlots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "landPlots");
			GameModel.NativeFieldInfoPtr_doors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "doors");
			GameModel.NativeFieldInfoPtr_pods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "pods");
			GameModel.NativeFieldInfoPtr_slots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "slots");
			GameModel.NativeFieldInfoPtr_depositors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "depositors");
			GameModel.NativeFieldInfoPtr_initialObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "initialObjects");
			GameModel.NativeFieldInfoPtr_switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "switches");
			GameModel.NativeFieldInfoPtr_sanctuaryRooms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "sanctuaryRooms");
			GameModel.NativeFieldInfoPtr_resourceSpawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "resourceSpawners");
			GameModel.NativeFieldInfoPtr_animalSpawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "animalSpawners");
			GameModel.NativeFieldInfoPtr_spawnerTriggers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "spawnerTriggers");
			GameModel.NativeFieldInfoPtr_resourceNodeSpawnerModels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "resourceNodeSpawnerModels");
			GameModel.NativeFieldInfoPtr_teleporters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "teleporters");
			GameModel.NativeFieldInfoPtr_teleporterNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "teleporterNodes");
			GameModel.NativeFieldInfoPtr_researchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "researchDrones");
			GameModel.NativeFieldInfoPtr__stabilizingFieldSpawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "_stabilizingFieldSpawners");
			GameModel.NativeFieldInfoPtr__prismaBarriers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "_prismaBarriers");
			GameModel.NativeFieldInfoPtr__caretakerSpawnerModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "_caretakerSpawnerModel");
			GameModel.NativeFieldInfoPtr__sprinkleCanisterModels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "_sprinkleCanisterModels");
			GameModel.NativeFieldInfoPtr_player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "player");
			GameModel.NativeFieldInfoPtr_ranch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "ranch");
			GameModel.NativeFieldInfoPtr_pedia = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "pedia");
			GameModel.NativeFieldInfoPtr_secretStyleDiscoveries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "secretStyleDiscoveries");
			GameModel.NativeFieldInfoPtr_world = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "world");
			GameModel.NativeFieldInfoPtr_gadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "gadgets");
			GameModel.NativeFieldInfoPtr_decorizer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "decorizer");
			GameModel.NativeFieldInfoPtr_appearances = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "appearances");
			GameModel.NativeFieldInfoPtr_gameSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "gameSettings");
			GameModel.NativeFieldInfoPtr_shinyChance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "shinyChance");
			GameModel.NativeFieldInfoPtr_participants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "participants");
			GameModel.NativeFieldInfoPtr_eventRecordModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "eventRecordModel");
			GameModel.NativeFieldInfoPtr_weatherModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "weatherModel");
			GameModel.NativeFieldInfoPtr_prismaDisruptionModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "prismaDisruptionModel");
			GameModel.NativeFieldInfoPtr_droneModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "droneModel");
			GameModel.NativeFieldInfoPtr_metaGameDirectorModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "metaGameDirectorModel");
			GameModel.NativeFieldInfoPtr__radiantSlimesModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "_radiantSlimesModel");
			GameModel.NativeFieldInfoPtr__decoSpawnerModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "_decoSpawnerModel");
			GameModel.NativeFieldInfoPtr_animalGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "animalGroup");
			GameModel.NativeFieldInfoPtr_foodGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "foodGroup");
			GameModel.NativeFieldInfoPtr_plortGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "plortGroup");
			GameModel.NativeFieldInfoPtr_craftGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "craftGroup");
			GameModel.NativeFieldInfoPtr_giantEggGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "giantEggGroup");
			GameModel.NativeFieldInfoPtr_echoGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "echoGroup");
			GameModel.NativeFieldInfoPtr_statueGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "statueGroup");
			GameModel.NativeFieldInfoPtr_phaseLemonIdent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "phaseLemonIdent");
			GameModel.NativeFieldInfoPtr_playerIdent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "playerIdent");
			GameModel.NativeFieldInfoPtr_ignoreOnLoad = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "ignoreOnLoad");
			GameModel.NativeFieldInfoPtr_tarrTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "tarrTypeGroup");
			GameModel.NativeFieldInfoPtr_decorizerGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "decorizerGroup");
			GameModel.NativeFieldInfoPtr_vineBulbGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "vineBulbGroup");
			GameModel.NativeFieldInfoPtr_upgradeDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "upgradeDefinitions");
			GameModel.NativeFieldInfoPtr_upgradeComponents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "upgradeComponents");
			GameModel.NativeFieldInfoPtr_playerHealthProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "playerHealthProperty");
			GameModel.NativeFieldInfoPtr_playerEnergyCapacityProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "playerEnergyCapacityProperty");
			GameModel.NativeFieldInfoPtr_mapDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "mapDirector");
			GameModel.NativeFieldInfoPtr_worldSwitchDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "worldSwitchDefinitions");
			GameModel.NativeFieldInfoPtr_resourceDefinitionSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "resourceDefinitionSet");
			GameModel.NativeFieldInfoPtr_playerEnergyResource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "playerEnergyResource");
			GameModel.NativeFieldInfoPtr_optionsItemDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "optionsItemDefinitions");
			GameModel.NativeFieldInfoPtr_isInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "isInitialized");
			GameModel.NativeFieldInfoPtr_SANCTUARY_ROOM_PARTICIPANTS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "SANCTUARY_ROOM_PARTICIPANTS");
			GameModel.NativeMethodInfoPtr_Initialize_Public_Void_SceneGroup_MusicController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697180);
			GameModel.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697181);
			GameModel.NativeMethodInfoPtr_get_PlayerModel_Public_get_PlayerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697182);
			GameModel.NativeMethodInfoPtr_GetRanchModel_Public_RanchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697183);
			GameModel.NativeMethodInfoPtr_GetPediaModel_Public_PediaModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697184);
			GameModel.NativeMethodInfoPtr_GetSecretStyleDiscoveriesModel_Public_SecretStyleDiscoveriesModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697185);
			GameModel.NativeMethodInfoPtr_get_GadgetsModel_Public_get_GadgetsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697186);
			GameModel.NativeMethodInfoPtr_GetWorldModel_Public_WorldModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697187);
			GameModel.NativeMethodInfoPtr_GetDecorizerModel_Public_DecorizerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697188);
			GameModel.NativeMethodInfoPtr_GetAppearancesModel_Public_AppearancesModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697189);
			GameModel.NativeMethodInfoPtr_GetEventRecordModel_Public_EventRecordModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697190);
			GameModel.NativeMethodInfoPtr_GetGameSettingsModel_Public_GameSettingsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697191);
			GameModel.NativeMethodInfoPtr_GetWeatherModel_Public_WeatherModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697192);
			GameModel.NativeMethodInfoPtr_GetPrismaDisruptionModel_Public_PrismaDisruptionModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697193);
			GameModel.NativeMethodInfoPtr_GetDroneModel_Public_DroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697194);
			GameModel.NativeMethodInfoPtr_GetMetaGameDirectorModel_Public_MetaGameDirectorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697195);
			GameModel.NativeMethodInfoPtr_GetCaretakerSpawnerModel_Public_CaretakerSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697196);
			GameModel.NativeMethodInfoPtr_GetRadiantSlimesModel_Public_RadiantSlimesModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697197);
			GameModel.NativeMethodInfoPtr_GetDecoSpawnerModel_Public_DecoSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697198);
			GameModel.NativeMethodInfoPtr_SetGameSettingsModelForNewGame_Public_Void_GameSettingsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697199);
			GameModel.NativeMethodInfoPtr_RegisterIdentifiableModel_Public_Void_ActorId_IdentifiableModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697200);
			GameModel.NativeMethodInfoPtr_GetIdentifiableModel_Public_IdentifiableModel_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697201);
			GameModel.NativeMethodInfoPtr_IsRegisteredIdentifiableModel_Public_Boolean_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697202);
			GameModel.NativeMethodInfoPtr_TryGetIdentifiableModel_Public_Boolean_ActorId_byref_IdentifiableModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697203);
			GameModel.NativeMethodInfoPtr_TryGetIdentifiableModel_Public_Boolean_ActorId_byref_TModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697204);
			GameModel.NativeMethodInfoPtr_GetGordoModel_Public_GordoModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697205);
			GameModel.NativeMethodInfoPtr_AllGordos_Public_Dictionary_2_String_GordoModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697206);
			GameModel.NativeMethodInfoPtr_AllActors_Public_Dictionary_2_ActorId_ActorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697207);
			GameModel.NativeMethodInfoPtr_FillActorsList_Public_Void_List_1_ActorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697208);
			GameModel.NativeMethodInfoPtr_GetLandPlotModel_Public_LandPlotModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697209);
			GameModel.NativeMethodInfoPtr_AllLandPlots_Public_Dictionary_2_String_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697210);
			GameModel.NativeMethodInfoPtr_AllDoors_Public_Dictionary_2_String_AccessDoorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697211);
			GameModel.NativeMethodInfoPtr_AllPods_Public_Dictionary_2_String_TreasurePodModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697212);
			GameModel.NativeMethodInfoPtr_AllResearchDrones_Public_Dictionary_2_String_ResearchDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697213);
			GameModel.NativeMethodInfoPtr_AllSlots_Public_Dictionary_2_String_PuzzleSlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697214);
			GameModel.NativeMethodInfoPtr_AllDepositors_Public_Dictionary_2_String_PlortDepositorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697215);
			GameModel.NativeMethodInfoPtr_AllInitialObjects_Public_Dictionary_2_String_InitialDynamicObjectModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697216);
			GameModel.NativeMethodInfoPtr_AllSwitches_Public_Dictionary_2_String_WorldSwitchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697217);
			GameModel.NativeMethodInfoPtr_AllSanctuaryRooms_Public_Dictionary_2_String_SanctuaryRoomModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697218);
			GameModel.NativeMethodInfoPtr_AllSprinkleCanisters_Public_Dictionary_2_String_SprinkleCanisterModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697219);
			GameModel.NativeMethodInfoPtr_AllGadgets_Public_List_1_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697220);
			GameModel.NativeMethodInfoPtr_AllDroneStations_Public_IEnumerable_1_DroneStationGadgetModel_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697221);
			GameModel.NativeMethodInfoPtr_GetSwitchState_Public_State_WorldSwitchDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697222);
			GameModel.NativeMethodInfoPtr_GetSwitchState_Protected_State_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697223);
			GameModel.NativeMethodInfoPtr_AllSpawnerTriggers_Public_IReadOnlyList_1_SpawnerTriggerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697224);
			GameModel.NativeMethodInfoPtr_AllAnimalSpawners_Public_IReadOnlyList_1_DirectedAnimalSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697225);
			GameModel.NativeMethodInfoPtr_AllResourceSpawners_Public_IReadOnlyList_1_SpawnResourceModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697226);
			GameModel.NativeMethodInfoPtr_AllResourceNodes_Public_IEnumerable_1_ResourceNodeSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697227);
			GameModel.NativeMethodInfoPtr_AllStabilizingFieldSpawners_Public_Dictionary_2_String_StabilizingFieldSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697228);
			GameModel.NativeMethodInfoPtr_AllPrismaBarriers_Public_Dictionary_2_String_PrismaBarrierModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697229);
			GameModel.NativeMethodInfoPtr_InstantiateTestActor_Public_Void_ActorId_IdentifiableType_SceneGroup_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697230);
			GameModel.NativeMethodInfoPtr_InstantiateActorModel_Public_ActorModel_IdentifiableType_SceneGroup_Vector3_Quaternion_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697231);
			GameModel.NativeMethodInfoPtr_InstantiateActorWithoutNotify_Public_ActorModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697232);
			GameModel.NativeMethodInfoPtr_RegisterStartingActor_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697233);
			GameModel.NativeMethodInfoPtr_RegisterStartingActor_Public_Void_GameObject_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697234);
			GameModel.NativeMethodInfoPtr_RegisterStartingActor_Public_Void_GameObject_IdentifiableType_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697235);
			GameModel.NativeMethodInfoPtr_GetStartingActorSceneGroup_Private_SceneGroup_IdentifiableType_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697236);
			GameModel.NativeMethodInfoPtr_InstantiateActorModel_Private_ActorModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697237);
			GameModel.NativeMethodInfoPtr_RegisterActor_Private_ActorModel_ActorId_IdentifiableType_Vector3_Quaternion_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697238);
			GameModel.NativeMethodInfoPtr_DestroyIdentifiableModel_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697239);
			GameModel.NativeMethodInfoPtr_DestroyIdentifiableModel_Public_Void_IdentifiableModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697240);
			GameModel.NativeMethodInfoPtr_DestroyIdentifiableModel_Private_Void_ActorId_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697241);
			GameModel.NativeMethodInfoPtr_DestroyGadgetModel_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697242);
			GameModel.NativeMethodInfoPtr_DestroyGadgetModel_Public_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697243);
			GameModel.NativeMethodInfoPtr_DestroyGadgetModel_Private_Void_ActorId_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697244);
			GameModel.NativeMethodInfoPtr_CreateActorModel_Private_ActorModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697245);
			GameModel.NativeMethodInfoPtr_CreateSlimeActorModel_Private_ActorModel_ActorId_SlimeDefinition_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697246);
			GameModel.NativeMethodInfoPtr_InstantiateGadget_Public_Void_GadgetDefinition_SceneGroup_Vector3_Quaternion_Boolean_byref_GameObject_byref_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697247);
			GameModel.NativeMethodInfoPtr_InstantiateGadgetModel_Public_GadgetModel_GadgetDefinition_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697248);
			GameModel.NativeMethodInfoPtr_CreateGadgetModel_Public_GadgetModel_GadgetDefinition_ActorId_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697249);
			GameModel.NativeMethodInfoPtr_GetGadgetsOfType_Public_IEnumerable_1_GadgetModel_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697250);
			GameModel.NativeMethodInfoPtr_GetOrCreateStaticTeleporterModel_Public_TeleporterModel_TeleportSystemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697251);
			GameModel.NativeMethodInfoPtr_GetOrCreateGadgetTeleporterModel_Public_TeleporterModel_IdentifiableType_ActorId_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697252);
			GameModel.NativeMethodInfoPtr_DestroyGadgetTeleporterModel_Public_Void_GadgetDefinition_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697253);
			GameModel.NativeMethodInfoPtr_GetOrCreateTeleporterNodeModel_Public_TeleporterNodeModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697254);
			GameModel.NativeMethodInfoPtr_DeinitializeTeleportNetwork_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697255);
			GameModel.NativeMethodInfoPtr_Init_Public_Void_ActorIdProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697256);
			GameModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697257);
			GameModel.NativeMethodInfoPtr_InitializeGordoModel_Public_GordoModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697258);
			GameModel.NativeMethodInfoPtr_DestroyGordoModel_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697259);
			GameModel.NativeMethodInfoPtr_RegisterGordo_Public_GordoModel_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697260);
			GameModel.NativeMethodInfoPtr_RegisterGordo_Public_GordoModel_String_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697261);
			GameModel.NativeMethodInfoPtr_UnregisterGordo_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697262);
			GameModel.NativeMethodInfoPtr_InitializeLandPlotModel_Public_LandPlotModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697263);
			GameModel.NativeMethodInfoPtr_RegisterLandPlot_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697264);
			GameModel.NativeMethodInfoPtr_ReplaceLandPlot_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697265);
			GameModel.NativeMethodInfoPtr_UnregisterLandPlot_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697266);
			GameModel.NativeMethodInfoPtr_RegisterRanchCell_Public_Void_String_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697267);
			GameModel.NativeMethodInfoPtr_UnregisterRanchCell_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697268);
			GameModel.NativeMethodInfoPtr_InitializeDoorModel_Public_AccessDoorModel_String_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697269);
			GameModel.NativeMethodInfoPtr_RegisterDoor_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697270);
			GameModel.NativeMethodInfoPtr_UnregisterDoor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697271);
			GameModel.NativeMethodInfoPtr_InitializeTreasurePodModel_Public_TreasurePodModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697272);
			GameModel.NativeMethodInfoPtr_RegisterPod_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697273);
			GameModel.NativeMethodInfoPtr_UnregisterPod_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697274);
			GameModel.NativeMethodInfoPtr_InitializeResearchDrone_Public_ResearchDroneModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697275);
			GameModel.NativeMethodInfoPtr_RegisterResearchDroneParticipant_Public_Void_String_IParticipant_ResearchDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697276);
			GameModel.NativeMethodInfoPtr_UnregisterResearchDroneParticipant_Public_Void_String_IParticipant_ResearchDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697277);
			GameModel.NativeMethodInfoPtr_InitializePuzzleSlot_Public_PuzzleSlotModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697278);
			GameModel.NativeMethodInfoPtr_RegisterSlot_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697279);
			GameModel.NativeMethodInfoPtr_UnregisterSlot_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697280);
			GameModel.NativeMethodInfoPtr_InitializePlortDepositor_Public_PlortDepositorModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697281);
			GameModel.NativeMethodInfoPtr_RegisterDepositor_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697282);
			GameModel.NativeMethodInfoPtr_UnregisterDepositor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697283);
			GameModel.NativeMethodInfoPtr_InitializeInitialObject_Public_InitialDynamicObjectModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697284);
			GameModel.NativeMethodInfoPtr_RegisterInitialDynamicObject_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697285);
			GameModel.NativeMethodInfoPtr_UnregisterInitialDynamicObject_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697286);
			GameModel.NativeMethodInfoPtr_InitializeSwitchModel_Public_WorldSwitchModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697287);
			GameModel.NativeMethodInfoPtr_RegisterSwitch_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697288);
			GameModel.NativeMethodInfoPtr_UnregisterSwitch_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697289);
			GameModel.NativeMethodInfoPtr_InitializeSanctuaryRoomModel_Public_SanctuaryRoomModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697290);
			GameModel.NativeMethodInfoPtr_RegisterSanctuaryRoom_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697291);
			GameModel.NativeMethodInfoPtr_InitializeResourceNodeSpawnerModel_Public_ResourceNodeSpawnerModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697292);
			GameModel.NativeMethodInfoPtr_RegisterResourceNodeSpawner_Public_Void_ResourceNodeSpawner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697293);
			GameModel.NativeMethodInfoPtr_CompareXThreshold_Private_Static_Int32_Vector3_TModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697294);
			GameModel.NativeMethodInfoPtr_CompareX_Private_Static_Int32_Vector3_TModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697295);
			GameModel.NativeMethodInfoPtr_FindInsertionIndex_Private_Static_Int32_Vector3_IReadOnlyList_1_TModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697296);
			GameModel.NativeMethodInfoPtr_AddOrReplaceModel_Public_Static_Int32_List_1_TModel_TModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697297);
			GameModel.NativeMethodInfoPtr_IndexOfModelFromPosition_Public_Static_Int32_Vector3_IReadOnlyList_1_TModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697298);
			GameModel.NativeMethodInfoPtr_InitializeSpawnResourceModel_Public_SpawnResourceModel_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697299);
			GameModel.NativeMethodInfoPtr_DestroySpawnResourceModel_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697300);
			GameModel.NativeMethodInfoPtr_RegisterResourceSpawner_Public_Void_Vector3_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697301);
			GameModel.NativeMethodInfoPtr_UnregisterResourceSpawner_Public_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697302);
			GameModel.NativeMethodInfoPtr_InitializeAnimalSpawnerModel_Public_DirectedAnimalSpawnerModel_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697303);
			GameModel.NativeMethodInfoPtr_RegisterAnimalSpawner_Public_Void_Vector3_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697304);
			GameModel.NativeMethodInfoPtr_InitializeSpawnerTriggerModel_Public_SpawnerTriggerModel_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697305);
			GameModel.NativeMethodInfoPtr_RegisterSpawnerTrigger_Public_Void_Vector3_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697306);
			GameModel.NativeMethodInfoPtr_RegisterPlayerParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697307);
			GameModel.NativeMethodInfoPtr_UnregisterPlayerParticipant_Public_Boolean_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697308);
			GameModel.NativeMethodInfoPtr_SetDrainModelParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697309);
			GameModel.NativeMethodInfoPtr_RegisterPlayerUpgradeParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697310);
			GameModel.NativeMethodInfoPtr_RegisterRanch_Public_Void_IParticipant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697311);
			GameModel.NativeMethodInfoPtr_RegisterPedia_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697312);
			GameModel.NativeMethodInfoPtr_RegisterAppearances_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697313);
			GameModel.NativeMethodInfoPtr_RegisterSecretStyleDiscoveries_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697314);
			GameModel.NativeMethodInfoPtr_RegisterGadgets_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697315);
			GameModel.NativeMethodInfoPtr_RegisterWeather_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697316);
			GameModel.NativeMethodInfoPtr_RegisterPrismaDisruptionParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697317);
			GameModel.NativeMethodInfoPtr_RegisterCaretakerSpawnerModelParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697318);
			GameModel.NativeMethodInfoPtr_RegisterRadiantSlimesModelParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697319);
			GameModel.NativeMethodInfoPtr_RegisterDecoSpawnerModelParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697320);
			GameModel.NativeMethodInfoPtr_RegisterDecorizer_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697321);
			GameModel.NativeMethodInfoPtr_RegisterWorldParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697322);
			GameModel.NativeMethodInfoPtr_RegisterEventRecordParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697323);
			GameModel.NativeMethodInfoPtr_RegisterMetaGameDirector_Public_Void_MetaGameDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697324);
			GameModel.NativeMethodInfoPtr_InitializeStabilizingFieldModel_Public_StabilizingFieldSpawnerModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697325);
			GameModel.NativeMethodInfoPtr_RegisterStabilizingField_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697326);
			GameModel.NativeMethodInfoPtr_InitializePrismaBarrierModel_Public_PrismaBarrierModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697327);
			GameModel.NativeMethodInfoPtr_RegisterPrismaBarrier_Public_Void_String_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697328);
			GameModel.NativeMethodInfoPtr_RegisterDrone_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697329);
			GameModel.NativeMethodInfoPtr_InstantiateRanchDroneModel_Public_RanchDroneModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697330);
			GameModel.NativeMethodInfoPtr_InstantiateExplorerDroneModel_Public_ExplorerDroneModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697331);
			GameModel.NativeMethodInfoPtr_InstantiateComponentAcqDroneModel_Public_ComponentAcqDroneModel_String_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697332);
			GameModel.NativeMethodInfoPtr_InitializeSprinkleCanisterModel_Public_SprinkleCanisterModel_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697333);
			GameModel.NativeMethodInfoPtr_RegisterSprinkleCanister_Public_Void_String_GameObject_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697334);
			GameModel.NativeMethodInfoPtr_ResetPlayerForGameMode_Public_Void_GameModeSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697335);
			GameModel.NativeMethodInfoPtr_IsGameOver_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697336);
			GameModel.NativeMethodInfoPtr_DebugSetWorldSwitchState_Public_Void_WorldSwitchDefinition_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697337);
			GameModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel>.NativeClassPtr, 100697338);
		}

		// Token: 0x06011443 RID: 70723 RVA: 0x0045DC08 File Offset: 0x0045BE08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345847, RefRangeEnd = 345848, XrefRangeStart = 345793, XrefRangeEnd = 345847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(SceneGroup sceneGroupToInitialize, MusicController musicController)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroupToInitialize);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(musicController);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_Initialize_Public_Void_SceneGroup_MusicController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011444 RID: 70724 RVA: 0x0045DC5C File Offset: 0x0045BE5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345848, XrefRangeEnd = 345853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170059B6 RID: 22966
		// (get) Token: 0x06011445 RID: 70725 RVA: 0x0045DC90 File Offset: 0x0045BE90
		public unsafe PlayerModel PlayerModel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_get_PlayerModel_Public_get_PlayerModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlayerModel>(intPtr3) : null;
			}
		}

		// Token: 0x06011446 RID: 70726 RVA: 0x0045DCD0 File Offset: 0x0045BED0
		[CallerCount(0)]
		public unsafe RanchModel GetRanchModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetRanchModel_Public_RanchModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchModel>(intPtr3) : null;
		}

		// Token: 0x06011447 RID: 70727 RVA: 0x0045DD10 File Offset: 0x0045BF10
		[CallerCount(0)]
		public unsafe PediaModel GetPediaModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetPediaModel_Public_PediaModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PediaModel>(intPtr3) : null;
		}

		// Token: 0x06011448 RID: 70728 RVA: 0x0045DD50 File Offset: 0x0045BF50
		[CallerCount(0)]
		public unsafe SecretStyleDiscoveriesModel GetSecretStyleDiscoveriesModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetSecretStyleDiscoveriesModel_Public_SecretStyleDiscoveriesModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesModel>(intPtr3) : null;
		}

		// Token: 0x170059B7 RID: 22967
		// (get) Token: 0x06011449 RID: 70729 RVA: 0x0045DD90 File Offset: 0x0045BF90
		public unsafe GadgetsModel GadgetsModel
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_get_GadgetsModel_Public_get_GadgetsModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetsModel>(intPtr3) : null;
			}
		}

		// Token: 0x0601144A RID: 70730 RVA: 0x0045DDD0 File Offset: 0x0045BFD0
		[CallerCount(0)]
		public unsafe WorldModel GetWorldModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetWorldModel_Public_WorldModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldModel>(intPtr3) : null;
		}

		// Token: 0x0601144B RID: 70731 RVA: 0x0045DE10 File Offset: 0x0045C010
		[CallerCount(0)]
		public unsafe DecorizerModel GetDecorizerModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetDecorizerModel_Public_DecorizerModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecorizerModel>(intPtr3) : null;
		}

		// Token: 0x0601144C RID: 70732 RVA: 0x0045DE50 File Offset: 0x0045C050
		[CallerCount(0)]
		public unsafe AppearancesModel GetAppearancesModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetAppearancesModel_Public_AppearancesModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppearancesModel>(intPtr3) : null;
		}

		// Token: 0x0601144D RID: 70733 RVA: 0x0045DE90 File Offset: 0x0045C090
		[CallerCount(0)]
		public unsafe EventRecordModel GetEventRecordModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetEventRecordModel_Public_EventRecordModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventRecordModel>(intPtr3) : null;
		}

		// Token: 0x0601144E RID: 70734 RVA: 0x0045DED0 File Offset: 0x0045C0D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 59738, RefRangeEnd = 59739, XrefRangeStart = 59738, XrefRangeEnd = 59739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameSettingsModel GetGameSettingsModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetGameSettingsModel_Public_GameSettingsModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameSettingsModel>(intPtr3) : null;
		}

		// Token: 0x0601144F RID: 70735 RVA: 0x0045DF10 File Offset: 0x0045C110
		[CallerCount(0)]
		public unsafe WeatherModel GetWeatherModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetWeatherModel_Public_WeatherModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherModel>(intPtr3) : null;
		}

		// Token: 0x06011450 RID: 70736 RVA: 0x0045DF50 File Offset: 0x0045C150
		[CallerCount(0)]
		public unsafe PrismaDisruptionModel GetPrismaDisruptionModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetPrismaDisruptionModel_Public_PrismaDisruptionModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionModel>(intPtr3) : null;
		}

		// Token: 0x06011451 RID: 70737 RVA: 0x0045DF90 File Offset: 0x0045C190
		[CallerCount(0)]
		public unsafe DroneModel GetDroneModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetDroneModel_Public_DroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneModel>(intPtr3) : null;
		}

		// Token: 0x06011452 RID: 70738 RVA: 0x0045DFD0 File Offset: 0x0045C1D0
		[CallerCount(0)]
		public unsafe MetaGameDirectorModel GetMetaGameDirectorModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetMetaGameDirectorModel_Public_MetaGameDirectorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MetaGameDirectorModel>(intPtr3) : null;
		}

		// Token: 0x06011453 RID: 70739 RVA: 0x0045E010 File Offset: 0x0045C210
		[CallerCount(0)]
		public unsafe CaretakerSpawnerModel GetCaretakerSpawnerModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetCaretakerSpawnerModel_Public_CaretakerSpawnerModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CaretakerSpawnerModel>(intPtr3) : null;
		}

		// Token: 0x06011454 RID: 70740 RVA: 0x0045E050 File Offset: 0x0045C250
		[CallerCount(0)]
		public unsafe RadiantSlimesModel GetRadiantSlimesModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetRadiantSlimesModel_Public_RadiantSlimesModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadiantSlimesModel>(intPtr3) : null;
		}

		// Token: 0x06011455 RID: 70741 RVA: 0x0045E090 File Offset: 0x0045C290
		[CallerCount(0)]
		public unsafe DecoSpawnerModel GetDecoSpawnerModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetDecoSpawnerModel_Public_DecoSpawnerModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecoSpawnerModel>(intPtr3) : null;
		}

		// Token: 0x06011456 RID: 70742 RVA: 0x0045E0D0 File Offset: 0x0045C2D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameSettingsModelForNewGame(GameSettingsModel settingsModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(settingsModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_SetGameSettingsModelForNewGame_Public_Void_GameSettingsModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011457 RID: 70743 RVA: 0x0045E114 File Offset: 0x0045C314
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 345874, RefRangeEnd = 345882, XrefRangeStart = 345853, XrefRangeEnd = 345874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterIdentifiableModel(ActorId actorId, IdentifiableModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterIdentifiableModel_Public_Void_ActorId_IdentifiableModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011458 RID: 70744 RVA: 0x0045E164 File Offset: 0x0045C364
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 345886, RefRangeEnd = 345890, XrefRangeStart = 345882, XrefRangeEnd = 345886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableModel GetIdentifiableModel(ActorId actorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetIdentifiableModel_Public_IdentifiableModel_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableModel>(intPtr3) : null;
		}

		// Token: 0x06011459 RID: 70745 RVA: 0x0045E1B0 File Offset: 0x0045C3B0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 345894, RefRangeEnd = 345899, XrefRangeStart = 345890, XrefRangeEnd = 345894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsRegisteredIdentifiableModel(ActorId actorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_IsRegisteredIdentifiableModel_Public_Boolean_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601145A RID: 70746 RVA: 0x0045E1FC File Offset: 0x0045C3FC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 345903, RefRangeEnd = 345908, XrefRangeStart = 345899, XrefRangeEnd = 345903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetIdentifiableModel(ActorId actorId, out IdentifiableModel identModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_TryGetIdentifiableModel_Public_Boolean_ActorId_byref_IdentifiableModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			identModel = ((intPtr4 == 0) ? null : new IdentifiableModel(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0601145B RID: 70747 RVA: 0x0045E268 File Offset: 0x0045C468
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 345912, RefRangeEnd = 345915, XrefRangeStart = 345908, XrefRangeEnd = 345912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetIdentifiableModel<TModel>(ActorId actorId, out TModel typedModel) where TModel : IdentifiableModel
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(TModel).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref typedModel;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(GameModel.MethodInfoStoreGeneric_TryGetIdentifiableModel_Public_Boolean_ActorId_byref_TModel_0<TModel>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(TModel).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				typedModel = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<TModel>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0601145C RID: 70748 RVA: 0x0045E300 File Offset: 0x0045C500
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 345918, RefRangeEnd = 345920, XrefRangeStart = 345915, XrefRangeEnd = 345918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GordoModel GetGordoModel(string gordoId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gordoId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetGordoModel_Public_GordoModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoModel>(intPtr3) : null;
		}

		// Token: 0x0601145D RID: 70749 RVA: 0x0045E350 File Offset: 0x0045C550
		[CallerCount(17)]
		[CachedScanResults(RefRangeStart = 46212, RefRangeEnd = 46229, XrefRangeStart = 46212, XrefRangeEnd = 46229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<string, GordoModel> AllGordos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllGordos_Public_Dictionary_2_String_GordoModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoModel>>(intPtr3) : null;
		}

		// Token: 0x0601145E RID: 70750 RVA: 0x0045E390 File Offset: 0x0045C590
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 345969, RefRangeEnd = 345971, XrefRangeStart = 345920, XrefRangeEnd = 345969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<ActorId, ActorModel> AllActors()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllActors_Public_Dictionary_2_ActorId_ActorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<ActorId, ActorModel>>(intPtr3) : null;
		}

		// Token: 0x0601145F RID: 70751 RVA: 0x0045E3D0 File Offset: 0x0045C5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345971, XrefRangeEnd = 345993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FillActorsList(List<ActorModel> actorModels)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorModels);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_FillActorsList_Public_Void_List_1_ActorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011460 RID: 70752 RVA: 0x0045E414 File Offset: 0x0045C614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345993, XrefRangeEnd = 345996, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LandPlotModel GetLandPlotModel(string plotId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(plotId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetLandPlotModel_Public_LandPlotModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LandPlotModel>(intPtr3) : null;
		}

		// Token: 0x06011461 RID: 70753 RVA: 0x0045E464 File Offset: 0x0045C664
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 46230, RefRangeEnd = 46231, XrefRangeStart = 46230, XrefRangeEnd = 46231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<string, LandPlotModel> AllLandPlots()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllLandPlots_Public_Dictionary_2_String_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, LandPlotModel>>(intPtr3) : null;
		}

		// Token: 0x06011462 RID: 70754 RVA: 0x0045E4A4 File Offset: 0x0045C6A4
		[CallerCount(0)]
		public unsafe Dictionary<string, AccessDoorModel> AllDoors()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllDoors_Public_Dictionary_2_String_AccessDoorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, AccessDoorModel>>(intPtr3) : null;
		}

		// Token: 0x06011463 RID: 70755 RVA: 0x0045E4E4 File Offset: 0x0045C6E4
		[CallerCount(0)]
		public unsafe Dictionary<string, TreasurePodModel> AllPods()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllPods_Public_Dictionary_2_String_TreasurePodModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodModel>>(intPtr3) : null;
		}

		// Token: 0x06011464 RID: 70756 RVA: 0x0045E524 File Offset: 0x0045C724
		[CallerCount(0)]
		public unsafe Dictionary<string, ResearchDroneModel> AllResearchDrones()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllResearchDrones_Public_Dictionary_2_String_ResearchDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneModel>>(intPtr3) : null;
		}

		// Token: 0x06011465 RID: 70757 RVA: 0x0045E564 File Offset: 0x0045C764
		[CallerCount(0)]
		public unsafe Dictionary<string, PuzzleSlotModel> AllSlots()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllSlots_Public_Dictionary_2_String_PuzzleSlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PuzzleSlotModel>>(intPtr3) : null;
		}

		// Token: 0x06011466 RID: 70758 RVA: 0x0045E5A4 File Offset: 0x0045C7A4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 49279, RefRangeEnd = 49286, XrefRangeStart = 49279, XrefRangeEnd = 49286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<string, PlortDepositorModel> AllDepositors()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllDepositors_Public_Dictionary_2_String_PlortDepositorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PlortDepositorModel>>(intPtr3) : null;
		}

		// Token: 0x06011467 RID: 70759 RVA: 0x0045E5E4 File Offset: 0x0045C7E4
		[CallerCount(0)]
		public unsafe Dictionary<string, InitialDynamicObjectModel> AllInitialObjects()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllInitialObjects_Public_Dictionary_2_String_InitialDynamicObjectModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, InitialDynamicObjectModel>>(intPtr3) : null;
		}

		// Token: 0x06011468 RID: 70760 RVA: 0x0045E624 File Offset: 0x0045C824
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 59708, RefRangeEnd = 59709, XrefRangeStart = 59708, XrefRangeEnd = 59709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<string, WorldSwitchModel> AllSwitches()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllSwitches_Public_Dictionary_2_String_WorldSwitchModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, WorldSwitchModel>>(intPtr3) : null;
		}

		// Token: 0x06011469 RID: 70761 RVA: 0x0045E664 File Offset: 0x0045C864
		[CallerCount(0)]
		public unsafe Dictionary<string, SanctuaryRoomModel> AllSanctuaryRooms()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllSanctuaryRooms_Public_Dictionary_2_String_SanctuaryRoomModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SanctuaryRoomModel>>(intPtr3) : null;
		}

		// Token: 0x0601146A RID: 70762 RVA: 0x0045E6A4 File Offset: 0x0045C8A4
		[CallerCount(0)]
		public unsafe Dictionary<string, SprinkleCanisterModel> AllSprinkleCanisters()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllSprinkleCanisters_Public_Dictionary_2_String_SprinkleCanisterModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SprinkleCanisterModel>>(intPtr3) : null;
		}

		// Token: 0x0601146B RID: 70763 RVA: 0x0045E6E4 File Offset: 0x0045C8E4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 346037, RefRangeEnd = 346045, XrefRangeStart = 345996, XrefRangeEnd = 346037, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<GadgetModel> AllGadgets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllGadgets_Public_List_1_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<GadgetModel>>(intPtr3) : null;
		}

		// Token: 0x0601146C RID: 70764 RVA: 0x0045E724 File Offset: 0x0045C924
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 346059, RefRangeEnd = 346064, XrefRangeStart = 346045, XrefRangeEnd = 346059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<DroneStationGadgetModel> AllDroneStations(IdentifiableType stationType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllDroneStations_Public_IEnumerable_1_DroneStationGadgetModel_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DroneStationGadgetModel>>(intPtr3) : null;
		}

		// Token: 0x0601146D RID: 70765 RVA: 0x0045E774 File Offset: 0x0045C974
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346069, RefRangeEnd = 346070, XrefRangeStart = 346064, XrefRangeEnd = 346069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SwitchHandler.State GetSwitchState(WorldSwitchDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetSwitchState_Public_State_WorldSwitchDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601146E RID: 70766 RVA: 0x0045E7C4 File Offset: 0x0045C9C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 346070, XrefRangeEnd = 346075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SwitchHandler.State GetSwitchState(string switchId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(switchId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetSwitchState_Protected_State_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601146F RID: 70767 RVA: 0x0045E814 File Offset: 0x0045CA14
		[CallerCount(0)]
		public unsafe IReadOnlyList<SpawnerTriggerModel> AllSpawnerTriggers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllSpawnerTriggers_Public_IReadOnlyList_1_SpawnerTriggerModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<SpawnerTriggerModel>>(intPtr3) : null;
		}

		// Token: 0x06011470 RID: 70768 RVA: 0x0045E854 File Offset: 0x0045CA54
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 59711, RefRangeEnd = 59714, XrefRangeStart = 59711, XrefRangeEnd = 59714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IReadOnlyList<DirectedAnimalSpawnerModel> AllAnimalSpawners()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllAnimalSpawners_Public_IReadOnlyList_1_DirectedAnimalSpawnerModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DirectedAnimalSpawnerModel>>(intPtr3) : null;
		}

		// Token: 0x06011471 RID: 70769 RVA: 0x0045E894 File Offset: 0x0045CA94
		[CallerCount(0)]
		public unsafe IReadOnlyList<SpawnResourceModel> AllResourceSpawners()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllResourceSpawners_Public_IReadOnlyList_1_SpawnResourceModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<SpawnResourceModel>>(intPtr3) : null;
		}

		// Token: 0x06011472 RID: 70770 RVA: 0x0045E8D4 File Offset: 0x0045CAD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346079, RefRangeEnd = 346080, XrefRangeStart = 346075, XrefRangeEnd = 346079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<ResourceNodeSpawnerModel> AllResourceNodes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllResourceNodes_Public_IEnumerable_1_ResourceNodeSpawnerModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ResourceNodeSpawnerModel>>(intPtr3) : null;
		}

		// Token: 0x06011473 RID: 70771 RVA: 0x0045E914 File Offset: 0x0045CB14
		[CallerCount(0)]
		public unsafe Dictionary<string, StabilizingFieldSpawnerModel> AllStabilizingFieldSpawners()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllStabilizingFieldSpawners_Public_Dictionary_2_String_StabilizingFieldSpawnerModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StabilizingFieldSpawnerModel>>(intPtr3) : null;
		}

		// Token: 0x06011474 RID: 70772 RVA: 0x0045E954 File Offset: 0x0045CB54
		[CallerCount(0)]
		public unsafe Dictionary<string, PrismaBarrierModel> AllPrismaBarriers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_AllPrismaBarriers_Public_Dictionary_2_String_PrismaBarrierModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PrismaBarrierModel>>(intPtr3) : null;
		}

		// Token: 0x06011475 RID: 70773 RVA: 0x0045E994 File Offset: 0x0045CB94
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InstantiateTestActor(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, GameObject testObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(testObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InstantiateTestActor_Public_Void_ActorId_IdentifiableType_SceneGroup_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011476 RID: 70774 RVA: 0x0045EA0C File Offset: 0x0045CC0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346082, RefRangeEnd = 346083, XrefRangeStart = 346080, XrefRangeEnd = 346082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorModel InstantiateActorModel(IdentifiableType ident, SceneGroup sceneGroup, Vector3 pos, Quaternion rot, bool nonActorOk = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nonActorOk;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InstantiateActorModel_Public_ActorModel_IdentifiableType_SceneGroup_Vector3_Quaternion_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorModel>(intPtr3) : null;
		}

		// Token: 0x06011477 RID: 70775 RVA: 0x0045EA98 File Offset: 0x0045CC98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346084, RefRangeEnd = 346085, XrefRangeStart = 346083, XrefRangeEnd = 346084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorModel InstantiateActorWithoutNotify(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 pos, Quaternion rot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InstantiateActorWithoutNotify_Public_ActorModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorModel>(intPtr3) : null;
		}

		// Token: 0x06011478 RID: 70776 RVA: 0x0045EB24 File Offset: 0x0045CD24
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 346105, RefRangeEnd = 346107, XrefRangeStart = 346085, XrefRangeEnd = 346105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterStartingActor(GameObject actorObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterStartingActor_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011479 RID: 70777 RVA: 0x0045EB68 File Offset: 0x0045CD68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346109, RefRangeEnd = 346110, XrefRangeStart = 346107, XrefRangeEnd = 346109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterStartingActor(GameObject actorObj, SceneGroup sceneGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorObj);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterStartingActor_Public_Void_GameObject_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601147A RID: 70778 RVA: 0x0045EBBC File Offset: 0x0045CDBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 346118, RefRangeEnd = 346120, XrefRangeStart = 346110, XrefRangeEnd = 346118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterStartingActor(GameObject actorObj, IdentifiableType identType, SceneGroup sceneGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorObj);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterStartingActor_Public_Void_GameObject_IdentifiableType_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601147B RID: 70779 RVA: 0x0045EC24 File Offset: 0x0045CE24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 346120, XrefRangeEnd = 346132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneGroup GetStartingActorSceneGroup(IdentifiableType identType, GameObject actorObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actorObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetStartingActorSceneGroup_Private_SceneGroup_IdentifiableType_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr3) : null;
		}

		// Token: 0x0601147C RID: 70780 RVA: 0x0045EC88 File Offset: 0x0045CE88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346084, RefRangeEnd = 346085, XrefRangeStart = 346084, XrefRangeEnd = 346085, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorModel InstantiateActorModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 pos, Quaternion rot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InstantiateActorModel_Private_ActorModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorModel>(intPtr3) : null;
		}

		// Token: 0x0601147D RID: 70781 RVA: 0x0045ED14 File Offset: 0x0045CF14
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 346157, RefRangeEnd = 346161, XrefRangeStart = 346132, XrefRangeEnd = 346157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorModel RegisterActor(ActorId actorId, IdentifiableType ident, Vector3 position, Quaternion rotation, SceneGroup sceneGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterActor_Private_ActorModel_ActorId_IdentifiableType_Vector3_Quaternion_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorModel>(intPtr3) : null;
		}

		// Token: 0x0601147E RID: 70782 RVA: 0x0045EDA4 File Offset: 0x0045CFA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346167, RefRangeEnd = 346168, XrefRangeStart = 346161, XrefRangeEnd = 346167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyIdentifiableModel(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DestroyIdentifiableModel_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601147F RID: 70783 RVA: 0x0045EDE8 File Offset: 0x0045CFE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346170, RefRangeEnd = 346171, XrefRangeStart = 346168, XrefRangeEnd = 346170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyIdentifiableModel(IdentifiableModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DestroyIdentifiableModel_Public_Void_IdentifiableModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011480 RID: 70784 RVA: 0x0045EE2C File Offset: 0x0045D02C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 346194, RefRangeEnd = 346197, XrefRangeStart = 346171, XrefRangeEnd = 346194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyIdentifiableModel(ActorId actorId, IdentifiableType ident)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DestroyIdentifiableModel_Private_Void_ActorId_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011481 RID: 70785 RVA: 0x0045EE7C File Offset: 0x0045D07C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 346205, RefRangeEnd = 346207, XrefRangeStart = 346197, XrefRangeEnd = 346205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyGadgetModel(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DestroyGadgetModel_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011482 RID: 70786 RVA: 0x0045EEC0 File Offset: 0x0045D0C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 346212, RefRangeEnd = 346214, XrefRangeStart = 346207, XrefRangeEnd = 346212, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyGadgetModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DestroyGadgetModel_Public_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011483 RID: 70787 RVA: 0x0045EF04 File Offset: 0x0045D104
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 346222, RefRangeEnd = 346225, XrefRangeStart = 346214, XrefRangeEnd = 346222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyGadgetModel(ActorId actorId, GadgetDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DestroyGadgetModel_Private_Void_ActorId_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011484 RID: 70788 RVA: 0x0045EF54 File Offset: 0x0045D154
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346242, RefRangeEnd = 346243, XrefRangeStart = 346225, XrefRangeEnd = 346242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorModel CreateActorModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, Quaternion rotation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_CreateActorModel_Private_ActorModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorModel>(intPtr3) : null;
		}

		// Token: 0x06011485 RID: 70789 RVA: 0x0045EFE0 File Offset: 0x0045D1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 346243, XrefRangeEnd = 346247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorModel CreateSlimeActorModel(ActorId actorId, SlimeDefinition slimeDef, SceneGroup sceneGroup, Vector3 position, Quaternion rotation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(slimeDef);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_CreateSlimeActorModel_Private_ActorModel_ActorId_SlimeDefinition_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorModel>(intPtr3) : null;
		}

		// Token: 0x06011486 RID: 70790 RVA: 0x0045F06C File Offset: 0x0045D26C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 346263, RefRangeEnd = 346265, XrefRangeStart = 346247, XrefRangeEnd = 346263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InstantiateGadget(GadgetDefinition gadgetDefinition, SceneGroup sceneGroup, Vector3 position, Quaternion rotation, bool isPrePlaced, out GameObject gadgetGameObject, out GadgetModel gadgetModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InstantiateGadget_Public_Void_GadgetDefinition_SceneGroup_Vector3_Quaternion_Boolean_byref_GameObject_byref_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			gadgetGameObject = ((intPtr5 == 0) ? null : new GameObject(intPtr5));
			IntPtr intPtr6 = intPtr2;
			gadgetModel = ((intPtr6 == 0) ? null : new GadgetModel(intPtr6));
		}

		// Token: 0x06011487 RID: 70791 RVA: 0x0045F130 File Offset: 0x0045D330
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346267, RefRangeEnd = 346268, XrefRangeStart = 346265, XrefRangeEnd = 346267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetModel InstantiateGadgetModel(GadgetDefinition gadgetDefinition, SceneGroup sceneGroup, Vector3 pos, bool isPrePlaced)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InstantiateGadgetModel_Public_GadgetModel_GadgetDefinition_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetModel>(intPtr3) : null;
		}

		// Token: 0x06011488 RID: 70792 RVA: 0x0045F1B0 File Offset: 0x0045D3B0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 346369, RefRangeEnd = 346372, XrefRangeStart = 346268, XrefRangeEnd = 346369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetModel CreateGadgetModel(GadgetDefinition definition, ActorId actorId, SceneGroup sceneGroup, Vector3 position, bool isPrePlaced)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actorId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_CreateGadgetModel_Public_GadgetModel_GadgetDefinition_ActorId_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetModel>(intPtr3) : null;
		}

		// Token: 0x06011489 RID: 70793 RVA: 0x0045F23C File Offset: 0x0045D43C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 346388, RefRangeEnd = 346396, XrefRangeStart = 346372, XrefRangeEnd = 346388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<GadgetModel> GetGadgetsOfType(GadgetDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetGadgetsOfType_Public_IEnumerable_1_GadgetModel_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<GadgetModel>>(intPtr3) : null;
		}

		// Token: 0x0601148A RID: 70794 RVA: 0x0045F28C File Offset: 0x0045D48C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346405, RefRangeEnd = 346406, XrefRangeStart = 346396, XrefRangeEnd = 346405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleporterModel GetOrCreateStaticTeleporterModel(TeleportSystemDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetOrCreateStaticTeleporterModel_Public_TeleporterModel_TeleportSystemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterModel>(intPtr3) : null;
		}

		// Token: 0x0601148B RID: 70795 RVA: 0x0045F2DC File Offset: 0x0045D4DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 346406, XrefRangeEnd = 346416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleporterModel GetOrCreateGadgetTeleporterModel(IdentifiableType identType, ActorId actorId, SceneGroup sceneGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actorId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetOrCreateGadgetTeleporterModel_Public_TeleporterModel_IdentifiableType_ActorId_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterModel>(intPtr3) : null;
		}

		// Token: 0x0601148C RID: 70796 RVA: 0x0045F34C File Offset: 0x0045D54C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346421, RefRangeEnd = 346422, XrefRangeStart = 346416, XrefRangeEnd = 346421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyGadgetTeleporterModel(GadgetDefinition definition, ActorId actorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actorId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DestroyGadgetTeleporterModel_Public_Void_GadgetDefinition_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601148D RID: 70797 RVA: 0x0045F39C File Offset: 0x0045D59C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 346432, RefRangeEnd = 346435, XrefRangeStart = 346422, XrefRangeEnd = 346432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleporterNodeModel GetOrCreateTeleporterNodeModel(string nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(nodeId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_GetOrCreateTeleporterNodeModel_Public_TeleporterNodeModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterNodeModel>(intPtr3) : null;
		}

		// Token: 0x0601148E RID: 70798 RVA: 0x0045F3EC File Offset: 0x0045D5EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346437, RefRangeEnd = 346438, XrefRangeStart = 346435, XrefRangeEnd = 346437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeinitializeTeleportNetwork()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DeinitializeTeleportNetwork_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601148F RID: 70799 RVA: 0x0045F420 File Offset: 0x0045D620
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346457, RefRangeEnd = 346458, XrefRangeStart = 346438, XrefRangeEnd = 346457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(ActorIdProvider actorIdProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorIdProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_Init_Public_Void_ActorIdProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011490 RID: 70800 RVA: 0x0045F464 File Offset: 0x0045D664
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346476, RefRangeEnd = 346477, XrefRangeStart = 346458, XrefRangeEnd = 346476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011491 RID: 70801 RVA: 0x0045F498 File Offset: 0x0045D698
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 346491, RefRangeEnd = 346494, XrefRangeStart = 346477, XrefRangeEnd = 346491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GordoModel InitializeGordoModel(string gordoId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gordoId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeGordoModel_Public_GordoModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoModel>(intPtr3) : null;
		}

		// Token: 0x06011492 RID: 70802 RVA: 0x0045F4E8 File Offset: 0x0045D6E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 346494, XrefRangeEnd = 346501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyGordoModel(string gordoId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gordoId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DestroyGordoModel_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011493 RID: 70803 RVA: 0x0045F52C File Offset: 0x0045D72C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346536, RefRangeEnd = 346537, XrefRangeStart = 346501, XrefRangeEnd = 346536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GordoModel RegisterGordo(string gordoId, GameObject gordoObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gordoId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gordoObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterGordo_Public_GordoModel_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoModel>(intPtr3) : null;
		}

		// Token: 0x06011494 RID: 70804 RVA: 0x0045F590 File Offset: 0x0045D790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 346537, XrefRangeEnd = 346543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GordoModel RegisterGordo(string gordoId, IdentifiableType identifiableType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gordoId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identifiableType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterGordo_Public_GordoModel_String_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoModel>(intPtr3) : null;
		}

		// Token: 0x06011495 RID: 70805 RVA: 0x0045F5F4 File Offset: 0x0045D7F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346548, RefRangeEnd = 346549, XrefRangeStart = 346543, XrefRangeEnd = 346548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterGordo(string gordoId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(gordoId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterGordo_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011496 RID: 70806 RVA: 0x0045F638 File Offset: 0x0045D838
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 346583, RefRangeEnd = 346586, XrefRangeStart = 346549, XrefRangeEnd = 346583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LandPlotModel InitializeLandPlotModel(string plotId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(plotId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeLandPlotModel_Public_LandPlotModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LandPlotModel>(intPtr3) : null;
		}

		// Token: 0x06011497 RID: 70807 RVA: 0x0045F688 File Offset: 0x0045D888
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346594, RefRangeEnd = 346595, XrefRangeStart = 346586, XrefRangeEnd = 346594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterLandPlot(string plotId, GameObject plotLocObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(plotId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(plotLocObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterLandPlot_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011498 RID: 70808 RVA: 0x0045F6DC File Offset: 0x0045D8DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346615, RefRangeEnd = 346616, XrefRangeStart = 346595, XrefRangeEnd = 346615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReplaceLandPlot(string plotId, GameObject plotLocObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(plotId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(plotLocObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_ReplaceLandPlot_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011499 RID: 70809 RVA: 0x0045F730 File Offset: 0x0045D930
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346620, RefRangeEnd = 346621, XrefRangeStart = 346616, XrefRangeEnd = 346620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterLandPlot(string plotId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(plotId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterLandPlot_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601149A RID: 70810 RVA: 0x0045F774 File Offset: 0x0045D974
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346622, RefRangeEnd = 346623, XrefRangeStart = 346621, XrefRangeEnd = 346622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterRanchCell(string cellId, RanchCellModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(cellId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterRanchCell_Public_Void_String_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601149B RID: 70811 RVA: 0x0045F7C8 File Offset: 0x0045D9C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346625, RefRangeEnd = 346626, XrefRangeStart = 346623, XrefRangeEnd = 346625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterRanchCell(string cellId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(cellId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterRanchCell_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601149C RID: 70812 RVA: 0x0045F80C File Offset: 0x0045DA0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346633, RefRangeEnd = 346634, XrefRangeStart = 346626, XrefRangeEnd = 346633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AccessDoorModel InitializeDoorModel(string doorId, AccessDoor.State state)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(doorId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref state;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeDoorModel_Public_AccessDoorModel_String_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AccessDoorModel>(intPtr3) : null;
		}

		// Token: 0x0601149D RID: 70813 RVA: 0x0045F86C File Offset: 0x0045DA6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346648, RefRangeEnd = 346649, XrefRangeStart = 346634, XrefRangeEnd = 346648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterDoor(string doorId, GameObject doorObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(doorId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(doorObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterDoor_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601149E RID: 70814 RVA: 0x0045F8C0 File Offset: 0x0045DAC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346654, RefRangeEnd = 346655, XrefRangeStart = 346649, XrefRangeEnd = 346654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterDoor(string doorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(doorId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterDoor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601149F RID: 70815 RVA: 0x0045F904 File Offset: 0x0045DB04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346662, RefRangeEnd = 346663, XrefRangeStart = 346655, XrefRangeEnd = 346662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TreasurePodModel InitializeTreasurePodModel(string podId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(podId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeTreasurePodModel_Public_TreasurePodModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodModel>(intPtr3) : null;
		}

		// Token: 0x060114A0 RID: 70816 RVA: 0x0045F954 File Offset: 0x0045DB54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 346677, RefRangeEnd = 346679, XrefRangeStart = 346663, XrefRangeEnd = 346677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterPod(string podId, GameObject podObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(podId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(podObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterPod_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114A1 RID: 70817 RVA: 0x0045F9A8 File Offset: 0x0045DBA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 346684, RefRangeEnd = 346686, XrefRangeStart = 346679, XrefRangeEnd = 346684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterPod(string podId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(podId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterPod_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114A2 RID: 70818 RVA: 0x0045F9EC File Offset: 0x0045DBEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346694, RefRangeEnd = 346695, XrefRangeStart = 346686, XrefRangeEnd = 346694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResearchDroneModel InitializeResearchDrone(string researchDroneId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(researchDroneId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeResearchDrone_Public_ResearchDroneModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneModel>(intPtr3) : null;
		}

		// Token: 0x060114A3 RID: 70819 RVA: 0x0045FA3C File Offset: 0x0045DC3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346713, RefRangeEnd = 346714, XrefRangeStart = 346695, XrefRangeEnd = 346713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterResearchDroneParticipant(string researchDroneId, BaseDataModel<ResearchDroneModel>.IParticipant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(researchDroneId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterResearchDroneParticipant_Public_Void_String_IParticipant_ResearchDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114A4 RID: 70820 RVA: 0x0045FA90 File Offset: 0x0045DC90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 346714, XrefRangeEnd = 346725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterResearchDroneParticipant(string researchDroneId, BaseDataModel<ResearchDroneModel>.IParticipant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(researchDroneId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterResearchDroneParticipant_Public_Void_String_IParticipant_ResearchDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114A5 RID: 70821 RVA: 0x0045FAE4 File Offset: 0x0045DCE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346732, RefRangeEnd = 346733, XrefRangeStart = 346725, XrefRangeEnd = 346732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PuzzleSlotModel InitializePuzzleSlot(string slotId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(slotId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializePuzzleSlot_Public_PuzzleSlotModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PuzzleSlotModel>(intPtr3) : null;
		}

		// Token: 0x060114A6 RID: 70822 RVA: 0x0045FB34 File Offset: 0x0045DD34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346747, RefRangeEnd = 346748, XrefRangeStart = 346733, XrefRangeEnd = 346747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterSlot(string slotId, GameObject slotObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(slotId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(slotObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterSlot_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114A7 RID: 70823 RVA: 0x0045FB88 File Offset: 0x0045DD88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346753, RefRangeEnd = 346754, XrefRangeStart = 346748, XrefRangeEnd = 346753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterSlot(string slotId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(slotId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterSlot_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114A8 RID: 70824 RVA: 0x0045FBCC File Offset: 0x0045DDCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346761, RefRangeEnd = 346762, XrefRangeStart = 346754, XrefRangeEnd = 346761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortDepositorModel InitializePlortDepositor(string depositorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(depositorId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializePlortDepositor_Public_PlortDepositorModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlortDepositorModel>(intPtr3) : null;
		}

		// Token: 0x060114A9 RID: 70825 RVA: 0x0045FC1C File Offset: 0x0045DE1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346776, RefRangeEnd = 346777, XrefRangeStart = 346762, XrefRangeEnd = 346776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterDepositor(string depositorId, GameObject slotObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(depositorId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(slotObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterDepositor_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114AA RID: 70826 RVA: 0x0045FC70 File Offset: 0x0045DE70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346782, RefRangeEnd = 346783, XrefRangeStart = 346777, XrefRangeEnd = 346782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterDepositor(string depositorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(depositorId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterDepositor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114AB RID: 70827 RVA: 0x0045FCB4 File Offset: 0x0045DEB4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346790, RefRangeEnd = 346791, XrefRangeStart = 346783, XrefRangeEnd = 346790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InitialDynamicObjectModel InitializeInitialObject(string initialObjectId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(initialObjectId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeInitialObject_Public_InitialDynamicObjectModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<InitialDynamicObjectModel>(intPtr3) : null;
		}

		// Token: 0x060114AC RID: 70828 RVA: 0x0045FD04 File Offset: 0x0045DF04
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 346825, RefRangeEnd = 346828, XrefRangeStart = 346791, XrefRangeEnd = 346825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterInitialDynamicObject(string initialObjectId, GameObject initialObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(initialObjectId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(initialObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterInitialDynamicObject_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114AD RID: 70829 RVA: 0x0045FD58 File Offset: 0x0045DF58
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 346835, RefRangeEnd = 346838, XrefRangeStart = 346828, XrefRangeEnd = 346835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterInitialDynamicObject(string initialObjectId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(initialObjectId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterInitialDynamicObject_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114AE RID: 70830 RVA: 0x0045FD9C File Offset: 0x0045DF9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 346845, RefRangeEnd = 346847, XrefRangeStart = 346838, XrefRangeEnd = 346845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldSwitchModel InitializeSwitchModel(string switchId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(switchId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeSwitchModel_Public_WorldSwitchModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldSwitchModel>(intPtr3) : null;
		}

		// Token: 0x060114AF RID: 70831 RVA: 0x0045FDEC File Offset: 0x0045DFEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 346861, RefRangeEnd = 346863, XrefRangeStart = 346847, XrefRangeEnd = 346861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterSwitch(string switchId, GameObject switchObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(switchId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(switchObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterSwitch_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114B0 RID: 70832 RVA: 0x0045FE40 File Offset: 0x0045E040
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 346878, RefRangeEnd = 346880, XrefRangeStart = 346863, XrefRangeEnd = 346878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterSwitch(string switchId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(switchId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterSwitch_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114B1 RID: 70833 RVA: 0x0045FE84 File Offset: 0x0045E084
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346887, RefRangeEnd = 346888, XrefRangeStart = 346880, XrefRangeEnd = 346887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SanctuaryRoomModel InitializeSanctuaryRoomModel(string sanctuaryRoomId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(sanctuaryRoomId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeSanctuaryRoomModel_Public_SanctuaryRoomModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomModel>(intPtr3) : null;
		}

		// Token: 0x060114B2 RID: 70834 RVA: 0x0045FED4 File Offset: 0x0045E0D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346950, RefRangeEnd = 346951, XrefRangeStart = 346888, XrefRangeEnd = 346950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterSanctuaryRoom(string roomId, GameObject roomGameObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(roomId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(roomGameObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterSanctuaryRoom_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114B3 RID: 70835 RVA: 0x0045FF28 File Offset: 0x0045E128
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346958, RefRangeEnd = 346959, XrefRangeStart = 346951, XrefRangeEnd = 346958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNodeSpawnerModel InitializeResourceNodeSpawnerModel(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeResourceNodeSpawnerModel_Public_ResourceNodeSpawnerModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeSpawnerModel>(intPtr3) : null;
		}

		// Token: 0x060114B4 RID: 70836 RVA: 0x0045FF78 File Offset: 0x0045E178
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346976, RefRangeEnd = 346977, XrefRangeStart = 346959, XrefRangeEnd = 346976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterResourceNodeSpawner(ResourceNodeSpawner resourceNodeSpawner)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(resourceNodeSpawner);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterResourceNodeSpawner_Public_Void_ResourceNodeSpawner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114B5 RID: 70837 RVA: 0x0045FFBC File Offset: 0x0045E1BC
		[CallerCount(0)]
		public unsafe static int CompareXThreshold<TModel>(Vector3 a, TModel b) where TModel : PositionalModel
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref a;
			IntPtr* ptr2 = ptr + checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr);
			TModel ptr4;
			if (!typeof(TModel).IsValueType)
			{
				TModel tmodel = b;
				if (!(tmodel is string))
				{
					ref TModel ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tmodel as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tmodel as string);
				}
			}
			else
			{
				ptr4 = ref b;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.MethodInfoStoreGeneric_CompareXThreshold_Private_Static_Int32_Vector3_TModel_0<TModel>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060114B6 RID: 70838 RVA: 0x00460058 File Offset: 0x0045E258
		[CallerCount(0)]
		public unsafe static int CompareX<TModel>(Vector3 a, TModel b) where TModel : PositionalModel
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref a;
			IntPtr* ptr2 = ptr + checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr);
			TModel ptr4;
			if (!typeof(TModel).IsValueType)
			{
				TModel tmodel = b;
				if (!(tmodel is string))
				{
					ref TModel ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tmodel as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tmodel as string);
				}
			}
			else
			{
				ptr4 = ref b;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.MethodInfoStoreGeneric_CompareX_Private_Static_Int32_Vector3_TModel_0<TModel>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060114B7 RID: 70839 RVA: 0x004600F4 File Offset: 0x0045E2F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 346991, RefRangeEnd = 346992, XrefRangeStart = 346977, XrefRangeEnd = 346991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FindInsertionIndex<TModel>(Vector3 pos, IReadOnlyList<TModel> models) where TModel : PositionalModel
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(models);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.MethodInfoStoreGeneric_FindInsertionIndex_Private_Static_Int32_Vector3_IReadOnlyList_1_TModel_0<TModel>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060114B8 RID: 70840 RVA: 0x00460144 File Offset: 0x0045E344
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 347013, RefRangeEnd = 347019, XrefRangeStart = 346992, XrefRangeEnd = 347013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int AddOrReplaceModel<TModel>(List<TModel> models, TModel value) where TModel : PositionalModel
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(models);
			IntPtr* ptr2 = ptr + checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr);
			TModel ptr4;
			if (!typeof(TModel).IsValueType)
			{
				TModel tmodel = value;
				if (!(tmodel is string))
				{
					ref TModel ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tmodel as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tmodel as string);
				}
			}
			else
			{
				ptr4 = ref value;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.MethodInfoStoreGeneric_AddOrReplaceModel_Public_Static_Int32_List_1_TModel_TModel_0<TModel>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060114B9 RID: 70841 RVA: 0x004601E4 File Offset: 0x0045E3E4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 347035, RefRangeEnd = 347041, XrefRangeStart = 347019, XrefRangeEnd = 347035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int IndexOfModelFromPosition<TModel>(Vector3 pos, IReadOnlyList<TModel> models) where TModel : PositionalModel
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(models);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.MethodInfoStoreGeneric_IndexOfModelFromPosition_Public_Static_Int32_Vector3_IReadOnlyList_1_TModel_0<TModel>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060114BA RID: 70842 RVA: 0x00460234 File Offset: 0x0045E434
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347051, RefRangeEnd = 347052, XrefRangeStart = 347041, XrefRangeEnd = 347051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpawnResourceModel InitializeSpawnResourceModel(Vector3 pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeSpawnResourceModel_Public_SpawnResourceModel_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpawnResourceModel>(intPtr3) : null;
		}

		// Token: 0x060114BB RID: 70843 RVA: 0x00460280 File Offset: 0x0045E480
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347067, RefRangeEnd = 347068, XrefRangeStart = 347052, XrefRangeEnd = 347067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroySpawnResourceModel(Vector3 pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DestroySpawnResourceModel_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114BC RID: 70844 RVA: 0x004602C0 File Offset: 0x0045E4C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347091, RefRangeEnd = 347092, XrefRangeStart = 347068, XrefRangeEnd = 347091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterResourceSpawner(Vector3 pos, SpawnResourceModel.Participant part)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(part);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterResourceSpawner_Public_Void_Vector3_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114BD RID: 70845 RVA: 0x00460310 File Offset: 0x0045E510
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 347102, RefRangeEnd = 347104, XrefRangeStart = 347092, XrefRangeEnd = 347102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterResourceSpawner(Vector3 pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterResourceSpawner_Public_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114BE RID: 70846 RVA: 0x00460350 File Offset: 0x0045E550
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347114, RefRangeEnd = 347115, XrefRangeStart = 347104, XrefRangeEnd = 347114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DirectedAnimalSpawnerModel InitializeAnimalSpawnerModel(Vector3 pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeAnimalSpawnerModel_Public_DirectedAnimalSpawnerModel_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DirectedAnimalSpawnerModel>(intPtr3) : null;
		}

		// Token: 0x060114BF RID: 70847 RVA: 0x0046039C File Offset: 0x0045E59C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347142, RefRangeEnd = 347143, XrefRangeStart = 347115, XrefRangeEnd = 347142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterAnimalSpawner(Vector3 pos, DirectedAnimalSpawnerModel.Participant part)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(part);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterAnimalSpawner_Public_Void_Vector3_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114C0 RID: 70848 RVA: 0x004603EC File Offset: 0x0045E5EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347153, RefRangeEnd = 347154, XrefRangeStart = 347143, XrefRangeEnd = 347153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SpawnerTriggerModel InitializeSpawnerTriggerModel(Vector3 pos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeSpawnerTriggerModel_Public_SpawnerTriggerModel_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SpawnerTriggerModel>(intPtr3) : null;
		}

		// Token: 0x060114C1 RID: 70849 RVA: 0x00460438 File Offset: 0x0045E638
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347177, RefRangeEnd = 347178, XrefRangeStart = 347154, XrefRangeEnd = 347177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterSpawnerTrigger(Vector3 pos, SpawnerTriggerModel.Participant part)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(part);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterSpawnerTrigger_Public_Void_Vector3_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114C2 RID: 70850 RVA: 0x00460488 File Offset: 0x0045E688
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 347188, RefRangeEnd = 347198, XrefRangeStart = 347178, XrefRangeEnd = 347188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterPlayerParticipant(PlayerModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterPlayerParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114C3 RID: 70851 RVA: 0x004604CC File Offset: 0x0045E6CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347202, RefRangeEnd = 347203, XrefRangeStart = 347198, XrefRangeEnd = 347202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool UnregisterPlayerParticipant(PlayerModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_UnregisterPlayerParticipant_Public_Boolean_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060114C4 RID: 70852 RVA: 0x0046051C File Offset: 0x0045E71C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 347209, RefRangeEnd = 347211, XrefRangeStart = 347203, XrefRangeEnd = 347209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDrainModelParticipant(UnstableDrainModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_SetDrainModelParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114C5 RID: 70853 RVA: 0x00460560 File Offset: 0x0045E760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347211, XrefRangeEnd = 347214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterPlayerUpgradeParticipant(UpgradeModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterPlayerUpgradeParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114C6 RID: 70854 RVA: 0x004605A4 File Offset: 0x0045E7A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347217, RefRangeEnd = 347218, XrefRangeStart = 347214, XrefRangeEnd = 347217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterRanch(RanchModel.IParticipant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterRanch_Public_Void_IParticipant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114C7 RID: 70855 RVA: 0x004605E8 File Offset: 0x0045E7E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347225, RefRangeEnd = 347226, XrefRangeStart = 347218, XrefRangeEnd = 347225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterPedia(PediaModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterPedia_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114C8 RID: 70856 RVA: 0x0046062C File Offset: 0x0045E82C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347229, RefRangeEnd = 347230, XrefRangeStart = 347226, XrefRangeEnd = 347229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterAppearances(AppearancesModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterAppearances_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114C9 RID: 70857 RVA: 0x00460670 File Offset: 0x0045E870
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347233, RefRangeEnd = 347234, XrefRangeStart = 347230, XrefRangeEnd = 347233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterSecretStyleDiscoveries(SecretStyleDiscoveriesModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterSecretStyleDiscoveries_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114CA RID: 70858 RVA: 0x004606B4 File Offset: 0x0045E8B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347241, RefRangeEnd = 347242, XrefRangeStart = 347234, XrefRangeEnd = 347241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterGadgets(GadgetsModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterGadgets_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114CB RID: 70859 RVA: 0x004606F8 File Offset: 0x0045E8F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347245, RefRangeEnd = 347246, XrefRangeStart = 347242, XrefRangeEnd = 347245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterWeather(WeatherModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterWeather_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114CC RID: 70860 RVA: 0x0046073C File Offset: 0x0045E93C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 347249, RefRangeEnd = 347251, XrefRangeStart = 347246, XrefRangeEnd = 347249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterPrismaDisruptionParticipant(PrismaDisruptionModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterPrismaDisruptionParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114CD RID: 70861 RVA: 0x00460780 File Offset: 0x0045E980
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347258, RefRangeEnd = 347259, XrefRangeStart = 347251, XrefRangeEnd = 347258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterCaretakerSpawnerModelParticipant(CaretakerSpawnerModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterCaretakerSpawnerModelParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114CE RID: 70862 RVA: 0x004607C4 File Offset: 0x0045E9C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347262, RefRangeEnd = 347263, XrefRangeStart = 347259, XrefRangeEnd = 347262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterRadiantSlimesModelParticipant(RadiantSlimesModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterRadiantSlimesModelParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114CF RID: 70863 RVA: 0x00460808 File Offset: 0x0045EA08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347270, RefRangeEnd = 347271, XrefRangeStart = 347263, XrefRangeEnd = 347270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterDecoSpawnerModelParticipant(DecoSpawnerModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterDecoSpawnerModelParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114D0 RID: 70864 RVA: 0x0046084C File Offset: 0x0045EA4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347271, XrefRangeEnd = 347294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterDecorizer(DecorizerModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterDecorizer_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114D1 RID: 70865 RVA: 0x00460890 File Offset: 0x0045EA90
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 347300, RefRangeEnd = 347305, XrefRangeStart = 347294, XrefRangeEnd = 347300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterWorldParticipant(WorldModel.Participant part)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(part);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterWorldParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114D2 RID: 70866 RVA: 0x004608D4 File Offset: 0x0045EAD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347307, RefRangeEnd = 347308, XrefRangeStart = 347305, XrefRangeEnd = 347307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterEventRecordParticipant(EventRecordModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterEventRecordParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114D3 RID: 70867 RVA: 0x00460918 File Offset: 0x0045EB18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347314, RefRangeEnd = 347315, XrefRangeStart = 347308, XrefRangeEnd = 347314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterMetaGameDirector(MetaGameDirector metaGameDirector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(metaGameDirector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterMetaGameDirector_Public_Void_MetaGameDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114D4 RID: 70868 RVA: 0x0046095C File Offset: 0x0045EB5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347322, RefRangeEnd = 347323, XrefRangeStart = 347315, XrefRangeEnd = 347322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StabilizingFieldSpawnerModel InitializeStabilizingFieldModel(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeStabilizingFieldModel_Public_StabilizingFieldSpawnerModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StabilizingFieldSpawnerModel>(intPtr3) : null;
		}

		// Token: 0x060114D5 RID: 70869 RVA: 0x004609AC File Offset: 0x0045EBAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347337, RefRangeEnd = 347338, XrefRangeStart = 347323, XrefRangeEnd = 347337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterStabilizingField(string id, GameObject obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterStabilizingField_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114D6 RID: 70870 RVA: 0x00460A00 File Offset: 0x0045EC00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347345, RefRangeEnd = 347346, XrefRangeStart = 347338, XrefRangeEnd = 347345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrismaBarrierModel InitializePrismaBarrierModel(string id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializePrismaBarrierModel_Public_PrismaBarrierModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaBarrierModel>(intPtr3) : null;
		}

		// Token: 0x060114D7 RID: 70871 RVA: 0x00460A50 File Offset: 0x0045EC50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347360, RefRangeEnd = 347361, XrefRangeStart = 347346, XrefRangeEnd = 347360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterPrismaBarrier(string id, GameObject obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterPrismaBarrier_Public_Void_String_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114D8 RID: 70872 RVA: 0x00460AA4 File Offset: 0x0045ECA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347368, RefRangeEnd = 347369, XrefRangeStart = 347361, XrefRangeEnd = 347368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterDrone(DroneModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterDrone_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114D9 RID: 70873 RVA: 0x00460AE8 File Offset: 0x0045ECE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347375, RefRangeEnd = 347376, XrefRangeStart = 347369, XrefRangeEnd = 347375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneModel InstantiateRanchDroneModel(ActorId stationId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 pos, Quaternion rot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref stationId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InstantiateRanchDroneModel_Public_RanchDroneModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr3) : null;
		}

		// Token: 0x060114DA RID: 70874 RVA: 0x00460B74 File Offset: 0x0045ED74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347376, XrefRangeEnd = 347384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneModel InstantiateExplorerDroneModel(ActorId stationId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 pos, Quaternion rot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref stationId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InstantiateExplorerDroneModel_Public_ExplorerDroneModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDroneModel>(intPtr3) : null;
		}

		// Token: 0x060114DB RID: 70875 RVA: 0x00460C00 File Offset: 0x0045EE00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347393, RefRangeEnd = 347394, XrefRangeStart = 347384, XrefRangeEnd = 347393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComponentAcqDroneModel InstantiateComponentAcqDroneModel(string spawnerId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 pos, Quaternion rot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(spawnerId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InstantiateComponentAcqDroneModel_Public_ComponentAcqDroneModel_String_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComponentAcqDroneModel>(intPtr3) : null;
		}

		// Token: 0x060114DC RID: 70876 RVA: 0x00460C90 File Offset: 0x0045EE90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347401, RefRangeEnd = 347402, XrefRangeStart = 347394, XrefRangeEnd = 347401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SprinkleCanisterModel InitializeSprinkleCanisterModel(string id, double lastUpdatedTime = 0.0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastUpdatedTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_InitializeSprinkleCanisterModel_Public_SprinkleCanisterModel_String_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SprinkleCanisterModel>(intPtr3) : null;
		}

		// Token: 0x060114DD RID: 70877 RVA: 0x00460CF0 File Offset: 0x0045EEF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347416, RefRangeEnd = 347417, XrefRangeStart = 347402, XrefRangeEnd = 347416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterSprinkleCanister(string id, GameObject obj, double lastUpdatedTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastUpdatedTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_RegisterSprinkleCanister_Public_Void_String_GameObject_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114DE RID: 70878 RVA: 0x00460D54 File Offset: 0x0045EF54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347417, XrefRangeEnd = 347418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetPlayerForGameMode(GameModeSettings modeSettings)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(modeSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_ResetPlayerForGameMode_Public_Void_GameModeSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114DF RID: 70879 RVA: 0x00460D98 File Offset: 0x0045EF98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347420, RefRangeEnd = 347421, XrefRangeStart = 347418, XrefRangeEnd = 347420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsGameOver()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_IsGameOver_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060114E0 RID: 70880 RVA: 0x00460DD4 File Offset: 0x0045EFD4
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DebugSetWorldSwitchState(WorldSwitchDefinition switchDefinition, SwitchHandler.State newState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(switchDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newState;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr_DebugSetWorldSwitchState_Public_Void_WorldSwitchDefinition_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114E1 RID: 70881 RVA: 0x00460E24 File Offset: 0x0045F024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347421, XrefRangeEnd = 347707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060114E2 RID: 70882 RVA: 0x00094347 File Offset: 0x00092547
		public GameModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700596D RID: 22893
		// (get) Token: 0x060114E3 RID: 70883 RVA: 0x00460E60 File Offset: 0x0045F060
		// (set) Token: 0x060114E4 RID: 70884 RVA: 0x00094350 File Offset: 0x00092550
		public unsafe ActorIdProvider _actorIdProvider
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__actorIdProvider);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActorIdProvider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__actorIdProvider), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700596E RID: 22894
		// (get) Token: 0x060114E5 RID: 70885 RVA: 0x00460E90 File Offset: 0x0045F090
		// (set) Token: 0x060114E6 RID: 70886 RVA: 0x0009436F File Offset: 0x0009256F
		public unsafe static float MAX_DIST_CLOSE_MATCH
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(GameModel.NativeFieldInfoPtr_MAX_DIST_CLOSE_MATCH, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GameModel.NativeFieldInfoPtr_MAX_DIST_CLOSE_MATCH, (void*)(&value));
			}
		}

		// Token: 0x1700596F RID: 22895
		// (get) Token: 0x060114E7 RID: 70887 RVA: 0x00460EAC File Offset: 0x0045F0AC
		// (set) Token: 0x060114E8 RID: 70888 RVA: 0x0009437D File Offset: 0x0009257D
		public unsafe static float MAX_DIST_CLOSE_MATCH_SQR
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(GameModel.NativeFieldInfoPtr_MAX_DIST_CLOSE_MATCH_SQR, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GameModel.NativeFieldInfoPtr_MAX_DIST_CLOSE_MATCH_SQR, (void*)(&value));
			}
		}

		// Token: 0x17005970 RID: 22896
		// (get) Token: 0x060114E9 RID: 70889 RVA: 0x00460EC8 File Offset: 0x0045F0C8
		// (set) Token: 0x060114EA RID: 70890 RVA: 0x0009438B File Offset: 0x0009258B
		public unsafe bool expectingPush
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_expectingPush);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_expectingPush)) = value;
			}
		}

		// Token: 0x17005971 RID: 22897
		// (get) Token: 0x060114EB RID: 70891 RVA: 0x00460EF0 File Offset: 0x0045F0F0
		// (set) Token: 0x060114EC RID: 70892 RVA: 0x000943A6 File Offset: 0x000925A6
		public unsafe GameModeSettings currGameMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_currGameMode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameModeSettings>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_currGameMode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005972 RID: 22898
		// (get) Token: 0x060114ED RID: 70893 RVA: 0x00460F20 File Offset: 0x0045F120
		// (set) Token: 0x060114EE RID: 70894 RVA: 0x000943C5 File Offset: 0x000925C5
		public unsafe IdentifiableType scarecrowIdentifiableType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_scarecrowIdentifiableType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_scarecrowIdentifiableType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005973 RID: 22899
		// (get) Token: 0x060114EF RID: 70895 RVA: 0x00460F50 File Offset: 0x0045F150
		// (set) Token: 0x060114F0 RID: 70896 RVA: 0x000943E4 File Offset: 0x000925E4
		public unsafe IdentifiableType portableScarecrowIdentifiableType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_portableScarecrowIdentifiableType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_portableScarecrowIdentifiableType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005974 RID: 22900
		// (get) Token: 0x060114F1 RID: 70897 RVA: 0x00460F80 File Offset: 0x0045F180
		// (set) Token: 0x060114F2 RID: 70898 RVA: 0x00094403 File Offset: 0x00092603
		public unsafe SlimeDefinitions slimeDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_slimeDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeDefinitions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_slimeDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005975 RID: 22901
		// (get) Token: 0x060114F3 RID: 70899 RVA: 0x00460FB0 File Offset: 0x0045F1B0
		// (set) Token: 0x060114F4 RID: 70900 RVA: 0x00094422 File Offset: 0x00092622
		public unsafe ListAsset<ResourceNodeDefinition> resourceNodeDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_resourceNodeDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ListAsset<ResourceNodeDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_resourceNodeDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005976 RID: 22902
		// (get) Token: 0x060114F5 RID: 70901 RVA: 0x00460FE0 File Offset: 0x0045F1E0
		// (set) Token: 0x060114F6 RID: 70902 RVA: 0x00094441 File Offset: 0x00092641
		public unsafe Dictionary<ActorId, IdentifiableModel> identifiables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_identifiables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ActorId, IdentifiableModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_identifiables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005977 RID: 22903
		// (get) Token: 0x060114F7 RID: 70903 RVA: 0x00461010 File Offset: 0x0045F210
		// (set) Token: 0x060114F8 RID: 70904 RVA: 0x00094460 File Offset: 0x00092660
		public unsafe Dictionary<IdentifiableType, List<IdentifiableModel>> identifiablesByIdent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_identifiablesByIdent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, List<IdentifiableModel>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_identifiablesByIdent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005978 RID: 22904
		// (get) Token: 0x060114F9 RID: 70905 RVA: 0x00461040 File Offset: 0x0045F240
		// (set) Token: 0x060114FA RID: 70906 RVA: 0x0009447F File Offset: 0x0009267F
		public unsafe Dictionary<string, GordoModel> gordos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_gordos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_gordos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005979 RID: 22905
		// (get) Token: 0x060114FB RID: 70907 RVA: 0x00461070 File Offset: 0x0045F270
		// (set) Token: 0x060114FC RID: 70908 RVA: 0x0009449E File Offset: 0x0009269E
		public unsafe Dictionary<string, LandPlotModel> landPlots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_landPlots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, LandPlotModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_landPlots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700597A RID: 22906
		// (get) Token: 0x060114FD RID: 70909 RVA: 0x004610A0 File Offset: 0x0045F2A0
		// (set) Token: 0x060114FE RID: 70910 RVA: 0x000944BD File Offset: 0x000926BD
		public unsafe Dictionary<string, AccessDoorModel> doors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_doors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, AccessDoorModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_doors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700597B RID: 22907
		// (get) Token: 0x060114FF RID: 70911 RVA: 0x004610D0 File Offset: 0x0045F2D0
		// (set) Token: 0x06011500 RID: 70912 RVA: 0x000944DC File Offset: 0x000926DC
		public unsafe Dictionary<string, TreasurePodModel> pods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_pods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_pods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700597C RID: 22908
		// (get) Token: 0x06011501 RID: 70913 RVA: 0x00461100 File Offset: 0x0045F300
		// (set) Token: 0x06011502 RID: 70914 RVA: 0x000944FB File Offset: 0x000926FB
		public unsafe Dictionary<string, PuzzleSlotModel> slots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_slots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PuzzleSlotModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_slots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700597D RID: 22909
		// (get) Token: 0x06011503 RID: 70915 RVA: 0x00461130 File Offset: 0x0045F330
		// (set) Token: 0x06011504 RID: 70916 RVA: 0x0009451A File Offset: 0x0009271A
		public unsafe Dictionary<string, PlortDepositorModel> depositors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_depositors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PlortDepositorModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_depositors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700597E RID: 22910
		// (get) Token: 0x06011505 RID: 70917 RVA: 0x00461160 File Offset: 0x0045F360
		// (set) Token: 0x06011506 RID: 70918 RVA: 0x00094539 File Offset: 0x00092739
		public unsafe Dictionary<string, InitialDynamicObjectModel> initialObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_initialObjects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, InitialDynamicObjectModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_initialObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700597F RID: 22911
		// (get) Token: 0x06011507 RID: 70919 RVA: 0x00461190 File Offset: 0x0045F390
		// (set) Token: 0x06011508 RID: 70920 RVA: 0x00094558 File Offset: 0x00092758
		public unsafe Dictionary<string, WorldSwitchModel> switches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_switches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, WorldSwitchModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_switches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005980 RID: 22912
		// (get) Token: 0x06011509 RID: 70921 RVA: 0x004611C0 File Offset: 0x0045F3C0
		// (set) Token: 0x0601150A RID: 70922 RVA: 0x00094577 File Offset: 0x00092777
		public unsafe Dictionary<string, SanctuaryRoomModel> sanctuaryRooms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_sanctuaryRooms);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SanctuaryRoomModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_sanctuaryRooms), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005981 RID: 22913
		// (get) Token: 0x0601150B RID: 70923 RVA: 0x004611F0 File Offset: 0x0045F3F0
		// (set) Token: 0x0601150C RID: 70924 RVA: 0x00094596 File Offset: 0x00092796
		public unsafe List<SpawnResourceModel> resourceSpawners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_resourceSpawners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SpawnResourceModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_resourceSpawners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005982 RID: 22914
		// (get) Token: 0x0601150D RID: 70925 RVA: 0x00461220 File Offset: 0x0045F420
		// (set) Token: 0x0601150E RID: 70926 RVA: 0x000945B5 File Offset: 0x000927B5
		public unsafe List<DirectedAnimalSpawnerModel> animalSpawners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_animalSpawners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DirectedAnimalSpawnerModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_animalSpawners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005983 RID: 22915
		// (get) Token: 0x0601150F RID: 70927 RVA: 0x00461250 File Offset: 0x0045F450
		// (set) Token: 0x06011510 RID: 70928 RVA: 0x000945D4 File Offset: 0x000927D4
		public unsafe List<SpawnerTriggerModel> spawnerTriggers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_spawnerTriggers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SpawnerTriggerModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_spawnerTriggers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005984 RID: 22916
		// (get) Token: 0x06011511 RID: 70929 RVA: 0x00461280 File Offset: 0x0045F480
		// (set) Token: 0x06011512 RID: 70930 RVA: 0x000945F3 File Offset: 0x000927F3
		public unsafe Dictionary<string, ResourceNodeSpawnerModel> resourceNodeSpawnerModels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_resourceNodeSpawnerModels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceNodeSpawnerModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_resourceNodeSpawnerModels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005985 RID: 22917
		// (get) Token: 0x06011513 RID: 70931 RVA: 0x004612B0 File Offset: 0x0045F4B0
		// (set) Token: 0x06011514 RID: 70932 RVA: 0x00094612 File Offset: 0x00092812
		public unsafe Dictionary<string, TeleporterModel> teleporters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_teleporters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TeleporterModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_teleporters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005986 RID: 22918
		// (get) Token: 0x06011515 RID: 70933 RVA: 0x004612E0 File Offset: 0x0045F4E0
		// (set) Token: 0x06011516 RID: 70934 RVA: 0x00094631 File Offset: 0x00092831
		public unsafe Dictionary<string, TeleporterNodeModel> teleporterNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_teleporterNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TeleporterNodeModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_teleporterNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005987 RID: 22919
		// (get) Token: 0x06011517 RID: 70935 RVA: 0x00461310 File Offset: 0x0045F510
		// (set) Token: 0x06011518 RID: 70936 RVA: 0x00094650 File Offset: 0x00092850
		public unsafe Dictionary<string, ResearchDroneModel> researchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_researchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_researchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005988 RID: 22920
		// (get) Token: 0x06011519 RID: 70937 RVA: 0x00461340 File Offset: 0x0045F540
		// (set) Token: 0x0601151A RID: 70938 RVA: 0x0009466F File Offset: 0x0009286F
		public unsafe Dictionary<string, StabilizingFieldSpawnerModel> _stabilizingFieldSpawners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__stabilizingFieldSpawners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StabilizingFieldSpawnerModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__stabilizingFieldSpawners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005989 RID: 22921
		// (get) Token: 0x0601151B RID: 70939 RVA: 0x00461370 File Offset: 0x0045F570
		// (set) Token: 0x0601151C RID: 70940 RVA: 0x0009468E File Offset: 0x0009288E
		public unsafe Dictionary<string, PrismaBarrierModel> _prismaBarriers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__prismaBarriers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PrismaBarrierModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__prismaBarriers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700598A RID: 22922
		// (get) Token: 0x0601151D RID: 70941 RVA: 0x004613A0 File Offset: 0x0045F5A0
		// (set) Token: 0x0601151E RID: 70942 RVA: 0x000946AD File Offset: 0x000928AD
		public unsafe CaretakerSpawnerModel _caretakerSpawnerModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__caretakerSpawnerModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaretakerSpawnerModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__caretakerSpawnerModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700598B RID: 22923
		// (get) Token: 0x0601151F RID: 70943 RVA: 0x004613D0 File Offset: 0x0045F5D0
		// (set) Token: 0x06011520 RID: 70944 RVA: 0x000946CC File Offset: 0x000928CC
		public unsafe Dictionary<string, SprinkleCanisterModel> _sprinkleCanisterModels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__sprinkleCanisterModels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SprinkleCanisterModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__sprinkleCanisterModels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700598C RID: 22924
		// (get) Token: 0x06011521 RID: 70945 RVA: 0x00461400 File Offset: 0x0045F600
		// (set) Token: 0x06011522 RID: 70946 RVA: 0x000946EB File Offset: 0x000928EB
		public unsafe PlayerModel player
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_player);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_player), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700598D RID: 22925
		// (get) Token: 0x06011523 RID: 70947 RVA: 0x00461430 File Offset: 0x0045F630
		// (set) Token: 0x06011524 RID: 70948 RVA: 0x0009470A File Offset: 0x0009290A
		public unsafe RanchModel ranch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_ranch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_ranch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700598E RID: 22926
		// (get) Token: 0x06011525 RID: 70949 RVA: 0x00461460 File Offset: 0x0045F660
		// (set) Token: 0x06011526 RID: 70950 RVA: 0x00094729 File Offset: 0x00092929
		public unsafe PediaModel pedia
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_pedia);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_pedia), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700598F RID: 22927
		// (get) Token: 0x06011527 RID: 70951 RVA: 0x00461490 File Offset: 0x0045F690
		// (set) Token: 0x06011528 RID: 70952 RVA: 0x00094748 File Offset: 0x00092948
		public unsafe SecretStyleDiscoveriesModel secretStyleDiscoveries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_secretStyleDiscoveries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SecretStyleDiscoveriesModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_secretStyleDiscoveries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005990 RID: 22928
		// (get) Token: 0x06011529 RID: 70953 RVA: 0x004614C0 File Offset: 0x0045F6C0
		// (set) Token: 0x0601152A RID: 70954 RVA: 0x00094767 File Offset: 0x00092967
		public unsafe WorldModel world
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_world);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_world), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005991 RID: 22929
		// (get) Token: 0x0601152B RID: 70955 RVA: 0x004614F0 File Offset: 0x0045F6F0
		// (set) Token: 0x0601152C RID: 70956 RVA: 0x00094786 File Offset: 0x00092986
		public unsafe GadgetsModel gadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_gadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetsModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_gadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005992 RID: 22930
		// (get) Token: 0x0601152D RID: 70957 RVA: 0x00461520 File Offset: 0x0045F720
		// (set) Token: 0x0601152E RID: 70958 RVA: 0x000947A5 File Offset: 0x000929A5
		public unsafe DecorizerModel decorizer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_decorizer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_decorizer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005993 RID: 22931
		// (get) Token: 0x0601152F RID: 70959 RVA: 0x00461550 File Offset: 0x0045F750
		// (set) Token: 0x06011530 RID: 70960 RVA: 0x000947C4 File Offset: 0x000929C4
		public unsafe AppearancesModel appearances
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_appearances);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_appearances), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005994 RID: 22932
		// (get) Token: 0x06011531 RID: 70961 RVA: 0x00461580 File Offset: 0x0045F780
		// (set) Token: 0x06011532 RID: 70962 RVA: 0x000947E3 File Offset: 0x000929E3
		public unsafe GameSettingsModel gameSettings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_gameSettings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_gameSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005995 RID: 22933
		// (get) Token: 0x06011533 RID: 70963 RVA: 0x004615B0 File Offset: 0x0045F7B0
		// (set) Token: 0x06011534 RID: 70964 RVA: 0x00094802 File Offset: 0x00092A02
		public unsafe float shinyChance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_shinyChance);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_shinyChance)) = value;
			}
		}

		// Token: 0x17005996 RID: 22934
		// (get) Token: 0x06011535 RID: 70965 RVA: 0x004615D8 File Offset: 0x0045F7D8
		// (set) Token: 0x06011536 RID: 70966 RVA: 0x0009481D File Offset: 0x00092A1D
		public unsafe List<GameModel.Participant> participants
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_participants);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameModel.Participant>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_participants), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005997 RID: 22935
		// (get) Token: 0x06011537 RID: 70967 RVA: 0x00461608 File Offset: 0x0045F808
		// (set) Token: 0x06011538 RID: 70968 RVA: 0x0009483C File Offset: 0x00092A3C
		public unsafe EventRecordModel eventRecordModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_eventRecordModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventRecordModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_eventRecordModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005998 RID: 22936
		// (get) Token: 0x06011539 RID: 70969 RVA: 0x00461638 File Offset: 0x0045F838
		// (set) Token: 0x0601153A RID: 70970 RVA: 0x0009485B File Offset: 0x00092A5B
		public unsafe WeatherModel weatherModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_weatherModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_weatherModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005999 RID: 22937
		// (get) Token: 0x0601153B RID: 70971 RVA: 0x00461668 File Offset: 0x0045F868
		// (set) Token: 0x0601153C RID: 70972 RVA: 0x0009487A File Offset: 0x00092A7A
		public unsafe PrismaDisruptionModel prismaDisruptionModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_prismaDisruptionModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_prismaDisruptionModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700599A RID: 22938
		// (get) Token: 0x0601153D RID: 70973 RVA: 0x00461698 File Offset: 0x0045F898
		// (set) Token: 0x0601153E RID: 70974 RVA: 0x00094899 File Offset: 0x00092A99
		public unsafe DroneModel droneModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_droneModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_droneModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700599B RID: 22939
		// (get) Token: 0x0601153F RID: 70975 RVA: 0x004616C8 File Offset: 0x0045F8C8
		// (set) Token: 0x06011540 RID: 70976 RVA: 0x000948B8 File Offset: 0x00092AB8
		public unsafe MetaGameDirectorModel metaGameDirectorModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_metaGameDirectorModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetaGameDirectorModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_metaGameDirectorModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700599C RID: 22940
		// (get) Token: 0x06011541 RID: 70977 RVA: 0x004616F8 File Offset: 0x0045F8F8
		// (set) Token: 0x06011542 RID: 70978 RVA: 0x000948D7 File Offset: 0x00092AD7
		public unsafe RadiantSlimesModel _radiantSlimesModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__radiantSlimesModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RadiantSlimesModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__radiantSlimesModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700599D RID: 22941
		// (get) Token: 0x06011543 RID: 70979 RVA: 0x00461728 File Offset: 0x0045F928
		// (set) Token: 0x06011544 RID: 70980 RVA: 0x000948F6 File Offset: 0x00092AF6
		public unsafe DecoSpawnerModel _decoSpawnerModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__decoSpawnerModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoSpawnerModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr__decoSpawnerModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700599E RID: 22942
		// (get) Token: 0x06011545 RID: 70981 RVA: 0x00461758 File Offset: 0x0045F958
		// (set) Token: 0x06011546 RID: 70982 RVA: 0x00094915 File Offset: 0x00092B15
		public unsafe IdentifiableTypeGroup animalGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_animalGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_animalGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700599F RID: 22943
		// (get) Token: 0x06011547 RID: 70983 RVA: 0x00461788 File Offset: 0x0045F988
		// (set) Token: 0x06011548 RID: 70984 RVA: 0x00094934 File Offset: 0x00092B34
		public unsafe IdentifiableTypeGroup foodGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_foodGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_foodGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059A0 RID: 22944
		// (get) Token: 0x06011549 RID: 70985 RVA: 0x004617B8 File Offset: 0x0045F9B8
		// (set) Token: 0x0601154A RID: 70986 RVA: 0x00094953 File Offset: 0x00092B53
		public unsafe IdentifiableTypeGroup plortGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_plortGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_plortGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059A1 RID: 22945
		// (get) Token: 0x0601154B RID: 70987 RVA: 0x004617E8 File Offset: 0x0045F9E8
		// (set) Token: 0x0601154C RID: 70988 RVA: 0x00094972 File Offset: 0x00092B72
		public unsafe IdentifiableTypeGroup craftGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_craftGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_craftGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059A2 RID: 22946
		// (get) Token: 0x0601154D RID: 70989 RVA: 0x00461818 File Offset: 0x0045FA18
		// (set) Token: 0x0601154E RID: 70990 RVA: 0x00094991 File Offset: 0x00092B91
		public unsafe IdentifiableTypeGroup giantEggGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_giantEggGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_giantEggGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059A3 RID: 22947
		// (get) Token: 0x0601154F RID: 70991 RVA: 0x00461848 File Offset: 0x0045FA48
		// (set) Token: 0x06011550 RID: 70992 RVA: 0x000949B0 File Offset: 0x00092BB0
		public unsafe IdentifiableTypeGroup echoGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_echoGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_echoGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059A4 RID: 22948
		// (get) Token: 0x06011551 RID: 70993 RVA: 0x00461878 File Offset: 0x0045FA78
		// (set) Token: 0x06011552 RID: 70994 RVA: 0x000949CF File Offset: 0x00092BCF
		public unsafe IdentifiableTypeGroup statueGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_statueGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_statueGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059A5 RID: 22949
		// (get) Token: 0x06011553 RID: 70995 RVA: 0x004618A8 File Offset: 0x0045FAA8
		// (set) Token: 0x06011554 RID: 70996 RVA: 0x000949EE File Offset: 0x00092BEE
		public unsafe IdentifiableType phaseLemonIdent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_phaseLemonIdent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_phaseLemonIdent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059A6 RID: 22950
		// (get) Token: 0x06011555 RID: 70997 RVA: 0x004618D8 File Offset: 0x0045FAD8
		// (set) Token: 0x06011556 RID: 70998 RVA: 0x00094A0D File Offset: 0x00092C0D
		public unsafe IdentifiableType playerIdent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_playerIdent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_playerIdent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059A7 RID: 22951
		// (get) Token: 0x06011557 RID: 70999 RVA: 0x00461908 File Offset: 0x0045FB08
		// (set) Token: 0x06011558 RID: 71000 RVA: 0x00094A2C File Offset: 0x00092C2C
		public unsafe IdentifiableTypeGroup ignoreOnLoad
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_ignoreOnLoad);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_ignoreOnLoad), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059A8 RID: 22952
		// (get) Token: 0x06011559 RID: 71001 RVA: 0x00461938 File Offset: 0x0045FB38
		// (set) Token: 0x0601155A RID: 71002 RVA: 0x00094A4B File Offset: 0x00092C4B
		public unsafe IdentifiableTypeGroup tarrTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_tarrTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_tarrTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059A9 RID: 22953
		// (get) Token: 0x0601155B RID: 71003 RVA: 0x00461968 File Offset: 0x0045FB68
		// (set) Token: 0x0601155C RID: 71004 RVA: 0x00094A6A File Offset: 0x00092C6A
		public unsafe IdentifiableTypeGroup decorizerGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_decorizerGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_decorizerGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059AA RID: 22954
		// (get) Token: 0x0601155D RID: 71005 RVA: 0x00461998 File Offset: 0x0045FB98
		// (set) Token: 0x0601155E RID: 71006 RVA: 0x00094A89 File Offset: 0x00092C89
		public unsafe IdentifiableTypeGroup vineBulbGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_vineBulbGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_vineBulbGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059AB RID: 22955
		// (get) Token: 0x0601155F RID: 71007 RVA: 0x004619C8 File Offset: 0x0045FBC8
		// (set) Token: 0x06011560 RID: 71008 RVA: 0x00094AA8 File Offset: 0x00092CA8
		public unsafe UpgradeDefinitionList upgradeDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_upgradeDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeDefinitionList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_upgradeDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059AC RID: 22956
		// (get) Token: 0x06011561 RID: 71009 RVA: 0x004619F8 File Offset: 0x0045FBF8
		// (set) Token: 0x06011562 RID: 71010 RVA: 0x00094AC7 File Offset: 0x00092CC7
		public unsafe UpgradeComponentList upgradeComponents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_upgradeComponents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_upgradeComponents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059AD RID: 22957
		// (get) Token: 0x06011563 RID: 71011 RVA: 0x00461A28 File Offset: 0x0045FC28
		// (set) Token: 0x06011564 RID: 71012 RVA: 0x00094AE6 File Offset: 0x00092CE6
		public unsafe PropertyDefinition playerHealthProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_playerHealthProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_playerHealthProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059AE RID: 22958
		// (get) Token: 0x06011565 RID: 71013 RVA: 0x00461A58 File Offset: 0x0045FC58
		// (set) Token: 0x06011566 RID: 71014 RVA: 0x00094B05 File Offset: 0x00092D05
		public unsafe PropertyDefinition playerEnergyCapacityProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_playerEnergyCapacityProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_playerEnergyCapacityProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059AF RID: 22959
		// (get) Token: 0x06011567 RID: 71015 RVA: 0x00461A88 File Offset: 0x0045FC88
		// (set) Token: 0x06011568 RID: 71016 RVA: 0x00094B24 File Offset: 0x00092D24
		public unsafe MapDirector mapDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_mapDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MapDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_mapDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059B0 RID: 22960
		// (get) Token: 0x06011569 RID: 71017 RVA: 0x00461AB8 File Offset: 0x0045FCB8
		// (set) Token: 0x0601156A RID: 71018 RVA: 0x00094B43 File Offset: 0x00092D43
		public unsafe WorldSwitchDefinitionList worldSwitchDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_worldSwitchDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldSwitchDefinitionList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_worldSwitchDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059B1 RID: 22961
		// (get) Token: 0x0601156B RID: 71019 RVA: 0x00461AE8 File Offset: 0x0045FCE8
		// (set) Token: 0x0601156C RID: 71020 RVA: 0x00094B62 File Offset: 0x00092D62
		public unsafe ResourceDefinitionSet resourceDefinitionSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_resourceDefinitionSet);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceDefinitionSet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_resourceDefinitionSet), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059B2 RID: 22962
		// (get) Token: 0x0601156D RID: 71021 RVA: 0x00461B18 File Offset: 0x0045FD18
		// (set) Token: 0x0601156E RID: 71022 RVA: 0x00094B81 File Offset: 0x00092D81
		public unsafe ResourceDefinition playerEnergyResource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_playerEnergyResource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_playerEnergyResource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059B3 RID: 22963
		// (get) Token: 0x0601156F RID: 71023 RVA: 0x00461B48 File Offset: 0x0045FD48
		// (set) Token: 0x06011570 RID: 71024 RVA: 0x00094BA0 File Offset: 0x00092DA0
		public unsafe OptionsItemDefinitionList optionsItemDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_optionsItemDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsItemDefinitionList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_optionsItemDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059B4 RID: 22964
		// (get) Token: 0x06011571 RID: 71025 RVA: 0x00461B78 File Offset: 0x0045FD78
		// (set) Token: 0x06011572 RID: 71026 RVA: 0x00094BBF File Offset: 0x00092DBF
		public unsafe bool isInitialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_isInitialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.NativeFieldInfoPtr_isInitialized)) = value;
			}
		}

		// Token: 0x170059B5 RID: 22965
		// (get) Token: 0x06011573 RID: 71027 RVA: 0x00461BA0 File Offset: 0x0045FDA0
		// (set) Token: 0x06011574 RID: 71028 RVA: 0x00094BDA File Offset: 0x00092DDA
		public unsafe static List<SanctuaryRoomModel.IParticipant> SANCTUARY_ROOM_PARTICIPANTS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GameModel.NativeFieldInfoPtr_SANCTUARY_ROOM_PARTICIPANTS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<SanctuaryRoomModel.IParticipant>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GameModel.NativeFieldInfoPtr_SANCTUARY_ROOM_PARTICIPANTS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B343 RID: 45891
		private static readonly IntPtr NativeFieldInfoPtr__actorIdProvider;

		// Token: 0x0400B344 RID: 45892
		private static readonly IntPtr NativeFieldInfoPtr_MAX_DIST_CLOSE_MATCH;

		// Token: 0x0400B345 RID: 45893
		private static readonly IntPtr NativeFieldInfoPtr_MAX_DIST_CLOSE_MATCH_SQR;

		// Token: 0x0400B346 RID: 45894
		private static readonly IntPtr NativeFieldInfoPtr_expectingPush;

		// Token: 0x0400B347 RID: 45895
		private static readonly IntPtr NativeFieldInfoPtr_currGameMode;

		// Token: 0x0400B348 RID: 45896
		private static readonly IntPtr NativeFieldInfoPtr_scarecrowIdentifiableType;

		// Token: 0x0400B349 RID: 45897
		private static readonly IntPtr NativeFieldInfoPtr_portableScarecrowIdentifiableType;

		// Token: 0x0400B34A RID: 45898
		private static readonly IntPtr NativeFieldInfoPtr_slimeDefinitions;

		// Token: 0x0400B34B RID: 45899
		private static readonly IntPtr NativeFieldInfoPtr_resourceNodeDefinitions;

		// Token: 0x0400B34C RID: 45900
		private static readonly IntPtr NativeFieldInfoPtr_identifiables;

		// Token: 0x0400B34D RID: 45901
		private static readonly IntPtr NativeFieldInfoPtr_identifiablesByIdent;

		// Token: 0x0400B34E RID: 45902
		private static readonly IntPtr NativeFieldInfoPtr_gordos;

		// Token: 0x0400B34F RID: 45903
		private static readonly IntPtr NativeFieldInfoPtr_landPlots;

		// Token: 0x0400B350 RID: 45904
		private static readonly IntPtr NativeFieldInfoPtr_doors;

		// Token: 0x0400B351 RID: 45905
		private static readonly IntPtr NativeFieldInfoPtr_pods;

		// Token: 0x0400B352 RID: 45906
		private static readonly IntPtr NativeFieldInfoPtr_slots;

		// Token: 0x0400B353 RID: 45907
		private static readonly IntPtr NativeFieldInfoPtr_depositors;

		// Token: 0x0400B354 RID: 45908
		private static readonly IntPtr NativeFieldInfoPtr_initialObjects;

		// Token: 0x0400B355 RID: 45909
		private static readonly IntPtr NativeFieldInfoPtr_switches;

		// Token: 0x0400B356 RID: 45910
		private static readonly IntPtr NativeFieldInfoPtr_sanctuaryRooms;

		// Token: 0x0400B357 RID: 45911
		private static readonly IntPtr NativeFieldInfoPtr_resourceSpawners;

		// Token: 0x0400B358 RID: 45912
		private static readonly IntPtr NativeFieldInfoPtr_animalSpawners;

		// Token: 0x0400B359 RID: 45913
		private static readonly IntPtr NativeFieldInfoPtr_spawnerTriggers;

		// Token: 0x0400B35A RID: 45914
		private static readonly IntPtr NativeFieldInfoPtr_resourceNodeSpawnerModels;

		// Token: 0x0400B35B RID: 45915
		private static readonly IntPtr NativeFieldInfoPtr_teleporters;

		// Token: 0x0400B35C RID: 45916
		private static readonly IntPtr NativeFieldInfoPtr_teleporterNodes;

		// Token: 0x0400B35D RID: 45917
		private static readonly IntPtr NativeFieldInfoPtr_researchDrones;

		// Token: 0x0400B35E RID: 45918
		private static readonly IntPtr NativeFieldInfoPtr__stabilizingFieldSpawners;

		// Token: 0x0400B35F RID: 45919
		private static readonly IntPtr NativeFieldInfoPtr__prismaBarriers;

		// Token: 0x0400B360 RID: 45920
		private static readonly IntPtr NativeFieldInfoPtr__caretakerSpawnerModel;

		// Token: 0x0400B361 RID: 45921
		private static readonly IntPtr NativeFieldInfoPtr__sprinkleCanisterModels;

		// Token: 0x0400B362 RID: 45922
		private static readonly IntPtr NativeFieldInfoPtr_player;

		// Token: 0x0400B363 RID: 45923
		private static readonly IntPtr NativeFieldInfoPtr_ranch;

		// Token: 0x0400B364 RID: 45924
		private static readonly IntPtr NativeFieldInfoPtr_pedia;

		// Token: 0x0400B365 RID: 45925
		private static readonly IntPtr NativeFieldInfoPtr_secretStyleDiscoveries;

		// Token: 0x0400B366 RID: 45926
		private static readonly IntPtr NativeFieldInfoPtr_world;

		// Token: 0x0400B367 RID: 45927
		private static readonly IntPtr NativeFieldInfoPtr_gadgets;

		// Token: 0x0400B368 RID: 45928
		private static readonly IntPtr NativeFieldInfoPtr_decorizer;

		// Token: 0x0400B369 RID: 45929
		private static readonly IntPtr NativeFieldInfoPtr_appearances;

		// Token: 0x0400B36A RID: 45930
		private static readonly IntPtr NativeFieldInfoPtr_gameSettings;

		// Token: 0x0400B36B RID: 45931
		private static readonly IntPtr NativeFieldInfoPtr_shinyChance;

		// Token: 0x0400B36C RID: 45932
		private static readonly IntPtr NativeFieldInfoPtr_participants;

		// Token: 0x0400B36D RID: 45933
		private static readonly IntPtr NativeFieldInfoPtr_eventRecordModel;

		// Token: 0x0400B36E RID: 45934
		private static readonly IntPtr NativeFieldInfoPtr_weatherModel;

		// Token: 0x0400B36F RID: 45935
		private static readonly IntPtr NativeFieldInfoPtr_prismaDisruptionModel;

		// Token: 0x0400B370 RID: 45936
		private static readonly IntPtr NativeFieldInfoPtr_droneModel;

		// Token: 0x0400B371 RID: 45937
		private static readonly IntPtr NativeFieldInfoPtr_metaGameDirectorModel;

		// Token: 0x0400B372 RID: 45938
		private static readonly IntPtr NativeFieldInfoPtr__radiantSlimesModel;

		// Token: 0x0400B373 RID: 45939
		private static readonly IntPtr NativeFieldInfoPtr__decoSpawnerModel;

		// Token: 0x0400B374 RID: 45940
		private static readonly IntPtr NativeFieldInfoPtr_animalGroup;

		// Token: 0x0400B375 RID: 45941
		private static readonly IntPtr NativeFieldInfoPtr_foodGroup;

		// Token: 0x0400B376 RID: 45942
		private static readonly IntPtr NativeFieldInfoPtr_plortGroup;

		// Token: 0x0400B377 RID: 45943
		private static readonly IntPtr NativeFieldInfoPtr_craftGroup;

		// Token: 0x0400B378 RID: 45944
		private static readonly IntPtr NativeFieldInfoPtr_giantEggGroup;

		// Token: 0x0400B379 RID: 45945
		private static readonly IntPtr NativeFieldInfoPtr_echoGroup;

		// Token: 0x0400B37A RID: 45946
		private static readonly IntPtr NativeFieldInfoPtr_statueGroup;

		// Token: 0x0400B37B RID: 45947
		private static readonly IntPtr NativeFieldInfoPtr_phaseLemonIdent;

		// Token: 0x0400B37C RID: 45948
		private static readonly IntPtr NativeFieldInfoPtr_playerIdent;

		// Token: 0x0400B37D RID: 45949
		private static readonly IntPtr NativeFieldInfoPtr_ignoreOnLoad;

		// Token: 0x0400B37E RID: 45950
		private static readonly IntPtr NativeFieldInfoPtr_tarrTypeGroup;

		// Token: 0x0400B37F RID: 45951
		private static readonly IntPtr NativeFieldInfoPtr_decorizerGroup;

		// Token: 0x0400B380 RID: 45952
		private static readonly IntPtr NativeFieldInfoPtr_vineBulbGroup;

		// Token: 0x0400B381 RID: 45953
		private static readonly IntPtr NativeFieldInfoPtr_upgradeDefinitions;

		// Token: 0x0400B382 RID: 45954
		private static readonly IntPtr NativeFieldInfoPtr_upgradeComponents;

		// Token: 0x0400B383 RID: 45955
		private static readonly IntPtr NativeFieldInfoPtr_playerHealthProperty;

		// Token: 0x0400B384 RID: 45956
		private static readonly IntPtr NativeFieldInfoPtr_playerEnergyCapacityProperty;

		// Token: 0x0400B385 RID: 45957
		private static readonly IntPtr NativeFieldInfoPtr_mapDirector;

		// Token: 0x0400B386 RID: 45958
		private static readonly IntPtr NativeFieldInfoPtr_worldSwitchDefinitions;

		// Token: 0x0400B387 RID: 45959
		private static readonly IntPtr NativeFieldInfoPtr_resourceDefinitionSet;

		// Token: 0x0400B388 RID: 45960
		private static readonly IntPtr NativeFieldInfoPtr_playerEnergyResource;

		// Token: 0x0400B389 RID: 45961
		private static readonly IntPtr NativeFieldInfoPtr_optionsItemDefinitions;

		// Token: 0x0400B38A RID: 45962
		private static readonly IntPtr NativeFieldInfoPtr_isInitialized;

		// Token: 0x0400B38B RID: 45963
		private static readonly IntPtr NativeFieldInfoPtr_SANCTUARY_ROOM_PARTICIPANTS;

		// Token: 0x0400B38C RID: 45964
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Public_Void_SceneGroup_MusicController_0;

		// Token: 0x0400B38D RID: 45965
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x0400B38E RID: 45966
		private static readonly IntPtr NativeMethodInfoPtr_get_PlayerModel_Public_get_PlayerModel_0;

		// Token: 0x0400B38F RID: 45967
		private static readonly IntPtr NativeMethodInfoPtr_GetRanchModel_Public_RanchModel_0;

		// Token: 0x0400B390 RID: 45968
		private static readonly IntPtr NativeMethodInfoPtr_GetPediaModel_Public_PediaModel_0;

		// Token: 0x0400B391 RID: 45969
		private static readonly IntPtr NativeMethodInfoPtr_GetSecretStyleDiscoveriesModel_Public_SecretStyleDiscoveriesModel_0;

		// Token: 0x0400B392 RID: 45970
		private static readonly IntPtr NativeMethodInfoPtr_get_GadgetsModel_Public_get_GadgetsModel_0;

		// Token: 0x0400B393 RID: 45971
		private static readonly IntPtr NativeMethodInfoPtr_GetWorldModel_Public_WorldModel_0;

		// Token: 0x0400B394 RID: 45972
		private static readonly IntPtr NativeMethodInfoPtr_GetDecorizerModel_Public_DecorizerModel_0;

		// Token: 0x0400B395 RID: 45973
		private static readonly IntPtr NativeMethodInfoPtr_GetAppearancesModel_Public_AppearancesModel_0;

		// Token: 0x0400B396 RID: 45974
		private static readonly IntPtr NativeMethodInfoPtr_GetEventRecordModel_Public_EventRecordModel_0;

		// Token: 0x0400B397 RID: 45975
		private static readonly IntPtr NativeMethodInfoPtr_GetGameSettingsModel_Public_GameSettingsModel_0;

		// Token: 0x0400B398 RID: 45976
		private static readonly IntPtr NativeMethodInfoPtr_GetWeatherModel_Public_WeatherModel_0;

		// Token: 0x0400B399 RID: 45977
		private static readonly IntPtr NativeMethodInfoPtr_GetPrismaDisruptionModel_Public_PrismaDisruptionModel_0;

		// Token: 0x0400B39A RID: 45978
		private static readonly IntPtr NativeMethodInfoPtr_GetDroneModel_Public_DroneModel_0;

		// Token: 0x0400B39B RID: 45979
		private static readonly IntPtr NativeMethodInfoPtr_GetMetaGameDirectorModel_Public_MetaGameDirectorModel_0;

		// Token: 0x0400B39C RID: 45980
		private static readonly IntPtr NativeMethodInfoPtr_GetCaretakerSpawnerModel_Public_CaretakerSpawnerModel_0;

		// Token: 0x0400B39D RID: 45981
		private static readonly IntPtr NativeMethodInfoPtr_GetRadiantSlimesModel_Public_RadiantSlimesModel_0;

		// Token: 0x0400B39E RID: 45982
		private static readonly IntPtr NativeMethodInfoPtr_GetDecoSpawnerModel_Public_DecoSpawnerModel_0;

		// Token: 0x0400B39F RID: 45983
		private static readonly IntPtr NativeMethodInfoPtr_SetGameSettingsModelForNewGame_Public_Void_GameSettingsModel_0;

		// Token: 0x0400B3A0 RID: 45984
		private static readonly IntPtr NativeMethodInfoPtr_RegisterIdentifiableModel_Public_Void_ActorId_IdentifiableModel_0;

		// Token: 0x0400B3A1 RID: 45985
		private static readonly IntPtr NativeMethodInfoPtr_GetIdentifiableModel_Public_IdentifiableModel_ActorId_0;

		// Token: 0x0400B3A2 RID: 45986
		private static readonly IntPtr NativeMethodInfoPtr_IsRegisteredIdentifiableModel_Public_Boolean_ActorId_0;

		// Token: 0x0400B3A3 RID: 45987
		private static readonly IntPtr NativeMethodInfoPtr_TryGetIdentifiableModel_Public_Boolean_ActorId_byref_IdentifiableModel_0;

		// Token: 0x0400B3A4 RID: 45988
		private static readonly IntPtr NativeMethodInfoPtr_TryGetIdentifiableModel_Public_Boolean_ActorId_byref_TModel_0;

		// Token: 0x0400B3A5 RID: 45989
		private static readonly IntPtr NativeMethodInfoPtr_GetGordoModel_Public_GordoModel_String_0;

		// Token: 0x0400B3A6 RID: 45990
		private static readonly IntPtr NativeMethodInfoPtr_AllGordos_Public_Dictionary_2_String_GordoModel_0;

		// Token: 0x0400B3A7 RID: 45991
		private static readonly IntPtr NativeMethodInfoPtr_AllActors_Public_Dictionary_2_ActorId_ActorModel_0;

		// Token: 0x0400B3A8 RID: 45992
		private static readonly IntPtr NativeMethodInfoPtr_FillActorsList_Public_Void_List_1_ActorModel_0;

		// Token: 0x0400B3A9 RID: 45993
		private static readonly IntPtr NativeMethodInfoPtr_GetLandPlotModel_Public_LandPlotModel_String_0;

		// Token: 0x0400B3AA RID: 45994
		private static readonly IntPtr NativeMethodInfoPtr_AllLandPlots_Public_Dictionary_2_String_LandPlotModel_0;

		// Token: 0x0400B3AB RID: 45995
		private static readonly IntPtr NativeMethodInfoPtr_AllDoors_Public_Dictionary_2_String_AccessDoorModel_0;

		// Token: 0x0400B3AC RID: 45996
		private static readonly IntPtr NativeMethodInfoPtr_AllPods_Public_Dictionary_2_String_TreasurePodModel_0;

		// Token: 0x0400B3AD RID: 45997
		private static readonly IntPtr NativeMethodInfoPtr_AllResearchDrones_Public_Dictionary_2_String_ResearchDroneModel_0;

		// Token: 0x0400B3AE RID: 45998
		private static readonly IntPtr NativeMethodInfoPtr_AllSlots_Public_Dictionary_2_String_PuzzleSlotModel_0;

		// Token: 0x0400B3AF RID: 45999
		private static readonly IntPtr NativeMethodInfoPtr_AllDepositors_Public_Dictionary_2_String_PlortDepositorModel_0;

		// Token: 0x0400B3B0 RID: 46000
		private static readonly IntPtr NativeMethodInfoPtr_AllInitialObjects_Public_Dictionary_2_String_InitialDynamicObjectModel_0;

		// Token: 0x0400B3B1 RID: 46001
		private static readonly IntPtr NativeMethodInfoPtr_AllSwitches_Public_Dictionary_2_String_WorldSwitchModel_0;

		// Token: 0x0400B3B2 RID: 46002
		private static readonly IntPtr NativeMethodInfoPtr_AllSanctuaryRooms_Public_Dictionary_2_String_SanctuaryRoomModel_0;

		// Token: 0x0400B3B3 RID: 46003
		private static readonly IntPtr NativeMethodInfoPtr_AllSprinkleCanisters_Public_Dictionary_2_String_SprinkleCanisterModel_0;

		// Token: 0x0400B3B4 RID: 46004
		private static readonly IntPtr NativeMethodInfoPtr_AllGadgets_Public_List_1_GadgetModel_0;

		// Token: 0x0400B3B5 RID: 46005
		private static readonly IntPtr NativeMethodInfoPtr_AllDroneStations_Public_IEnumerable_1_DroneStationGadgetModel_IdentifiableType_0;

		// Token: 0x0400B3B6 RID: 46006
		private static readonly IntPtr NativeMethodInfoPtr_GetSwitchState_Public_State_WorldSwitchDefinition_0;

		// Token: 0x0400B3B7 RID: 46007
		private static readonly IntPtr NativeMethodInfoPtr_GetSwitchState_Protected_State_String_0;

		// Token: 0x0400B3B8 RID: 46008
		private static readonly IntPtr NativeMethodInfoPtr_AllSpawnerTriggers_Public_IReadOnlyList_1_SpawnerTriggerModel_0;

		// Token: 0x0400B3B9 RID: 46009
		private static readonly IntPtr NativeMethodInfoPtr_AllAnimalSpawners_Public_IReadOnlyList_1_DirectedAnimalSpawnerModel_0;

		// Token: 0x0400B3BA RID: 46010
		private static readonly IntPtr NativeMethodInfoPtr_AllResourceSpawners_Public_IReadOnlyList_1_SpawnResourceModel_0;

		// Token: 0x0400B3BB RID: 46011
		private static readonly IntPtr NativeMethodInfoPtr_AllResourceNodes_Public_IEnumerable_1_ResourceNodeSpawnerModel_0;

		// Token: 0x0400B3BC RID: 46012
		private static readonly IntPtr NativeMethodInfoPtr_AllStabilizingFieldSpawners_Public_Dictionary_2_String_StabilizingFieldSpawnerModel_0;

		// Token: 0x0400B3BD RID: 46013
		private static readonly IntPtr NativeMethodInfoPtr_AllPrismaBarriers_Public_Dictionary_2_String_PrismaBarrierModel_0;

		// Token: 0x0400B3BE RID: 46014
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateTestActor_Public_Void_ActorId_IdentifiableType_SceneGroup_GameObject_0;

		// Token: 0x0400B3BF RID: 46015
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateActorModel_Public_ActorModel_IdentifiableType_SceneGroup_Vector3_Quaternion_Boolean_0;

		// Token: 0x0400B3C0 RID: 46016
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateActorWithoutNotify_Public_ActorModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B3C1 RID: 46017
		private static readonly IntPtr NativeMethodInfoPtr_RegisterStartingActor_Public_Void_GameObject_0;

		// Token: 0x0400B3C2 RID: 46018
		private static readonly IntPtr NativeMethodInfoPtr_RegisterStartingActor_Public_Void_GameObject_SceneGroup_0;

		// Token: 0x0400B3C3 RID: 46019
		private static readonly IntPtr NativeMethodInfoPtr_RegisterStartingActor_Public_Void_GameObject_IdentifiableType_SceneGroup_0;

		// Token: 0x0400B3C4 RID: 46020
		private static readonly IntPtr NativeMethodInfoPtr_GetStartingActorSceneGroup_Private_SceneGroup_IdentifiableType_GameObject_0;

		// Token: 0x0400B3C5 RID: 46021
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateActorModel_Private_ActorModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B3C6 RID: 46022
		private static readonly IntPtr NativeMethodInfoPtr_RegisterActor_Private_ActorModel_ActorId_IdentifiableType_Vector3_Quaternion_SceneGroup_0;

		// Token: 0x0400B3C7 RID: 46023
		private static readonly IntPtr NativeMethodInfoPtr_DestroyIdentifiableModel_Public_Void_GameObject_0;

		// Token: 0x0400B3C8 RID: 46024
		private static readonly IntPtr NativeMethodInfoPtr_DestroyIdentifiableModel_Public_Void_IdentifiableModel_0;

		// Token: 0x0400B3C9 RID: 46025
		private static readonly IntPtr NativeMethodInfoPtr_DestroyIdentifiableModel_Private_Void_ActorId_IdentifiableType_0;

		// Token: 0x0400B3CA RID: 46026
		private static readonly IntPtr NativeMethodInfoPtr_DestroyGadgetModel_Public_Void_GameObject_0;

		// Token: 0x0400B3CB RID: 46027
		private static readonly IntPtr NativeMethodInfoPtr_DestroyGadgetModel_Public_Void_GadgetModel_0;

		// Token: 0x0400B3CC RID: 46028
		private static readonly IntPtr NativeMethodInfoPtr_DestroyGadgetModel_Private_Void_ActorId_GadgetDefinition_0;

		// Token: 0x0400B3CD RID: 46029
		private static readonly IntPtr NativeMethodInfoPtr_CreateActorModel_Private_ActorModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B3CE RID: 46030
		private static readonly IntPtr NativeMethodInfoPtr_CreateSlimeActorModel_Private_ActorModel_ActorId_SlimeDefinition_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B3CF RID: 46031
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateGadget_Public_Void_GadgetDefinition_SceneGroup_Vector3_Quaternion_Boolean_byref_GameObject_byref_GadgetModel_0;

		// Token: 0x0400B3D0 RID: 46032
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateGadgetModel_Public_GadgetModel_GadgetDefinition_SceneGroup_Vector3_Boolean_0;

		// Token: 0x0400B3D1 RID: 46033
		private static readonly IntPtr NativeMethodInfoPtr_CreateGadgetModel_Public_GadgetModel_GadgetDefinition_ActorId_SceneGroup_Vector3_Boolean_0;

		// Token: 0x0400B3D2 RID: 46034
		private static readonly IntPtr NativeMethodInfoPtr_GetGadgetsOfType_Public_IEnumerable_1_GadgetModel_GadgetDefinition_0;

		// Token: 0x0400B3D3 RID: 46035
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateStaticTeleporterModel_Public_TeleporterModel_TeleportSystemDefinition_0;

		// Token: 0x0400B3D4 RID: 46036
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateGadgetTeleporterModel_Public_TeleporterModel_IdentifiableType_ActorId_SceneGroup_0;

		// Token: 0x0400B3D5 RID: 46037
		private static readonly IntPtr NativeMethodInfoPtr_DestroyGadgetTeleporterModel_Public_Void_GadgetDefinition_ActorId_0;

		// Token: 0x0400B3D6 RID: 46038
		private static readonly IntPtr NativeMethodInfoPtr_GetOrCreateTeleporterNodeModel_Public_TeleporterNodeModel_String_0;

		// Token: 0x0400B3D7 RID: 46039
		private static readonly IntPtr NativeMethodInfoPtr_DeinitializeTeleportNetwork_Public_Void_0;

		// Token: 0x0400B3D8 RID: 46040
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_ActorIdProvider_0;

		// Token: 0x0400B3D9 RID: 46041
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B3DA RID: 46042
		private static readonly IntPtr NativeMethodInfoPtr_InitializeGordoModel_Public_GordoModel_String_0;

		// Token: 0x0400B3DB RID: 46043
		private static readonly IntPtr NativeMethodInfoPtr_DestroyGordoModel_Public_Void_String_0;

		// Token: 0x0400B3DC RID: 46044
		private static readonly IntPtr NativeMethodInfoPtr_RegisterGordo_Public_GordoModel_String_GameObject_0;

		// Token: 0x0400B3DD RID: 46045
		private static readonly IntPtr NativeMethodInfoPtr_RegisterGordo_Public_GordoModel_String_IdentifiableType_0;

		// Token: 0x0400B3DE RID: 46046
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterGordo_Public_Void_String_0;

		// Token: 0x0400B3DF RID: 46047
		private static readonly IntPtr NativeMethodInfoPtr_InitializeLandPlotModel_Public_LandPlotModel_String_0;

		// Token: 0x0400B3E0 RID: 46048
		private static readonly IntPtr NativeMethodInfoPtr_RegisterLandPlot_Public_Void_String_GameObject_0;

		// Token: 0x0400B3E1 RID: 46049
		private static readonly IntPtr NativeMethodInfoPtr_ReplaceLandPlot_Public_Void_String_GameObject_0;

		// Token: 0x0400B3E2 RID: 46050
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterLandPlot_Public_Void_String_0;

		// Token: 0x0400B3E3 RID: 46051
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRanchCell_Public_Void_String_Participant_0;

		// Token: 0x0400B3E4 RID: 46052
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterRanchCell_Public_Void_String_0;

		// Token: 0x0400B3E5 RID: 46053
		private static readonly IntPtr NativeMethodInfoPtr_InitializeDoorModel_Public_AccessDoorModel_String_State_0;

		// Token: 0x0400B3E6 RID: 46054
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDoor_Public_Void_String_GameObject_0;

		// Token: 0x0400B3E7 RID: 46055
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterDoor_Public_Void_String_0;

		// Token: 0x0400B3E8 RID: 46056
		private static readonly IntPtr NativeMethodInfoPtr_InitializeTreasurePodModel_Public_TreasurePodModel_String_0;

		// Token: 0x0400B3E9 RID: 46057
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPod_Public_Void_String_GameObject_0;

		// Token: 0x0400B3EA RID: 46058
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterPod_Public_Void_String_0;

		// Token: 0x0400B3EB RID: 46059
		private static readonly IntPtr NativeMethodInfoPtr_InitializeResearchDrone_Public_ResearchDroneModel_String_0;

		// Token: 0x0400B3EC RID: 46060
		private static readonly IntPtr NativeMethodInfoPtr_RegisterResearchDroneParticipant_Public_Void_String_IParticipant_ResearchDroneModel_0;

		// Token: 0x0400B3ED RID: 46061
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterResearchDroneParticipant_Public_Void_String_IParticipant_ResearchDroneModel_0;

		// Token: 0x0400B3EE RID: 46062
		private static readonly IntPtr NativeMethodInfoPtr_InitializePuzzleSlot_Public_PuzzleSlotModel_String_0;

		// Token: 0x0400B3EF RID: 46063
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSlot_Public_Void_String_GameObject_0;

		// Token: 0x0400B3F0 RID: 46064
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterSlot_Public_Void_String_0;

		// Token: 0x0400B3F1 RID: 46065
		private static readonly IntPtr NativeMethodInfoPtr_InitializePlortDepositor_Public_PlortDepositorModel_String_0;

		// Token: 0x0400B3F2 RID: 46066
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDepositor_Public_Void_String_GameObject_0;

		// Token: 0x0400B3F3 RID: 46067
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterDepositor_Public_Void_String_0;

		// Token: 0x0400B3F4 RID: 46068
		private static readonly IntPtr NativeMethodInfoPtr_InitializeInitialObject_Public_InitialDynamicObjectModel_String_0;

		// Token: 0x0400B3F5 RID: 46069
		private static readonly IntPtr NativeMethodInfoPtr_RegisterInitialDynamicObject_Public_Void_String_GameObject_0;

		// Token: 0x0400B3F6 RID: 46070
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterInitialDynamicObject_Public_Void_String_0;

		// Token: 0x0400B3F7 RID: 46071
		private static readonly IntPtr NativeMethodInfoPtr_InitializeSwitchModel_Public_WorldSwitchModel_String_0;

		// Token: 0x0400B3F8 RID: 46072
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSwitch_Public_Void_String_GameObject_0;

		// Token: 0x0400B3F9 RID: 46073
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterSwitch_Public_Void_String_0;

		// Token: 0x0400B3FA RID: 46074
		private static readonly IntPtr NativeMethodInfoPtr_InitializeSanctuaryRoomModel_Public_SanctuaryRoomModel_String_0;

		// Token: 0x0400B3FB RID: 46075
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSanctuaryRoom_Public_Void_String_GameObject_0;

		// Token: 0x0400B3FC RID: 46076
		private static readonly IntPtr NativeMethodInfoPtr_InitializeResourceNodeSpawnerModel_Public_ResourceNodeSpawnerModel_String_0;

		// Token: 0x0400B3FD RID: 46077
		private static readonly IntPtr NativeMethodInfoPtr_RegisterResourceNodeSpawner_Public_Void_ResourceNodeSpawner_0;

		// Token: 0x0400B3FE RID: 46078
		private static readonly IntPtr NativeMethodInfoPtr_CompareXThreshold_Private_Static_Int32_Vector3_TModel_0;

		// Token: 0x0400B3FF RID: 46079
		private static readonly IntPtr NativeMethodInfoPtr_CompareX_Private_Static_Int32_Vector3_TModel_0;

		// Token: 0x0400B400 RID: 46080
		private static readonly IntPtr NativeMethodInfoPtr_FindInsertionIndex_Private_Static_Int32_Vector3_IReadOnlyList_1_TModel_0;

		// Token: 0x0400B401 RID: 46081
		private static readonly IntPtr NativeMethodInfoPtr_AddOrReplaceModel_Public_Static_Int32_List_1_TModel_TModel_0;

		// Token: 0x0400B402 RID: 46082
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfModelFromPosition_Public_Static_Int32_Vector3_IReadOnlyList_1_TModel_0;

		// Token: 0x0400B403 RID: 46083
		private static readonly IntPtr NativeMethodInfoPtr_InitializeSpawnResourceModel_Public_SpawnResourceModel_Vector3_0;

		// Token: 0x0400B404 RID: 46084
		private static readonly IntPtr NativeMethodInfoPtr_DestroySpawnResourceModel_Public_Void_Vector3_0;

		// Token: 0x0400B405 RID: 46085
		private static readonly IntPtr NativeMethodInfoPtr_RegisterResourceSpawner_Public_Void_Vector3_Participant_0;

		// Token: 0x0400B406 RID: 46086
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterResourceSpawner_Public_Void_Vector3_0;

		// Token: 0x0400B407 RID: 46087
		private static readonly IntPtr NativeMethodInfoPtr_InitializeAnimalSpawnerModel_Public_DirectedAnimalSpawnerModel_Vector3_0;

		// Token: 0x0400B408 RID: 46088
		private static readonly IntPtr NativeMethodInfoPtr_RegisterAnimalSpawner_Public_Void_Vector3_Participant_0;

		// Token: 0x0400B409 RID: 46089
		private static readonly IntPtr NativeMethodInfoPtr_InitializeSpawnerTriggerModel_Public_SpawnerTriggerModel_Vector3_0;

		// Token: 0x0400B40A RID: 46090
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSpawnerTrigger_Public_Void_Vector3_Participant_0;

		// Token: 0x0400B40B RID: 46091
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPlayerParticipant_Public_Void_Participant_0;

		// Token: 0x0400B40C RID: 46092
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterPlayerParticipant_Public_Boolean_Participant_0;

		// Token: 0x0400B40D RID: 46093
		private static readonly IntPtr NativeMethodInfoPtr_SetDrainModelParticipant_Public_Void_Participant_0;

		// Token: 0x0400B40E RID: 46094
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPlayerUpgradeParticipant_Public_Void_Participant_0;

		// Token: 0x0400B40F RID: 46095
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRanch_Public_Void_IParticipant_0;

		// Token: 0x0400B410 RID: 46096
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPedia_Public_Void_Participant_0;

		// Token: 0x0400B411 RID: 46097
		private static readonly IntPtr NativeMethodInfoPtr_RegisterAppearances_Public_Void_Participant_0;

		// Token: 0x0400B412 RID: 46098
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSecretStyleDiscoveries_Public_Void_Participant_0;

		// Token: 0x0400B413 RID: 46099
		private static readonly IntPtr NativeMethodInfoPtr_RegisterGadgets_Public_Void_Participant_0;

		// Token: 0x0400B414 RID: 46100
		private static readonly IntPtr NativeMethodInfoPtr_RegisterWeather_Public_Void_Participant_0;

		// Token: 0x0400B415 RID: 46101
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPrismaDisruptionParticipant_Public_Void_Participant_0;

		// Token: 0x0400B416 RID: 46102
		private static readonly IntPtr NativeMethodInfoPtr_RegisterCaretakerSpawnerModelParticipant_Public_Void_Participant_0;

		// Token: 0x0400B417 RID: 46103
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRadiantSlimesModelParticipant_Public_Void_Participant_0;

		// Token: 0x0400B418 RID: 46104
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDecoSpawnerModelParticipant_Public_Void_Participant_0;

		// Token: 0x0400B419 RID: 46105
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDecorizer_Public_Void_Participant_0;

		// Token: 0x0400B41A RID: 46106
		private static readonly IntPtr NativeMethodInfoPtr_RegisterWorldParticipant_Public_Void_Participant_0;

		// Token: 0x0400B41B RID: 46107
		private static readonly IntPtr NativeMethodInfoPtr_RegisterEventRecordParticipant_Public_Void_Participant_0;

		// Token: 0x0400B41C RID: 46108
		private static readonly IntPtr NativeMethodInfoPtr_RegisterMetaGameDirector_Public_Void_MetaGameDirector_0;

		// Token: 0x0400B41D RID: 46109
		private static readonly IntPtr NativeMethodInfoPtr_InitializeStabilizingFieldModel_Public_StabilizingFieldSpawnerModel_String_0;

		// Token: 0x0400B41E RID: 46110
		private static readonly IntPtr NativeMethodInfoPtr_RegisterStabilizingField_Public_Void_String_GameObject_0;

		// Token: 0x0400B41F RID: 46111
		private static readonly IntPtr NativeMethodInfoPtr_InitializePrismaBarrierModel_Public_PrismaBarrierModel_String_0;

		// Token: 0x0400B420 RID: 46112
		private static readonly IntPtr NativeMethodInfoPtr_RegisterPrismaBarrier_Public_Void_String_GameObject_0;

		// Token: 0x0400B421 RID: 46113
		private static readonly IntPtr NativeMethodInfoPtr_RegisterDrone_Public_Void_Participant_0;

		// Token: 0x0400B422 RID: 46114
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateRanchDroneModel_Public_RanchDroneModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B423 RID: 46115
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateExplorerDroneModel_Public_ExplorerDroneModel_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B424 RID: 46116
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateComponentAcqDroneModel_Public_ComponentAcqDroneModel_String_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B425 RID: 46117
		private static readonly IntPtr NativeMethodInfoPtr_InitializeSprinkleCanisterModel_Public_SprinkleCanisterModel_String_Double_0;

		// Token: 0x0400B426 RID: 46118
		private static readonly IntPtr NativeMethodInfoPtr_RegisterSprinkleCanister_Public_Void_String_GameObject_Double_0;

		// Token: 0x0400B427 RID: 46119
		private static readonly IntPtr NativeMethodInfoPtr_ResetPlayerForGameMode_Public_Void_GameModeSettings_0;

		// Token: 0x0400B428 RID: 46120
		private static readonly IntPtr NativeMethodInfoPtr_IsGameOver_Public_Boolean_0;

		// Token: 0x0400B429 RID: 46121
		private static readonly IntPtr NativeMethodInfoPtr_DebugSetWorldSwitchState_Public_Void_WorldSwitchDefinition_State_0;

		// Token: 0x0400B42A RID: 46122
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001875 RID: 6261
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019B77 RID: 105335 RVA: 0x000D6D44 File Offset: 0x000D4F44
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<GameModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "Participant");
				GameModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GameModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.Participant>.NativeClassPtr, 100697340);
				GameModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GameModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.Participant>.NativeClassPtr, 100697341);
			}

			// Token: 0x06019B78 RID: 105336 RVA: 0x005FB374 File Offset: 0x005F9574
			[CallerCount(0)]
			public unsafe virtual void InitModel(GameModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GameModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B79 RID: 105337 RVA: 0x005FB3C4 File Offset: 0x005F95C4
			[CallerCount(0)]
			public unsafe virtual void SetModel(GameModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GameModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B7A RID: 105338 RVA: 0x000D6D82 File Offset: 0x000D4F82
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040109A6 RID: 68006
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GameModel_0;

			// Token: 0x040109A7 RID: 68007
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GameModel_0;
		}

		// Token: 0x02001876 RID: 6262
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.GameModel+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019B7B RID: 105339 RVA: 0x005FB414 File Offset: 0x005F9614
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr);
				GameModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, "<>9");
				GameModel.__c.NativeFieldInfoPtr___9__102_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, "<>9__102_0");
				GameModel.__c.NativeFieldInfoPtr___9__102_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, "<>9__102_1");
				GameModel.__c.NativeFieldInfoPtr___9__102_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, "<>9__102_2");
				GameModel.__c.NativeFieldInfoPtr___9__115_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, "<>9__115_0");
				GameModel.__c.NativeFieldInfoPtr___9__115_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, "<>9__115_1");
				GameModel.__c.NativeFieldInfoPtr___9__116_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, "<>9__116_0");
				GameModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, 100697343);
				GameModel.__c.NativeMethodInfoPtr__AllActors_b__102_0_Internal_Boolean_KeyValuePair_2_ActorId_IdentifiableModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, 100697344);
				GameModel.__c.NativeMethodInfoPtr__AllActors_b__102_1_Internal_ActorId_KeyValuePair_2_ActorId_IdentifiableModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, 100697345);
				GameModel.__c.NativeMethodInfoPtr__AllActors_b__102_2_Internal_ActorModel_KeyValuePair_2_ActorId_IdentifiableModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, 100697346);
				GameModel.__c.NativeMethodInfoPtr__AllGadgets_b__115_0_Internal_Boolean_KeyValuePair_2_IdentifiableType_List_1_IdentifiableModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, 100697347);
				GameModel.__c.NativeMethodInfoPtr__AllGadgets_b__115_1_Internal_IEnumerable_1_IdentifiableModel_KeyValuePair_2_IdentifiableType_List_1_IdentifiableModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, 100697348);
				GameModel.__c.NativeMethodInfoPtr__AllDroneStations_b__116_0_Internal_Boolean_IdentifiableModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr, 100697349);
			}

			// Token: 0x06019B7C RID: 105340 RVA: 0x005FB558 File Offset: 0x005F9758
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B7D RID: 105341 RVA: 0x005FB594 File Offset: 0x005F9794
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345778, XrefRangeEnd = 345780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _AllActors_b__102_0(KeyValuePair<ActorId, IdentifiableModel> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.__c.NativeMethodInfoPtr__AllActors_b__102_0_Internal_Boolean_KeyValuePair_2_ActorId_IdentifiableModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B7E RID: 105342 RVA: 0x005FB5E8 File Offset: 0x005F97E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345780, XrefRangeEnd = 345781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ActorId _AllActors_b__102_1(KeyValuePair<ActorId, IdentifiableModel> kvp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kvp));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.__c.NativeMethodInfoPtr__AllActors_b__102_1_Internal_ActorId_KeyValuePair_2_ActorId_IdentifiableModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B7F RID: 105343 RVA: 0x005FB63C File Offset: 0x005F983C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345781, XrefRangeEnd = 345784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ActorModel _AllActors_b__102_2(KeyValuePair<ActorId, IdentifiableModel> kvp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kvp));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.__c.NativeMethodInfoPtr__AllActors_b__102_2_Internal_ActorModel_KeyValuePair_2_ActorId_IdentifiableModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorModel>(intPtr3) : null;
			}

			// Token: 0x06019B80 RID: 105344 RVA: 0x005FB694 File Offset: 0x005F9894
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345784, XrefRangeEnd = 345786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _AllGadgets_b__115_0(KeyValuePair<IdentifiableType, List<IdentifiableModel>> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.__c.NativeMethodInfoPtr__AllGadgets_b__115_0_Internal_Boolean_KeyValuePair_2_IdentifiableType_List_1_IdentifiableModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B81 RID: 105345 RVA: 0x005FB6E8 File Offset: 0x005F98E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345786, XrefRangeEnd = 345787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<IdentifiableModel> _AllGadgets_b__115_1(KeyValuePair<IdentifiableType, List<IdentifiableModel>> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.__c.NativeMethodInfoPtr__AllGadgets_b__115_1_Internal_IEnumerable_1_IdentifiableModel_KeyValuePair_2_IdentifiableType_List_1_IdentifiableModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IdentifiableModel>>(intPtr3) : null;
			}

			// Token: 0x06019B82 RID: 105346 RVA: 0x005FB740 File Offset: 0x005F9940
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345787, XrefRangeEnd = 345788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _AllDroneStations_b__116_0(IdentifiableModel m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.__c.NativeMethodInfoPtr__AllDroneStations_b__116_0_Internal_Boolean_IdentifiableModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B83 RID: 105347 RVA: 0x000D6D8B File Offset: 0x000D4F8B
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008303 RID: 33539
			// (get) Token: 0x06019B84 RID: 105348 RVA: 0x005FB790 File Offset: 0x005F9990
			// (set) Token: 0x06019B85 RID: 105349 RVA: 0x000D6D94 File Offset: 0x000D4F94
			public unsafe static GameModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008304 RID: 33540
			// (get) Token: 0x06019B86 RID: 105350 RVA: 0x005FB7B8 File Offset: 0x005F99B8
			// (set) Token: 0x06019B87 RID: 105351 RVA: 0x000D6DA6 File Offset: 0x000D4FA6
			public unsafe static Func<KeyValuePair<ActorId, IdentifiableModel>, bool> __9__102_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModel.__c.NativeFieldInfoPtr___9__102_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<ActorId, IdentifiableModel>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModel.__c.NativeFieldInfoPtr___9__102_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008305 RID: 33541
			// (get) Token: 0x06019B88 RID: 105352 RVA: 0x005FB7E0 File Offset: 0x005F99E0
			// (set) Token: 0x06019B89 RID: 105353 RVA: 0x000D6DB8 File Offset: 0x000D4FB8
			public unsafe static Func<KeyValuePair<ActorId, IdentifiableModel>, ActorId> __9__102_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModel.__c.NativeFieldInfoPtr___9__102_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<ActorId, IdentifiableModel>, ActorId>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModel.__c.NativeFieldInfoPtr___9__102_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008306 RID: 33542
			// (get) Token: 0x06019B8A RID: 105354 RVA: 0x005FB808 File Offset: 0x005F9A08
			// (set) Token: 0x06019B8B RID: 105355 RVA: 0x000D6DCA File Offset: 0x000D4FCA
			public unsafe static Func<KeyValuePair<ActorId, IdentifiableModel>, ActorModel> __9__102_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModel.__c.NativeFieldInfoPtr___9__102_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<ActorId, IdentifiableModel>, ActorModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModel.__c.NativeFieldInfoPtr___9__102_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008307 RID: 33543
			// (get) Token: 0x06019B8C RID: 105356 RVA: 0x005FB830 File Offset: 0x005F9A30
			// (set) Token: 0x06019B8D RID: 105357 RVA: 0x000D6DDC File Offset: 0x000D4FDC
			public unsafe static Func<KeyValuePair<IdentifiableType, List<IdentifiableModel>>, bool> __9__115_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModel.__c.NativeFieldInfoPtr___9__115_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, List<IdentifiableModel>>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModel.__c.NativeFieldInfoPtr___9__115_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008308 RID: 33544
			// (get) Token: 0x06019B8E RID: 105358 RVA: 0x005FB858 File Offset: 0x005F9A58
			// (set) Token: 0x06019B8F RID: 105359 RVA: 0x000D6DEE File Offset: 0x000D4FEE
			public unsafe static Func<KeyValuePair<IdentifiableType, List<IdentifiableModel>>, IEnumerable<IdentifiableModel>> __9__115_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModel.__c.NativeFieldInfoPtr___9__115_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, List<IdentifiableModel>>, IEnumerable<IdentifiableModel>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModel.__c.NativeFieldInfoPtr___9__115_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008309 RID: 33545
			// (get) Token: 0x06019B90 RID: 105360 RVA: 0x005FB880 File Offset: 0x005F9A80
			// (set) Token: 0x06019B91 RID: 105361 RVA: 0x000D6E00 File Offset: 0x000D5000
			public unsafe static Func<IdentifiableModel, bool> __9__116_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModel.__c.NativeFieldInfoPtr___9__116_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IdentifiableModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModel.__c.NativeFieldInfoPtr___9__116_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040109A8 RID: 68008
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040109A9 RID: 68009
			private static readonly IntPtr NativeFieldInfoPtr___9__102_0;

			// Token: 0x040109AA RID: 68010
			private static readonly IntPtr NativeFieldInfoPtr___9__102_1;

			// Token: 0x040109AB RID: 68011
			private static readonly IntPtr NativeFieldInfoPtr___9__102_2;

			// Token: 0x040109AC RID: 68012
			private static readonly IntPtr NativeFieldInfoPtr___9__115_0;

			// Token: 0x040109AD RID: 68013
			private static readonly IntPtr NativeFieldInfoPtr___9__115_1;

			// Token: 0x040109AE RID: 68014
			private static readonly IntPtr NativeFieldInfoPtr___9__116_0;

			// Token: 0x040109AF RID: 68015
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040109B0 RID: 68016
			private static readonly IntPtr NativeMethodInfoPtr__AllActors_b__102_0_Internal_Boolean_KeyValuePair_2_ActorId_IdentifiableModel_0;

			// Token: 0x040109B1 RID: 68017
			private static readonly IntPtr NativeMethodInfoPtr__AllActors_b__102_1_Internal_ActorId_KeyValuePair_2_ActorId_IdentifiableModel_0;

			// Token: 0x040109B2 RID: 68018
			private static readonly IntPtr NativeMethodInfoPtr__AllActors_b__102_2_Internal_ActorModel_KeyValuePair_2_ActorId_IdentifiableModel_0;

			// Token: 0x040109B3 RID: 68019
			private static readonly IntPtr NativeMethodInfoPtr__AllGadgets_b__115_0_Internal_Boolean_KeyValuePair_2_IdentifiableType_List_1_IdentifiableModel_0;

			// Token: 0x040109B4 RID: 68020
			private static readonly IntPtr NativeMethodInfoPtr__AllGadgets_b__115_1_Internal_IEnumerable_1_IdentifiableModel_KeyValuePair_2_IdentifiableType_List_1_IdentifiableModel_0;

			// Token: 0x040109B5 RID: 68021
			private static readonly IntPtr NativeMethodInfoPtr__AllDroneStations_b__116_0_Internal_Boolean_IdentifiableModel_0;
		}

		// Token: 0x02001877 RID: 6263
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.GameModel+<>c__DisplayClass145_0")]
		public sealed class __c__DisplayClass145_0 : Il2CppSystem.Object
		{
			// Token: 0x06019B92 RID: 105362 RVA: 0x005FB8A8 File Offset: 0x005F9AA8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass145_0()
			{
				Il2CppClassPointerStore<GameModel.__c__DisplayClass145_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModel>.NativeClassPtr, "<>c__DisplayClass145_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModel.__c__DisplayClass145_0>.NativeClassPtr);
				GameModel.__c__DisplayClass145_0.NativeFieldInfoPtr_definition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModel.__c__DisplayClass145_0>.NativeClassPtr, "definition");
				GameModel.__c__DisplayClass145_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.__c__DisplayClass145_0>.NativeClassPtr, 100697350);
				GameModel.__c__DisplayClass145_0.NativeMethodInfoPtr__GetGadgetsOfType_b__0_Internal_Boolean_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModel.__c__DisplayClass145_0>.NativeClassPtr, 100697351);
			}

			// Token: 0x06019B93 RID: 105363 RVA: 0x005FB910 File Offset: 0x005F9B10
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass145_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModel.__c__DisplayClass145_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.__c__DisplayClass145_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B94 RID: 105364 RVA: 0x005FB94C File Offset: 0x005F9B4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345788, XrefRangeEnd = 345793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetGadgetsOfType_b__0(GadgetModel gadget)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModel.__c__DisplayClass145_0.NativeMethodInfoPtr__GetGadgetsOfType_b__0_Internal_Boolean_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B95 RID: 105365 RVA: 0x000D6E12 File Offset: 0x000D5012
			public __c__DisplayClass145_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700830A RID: 33546
			// (get) Token: 0x06019B96 RID: 105366 RVA: 0x005FB99C File Offset: 0x005F9B9C
			// (set) Token: 0x06019B97 RID: 105367 RVA: 0x000D6E1B File Offset: 0x000D501B
			public unsafe GadgetDefinition definition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.__c__DisplayClass145_0.NativeFieldInfoPtr_definition);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModel.__c__DisplayClass145_0.NativeFieldInfoPtr_definition), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040109B6 RID: 68022
			private static readonly IntPtr NativeFieldInfoPtr_definition;

			// Token: 0x040109B7 RID: 68023
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040109B8 RID: 68024
			private static readonly IntPtr NativeMethodInfoPtr__GetGadgetsOfType_b__0_Internal_Boolean_GadgetModel_0;
		}

		// Token: 0x02001878 RID: 6264
		private sealed class MethodInfoStoreGeneric_TryGetIdentifiableModel_Public_Boolean_ActorId_byref_TModel_0<TModel>
		{
			// Token: 0x040109B9 RID: 68025
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GameModel.NativeMethodInfoPtr_TryGetIdentifiableModel_Public_Boolean_ActorId_byref_TModel_0, Il2CppClassPointerStore<GameModel>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TModel>.NativeClassPtr))
			}))));
		}

		// Token: 0x02001879 RID: 6265
		private sealed class MethodInfoStoreGeneric_CompareXThreshold_Private_Static_Int32_Vector3_TModel_0<TModel>
		{
			// Token: 0x040109BA RID: 68026
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GameModel.NativeMethodInfoPtr_CompareXThreshold_Private_Static_Int32_Vector3_TModel_0, Il2CppClassPointerStore<GameModel>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TModel>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200187A RID: 6266
		private sealed class MethodInfoStoreGeneric_CompareX_Private_Static_Int32_Vector3_TModel_0<TModel>
		{
			// Token: 0x040109BB RID: 68027
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GameModel.NativeMethodInfoPtr_CompareX_Private_Static_Int32_Vector3_TModel_0, Il2CppClassPointerStore<GameModel>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TModel>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200187B RID: 6267
		private sealed class MethodInfoStoreGeneric_FindInsertionIndex_Private_Static_Int32_Vector3_IReadOnlyList_1_TModel_0<TModel>
		{
			// Token: 0x040109BC RID: 68028
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GameModel.NativeMethodInfoPtr_FindInsertionIndex_Private_Static_Int32_Vector3_IReadOnlyList_1_TModel_0, Il2CppClassPointerStore<GameModel>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TModel>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200187C RID: 6268
		private sealed class MethodInfoStoreGeneric_AddOrReplaceModel_Public_Static_Int32_List_1_TModel_TModel_0<TModel>
		{
			// Token: 0x040109BD RID: 68029
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GameModel.NativeMethodInfoPtr_AddOrReplaceModel_Public_Static_Int32_List_1_TModel_TModel_0, Il2CppClassPointerStore<GameModel>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TModel>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200187D RID: 6269
		private sealed class MethodInfoStoreGeneric_IndexOfModelFromPosition_Public_Static_Int32_Vector3_IReadOnlyList_1_TModel_0<TModel>
		{
			// Token: 0x040109BE RID: 68030
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(GameModel.NativeMethodInfoPtr_IndexOfModelFromPosition_Public_Static_Int32_Vector3_IReadOnlyList_1_TModel_0, Il2CppClassPointerStore<GameModel>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TModel>.NativeClassPtr))
			}))));
		}
	}
}
