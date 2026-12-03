using System;
using Il2CppDG.Tweening;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Ranch;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000E0 RID: 224
	public class LandPlot : SRBehaviour
	{
		// Token: 0x06001452 RID: 5202 RVA: 0x0011E5C0 File Offset: 0x0011C7C0
		// Note: this type is marked as 'beforefieldinit'.
		static LandPlot()
		{
			Il2CppClassPointerStore<LandPlot>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "LandPlot");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlot>.NativeClassPtr);
			LandPlot.NativeFieldInfoPtr_IDComparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "IDComparer");
			LandPlot.NativeFieldInfoPtr_UpgradeComparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "UpgradeComparer");
			LandPlot.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "TypeId");
			LandPlot.NativeFieldInfoPtr__plotDemolishEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "_plotDemolishEvent");
			LandPlot.NativeFieldInfoPtr__allPlotsDemolishEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "_allPlotsDemolishEvent");
			LandPlot.NativeFieldInfoPtr__plotDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "_plotDefinition");
			LandPlot.NativeFieldInfoPtr_ATTACH_SCALE_UP_TIME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "ATTACH_SCALE_UP_TIME");
			LandPlot.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "_model");
			LandPlot.NativeFieldInfoPtr__attached = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "_attached");
			LandPlot.NativeFieldInfoPtr__ranchMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "_ranchMetadata");
			LandPlot.NativeFieldInfoPtr__region = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "_region");
			LandPlot.NativeFieldInfoPtr__trackers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "_trackers");
			LandPlot.NativeFieldInfoPtr__plortLifetimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "_plortLifetimes");
			LandPlot.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665574);
			LandPlot.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665575);
			LandPlot.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665576);
			LandPlot.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665577);
			LandPlot.NativeMethodInfoPtr_OnBeforeHibernationStateChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665578);
			LandPlot.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665579);
			LandPlot.NativeMethodInfoPtr_RaiseDemolishEvent_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665580);
			LandPlot.NativeMethodInfoPtr_RaiseAllDemolishedEvent_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665581);
			LandPlot.NativeMethodInfoPtr_GetCountInRanch_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665582);
			LandPlot.NativeMethodInfoPtr_Attach_Public_Void_GameObject_Boolean_Boolean_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665583);
			LandPlot.NativeMethodInfoPtr_TweenScaleUpItem_Private_Void_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665584);
			LandPlot.NativeMethodInfoPtr_TweenScaleUpItem_OnTweenComplete_Private_Void_Il2CppReferenceArray_1_SpawnResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665585);
			LandPlot.NativeMethodInfoPtr_HasAttached_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665586);
			LandPlot.NativeMethodInfoPtr_DestroyAttached_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665587);
			LandPlot.NativeMethodInfoPtr_DestroyAttachedModel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665588);
			LandPlot.NativeMethodInfoPtr_AddUpgrade_Public_Void_Upgrade_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665589);
			LandPlot.NativeMethodInfoPtr_HasUpgrade_Public_Virtual_Final_New_Boolean_Upgrade_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665590);
			LandPlot.NativeMethodInfoPtr_GetPlotId_Public_Virtual_Final_New_Id_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665591);
			LandPlot.NativeMethodInfoPtr_ApplyUpgrades_Private_Void_IEnumerable_1_Upgrade_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665592);
			LandPlot.NativeMethodInfoPtr_GetAttachedCropId_Public_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665593);
			LandPlot.NativeMethodInfoPtr_GetAttachedDeathTime_Public_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665594);
			LandPlot.NativeMethodInfoPtr_PreventActorsDelayedUnhibernation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665595);
			LandPlot.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, 100665596);
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x0011E8C0 File Offset: 0x0011CAC0
		[CallerCount(0)]
		public unsafe virtual void InitModel(LandPlotModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x0011E904 File Offset: 0x0011CB04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54147, XrefRangeEnd = 54160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(LandPlotModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001455 RID: 5205 RVA: 0x0011E948 File Offset: 0x0011CB48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54160, XrefRangeEnd = 54167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001456 RID: 5206 RVA: 0x0011E97C File Offset: 0x0011CB7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54167, XrefRangeEnd = 54200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x0011E9B0 File Offset: 0x0011CBB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54200, XrefRangeEnd = 54201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnBeforeHibernationStateChanged(bool hibernating)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref hibernating;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_OnBeforeHibernationStateChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0011E9F0 File Offset: 0x0011CBF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54201, XrefRangeEnd = 54214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x0011EA24 File Offset: 0x0011CC24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54217, RefRangeEnd = 54218, XrefRangeStart = 54214, XrefRangeEnd = 54217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaiseDemolishEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_RaiseDemolishEvent_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x0011EA58 File Offset: 0x0011CC58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54222, RefRangeEnd = 54223, XrefRangeStart = 54218, XrefRangeEnd = 54222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaiseAllDemolishedEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_RaiseAllDemolishedEvent_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0011EA8C File Offset: 0x0011CC8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54242, RefRangeEnd = 54243, XrefRangeStart = 54223, XrefRangeEnd = 54242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCountInRanch()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_GetCountInRanch_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0011EAC8 File Offset: 0x0011CCC8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 54256, RefRangeEnd = 54258, XrefRangeStart = 54243, XrefRangeEnd = 54256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Attach(GameObject toAttach, bool immediate, bool isReplacement, SECTR_AudioCue scaleUpCue = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAttach);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref immediate;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isReplacement;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(scaleUpCue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_Attach_Public_Void_GameObject_Boolean_Boolean_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0011EB3C File Offset: 0x0011CD3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54288, RefRangeEnd = 54289, XrefRangeStart = 54258, XrefRangeEnd = 54288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TweenScaleUpItem(GameObject toAttach, bool isReplacement)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAttach);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isReplacement;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_TweenScaleUpItem_Private_Void_GameObject_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600145E RID: 5214 RVA: 0x0011EB8C File Offset: 0x0011CD8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54289, XrefRangeEnd = 54291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TweenScaleUpItem_OnTweenComplete(Il2CppReferenceArray<SpawnResource> spawners)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(spawners);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_TweenScaleUpItem_OnTweenComplete_Private_Void_Il2CppReferenceArray_1_SpawnResource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600145F RID: 5215 RVA: 0x0011EBD0 File Offset: 0x0011CDD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54291, XrefRangeEnd = 54295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool HasAttached()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_HasAttached_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x0011EC0C File Offset: 0x0011CE0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54304, RefRangeEnd = 54305, XrefRangeStart = 54295, XrefRangeEnd = 54304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyAttached()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_DestroyAttached_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x0011EC40 File Offset: 0x0011CE40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54320, RefRangeEnd = 54321, XrefRangeStart = 54305, XrefRangeEnd = 54320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyAttachedModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_DestroyAttachedModel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x0011EC74 File Offset: 0x0011CE74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54329, RefRangeEnd = 54330, XrefRangeStart = 54321, XrefRangeEnd = 54329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddUpgrade(LandPlot.Upgrade upgrade)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref upgrade;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_AddUpgrade_Public_Void_Upgrade_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x0011ECB4 File Offset: 0x0011CEB4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 54332, RefRangeEnd = 54338, XrefRangeStart = 54330, XrefRangeEnd = 54332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool HasUpgrade(LandPlot.Upgrade upgrade)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref upgrade;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_HasUpgrade_Public_Virtual_Final_New_Boolean_Upgrade_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001464 RID: 5220 RVA: 0x0011ED00 File Offset: 0x0011CF00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 29212, RefRangeEnd = 29213, XrefRangeStart = 29212, XrefRangeEnd = 29213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual LandPlot.Id GetPlotId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_GetPlotId_Public_Virtual_Final_New_Id_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001465 RID: 5221 RVA: 0x0011ED3C File Offset: 0x0011CF3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 54373, RefRangeEnd = 54375, XrefRangeStart = 54338, XrefRangeEnd = 54373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyUpgrades(IEnumerable<LandPlot.Upgrade> upgrades, bool isInitialPurchase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(upgrades);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isInitialPurchase;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_ApplyUpgrades_Private_Void_IEnumerable_1_Upgrade_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001466 RID: 5222 RVA: 0x0011ED8C File Offset: 0x0011CF8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54381, RefRangeEnd = 54382, XrefRangeStart = 54375, XrefRangeEnd = 54381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableType GetAttachedCropId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_GetAttachedCropId_Public_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
		}

		// Token: 0x06001467 RID: 5223 RVA: 0x0011EDCC File Offset: 0x0011CFCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54382, XrefRangeEnd = 54395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetAttachedDeathTime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_GetAttachedDeathTime_Public_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001468 RID: 5224 RVA: 0x0011EE08 File Offset: 0x0011D008
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54436, RefRangeEnd = 54437, XrefRangeStart = 54395, XrefRangeEnd = 54436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PreventActorsDelayedUnhibernation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr_PreventActorsDelayedUnhibernation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001469 RID: 5225 RVA: 0x0011EE3C File Offset: 0x0011D03C
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LandPlot() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlot>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600146A RID: 5226 RVA: 0x0000C9D3 File Offset: 0x0000ABD3
		public LandPlot(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x0011EE78 File Offset: 0x0011D078
		// (set) Token: 0x0600146C RID: 5228 RVA: 0x0000C9DC File Offset: 0x0000ABDC
		public unsafe static LandPlot.IdComparer IDComparer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LandPlot.NativeFieldInfoPtr_IDComparer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlot.IdComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LandPlot.NativeFieldInfoPtr_IDComparer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x0600146D RID: 5229 RVA: 0x0011EEA0 File Offset: 0x0011D0A0
		// (set) Token: 0x0600146E RID: 5230 RVA: 0x0000C9EE File Offset: 0x0000ABEE
		public unsafe static LandPlot.UpgradeEqualityComparer UpgradeComparer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LandPlot.NativeFieldInfoPtr_UpgradeComparer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlot.UpgradeEqualityComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LandPlot.NativeFieldInfoPtr_UpgradeComparer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x0600146F RID: 5231 RVA: 0x0011EEC8 File Offset: 0x0011D0C8
		// (set) Token: 0x06001470 RID: 5232 RVA: 0x0000CA00 File Offset: 0x0000AC00
		public unsafe LandPlot.Id TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x0011EEF0 File Offset: 0x0011D0F0
		// (set) Token: 0x06001472 RID: 5234 RVA: 0x0000CA1B File Offset: 0x0000AC1B
		public unsafe RanchPlotEventProducer _plotDemolishEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__plotDemolishEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchPlotEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__plotDemolishEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x0011EF20 File Offset: 0x0011D120
		// (set) Token: 0x06001474 RID: 5236 RVA: 0x0000CA3A File Offset: 0x0000AC3A
		public unsafe RanchPlotEventProducer _allPlotsDemolishEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__allPlotsDemolishEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchPlotEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__allPlotsDemolishEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06001475 RID: 5237 RVA: 0x0011EF50 File Offset: 0x0011D150
		// (set) Token: 0x06001476 RID: 5238 RVA: 0x0000CA59 File Offset: 0x0000AC59
		public unsafe PlotDefinition _plotDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__plotDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlotDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__plotDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001477 RID: 5239 RVA: 0x0011EF80 File Offset: 0x0011D180
		// (set) Token: 0x06001478 RID: 5240 RVA: 0x0000CA78 File Offset: 0x0000AC78
		public unsafe static float ATTACH_SCALE_UP_TIME
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(LandPlot.NativeFieldInfoPtr_ATTACH_SCALE_UP_TIME, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LandPlot.NativeFieldInfoPtr_ATTACH_SCALE_UP_TIME, (void*)(&value));
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001479 RID: 5241 RVA: 0x0011EF9C File Offset: 0x0011D19C
		// (set) Token: 0x0600147A RID: 5242 RVA: 0x0000CA86 File Offset: 0x0000AC86
		public unsafe LandPlotModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlotModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x0600147B RID: 5243 RVA: 0x0011EFCC File Offset: 0x0011D1CC
		// (set) Token: 0x0600147C RID: 5244 RVA: 0x0000CAA5 File Offset: 0x0000ACA5
		public unsafe GameObject _attached
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__attached);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__attached), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x0600147D RID: 5245 RVA: 0x0011EFFC File Offset: 0x0011D1FC
		// (set) Token: 0x0600147E RID: 5246 RVA: 0x0000CAC4 File Offset: 0x0000ACC4
		public unsafe RanchMetadata _ranchMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__ranchMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__ranchMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x0600147F RID: 5247 RVA: 0x0011F02C File Offset: 0x0011D22C
		// (set) Token: 0x06001480 RID: 5248 RVA: 0x0000CAE3 File Offset: 0x0000ACE3
		public unsafe Region _region
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__region);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Region>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__region), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x06001481 RID: 5249 RVA: 0x0011F05C File Offset: 0x0011D25C
		// (set) Token: 0x06001482 RID: 5250 RVA: 0x0000CB02 File Offset: 0x0000AD02
		public unsafe Il2CppReferenceArray<TrackContainedIdentifiables> _trackers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__trackers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TrackContainedIdentifiables>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.NativeFieldInfoPtr__trackers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x06001483 RID: 5251 RVA: 0x0011F08C File Offset: 0x0011D28C
		// (set) Token: 0x06001484 RID: 5252 RVA: 0x0000CB21 File Offset: 0x0000AD21
		public unsafe static Dictionary<IdentifiableType, float> _plortLifetimes
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LandPlot.NativeFieldInfoPtr__plortLifetimes, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, float>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LandPlot.NativeFieldInfoPtr__plortLifetimes, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CD1 RID: 3281
		private static readonly IntPtr NativeFieldInfoPtr_IDComparer;

		// Token: 0x04000CD2 RID: 3282
		private static readonly IntPtr NativeFieldInfoPtr_UpgradeComparer;

		// Token: 0x04000CD3 RID: 3283
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04000CD4 RID: 3284
		private static readonly IntPtr NativeFieldInfoPtr__plotDemolishEvent;

		// Token: 0x04000CD5 RID: 3285
		private static readonly IntPtr NativeFieldInfoPtr__allPlotsDemolishEvent;

		// Token: 0x04000CD6 RID: 3286
		private static readonly IntPtr NativeFieldInfoPtr__plotDefinition;

		// Token: 0x04000CD7 RID: 3287
		private static readonly IntPtr NativeFieldInfoPtr_ATTACH_SCALE_UP_TIME;

		// Token: 0x04000CD8 RID: 3288
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04000CD9 RID: 3289
		private static readonly IntPtr NativeFieldInfoPtr__attached;

		// Token: 0x04000CDA RID: 3290
		private static readonly IntPtr NativeFieldInfoPtr__ranchMetadata;

		// Token: 0x04000CDB RID: 3291
		private static readonly IntPtr NativeFieldInfoPtr__region;

		// Token: 0x04000CDC RID: 3292
		private static readonly IntPtr NativeFieldInfoPtr__trackers;

		// Token: 0x04000CDD RID: 3293
		private static readonly IntPtr NativeFieldInfoPtr__plortLifetimes;

		// Token: 0x04000CDE RID: 3294
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0;

		// Token: 0x04000CDF RID: 3295
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0;

		// Token: 0x04000CE0 RID: 3296
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04000CE1 RID: 3297
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04000CE2 RID: 3298
		private static readonly IntPtr NativeMethodInfoPtr_OnBeforeHibernationStateChanged_Private_Void_Boolean_0;

		// Token: 0x04000CE3 RID: 3299
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04000CE4 RID: 3300
		private static readonly IntPtr NativeMethodInfoPtr_RaiseDemolishEvent_Public_Void_0;

		// Token: 0x04000CE5 RID: 3301
		private static readonly IntPtr NativeMethodInfoPtr_RaiseAllDemolishedEvent_Public_Void_0;

		// Token: 0x04000CE6 RID: 3302
		private static readonly IntPtr NativeMethodInfoPtr_GetCountInRanch_Public_Int32_0;

		// Token: 0x04000CE7 RID: 3303
		private static readonly IntPtr NativeMethodInfoPtr_Attach_Public_Void_GameObject_Boolean_Boolean_SECTR_AudioCue_0;

		// Token: 0x04000CE8 RID: 3304
		private static readonly IntPtr NativeMethodInfoPtr_TweenScaleUpItem_Private_Void_GameObject_Boolean_0;

		// Token: 0x04000CE9 RID: 3305
		private static readonly IntPtr NativeMethodInfoPtr_TweenScaleUpItem_OnTweenComplete_Private_Void_Il2CppReferenceArray_1_SpawnResource_0;

		// Token: 0x04000CEA RID: 3306
		private static readonly IntPtr NativeMethodInfoPtr_HasAttached_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000CEB RID: 3307
		private static readonly IntPtr NativeMethodInfoPtr_DestroyAttached_Public_Void_0;

		// Token: 0x04000CEC RID: 3308
		private static readonly IntPtr NativeMethodInfoPtr_DestroyAttachedModel_Public_Void_0;

		// Token: 0x04000CED RID: 3309
		private static readonly IntPtr NativeMethodInfoPtr_AddUpgrade_Public_Void_Upgrade_0;

		// Token: 0x04000CEE RID: 3310
		private static readonly IntPtr NativeMethodInfoPtr_HasUpgrade_Public_Virtual_Final_New_Boolean_Upgrade_0;

		// Token: 0x04000CEF RID: 3311
		private static readonly IntPtr NativeMethodInfoPtr_GetPlotId_Public_Virtual_Final_New_Id_0;

		// Token: 0x04000CF0 RID: 3312
		private static readonly IntPtr NativeMethodInfoPtr_ApplyUpgrades_Private_Void_IEnumerable_1_Upgrade_Boolean_0;

		// Token: 0x04000CF1 RID: 3313
		private static readonly IntPtr NativeMethodInfoPtr_GetAttachedCropId_Public_IdentifiableType_0;

		// Token: 0x04000CF2 RID: 3314
		private static readonly IntPtr NativeMethodInfoPtr_GetAttachedDeathTime_Public_Double_0;

		// Token: 0x04000CF3 RID: 3315
		private static readonly IntPtr NativeMethodInfoPtr_PreventActorsDelayedUnhibernation_Private_Void_0;

		// Token: 0x04000CF4 RID: 3316
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F78 RID: 3960
		[OriginalName("Assembly-CSharp.dll", "", "Id")]
		public enum Id
		{
			// Token: 0x0400CF84 RID: 53124
			NONE,
			// Token: 0x0400CF85 RID: 53125
			EMPTY,
			// Token: 0x0400CF86 RID: 53126
			CORRAL,
			// Token: 0x0400CF87 RID: 53127
			COOP,
			// Token: 0x0400CF88 RID: 53128
			GARDEN,
			// Token: 0x0400CF89 RID: 53129
			SILO,
			// Token: 0x0400CF8A RID: 53130
			POND,
			// Token: 0x0400CF8B RID: 53131
			INCINERATOR
		}

		// Token: 0x02000F79 RID: 3961
		public class IdComparer : Il2CppSystem.Object
		{
			// Token: 0x06014184 RID: 82308 RVA: 0x004E8C20 File Offset: 0x004E6E20
			// Note: this type is marked as 'beforefieldinit'.
			static IdComparer()
			{
				Il2CppClassPointerStore<LandPlot.IdComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "IdComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlot.IdComparer>.NativeClassPtr);
				LandPlot.IdComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Id_Id_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot.IdComparer>.NativeClassPtr, 100665598);
				LandPlot.IdComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Id_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot.IdComparer>.NativeClassPtr, 100665599);
				LandPlot.IdComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot.IdComparer>.NativeClassPtr, 100665600);
			}

			// Token: 0x06014185 RID: 82309 RVA: 0x004E8C88 File Offset: 0x004E6E88
			[CallerCount(0)]
			public unsafe virtual bool Equals(LandPlot.Id id1, LandPlot.Id id2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id1;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id2;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.IdComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Id_Id_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014186 RID: 82310 RVA: 0x004E8CE0 File Offset: 0x004E6EE0
			[CallerCount(0)]
			public unsafe virtual int GetHashCode(LandPlot.Id obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref obj;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.IdComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Id_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014187 RID: 82311 RVA: 0x004E8D2C File Offset: 0x004E6F2C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IdComparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlot.IdComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.IdComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014188 RID: 82312 RVA: 0x000ACFF8 File Offset: 0x000AB1F8
			public IdComparer(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0400CF8C RID: 53132
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Id_Id_0;

			// Token: 0x0400CF8D RID: 53133
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Id_0;

			// Token: 0x0400CF8E RID: 53134
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000F7A RID: 3962
		[OriginalName("Assembly-CSharp.dll", "", "Upgrade")]
		public enum Upgrade
		{
			// Token: 0x0400CF90 RID: 53136
			NONE,
			// Token: 0x0400CF91 RID: 53137
			WALLS,
			// Token: 0x0400CF92 RID: 53138
			MUSIC_BOX,
			// Token: 0x0400CF93 RID: 53139
			STORAGE2,
			// Token: 0x0400CF94 RID: 53140
			STORAGE3,
			// Token: 0x0400CF95 RID: 53141
			STORAGE4,
			// Token: 0x0400CF96 RID: 53142
			SOIL,
			// Token: 0x0400CF97 RID: 53143
			SPRINKLER,
			// Token: 0x0400CF98 RID: 53144
			SCARESLIME,
			// Token: 0x0400CF99 RID: 53145
			FEEDER,
			// Token: 0x0400CF9A RID: 53146
			VITAMIZER,
			// Token: 0x0400CF9B RID: 53147
			AIR_NET,
			// Token: 0x0400CF9C RID: 53148
			PLORT_COLLECTOR,
			// Token: 0x0400CF9D RID: 53149
			SOLAR_SHIELD,
			// Token: 0x0400CF9E RID: 53150
			ASH_TROUGH,
			// Token: 0x0400CF9F RID: 53151
			MIRACLE_MIX,
			// Token: 0x0400CFA0 RID: 53152
			DELUXE_GARDEN,
			// Token: 0x0400CFA1 RID: 53153
			DELUXE_COOP,
			// Token: 0x0400CFA2 RID: 53154
			PLORT_COLLECTOR_POND,
			// Token: 0x0400CFA3 RID: 53155
			PLORT_COLLECTOR_INCINERATOR,
			// Token: 0x0400CFA4 RID: 53156
			STORAGE_CAPACITY_INCREASE
		}

		// Token: 0x02000F7B RID: 3963
		public class UpgradeEqualityComparer : Il2CppSystem.Object
		{
			// Token: 0x06014189 RID: 82313 RVA: 0x004E8D68 File Offset: 0x004E6F68
			// Note: this type is marked as 'beforefieldinit'.
			static UpgradeEqualityComparer()
			{
				Il2CppClassPointerStore<LandPlot.UpgradeEqualityComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "UpgradeEqualityComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlot.UpgradeEqualityComparer>.NativeClassPtr);
				LandPlot.UpgradeEqualityComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Upgrade_Upgrade_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot.UpgradeEqualityComparer>.NativeClassPtr, 100665601);
				LandPlot.UpgradeEqualityComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Upgrade_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot.UpgradeEqualityComparer>.NativeClassPtr, 100665602);
				LandPlot.UpgradeEqualityComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot.UpgradeEqualityComparer>.NativeClassPtr, 100665603);
			}

			// Token: 0x0601418A RID: 82314 RVA: 0x004E8DD0 File Offset: 0x004E6FD0
			[CallerCount(0)]
			public unsafe virtual bool Equals(LandPlot.Upgrade a, LandPlot.Upgrade b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref a;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.UpgradeEqualityComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Upgrade_Upgrade_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601418B RID: 82315 RVA: 0x004E8E28 File Offset: 0x004E7028
			[CallerCount(0)]
			public unsafe virtual int GetHashCode(LandPlot.Upgrade obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref obj;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.UpgradeEqualityComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Upgrade_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601418C RID: 82316 RVA: 0x004E8E74 File Offset: 0x004E7074
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UpgradeEqualityComparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlot.UpgradeEqualityComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.UpgradeEqualityComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601418D RID: 82317 RVA: 0x000AD001 File Offset: 0x000AB201
			public UpgradeEqualityComparer(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0400CFA5 RID: 53157
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_Upgrade_Upgrade_0;

			// Token: 0x0400CFA6 RID: 53158
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_Upgrade_0;

			// Token: 0x0400CFA7 RID: 53159
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000F7C RID: 3964
		[ObfuscatedName("LandPlot+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601418E RID: 82318 RVA: 0x004E8EB0 File Offset: 0x004E70B0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<LandPlot.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlot.__c>.NativeClassPtr);
				LandPlot.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot.__c>.NativeClassPtr, "<>9");
				LandPlot.__c.NativeFieldInfoPtr___9__25_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot.__c>.NativeClassPtr, "<>9__25_0");
				LandPlot.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot.__c>.NativeClassPtr, 100665605);
				LandPlot.__c.NativeMethodInfoPtr__GetCountInRanch_b__25_0_Internal_Boolean_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot.__c>.NativeClassPtr, 100665606);
			}

			// Token: 0x0601418F RID: 82319 RVA: 0x004E8F2C File Offset: 0x004E712C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlot.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014190 RID: 82320 RVA: 0x004E8F68 File Offset: 0x004E7168
			[CallerCount(0)]
			public unsafe bool _GetCountInRanch_b__25_0(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.__c.NativeMethodInfoPtr__GetCountInRanch_b__25_0_Internal_Boolean_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014191 RID: 82321 RVA: 0x000AD00A File Offset: 0x000AB20A
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170067E7 RID: 26599
			// (get) Token: 0x06014192 RID: 82322 RVA: 0x004E8FB8 File Offset: 0x004E71B8
			// (set) Token: 0x06014193 RID: 82323 RVA: 0x000AD013 File Offset: 0x000AB213
			public unsafe static LandPlot.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlot.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlot.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlot.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067E8 RID: 26600
			// (get) Token: 0x06014194 RID: 82324 RVA: 0x004E8FE0 File Offset: 0x004E71E0
			// (set) Token: 0x06014195 RID: 82325 RVA: 0x000AD025 File Offset: 0x000AB225
			public unsafe static Func<RanchMetadata.LandPlotMetadata, bool> __9__25_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlot.__c.NativeFieldInfoPtr___9__25_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.LandPlotMetadata, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlot.__c.NativeFieldInfoPtr___9__25_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CFA8 RID: 53160
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400CFA9 RID: 53161
			private static readonly IntPtr NativeFieldInfoPtr___9__25_0;

			// Token: 0x0400CFAA RID: 53162
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CFAB RID: 53163
			private static readonly IntPtr NativeMethodInfoPtr__GetCountInRanch_b__25_0_Internal_Boolean_LandPlotMetadata_0;
		}

		// Token: 0x02000F7D RID: 3965
		[ObfuscatedName("LandPlot+<>c__DisplayClass27_0")]
		public sealed class __c__DisplayClass27_0 : Il2CppSystem.Object
		{
			// Token: 0x06014196 RID: 82326 RVA: 0x004E9008 File Offset: 0x004E7208
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass27_0()
			{
				Il2CppClassPointerStore<LandPlot.__c__DisplayClass27_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LandPlot>.NativeClassPtr, "<>c__DisplayClass27_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlot.__c__DisplayClass27_0>.NativeClassPtr);
				LandPlot.__c__DisplayClass27_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot.__c__DisplayClass27_0>.NativeClassPtr, "<>4__this");
				LandPlot.__c__DisplayClass27_0.NativeFieldInfoPtr_spawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot.__c__DisplayClass27_0>.NativeClassPtr, "spawners");
				LandPlot.__c__DisplayClass27_0.NativeFieldInfoPtr___9__0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlot.__c__DisplayClass27_0>.NativeClassPtr, "<>9__0");
				LandPlot.__c__DisplayClass27_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot.__c__DisplayClass27_0>.NativeClassPtr, 100665607);
				LandPlot.__c__DisplayClass27_0.NativeMethodInfoPtr__TweenScaleUpItem_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlot.__c__DisplayClass27_0>.NativeClassPtr, 100665608);
			}

			// Token: 0x06014197 RID: 82327 RVA: 0x004E9098 File Offset: 0x004E7298
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass27_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlot.__c__DisplayClass27_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.__c__DisplayClass27_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014198 RID: 82328 RVA: 0x004E90D4 File Offset: 0x004E72D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54145, XrefRangeEnd = 54147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _TweenScaleUpItem_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlot.__c__DisplayClass27_0.NativeMethodInfoPtr__TweenScaleUpItem_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014199 RID: 82329 RVA: 0x000AD037 File Offset: 0x000AB237
			public __c__DisplayClass27_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170067E9 RID: 26601
			// (get) Token: 0x0601419A RID: 82330 RVA: 0x004E9108 File Offset: 0x004E7308
			// (set) Token: 0x0601419B RID: 82331 RVA: 0x000AD040 File Offset: 0x000AB240
			public unsafe LandPlot __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.__c__DisplayClass27_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlot>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.__c__DisplayClass27_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067EA RID: 26602
			// (get) Token: 0x0601419C RID: 82332 RVA: 0x004E9138 File Offset: 0x004E7338
			// (set) Token: 0x0601419D RID: 82333 RVA: 0x000AD05F File Offset: 0x000AB25F
			public unsafe Il2CppReferenceArray<SpawnResource> spawners
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.__c__DisplayClass27_0.NativeFieldInfoPtr_spawners);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SpawnResource>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.__c__DisplayClass27_0.NativeFieldInfoPtr_spawners), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067EB RID: 26603
			// (get) Token: 0x0601419E RID: 82334 RVA: 0x004E9168 File Offset: 0x004E7368
			// (set) Token: 0x0601419F RID: 82335 RVA: 0x000AD07E File Offset: 0x000AB27E
			public unsafe TweenCallback __9__0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.__c__DisplayClass27_0.NativeFieldInfoPtr___9__0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TweenCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlot.__c__DisplayClass27_0.NativeFieldInfoPtr___9__0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CFAC RID: 53164
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400CFAD RID: 53165
			private static readonly IntPtr NativeFieldInfoPtr_spawners;

			// Token: 0x0400CFAE RID: 53166
			private static readonly IntPtr NativeFieldInfoPtr___9__0;

			// Token: 0x0400CFAF RID: 53167
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CFB0 RID: 53168
			private static readonly IntPtr NativeMethodInfoPtr__TweenScaleUpItem_b__0_Internal_Void_0;
		}
	}
}
