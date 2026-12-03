using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Map;
using Il2CppMonomiPark.SlimeRancher.VFX.Labyrinth;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000231 RID: 561
	public class PlortDepositor : IdHandler
	{
		// Token: 0x060033FD RID: 13309 RVA: 0x0017F7F0 File Offset: 0x0017D9F0
		// Note: this type is marked as 'beforefieldinit'.
		static PlortDepositor()
		{
			Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlortDepositor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr);
			PlortDepositor.NativeFieldInfoPtr__fillAmount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_fillAmount");
			PlortDepositor.NativeFieldInfoPtr__catchIdentifiableType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_catchIdentifiableType");
			PlortDepositor.NativeFieldInfoPtr__activateOnFill = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_activateOnFill");
			PlortDepositor.NativeFieldInfoPtr__fillOnAwake = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_fillOnAwake");
			PlortDepositor.NativeFieldInfoPtr__localFillCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_localFillCue");
			PlortDepositor.NativeFieldInfoPtr__plortDepositorFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_plortDepositorFX");
			PlortDepositor.NativeFieldInfoPtr__rewarder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_rewarder");
			PlortDepositor.NativeFieldInfoPtr__radialObjectDiscoveryTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_radialObjectDiscoveryTrigger");
			PlortDepositor.NativeFieldInfoPtr__puzLockable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_puzLockable");
			PlortDepositor.NativeFieldInfoPtr__gameModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_gameModel");
			PlortDepositor.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_model");
			PlortDepositor.NativeFieldInfoPtr_LOCK_CUE_DELAY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "LOCK_CUE_DELAY");
			PlortDepositor.NativeFieldInfoPtr__onFilledEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "_onFilledEvent");
			PlortDepositor.NativeMethodInfoPtr_get_DiscoveryTrigger_Private_get_RadialObjectDiscoveryTrigger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100668993);
			PlortDepositor.NativeMethodInfoPtr_get_IdentifiableTypeToCatch_Public_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100668994);
			PlortDepositor.NativeMethodInfoPtr_get_FillAmount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100668995);
			PlortDepositor.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100668996);
			PlortDepositor.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100668997);
			PlortDepositor.NativeMethodInfoPtr_RegisterLock_Public_Void_PuzzleSlotLockable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100668998);
			PlortDepositor.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100668999);
			PlortDepositor.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_PlortDepositorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669000);
			PlortDepositor.NativeMethodInfoPtr_InitLock_Protected_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669001);
			PlortDepositor.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_PlortDepositorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669002);
			PlortDepositor.NativeMethodInfoPtr_OnFilledChangedFromModel_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669003);
			PlortDepositor.NativeMethodInfoPtr_OnFilledChanged_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669004);
			PlortDepositor.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669005);
			PlortDepositor.NativeMethodInfoPtr_DelayedPlayLockCue_Public_IEnumerator_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669006);
			PlortDepositor.NativeMethodInfoPtr_IsLocked_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669007);
			PlortDepositor.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669008);
			PlortDepositor.NativeMethodInfoPtr_ActivateOnFill_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669009);
			PlortDepositor.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IStaticMapMarkerComponent_GetMapMarkerData_Private_Virtual_Final_New_IMapMarkerData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669010);
			PlortDepositor.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IStaticMapMarkerComponent_get_ShouldShowOnMap_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669011);
			PlortDepositor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, 100669012);
		}

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x060033FE RID: 13310 RVA: 0x0017FAB4 File Offset: 0x0017DCB4
		public unsafe RadialObjectDiscoveryTrigger DiscoveryTrigger
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88433, XrefRangeEnd = 88436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_get_DiscoveryTrigger_Private_get_RadialObjectDiscoveryTrigger_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadialObjectDiscoveryTrigger>(intPtr3) : null;
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x060033FF RID: 13311 RVA: 0x0017FAF4 File Offset: 0x0017DCF4
		public unsafe IdentifiableType IdentifiableTypeToCatch
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_get_IdentifiableTypeToCatch_Public_get_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}
		}

		// Token: 0x170010F4 RID: 4340
		// (get) Token: 0x06003400 RID: 13312 RVA: 0x0017FB34 File Offset: 0x0017DD34
		public unsafe int FillAmount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 88436, RefRangeEnd = 88437, XrefRangeStart = 88436, XrefRangeEnd = 88436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_get_FillAmount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003401 RID: 13313 RVA: 0x0017FB70 File Offset: 0x0017DD70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88437, XrefRangeEnd = 88443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003402 RID: 13314 RVA: 0x0017FBA4 File Offset: 0x0017DDA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88443, XrefRangeEnd = 88444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003403 RID: 13315 RVA: 0x0017FBD8 File Offset: 0x0017DDD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88444, XrefRangeEnd = 88446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterLock(PuzzleSlotLockable puzzleLockable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(puzzleLockable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_RegisterLock_Public_Void_PuzzleSlotLockable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003404 RID: 13316 RVA: 0x0017FC1C File Offset: 0x0017DE1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88446, XrefRangeEnd = 88456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003405 RID: 13317 RVA: 0x0017FC50 File Offset: 0x0017DE50
		[CallerCount(0)]
		public unsafe virtual void InitModel(PlortDepositorModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_PlortDepositorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003406 RID: 13318 RVA: 0x0017FC94 File Offset: 0x0017DE94
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 88461, RefRangeEnd = 88464, XrefRangeStart = 88456, XrefRangeEnd = 88461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitLock(bool isInstant = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isInstant;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_InitLock_Protected_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003407 RID: 13319 RVA: 0x0017FCD4 File Offset: 0x0017DED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88464, XrefRangeEnd = 88467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(PlortDepositorModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_PlortDepositorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003408 RID: 13320 RVA: 0x0017FD18 File Offset: 0x0017DF18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88467, XrefRangeEnd = 88468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnFilledChangedFromModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_OnFilledChangedFromModel_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003409 RID: 13321 RVA: 0x0017FD4C File Offset: 0x0017DF4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 88480, RefRangeEnd = 88482, XrefRangeStart = 88468, XrefRangeEnd = 88480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFilledChanged(bool isInstant = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isInstant;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_OnFilledChanged_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600340A RID: 13322 RVA: 0x0017FD8C File Offset: 0x0017DF8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88482, XrefRangeEnd = 88542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600340B RID: 13323 RVA: 0x0017FDD0 File Offset: 0x0017DFD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88542, XrefRangeEnd = 88548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator DelayedPlayLockCue(SECTR_AudioCue cue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_DelayedPlayLockCue_Public_IEnumerator_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600340C RID: 13324 RVA: 0x0017FE20 File Offset: 0x0017E020
		[CallerCount(0)]
		public unsafe bool IsLocked()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_IsLocked_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600340D RID: 13325 RVA: 0x0017FE5C File Offset: 0x0017E05C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88548, XrefRangeEnd = 88550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string IdPrefix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlortDepositor.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600340E RID: 13326 RVA: 0x0017FEA0 File Offset: 0x0017E0A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 88552, RefRangeEnd = 88553, XrefRangeStart = 88550, XrefRangeEnd = 88552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ActivateOnFill()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_ActivateOnFill_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600340F RID: 13327 RVA: 0x0017FED4 File Offset: 0x0017E0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88553, XrefRangeEnd = 88559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMapMarkerData MonomiPark_SlimeRancher_Map_IStaticMapMarkerComponent_GetMapMarkerData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IStaticMapMarkerComponent_GetMapMarkerData_Private_Virtual_Final_New_IMapMarkerData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMapMarkerData>(intPtr3) : null;
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06003410 RID: 13328 RVA: 0x0017FF14 File Offset: 0x0017E114
		public unsafe virtual bool ShouldShowOnMap
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88559, XrefRangeEnd = 88570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IStaticMapMarkerComponent_get_ShouldShowOnMap_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003411 RID: 13329 RVA: 0x0017FF50 File Offset: 0x0017E150
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortDepositor() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003412 RID: 13330 RVA: 0x0001DC8D File Offset: 0x0001BE8D
		public PlortDepositor(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x06003413 RID: 13331 RVA: 0x0017FF8C File Offset: 0x0017E18C
		// (set) Token: 0x06003414 RID: 13332 RVA: 0x0001DC96 File Offset: 0x0001BE96
		public unsafe int _fillAmount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__fillAmount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__fillAmount)) = value;
			}
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06003415 RID: 13333 RVA: 0x0017FFB4 File Offset: 0x0017E1B4
		// (set) Token: 0x06003416 RID: 13334 RVA: 0x0001DCB1 File Offset: 0x0001BEB1
		public unsafe IdentifiableType _catchIdentifiableType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__catchIdentifiableType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__catchIdentifiableType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06003417 RID: 13335 RVA: 0x0017FFE4 File Offset: 0x0017E1E4
		// (set) Token: 0x06003418 RID: 13336 RVA: 0x0001DCD0 File Offset: 0x0001BED0
		public unsafe Il2CppReferenceArray<GameObject> _activateOnFill
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__activateOnFill);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__activateOnFill), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x06003419 RID: 13337 RVA: 0x00180014 File Offset: 0x0017E214
		// (set) Token: 0x0600341A RID: 13338 RVA: 0x0001DCEF File Offset: 0x0001BEEF
		public unsafe bool _fillOnAwake
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__fillOnAwake);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__fillOnAwake)) = value;
			}
		}

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x0600341B RID: 13339 RVA: 0x0018003C File Offset: 0x0017E23C
		// (set) Token: 0x0600341C RID: 13340 RVA: 0x0001DD0A File Offset: 0x0001BF0A
		public unsafe SECTR_AudioCue _localFillCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__localFillCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__localFillCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x0600341D RID: 13341 RVA: 0x0018006C File Offset: 0x0017E26C
		// (set) Token: 0x0600341E RID: 13342 RVA: 0x0001DD29 File Offset: 0x0001BF29
		public unsafe PlortDepositorFX _plortDepositorFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__plortDepositorFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlortDepositorFX>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__plortDepositorFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x0600341F RID: 13343 RVA: 0x0018009C File Offset: 0x0017E29C
		// (set) Token: 0x06003420 RID: 13344 RVA: 0x0001DD48 File Offset: 0x0001BF48
		public unsafe TreasurePodRewarder _rewarder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__rewarder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TreasurePodRewarder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__rewarder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x06003421 RID: 13345 RVA: 0x001800CC File Offset: 0x0017E2CC
		// (set) Token: 0x06003422 RID: 13346 RVA: 0x0001DD67 File Offset: 0x0001BF67
		public unsafe RadialObjectDiscoveryTrigger _radialObjectDiscoveryTrigger
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__radialObjectDiscoveryTrigger);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RadialObjectDiscoveryTrigger>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__radialObjectDiscoveryTrigger), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x06003423 RID: 13347 RVA: 0x001800FC File Offset: 0x0017E2FC
		// (set) Token: 0x06003424 RID: 13348 RVA: 0x0001DD86 File Offset: 0x0001BF86
		public unsafe PuzzleSlotLockable _puzLockable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__puzLockable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PuzzleSlotLockable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__puzLockable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x06003425 RID: 13349 RVA: 0x0018012C File Offset: 0x0017E32C
		// (set) Token: 0x06003426 RID: 13350 RVA: 0x0001DDA5 File Offset: 0x0001BFA5
		public unsafe GameModel _gameModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__gameModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__gameModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x06003427 RID: 13351 RVA: 0x0018015C File Offset: 0x0017E35C
		// (set) Token: 0x06003428 RID: 13352 RVA: 0x0001DDC4 File Offset: 0x0001BFC4
		public unsafe PlortDepositorModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlortDepositorModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x06003429 RID: 13353 RVA: 0x0018018C File Offset: 0x0017E38C
		// (set) Token: 0x0600342A RID: 13354 RVA: 0x0001DDE3 File Offset: 0x0001BFE3
		public unsafe static float LOCK_CUE_DELAY
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlortDepositor.NativeFieldInfoPtr_LOCK_CUE_DELAY, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlortDepositor.NativeFieldInfoPtr_LOCK_CUE_DELAY, (void*)(&value));
			}
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x0600342B RID: 13355 RVA: 0x001801A8 File Offset: 0x0017E3A8
		// (set) Token: 0x0600342C RID: 13356 RVA: 0x0001DDF1 File Offset: 0x0001BFF1
		public unsafe StaticGameEvent _onFilledEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__onFilledEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StaticGameEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor.NativeFieldInfoPtr__onFilledEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400208E RID: 8334
		private static readonly IntPtr NativeFieldInfoPtr__fillAmount;

		// Token: 0x0400208F RID: 8335
		private static readonly IntPtr NativeFieldInfoPtr__catchIdentifiableType;

		// Token: 0x04002090 RID: 8336
		private static readonly IntPtr NativeFieldInfoPtr__activateOnFill;

		// Token: 0x04002091 RID: 8337
		private static readonly IntPtr NativeFieldInfoPtr__fillOnAwake;

		// Token: 0x04002092 RID: 8338
		private static readonly IntPtr NativeFieldInfoPtr__localFillCue;

		// Token: 0x04002093 RID: 8339
		private static readonly IntPtr NativeFieldInfoPtr__plortDepositorFX;

		// Token: 0x04002094 RID: 8340
		private static readonly IntPtr NativeFieldInfoPtr__rewarder;

		// Token: 0x04002095 RID: 8341
		private static readonly IntPtr NativeFieldInfoPtr__radialObjectDiscoveryTrigger;

		// Token: 0x04002096 RID: 8342
		private static readonly IntPtr NativeFieldInfoPtr__puzLockable;

		// Token: 0x04002097 RID: 8343
		private static readonly IntPtr NativeFieldInfoPtr__gameModel;

		// Token: 0x04002098 RID: 8344
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04002099 RID: 8345
		private static readonly IntPtr NativeFieldInfoPtr_LOCK_CUE_DELAY;

		// Token: 0x0400209A RID: 8346
		private static readonly IntPtr NativeFieldInfoPtr__onFilledEvent;

		// Token: 0x0400209B RID: 8347
		private static readonly IntPtr NativeMethodInfoPtr_get_DiscoveryTrigger_Private_get_RadialObjectDiscoveryTrigger_0;

		// Token: 0x0400209C RID: 8348
		private static readonly IntPtr NativeMethodInfoPtr_get_IdentifiableTypeToCatch_Public_get_IdentifiableType_0;

		// Token: 0x0400209D RID: 8349
		private static readonly IntPtr NativeMethodInfoPtr_get_FillAmount_Public_get_Int32_0;

		// Token: 0x0400209E RID: 8350
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x0400209F RID: 8351
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x040020A0 RID: 8352
		private static readonly IntPtr NativeMethodInfoPtr_RegisterLock_Public_Void_PuzzleSlotLockable_0;

		// Token: 0x040020A1 RID: 8353
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x040020A2 RID: 8354
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_PlortDepositorModel_0;

		// Token: 0x040020A3 RID: 8355
		private static readonly IntPtr NativeMethodInfoPtr_InitLock_Protected_Void_Boolean_0;

		// Token: 0x040020A4 RID: 8356
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_PlortDepositorModel_0;

		// Token: 0x040020A5 RID: 8357
		private static readonly IntPtr NativeMethodInfoPtr_OnFilledChangedFromModel_Public_Virtual_Final_New_Void_0;

		// Token: 0x040020A6 RID: 8358
		private static readonly IntPtr NativeMethodInfoPtr_OnFilledChanged_Private_Void_Boolean_0;

		// Token: 0x040020A7 RID: 8359
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0;

		// Token: 0x040020A8 RID: 8360
		private static readonly IntPtr NativeMethodInfoPtr_DelayedPlayLockCue_Public_IEnumerator_SECTR_AudioCue_0;

		// Token: 0x040020A9 RID: 8361
		private static readonly IntPtr NativeMethodInfoPtr_IsLocked_Public_Boolean_0;

		// Token: 0x040020AA RID: 8362
		private static readonly IntPtr NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0;

		// Token: 0x040020AB RID: 8363
		private static readonly IntPtr NativeMethodInfoPtr_ActivateOnFill_Private_Void_0;

		// Token: 0x040020AC RID: 8364
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IStaticMapMarkerComponent_GetMapMarkerData_Private_Virtual_Final_New_IMapMarkerData_0;

		// Token: 0x040020AD RID: 8365
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IStaticMapMarkerComponent_get_ShouldShowOnMap_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x040020AE RID: 8366
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001090 RID: 4240
		[ObfuscatedName("PlortDepositor+<DelayedPlayLockCue>d__29")]
		public sealed class _DelayedPlayLockCue_d__29 : Il2CppSystem.Object
		{
			// Token: 0x06014A69 RID: 84585 RVA: 0x00503C14 File Offset: 0x00501E14
			// Note: this type is marked as 'beforefieldinit'.
			static _DelayedPlayLockCue_d__29()
			{
				Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlortDepositor>.NativeClassPtr, "<DelayedPlayLockCue>d__29");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr);
				PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr, "<>1__state");
				PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr, "<>2__current");
				PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr, "<>4__this");
				PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr_cue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr, "cue");
				PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr, 100669013);
				PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr, 100669014);
				PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr, 100669015);
				PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr, 100669016);
				PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr, 100669017);
				PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr, 100669018);
			}

			// Token: 0x06014A6A RID: 84586 RVA: 0x00503D08 File Offset: 0x00501F08
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _DelayedPlayLockCue_d__29(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortDepositor._DelayedPlayLockCue_d__29>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014A6B RID: 84587 RVA: 0x00503D50 File Offset: 0x00501F50
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014A6C RID: 84588 RVA: 0x00503D84 File Offset: 0x00501F84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88423, XrefRangeEnd = 88428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17006A57 RID: 27223
			// (get) Token: 0x06014A6D RID: 84589 RVA: 0x00503DC0 File Offset: 0x00501FC0
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06014A6E RID: 84590 RVA: 0x00503E00 File Offset: 0x00502000
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 88428, XrefRangeEnd = 88433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17006A58 RID: 27224
			// (get) Token: 0x06014A6F RID: 84591 RVA: 0x00503E34 File Offset: 0x00502034
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortDepositor._DelayedPlayLockCue_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06014A70 RID: 84592 RVA: 0x000B1350 File Offset: 0x000AF550
			public _DelayedPlayLockCue_d__29(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006A53 RID: 27219
			// (get) Token: 0x06014A71 RID: 84593 RVA: 0x00503E74 File Offset: 0x00502074
			// (set) Token: 0x06014A72 RID: 84594 RVA: 0x000B1359 File Offset: 0x000AF559
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17006A54 RID: 27220
			// (get) Token: 0x06014A73 RID: 84595 RVA: 0x00503E9C File Offset: 0x0050209C
			// (set) Token: 0x06014A74 RID: 84596 RVA: 0x000B1374 File Offset: 0x000AF574
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006A55 RID: 27221
			// (get) Token: 0x06014A75 RID: 84597 RVA: 0x00503ECC File Offset: 0x005020CC
			// (set) Token: 0x06014A76 RID: 84598 RVA: 0x000B1393 File Offset: 0x000AF593
			public unsafe PlortDepositor __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlortDepositor>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006A56 RID: 27222
			// (get) Token: 0x06014A77 RID: 84599 RVA: 0x00503EFC File Offset: 0x005020FC
			// (set) Token: 0x06014A78 RID: 84600 RVA: 0x000B13B2 File Offset: 0x000AF5B2
			public unsafe SECTR_AudioCue cue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr_cue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortDepositor._DelayedPlayLockCue_d__29.NativeFieldInfoPtr_cue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400D583 RID: 54659
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400D584 RID: 54660
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400D585 RID: 54661
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400D586 RID: 54662
			private static readonly IntPtr NativeFieldInfoPtr_cue;

			// Token: 0x0400D587 RID: 54663
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400D588 RID: 54664
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400D589 RID: 54665
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400D58A RID: 54666
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400D58B RID: 54667
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400D58C RID: 54668
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
