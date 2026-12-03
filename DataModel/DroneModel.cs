using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone.Cloud;
using Il2CppMonomiPark.SlimeRancher.Drone.Productivity;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D10 RID: 3344
	public class DroneModel : Il2CppSystem.Object
	{
		// Token: 0x06011341 RID: 70465 RVA: 0x00458614 File Offset: 0x00456814
		// Note: this type is marked as 'beforefieldinit'.
		static DroneModel()
		{
			Il2CppClassPointerStore<DroneModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "DroneModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneModel>.NativeClassPtr);
			DroneModel.NativeFieldInfoPtr__participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, "_participant");
			DroneModel.NativeFieldInfoPtr__ranchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, "_ranchDrones");
			DroneModel.NativeFieldInfoPtr__explorerDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, "_explorerDrones");
			DroneModel.NativeFieldInfoPtr__componentAcqDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, "_componentAcqDrones");
			DroneModel.NativeFieldInfoPtr_EventStore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, "EventStore");
			DroneModel.NativeFieldInfoPtr__cloudModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, "_cloudModel");
			DroneModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696975);
			DroneModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696976);
			DroneModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696977);
			DroneModel.NativeMethodInfoPtr_GetRanchDrone_Public_RanchDroneModel_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696978);
			DroneModel.NativeMethodInfoPtr_GetExplorerDrone_Public_ExplorerDroneModel_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696979);
			DroneModel.NativeMethodInfoPtr_GetAllExplorerDrones_Public_IEnumerable_1_ExplorerDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696980);
			DroneModel.NativeMethodInfoPtr_TryGetRanchDroneByStationId_Public_Boolean_ActorId_byref_RanchDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696981);
			DroneModel.NativeMethodInfoPtr_TryGetExplorerDroneByStationId_Public_Boolean_ActorId_byref_ExplorerDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696982);
			DroneModel.NativeMethodInfoPtr_GetComponentAcqDrones_Public_List_1_ComponentAcqDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696983);
			DroneModel.NativeMethodInfoPtr_GetCloudModel_Public_DroneCloudModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696984);
			DroneModel.NativeMethodInfoPtr_Push_Public_Void_DroneV02_GameModel_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696985);
			DroneModel.NativeMethodInfoPtr_Pull_Public_Void_DroneV02_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696986);
			DroneModel.NativeMethodInfoPtr_RegisterRanchDroneStation_Public_RanchDroneModel_DroneStationGadgetModel_IdentifiableType_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696987);
			DroneModel.NativeMethodInfoPtr_RegisterExplorerDroneStation_Public_ExplorerDroneModel_DroneStationGadgetModel_IdentifiableType_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696988);
			DroneModel.NativeMethodInfoPtr_RegisterComponentAcqDroneModel_Public_ComponentAcqDroneModel_String_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696989);
			DroneModel.NativeMethodInfoPtr_DeregisterRanchDroneStation_Public_Void_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696990);
			DroneModel.NativeMethodInfoPtr_DeregisterExplorerDroneStation_Public_Void_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696991);
			DroneModel.NativeMethodInfoPtr_DeregisterComponentAcqDroneModel_Public_Void_ComponentAcqDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696992);
			DroneModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, 100696993);
		}

		// Token: 0x06011342 RID: 70466 RVA: 0x00458838 File Offset: 0x00456A38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(DroneModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011343 RID: 70467 RVA: 0x0045887C File Offset: 0x00456A7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343951, RefRangeEnd = 343953, XrefRangeStart = 343948, XrefRangeEnd = 343951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011344 RID: 70468 RVA: 0x004588B0 File Offset: 0x00456AB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 343956, RefRangeEnd = 343958, XrefRangeStart = 343953, XrefRangeEnd = 343956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011345 RID: 70469 RVA: 0x004588E4 File Offset: 0x00456AE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343962, RefRangeEnd = 343963, XrefRangeStart = 343958, XrefRangeEnd = 343962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneModel GetRanchDrone(ActorId stationId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref stationId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_GetRanchDrone_Public_RanchDroneModel_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr3) : null;
		}

		// Token: 0x06011346 RID: 70470 RVA: 0x00458930 File Offset: 0x00456B30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 343967, RefRangeEnd = 343968, XrefRangeStart = 343963, XrefRangeEnd = 343967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneModel GetExplorerDrone(ActorId stationId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref stationId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_GetExplorerDrone_Public_ExplorerDroneModel_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDroneModel>(intPtr3) : null;
		}

		// Token: 0x06011347 RID: 70471 RVA: 0x0045897C File Offset: 0x00456B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343968, XrefRangeEnd = 343972, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<ExplorerDroneModel> GetAllExplorerDrones()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_GetAllExplorerDrones_Public_IEnumerable_1_ExplorerDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ExplorerDroneModel>>(intPtr3) : null;
		}

		// Token: 0x06011348 RID: 70472 RVA: 0x004589BC File Offset: 0x00456BBC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 343976, RefRangeEnd = 343980, XrefRangeStart = 343972, XrefRangeEnd = 343976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetRanchDroneByStationId(ActorId stationId, out RanchDroneModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref stationId;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_TryGetRanchDroneByStationId_Public_Boolean_ActorId_byref_RanchDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			model = ((intPtr4 == 0) ? null : new RanchDroneModel(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06011349 RID: 70473 RVA: 0x00458A28 File Offset: 0x00456C28
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 343984, RefRangeEnd = 343987, XrefRangeStart = 343980, XrefRangeEnd = 343984, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetExplorerDroneByStationId(ActorId stationId, out ExplorerDroneModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref stationId;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_TryGetExplorerDroneByStationId_Public_Boolean_ActorId_byref_ExplorerDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			model = ((intPtr4 == 0) ? null : new ExplorerDroneModel(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0601134A RID: 70474 RVA: 0x00458A94 File Offset: 0x00456C94
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<ComponentAcqDroneModel> GetComponentAcqDrones()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_GetComponentAcqDrones_Public_List_1_ComponentAcqDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<ComponentAcqDroneModel>>(intPtr3) : null;
		}

		// Token: 0x0601134B RID: 70475 RVA: 0x00458AD4 File Offset: 0x00456CD4
		[CallerCount(23)]
		[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCloudModel GetCloudModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_GetCloudModel_Public_DroneCloudModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneCloudModel>(intPtr3) : null;
		}

		// Token: 0x0601134C RID: 70476 RVA: 0x00458B14 File Offset: 0x00456D14
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344089, RefRangeEnd = 344091, XrefRangeStart = 343987, XrefRangeEnd = 344089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(DroneV02 persistence, GameModel gameModel, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gameModel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_Push_Public_Void_DroneV02_GameModel_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601134D RID: 70477 RVA: 0x00458B7C File Offset: 0x00456D7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344252, RefRangeEnd = 344254, XrefRangeStart = 344091, XrefRangeEnd = 344252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(DroneV02 persistence, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_Pull_Public_Void_DroneV02_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601134E RID: 70478 RVA: 0x00458BD0 File Offset: 0x00456DD0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344264, RefRangeEnd = 344266, XrefRangeStart = 344254, XrefRangeEnd = 344264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneModel RegisterRanchDroneStation(DroneStationGadgetModel stationModel, IdentifiableType ranchDroneIdent, Vector3 spawnPos, Quaternion spawnRot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchDroneIdent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnRot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_RegisterRanchDroneStation_Public_RanchDroneModel_DroneStationGadgetModel_IdentifiableType_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr3) : null;
		}

		// Token: 0x0601134F RID: 70479 RVA: 0x00458C50 File Offset: 0x00456E50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344283, RefRangeEnd = 344285, XrefRangeStart = 344266, XrefRangeEnd = 344283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneModel RegisterExplorerDroneStation(DroneStationGadgetModel stationModel, IdentifiableType explorerDroneIdent, Vector3 spawnPos, Quaternion spawnRot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(explorerDroneIdent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnPos;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnRot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_RegisterExplorerDroneStation_Public_ExplorerDroneModel_DroneStationGadgetModel_IdentifiableType_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ExplorerDroneModel>(intPtr3) : null;
		}

		// Token: 0x06011350 RID: 70480 RVA: 0x00458CD0 File Offset: 0x00456ED0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344294, RefRangeEnd = 344295, XrefRangeStart = 344285, XrefRangeEnd = 344294, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComponentAcqDroneModel RegisterComponentAcqDroneModel(string spawnerId, IdentifiableType componentAcqDroneIdent, SceneGroup sceneGroup, Vector3 spawnPos, Quaternion spawnRot)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(spawnerId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(componentAcqDroneIdent);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnPos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnRot;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_RegisterComponentAcqDroneModel_Public_ComponentAcqDroneModel_String_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ComponentAcqDroneModel>(intPtr3) : null;
		}

		// Token: 0x06011351 RID: 70481 RVA: 0x00458D60 File Offset: 0x00456F60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344303, RefRangeEnd = 344305, XrefRangeStart = 344295, XrefRangeEnd = 344303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterRanchDroneStation(DroneStationGadgetModel stationModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_DeregisterRanchDroneStation_Public_Void_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011352 RID: 70482 RVA: 0x00458DA4 File Offset: 0x00456FA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344313, RefRangeEnd = 344314, XrefRangeStart = 344305, XrefRangeEnd = 344313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterExplorerDroneStation(DroneStationGadgetModel stationModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_DeregisterExplorerDroneStation_Public_Void_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011353 RID: 70483 RVA: 0x00458DE8 File Offset: 0x00456FE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 344330, RefRangeEnd = 344332, XrefRangeStart = 344314, XrefRangeEnd = 344330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterComponentAcqDroneModel(ComponentAcqDroneModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr_DeregisterComponentAcqDroneModel_Public_Void_ComponentAcqDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011354 RID: 70484 RVA: 0x00458E2C File Offset: 0x0045702C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344332, XrefRangeEnd = 344364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011355 RID: 70485 RVA: 0x00093CF4 File Offset: 0x00091EF4
		public DroneModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005925 RID: 22821
		// (get) Token: 0x06011356 RID: 70486 RVA: 0x00458E68 File Offset: 0x00457068
		// (set) Token: 0x06011357 RID: 70487 RVA: 0x00093CFD File Offset: 0x00091EFD
		public unsafe DroneModel.Participant _participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr__participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr__participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005926 RID: 22822
		// (get) Token: 0x06011358 RID: 70488 RVA: 0x00458E98 File Offset: 0x00457098
		// (set) Token: 0x06011359 RID: 70489 RVA: 0x00093D1C File Offset: 0x00091F1C
		public unsafe Dictionary<ActorId, RanchDroneModel> _ranchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr__ranchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ActorId, RanchDroneModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr__ranchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005927 RID: 22823
		// (get) Token: 0x0601135A RID: 70490 RVA: 0x00458EC8 File Offset: 0x004570C8
		// (set) Token: 0x0601135B RID: 70491 RVA: 0x00093D3B File Offset: 0x00091F3B
		public unsafe Dictionary<ActorId, ExplorerDroneModel> _explorerDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr__explorerDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<ActorId, ExplorerDroneModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr__explorerDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005928 RID: 22824
		// (get) Token: 0x0601135C RID: 70492 RVA: 0x00458EF8 File Offset: 0x004570F8
		// (set) Token: 0x0601135D RID: 70493 RVA: 0x00093D5A File Offset: 0x00091F5A
		public unsafe List<ComponentAcqDroneModel> _componentAcqDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr__componentAcqDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ComponentAcqDroneModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr__componentAcqDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005929 RID: 22825
		// (get) Token: 0x0601135E RID: 70494 RVA: 0x00458F28 File Offset: 0x00457128
		// (set) Token: 0x0601135F RID: 70495 RVA: 0x00093D79 File Offset: 0x00091F79
		public unsafe EventStore EventStore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr_EventStore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventStore>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr_EventStore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700592A RID: 22826
		// (get) Token: 0x06011360 RID: 70496 RVA: 0x00458F58 File Offset: 0x00457158
		// (set) Token: 0x06011361 RID: 70497 RVA: 0x00093D98 File Offset: 0x00091F98
		public unsafe DroneCloudModel _cloudModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr__cloudModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.NativeFieldInfoPtr__cloudModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B288 RID: 45704
		private static readonly IntPtr NativeFieldInfoPtr__participant;

		// Token: 0x0400B289 RID: 45705
		private static readonly IntPtr NativeFieldInfoPtr__ranchDrones;

		// Token: 0x0400B28A RID: 45706
		private static readonly IntPtr NativeFieldInfoPtr__explorerDrones;

		// Token: 0x0400B28B RID: 45707
		private static readonly IntPtr NativeFieldInfoPtr__componentAcqDrones;

		// Token: 0x0400B28C RID: 45708
		private static readonly IntPtr NativeFieldInfoPtr_EventStore;

		// Token: 0x0400B28D RID: 45709
		private static readonly IntPtr NativeFieldInfoPtr__cloudModel;

		// Token: 0x0400B28E RID: 45710
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B28F RID: 45711
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B290 RID: 45712
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B291 RID: 45713
		private static readonly IntPtr NativeMethodInfoPtr_GetRanchDrone_Public_RanchDroneModel_ActorId_0;

		// Token: 0x0400B292 RID: 45714
		private static readonly IntPtr NativeMethodInfoPtr_GetExplorerDrone_Public_ExplorerDroneModel_ActorId_0;

		// Token: 0x0400B293 RID: 45715
		private static readonly IntPtr NativeMethodInfoPtr_GetAllExplorerDrones_Public_IEnumerable_1_ExplorerDroneModel_0;

		// Token: 0x0400B294 RID: 45716
		private static readonly IntPtr NativeMethodInfoPtr_TryGetRanchDroneByStationId_Public_Boolean_ActorId_byref_RanchDroneModel_0;

		// Token: 0x0400B295 RID: 45717
		private static readonly IntPtr NativeMethodInfoPtr_TryGetExplorerDroneByStationId_Public_Boolean_ActorId_byref_ExplorerDroneModel_0;

		// Token: 0x0400B296 RID: 45718
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentAcqDrones_Public_List_1_ComponentAcqDroneModel_0;

		// Token: 0x0400B297 RID: 45719
		private static readonly IntPtr NativeMethodInfoPtr_GetCloudModel_Public_DroneCloudModel_0;

		// Token: 0x0400B298 RID: 45720
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_DroneV02_GameModel_ILoadReferenceTranslation_0;

		// Token: 0x0400B299 RID: 45721
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_DroneV02_ISaveReferenceTranslation_0;

		// Token: 0x0400B29A RID: 45722
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRanchDroneStation_Public_RanchDroneModel_DroneStationGadgetModel_IdentifiableType_Vector3_Quaternion_0;

		// Token: 0x0400B29B RID: 45723
		private static readonly IntPtr NativeMethodInfoPtr_RegisterExplorerDroneStation_Public_ExplorerDroneModel_DroneStationGadgetModel_IdentifiableType_Vector3_Quaternion_0;

		// Token: 0x0400B29C RID: 45724
		private static readonly IntPtr NativeMethodInfoPtr_RegisterComponentAcqDroneModel_Public_ComponentAcqDroneModel_String_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B29D RID: 45725
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterRanchDroneStation_Public_Void_DroneStationGadgetModel_0;

		// Token: 0x0400B29E RID: 45726
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterExplorerDroneStation_Public_Void_DroneStationGadgetModel_0;

		// Token: 0x0400B29F RID: 45727
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterComponentAcqDroneModel_Public_Void_ComponentAcqDroneModel_0;

		// Token: 0x0400B2A0 RID: 45728
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200185E RID: 6238
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019AC1 RID: 105153 RVA: 0x000D6762 File Offset: 0x000D4962
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<DroneModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, "Participant");
				DroneModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel.Participant>.NativeClassPtr, 100696994);
				DroneModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel.Participant>.NativeClassPtr, 100696995);
			}

			// Token: 0x06019AC2 RID: 105154 RVA: 0x005F9128 File Offset: 0x005F7328
			[CallerCount(0)]
			public unsafe virtual void InitModel(DroneModel droneModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DroneModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AC3 RID: 105155 RVA: 0x005F9178 File Offset: 0x005F7378
			[CallerCount(0)]
			public unsafe virtual void SetModel(DroneModel droneModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DroneModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AC4 RID: 105156 RVA: 0x000D67A0 File Offset: 0x000D49A0
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010947 RID: 67911
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_DroneModel_0;

			// Token: 0x04010948 RID: 67912
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_DroneModel_0;
		}

		// Token: 0x0200185F RID: 6239
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.DroneModel+<>c__DisplayClass24_0")]
		public sealed class __c__DisplayClass24_0 : Il2CppSystem.Object
		{
			// Token: 0x06019AC5 RID: 105157 RVA: 0x005F91C8 File Offset: 0x005F73C8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass24_0()
			{
				Il2CppClassPointerStore<DroneModel.__c__DisplayClass24_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneModel>.NativeClassPtr, "<>c__DisplayClass24_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneModel.__c__DisplayClass24_0>.NativeClassPtr);
				DroneModel.__c__DisplayClass24_0.NativeFieldInfoPtr_model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneModel.__c__DisplayClass24_0>.NativeClassPtr, "model");
				DroneModel.__c__DisplayClass24_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel.__c__DisplayClass24_0>.NativeClassPtr, 100696996);
				DroneModel.__c__DisplayClass24_0.NativeMethodInfoPtr__DeregisterComponentAcqDroneModel_b__0_Internal_Boolean_ComponentAcqDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneModel.__c__DisplayClass24_0>.NativeClassPtr, 100696997);
			}

			// Token: 0x06019AC6 RID: 105158 RVA: 0x005F9230 File Offset: 0x005F7430
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass24_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneModel.__c__DisplayClass24_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.__c__DisplayClass24_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AC7 RID: 105159 RVA: 0x005F926C File Offset: 0x005F746C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 343946, XrefRangeEnd = 343948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _DeregisterComponentAcqDroneModel_b__0(ComponentAcqDroneModel m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneModel.__c__DisplayClass24_0.NativeMethodInfoPtr__DeregisterComponentAcqDroneModel_b__0_Internal_Boolean_ComponentAcqDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019AC8 RID: 105160 RVA: 0x000D67A9 File Offset: 0x000D49A9
			public __c__DisplayClass24_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082E5 RID: 33509
			// (get) Token: 0x06019AC9 RID: 105161 RVA: 0x005F92BC File Offset: 0x005F74BC
			// (set) Token: 0x06019ACA RID: 105162 RVA: 0x000D67B2 File Offset: 0x000D49B2
			public unsafe ComponentAcqDroneModel model
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.__c__DisplayClass24_0.NativeFieldInfoPtr_model);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentAcqDroneModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneModel.__c__DisplayClass24_0.NativeFieldInfoPtr_model), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010949 RID: 67913
			private static readonly IntPtr NativeFieldInfoPtr_model;

			// Token: 0x0401094A RID: 67914
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401094B RID: 67915
			private static readonly IntPtr NativeMethodInfoPtr__DeregisterComponentAcqDroneModel_b__0_Internal_Boolean_ComponentAcqDroneModel_0;
		}
	}
}
