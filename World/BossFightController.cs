using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Audio.Music;
using Il2CppMonomiPark.SlimeRancher.Damage;
using Il2CppMonomiPark.SlimeRancher.Dialogue.CommStation;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.Player.PlayerItems;
using Il2CppMonomiPark.SlimeRancher.UI.HUD;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200042D RID: 1069
	public class BossFightController : SRSingleton<BossFightController>
	{
		// Token: 0x06005C00 RID: 23552 RVA: 0x00203F2C File Offset: 0x0020212C
		// Note: this type is marked as 'beforefieldinit'.
		static BossFightController()
		{
			Il2CppClassPointerStore<BossFightController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "BossFightController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BossFightController>.NativeClassPtr);
			BossFightController.NativeFieldInfoPtr_StatusTrackAdded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "StatusTrackAdded");
			BossFightController.NativeFieldInfoPtr_StatusTrackRemoved = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "StatusTrackRemoved");
			BossFightController.NativeFieldInfoPtr_DisplayNameChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "DisplayNameChanged");
			BossFightController.NativeFieldInfoPtr__startConversation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_startConversation");
			BossFightController.NativeFieldInfoPtr__delayBeforeBossFightStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_delayBeforeBossFightStart");
			BossFightController.NativeFieldInfoPtr__destroyObjectFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_destroyObjectFX");
			BossFightController.NativeFieldInfoPtr__waterSourceSpawnerContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_waterSourceSpawnerContainer");
			BossFightController.NativeFieldInfoPtr__waterSourcePrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_waterSourcePrefab");
			BossFightController.NativeFieldInfoPtr__maxWaterSources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_maxWaterSources");
			BossFightController.NativeFieldInfoPtr__waterSourceSpawnInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_waterSourceSpawnInterval");
			BossFightController.NativeFieldInfoPtr__tarrSpawnerContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_tarrSpawnerContainer");
			BossFightController.NativeFieldInfoPtr__tarrGrowthPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_tarrGrowthPrefab");
			BossFightController.NativeFieldInfoPtr__tarrDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_tarrDefinition");
			BossFightController.NativeFieldInfoPtr__slimeSpawnCountRangeMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_slimeSpawnCountRangeMin");
			BossFightController.NativeFieldInfoPtr__slimeSpawnCountRangeMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_slimeSpawnCountRangeMax");
			BossFightController.NativeFieldInfoPtr__weatherObjectPrefabs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_weatherObjectPrefabs");
			BossFightController.NativeFieldInfoPtr__cycloneConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_cycloneConfig");
			BossFightController.NativeFieldInfoPtr__minTornadoHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_minTornadoHeight");
			BossFightController.NativeFieldInfoPtr__maxTornadoHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_maxTornadoHeight");
			BossFightController.NativeFieldInfoPtr__minTornadoSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_minTornadoSpeed");
			BossFightController.NativeFieldInfoPtr__maxTornadoSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_maxTornadoSpeed");
			BossFightController.NativeFieldInfoPtr__minTornadoDurationGameHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_minTornadoDurationGameHours");
			BossFightController.NativeFieldInfoPtr__maxTornadoDurationGameHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_maxTornadoDurationGameHours");
			BossFightController.NativeFieldInfoPtr__tarrDestroyedPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_tarrDestroyedPoints");
			BossFightController.NativeFieldInfoPtr__growthDestroyedPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_growthDestroyedPoints");
			BossFightController.NativeFieldInfoPtr__maxTarrLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_maxTarrLimit");
			BossFightController.NativeFieldInfoPtr__fightCompleteGameEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_fightCompleteGameEvent");
			BossFightController.NativeFieldInfoPtr__fightFailedGameEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_fightFailedGameEvent");
			BossFightController.NativeFieldInfoPtr__pointsDisabledAfterPhaseTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_pointsDisabledAfterPhaseTime");
			BossFightController.NativeFieldInfoPtr__fightIntroMusic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_fightIntroMusic");
			BossFightController.NativeFieldInfoPtr__postFightVictoryMusic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_postFightVictoryMusic");
			BossFightController.NativeFieldInfoPtr__postFightConversation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_postFightConversation");
			BossFightController.NativeFieldInfoPtr__postFightDeathCondition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_postFightDeathCondition");
			BossFightController.NativeFieldInfoPtr__eventDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_eventDirector");
			BossFightController.NativeFieldInfoPtr__phases = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_phases");
			BossFightController.NativeFieldInfoPtr__fightStartEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_fightStartEvent");
			BossFightController.NativeFieldInfoPtr__fightCompleteEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_fightCompleteEvent");
			BossFightController.NativeFieldInfoPtr__fightCompleteDelayedEventDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_fightCompleteDelayedEventDelay");
			BossFightController.NativeFieldInfoPtr__fightCompleteDelayedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_fightCompleteDelayedEvent");
			BossFightController.NativeFieldInfoPtr__postFightConversationEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_postFightConversationEvent");
			BossFightController.NativeFieldInfoPtr__postFightDeathFailsafeEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_postFightDeathFailsafeEvent");
			BossFightController.NativeFieldInfoPtr__postFightPostGigiConvoFailsafeEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_postFightPostGigiConvoFailsafeEvent");
			BossFightController.NativeFieldInfoPtr__fightStartDestroySlimesDamageSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_fightStartDestroySlimesDamageSource");
			BossFightController.NativeFieldInfoPtr__timedEventDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_timedEventDirector");
			BossFightController.NativeFieldInfoPtr__coreRoomController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_coreRoomController");
			BossFightController.NativeFieldInfoPtr__cellDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_cellDirector");
			BossFightController.NativeFieldInfoPtr__playerState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_playerState");
			BossFightController.NativeFieldInfoPtr__vacuumItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_vacuumItem");
			BossFightController.NativeFieldInfoPtr__healthStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_healthStatus");
			BossFightController.NativeFieldInfoPtr__shieldStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_shieldStatus");
			BossFightController.NativeFieldInfoPtr__musicController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_musicController");
			BossFightController.NativeFieldInfoPtr__playerAmmoBackup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_playerAmmoBackup");
			BossFightController.NativeFieldInfoPtr__currentPhase = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_currentPhase");
			BossFightController.NativeFieldInfoPtr__currentPhaseScore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_currentPhaseScore");
			BossFightController.NativeFieldInfoPtr__currentTotalScore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_currentTotalScore");
			BossFightController.NativeFieldInfoPtr__bossFightIsActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_bossFightIsActive");
			BossFightController.NativeFieldInfoPtr__bossPhasesStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_bossPhasesStarted");
			BossFightController.NativeFieldInfoPtr__pointCollectionDisabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_pointCollectionDisabled");
			BossFightController.NativeFieldInfoPtr__nextWeatherSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_nextWeatherSpawnTime");
			BossFightController.NativeFieldInfoPtr__nextWaterSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_nextWaterSpawnTime");
			BossFightController.NativeFieldInfoPtr__nextGrowthSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_nextGrowthSpawnTime");
			BossFightController.NativeFieldInfoPtr__nextSlimeSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_nextSlimeSpawnTime");
			BossFightController.NativeFieldInfoPtr__nextTarrCheckTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_nextTarrCheckTime");
			BossFightController.NativeFieldInfoPtr__weatherObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_weatherObjects");
			BossFightController.NativeFieldInfoPtr__nextGrowthSpawnOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_nextGrowthSpawnOptions");
			BossFightController.NativeFieldInfoPtr_TarrSpawnedAtLocation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "TarrSpawnedAtLocation");
			BossFightController.NativeFieldInfoPtr_SpawnLocationOptionsGenerated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "SpawnLocationOptionsGenerated");
			BossFightController.NativeFieldInfoPtr_TarrGrowthDestroyed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "TarrGrowthDestroyed");
			BossFightController.NativeFieldInfoPtr__activeSlimeSpawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_activeSlimeSpawners");
			BossFightController.NativeFieldInfoPtr_PRUNE_TARR_INTERVAL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "PRUNE_TARR_INTERVAL");
			BossFightController.NativeFieldInfoPtr_EXPEL_SLIMES_INTERVAL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "EXPEL_SLIMES_INTERVAL");
			BossFightController.NativeFieldInfoPtr__currentDisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_currentDisplayName");
			BossFightController.NativeFieldInfoPtr__localSlimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_localSlimes");
			BossFightController.NativeFieldInfoPtr__localAvailableSpawnPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_localAvailableSpawnPoints");
			BossFightController.NativeFieldInfoPtr_MIN_PLAYER_GROWTH_SPAWN_DISTANCE_SQR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "MIN_PLAYER_GROWTH_SPAWN_DISTANCE_SQR");
			BossFightController.NativeFieldInfoPtr_MIN_RANGE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "MIN_RANGE");
			BossFightController.NativeFieldInfoPtr_MAX_RANGE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "MAX_RANGE");
			BossFightController.NativeFieldInfoPtr_CLEAR_RADIUS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "CLEAR_RADIUS");
			BossFightController.NativeFieldInfoPtr_VERTICAL_OFFSET = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "VERTICAL_OFFSET");
			BossFightController.NativeFieldInfoPtr_SURFACE_CHECK_DIST = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "SURFACE_CHECK_DIST");
			BossFightController.NativeFieldInfoPtr_GROUND_CLEARANCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "GROUND_CLEARANCE");
			BossFightController.NativeFieldInfoPtr_MAX_FIND_ATTEMPTS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "MAX_FIND_ATTEMPTS");
			BossFightController.NativeFieldInfoPtr__localOverlapColliders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "_localOverlapColliders");
			BossFightController.NativeFieldInfoPtr_CLEAR_LAYER_MASK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "CLEAR_LAYER_MASK");
			BossFightController.NativeMethodInfoPtr_add_StatusTrackAdded_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675328);
			BossFightController.NativeMethodInfoPtr_remove_StatusTrackAdded_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675329);
			BossFightController.NativeMethodInfoPtr_add_StatusTrackRemoved_Public_Virtual_Final_New_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675330);
			BossFightController.NativeMethodInfoPtr_remove_StatusTrackRemoved_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675331);
			BossFightController.NativeMethodInfoPtr_add_DisplayNameChanged_Public_Virtual_Final_New_add_Void_Action_1_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675332);
			BossFightController.NativeMethodInfoPtr_remove_DisplayNameChanged_Public_Virtual_Final_New_rem_Void_Action_1_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675333);
			BossFightController.NativeMethodInfoPtr_add_TarrSpawnedAtLocation_Public_add_Void_Action_1_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675334);
			BossFightController.NativeMethodInfoPtr_remove_TarrSpawnedAtLocation_Public_rem_Void_Action_1_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675335);
			BossFightController.NativeMethodInfoPtr_add_SpawnLocationOptionsGenerated_Public_add_Void_Action_1_Il2CppReferenceArray_1_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675336);
			BossFightController.NativeMethodInfoPtr_remove_SpawnLocationOptionsGenerated_Public_rem_Void_Action_1_Il2CppReferenceArray_1_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675337);
			BossFightController.NativeMethodInfoPtr_add_TarrGrowthDestroyed_Public_add_Void_Action_2_Transform_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675338);
			BossFightController.NativeMethodInfoPtr_remove_TarrGrowthDestroyed_Public_rem_Void_Action_2_Transform_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675339);
			BossFightController.NativeMethodInfoPtr_IsFightActive_Public_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675340);
			BossFightController.NativeMethodInfoPtr_OnEnable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675341);
			BossFightController.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675342);
			BossFightController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675343);
			BossFightController.NativeMethodInfoPtr_TryToStartFight_Public_Void_IConversation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675344);
			BossFightController.NativeMethodInfoPtr_SendBossSequenceInitiatedAnalyticsEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675345);
			BossFightController.NativeMethodInfoPtr_GetTotalPointsToWin_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675346);
			BossFightController.NativeMethodInfoPtr_StartPhases_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675347);
			BossFightController.NativeMethodInfoPtr_StartPhase_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675348);
			BossFightController.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675349);
			BossFightController.NativeMethodInfoPtr_TarrDestroyed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675350);
			BossFightController.NativeMethodInfoPtr_TarrGrowthDestroyedPositive_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675351);
			BossFightController.NativeMethodInfoPtr_TarrGrowthDestroyedNegative_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675352);
			BossFightController.NativeMethodInfoPtr_AddPoints_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675353);
			BossFightController.NativeMethodInfoPtr_OnEnablePointsAfterDelay_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675354);
			BossFightController.NativeMethodInfoPtr_SetProgressBarMax_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675355);
			BossFightController.NativeMethodInfoPtr_SetProgressBarCurrent_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675356);
			BossFightController.NativeMethodInfoPtr_PauseSlimeSpawning_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675357);
			BossFightController.NativeMethodInfoPtr_PruneTarr_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675358);
			BossFightController.NativeMethodInfoPtr_CompleteFight_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675359);
			BossFightController.NativeMethodInfoPtr_OnFightCompleteAfterDelay_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675360);
			BossFightController.NativeMethodInfoPtr_ExpelAmmo_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675361);
			BossFightController.NativeMethodInfoPtr_CopyAndClearAmmo_Private_Il2CppReferenceArray_1_AmmoSlot_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675362);
			BossFightController.NativeMethodInfoPtr_ResetFight_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675363);
			BossFightController.NativeMethodInfoPtr_SendBossSequenceCompletedAnalyticsEvent_Private_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675364);
			BossFightController.NativeMethodInfoPtr_SpawnRandomWaterSource_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675365);
			BossFightController.NativeMethodInfoPtr_ShowGigiDialogCallout_Public_Void_CharacterCalloutPopupEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675366);
			BossFightController.NativeMethodInfoPtr_GenerateNextGrowthSpawnOptions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675367);
			BossFightController.NativeMethodInfoPtr_SpawnRandomTarrGrowth_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675368);
			BossFightController.NativeMethodInfoPtr_SpawnFromRandomSlimeSpawner_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675369);
			BossFightController.NativeMethodInfoPtr_SpawnRandomWeather_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675370);
			BossFightController.NativeMethodInfoPtr_SpawnRandomAroundPlayer_Private_GameObject_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675371);
			BossFightController.NativeMethodInfoPtr_GetRandomSpawnPosition_Private_Boolean_byref_Vector3_byref_Quaternion_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675372);
			BossFightController.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675373);
			BossFightController.NativeMethodInfoPtr_get_StatusTrackCount_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675374);
			BossFightController.NativeMethodInfoPtr_GetStatusTrack_Public_Virtual_Final_New_BossStatusTrack_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675375);
			BossFightController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, 100675376);
		}

		// Token: 0x06005C01 RID: 23553 RVA: 0x002049C0 File Offset: 0x00202BC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138223, XrefRangeEnd = 138228, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_StatusTrackAdded(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_add_StatusTrackAdded_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C02 RID: 23554 RVA: 0x00204A04 File Offset: 0x00202C04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138228, XrefRangeEnd = 138233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_StatusTrackAdded(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_remove_StatusTrackAdded_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C03 RID: 23555 RVA: 0x00204A48 File Offset: 0x00202C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138233, XrefRangeEnd = 138238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_StatusTrackRemoved(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_add_StatusTrackRemoved_Public_Virtual_Final_New_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C04 RID: 23556 RVA: 0x00204A8C File Offset: 0x00202C8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138238, XrefRangeEnd = 138243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_StatusTrackRemoved(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_remove_StatusTrackRemoved_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C05 RID: 23557 RVA: 0x00204AD0 File Offset: 0x00202CD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138243, XrefRangeEnd = 138248, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_DisplayNameChanged(Action<LocalizedString> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_add_DisplayNameChanged_Public_Virtual_Final_New_add_Void_Action_1_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C06 RID: 23558 RVA: 0x00204B14 File Offset: 0x00202D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138248, XrefRangeEnd = 138253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_DisplayNameChanged(Action<LocalizedString> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_remove_DisplayNameChanged_Public_Virtual_Final_New_rem_Void_Action_1_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C07 RID: 23559 RVA: 0x00204B58 File Offset: 0x00202D58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138258, RefRangeEnd = 138259, XrefRangeStart = 138253, XrefRangeEnd = 138258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_TarrSpawnedAtLocation(Action<Transform> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_add_TarrSpawnedAtLocation_Public_add_Void_Action_1_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C08 RID: 23560 RVA: 0x00204B9C File Offset: 0x00202D9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138264, RefRangeEnd = 138265, XrefRangeStart = 138259, XrefRangeEnd = 138264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_TarrSpawnedAtLocation(Action<Transform> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_remove_TarrSpawnedAtLocation_Public_rem_Void_Action_1_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C09 RID: 23561 RVA: 0x00204BE0 File Offset: 0x00202DE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138265, XrefRangeEnd = 138270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SpawnLocationOptionsGenerated(Action<Il2CppReferenceArray<Transform>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_add_SpawnLocationOptionsGenerated_Public_add_Void_Action_1_Il2CppReferenceArray_1_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C0A RID: 23562 RVA: 0x00204C24 File Offset: 0x00202E24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138270, XrefRangeEnd = 138275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SpawnLocationOptionsGenerated(Action<Il2CppReferenceArray<Transform>> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_remove_SpawnLocationOptionsGenerated_Public_rem_Void_Action_1_Il2CppReferenceArray_1_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C0B RID: 23563 RVA: 0x00204C68 File Offset: 0x00202E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138280, RefRangeEnd = 138281, XrefRangeStart = 138275, XrefRangeEnd = 138280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_TarrGrowthDestroyed(Action<Transform, bool> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_add_TarrGrowthDestroyed_Public_add_Void_Action_2_Transform_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C0C RID: 23564 RVA: 0x00204CAC File Offset: 0x00202EAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138286, RefRangeEnd = 138287, XrefRangeStart = 138281, XrefRangeEnd = 138286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_TarrGrowthDestroyed(Action<Transform, bool> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_remove_TarrGrowthDestroyed_Public_rem_Void_Action_2_Transform_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C0D RID: 23565 RVA: 0x00204CF0 File Offset: 0x00202EF0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 138294, RefRangeEnd = 138302, XrefRangeStart = 138287, XrefRangeEnd = 138294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsFightActive()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_IsFightActive_Public_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005C0E RID: 23566 RVA: 0x00204D20 File Offset: 0x00202F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138302, XrefRangeEnd = 138303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_OnEnable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C0F RID: 23567 RVA: 0x00204D54 File Offset: 0x00202F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138303, XrefRangeEnd = 138332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BossFightController.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C10 RID: 23568 RVA: 0x00204D90 File Offset: 0x00202F90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138332, XrefRangeEnd = 138352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C11 RID: 23569 RVA: 0x00204DC4 File Offset: 0x00202FC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138352, XrefRangeEnd = 138443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryToStartFight(IConversation conversation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(conversation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_TryToStartFight_Public_Void_IConversation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C12 RID: 23570 RVA: 0x00204E08 File Offset: 0x00203008
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138458, RefRangeEnd = 138459, XrefRangeStart = 138443, XrefRangeEnd = 138458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendBossSequenceInitiatedAnalyticsEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_SendBossSequenceInitiatedAnalyticsEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C13 RID: 23571 RVA: 0x00204E3C File Offset: 0x0020303C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 138477, RefRangeEnd = 138479, XrefRangeStart = 138459, XrefRangeEnd = 138477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetTotalPointsToWin()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_GetTotalPointsToWin_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005C14 RID: 23572 RVA: 0x00204E78 File Offset: 0x00203078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138479, XrefRangeEnd = 138481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartPhases()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_StartPhases_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C15 RID: 23573 RVA: 0x00204EAC File Offset: 0x002030AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 138509, RefRangeEnd = 138511, XrefRangeStart = 138481, XrefRangeEnd = 138509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartPhase(int phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref phase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_StartPhase_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C16 RID: 23574 RVA: 0x00204EEC File Offset: 0x002030EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138511, XrefRangeEnd = 138524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BossFightController.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C17 RID: 23575 RVA: 0x00204F28 File Offset: 0x00203128
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 138525, RefRangeEnd = 138527, XrefRangeStart = 138524, XrefRangeEnd = 138525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TarrDestroyed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_TarrDestroyed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C18 RID: 23576 RVA: 0x00204F5C File Offset: 0x0020315C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138536, RefRangeEnd = 138537, XrefRangeStart = 138527, XrefRangeEnd = 138536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TarrGrowthDestroyedPositive(GameObject growthObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(growthObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_TarrGrowthDestroyedPositive_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C19 RID: 23577 RVA: 0x00204FA0 File Offset: 0x002031A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138539, RefRangeEnd = 138540, XrefRangeStart = 138537, XrefRangeEnd = 138539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TarrGrowthDestroyedNegative(GameObject growthObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(growthObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_TarrGrowthDestroyedNegative_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C1A RID: 23578 RVA: 0x00204FE4 File Offset: 0x002031E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 138574, RefRangeEnd = 138576, XrefRangeStart = 138540, XrefRangeEnd = 138574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddPoints(int points)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref points;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_AddPoints_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C1B RID: 23579 RVA: 0x00205024 File Offset: 0x00203224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138576, XrefRangeEnd = 138578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnablePointsAfterDelay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_OnEnablePointsAfterDelay_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C1C RID: 23580 RVA: 0x00205058 File Offset: 0x00203258
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138579, RefRangeEnd = 138580, XrefRangeStart = 138578, XrefRangeEnd = 138579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetProgressBarMax(float maxScore)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref maxScore;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_SetProgressBarMax_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C1D RID: 23581 RVA: 0x00205098 File Offset: 0x00203298
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 138581, RefRangeEnd = 138584, XrefRangeStart = 138580, XrefRangeEnd = 138581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetProgressBarCurrent(float score)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref score;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_SetProgressBarCurrent_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C1E RID: 23582 RVA: 0x002050D8 File Offset: 0x002032D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138592, RefRangeEnd = 138593, XrefRangeStart = 138584, XrefRangeEnd = 138592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PauseSlimeSpawning(float duration)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref duration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_PauseSlimeSpawning_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C1F RID: 23583 RVA: 0x00205118 File Offset: 0x00203318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138593, XrefRangeEnd = 138598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PruneTarr()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_PruneTarr_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C20 RID: 23584 RVA: 0x0020514C File Offset: 0x0020334C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138598, XrefRangeEnd = 138617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteFight()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_CompleteFight_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C21 RID: 23585 RVA: 0x00205180 File Offset: 0x00203380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138617, XrefRangeEnd = 138619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFightCompleteAfterDelay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_OnFightCompleteAfterDelay_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C22 RID: 23586 RVA: 0x002051B4 File Offset: 0x002033B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138619, XrefRangeEnd = 138624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator ExpelAmmo()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_ExpelAmmo_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06005C23 RID: 23587 RVA: 0x002051F4 File Offset: 0x002033F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 138644, RefRangeEnd = 138646, XrefRangeStart = 138624, XrefRangeEnd = 138644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppReferenceArray<AmmoSlot> CopyAndClearAmmo(Il2CppReferenceArray<AmmoSlot> oldAmmo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldAmmo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_CopyAndClearAmmo_Private_Il2CppReferenceArray_1_AmmoSlot_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AmmoSlot>>(intPtr3) : null;
		}

		// Token: 0x06005C24 RID: 23588 RVA: 0x00205244 File Offset: 0x00203444
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 138770, RefRangeEnd = 138773, XrefRangeStart = 138646, XrefRangeEnd = 138770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetFight(bool succeeded)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref succeeded;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_ResetFight_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C25 RID: 23589 RVA: 0x00205284 File Offset: 0x00203484
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138785, RefRangeEnd = 138786, XrefRangeStart = 138773, XrefRangeEnd = 138785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendBossSequenceCompletedAnalyticsEvent(bool succeeded, int progress)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref succeeded;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progress;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_SendBossSequenceCompletedAnalyticsEvent_Private_Void_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C26 RID: 23590 RVA: 0x002052D0 File Offset: 0x002034D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138835, RefRangeEnd = 138836, XrefRangeStart = 138786, XrefRangeEnd = 138835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnRandomWaterSource()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_SpawnRandomWaterSource_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C27 RID: 23591 RVA: 0x00205304 File Offset: 0x00203504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138836, XrefRangeEnd = 138840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShowGigiDialogCallout(CharacterCalloutPopupEntry callout)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(callout);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_ShowGigiDialogCallout_Public_Void_CharacterCalloutPopupEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C28 RID: 23592 RVA: 0x00205348 File Offset: 0x00203548
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 138874, RefRangeEnd = 138876, XrefRangeStart = 138840, XrefRangeEnd = 138874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GenerateNextGrowthSpawnOptions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_GenerateNextGrowthSpawnOptions_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C29 RID: 23593 RVA: 0x0020537C File Offset: 0x0020357C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138899, RefRangeEnd = 138900, XrefRangeStart = 138876, XrefRangeEnd = 138899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnRandomTarrGrowth()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_SpawnRandomTarrGrowth_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C2A RID: 23594 RVA: 0x002053B0 File Offset: 0x002035B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138927, RefRangeEnd = 138928, XrefRangeStart = 138900, XrefRangeEnd = 138927, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnFromRandomSlimeSpawner()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_SpawnFromRandomSlimeSpawner_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C2B RID: 23595 RVA: 0x002053E4 File Offset: 0x002035E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138970, RefRangeEnd = 138971, XrefRangeStart = 138928, XrefRangeEnd = 138970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnRandomWeather()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_SpawnRandomWeather_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C2C RID: 23596 RVA: 0x00205418 File Offset: 0x00203618
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 138989, RefRangeEnd = 138990, XrefRangeStart = 138971, XrefRangeEnd = 138989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameObject SpawnRandomAroundPlayer(GameObject prefab)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(prefab);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_SpawnRandomAroundPlayer_Private_GameObject_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06005C2D RID: 23597 RVA: 0x00205468 File Offset: 0x00203668
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 139018, RefRangeEnd = 139019, XrefRangeStart = 138990, XrefRangeEnd = 139018, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetRandomSpawnPosition(out Vector3 position, out Quaternion rotation, float verticalPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &position;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rotation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref verticalPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_GetRandomSpawnPosition_Private_Boolean_byref_Vector3_byref_Quaternion_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17001DC1 RID: 7617
		// (get) Token: 0x06005C2E RID: 23598 RVA: 0x002054D0 File Offset: 0x002036D0
		public unsafe virtual LocalizedString DisplayName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17001DC2 RID: 7618
		// (get) Token: 0x06005C2F RID: 23599 RVA: 0x00205510 File Offset: 0x00203710
		public unsafe virtual int StatusTrackCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_get_StatusTrackCount_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06005C30 RID: 23600 RVA: 0x0020554C File Offset: 0x0020374C
		[CallerCount(0)]
		public unsafe virtual BossStatusTrack GetStatusTrack(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr_GetStatusTrack_Public_Virtual_Final_New_BossStatusTrack_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BossStatusTrack>(intPtr3) : null;
		}

		// Token: 0x06005C31 RID: 23601 RVA: 0x00205598 File Offset: 0x00203798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139019, XrefRangeEnd = 139056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BossFightController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossFightController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005C32 RID: 23602 RVA: 0x00031EE2 File Offset: 0x000300E2
		public BossFightController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001D6D RID: 7533
		// (get) Token: 0x06005C33 RID: 23603 RVA: 0x002055D4 File Offset: 0x002037D4
		// (set) Token: 0x06005C34 RID: 23604 RVA: 0x00031EEB File Offset: 0x000300EB
		public unsafe Action<int> StatusTrackAdded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_StatusTrackAdded);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_StatusTrackAdded), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D6E RID: 7534
		// (get) Token: 0x06005C35 RID: 23605 RVA: 0x00205604 File Offset: 0x00203804
		// (set) Token: 0x06005C36 RID: 23606 RVA: 0x00031F0A File Offset: 0x0003010A
		public unsafe Action<int> StatusTrackRemoved
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_StatusTrackRemoved);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_StatusTrackRemoved), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D6F RID: 7535
		// (get) Token: 0x06005C37 RID: 23607 RVA: 0x00205634 File Offset: 0x00203834
		// (set) Token: 0x06005C38 RID: 23608 RVA: 0x00031F29 File Offset: 0x00030129
		public unsafe Action<LocalizedString> DisplayNameChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_DisplayNameChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<LocalizedString>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_DisplayNameChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D70 RID: 7536
		// (get) Token: 0x06005C39 RID: 23609 RVA: 0x00205664 File Offset: 0x00203864
		// (set) Token: 0x06005C3A RID: 23610 RVA: 0x00031F48 File Offset: 0x00030148
		public unsafe AbstractConversation _startConversation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__startConversation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AbstractConversation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__startConversation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D71 RID: 7537
		// (get) Token: 0x06005C3B RID: 23611 RVA: 0x00205694 File Offset: 0x00203894
		// (set) Token: 0x06005C3C RID: 23612 RVA: 0x00031F67 File Offset: 0x00030167
		public unsafe float _delayBeforeBossFightStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__delayBeforeBossFightStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__delayBeforeBossFightStart)) = value;
			}
		}

		// Token: 0x17001D72 RID: 7538
		// (get) Token: 0x06005C3D RID: 23613 RVA: 0x002056BC File Offset: 0x002038BC
		// (set) Token: 0x06005C3E RID: 23614 RVA: 0x00031F82 File Offset: 0x00030182
		public unsafe GameObject _destroyObjectFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__destroyObjectFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__destroyObjectFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D73 RID: 7539
		// (get) Token: 0x06005C3F RID: 23615 RVA: 0x002056EC File Offset: 0x002038EC
		// (set) Token: 0x06005C40 RID: 23616 RVA: 0x00031FA1 File Offset: 0x000301A1
		public unsafe Transform _waterSourceSpawnerContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__waterSourceSpawnerContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__waterSourceSpawnerContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D74 RID: 7540
		// (get) Token: 0x06005C41 RID: 23617 RVA: 0x0020571C File Offset: 0x0020391C
		// (set) Token: 0x06005C42 RID: 23618 RVA: 0x00031FC0 File Offset: 0x000301C0
		public unsafe GameObject _waterSourcePrefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__waterSourcePrefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__waterSourcePrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D75 RID: 7541
		// (get) Token: 0x06005C43 RID: 23619 RVA: 0x0020574C File Offset: 0x0020394C
		// (set) Token: 0x06005C44 RID: 23620 RVA: 0x00031FDF File Offset: 0x000301DF
		public unsafe int _maxWaterSources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__maxWaterSources);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__maxWaterSources)) = value;
			}
		}

		// Token: 0x17001D76 RID: 7542
		// (get) Token: 0x06005C45 RID: 23621 RVA: 0x00205774 File Offset: 0x00203974
		// (set) Token: 0x06005C46 RID: 23622 RVA: 0x00031FFA File Offset: 0x000301FA
		public unsafe float _waterSourceSpawnInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__waterSourceSpawnInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__waterSourceSpawnInterval)) = value;
			}
		}

		// Token: 0x17001D77 RID: 7543
		// (get) Token: 0x06005C47 RID: 23623 RVA: 0x0020579C File Offset: 0x0020399C
		// (set) Token: 0x06005C48 RID: 23624 RVA: 0x00032015 File Offset: 0x00030215
		public unsafe Transform _tarrSpawnerContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__tarrSpawnerContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__tarrSpawnerContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D78 RID: 7544
		// (get) Token: 0x06005C49 RID: 23625 RVA: 0x002057CC File Offset: 0x002039CC
		// (set) Token: 0x06005C4A RID: 23626 RVA: 0x00032034 File Offset: 0x00030234
		public unsafe GameObject _tarrGrowthPrefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__tarrGrowthPrefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__tarrGrowthPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D79 RID: 7545
		// (get) Token: 0x06005C4B RID: 23627 RVA: 0x002057FC File Offset: 0x002039FC
		// (set) Token: 0x06005C4C RID: 23628 RVA: 0x00032053 File Offset: 0x00030253
		public unsafe SlimeDefinition _tarrDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__tarrDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__tarrDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D7A RID: 7546
		// (get) Token: 0x06005C4D RID: 23629 RVA: 0x0020582C File Offset: 0x00203A2C
		// (set) Token: 0x06005C4E RID: 23630 RVA: 0x00032072 File Offset: 0x00030272
		public unsafe int _slimeSpawnCountRangeMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__slimeSpawnCountRangeMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__slimeSpawnCountRangeMin)) = value;
			}
		}

		// Token: 0x17001D7B RID: 7547
		// (get) Token: 0x06005C4F RID: 23631 RVA: 0x00205854 File Offset: 0x00203A54
		// (set) Token: 0x06005C50 RID: 23632 RVA: 0x0003208D File Offset: 0x0003028D
		public unsafe int _slimeSpawnCountRangeMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__slimeSpawnCountRangeMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__slimeSpawnCountRangeMax)) = value;
			}
		}

		// Token: 0x17001D7C RID: 7548
		// (get) Token: 0x06005C51 RID: 23633 RVA: 0x0020587C File Offset: 0x00203A7C
		// (set) Token: 0x06005C52 RID: 23634 RVA: 0x000320A8 File Offset: 0x000302A8
		public unsafe Il2CppReferenceArray<GameObject> _weatherObjectPrefabs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__weatherObjectPrefabs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__weatherObjectPrefabs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D7D RID: 7549
		// (get) Token: 0x06005C53 RID: 23635 RVA: 0x002058AC File Offset: 0x00203AAC
		// (set) Token: 0x06005C54 RID: 23636 RVA: 0x000320C7 File Offset: 0x000302C7
		public unsafe ActorVortexer.CycloneConfig _cycloneConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__cycloneConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActorVortexer.CycloneConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__cycloneConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D7E RID: 7550
		// (get) Token: 0x06005C55 RID: 23637 RVA: 0x002058DC File Offset: 0x00203ADC
		// (set) Token: 0x06005C56 RID: 23638 RVA: 0x000320E6 File Offset: 0x000302E6
		public unsafe float _minTornadoHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__minTornadoHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__minTornadoHeight)) = value;
			}
		}

		// Token: 0x17001D7F RID: 7551
		// (get) Token: 0x06005C57 RID: 23639 RVA: 0x00205904 File Offset: 0x00203B04
		// (set) Token: 0x06005C58 RID: 23640 RVA: 0x00032101 File Offset: 0x00030301
		public unsafe float _maxTornadoHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__maxTornadoHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__maxTornadoHeight)) = value;
			}
		}

		// Token: 0x17001D80 RID: 7552
		// (get) Token: 0x06005C59 RID: 23641 RVA: 0x0020592C File Offset: 0x00203B2C
		// (set) Token: 0x06005C5A RID: 23642 RVA: 0x0003211C File Offset: 0x0003031C
		public unsafe float _minTornadoSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__minTornadoSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__minTornadoSpeed)) = value;
			}
		}

		// Token: 0x17001D81 RID: 7553
		// (get) Token: 0x06005C5B RID: 23643 RVA: 0x00205954 File Offset: 0x00203B54
		// (set) Token: 0x06005C5C RID: 23644 RVA: 0x00032137 File Offset: 0x00030337
		public unsafe float _maxTornadoSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__maxTornadoSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__maxTornadoSpeed)) = value;
			}
		}

		// Token: 0x17001D82 RID: 7554
		// (get) Token: 0x06005C5D RID: 23645 RVA: 0x0020597C File Offset: 0x00203B7C
		// (set) Token: 0x06005C5E RID: 23646 RVA: 0x00032152 File Offset: 0x00030352
		public unsafe float _minTornadoDurationGameHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__minTornadoDurationGameHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__minTornadoDurationGameHours)) = value;
			}
		}

		// Token: 0x17001D83 RID: 7555
		// (get) Token: 0x06005C5F RID: 23647 RVA: 0x002059A4 File Offset: 0x00203BA4
		// (set) Token: 0x06005C60 RID: 23648 RVA: 0x0003216D File Offset: 0x0003036D
		public unsafe float _maxTornadoDurationGameHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__maxTornadoDurationGameHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__maxTornadoDurationGameHours)) = value;
			}
		}

		// Token: 0x17001D84 RID: 7556
		// (get) Token: 0x06005C61 RID: 23649 RVA: 0x002059CC File Offset: 0x00203BCC
		// (set) Token: 0x06005C62 RID: 23650 RVA: 0x00032188 File Offset: 0x00030388
		public unsafe int _tarrDestroyedPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__tarrDestroyedPoints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__tarrDestroyedPoints)) = value;
			}
		}

		// Token: 0x17001D85 RID: 7557
		// (get) Token: 0x06005C63 RID: 23651 RVA: 0x002059F4 File Offset: 0x00203BF4
		// (set) Token: 0x06005C64 RID: 23652 RVA: 0x000321A3 File Offset: 0x000303A3
		public unsafe int _growthDestroyedPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__growthDestroyedPoints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__growthDestroyedPoints)) = value;
			}
		}

		// Token: 0x17001D86 RID: 7558
		// (get) Token: 0x06005C65 RID: 23653 RVA: 0x00205A1C File Offset: 0x00203C1C
		// (set) Token: 0x06005C66 RID: 23654 RVA: 0x000321BE File Offset: 0x000303BE
		public unsafe int _maxTarrLimit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__maxTarrLimit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__maxTarrLimit)) = value;
			}
		}

		// Token: 0x17001D87 RID: 7559
		// (get) Token: 0x06005C67 RID: 23655 RVA: 0x00205A44 File Offset: 0x00203C44
		// (set) Token: 0x06005C68 RID: 23656 RVA: 0x000321D9 File Offset: 0x000303D9
		public unsafe StaticGameEvent _fightCompleteGameEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightCompleteGameEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StaticGameEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightCompleteGameEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D88 RID: 7560
		// (get) Token: 0x06005C69 RID: 23657 RVA: 0x00205A74 File Offset: 0x00203C74
		// (set) Token: 0x06005C6A RID: 23658 RVA: 0x000321F8 File Offset: 0x000303F8
		public unsafe StaticGameEvent _fightFailedGameEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightFailedGameEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StaticGameEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightFailedGameEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D89 RID: 7561
		// (get) Token: 0x06005C6B RID: 23659 RVA: 0x00205AA4 File Offset: 0x00203CA4
		// (set) Token: 0x06005C6C RID: 23660 RVA: 0x00032217 File Offset: 0x00030417
		public unsafe float _pointsDisabledAfterPhaseTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__pointsDisabledAfterPhaseTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__pointsDisabledAfterPhaseTime)) = value;
			}
		}

		// Token: 0x17001D8A RID: 7562
		// (get) Token: 0x06005C6D RID: 23661 RVA: 0x00205ACC File Offset: 0x00203CCC
		// (set) Token: 0x06005C6E RID: 23662 RVA: 0x00032232 File Offset: 0x00030432
		public unsafe SECTR_AudioCue _fightIntroMusic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightIntroMusic);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightIntroMusic), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D8B RID: 7563
		// (get) Token: 0x06005C6F RID: 23663 RVA: 0x00205AFC File Offset: 0x00203CFC
		// (set) Token: 0x06005C70 RID: 23664 RVA: 0x00032251 File Offset: 0x00030451
		public unsafe MusicDefinition _postFightVictoryMusic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightVictoryMusic);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MusicDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightVictoryMusic), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D8C RID: 7564
		// (get) Token: 0x06005C71 RID: 23665 RVA: 0x00205B2C File Offset: 0x00203D2C
		// (set) Token: 0x06005C72 RID: 23666 RVA: 0x00032270 File Offset: 0x00030470
		public unsafe AbstractConversation _postFightConversation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightConversation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AbstractConversation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightConversation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D8D RID: 7565
		// (get) Token: 0x06005C73 RID: 23667 RVA: 0x00205B5C File Offset: 0x00203D5C
		// (set) Token: 0x06005C74 RID: 23668 RVA: 0x0003228F File Offset: 0x0003048F
		public unsafe CompositeQueryComponent _postFightDeathCondition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightDeathCondition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompositeQueryComponent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightDeathCondition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D8E RID: 7566
		// (get) Token: 0x06005C75 RID: 23669 RVA: 0x00205B8C File Offset: 0x00203D8C
		// (set) Token: 0x06005C76 RID: 23670 RVA: 0x000322AE File Offset: 0x000304AE
		public unsafe EventDirector _eventDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__eventDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__eventDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D8F RID: 7567
		// (get) Token: 0x06005C77 RID: 23671 RVA: 0x00205BBC File Offset: 0x00203DBC
		// (set) Token: 0x06005C78 RID: 23672 RVA: 0x000322CD File Offset: 0x000304CD
		public unsafe Il2CppReferenceArray<BossFightPhase> _phases
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__phases);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<BossFightPhase>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__phases), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D90 RID: 7568
		// (get) Token: 0x06005C79 RID: 23673 RVA: 0x00205BEC File Offset: 0x00203DEC
		// (set) Token: 0x06005C7A RID: 23674 RVA: 0x000322EC File Offset: 0x000304EC
		public unsafe UnityEvent _fightStartEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightStartEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightStartEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D91 RID: 7569
		// (get) Token: 0x06005C7B RID: 23675 RVA: 0x00205C1C File Offset: 0x00203E1C
		// (set) Token: 0x06005C7C RID: 23676 RVA: 0x0003230B File Offset: 0x0003050B
		public unsafe UnityEvent _fightCompleteEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightCompleteEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightCompleteEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D92 RID: 7570
		// (get) Token: 0x06005C7D RID: 23677 RVA: 0x00205C4C File Offset: 0x00203E4C
		// (set) Token: 0x06005C7E RID: 23678 RVA: 0x0003232A File Offset: 0x0003052A
		public unsafe float _fightCompleteDelayedEventDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightCompleteDelayedEventDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightCompleteDelayedEventDelay)) = value;
			}
		}

		// Token: 0x17001D93 RID: 7571
		// (get) Token: 0x06005C7F RID: 23679 RVA: 0x00205C74 File Offset: 0x00203E74
		// (set) Token: 0x06005C80 RID: 23680 RVA: 0x00032345 File Offset: 0x00030545
		public unsafe UnityEvent _fightCompleteDelayedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightCompleteDelayedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightCompleteDelayedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D94 RID: 7572
		// (get) Token: 0x06005C81 RID: 23681 RVA: 0x00205CA4 File Offset: 0x00203EA4
		// (set) Token: 0x06005C82 RID: 23682 RVA: 0x00032364 File Offset: 0x00030564
		public unsafe UnityEvent _postFightConversationEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightConversationEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightConversationEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D95 RID: 7573
		// (get) Token: 0x06005C83 RID: 23683 RVA: 0x00205CD4 File Offset: 0x00203ED4
		// (set) Token: 0x06005C84 RID: 23684 RVA: 0x00032383 File Offset: 0x00030583
		public unsafe UnityEvent _postFightDeathFailsafeEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightDeathFailsafeEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightDeathFailsafeEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D96 RID: 7574
		// (get) Token: 0x06005C85 RID: 23685 RVA: 0x00205D04 File Offset: 0x00203F04
		// (set) Token: 0x06005C86 RID: 23686 RVA: 0x000323A2 File Offset: 0x000305A2
		public unsafe UnityEvent _postFightPostGigiConvoFailsafeEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightPostGigiConvoFailsafeEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__postFightPostGigiConvoFailsafeEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D97 RID: 7575
		// (get) Token: 0x06005C87 RID: 23687 RVA: 0x00205D34 File Offset: 0x00203F34
		// (set) Token: 0x06005C88 RID: 23688 RVA: 0x000323C1 File Offset: 0x000305C1
		public unsafe DamageSourceDefinition _fightStartDestroySlimesDamageSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightStartDestroySlimesDamageSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DamageSourceDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__fightStartDestroySlimesDamageSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D98 RID: 7576
		// (get) Token: 0x06005C89 RID: 23689 RVA: 0x00205D64 File Offset: 0x00203F64
		// (set) Token: 0x06005C8A RID: 23690 RVA: 0x000323E0 File Offset: 0x000305E0
		public unsafe TimedEventDirector _timedEventDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__timedEventDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimedEventDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__timedEventDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D99 RID: 7577
		// (get) Token: 0x06005C8B RID: 23691 RVA: 0x00205D94 File Offset: 0x00203F94
		// (set) Token: 0x06005C8C RID: 23692 RVA: 0x000323FF File Offset: 0x000305FF
		public unsafe CoreRoomController _coreRoomController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__coreRoomController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CoreRoomController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__coreRoomController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D9A RID: 7578
		// (get) Token: 0x06005C8D RID: 23693 RVA: 0x00205DC4 File Offset: 0x00203FC4
		// (set) Token: 0x06005C8E RID: 23694 RVA: 0x0003241E File Offset: 0x0003061E
		public unsafe CellDirector _cellDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__cellDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CellDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__cellDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D9B RID: 7579
		// (get) Token: 0x06005C8F RID: 23695 RVA: 0x00205DF4 File Offset: 0x00203FF4
		// (set) Token: 0x06005C90 RID: 23696 RVA: 0x0003243D File Offset: 0x0003063D
		public unsafe PlayerState _playerState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__playerState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__playerState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D9C RID: 7580
		// (get) Token: 0x06005C91 RID: 23697 RVA: 0x00205E24 File Offset: 0x00204024
		// (set) Token: 0x06005C92 RID: 23698 RVA: 0x0003245C File Offset: 0x0003065C
		public unsafe VacuumItem _vacuumItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__vacuumItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VacuumItem>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__vacuumItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D9D RID: 7581
		// (get) Token: 0x06005C93 RID: 23699 RVA: 0x00205E54 File Offset: 0x00204054
		// (set) Token: 0x06005C94 RID: 23700 RVA: 0x0003247B File Offset: 0x0003067B
		public unsafe BossStatusTrack _healthStatus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__healthStatus);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BossStatusTrack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__healthStatus), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D9E RID: 7582
		// (get) Token: 0x06005C95 RID: 23701 RVA: 0x00205E84 File Offset: 0x00204084
		// (set) Token: 0x06005C96 RID: 23702 RVA: 0x0003249A File Offset: 0x0003069A
		public unsafe BossStatusTrack _shieldStatus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__shieldStatus);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BossStatusTrack>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__shieldStatus), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001D9F RID: 7583
		// (get) Token: 0x06005C97 RID: 23703 RVA: 0x00205EB4 File Offset: 0x002040B4
		// (set) Token: 0x06005C98 RID: 23704 RVA: 0x000324B9 File Offset: 0x000306B9
		public unsafe MusicController _musicController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__musicController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MusicController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__musicController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DA0 RID: 7584
		// (get) Token: 0x06005C99 RID: 23705 RVA: 0x00205EE4 File Offset: 0x002040E4
		// (set) Token: 0x06005C9A RID: 23706 RVA: 0x000324D8 File Offset: 0x000306D8
		public unsafe Il2CppReferenceArray<AmmoSlot> _playerAmmoBackup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__playerAmmoBackup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AmmoSlot>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__playerAmmoBackup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DA1 RID: 7585
		// (get) Token: 0x06005C9B RID: 23707 RVA: 0x00205F14 File Offset: 0x00204114
		// (set) Token: 0x06005C9C RID: 23708 RVA: 0x000324F7 File Offset: 0x000306F7
		public unsafe int _currentPhase
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__currentPhase);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__currentPhase)) = value;
			}
		}

		// Token: 0x17001DA2 RID: 7586
		// (get) Token: 0x06005C9D RID: 23709 RVA: 0x00205F3C File Offset: 0x0020413C
		// (set) Token: 0x06005C9E RID: 23710 RVA: 0x00032512 File Offset: 0x00030712
		public unsafe int _currentPhaseScore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__currentPhaseScore);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__currentPhaseScore)) = value;
			}
		}

		// Token: 0x17001DA3 RID: 7587
		// (get) Token: 0x06005C9F RID: 23711 RVA: 0x00205F64 File Offset: 0x00204164
		// (set) Token: 0x06005CA0 RID: 23712 RVA: 0x0003252D File Offset: 0x0003072D
		public unsafe int _currentTotalScore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__currentTotalScore);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__currentTotalScore)) = value;
			}
		}

		// Token: 0x17001DA4 RID: 7588
		// (get) Token: 0x06005CA1 RID: 23713 RVA: 0x00205F8C File Offset: 0x0020418C
		// (set) Token: 0x06005CA2 RID: 23714 RVA: 0x00032548 File Offset: 0x00030748
		public unsafe bool _bossFightIsActive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__bossFightIsActive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__bossFightIsActive)) = value;
			}
		}

		// Token: 0x17001DA5 RID: 7589
		// (get) Token: 0x06005CA3 RID: 23715 RVA: 0x00205FB4 File Offset: 0x002041B4
		// (set) Token: 0x06005CA4 RID: 23716 RVA: 0x00032563 File Offset: 0x00030763
		public unsafe bool _bossPhasesStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__bossPhasesStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__bossPhasesStarted)) = value;
			}
		}

		// Token: 0x17001DA6 RID: 7590
		// (get) Token: 0x06005CA5 RID: 23717 RVA: 0x00205FDC File Offset: 0x002041DC
		// (set) Token: 0x06005CA6 RID: 23718 RVA: 0x0003257E File Offset: 0x0003077E
		public unsafe bool _pointCollectionDisabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__pointCollectionDisabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__pointCollectionDisabled)) = value;
			}
		}

		// Token: 0x17001DA7 RID: 7591
		// (get) Token: 0x06005CA7 RID: 23719 RVA: 0x00206004 File Offset: 0x00204204
		// (set) Token: 0x06005CA8 RID: 23720 RVA: 0x00032599 File Offset: 0x00030799
		public unsafe double _nextWeatherSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextWeatherSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextWeatherSpawnTime)) = value;
			}
		}

		// Token: 0x17001DA8 RID: 7592
		// (get) Token: 0x06005CA9 RID: 23721 RVA: 0x0020602C File Offset: 0x0020422C
		// (set) Token: 0x06005CAA RID: 23722 RVA: 0x000325B4 File Offset: 0x000307B4
		public unsafe double _nextWaterSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextWaterSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextWaterSpawnTime)) = value;
			}
		}

		// Token: 0x17001DA9 RID: 7593
		// (get) Token: 0x06005CAB RID: 23723 RVA: 0x00206054 File Offset: 0x00204254
		// (set) Token: 0x06005CAC RID: 23724 RVA: 0x000325CF File Offset: 0x000307CF
		public unsafe double _nextGrowthSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextGrowthSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextGrowthSpawnTime)) = value;
			}
		}

		// Token: 0x17001DAA RID: 7594
		// (get) Token: 0x06005CAD RID: 23725 RVA: 0x0020607C File Offset: 0x0020427C
		// (set) Token: 0x06005CAE RID: 23726 RVA: 0x000325EA File Offset: 0x000307EA
		public unsafe double _nextSlimeSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextSlimeSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextSlimeSpawnTime)) = value;
			}
		}

		// Token: 0x17001DAB RID: 7595
		// (get) Token: 0x06005CAF RID: 23727 RVA: 0x002060A4 File Offset: 0x002042A4
		// (set) Token: 0x06005CB0 RID: 23728 RVA: 0x00032605 File Offset: 0x00030805
		public unsafe double _nextTarrCheckTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextTarrCheckTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextTarrCheckTime)) = value;
			}
		}

		// Token: 0x17001DAC RID: 7596
		// (get) Token: 0x06005CB1 RID: 23729 RVA: 0x002060CC File Offset: 0x002042CC
		// (set) Token: 0x06005CB2 RID: 23730 RVA: 0x00032620 File Offset: 0x00030820
		public unsafe List<GameObject> _weatherObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__weatherObjects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__weatherObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DAD RID: 7597
		// (get) Token: 0x06005CB3 RID: 23731 RVA: 0x002060FC File Offset: 0x002042FC
		// (set) Token: 0x06005CB4 RID: 23732 RVA: 0x0003263F File Offset: 0x0003083F
		public unsafe Il2CppReferenceArray<Transform> _nextGrowthSpawnOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextGrowthSpawnOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Transform>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__nextGrowthSpawnOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DAE RID: 7598
		// (get) Token: 0x06005CB5 RID: 23733 RVA: 0x0020612C File Offset: 0x0020432C
		// (set) Token: 0x06005CB6 RID: 23734 RVA: 0x0003265E File Offset: 0x0003085E
		public unsafe Action<Transform> TarrSpawnedAtLocation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_TarrSpawnedAtLocation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Transform>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_TarrSpawnedAtLocation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DAF RID: 7599
		// (get) Token: 0x06005CB7 RID: 23735 RVA: 0x0020615C File Offset: 0x0020435C
		// (set) Token: 0x06005CB8 RID: 23736 RVA: 0x0003267D File Offset: 0x0003087D
		public unsafe Action<Il2CppReferenceArray<Transform>> SpawnLocationOptionsGenerated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_SpawnLocationOptionsGenerated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Il2CppReferenceArray<Transform>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_SpawnLocationOptionsGenerated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DB0 RID: 7600
		// (get) Token: 0x06005CB9 RID: 23737 RVA: 0x0020618C File Offset: 0x0020438C
		// (set) Token: 0x06005CBA RID: 23738 RVA: 0x0003269C File Offset: 0x0003089C
		public unsafe Action<Transform, bool> TarrGrowthDestroyed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_TarrGrowthDestroyed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Transform, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr_TarrGrowthDestroyed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DB1 RID: 7601
		// (get) Token: 0x06005CBB RID: 23739 RVA: 0x002061BC File Offset: 0x002043BC
		// (set) Token: 0x06005CBC RID: 23740 RVA: 0x000326BB File Offset: 0x000308BB
		public unsafe List<DirectedSlimeSpawner> _activeSlimeSpawners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__activeSlimeSpawners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DirectedSlimeSpawner>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__activeSlimeSpawners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DB2 RID: 7602
		// (get) Token: 0x06005CBD RID: 23741 RVA: 0x002061EC File Offset: 0x002043EC
		// (set) Token: 0x06005CBE RID: 23742 RVA: 0x000326DA File Offset: 0x000308DA
		public unsafe static float PRUNE_TARR_INTERVAL
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_PRUNE_TARR_INTERVAL, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_PRUNE_TARR_INTERVAL, (void*)(&value));
			}
		}

		// Token: 0x17001DB3 RID: 7603
		// (get) Token: 0x06005CBF RID: 23743 RVA: 0x00206208 File Offset: 0x00204408
		// (set) Token: 0x06005CC0 RID: 23744 RVA: 0x000326E8 File Offset: 0x000308E8
		public unsafe static float EXPEL_SLIMES_INTERVAL
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_EXPEL_SLIMES_INTERVAL, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_EXPEL_SLIMES_INTERVAL, (void*)(&value));
			}
		}

		// Token: 0x17001DB4 RID: 7604
		// (get) Token: 0x06005CC1 RID: 23745 RVA: 0x00206224 File Offset: 0x00204424
		// (set) Token: 0x06005CC2 RID: 23746 RVA: 0x000326F6 File Offset: 0x000308F6
		public unsafe LocalizedString _currentDisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__currentDisplayName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__currentDisplayName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DB5 RID: 7605
		// (get) Token: 0x06005CC3 RID: 23747 RVA: 0x00206254 File Offset: 0x00204454
		// (set) Token: 0x06005CC4 RID: 23748 RVA: 0x00032715 File Offset: 0x00030915
		public unsafe List<GameObject> _localSlimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__localSlimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__localSlimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DB6 RID: 7606
		// (get) Token: 0x06005CC5 RID: 23749 RVA: 0x00206284 File Offset: 0x00204484
		// (set) Token: 0x06005CC6 RID: 23750 RVA: 0x00032734 File Offset: 0x00030934
		public unsafe List<Transform> _localAvailableSpawnPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__localAvailableSpawnPoints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Transform>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__localAvailableSpawnPoints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DB7 RID: 7607
		// (get) Token: 0x06005CC7 RID: 23751 RVA: 0x002062B4 File Offset: 0x002044B4
		// (set) Token: 0x06005CC8 RID: 23752 RVA: 0x00032753 File Offset: 0x00030953
		public unsafe static float MIN_PLAYER_GROWTH_SPAWN_DISTANCE_SQR
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_MIN_PLAYER_GROWTH_SPAWN_DISTANCE_SQR, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_MIN_PLAYER_GROWTH_SPAWN_DISTANCE_SQR, (void*)(&value));
			}
		}

		// Token: 0x17001DB8 RID: 7608
		// (get) Token: 0x06005CC9 RID: 23753 RVA: 0x002062D0 File Offset: 0x002044D0
		// (set) Token: 0x06005CCA RID: 23754 RVA: 0x00032761 File Offset: 0x00030961
		public unsafe static float MIN_RANGE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_MIN_RANGE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_MIN_RANGE, (void*)(&value));
			}
		}

		// Token: 0x17001DB9 RID: 7609
		// (get) Token: 0x06005CCB RID: 23755 RVA: 0x002062EC File Offset: 0x002044EC
		// (set) Token: 0x06005CCC RID: 23756 RVA: 0x0003276F File Offset: 0x0003096F
		public unsafe static float MAX_RANGE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_MAX_RANGE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_MAX_RANGE, (void*)(&value));
			}
		}

		// Token: 0x17001DBA RID: 7610
		// (get) Token: 0x06005CCD RID: 23757 RVA: 0x00206308 File Offset: 0x00204508
		// (set) Token: 0x06005CCE RID: 23758 RVA: 0x0003277D File Offset: 0x0003097D
		public unsafe static float CLEAR_RADIUS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_CLEAR_RADIUS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_CLEAR_RADIUS, (void*)(&value));
			}
		}

		// Token: 0x17001DBB RID: 7611
		// (get) Token: 0x06005CCF RID: 23759 RVA: 0x00206324 File Offset: 0x00204524
		// (set) Token: 0x06005CD0 RID: 23760 RVA: 0x0003278B File Offset: 0x0003098B
		public unsafe static float VERTICAL_OFFSET
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_VERTICAL_OFFSET, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_VERTICAL_OFFSET, (void*)(&value));
			}
		}

		// Token: 0x17001DBC RID: 7612
		// (get) Token: 0x06005CD1 RID: 23761 RVA: 0x00206340 File Offset: 0x00204540
		// (set) Token: 0x06005CD2 RID: 23762 RVA: 0x00032799 File Offset: 0x00030999
		public unsafe static float SURFACE_CHECK_DIST
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_SURFACE_CHECK_DIST, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_SURFACE_CHECK_DIST, (void*)(&value));
			}
		}

		// Token: 0x17001DBD RID: 7613
		// (get) Token: 0x06005CD3 RID: 23763 RVA: 0x0020635C File Offset: 0x0020455C
		// (set) Token: 0x06005CD4 RID: 23764 RVA: 0x000327A7 File Offset: 0x000309A7
		public unsafe static float GROUND_CLEARANCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_GROUND_CLEARANCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_GROUND_CLEARANCE, (void*)(&value));
			}
		}

		// Token: 0x17001DBE RID: 7614
		// (get) Token: 0x06005CD5 RID: 23765 RVA: 0x00206378 File Offset: 0x00204578
		// (set) Token: 0x06005CD6 RID: 23766 RVA: 0x000327B5 File Offset: 0x000309B5
		public unsafe static int MAX_FIND_ATTEMPTS
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_MAX_FIND_ATTEMPTS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_MAX_FIND_ATTEMPTS, (void*)(&value));
			}
		}

		// Token: 0x17001DBF RID: 7615
		// (get) Token: 0x06005CD7 RID: 23767 RVA: 0x00206394 File Offset: 0x00204594
		// (set) Token: 0x06005CD8 RID: 23768 RVA: 0x000327C3 File Offset: 0x000309C3
		public unsafe Il2CppReferenceArray<Collider> _localOverlapColliders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__localOverlapColliders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Collider>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController.NativeFieldInfoPtr__localOverlapColliders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DC0 RID: 7616
		// (get) Token: 0x06005CD9 RID: 23769 RVA: 0x002063C4 File Offset: 0x002045C4
		// (set) Token: 0x06005CDA RID: 23770 RVA: 0x000327E2 File Offset: 0x000309E2
		public unsafe static int CLEAR_LAYER_MASK
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(BossFightController.NativeFieldInfoPtr_CLEAR_LAYER_MASK, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BossFightController.NativeFieldInfoPtr_CLEAR_LAYER_MASK, (void*)(&value));
			}
		}

		// Token: 0x04003C54 RID: 15444
		private static readonly IntPtr NativeFieldInfoPtr_StatusTrackAdded;

		// Token: 0x04003C55 RID: 15445
		private static readonly IntPtr NativeFieldInfoPtr_StatusTrackRemoved;

		// Token: 0x04003C56 RID: 15446
		private static readonly IntPtr NativeFieldInfoPtr_DisplayNameChanged;

		// Token: 0x04003C57 RID: 15447
		private static readonly IntPtr NativeFieldInfoPtr__startConversation;

		// Token: 0x04003C58 RID: 15448
		private static readonly IntPtr NativeFieldInfoPtr__delayBeforeBossFightStart;

		// Token: 0x04003C59 RID: 15449
		private static readonly IntPtr NativeFieldInfoPtr__destroyObjectFX;

		// Token: 0x04003C5A RID: 15450
		private static readonly IntPtr NativeFieldInfoPtr__waterSourceSpawnerContainer;

		// Token: 0x04003C5B RID: 15451
		private static readonly IntPtr NativeFieldInfoPtr__waterSourcePrefab;

		// Token: 0x04003C5C RID: 15452
		private static readonly IntPtr NativeFieldInfoPtr__maxWaterSources;

		// Token: 0x04003C5D RID: 15453
		private static readonly IntPtr NativeFieldInfoPtr__waterSourceSpawnInterval;

		// Token: 0x04003C5E RID: 15454
		private static readonly IntPtr NativeFieldInfoPtr__tarrSpawnerContainer;

		// Token: 0x04003C5F RID: 15455
		private static readonly IntPtr NativeFieldInfoPtr__tarrGrowthPrefab;

		// Token: 0x04003C60 RID: 15456
		private static readonly IntPtr NativeFieldInfoPtr__tarrDefinition;

		// Token: 0x04003C61 RID: 15457
		private static readonly IntPtr NativeFieldInfoPtr__slimeSpawnCountRangeMin;

		// Token: 0x04003C62 RID: 15458
		private static readonly IntPtr NativeFieldInfoPtr__slimeSpawnCountRangeMax;

		// Token: 0x04003C63 RID: 15459
		private static readonly IntPtr NativeFieldInfoPtr__weatherObjectPrefabs;

		// Token: 0x04003C64 RID: 15460
		private static readonly IntPtr NativeFieldInfoPtr__cycloneConfig;

		// Token: 0x04003C65 RID: 15461
		private static readonly IntPtr NativeFieldInfoPtr__minTornadoHeight;

		// Token: 0x04003C66 RID: 15462
		private static readonly IntPtr NativeFieldInfoPtr__maxTornadoHeight;

		// Token: 0x04003C67 RID: 15463
		private static readonly IntPtr NativeFieldInfoPtr__minTornadoSpeed;

		// Token: 0x04003C68 RID: 15464
		private static readonly IntPtr NativeFieldInfoPtr__maxTornadoSpeed;

		// Token: 0x04003C69 RID: 15465
		private static readonly IntPtr NativeFieldInfoPtr__minTornadoDurationGameHours;

		// Token: 0x04003C6A RID: 15466
		private static readonly IntPtr NativeFieldInfoPtr__maxTornadoDurationGameHours;

		// Token: 0x04003C6B RID: 15467
		private static readonly IntPtr NativeFieldInfoPtr__tarrDestroyedPoints;

		// Token: 0x04003C6C RID: 15468
		private static readonly IntPtr NativeFieldInfoPtr__growthDestroyedPoints;

		// Token: 0x04003C6D RID: 15469
		private static readonly IntPtr NativeFieldInfoPtr__maxTarrLimit;

		// Token: 0x04003C6E RID: 15470
		private static readonly IntPtr NativeFieldInfoPtr__fightCompleteGameEvent;

		// Token: 0x04003C6F RID: 15471
		private static readonly IntPtr NativeFieldInfoPtr__fightFailedGameEvent;

		// Token: 0x04003C70 RID: 15472
		private static readonly IntPtr NativeFieldInfoPtr__pointsDisabledAfterPhaseTime;

		// Token: 0x04003C71 RID: 15473
		private static readonly IntPtr NativeFieldInfoPtr__fightIntroMusic;

		// Token: 0x04003C72 RID: 15474
		private static readonly IntPtr NativeFieldInfoPtr__postFightVictoryMusic;

		// Token: 0x04003C73 RID: 15475
		private static readonly IntPtr NativeFieldInfoPtr__postFightConversation;

		// Token: 0x04003C74 RID: 15476
		private static readonly IntPtr NativeFieldInfoPtr__postFightDeathCondition;

		// Token: 0x04003C75 RID: 15477
		private static readonly IntPtr NativeFieldInfoPtr__eventDirector;

		// Token: 0x04003C76 RID: 15478
		private static readonly IntPtr NativeFieldInfoPtr__phases;

		// Token: 0x04003C77 RID: 15479
		private static readonly IntPtr NativeFieldInfoPtr__fightStartEvent;

		// Token: 0x04003C78 RID: 15480
		private static readonly IntPtr NativeFieldInfoPtr__fightCompleteEvent;

		// Token: 0x04003C79 RID: 15481
		private static readonly IntPtr NativeFieldInfoPtr__fightCompleteDelayedEventDelay;

		// Token: 0x04003C7A RID: 15482
		private static readonly IntPtr NativeFieldInfoPtr__fightCompleteDelayedEvent;

		// Token: 0x04003C7B RID: 15483
		private static readonly IntPtr NativeFieldInfoPtr__postFightConversationEvent;

		// Token: 0x04003C7C RID: 15484
		private static readonly IntPtr NativeFieldInfoPtr__postFightDeathFailsafeEvent;

		// Token: 0x04003C7D RID: 15485
		private static readonly IntPtr NativeFieldInfoPtr__postFightPostGigiConvoFailsafeEvent;

		// Token: 0x04003C7E RID: 15486
		private static readonly IntPtr NativeFieldInfoPtr__fightStartDestroySlimesDamageSource;

		// Token: 0x04003C7F RID: 15487
		private static readonly IntPtr NativeFieldInfoPtr__timedEventDirector;

		// Token: 0x04003C80 RID: 15488
		private static readonly IntPtr NativeFieldInfoPtr__coreRoomController;

		// Token: 0x04003C81 RID: 15489
		private static readonly IntPtr NativeFieldInfoPtr__cellDirector;

		// Token: 0x04003C82 RID: 15490
		private static readonly IntPtr NativeFieldInfoPtr__playerState;

		// Token: 0x04003C83 RID: 15491
		private static readonly IntPtr NativeFieldInfoPtr__vacuumItem;

		// Token: 0x04003C84 RID: 15492
		private static readonly IntPtr NativeFieldInfoPtr__healthStatus;

		// Token: 0x04003C85 RID: 15493
		private static readonly IntPtr NativeFieldInfoPtr__shieldStatus;

		// Token: 0x04003C86 RID: 15494
		private static readonly IntPtr NativeFieldInfoPtr__musicController;

		// Token: 0x04003C87 RID: 15495
		private static readonly IntPtr NativeFieldInfoPtr__playerAmmoBackup;

		// Token: 0x04003C88 RID: 15496
		private static readonly IntPtr NativeFieldInfoPtr__currentPhase;

		// Token: 0x04003C89 RID: 15497
		private static readonly IntPtr NativeFieldInfoPtr__currentPhaseScore;

		// Token: 0x04003C8A RID: 15498
		private static readonly IntPtr NativeFieldInfoPtr__currentTotalScore;

		// Token: 0x04003C8B RID: 15499
		private static readonly IntPtr NativeFieldInfoPtr__bossFightIsActive;

		// Token: 0x04003C8C RID: 15500
		private static readonly IntPtr NativeFieldInfoPtr__bossPhasesStarted;

		// Token: 0x04003C8D RID: 15501
		private static readonly IntPtr NativeFieldInfoPtr__pointCollectionDisabled;

		// Token: 0x04003C8E RID: 15502
		private static readonly IntPtr NativeFieldInfoPtr__nextWeatherSpawnTime;

		// Token: 0x04003C8F RID: 15503
		private static readonly IntPtr NativeFieldInfoPtr__nextWaterSpawnTime;

		// Token: 0x04003C90 RID: 15504
		private static readonly IntPtr NativeFieldInfoPtr__nextGrowthSpawnTime;

		// Token: 0x04003C91 RID: 15505
		private static readonly IntPtr NativeFieldInfoPtr__nextSlimeSpawnTime;

		// Token: 0x04003C92 RID: 15506
		private static readonly IntPtr NativeFieldInfoPtr__nextTarrCheckTime;

		// Token: 0x04003C93 RID: 15507
		private static readonly IntPtr NativeFieldInfoPtr__weatherObjects;

		// Token: 0x04003C94 RID: 15508
		private static readonly IntPtr NativeFieldInfoPtr__nextGrowthSpawnOptions;

		// Token: 0x04003C95 RID: 15509
		private static readonly IntPtr NativeFieldInfoPtr_TarrSpawnedAtLocation;

		// Token: 0x04003C96 RID: 15510
		private static readonly IntPtr NativeFieldInfoPtr_SpawnLocationOptionsGenerated;

		// Token: 0x04003C97 RID: 15511
		private static readonly IntPtr NativeFieldInfoPtr_TarrGrowthDestroyed;

		// Token: 0x04003C98 RID: 15512
		private static readonly IntPtr NativeFieldInfoPtr__activeSlimeSpawners;

		// Token: 0x04003C99 RID: 15513
		private static readonly IntPtr NativeFieldInfoPtr_PRUNE_TARR_INTERVAL;

		// Token: 0x04003C9A RID: 15514
		private static readonly IntPtr NativeFieldInfoPtr_EXPEL_SLIMES_INTERVAL;

		// Token: 0x04003C9B RID: 15515
		private static readonly IntPtr NativeFieldInfoPtr__currentDisplayName;

		// Token: 0x04003C9C RID: 15516
		private static readonly IntPtr NativeFieldInfoPtr__localSlimes;

		// Token: 0x04003C9D RID: 15517
		private static readonly IntPtr NativeFieldInfoPtr__localAvailableSpawnPoints;

		// Token: 0x04003C9E RID: 15518
		private static readonly IntPtr NativeFieldInfoPtr_MIN_PLAYER_GROWTH_SPAWN_DISTANCE_SQR;

		// Token: 0x04003C9F RID: 15519
		private static readonly IntPtr NativeFieldInfoPtr_MIN_RANGE;

		// Token: 0x04003CA0 RID: 15520
		private static readonly IntPtr NativeFieldInfoPtr_MAX_RANGE;

		// Token: 0x04003CA1 RID: 15521
		private static readonly IntPtr NativeFieldInfoPtr_CLEAR_RADIUS;

		// Token: 0x04003CA2 RID: 15522
		private static readonly IntPtr NativeFieldInfoPtr_VERTICAL_OFFSET;

		// Token: 0x04003CA3 RID: 15523
		private static readonly IntPtr NativeFieldInfoPtr_SURFACE_CHECK_DIST;

		// Token: 0x04003CA4 RID: 15524
		private static readonly IntPtr NativeFieldInfoPtr_GROUND_CLEARANCE;

		// Token: 0x04003CA5 RID: 15525
		private static readonly IntPtr NativeFieldInfoPtr_MAX_FIND_ATTEMPTS;

		// Token: 0x04003CA6 RID: 15526
		private static readonly IntPtr NativeFieldInfoPtr__localOverlapColliders;

		// Token: 0x04003CA7 RID: 15527
		private static readonly IntPtr NativeFieldInfoPtr_CLEAR_LAYER_MASK;

		// Token: 0x04003CA8 RID: 15528
		private static readonly IntPtr NativeMethodInfoPtr_add_StatusTrackAdded_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

		// Token: 0x04003CA9 RID: 15529
		private static readonly IntPtr NativeMethodInfoPtr_remove_StatusTrackAdded_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

		// Token: 0x04003CAA RID: 15530
		private static readonly IntPtr NativeMethodInfoPtr_add_StatusTrackRemoved_Public_Virtual_Final_New_add_Void_Action_1_Int32_0;

		// Token: 0x04003CAB RID: 15531
		private static readonly IntPtr NativeMethodInfoPtr_remove_StatusTrackRemoved_Public_Virtual_Final_New_rem_Void_Action_1_Int32_0;

		// Token: 0x04003CAC RID: 15532
		private static readonly IntPtr NativeMethodInfoPtr_add_DisplayNameChanged_Public_Virtual_Final_New_add_Void_Action_1_LocalizedString_0;

		// Token: 0x04003CAD RID: 15533
		private static readonly IntPtr NativeMethodInfoPtr_remove_DisplayNameChanged_Public_Virtual_Final_New_rem_Void_Action_1_LocalizedString_0;

		// Token: 0x04003CAE RID: 15534
		private static readonly IntPtr NativeMethodInfoPtr_add_TarrSpawnedAtLocation_Public_add_Void_Action_1_Transform_0;

		// Token: 0x04003CAF RID: 15535
		private static readonly IntPtr NativeMethodInfoPtr_remove_TarrSpawnedAtLocation_Public_rem_Void_Action_1_Transform_0;

		// Token: 0x04003CB0 RID: 15536
		private static readonly IntPtr NativeMethodInfoPtr_add_SpawnLocationOptionsGenerated_Public_add_Void_Action_1_Il2CppReferenceArray_1_Transform_0;

		// Token: 0x04003CB1 RID: 15537
		private static readonly IntPtr NativeMethodInfoPtr_remove_SpawnLocationOptionsGenerated_Public_rem_Void_Action_1_Il2CppReferenceArray_1_Transform_0;

		// Token: 0x04003CB2 RID: 15538
		private static readonly IntPtr NativeMethodInfoPtr_add_TarrGrowthDestroyed_Public_add_Void_Action_2_Transform_Boolean_0;

		// Token: 0x04003CB3 RID: 15539
		private static readonly IntPtr NativeMethodInfoPtr_remove_TarrGrowthDestroyed_Public_rem_Void_Action_2_Transform_Boolean_0;

		// Token: 0x04003CB4 RID: 15540
		private static readonly IntPtr NativeMethodInfoPtr_IsFightActive_Public_Static_Boolean_0;

		// Token: 0x04003CB5 RID: 15541
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Void_0;

		// Token: 0x04003CB6 RID: 15542
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Virtual_Void_0;

		// Token: 0x04003CB7 RID: 15543
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04003CB8 RID: 15544
		private static readonly IntPtr NativeMethodInfoPtr_TryToStartFight_Public_Void_IConversation_0;

		// Token: 0x04003CB9 RID: 15545
		private static readonly IntPtr NativeMethodInfoPtr_SendBossSequenceInitiatedAnalyticsEvent_Private_Void_0;

		// Token: 0x04003CBA RID: 15546
		private static readonly IntPtr NativeMethodInfoPtr_GetTotalPointsToWin_Private_Int32_0;

		// Token: 0x04003CBB RID: 15547
		private static readonly IntPtr NativeMethodInfoPtr_StartPhases_Private_Void_0;

		// Token: 0x04003CBC RID: 15548
		private static readonly IntPtr NativeMethodInfoPtr_StartPhase_Private_Void_Int32_0;

		// Token: 0x04003CBD RID: 15549
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0;

		// Token: 0x04003CBE RID: 15550
		private static readonly IntPtr NativeMethodInfoPtr_TarrDestroyed_Public_Void_0;

		// Token: 0x04003CBF RID: 15551
		private static readonly IntPtr NativeMethodInfoPtr_TarrGrowthDestroyedPositive_Public_Void_GameObject_0;

		// Token: 0x04003CC0 RID: 15552
		private static readonly IntPtr NativeMethodInfoPtr_TarrGrowthDestroyedNegative_Public_Void_GameObject_0;

		// Token: 0x04003CC1 RID: 15553
		private static readonly IntPtr NativeMethodInfoPtr_AddPoints_Private_Void_Int32_0;

		// Token: 0x04003CC2 RID: 15554
		private static readonly IntPtr NativeMethodInfoPtr_OnEnablePointsAfterDelay_Private_Void_0;

		// Token: 0x04003CC3 RID: 15555
		private static readonly IntPtr NativeMethodInfoPtr_SetProgressBarMax_Public_Void_Single_0;

		// Token: 0x04003CC4 RID: 15556
		private static readonly IntPtr NativeMethodInfoPtr_SetProgressBarCurrent_Public_Void_Single_0;

		// Token: 0x04003CC5 RID: 15557
		private static readonly IntPtr NativeMethodInfoPtr_PauseSlimeSpawning_Public_Void_Single_0;

		// Token: 0x04003CC6 RID: 15558
		private static readonly IntPtr NativeMethodInfoPtr_PruneTarr_Private_Void_0;

		// Token: 0x04003CC7 RID: 15559
		private static readonly IntPtr NativeMethodInfoPtr_CompleteFight_Private_Void_0;

		// Token: 0x04003CC8 RID: 15560
		private static readonly IntPtr NativeMethodInfoPtr_OnFightCompleteAfterDelay_Private_Void_0;

		// Token: 0x04003CC9 RID: 15561
		private static readonly IntPtr NativeMethodInfoPtr_ExpelAmmo_Private_IEnumerator_0;

		// Token: 0x04003CCA RID: 15562
		private static readonly IntPtr NativeMethodInfoPtr_CopyAndClearAmmo_Private_Il2CppReferenceArray_1_AmmoSlot_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x04003CCB RID: 15563
		private static readonly IntPtr NativeMethodInfoPtr_ResetFight_Public_Void_Boolean_0;

		// Token: 0x04003CCC RID: 15564
		private static readonly IntPtr NativeMethodInfoPtr_SendBossSequenceCompletedAnalyticsEvent_Private_Void_Boolean_Int32_0;

		// Token: 0x04003CCD RID: 15565
		private static readonly IntPtr NativeMethodInfoPtr_SpawnRandomWaterSource_Private_Void_0;

		// Token: 0x04003CCE RID: 15566
		private static readonly IntPtr NativeMethodInfoPtr_ShowGigiDialogCallout_Public_Void_CharacterCalloutPopupEntry_0;

		// Token: 0x04003CCF RID: 15567
		private static readonly IntPtr NativeMethodInfoPtr_GenerateNextGrowthSpawnOptions_Private_Void_0;

		// Token: 0x04003CD0 RID: 15568
		private static readonly IntPtr NativeMethodInfoPtr_SpawnRandomTarrGrowth_Private_Void_0;

		// Token: 0x04003CD1 RID: 15569
		private static readonly IntPtr NativeMethodInfoPtr_SpawnFromRandomSlimeSpawner_Private_Void_0;

		// Token: 0x04003CD2 RID: 15570
		private static readonly IntPtr NativeMethodInfoPtr_SpawnRandomWeather_Private_Void_0;

		// Token: 0x04003CD3 RID: 15571
		private static readonly IntPtr NativeMethodInfoPtr_SpawnRandomAroundPlayer_Private_GameObject_GameObject_0;

		// Token: 0x04003CD4 RID: 15572
		private static readonly IntPtr NativeMethodInfoPtr_GetRandomSpawnPosition_Private_Boolean_byref_Vector3_byref_Quaternion_Single_0;

		// Token: 0x04003CD5 RID: 15573
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x04003CD6 RID: 15574
		private static readonly IntPtr NativeMethodInfoPtr_get_StatusTrackCount_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04003CD7 RID: 15575
		private static readonly IntPtr NativeMethodInfoPtr_GetStatusTrack_Public_Virtual_Final_New_BossStatusTrack_Int32_0;

		// Token: 0x04003CD8 RID: 15576
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001358 RID: 4952
		[ObfuscatedName("MonomiPark.SlimeRancher.World.BossFightController+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601645B RID: 91227 RVA: 0x00555020 File Offset: 0x00553220
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<BossFightController.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BossFightController.__c>.NativeClassPtr);
				BossFightController.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController.__c>.NativeClassPtr, "<>9");
				BossFightController.__c.NativeFieldInfoPtr___9__90_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController.__c>.NativeClassPtr, "<>9__90_0");
				BossFightController.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController.__c>.NativeClassPtr, 100675378);
				BossFightController.__c.NativeMethodInfoPtr__GetTotalPointsToWin_b__90_0_Internal_Int32_BossFightPhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController.__c>.NativeClassPtr, 100675379);
			}

			// Token: 0x0601645C RID: 91228 RVA: 0x0055509C File Offset: 0x0055329C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossFightController.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601645D RID: 91229 RVA: 0x005550D8 File Offset: 0x005532D8
			[CallerCount(0)]
			public unsafe int _GetTotalPointsToWin_b__90_0(BossFightPhase phase)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(phase));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController.__c.NativeMethodInfoPtr__GetTotalPointsToWin_b__90_0_Internal_Int32_BossFightPhase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601645E RID: 91230 RVA: 0x000BD43C File Offset: 0x000BB63C
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007381 RID: 29569
			// (get) Token: 0x0601645F RID: 91231 RVA: 0x0055512C File Offset: 0x0055332C
			// (set) Token: 0x06016460 RID: 91232 RVA: 0x000BD445 File Offset: 0x000BB645
			public unsafe static BossFightController.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BossFightController.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BossFightController.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BossFightController.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007382 RID: 29570
			// (get) Token: 0x06016461 RID: 91233 RVA: 0x00555154 File Offset: 0x00553354
			// (set) Token: 0x06016462 RID: 91234 RVA: 0x000BD457 File Offset: 0x000BB657
			public unsafe static Func<BossFightPhase, int> __9__90_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BossFightController.__c.NativeFieldInfoPtr___9__90_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BossFightPhase, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BossFightController.__c.NativeFieldInfoPtr___9__90_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E7F6 RID: 59382
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E7F7 RID: 59383
			private static readonly IntPtr NativeFieldInfoPtr___9__90_0;

			// Token: 0x0400E7F8 RID: 59384
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E7F9 RID: 59385
			private static readonly IntPtr NativeMethodInfoPtr__GetTotalPointsToWin_b__90_0_Internal_Int32_BossFightPhase_0;
		}

		// Token: 0x02001359 RID: 4953
		[ObfuscatedName("MonomiPark.SlimeRancher.World.BossFightController+<ExpelAmmo>d__106")]
		public sealed class _ExpelAmmo_d__106 : Il2CppSystem.Object
		{
			// Token: 0x06016463 RID: 91235 RVA: 0x0055517C File Offset: 0x0055337C
			// Note: this type is marked as 'beforefieldinit'.
			static _ExpelAmmo_d__106()
			{
				Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BossFightController>.NativeClassPtr, "<ExpelAmmo>d__106");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr);
				BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, "<>1__state");
				BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, "<>2__current");
				BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, "<>4__this");
				BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, "<>7__wrap1");
				BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, "<>7__wrap2");
				BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr__t_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, "<t>5__4");
				BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr__j_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, "<j>5__5");
				BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, 100675380);
				BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, 100675381);
				BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, 100675382);
				BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, 100675383);
				BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, 100675384);
				BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr, 100675385);
			}

			// Token: 0x06016464 RID: 91236 RVA: 0x005552AC File Offset: 0x005534AC
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ExpelAmmo_d__106(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BossFightController._ExpelAmmo_d__106>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016465 RID: 91237 RVA: 0x005552F4 File Offset: 0x005534F4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016466 RID: 91238 RVA: 0x00555328 File Offset: 0x00553528
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138207, XrefRangeEnd = 138218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700738A RID: 29578
			// (get) Token: 0x06016467 RID: 91239 RVA: 0x00555364 File Offset: 0x00553564
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06016468 RID: 91240 RVA: 0x005553A4 File Offset: 0x005535A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 138218, XrefRangeEnd = 138223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700738B RID: 29579
			// (get) Token: 0x06016469 RID: 91241 RVA: 0x005553D8 File Offset: 0x005535D8
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BossFightController._ExpelAmmo_d__106.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601646A RID: 91242 RVA: 0x000BD469 File Offset: 0x000BB669
			public _ExpelAmmo_d__106(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007383 RID: 29571
			// (get) Token: 0x0601646B RID: 91243 RVA: 0x00555418 File Offset: 0x00553618
			// (set) Token: 0x0601646C RID: 91244 RVA: 0x000BD472 File Offset: 0x000BB672
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17007384 RID: 29572
			// (get) Token: 0x0601646D RID: 91245 RVA: 0x00555440 File Offset: 0x00553640
			// (set) Token: 0x0601646E RID: 91246 RVA: 0x000BD48D File Offset: 0x000BB68D
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007385 RID: 29573
			// (get) Token: 0x0601646F RID: 91247 RVA: 0x00555470 File Offset: 0x00553670
			// (set) Token: 0x06016470 RID: 91248 RVA: 0x000BD4AC File Offset: 0x000BB6AC
			public unsafe BossFightController __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BossFightController>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007386 RID: 29574
			// (get) Token: 0x06016471 RID: 91249 RVA: 0x005554A0 File Offset: 0x005536A0
			// (set) Token: 0x06016472 RID: 91250 RVA: 0x000BD4CB File Offset: 0x000BB6CB
			public unsafe Il2CppReferenceArray<AmmoSlot> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AmmoSlot>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007387 RID: 29575
			// (get) Token: 0x06016473 RID: 91251 RVA: 0x005554D0 File Offset: 0x005536D0
			// (set) Token: 0x06016474 RID: 91252 RVA: 0x000BD4EA File Offset: 0x000BB6EA
			public unsafe int __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___7__wrap2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr___7__wrap2)) = value;
				}
			}

			// Token: 0x17007388 RID: 29576
			// (get) Token: 0x06016475 RID: 91253 RVA: 0x005554F8 File Offset: 0x005536F8
			// (set) Token: 0x06016476 RID: 91254 RVA: 0x000BD505 File Offset: 0x000BB705
			public unsafe AmmoSlot _t_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr__t_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoSlot>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr__t_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007389 RID: 29577
			// (get) Token: 0x06016477 RID: 91255 RVA: 0x00555528 File Offset: 0x00553728
			// (set) Token: 0x06016478 RID: 91256 RVA: 0x000BD524 File Offset: 0x000BB724
			public unsafe int _j_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr__j_5__5);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BossFightController._ExpelAmmo_d__106.NativeFieldInfoPtr__j_5__5)) = value;
				}
			}

			// Token: 0x0400E7FA RID: 59386
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400E7FB RID: 59387
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400E7FC RID: 59388
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400E7FD RID: 59389
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400E7FE RID: 59390
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x0400E7FF RID: 59391
			private static readonly IntPtr NativeFieldInfoPtr__t_5__4;

			// Token: 0x0400E800 RID: 59392
			private static readonly IntPtr NativeFieldInfoPtr__j_5__5;

			// Token: 0x0400E801 RID: 59393
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400E802 RID: 59394
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E803 RID: 59395
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400E804 RID: 59396
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400E805 RID: 59397
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E806 RID: 59398
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
