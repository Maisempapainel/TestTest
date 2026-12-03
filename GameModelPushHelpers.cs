using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.UnitPropertySystem;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x0200037D RID: 893
	public static class GameModelPushHelpers : Object
	{
		// Token: 0x06004EBE RID: 20158 RVA: 0x001DB5E0 File Offset: 0x001D97E0
		// Note: this type is marked as 'beforefieldinit'.
		static GameModelPushHelpers()
		{
			Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GameModelPushHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr);
			GameModelPushHelpers.NativeMethodInfoPtr_PushGame_Public_Static_Void_ActorIdProvider_ISaveReferenceTranslation_GameV11_GameModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674111);
			GameModelPushHelpers.NativeMethodInfoPtr_PushRanch_Private_Static_Void_GameModel_RanchV03_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674112);
			GameModelPushHelpers.NativeMethodInfoPtr_PushLandPlot_Private_Static_Void_GameModel_LandPlotV02_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674113);
			GameModelPushHelpers.NativeMethodInfoPtr_PushWorldGlobal_Private_Static_Void_GameModel_WorldV09_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674114);
			GameModelPushHelpers.NativeMethodInfoPtr_PushWorldItems_Private_Static_Void_GameModel_WorldV09_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674115);
			GameModelPushHelpers.NativeMethodInfoPtr_PushResourceNodes_Private_Static_Void_GameModel_Dictionary_2_String_ResourceNodeV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674116);
			GameModelPushHelpers.NativeMethodInfoPtr_PushSpawnTimes_Private_Static_Void_GameModel_Dictionary_2_Vector3V01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674117);
			GameModelPushHelpers.NativeMethodInfoPtr_PushTriggerTimes_Private_Static_Void_GameModel_Dictionary_2_Vector3V01_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674118);
			GameModelPushHelpers.NativeMethodInfoPtr_PushAnimalSpawnTimes_Private_Static_Void_GameModel_Dictionary_2_Vector3V01_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674119);
			GameModelPushHelpers.NativeMethodInfoPtr_PushGordos_Private_Static_Void_GameModel_Dictionary_2_String_GordoV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674120);
			GameModelPushHelpers.NativeMethodInfoPtr_PushPlacedGadgets_Private_Static_Void_GameModel_List_1_PlacedGadgetV07_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674121);
			GameModelPushHelpers.NativeMethodInfoPtr_PushTreasurePods_Private_Static_Void_GameModel_Dictionary_2_String_TreasurePodV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674122);
			GameModelPushHelpers.NativeMethodInfoPtr_PushSwitches_Private_Static_Void_GameModel_Dictionary_2_String_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674123);
			GameModelPushHelpers.NativeMethodInfoPtr_PushSanctuaryRooms_Private_Static_Void_GameModel_Dictionary_2_String_SanctuaryRoomV02_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674124);
			GameModelPushHelpers.NativeMethodInfoPtr_PushSprinkleCanisters_Private_Static_Void_GameModel_Dictionary_2_String_SprinkleCanisterV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674125);
			GameModelPushHelpers.NativeMethodInfoPtr_PushDecoSpawner_Private_Static_Void_GameModel_DecoSpawnerV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674126);
			GameModelPushHelpers.NativeMethodInfoPtr_PushCaretaker_Private_Static_Void_GameModel_CaretakerV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674127);
			GameModelPushHelpers.NativeMethodInfoPtr_PushPuzzleSlotsFilled_Private_Static_Void_GameModel_Dictionary_2_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674128);
			GameModelPushHelpers.NativeMethodInfoPtr_PushPlortDepositorAmounts_Private_Static_Void_GameModel_Dictionary_2_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674129);
			GameModelPushHelpers.NativeMethodInfoPtr_PushInitialDynamicObjectsSpawned_Private_Static_Void_GameModel_Dictionary_2_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674130);
			GameModelPushHelpers.NativeMethodInfoPtr_PushResearchDrones_Private_Static_Void_GameModel_Dictionary_2_String_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674131);
			GameModelPushHelpers.NativeMethodInfoPtr_PushStabilizingFieldSpawners_Private_Static_Void_GameModel_Dictionary_2_String_StabilizingFieldSpawnerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674132);
			GameModelPushHelpers.NativeMethodInfoPtr_PushPrismaBarriers_Private_Static_Void_GameModel_Dictionary_2_String_PrismaBarrierV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674133);
			GameModelPushHelpers.NativeMethodInfoPtr_PushGadget_Private_Static_Void_GameModel_PlacedGadgetV07_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674134);
			GameModelPushHelpers.NativeMethodInfoPtr_AmmoDataToSlots_Public_Static_Il2CppReferenceArray_1_AmmoSlot_List_1_AmmoDataV02_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674135);
			GameModelPushHelpers.NativeMethodInfoPtr_PushPlayer_Private_Static_Void_GameModel_PlayerV12_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674136);
			GameModelPushHelpers.NativeMethodInfoPtr_PushActors_Private_Static_Void_GameModel_List_1_ActorDataV04_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674137);
			GameModelPushHelpers.NativeMethodInfoPtr_PushActorData_Private_Static_Void_GameModel_ActorDataV04_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674138);
			GameModelPushHelpers.NativeMethodInfoPtr_PushPedia_Private_Static_Void_GameModel_PediaV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674139);
			GameModelPushHelpers.NativeMethodInfoPtr_PushGameSettings_Private_Static_Void_GameModel_ILoadReferenceTranslation_GameSettingsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674140);
			GameModelPushHelpers.NativeMethodInfoPtr_PushAppearances_Private_Static_Void_GameModel_AppearancesV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674141);
			GameModelPushHelpers.NativeMethodInfoPtr_PushSecretStyle_Private_Static_Void_GameModel_SecretStyleDiscoveriesV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674142);
			GameModelPushHelpers.NativeMethodInfoPtr_PushEventRecord_Private_Static_Void_GameModel_EventRecordV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674143);
			GameModelPushHelpers.NativeMethodInfoPtr_PushWeather_Private_Static_Void_GameModel_WeatherV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674144);
			GameModelPushHelpers.NativeMethodInfoPtr_PushDisruptions_Private_Static_Void_GameModel_PrismaDisruptionsV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674145);
			GameModelPushHelpers.NativeMethodInfoPtr_PushDrones_Private_Static_Void_GameModel_DroneV02_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674146);
			GameModelPushHelpers.NativeMethodInfoPtr_PushMetaGameData_Private_Static_Void_MetaGameDirectorModel_MetaGameDirectorDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674147);
			GameModelPushHelpers.NativeMethodInfoPtr_PushRadiantSlimes_Private_Static_Void_RadiantSlimesModel_RadiantSlimesV03_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, 100674148);
		}

		// Token: 0x06004EBF RID: 20159 RVA: 0x001DB908 File Offset: 0x001D9B08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126478, XrefRangeEnd = 126546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushGame(ActorIdProvider actorIdProvider, ISaveReferenceTranslation saveReferenceTranslation, GameV11 gameState, GameModel gameModel)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorIdProvider);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gameState);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushGame_Public_Static_Void_ActorIdProvider_ISaveReferenceTranslation_GameV11_GameModel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EC0 RID: 20160 RVA: 0x001DB974 File Offset: 0x001D9B74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126581, RefRangeEnd = 126582, XrefRangeStart = 126546, XrefRangeEnd = 126581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushRanch(GameModel gameModel, RanchV03 ranch, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranch);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushRanch_Private_Static_Void_GameModel_RanchV03_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EC1 RID: 20161 RVA: 0x001DB9D0 File Offset: 0x001D9BD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126634, RefRangeEnd = 126635, XrefRangeStart = 126582, XrefRangeEnd = 126634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushLandPlot(GameModel gameModel, LandPlotV02 plotData, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(plotData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushLandPlot_Private_Static_Void_GameModel_LandPlotV02_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EC2 RID: 20162 RVA: 0x001DBA2C File Offset: 0x001D9C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126635, XrefRangeEnd = 126639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushWorldGlobal(GameModel gameModel, WorldV09 world, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(world);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushWorldGlobal_Private_Static_Void_GameModel_WorldV09_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EC3 RID: 20163 RVA: 0x001DBA88 File Offset: 0x001D9C88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126662, RefRangeEnd = 126663, XrefRangeStart = 126639, XrefRangeEnd = 126662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushWorldItems(GameModel gameModel, WorldV09 world, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(world);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushWorldItems_Private_Static_Void_GameModel_WorldV09_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EC4 RID: 20164 RVA: 0x001DBAE4 File Offset: 0x001D9CE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126699, RefRangeEnd = 126700, XrefRangeStart = 126663, XrefRangeEnd = 126699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushResourceNodes(GameModel gameModel, Dictionary<string, ResourceNodeV01> worldResourceNodes, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(worldResourceNodes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushResourceNodes_Private_Static_Void_GameModel_Dictionary_2_String_ResourceNodeV01_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EC5 RID: 20165 RVA: 0x001DBB40 File Offset: 0x001D9D40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126718, RefRangeEnd = 126719, XrefRangeStart = 126700, XrefRangeEnd = 126718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushSpawnTimes(GameModel gameModel, Dictionary<Vector3V01, ResourceWaterV01> resourceSpawnerWater)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resourceSpawnerWater);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushSpawnTimes_Private_Static_Void_GameModel_Dictionary_2_Vector3V01_ResourceWaterV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EC6 RID: 20166 RVA: 0x001DBB88 File Offset: 0x001D9D88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126736, RefRangeEnd = 126737, XrefRangeStart = 126719, XrefRangeEnd = 126736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushTriggerTimes(GameModel gameModel, Dictionary<Vector3V01, double> spawnerTriggerTimes)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawnerTriggerTimes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushTriggerTimes_Private_Static_Void_GameModel_Dictionary_2_Vector3V01_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EC7 RID: 20167 RVA: 0x001DBBD0 File Offset: 0x001D9DD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126754, RefRangeEnd = 126755, XrefRangeStart = 126737, XrefRangeEnd = 126754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushAnimalSpawnTimes(GameModel gameModel, Dictionary<Vector3V01, double> animalSpawnerTimes)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(animalSpawnerTimes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushAnimalSpawnTimes_Private_Static_Void_GameModel_Dictionary_2_Vector3V01_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EC8 RID: 20168 RVA: 0x001DBC18 File Offset: 0x001D9E18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126773, RefRangeEnd = 126774, XrefRangeStart = 126755, XrefRangeEnd = 126773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushGordos(GameModel gameModel, Dictionary<string, GordoV01> gordos, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gordos);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushGordos_Private_Static_Void_GameModel_Dictionary_2_String_GordoV01_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EC9 RID: 20169 RVA: 0x001DBC74 File Offset: 0x001D9E74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126789, RefRangeEnd = 126790, XrefRangeStart = 126774, XrefRangeEnd = 126789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushPlacedGadgets(GameModel gameModel, List<PlacedGadgetV07> placedGadgets, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(placedGadgets);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushPlacedGadgets_Private_Static_Void_GameModel_List_1_PlacedGadgetV07_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ECA RID: 20170 RVA: 0x001DBCD0 File Offset: 0x001D9ED0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126808, RefRangeEnd = 126809, XrefRangeStart = 126790, XrefRangeEnd = 126808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushTreasurePods(GameModel gameModel, Dictionary<string, TreasurePodV01> treasurePods, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(treasurePods);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushTreasurePods_Private_Static_Void_GameModel_Dictionary_2_String_TreasurePodV01_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ECB RID: 20171 RVA: 0x001DBD2C File Offset: 0x001D9F2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126826, RefRangeEnd = 126827, XrefRangeStart = 126809, XrefRangeEnd = 126826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushSwitches(GameModel gameModel, Dictionary<string, SwitchHandler.State> switches)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(switches);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushSwitches_Private_Static_Void_GameModel_Dictionary_2_String_State_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ECC RID: 20172 RVA: 0x001DBD74 File Offset: 0x001D9F74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126845, RefRangeEnd = 126846, XrefRangeStart = 126827, XrefRangeEnd = 126845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushSanctuaryRooms(GameModel gameModel, Dictionary<string, SanctuaryRoomV02> sanctuaryRooms, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sanctuaryRooms);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushSanctuaryRooms_Private_Static_Void_GameModel_Dictionary_2_String_SanctuaryRoomV02_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ECD RID: 20173 RVA: 0x001DBDD0 File Offset: 0x001D9FD0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126866, RefRangeEnd = 126867, XrefRangeStart = 126846, XrefRangeEnd = 126866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushSprinkleCanisters(GameModel gameModel, Dictionary<string, SprinkleCanisterV01> sprinkleCanisters, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprinkleCanisters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushSprinkleCanisters_Private_Static_Void_GameModel_Dictionary_2_String_SprinkleCanisterV01_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ECE RID: 20174 RVA: 0x001DBE2C File Offset: 0x001DA02C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126867, XrefRangeEnd = 126871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushDecoSpawner(GameModel gameModel, DecoSpawnerV01 decoSpawner, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decoSpawner);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushDecoSpawner_Private_Static_Void_GameModel_DecoSpawnerV01_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ECF RID: 20175 RVA: 0x001DBE88 File Offset: 0x001DA088
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126871, XrefRangeEnd = 126875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushCaretaker(GameModel gameModel, CaretakerV02 caretakerData)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(caretakerData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushCaretaker_Private_Static_Void_GameModel_CaretakerV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ED0 RID: 20176 RVA: 0x001DBED0 File Offset: 0x001DA0D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126892, RefRangeEnd = 126893, XrefRangeStart = 126875, XrefRangeEnd = 126892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushPuzzleSlotsFilled(GameModel gameModel, Dictionary<string, bool> puzzleSlotsFilled)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(puzzleSlotsFilled);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushPuzzleSlotsFilled_Private_Static_Void_GameModel_Dictionary_2_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ED1 RID: 20177 RVA: 0x001DBF18 File Offset: 0x001DA118
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126910, RefRangeEnd = 126911, XrefRangeStart = 126893, XrefRangeEnd = 126910, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushPlortDepositorAmounts(GameModel gameModel, Dictionary<string, int> plortDepositorAmounts)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(plortDepositorAmounts);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushPlortDepositorAmounts_Private_Static_Void_GameModel_Dictionary_2_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ED2 RID: 20178 RVA: 0x001DBF60 File Offset: 0x001DA160
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126928, RefRangeEnd = 126929, XrefRangeStart = 126911, XrefRangeEnd = 126928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushInitialDynamicObjectsSpawned(GameModel gameModel, Dictionary<string, bool> initialDynamicObjectsSpawned)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(initialDynamicObjectsSpawned);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushInitialDynamicObjectsSpawned_Private_Static_Void_GameModel_Dictionary_2_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ED3 RID: 20179 RVA: 0x001DBFA8 File Offset: 0x001DA1A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126946, RefRangeEnd = 126947, XrefRangeStart = 126929, XrefRangeEnd = 126946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushResearchDrones(GameModel gameModel, Dictionary<string, ResearchDroneV01> researchDrones)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(researchDrones);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushResearchDrones_Private_Static_Void_GameModel_Dictionary_2_String_ResearchDroneV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ED4 RID: 20180 RVA: 0x001DBFF0 File Offset: 0x001DA1F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126966, RefRangeEnd = 126967, XrefRangeStart = 126947, XrefRangeEnd = 126966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushStabilizingFieldSpawners(GameModel gameModel, Dictionary<string, StabilizingFieldSpawnerV01> spawners)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawners);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushStabilizingFieldSpawners_Private_Static_Void_GameModel_Dictionary_2_String_StabilizingFieldSpawnerV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ED5 RID: 20181 RVA: 0x001DC038 File Offset: 0x001DA238
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126986, RefRangeEnd = 126987, XrefRangeStart = 126967, XrefRangeEnd = 126986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushPrismaBarriers(GameModel gameModel, Dictionary<string, PrismaBarrierV01> barriers)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(barriers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushPrismaBarriers_Private_Static_Void_GameModel_Dictionary_2_String_PrismaBarrierV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ED6 RID: 20182 RVA: 0x001DC080 File Offset: 0x001DA280
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 127012, RefRangeEnd = 127013, XrefRangeStart = 126987, XrefRangeEnd = 127012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushGadget(GameModel gameModel, PlacedGadgetV07 gadget, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushGadget_Private_Static_Void_GameModel_PlacedGadgetV07_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ED7 RID: 20183 RVA: 0x001DC0DC File Offset: 0x001DA2DC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 127060, RefRangeEnd = 127065, XrefRangeStart = 127013, XrefRangeEnd = 127060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<AmmoSlot> AmmoDataToSlots(List<AmmoDataV02> ammo, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(ammo);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_AmmoDataToSlots_Public_Static_Il2CppReferenceArray_1_AmmoSlot_List_1_AmmoDataV02_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<AmmoSlot>>(intPtr3) : null;
		}

		// Token: 0x06004ED8 RID: 20184 RVA: 0x001DC134 File Offset: 0x001DA334
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 127142, RefRangeEnd = 127143, XrefRangeStart = 127065, XrefRangeEnd = 127142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushPlayer(GameModel gameModel, PlayerV12 player, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(player);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushPlayer_Private_Static_Void_GameModel_PlayerV12_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004ED9 RID: 20185 RVA: 0x001DC190 File Offset: 0x001DA390
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 127158, RefRangeEnd = 127159, XrefRangeStart = 127143, XrefRangeEnd = 127158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushActors(GameModel gameModel, List<ActorDataV04> actors, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actors);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushActors_Private_Static_Void_GameModel_List_1_ActorDataV04_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EDA RID: 20186 RVA: 0x001DC1EC File Offset: 0x001DA3EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 127197, RefRangeEnd = 127198, XrefRangeStart = 127159, XrefRangeEnd = 127197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushActorData(GameModel gameModel, ActorDataV04 actorData, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actorData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushActorData_Private_Static_Void_GameModel_ActorDataV04_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EDB RID: 20187 RVA: 0x001DC248 File Offset: 0x001DA448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127198, XrefRangeEnd = 127225, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushPedia(GameModel gameModel, PediaV01 pedia, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pedia);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushPedia_Private_Static_Void_GameModel_PediaV01_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EDC RID: 20188 RVA: 0x001DC2A4 File Offset: 0x001DA4A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127225, XrefRangeEnd = 127227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushGameSettings(GameModel gameModel, ILoadReferenceTranslation loadReferenceTranslation, GameSettingsV01 gameSettings)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gameSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushGameSettings_Private_Static_Void_GameModel_ILoadReferenceTranslation_GameSettingsV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EDD RID: 20189 RVA: 0x001DC300 File Offset: 0x001DA500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127227, XrefRangeEnd = 127231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushAppearances(GameModel game, AppearancesV01 persistence, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(game);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushAppearances_Private_Static_Void_GameModel_AppearancesV01_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EDE RID: 20190 RVA: 0x001DC35C File Offset: 0x001DA55C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127231, XrefRangeEnd = 127235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushSecretStyle(GameModel game, SecretStyleDiscoveriesV01 persistence, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(game);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushSecretStyle_Private_Static_Void_GameModel_SecretStyleDiscoveriesV01_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EDF RID: 20191 RVA: 0x001DC3B8 File Offset: 0x001DA5B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127235, XrefRangeEnd = 127238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushEventRecord(GameModel gameModel, EventRecordV01 persistence)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushEventRecord_Private_Static_Void_GameModel_EventRecordV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EE0 RID: 20192 RVA: 0x001DC400 File Offset: 0x001DA600
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127238, XrefRangeEnd = 127242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushWeather(GameModel gameModel, WeatherV01 persistence, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushWeather_Private_Static_Void_GameModel_WeatherV01_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EE1 RID: 20193 RVA: 0x001DC45C File Offset: 0x001DA65C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127242, XrefRangeEnd = 127246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushDisruptions(GameModel gameModel, PrismaDisruptionsV01 persistence, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushDisruptions_Private_Static_Void_GameModel_PrismaDisruptionsV01_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EE2 RID: 20194 RVA: 0x001DC4B8 File Offset: 0x001DA6B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127246, XrefRangeEnd = 127250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushDrones(GameModel gameModel, DroneV02 persistence, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushDrones_Private_Static_Void_GameModel_DroneV02_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EE3 RID: 20195 RVA: 0x001DC514 File Offset: 0x001DA714
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127250, XrefRangeEnd = 127253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushMetaGameData(MetaGameDirectorModel gameModel, MetaGameDirectorDataV02 persistence)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushMetaGameData_Private_Static_Void_MetaGameDirectorModel_MetaGameDirectorDataV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EE4 RID: 20196 RVA: 0x001DC55C File Offset: 0x001DA75C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 127253, XrefRangeEnd = 127257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PushRadiantSlimes(RadiantSlimesModel radiantSlimesModel, RadiantSlimesV03 persistence, ILoadReferenceTranslation loadReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(radiantSlimesModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.NativeMethodInfoPtr_PushRadiantSlimes_Private_Static_Void_RadiantSlimesModel_RadiantSlimesV03_ILoadReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EE5 RID: 20197 RVA: 0x0002A7AF File Offset: 0x000289AF
		public GameModelPushHelpers(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003449 RID: 13385
		private static readonly IntPtr NativeMethodInfoPtr_PushGame_Public_Static_Void_ActorIdProvider_ISaveReferenceTranslation_GameV11_GameModel_0;

		// Token: 0x0400344A RID: 13386
		private static readonly IntPtr NativeMethodInfoPtr_PushRanch_Private_Static_Void_GameModel_RanchV03_ILoadReferenceTranslation_0;

		// Token: 0x0400344B RID: 13387
		private static readonly IntPtr NativeMethodInfoPtr_PushLandPlot_Private_Static_Void_GameModel_LandPlotV02_ILoadReferenceTranslation_0;

		// Token: 0x0400344C RID: 13388
		private static readonly IntPtr NativeMethodInfoPtr_PushWorldGlobal_Private_Static_Void_GameModel_WorldV09_ILoadReferenceTranslation_0;

		// Token: 0x0400344D RID: 13389
		private static readonly IntPtr NativeMethodInfoPtr_PushWorldItems_Private_Static_Void_GameModel_WorldV09_ILoadReferenceTranslation_0;

		// Token: 0x0400344E RID: 13390
		private static readonly IntPtr NativeMethodInfoPtr_PushResourceNodes_Private_Static_Void_GameModel_Dictionary_2_String_ResourceNodeV01_ILoadReferenceTranslation_0;

		// Token: 0x0400344F RID: 13391
		private static readonly IntPtr NativeMethodInfoPtr_PushSpawnTimes_Private_Static_Void_GameModel_Dictionary_2_Vector3V01_ResourceWaterV01_0;

		// Token: 0x04003450 RID: 13392
		private static readonly IntPtr NativeMethodInfoPtr_PushTriggerTimes_Private_Static_Void_GameModel_Dictionary_2_Vector3V01_Double_0;

		// Token: 0x04003451 RID: 13393
		private static readonly IntPtr NativeMethodInfoPtr_PushAnimalSpawnTimes_Private_Static_Void_GameModel_Dictionary_2_Vector3V01_Double_0;

		// Token: 0x04003452 RID: 13394
		private static readonly IntPtr NativeMethodInfoPtr_PushGordos_Private_Static_Void_GameModel_Dictionary_2_String_GordoV01_ILoadReferenceTranslation_0;

		// Token: 0x04003453 RID: 13395
		private static readonly IntPtr NativeMethodInfoPtr_PushPlacedGadgets_Private_Static_Void_GameModel_List_1_PlacedGadgetV07_ILoadReferenceTranslation_0;

		// Token: 0x04003454 RID: 13396
		private static readonly IntPtr NativeMethodInfoPtr_PushTreasurePods_Private_Static_Void_GameModel_Dictionary_2_String_TreasurePodV01_ILoadReferenceTranslation_0;

		// Token: 0x04003455 RID: 13397
		private static readonly IntPtr NativeMethodInfoPtr_PushSwitches_Private_Static_Void_GameModel_Dictionary_2_String_State_0;

		// Token: 0x04003456 RID: 13398
		private static readonly IntPtr NativeMethodInfoPtr_PushSanctuaryRooms_Private_Static_Void_GameModel_Dictionary_2_String_SanctuaryRoomV02_ILoadReferenceTranslation_0;

		// Token: 0x04003457 RID: 13399
		private static readonly IntPtr NativeMethodInfoPtr_PushSprinkleCanisters_Private_Static_Void_GameModel_Dictionary_2_String_SprinkleCanisterV01_ILoadReferenceTranslation_0;

		// Token: 0x04003458 RID: 13400
		private static readonly IntPtr NativeMethodInfoPtr_PushDecoSpawner_Private_Static_Void_GameModel_DecoSpawnerV01_ILoadReferenceTranslation_0;

		// Token: 0x04003459 RID: 13401
		private static readonly IntPtr NativeMethodInfoPtr_PushCaretaker_Private_Static_Void_GameModel_CaretakerV02_0;

		// Token: 0x0400345A RID: 13402
		private static readonly IntPtr NativeMethodInfoPtr_PushPuzzleSlotsFilled_Private_Static_Void_GameModel_Dictionary_2_String_Boolean_0;

		// Token: 0x0400345B RID: 13403
		private static readonly IntPtr NativeMethodInfoPtr_PushPlortDepositorAmounts_Private_Static_Void_GameModel_Dictionary_2_String_Int32_0;

		// Token: 0x0400345C RID: 13404
		private static readonly IntPtr NativeMethodInfoPtr_PushInitialDynamicObjectsSpawned_Private_Static_Void_GameModel_Dictionary_2_String_Boolean_0;

		// Token: 0x0400345D RID: 13405
		private static readonly IntPtr NativeMethodInfoPtr_PushResearchDrones_Private_Static_Void_GameModel_Dictionary_2_String_ResearchDroneV01_0;

		// Token: 0x0400345E RID: 13406
		private static readonly IntPtr NativeMethodInfoPtr_PushStabilizingFieldSpawners_Private_Static_Void_GameModel_Dictionary_2_String_StabilizingFieldSpawnerV01_0;

		// Token: 0x0400345F RID: 13407
		private static readonly IntPtr NativeMethodInfoPtr_PushPrismaBarriers_Private_Static_Void_GameModel_Dictionary_2_String_PrismaBarrierV01_0;

		// Token: 0x04003460 RID: 13408
		private static readonly IntPtr NativeMethodInfoPtr_PushGadget_Private_Static_Void_GameModel_PlacedGadgetV07_ILoadReferenceTranslation_0;

		// Token: 0x04003461 RID: 13409
		private static readonly IntPtr NativeMethodInfoPtr_AmmoDataToSlots_Public_Static_Il2CppReferenceArray_1_AmmoSlot_List_1_AmmoDataV02_ILoadReferenceTranslation_0;

		// Token: 0x04003462 RID: 13410
		private static readonly IntPtr NativeMethodInfoPtr_PushPlayer_Private_Static_Void_GameModel_PlayerV12_ILoadReferenceTranslation_0;

		// Token: 0x04003463 RID: 13411
		private static readonly IntPtr NativeMethodInfoPtr_PushActors_Private_Static_Void_GameModel_List_1_ActorDataV04_ILoadReferenceTranslation_0;

		// Token: 0x04003464 RID: 13412
		private static readonly IntPtr NativeMethodInfoPtr_PushActorData_Private_Static_Void_GameModel_ActorDataV04_ILoadReferenceTranslation_0;

		// Token: 0x04003465 RID: 13413
		private static readonly IntPtr NativeMethodInfoPtr_PushPedia_Private_Static_Void_GameModel_PediaV01_ILoadReferenceTranslation_0;

		// Token: 0x04003466 RID: 13414
		private static readonly IntPtr NativeMethodInfoPtr_PushGameSettings_Private_Static_Void_GameModel_ILoadReferenceTranslation_GameSettingsV01_0;

		// Token: 0x04003467 RID: 13415
		private static readonly IntPtr NativeMethodInfoPtr_PushAppearances_Private_Static_Void_GameModel_AppearancesV01_ILoadReferenceTranslation_0;

		// Token: 0x04003468 RID: 13416
		private static readonly IntPtr NativeMethodInfoPtr_PushSecretStyle_Private_Static_Void_GameModel_SecretStyleDiscoveriesV01_ILoadReferenceTranslation_0;

		// Token: 0x04003469 RID: 13417
		private static readonly IntPtr NativeMethodInfoPtr_PushEventRecord_Private_Static_Void_GameModel_EventRecordV01_0;

		// Token: 0x0400346A RID: 13418
		private static readonly IntPtr NativeMethodInfoPtr_PushWeather_Private_Static_Void_GameModel_WeatherV01_ILoadReferenceTranslation_0;

		// Token: 0x0400346B RID: 13419
		private static readonly IntPtr NativeMethodInfoPtr_PushDisruptions_Private_Static_Void_GameModel_PrismaDisruptionsV01_ILoadReferenceTranslation_0;

		// Token: 0x0400346C RID: 13420
		private static readonly IntPtr NativeMethodInfoPtr_PushDrones_Private_Static_Void_GameModel_DroneV02_ILoadReferenceTranslation_0;

		// Token: 0x0400346D RID: 13421
		private static readonly IntPtr NativeMethodInfoPtr_PushMetaGameData_Private_Static_Void_MetaGameDirectorModel_MetaGameDirectorDataV02_0;

		// Token: 0x0400346E RID: 13422
		private static readonly IntPtr NativeMethodInfoPtr_PushRadiantSlimes_Private_Static_Void_RadiantSlimesModel_RadiantSlimesV03_ILoadReferenceTranslation_0;

		// Token: 0x0200131A RID: 4890
		[ObfuscatedName("MonomiPark.SlimeRancher.GameModelPushHelpers+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060162B2 RID: 90802 RVA: 0x0054FEA4 File Offset: 0x0054E0A4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GameModelPushHelpers.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPushHelpers.__c>.NativeClassPtr);
				GameModelPushHelpers.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPushHelpers.__c>.NativeClassPtr, "<>9");
				GameModelPushHelpers.__c.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPushHelpers.__c>.NativeClassPtr, "<>9__2_0");
				GameModelPushHelpers.__c.NativeFieldInfoPtr___9__25_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPushHelpers.__c>.NativeClassPtr, "<>9__25_3");
				GameModelPushHelpers.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c>.NativeClassPtr, 100674150);
				GameModelPushHelpers.__c.NativeMethodInfoPtr__PushLandPlot_b__2_0_Internal_ActorId_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c>.NativeClassPtr, 100674151);
				GameModelPushHelpers.__c.NativeMethodInfoPtr__PushPlayer_b__25_3_Internal_Int32_KeyValuePair_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c>.NativeClassPtr, 100674152);
			}

			// Token: 0x060162B3 RID: 90803 RVA: 0x0054FF48 File Offset: 0x0054E148
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModelPushHelpers.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060162B4 RID: 90804 RVA: 0x0054FF84 File Offset: 0x0054E184
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ActorId _PushLandPlot_b__2_0(long v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c.NativeMethodInfoPtr__PushLandPlot_b__2_0_Internal_ActorId_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060162B5 RID: 90805 RVA: 0x0054FFD0 File Offset: 0x0054E1D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126443, XrefRangeEnd = 126444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _PushPlayer_b__25_3(KeyValuePair<int, int> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c.NativeMethodInfoPtr__PushPlayer_b__25_3_Internal_Int32_KeyValuePair_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060162B6 RID: 90806 RVA: 0x000BC827 File Offset: 0x000BAA27
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700731C RID: 29468
			// (get) Token: 0x060162B7 RID: 90807 RVA: 0x00550024 File Offset: 0x0054E224
			// (set) Token: 0x060162B8 RID: 90808 RVA: 0x000BC830 File Offset: 0x000BAA30
			public unsafe static GameModelPushHelpers.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModelPushHelpers.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameModelPushHelpers.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModelPushHelpers.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700731D RID: 29469
			// (get) Token: 0x060162B9 RID: 90809 RVA: 0x0055004C File Offset: 0x0054E24C
			// (set) Token: 0x060162BA RID: 90810 RVA: 0x000BC842 File Offset: 0x000BAA42
			public unsafe static Func<long, ActorId> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModelPushHelpers.__c.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<long, ActorId>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModelPushHelpers.__c.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700731E RID: 29470
			// (get) Token: 0x060162BB RID: 90811 RVA: 0x00550074 File Offset: 0x0054E274
			// (set) Token: 0x060162BC RID: 90812 RVA: 0x000BC854 File Offset: 0x000BAA54
			public unsafe static Func<KeyValuePair<int, int>, int> __9__25_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModelPushHelpers.__c.NativeFieldInfoPtr___9__25_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<int, int>, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModelPushHelpers.__c.NativeFieldInfoPtr___9__25_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E6CF RID: 59087
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E6D0 RID: 59088
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x0400E6D1 RID: 59089
			private static readonly IntPtr NativeFieldInfoPtr___9__25_3;

			// Token: 0x0400E6D2 RID: 59090
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E6D3 RID: 59091
			private static readonly IntPtr NativeMethodInfoPtr__PushLandPlot_b__2_0_Internal_ActorId_Int64_0;

			// Token: 0x0400E6D4 RID: 59092
			private static readonly IntPtr NativeMethodInfoPtr__PushPlayer_b__25_3_Internal_Int32_KeyValuePair_2_Int32_Int32_0;
		}

		// Token: 0x0200131B RID: 4891
		[ObfuscatedName("MonomiPark.SlimeRancher.GameModelPushHelpers+<>c__DisplayClass25_0")]
		public sealed class __c__DisplayClass25_0 : Object
		{
			// Token: 0x060162BD RID: 90813 RVA: 0x0055009C File Offset: 0x0054E29C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass25_0()
			{
				Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass25_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, "<>c__DisplayClass25_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass25_0>.NativeClassPtr);
				GameModelPushHelpers.__c__DisplayClass25_0.NativeFieldInfoPtr_loadReferenceTranslation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass25_0>.NativeClassPtr, "loadReferenceTranslation");
				GameModelPushHelpers.__c__DisplayClass25_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass25_0>.NativeClassPtr, 100674153);
				GameModelPushHelpers.__c__DisplayClass25_0.NativeMethodInfoPtr__PushPlayer_b__0_Internal_GadgetDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass25_0>.NativeClassPtr, 100674154);
				GameModelPushHelpers.__c__DisplayClass25_0.NativeMethodInfoPtr__PushPlayer_b__1_Internal_GadgetDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass25_0>.NativeClassPtr, 100674155);
				GameModelPushHelpers.__c__DisplayClass25_0.NativeMethodInfoPtr__PushPlayer_b__2_Internal_IdentifiableType_KeyValuePair_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass25_0>.NativeClassPtr, 100674156);
				GameModelPushHelpers.__c__DisplayClass25_0.NativeMethodInfoPtr__PushPlayer_b__4_Internal_GadgetDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass25_0>.NativeClassPtr, 100674157);
			}

			// Token: 0x060162BE RID: 90814 RVA: 0x00550140 File Offset: 0x0054E340
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass25_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass25_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass25_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060162BF RID: 90815 RVA: 0x0055017C File Offset: 0x0054E37C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126444, XrefRangeEnd = 126449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GadgetDefinition _PushPlayer_b__0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass25_0.NativeMethodInfoPtr__PushPlayer_b__0_Internal_GadgetDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
			}

			// Token: 0x060162C0 RID: 90816 RVA: 0x005501C8 File Offset: 0x0054E3C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126449, XrefRangeEnd = 126454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GadgetDefinition _PushPlayer_b__1(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass25_0.NativeMethodInfoPtr__PushPlayer_b__1_Internal_GadgetDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
			}

			// Token: 0x060162C1 RID: 90817 RVA: 0x00550214 File Offset: 0x0054E414
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126454, XrefRangeEnd = 126459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IdentifiableType _PushPlayer_b__2(KeyValuePair<int, int> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass25_0.NativeMethodInfoPtr__PushPlayer_b__2_Internal_IdentifiableType_KeyValuePair_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}

			// Token: 0x060162C2 RID: 90818 RVA: 0x0055026C File Offset: 0x0054E46C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126459, XrefRangeEnd = 126464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GadgetDefinition _PushPlayer_b__4(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass25_0.NativeMethodInfoPtr__PushPlayer_b__4_Internal_GadgetDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
			}

			// Token: 0x060162C3 RID: 90819 RVA: 0x000BC866 File Offset: 0x000BAA66
			public __c__DisplayClass25_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700731F RID: 29471
			// (get) Token: 0x060162C4 RID: 90820 RVA: 0x005502B8 File Offset: 0x0054E4B8
			// (set) Token: 0x060162C5 RID: 90821 RVA: 0x000BC86F File Offset: 0x000BAA6F
			public unsafe ILoadReferenceTranslation loadReferenceTranslation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPushHelpers.__c__DisplayClass25_0.NativeFieldInfoPtr_loadReferenceTranslation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILoadReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPushHelpers.__c__DisplayClass25_0.NativeFieldInfoPtr_loadReferenceTranslation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E6D5 RID: 59093
			private static readonly IntPtr NativeFieldInfoPtr_loadReferenceTranslation;

			// Token: 0x0400E6D6 RID: 59094
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E6D7 RID: 59095
			private static readonly IntPtr NativeMethodInfoPtr__PushPlayer_b__0_Internal_GadgetDefinition_Int32_0;

			// Token: 0x0400E6D8 RID: 59096
			private static readonly IntPtr NativeMethodInfoPtr__PushPlayer_b__1_Internal_GadgetDefinition_Int32_0;

			// Token: 0x0400E6D9 RID: 59097
			private static readonly IntPtr NativeMethodInfoPtr__PushPlayer_b__2_Internal_IdentifiableType_KeyValuePair_2_Int32_Int32_0;

			// Token: 0x0400E6DA RID: 59098
			private static readonly IntPtr NativeMethodInfoPtr__PushPlayer_b__4_Internal_GadgetDefinition_Int32_0;
		}

		// Token: 0x0200131C RID: 4892
		[ObfuscatedName("MonomiPark.SlimeRancher.GameModelPushHelpers+<>c__DisplayClass27_0")]
		public sealed class __c__DisplayClass27_0 : Object
		{
			// Token: 0x060162C6 RID: 90822 RVA: 0x005502E8 File Offset: 0x0054E4E8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass27_0()
			{
				Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass27_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, "<>c__DisplayClass27_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass27_0>.NativeClassPtr);
				GameModelPushHelpers.__c__DisplayClass27_0.NativeFieldInfoPtr_loadReferenceTranslation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass27_0>.NativeClassPtr, "loadReferenceTranslation");
				GameModelPushHelpers.__c__DisplayClass27_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass27_0>.NativeClassPtr, 100674158);
				GameModelPushHelpers.__c__DisplayClass27_0.NativeMethodInfoPtr__PushActorData_b__0_Internal_ValueTuple_2_StatusEffectDefinition_Double_StatusEffectV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass27_0>.NativeClassPtr, 100674159);
			}

			// Token: 0x060162C7 RID: 90823 RVA: 0x00550350 File Offset: 0x0054E550
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass27_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass27_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass27_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060162C8 RID: 90824 RVA: 0x0055038C File Offset: 0x0054E58C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126464, XrefRangeEnd = 126470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTuple<StatusEffectDefinition, double> _PushActorData_b__0(StatusEffectV01 data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass27_0.NativeMethodInfoPtr__PushActorData_b__0_Internal_ValueTuple_2_StatusEffectDefinition_Double_StatusEffectV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new ValueTuple<StatusEffectDefinition, double>(pointer);
			}

			// Token: 0x060162C9 RID: 90825 RVA: 0x000BC88E File Offset: 0x000BAA8E
			public __c__DisplayClass27_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007320 RID: 29472
			// (get) Token: 0x060162CA RID: 90826 RVA: 0x005503D4 File Offset: 0x0054E5D4
			// (set) Token: 0x060162CB RID: 90827 RVA: 0x000BC897 File Offset: 0x000BAA97
			public unsafe ILoadReferenceTranslation loadReferenceTranslation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPushHelpers.__c__DisplayClass27_0.NativeFieldInfoPtr_loadReferenceTranslation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILoadReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPushHelpers.__c__DisplayClass27_0.NativeFieldInfoPtr_loadReferenceTranslation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E6DB RID: 59099
			private static readonly IntPtr NativeFieldInfoPtr_loadReferenceTranslation;

			// Token: 0x0400E6DC RID: 59100
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E6DD RID: 59101
			private static readonly IntPtr NativeMethodInfoPtr__PushActorData_b__0_Internal_ValueTuple_2_StatusEffectDefinition_Double_StatusEffectV01_0;
		}

		// Token: 0x0200131D RID: 4893
		[ObfuscatedName("MonomiPark.SlimeRancher.GameModelPushHelpers+<>c__DisplayClass28_0")]
		public sealed class __c__DisplayClass28_0 : Object
		{
			// Token: 0x060162CC RID: 90828 RVA: 0x00550404 File Offset: 0x0054E604
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass28_0()
			{
				Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass28_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, "<>c__DisplayClass28_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass28_0>.NativeClassPtr);
				GameModelPushHelpers.__c__DisplayClass28_0.NativeFieldInfoPtr_loadReferenceTranslation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass28_0>.NativeClassPtr, "loadReferenceTranslation");
				GameModelPushHelpers.__c__DisplayClass28_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass28_0>.NativeClassPtr, 100674160);
				GameModelPushHelpers.__c__DisplayClass28_0.NativeMethodInfoPtr__PushPedia_b__0_Internal_PediaEntry_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass28_0>.NativeClassPtr, 100674161);
			}

			// Token: 0x060162CD RID: 90829 RVA: 0x0055046C File Offset: 0x0054E66C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass28_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass28_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass28_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060162CE RID: 90830 RVA: 0x005504A8 File Offset: 0x0054E6A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126470, XrefRangeEnd = 126474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PediaEntry _PushPedia_b__0(string id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass28_0.NativeMethodInfoPtr__PushPedia_b__0_Internal_PediaEntry_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PediaEntry>(intPtr3) : null;
			}

			// Token: 0x060162CF RID: 90831 RVA: 0x000BC8B6 File Offset: 0x000BAAB6
			public __c__DisplayClass28_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007321 RID: 29473
			// (get) Token: 0x060162D0 RID: 90832 RVA: 0x005504F8 File Offset: 0x0054E6F8
			// (set) Token: 0x060162D1 RID: 90833 RVA: 0x000BC8BF File Offset: 0x000BAABF
			public unsafe ILoadReferenceTranslation loadReferenceTranslation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPushHelpers.__c__DisplayClass28_0.NativeFieldInfoPtr_loadReferenceTranslation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILoadReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPushHelpers.__c__DisplayClass28_0.NativeFieldInfoPtr_loadReferenceTranslation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E6DE RID: 59102
			private static readonly IntPtr NativeFieldInfoPtr_loadReferenceTranslation;

			// Token: 0x0400E6DF RID: 59103
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E6E0 RID: 59104
			private static readonly IntPtr NativeMethodInfoPtr__PushPedia_b__0_Internal_PediaEntry_String_0;
		}

		// Token: 0x0200131E RID: 4894
		[ObfuscatedName("MonomiPark.SlimeRancher.GameModelPushHelpers+<>c__DisplayClass5_0")]
		public sealed class __c__DisplayClass5_0 : Object
		{
			// Token: 0x060162D2 RID: 90834 RVA: 0x00550528 File Offset: 0x0054E728
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass5_0()
			{
				Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass5_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModelPushHelpers>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass5_0>.NativeClassPtr);
				GameModelPushHelpers.__c__DisplayClass5_0.NativeFieldInfoPtr_loadReferenceTranslation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass5_0>.NativeClassPtr, "loadReferenceTranslation");
				GameModelPushHelpers.__c__DisplayClass5_0.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass5_0>.NativeClassPtr, "<>9__0");
				GameModelPushHelpers.__c__DisplayClass5_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass5_0>.NativeClassPtr, 100674162);
				GameModelPushHelpers.__c__DisplayClass5_0.NativeMethodInfoPtr__PushResourceNodes_b__0_Internal_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass5_0>.NativeClassPtr, 100674163);
			}

			// Token: 0x060162D3 RID: 90835 RVA: 0x005505A4 File Offset: 0x0054E7A4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass5_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModelPushHelpers.__c__DisplayClass5_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass5_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060162D4 RID: 90836 RVA: 0x005505E0 File Offset: 0x0054E7E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126474, XrefRangeEnd = 126478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IdentifiableType _PushResourceNodes_b__0(int id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPushHelpers.__c__DisplayClass5_0.NativeMethodInfoPtr__PushResourceNodes_b__0_Internal_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}

			// Token: 0x060162D5 RID: 90837 RVA: 0x000BC8DE File Offset: 0x000BAADE
			public __c__DisplayClass5_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007322 RID: 29474
			// (get) Token: 0x060162D6 RID: 90838 RVA: 0x0055062C File Offset: 0x0054E82C
			// (set) Token: 0x060162D7 RID: 90839 RVA: 0x000BC8E7 File Offset: 0x000BAAE7
			public unsafe ILoadReferenceTranslation loadReferenceTranslation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPushHelpers.__c__DisplayClass5_0.NativeFieldInfoPtr_loadReferenceTranslation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ILoadReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPushHelpers.__c__DisplayClass5_0.NativeFieldInfoPtr_loadReferenceTranslation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007323 RID: 29475
			// (get) Token: 0x060162D8 RID: 90840 RVA: 0x0055065C File Offset: 0x0054E85C
			// (set) Token: 0x060162D9 RID: 90841 RVA: 0x000BC906 File Offset: 0x000BAB06
			public unsafe Func<int, IdentifiableType> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPushHelpers.__c__DisplayClass5_0.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPushHelpers.__c__DisplayClass5_0.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E6E1 RID: 59105
			private static readonly IntPtr NativeFieldInfoPtr_loadReferenceTranslation;

			// Token: 0x0400E6E2 RID: 59106
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x0400E6E3 RID: 59107
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E6E4 RID: 59108
			private static readonly IntPtr NativeMethodInfoPtr__PushResourceNodes_b__0_Internal_IdentifiableType_Int32_0;
		}
	}
}
