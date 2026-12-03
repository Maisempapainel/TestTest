using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.Ranch;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D1F RID: 3359
	public class LandPlotModel : Il2CppSystem.Object
	{
		// Token: 0x060115CD RID: 71117 RVA: 0x004630B4 File Offset: 0x004612B4
		// Note: this type is marked as 'beforefieldinit'.
		static LandPlotModel()
		{
			Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "LandPlotModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr);
			LandPlotModel.NativeFieldInfoPtr_nextFeedingTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "nextFeedingTime");
			LandPlotModel.NativeFieldInfoPtr_remainingFeedOperations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "remainingFeedOperations");
			LandPlotModel.NativeFieldInfoPtr_feederCycleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "feederCycleSpeed");
			LandPlotModel.NativeFieldInfoPtr_collectorNextTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "collectorNextTime");
			LandPlotModel.NativeFieldInfoPtr_attachedDeathTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "attachedDeathTime");
			LandPlotModel.NativeFieldInfoPtr_typeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "typeId");
			LandPlotModel.NativeFieldInfoPtr_resourceGrowerDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "resourceGrowerDefinition");
			LandPlotModel.NativeFieldInfoPtr_upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "upgrades");
			LandPlotModel.NativeFieldInfoPtr_siloAmmo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "siloAmmo");
			LandPlotModel.NativeFieldInfoPtr_siloStorageIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "siloStorageIndices");
			LandPlotModel.NativeFieldInfoPtr_ashUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "ashUnits");
			LandPlotModel.NativeFieldInfoPtr_gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "gameObj");
			LandPlotModel.NativeFieldInfoPtr_trackedActors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "trackedActors");
			LandPlotModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697411);
			LandPlotModel.NativeMethodInfoPtr_HasGameObject_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697412);
			LandPlotModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697413);
			LandPlotModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697414);
			LandPlotModel.NativeMethodInfoPtr_GetAmmoSet_Public_AmmoModel_PlotAmmoSetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697415);
			LandPlotModel.NativeMethodInfoPtr_GetAllAmmoSets_Public_Dictionary_2_String_AmmoModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697416);
			LandPlotModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697417);
			LandPlotModel.NativeMethodInfoPtr_InstantiatePlot_Public_Void_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697418);
			LandPlotModel.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697419);
			LandPlotModel.NativeMethodInfoPtr_HasUpgrade_Public_Boolean_Upgrade_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697420);
			LandPlotModel.NativeMethodInfoPtr_IncludesFullyUpgradedCorralCoopAndSilo_Public_Static_Boolean_ICollection_1_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697421);
			LandPlotModel.NativeMethodInfoPtr_HasAttached_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697422);
			LandPlotModel.NativeMethodInfoPtr_Push_Public_Void_Double_Int32_FeedSpeed_Double_Id_ResourceGrowerDefinition_List_1_Upgrade_Dictionary_2_String_Il2CppReferenceArray_1_AmmoSlot_List_1_Int32_Single_HashSet_1_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697423);
			LandPlotModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Double_byref_Int32_byref_FeedSpeed_byref_Double_byref_Id_byref_ResourceGrowerDefinition_byref_List_1_Upgrade_byref_Dictionary_2_String_Il2CppReferenceArray_1_AmmoSlot_byref_List_1_Int32_byref_Single_byref_HashSet_1_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697424);
			LandPlotModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, 100697425);
		}

		// Token: 0x060115CE RID: 71118 RVA: 0x00463314 File Offset: 0x00461514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetGameObject(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115CF RID: 71119 RVA: 0x00463358 File Offset: 0x00461558
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 347995, RefRangeEnd = 347996, XrefRangeStart = 347991, XrefRangeEnd = 347995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_HasGameObject_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060115D0 RID: 71120 RVA: 0x00463394 File Offset: 0x00461594
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 170246, RefRangeEnd = 170247, XrefRangeStart = 170246, XrefRangeEnd = 170247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_RemoveGameObject_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115D1 RID: 71121 RVA: 0x004633C8 File Offset: 0x004615C8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 348007, RefRangeEnd = 348010, XrefRangeStart = 347996, XrefRangeEnd = 348007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115D2 RID: 71122 RVA: 0x004633FC File Offset: 0x004615FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348024, RefRangeEnd = 348025, XrefRangeStart = 348010, XrefRangeEnd = 348024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmmoModel GetAmmoSet(PlotAmmoSetDefinition def)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(def);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_GetAmmoSet_Public_AmmoModel_PlotAmmoSetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmmoModel>(intPtr3) : null;
		}

		// Token: 0x060115D3 RID: 71123 RVA: 0x0046344C File Offset: 0x0046164C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348057, RefRangeEnd = 348058, XrefRangeStart = 348025, XrefRangeEnd = 348057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Dictionary<string, AmmoModel> GetAllAmmoSets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_GetAllAmmoSets_Public_Dictionary_2_String_AmmoModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Dictionary<string, AmmoModel>>(intPtr3) : null;
		}

		// Token: 0x060115D4 RID: 71124 RVA: 0x0046348C File Offset: 0x0046168C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 348072, RefRangeEnd = 348075, XrefRangeStart = 348058, XrefRangeEnd = 348072, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115D5 RID: 71125 RVA: 0x004634C0 File Offset: 0x004616C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348105, RefRangeEnd = 348106, XrefRangeStart = 348075, XrefRangeEnd = 348105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InstantiatePlot(GameObject prefab, bool expectingPush)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(prefab);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectingPush;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_InstantiatePlot_Public_Void_GameObject_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115D6 RID: 71126 RVA: 0x00463510 File Offset: 0x00461710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348106, XrefRangeEnd = 348119, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115D7 RID: 71127 RVA: 0x00463544 File Offset: 0x00461744
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 348123, RefRangeEnd = 348137, XrefRangeStart = 348119, XrefRangeEnd = 348123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasUpgrade(LandPlot.Upgrade upgrade)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref upgrade;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_HasUpgrade_Public_Boolean_Upgrade_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060115D8 RID: 71128 RVA: 0x00463590 File Offset: 0x00461790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348137, XrefRangeEnd = 348171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IncludesFullyUpgradedCorralCoopAndSilo(ICollection<LandPlotModel> allPlots)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(allPlots);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_IncludesFullyUpgradedCorralCoopAndSilo_Public_Static_Boolean_ICollection_1_LandPlotModel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060115D9 RID: 71129 RVA: 0x004635D4 File Offset: 0x004617D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348171, XrefRangeEnd = 348175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasAttached()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_HasAttached_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060115DA RID: 71130 RVA: 0x00463610 File Offset: 0x00461810
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348216, RefRangeEnd = 348217, XrefRangeStart = 348175, XrefRangeEnd = 348216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(double feederNextTime, int feederPendingCount, SlimeFeeder.FeedSpeed feederCycleSpeed, double collectorNextTime, LandPlot.Id typeId, ResourceGrowerDefinition resourceGrowerDefinition, List<LandPlot.Upgrade> upgrades, Dictionary<string, Il2CppReferenceArray<AmmoSlot>> siloAmmo, List<int> siloStorageIndices, float ashUnits, HashSet<ActorId> trackedActorIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref feederNextTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref feederPendingCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref feederCycleSpeed;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref collectorNextTime;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeId;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resourceGrowerDefinition);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(upgrades);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(siloAmmo);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(siloStorageIndices);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ashUnits;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(trackedActorIds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_Push_Public_Void_Double_Int32_FeedSpeed_Double_Id_ResourceGrowerDefinition_List_1_Upgrade_Dictionary_2_String_Il2CppReferenceArray_1_AmmoSlot_List_1_Int32_Single_HashSet_1_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115DB RID: 71131 RVA: 0x004636F8 File Offset: 0x004618F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 348257, RefRangeEnd = 348258, XrefRangeStart = 348217, XrefRangeEnd = 348257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out double feederNextTime, out int feederPendingCount, out SlimeFeeder.FeedSpeed feederCycleSpeed, out double collectorNextTime, out LandPlot.Id typeId, out ResourceGrowerDefinition resourceGrowerDefinition, out List<LandPlot.Upgrade> upgrades, out Dictionary<string, Il2CppReferenceArray<AmmoSlot>> siloAmmo, out List<int> siloStorageIndices, out float ashUnits, out HashSet<ActorId> trackedActorIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &feederNextTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &feederPendingCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &feederCycleSpeed;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &collectorNextTime;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &typeId;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr4 = 0;
			ptr5 = &intPtr4;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ashUnits;
			ref IntPtr ptr6 = ref ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr5 = 0;
			ptr6 = &intPtr5;
			IntPtr intPtr7;
			IntPtr intPtr6 = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Double_byref_Int32_byref_FeedSpeed_byref_Double_byref_Id_byref_ResourceGrowerDefinition_byref_List_1_Upgrade_byref_Dictionary_2_String_Il2CppReferenceArray_1_AmmoSlot_byref_List_1_Int32_byref_Single_byref_HashSet_1_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr7);
			Il2CppException.RaiseExceptionIfNecessary(intPtr7);
			IntPtr intPtr8 = intPtr;
			resourceGrowerDefinition = ((intPtr8 == 0) ? null : new ResourceGrowerDefinition(intPtr8));
			IntPtr intPtr9 = intPtr2;
			upgrades = ((intPtr9 == 0) ? null : new List<LandPlot.Upgrade>(intPtr9));
			IntPtr intPtr10 = intPtr3;
			siloAmmo = ((intPtr10 == 0) ? null : new Dictionary<string, Il2CppReferenceArray<AmmoSlot>>(intPtr10));
			IntPtr intPtr11 = intPtr4;
			siloStorageIndices = ((intPtr11 == 0) ? null : new List<int>(intPtr11));
			IntPtr intPtr12 = intPtr5;
			trackedActorIds = ((intPtr12 == 0) ? null : new HashSet<ActorId>(intPtr12));
		}

		// Token: 0x060115DC RID: 71132 RVA: 0x00463834 File Offset: 0x00461A34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 348258, XrefRangeEnd = 348286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LandPlotModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115DD RID: 71133 RVA: 0x00094DE3 File Offset: 0x00092FE3
		public LandPlotModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170059CC RID: 22988
		// (get) Token: 0x060115DE RID: 71134 RVA: 0x00463870 File Offset: 0x00461A70
		// (set) Token: 0x060115DF RID: 71135 RVA: 0x00094DEC File Offset: 0x00092FEC
		public unsafe double nextFeedingTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_nextFeedingTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_nextFeedingTime)) = value;
			}
		}

		// Token: 0x170059CD RID: 22989
		// (get) Token: 0x060115E0 RID: 71136 RVA: 0x00463898 File Offset: 0x00461A98
		// (set) Token: 0x060115E1 RID: 71137 RVA: 0x00094E07 File Offset: 0x00093007
		public unsafe int remainingFeedOperations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_remainingFeedOperations);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_remainingFeedOperations)) = value;
			}
		}

		// Token: 0x170059CE RID: 22990
		// (get) Token: 0x060115E2 RID: 71138 RVA: 0x004638C0 File Offset: 0x00461AC0
		// (set) Token: 0x060115E3 RID: 71139 RVA: 0x00094E22 File Offset: 0x00093022
		public unsafe SlimeFeeder.FeedSpeed feederCycleSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_feederCycleSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_feederCycleSpeed)) = value;
			}
		}

		// Token: 0x170059CF RID: 22991
		// (get) Token: 0x060115E4 RID: 71140 RVA: 0x004638E8 File Offset: 0x00461AE8
		// (set) Token: 0x060115E5 RID: 71141 RVA: 0x00094E3D File Offset: 0x0009303D
		public unsafe double collectorNextTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_collectorNextTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_collectorNextTime)) = value;
			}
		}

		// Token: 0x170059D0 RID: 22992
		// (get) Token: 0x060115E6 RID: 71142 RVA: 0x00463910 File Offset: 0x00461B10
		// (set) Token: 0x060115E7 RID: 71143 RVA: 0x00094E58 File Offset: 0x00093058
		public unsafe double attachedDeathTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_attachedDeathTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_attachedDeathTime)) = value;
			}
		}

		// Token: 0x170059D1 RID: 22993
		// (get) Token: 0x060115E8 RID: 71144 RVA: 0x00463938 File Offset: 0x00461B38
		// (set) Token: 0x060115E9 RID: 71145 RVA: 0x00094E73 File Offset: 0x00093073
		public unsafe LandPlot.Id typeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_typeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_typeId)) = value;
			}
		}

		// Token: 0x170059D2 RID: 22994
		// (get) Token: 0x060115EA RID: 71146 RVA: 0x00463960 File Offset: 0x00461B60
		// (set) Token: 0x060115EB RID: 71147 RVA: 0x00094E8E File Offset: 0x0009308E
		public unsafe ResourceGrowerDefinition resourceGrowerDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_resourceGrowerDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceGrowerDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_resourceGrowerDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059D3 RID: 22995
		// (get) Token: 0x060115EC RID: 71148 RVA: 0x00463990 File Offset: 0x00461B90
		// (set) Token: 0x060115ED RID: 71149 RVA: 0x00094EAD File Offset: 0x000930AD
		public unsafe HashSet<LandPlot.Upgrade> upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<LandPlot.Upgrade>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059D4 RID: 22996
		// (get) Token: 0x060115EE RID: 71150 RVA: 0x004639C0 File Offset: 0x00461BC0
		// (set) Token: 0x060115EF RID: 71151 RVA: 0x00094ECC File Offset: 0x000930CC
		public unsafe Dictionary<string, AmmoModel> siloAmmo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_siloAmmo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, AmmoModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_siloAmmo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059D5 RID: 22997
		// (get) Token: 0x060115F0 RID: 71152 RVA: 0x004639F0 File Offset: 0x00461BF0
		// (set) Token: 0x060115F1 RID: 71153 RVA: 0x00094EEB File Offset: 0x000930EB
		public unsafe Il2CppStructArray<int> siloStorageIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_siloStorageIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_siloStorageIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059D6 RID: 22998
		// (get) Token: 0x060115F2 RID: 71154 RVA: 0x00463A20 File Offset: 0x00461C20
		// (set) Token: 0x060115F3 RID: 71155 RVA: 0x00094F0A File Offset: 0x0009310A
		public unsafe float ashUnits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_ashUnits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_ashUnits)) = value;
			}
		}

		// Token: 0x170059D7 RID: 22999
		// (get) Token: 0x060115F4 RID: 71156 RVA: 0x00463A48 File Offset: 0x00461C48
		// (set) Token: 0x060115F5 RID: 71157 RVA: 0x00094F25 File Offset: 0x00093125
		public unsafe GameObject gameObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_gameObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170059D8 RID: 23000
		// (get) Token: 0x060115F6 RID: 71158 RVA: 0x00463A78 File Offset: 0x00461C78
		// (set) Token: 0x060115F7 RID: 71159 RVA: 0x00094F44 File Offset: 0x00093144
		public unsafe TrackedActorsModel trackedActors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_trackedActors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TrackedActorsModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotModel.NativeFieldInfoPtr_trackedActors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B466 RID: 46182
		private static readonly IntPtr NativeFieldInfoPtr_nextFeedingTime;

		// Token: 0x0400B467 RID: 46183
		private static readonly IntPtr NativeFieldInfoPtr_remainingFeedOperations;

		// Token: 0x0400B468 RID: 46184
		private static readonly IntPtr NativeFieldInfoPtr_feederCycleSpeed;

		// Token: 0x0400B469 RID: 46185
		private static readonly IntPtr NativeFieldInfoPtr_collectorNextTime;

		// Token: 0x0400B46A RID: 46186
		private static readonly IntPtr NativeFieldInfoPtr_attachedDeathTime;

		// Token: 0x0400B46B RID: 46187
		private static readonly IntPtr NativeFieldInfoPtr_typeId;

		// Token: 0x0400B46C RID: 46188
		private static readonly IntPtr NativeFieldInfoPtr_resourceGrowerDefinition;

		// Token: 0x0400B46D RID: 46189
		private static readonly IntPtr NativeFieldInfoPtr_upgrades;

		// Token: 0x0400B46E RID: 46190
		private static readonly IntPtr NativeFieldInfoPtr_siloAmmo;

		// Token: 0x0400B46F RID: 46191
		private static readonly IntPtr NativeFieldInfoPtr_siloStorageIndices;

		// Token: 0x0400B470 RID: 46192
		private static readonly IntPtr NativeFieldInfoPtr_ashUnits;

		// Token: 0x0400B471 RID: 46193
		private static readonly IntPtr NativeFieldInfoPtr_gameObj;

		// Token: 0x0400B472 RID: 46194
		private static readonly IntPtr NativeFieldInfoPtr_trackedActors;

		// Token: 0x0400B473 RID: 46195
		private static readonly IntPtr NativeMethodInfoPtr_SetGameObject_Public_Void_GameObject_0;

		// Token: 0x0400B474 RID: 46196
		private static readonly IntPtr NativeMethodInfoPtr_HasGameObject_Public_Boolean_0;

		// Token: 0x0400B475 RID: 46197
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObject_Public_Void_0;

		// Token: 0x0400B476 RID: 46198
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B477 RID: 46199
		private static readonly IntPtr NativeMethodInfoPtr_GetAmmoSet_Public_AmmoModel_PlotAmmoSetDefinition_0;

		// Token: 0x0400B478 RID: 46200
		private static readonly IntPtr NativeMethodInfoPtr_GetAllAmmoSets_Public_Dictionary_2_String_AmmoModel_0;

		// Token: 0x0400B479 RID: 46201
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B47A RID: 46202
		private static readonly IntPtr NativeMethodInfoPtr_InstantiatePlot_Public_Void_GameObject_Boolean_0;

		// Token: 0x0400B47B RID: 46203
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x0400B47C RID: 46204
		private static readonly IntPtr NativeMethodInfoPtr_HasUpgrade_Public_Boolean_Upgrade_0;

		// Token: 0x0400B47D RID: 46205
		private static readonly IntPtr NativeMethodInfoPtr_IncludesFullyUpgradedCorralCoopAndSilo_Public_Static_Boolean_ICollection_1_LandPlotModel_0;

		// Token: 0x0400B47E RID: 46206
		private static readonly IntPtr NativeMethodInfoPtr_HasAttached_Public_Boolean_0;

		// Token: 0x0400B47F RID: 46207
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Double_Int32_FeedSpeed_Double_Id_ResourceGrowerDefinition_List_1_Upgrade_Dictionary_2_String_Il2CppReferenceArray_1_AmmoSlot_List_1_Int32_Single_HashSet_1_ActorId_0;

		// Token: 0x0400B480 RID: 46208
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Double_byref_Int32_byref_FeedSpeed_byref_Double_byref_Id_byref_ResourceGrowerDefinition_byref_List_1_Upgrade_byref_Dictionary_2_String_Il2CppReferenceArray_1_AmmoSlot_byref_List_1_Int32_byref_Single_byref_HashSet_1_ActorId_0;

		// Token: 0x0400B481 RID: 46209
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001882 RID: 6274
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019BBE RID: 105406 RVA: 0x000D6F0B File Offset: 0x000D510B
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<LandPlotModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "Participant");
				LandPlotModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel.Participant>.NativeClassPtr, 100697426);
				LandPlotModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel.Participant>.NativeClassPtr, 100697427);
			}

			// Token: 0x06019BBF RID: 105407 RVA: 0x005FC1E4 File Offset: 0x005FA3E4
			[CallerCount(0)]
			public unsafe virtual void InitModel(LandPlotModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_LandPlotModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BC0 RID: 105408 RVA: 0x005FC234 File Offset: 0x005FA434
			[CallerCount(0)]
			public unsafe virtual void SetModel(LandPlotModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_LandPlotModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BC1 RID: 105409 RVA: 0x000D6F49 File Offset: 0x000D5149
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040109D0 RID: 68048
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_LandPlotModel_0;

			// Token: 0x040109D1 RID: 68049
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_LandPlotModel_0;
		}

		// Token: 0x02001883 RID: 6275
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.LandPlotModel+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019BC2 RID: 105410 RVA: 0x005FC284 File Offset: 0x005FA484
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<LandPlotModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LandPlotModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlotModel.__c>.NativeClassPtr);
				LandPlotModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel.__c>.NativeClassPtr, "<>9");
				LandPlotModel.__c.NativeFieldInfoPtr___9__19_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel.__c>.NativeClassPtr, "<>9__19_0");
				LandPlotModel.__c.NativeFieldInfoPtr___9__19_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotModel.__c>.NativeClassPtr, "<>9__19_1");
				LandPlotModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel.__c>.NativeClassPtr, 100697429);
				LandPlotModel.__c.NativeMethodInfoPtr__GetAllAmmoSets_b__19_0_Internal_String_KeyValuePair_2_String_AmmoModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel.__c>.NativeClassPtr, 100697430);
				LandPlotModel.__c.NativeMethodInfoPtr__GetAllAmmoSets_b__19_1_Internal_AmmoModel_KeyValuePair_2_String_AmmoModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotModel.__c>.NativeClassPtr, 100697431);
			}

			// Token: 0x06019BC3 RID: 105411 RVA: 0x005FC328 File Offset: 0x005FA528
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlotModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019BC4 RID: 105412 RVA: 0x005FC364 File Offset: 0x005FA564
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347989, XrefRangeEnd = 347990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _GetAllAmmoSets_b__19_0(KeyValuePair<string, AmmoModel> entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(entry));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.__c.NativeMethodInfoPtr__GetAllAmmoSets_b__19_0_Internal_String_KeyValuePair_2_String_AmmoModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019BC5 RID: 105413 RVA: 0x005FC3B4 File Offset: 0x005FA5B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 347990, XrefRangeEnd = 347991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AmmoModel _GetAllAmmoSets_b__19_1(KeyValuePair<string, AmmoModel> entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(entry));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotModel.__c.NativeMethodInfoPtr__GetAllAmmoSets_b__19_1_Internal_AmmoModel_KeyValuePair_2_String_AmmoModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmmoModel>(intPtr3) : null;
			}

			// Token: 0x06019BC6 RID: 105414 RVA: 0x000D6F52 File Offset: 0x000D5152
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700830F RID: 33551
			// (get) Token: 0x06019BC7 RID: 105415 RVA: 0x005FC40C File Offset: 0x005FA60C
			// (set) Token: 0x06019BC8 RID: 105416 RVA: 0x000D6F5B File Offset: 0x000D515B
			public unsafe static LandPlotModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlotModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008310 RID: 33552
			// (get) Token: 0x06019BC9 RID: 105417 RVA: 0x005FC434 File Offset: 0x005FA634
			// (set) Token: 0x06019BCA RID: 105418 RVA: 0x000D6F6D File Offset: 0x000D516D
			public unsafe static Func<KeyValuePair<string, AmmoModel>, string> __9__19_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotModel.__c.NativeFieldInfoPtr___9__19_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, AmmoModel>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotModel.__c.NativeFieldInfoPtr___9__19_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008311 RID: 33553
			// (get) Token: 0x06019BCB RID: 105419 RVA: 0x005FC45C File Offset: 0x005FA65C
			// (set) Token: 0x06019BCC RID: 105420 RVA: 0x000D6F7F File Offset: 0x000D517F
			public unsafe static Func<KeyValuePair<string, AmmoModel>, AmmoModel> __9__19_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotModel.__c.NativeFieldInfoPtr___9__19_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, AmmoModel>, AmmoModel>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotModel.__c.NativeFieldInfoPtr___9__19_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040109D2 RID: 68050
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040109D3 RID: 68051
			private static readonly IntPtr NativeFieldInfoPtr___9__19_0;

			// Token: 0x040109D4 RID: 68052
			private static readonly IntPtr NativeFieldInfoPtr___9__19_1;

			// Token: 0x040109D5 RID: 68053
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040109D6 RID: 68054
			private static readonly IntPtr NativeMethodInfoPtr__GetAllAmmoSets_b__19_0_Internal_String_KeyValuePair_2_String_AmmoModel_0;

			// Token: 0x040109D7 RID: 68055
			private static readonly IntPtr NativeMethodInfoPtr__GetAllAmmoSets_b__19_1_Internal_AmmoModel_KeyValuePair_2_String_AmmoModel_0;
		}
	}
}
