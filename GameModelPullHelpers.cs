using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppMonomiPark.UnitPropertySystem;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x0200037C RID: 892
	public static class GameModelPullHelpers : Object
	{
		// Token: 0x06004EA8 RID: 20136 RVA: 0x001DAD18 File Offset: 0x001D8F18
		// Note: this type is marked as 'beforefieldinit'.
		static GameModelPullHelpers()
		{
			Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GameModelPullHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr);
			GameModelPullHelpers.NativeMethodInfoPtr_PullGame_Public_Static_GameV11_GameModel_SavedGameInfoProvider_ISaveReferenceTranslation_GameMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674082);
			GameModelPullHelpers.NativeMethodInfoPtr_GatherEvents_Private_Static_List_1_EventRecordEntryV01_GameModel_IEnumerable_1_IGameEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674083);
			GameModelPullHelpers.NativeMethodInfoPtr_PullWorld_Private_Static_Void_GameModel_WorldV09_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674084);
			GameModelPullHelpers.NativeMethodInfoPtr_PullDisruptions_Private_Static_Void_GameModel_PrismaDisruptionsV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674085);
			GameModelPullHelpers.NativeMethodInfoPtr_PullThemes_Private_Static_Void_GameModel_PrismaDisruptionsV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674086);
			GameModelPullHelpers.NativeMethodInfoPtr_PullDrone_Private_Static_Void_DroneModel_DroneV02_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674087);
			GameModelPullHelpers.NativeMethodInfoPtr_PullMetaGameData_Private_Static_Void_MetaGameDirectorModel_MetaGameDirectorDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674088);
			GameModelPullHelpers.NativeMethodInfoPtr_AmmoDataFromSlots_Public_Static_List_1_AmmoDataV02_Il2CppReferenceArray_1_AmmoSlot_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674089);
			GameModelPullHelpers.NativeMethodInfoPtr_PullGadget_Private_Static_Void_PlacedGadgetV07_GadgetModel_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674090);
			GameModelPullHelpers.NativeMethodInfoPtr_PullPlayer_Private_Static_Void_GameModel_PlayerV12_ISaveReferenceTranslation_SavedGameInfoProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674091);
			GameModelPullHelpers.NativeMethodInfoPtr_PullActors_Private_Static_Void_GameModel_List_1_ActorDataV04_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674092);
			GameModelPullHelpers.NativeMethodInfoPtr_BuildActorData_Private_Static_ActorDataV04_ActorModel_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674093);
			GameModelPullHelpers.NativeMethodInfoPtr_PullRanch_Private_Static_Void_GameModel_RanchV03_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674094);
			GameModelPullHelpers.NativeMethodInfoPtr_PullPedia_Private_Static_Void_GameModel_PediaV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674095);
			GameModelPullHelpers.NativeMethodInfoPtr_PullGameSettings_Private_Static_Void_GameModel_ISaveReferenceTranslation_GameSettingsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674096);
			GameModelPullHelpers.NativeMethodInfoPtr_PullEventRecord_Private_Static_Void_GameModel_EventRecordV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674097);
			GameModelPullHelpers.NativeMethodInfoPtr_PullWeather_Private_Static_Void_GameModel_WeatherV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674098);
			GameModelPullHelpers.NativeMethodInfoPtr_PullRadiantSlimesData_Private_Static_Void_RadiantSlimesModel_RadiantSlimesV03_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674099);
			GameModelPullHelpers.NativeMethodInfoPtr_PullDecoSpawner_Private_Static_Void_DecoSpawnerModel_DecoSpawnerV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674100);
			GameModelPullHelpers.NativeMethodInfoPtr_PullCaretaker_Private_Static_Void_CaretakerSpawnerModel_CaretakerV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, 100674101);
		}

		// Token: 0x06004EA9 RID: 20137 RVA: 0x001DAED8 File Offset: 0x001D90D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125282, RefRangeEnd = 125283, XrefRangeStart = 125226, XrefRangeEnd = 125282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameV11 PullGame(GameModel gameModel, SavedGameInfoProvider savedGameInfoProvider, ISaveReferenceTranslation saveReferenceTranslation, GameMetadata metadata)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(savedGameInfoProvider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(metadata));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullGame_Public_Static_GameV11_GameModel_SavedGameInfoProvider_ISaveReferenceTranslation_GameMetadata_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameV11>(intPtr3) : null;
		}

		// Token: 0x06004EAA RID: 20138 RVA: 0x001DAF58 File Offset: 0x001D9158
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125311, RefRangeEnd = 125312, XrefRangeStart = 125283, XrefRangeEnd = 125311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<EventRecordEntryV01> GatherEvents(GameModel gameModel, IEnumerable<IGameEvent> events)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(events);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_GatherEvents_Private_Static_List_1_EventRecordEntryV01_GameModel_IEnumerable_1_IGameEvent_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<EventRecordEntryV01>>(intPtr3) : null;
		}

		// Token: 0x06004EAB RID: 20139 RVA: 0x001DAFB0 File Offset: 0x001D91B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 125951, RefRangeEnd = 125952, XrefRangeStart = 125312, XrefRangeEnd = 125951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullWorld(GameModel gameModel, WorldV09 world, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(world);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullWorld_Private_Static_Void_GameModel_WorldV09_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EAC RID: 20140 RVA: 0x001DB00C File Offset: 0x001D920C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125952, XrefRangeEnd = 125954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullDisruptions(GameModel gameModel, PrismaDisruptionsV01 disruptions, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(disruptions);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullDisruptions_Private_Static_Void_GameModel_PrismaDisruptionsV01_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EAD RID: 20141 RVA: 0x001DB068 File Offset: 0x001D9268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullThemes(GameModel gameModel, PrismaDisruptionsV01 disruptions, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(disruptions);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullThemes_Private_Static_Void_GameModel_PrismaDisruptionsV01_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EAE RID: 20142 RVA: 0x001DB0C4 File Offset: 0x001D92C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125954, XrefRangeEnd = 125956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullDrone(DroneModel droneModel, DroneV02 droneData, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullDrone_Private_Static_Void_DroneModel_DroneV02_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EAF RID: 20143 RVA: 0x001DB120 File Offset: 0x001D9320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125956, XrefRangeEnd = 125958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullMetaGameData(MetaGameDirectorModel model, MetaGameDirectorDataV02 metaGameData)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(metaGameData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullMetaGameData_Private_Static_Void_MetaGameDirectorModel_MetaGameDirectorDataV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EB0 RID: 20144 RVA: 0x001DB168 File Offset: 0x001D9368
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 126010, RefRangeEnd = 126012, XrefRangeStart = 125958, XrefRangeEnd = 126010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static List<AmmoDataV02> AmmoDataFromSlots(Il2CppReferenceArray<AmmoSlot> slots, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slots);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_AmmoDataFromSlots_Public_Static_List_1_AmmoDataV02_Il2CppReferenceArray_1_AmmoSlot_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV02>>(intPtr3) : null;
		}

		// Token: 0x06004EB1 RID: 20145 RVA: 0x001DB1C0 File Offset: 0x001D93C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126094, RefRangeEnd = 126095, XrefRangeStart = 126012, XrefRangeEnd = 126094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullGadget(PlacedGadgetV07 gadget, GadgetModel model, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullGadget_Private_Static_Void_PlacedGadgetV07_GadgetModel_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EB2 RID: 20146 RVA: 0x001DB21C File Offset: 0x001D941C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126194, RefRangeEnd = 126195, XrefRangeStart = 126095, XrefRangeEnd = 126194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullPlayer(GameModel gameModel, PlayerV12 player, ISaveReferenceTranslation saveReferenceTranslation, SavedGameInfoProvider savedGameInfoProvider)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(player);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(savedGameInfoProvider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullPlayer_Private_Static_Void_GameModel_PlayerV12_ISaveReferenceTranslation_SavedGameInfoProvider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EB3 RID: 20147 RVA: 0x001DB288 File Offset: 0x001D9488
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126216, RefRangeEnd = 126217, XrefRangeStart = 126195, XrefRangeEnd = 126216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullActors(GameModel gameModel, List<ActorDataV04> actors, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actors);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullActors_Private_Static_Void_GameModel_List_1_ActorDataV04_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EB4 RID: 20148 RVA: 0x001DB2E4 File Offset: 0x001D94E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126281, RefRangeEnd = 126282, XrefRangeStart = 126217, XrefRangeEnd = 126281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ActorDataV04 BuildActorData(ActorModel actorModel, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_BuildActorData_Private_Static_ActorDataV04_ActorModel_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ActorDataV04>(intPtr3) : null;
		}

		// Token: 0x06004EB5 RID: 20149 RVA: 0x001DB33C File Offset: 0x001D953C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126398, RefRangeEnd = 126399, XrefRangeStart = 126282, XrefRangeEnd = 126398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullRanch(GameModel gameModel, RanchV03 ranch, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranch);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullRanch_Private_Static_Void_GameModel_RanchV03_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EB6 RID: 20150 RVA: 0x001DB398 File Offset: 0x001D9598
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 126430, RefRangeEnd = 126431, XrefRangeStart = 126399, XrefRangeEnd = 126430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullPedia(GameModel gameModel, PediaV01 pedia)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pedia);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullPedia_Private_Static_Void_GameModel_PediaV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EB7 RID: 20151 RVA: 0x001DB3E0 File Offset: 0x001D95E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126431, XrefRangeEnd = 126433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullGameSettings(GameModel gameModel, ISaveReferenceTranslation saveReferenceTranslation, GameSettingsV01 gameSettings)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gameSettings);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullGameSettings_Private_Static_Void_GameModel_ISaveReferenceTranslation_GameSettingsV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EB8 RID: 20152 RVA: 0x001DB43C File Offset: 0x001D963C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126433, XrefRangeEnd = 126435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullEventRecord(GameModel gameModel, EventRecordV01 eventRecord)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventRecord);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullEventRecord_Private_Static_Void_GameModel_EventRecordV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EB9 RID: 20153 RVA: 0x001DB484 File Offset: 0x001D9684
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126435, XrefRangeEnd = 126437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullWeather(GameModel gameModel, WeatherV01 weather, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(weather);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullWeather_Private_Static_Void_GameModel_WeatherV01_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EBA RID: 20154 RVA: 0x001DB4E0 File Offset: 0x001D96E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126437, XrefRangeEnd = 126439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullRadiantSlimesData(RadiantSlimesModel radiantSlimesModel, RadiantSlimesV03 radiantSlimesData, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(radiantSlimesModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(radiantSlimesData);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullRadiantSlimesData_Private_Static_Void_RadiantSlimesModel_RadiantSlimesV03_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EBB RID: 20155 RVA: 0x001DB53C File Offset: 0x001D973C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126439, XrefRangeEnd = 126441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullDecoSpawner(DecoSpawnerModel decoSpawnerModel, DecoSpawnerV01 decoSpawner, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(decoSpawnerModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(decoSpawner);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullDecoSpawner_Private_Static_Void_DecoSpawnerModel_DecoSpawnerV01_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EBC RID: 20156 RVA: 0x001DB598 File Offset: 0x001D9798
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 126441, XrefRangeEnd = 126443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PullCaretaker(CaretakerSpawnerModel caretakerSpawnerModel, CaretakerV02 cartakerData)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(caretakerSpawnerModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cartakerData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.NativeMethodInfoPtr_PullCaretaker_Private_Static_Void_CaretakerSpawnerModel_CaretakerV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004EBD RID: 20157 RVA: 0x0002A7A6 File Offset: 0x000289A6
		public GameModelPullHelpers(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003435 RID: 13365
		private static readonly IntPtr NativeMethodInfoPtr_PullGame_Public_Static_GameV11_GameModel_SavedGameInfoProvider_ISaveReferenceTranslation_GameMetadata_0;

		// Token: 0x04003436 RID: 13366
		private static readonly IntPtr NativeMethodInfoPtr_GatherEvents_Private_Static_List_1_EventRecordEntryV01_GameModel_IEnumerable_1_IGameEvent_0;

		// Token: 0x04003437 RID: 13367
		private static readonly IntPtr NativeMethodInfoPtr_PullWorld_Private_Static_Void_GameModel_WorldV09_ISaveReferenceTranslation_0;

		// Token: 0x04003438 RID: 13368
		private static readonly IntPtr NativeMethodInfoPtr_PullDisruptions_Private_Static_Void_GameModel_PrismaDisruptionsV01_ISaveReferenceTranslation_0;

		// Token: 0x04003439 RID: 13369
		private static readonly IntPtr NativeMethodInfoPtr_PullThemes_Private_Static_Void_GameModel_PrismaDisruptionsV01_ISaveReferenceTranslation_0;

		// Token: 0x0400343A RID: 13370
		private static readonly IntPtr NativeMethodInfoPtr_PullDrone_Private_Static_Void_DroneModel_DroneV02_ISaveReferenceTranslation_0;

		// Token: 0x0400343B RID: 13371
		private static readonly IntPtr NativeMethodInfoPtr_PullMetaGameData_Private_Static_Void_MetaGameDirectorModel_MetaGameDirectorDataV02_0;

		// Token: 0x0400343C RID: 13372
		private static readonly IntPtr NativeMethodInfoPtr_AmmoDataFromSlots_Public_Static_List_1_AmmoDataV02_Il2CppReferenceArray_1_AmmoSlot_ISaveReferenceTranslation_0;

		// Token: 0x0400343D RID: 13373
		private static readonly IntPtr NativeMethodInfoPtr_PullGadget_Private_Static_Void_PlacedGadgetV07_GadgetModel_ISaveReferenceTranslation_0;

		// Token: 0x0400343E RID: 13374
		private static readonly IntPtr NativeMethodInfoPtr_PullPlayer_Private_Static_Void_GameModel_PlayerV12_ISaveReferenceTranslation_SavedGameInfoProvider_0;

		// Token: 0x0400343F RID: 13375
		private static readonly IntPtr NativeMethodInfoPtr_PullActors_Private_Static_Void_GameModel_List_1_ActorDataV04_ISaveReferenceTranslation_0;

		// Token: 0x04003440 RID: 13376
		private static readonly IntPtr NativeMethodInfoPtr_BuildActorData_Private_Static_ActorDataV04_ActorModel_ISaveReferenceTranslation_0;

		// Token: 0x04003441 RID: 13377
		private static readonly IntPtr NativeMethodInfoPtr_PullRanch_Private_Static_Void_GameModel_RanchV03_ISaveReferenceTranslation_0;

		// Token: 0x04003442 RID: 13378
		private static readonly IntPtr NativeMethodInfoPtr_PullPedia_Private_Static_Void_GameModel_PediaV01_0;

		// Token: 0x04003443 RID: 13379
		private static readonly IntPtr NativeMethodInfoPtr_PullGameSettings_Private_Static_Void_GameModel_ISaveReferenceTranslation_GameSettingsV01_0;

		// Token: 0x04003444 RID: 13380
		private static readonly IntPtr NativeMethodInfoPtr_PullEventRecord_Private_Static_Void_GameModel_EventRecordV01_0;

		// Token: 0x04003445 RID: 13381
		private static readonly IntPtr NativeMethodInfoPtr_PullWeather_Private_Static_Void_GameModel_WeatherV01_ISaveReferenceTranslation_0;

		// Token: 0x04003446 RID: 13382
		private static readonly IntPtr NativeMethodInfoPtr_PullRadiantSlimesData_Private_Static_Void_RadiantSlimesModel_RadiantSlimesV03_ISaveReferenceTranslation_0;

		// Token: 0x04003447 RID: 13383
		private static readonly IntPtr NativeMethodInfoPtr_PullDecoSpawner_Private_Static_Void_DecoSpawnerModel_DecoSpawnerV01_ISaveReferenceTranslation_0;

		// Token: 0x04003448 RID: 13384
		private static readonly IntPtr NativeMethodInfoPtr_PullCaretaker_Private_Static_Void_CaretakerSpawnerModel_CaretakerV02_0;

		// Token: 0x02001316 RID: 4886
		[ObfuscatedName("MonomiPark.SlimeRancher.GameModelPullHelpers+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06016296 RID: 90774 RVA: 0x0054F998 File Offset: 0x0054DB98
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GameModelPullHelpers.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPullHelpers.__c>.NativeClassPtr);
				GameModelPullHelpers.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPullHelpers.__c>.NativeClassPtr, "<>9");
				GameModelPullHelpers.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPullHelpers.__c>.NativeClassPtr, "<>9__12_0");
				GameModelPullHelpers.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers.__c>.NativeClassPtr, 100674103);
				GameModelPullHelpers.__c.NativeMethodInfoPtr__PullRanch_b__12_0_Internal_Int64_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers.__c>.NativeClassPtr, 100674104);
			}

			// Token: 0x06016297 RID: 90775 RVA: 0x0054FA14 File Offset: 0x0054DC14
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModelPullHelpers.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016298 RID: 90776 RVA: 0x0054FA50 File Offset: 0x0054DC50
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long _PullRanch_b__12_0(ActorId id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.__c.NativeMethodInfoPtr__PullRanch_b__12_0_Internal_Int64_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016299 RID: 90777 RVA: 0x000BC763 File Offset: 0x000BA963
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007316 RID: 29462
			// (get) Token: 0x0601629A RID: 90778 RVA: 0x0054FA9C File Offset: 0x0054DC9C
			// (set) Token: 0x0601629B RID: 90779 RVA: 0x000BC76C File Offset: 0x000BA96C
			public unsafe static GameModelPullHelpers.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModelPullHelpers.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameModelPullHelpers.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModelPullHelpers.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007317 RID: 29463
			// (get) Token: 0x0601629C RID: 90780 RVA: 0x0054FAC4 File Offset: 0x0054DCC4
			// (set) Token: 0x0601629D RID: 90781 RVA: 0x000BC77E File Offset: 0x000BA97E
			public unsafe static Func<ActorId, long> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GameModelPullHelpers.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ActorId, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GameModelPullHelpers.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E6C1 RID: 59073
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E6C2 RID: 59074
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400E6C3 RID: 59075
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E6C4 RID: 59076
			private static readonly IntPtr NativeMethodInfoPtr__PullRanch_b__12_0_Internal_Int64_ActorId_0;
		}

		// Token: 0x02001317 RID: 4887
		[ObfuscatedName("MonomiPark.SlimeRancher.GameModelPullHelpers+<>c__DisplayClass11_0")]
		public sealed class __c__DisplayClass11_0 : Object
		{
			// Token: 0x0601629E RID: 90782 RVA: 0x0054FAEC File Offset: 0x0054DCEC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass11_0()
			{
				Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass11_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass11_0>.NativeClassPtr);
				GameModelPullHelpers.__c__DisplayClass11_0.NativeFieldInfoPtr_saveReferenceTranslation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass11_0>.NativeClassPtr, "saveReferenceTranslation");
				GameModelPullHelpers.__c__DisplayClass11_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass11_0>.NativeClassPtr, 100674105);
				GameModelPullHelpers.__c__DisplayClass11_0.NativeMethodInfoPtr__BuildActorData_b__0_Internal_StatusEffectV01_ValueTuple_2_StatusEffectDefinition_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass11_0>.NativeClassPtr, 100674106);
			}

			// Token: 0x0601629F RID: 90783 RVA: 0x0054FB54 File Offset: 0x0054DD54
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass11_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass11_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.__c__DisplayClass11_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060162A0 RID: 90784 RVA: 0x0054FB90 File Offset: 0x0054DD90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125190, XrefRangeEnd = 125197, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StatusEffectV01 _BuildActorData_b__0(ValueTuple<StatusEffectDefinition, double> tuple)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(tuple));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.__c__DisplayClass11_0.NativeMethodInfoPtr__BuildActorData_b__0_Internal_StatusEffectV01_ValueTuple_2_StatusEffectDefinition_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StatusEffectV01>(intPtr3) : null;
			}

			// Token: 0x060162A1 RID: 90785 RVA: 0x000BC790 File Offset: 0x000BA990
			public __c__DisplayClass11_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007318 RID: 29464
			// (get) Token: 0x060162A2 RID: 90786 RVA: 0x0054FBE8 File Offset: 0x0054DDE8
			// (set) Token: 0x060162A3 RID: 90787 RVA: 0x000BC799 File Offset: 0x000BA999
			public unsafe ISaveReferenceTranslation saveReferenceTranslation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPullHelpers.__c__DisplayClass11_0.NativeFieldInfoPtr_saveReferenceTranslation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISaveReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPullHelpers.__c__DisplayClass11_0.NativeFieldInfoPtr_saveReferenceTranslation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E6C5 RID: 59077
			private static readonly IntPtr NativeFieldInfoPtr_saveReferenceTranslation;

			// Token: 0x0400E6C6 RID: 59078
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E6C7 RID: 59079
			private static readonly IntPtr NativeMethodInfoPtr__BuildActorData_b__0_Internal_StatusEffectV01_ValueTuple_2_StatusEffectDefinition_Double_0;
		}

		// Token: 0x02001318 RID: 4888
		[ObfuscatedName("MonomiPark.SlimeRancher.GameModelPullHelpers+<>c__DisplayClass2_0")]
		public sealed class __c__DisplayClass2_0 : Object
		{
			// Token: 0x060162A4 RID: 90788 RVA: 0x0054FC18 File Offset: 0x0054DE18
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass2_0()
			{
				Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass2_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, "<>c__DisplayClass2_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass2_0>.NativeClassPtr);
				GameModelPullHelpers.__c__DisplayClass2_0.NativeFieldInfoPtr_saveReferenceTranslation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass2_0>.NativeClassPtr, "saveReferenceTranslation");
				GameModelPullHelpers.__c__DisplayClass2_0.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass2_0>.NativeClassPtr, "<>9__0");
				GameModelPullHelpers.__c__DisplayClass2_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass2_0>.NativeClassPtr, 100674107);
				GameModelPullHelpers.__c__DisplayClass2_0.NativeMethodInfoPtr__PullWorld_b__0_Internal_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass2_0>.NativeClassPtr, 100674108);
			}

			// Token: 0x060162A5 RID: 90789 RVA: 0x0054FC94 File Offset: 0x0054DE94
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass2_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass2_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.__c__DisplayClass2_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060162A6 RID: 90790 RVA: 0x0054FCD0 File Offset: 0x0054DED0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125197, XrefRangeEnd = 125201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _PullWorld_b__0(IdentifiableType idType)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(idType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.__c__DisplayClass2_0.NativeMethodInfoPtr__PullWorld_b__0_Internal_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060162A7 RID: 90791 RVA: 0x000BC7B8 File Offset: 0x000BA9B8
			public __c__DisplayClass2_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007319 RID: 29465
			// (get) Token: 0x060162A8 RID: 90792 RVA: 0x0054FD20 File Offset: 0x0054DF20
			// (set) Token: 0x060162A9 RID: 90793 RVA: 0x000BC7C1 File Offset: 0x000BA9C1
			public unsafe ISaveReferenceTranslation saveReferenceTranslation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPullHelpers.__c__DisplayClass2_0.NativeFieldInfoPtr_saveReferenceTranslation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISaveReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPullHelpers.__c__DisplayClass2_0.NativeFieldInfoPtr_saveReferenceTranslation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700731A RID: 29466
			// (get) Token: 0x060162AA RID: 90794 RVA: 0x0054FD50 File Offset: 0x0054DF50
			// (set) Token: 0x060162AB RID: 90795 RVA: 0x000BC7E0 File Offset: 0x000BA9E0
			public unsafe Func<IdentifiableType, int> __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPullHelpers.__c__DisplayClass2_0.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IdentifiableType, int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPullHelpers.__c__DisplayClass2_0.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E6C8 RID: 59080
			private static readonly IntPtr NativeFieldInfoPtr_saveReferenceTranslation;

			// Token: 0x0400E6C9 RID: 59081
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x0400E6CA RID: 59082
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E6CB RID: 59083
			private static readonly IntPtr NativeMethodInfoPtr__PullWorld_b__0_Internal_Int32_IdentifiableType_0;
		}

		// Token: 0x02001319 RID: 4889
		[ObfuscatedName("MonomiPark.SlimeRancher.GameModelPullHelpers+<>c__DisplayClass9_0")]
		public sealed class __c__DisplayClass9_0 : Object
		{
			// Token: 0x060162AC RID: 90796 RVA: 0x0054FD80 File Offset: 0x0054DF80
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass9_0()
			{
				Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass9_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GameModelPullHelpers>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass9_0>.NativeClassPtr);
				GameModelPullHelpers.__c__DisplayClass9_0.NativeFieldInfoPtr_saveReferenceTranslation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass9_0>.NativeClassPtr, "saveReferenceTranslation");
				GameModelPullHelpers.__c__DisplayClass9_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass9_0>.NativeClassPtr, 100674109);
				GameModelPullHelpers.__c__DisplayClass9_0.NativeMethodInfoPtr__PullPlayer_b__0_Internal_Int32_ZoneDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass9_0>.NativeClassPtr, 100674110);
			}

			// Token: 0x060162AD RID: 90797 RVA: 0x0054FDE8 File Offset: 0x0054DFE8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass9_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameModelPullHelpers.__c__DisplayClass9_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.__c__DisplayClass9_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060162AE RID: 90798 RVA: 0x0054FE24 File Offset: 0x0054E024
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125201, XrefRangeEnd = 125226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _PullPlayer_b__0(ZoneDefinition zone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(zone);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameModelPullHelpers.__c__DisplayClass9_0.NativeMethodInfoPtr__PullPlayer_b__0_Internal_Int32_ZoneDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060162AF RID: 90799 RVA: 0x000BC7FF File Offset: 0x000BA9FF
			public __c__DisplayClass9_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700731B RID: 29467
			// (get) Token: 0x060162B0 RID: 90800 RVA: 0x0054FE74 File Offset: 0x0054E074
			// (set) Token: 0x060162B1 RID: 90801 RVA: 0x000BC808 File Offset: 0x000BAA08
			public unsafe ISaveReferenceTranslation saveReferenceTranslation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPullHelpers.__c__DisplayClass9_0.NativeFieldInfoPtr_saveReferenceTranslation);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISaveReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameModelPullHelpers.__c__DisplayClass9_0.NativeFieldInfoPtr_saveReferenceTranslation), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E6CC RID: 59084
			private static readonly IntPtr NativeFieldInfoPtr_saveReferenceTranslation;

			// Token: 0x0400E6CD RID: 59085
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E6CE RID: 59086
			private static readonly IntPtr NativeMethodInfoPtr__PullPlayer_b__0_Internal_Int32_ZoneDefinition_0;
		}
	}
}
