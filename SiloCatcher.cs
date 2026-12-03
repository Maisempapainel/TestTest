using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000EC RID: 236
	public class SiloCatcher : SRBehaviour
	{
		// Token: 0x0600152F RID: 5423 RVA: 0x00120F94 File Offset: 0x0011F194
		// Note: this type is marked as 'beforefieldinit'.
		static SiloCatcher()
		{
			Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SiloCatcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr);
			SiloCatcher.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "Type");
			SiloCatcher.NativeFieldInfoPtr_StoreFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "StoreFX");
			SiloCatcher.NativeFieldInfoPtr_SlotIdx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "SlotIdx");
			SiloCatcher.NativeFieldInfoPtr_DropContentsOnDestroy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "DropContentsOnDestroy");
			SiloCatcher.NativeFieldInfoPtr__itemDepositedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_itemDepositedEvent");
			SiloCatcher.NativeFieldInfoPtr__depositorPortAnimator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_depositorPortAnimator");
			SiloCatcher.NativeFieldInfoPtr__regionMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_regionMember");
			SiloCatcher.NativeFieldInfoPtr__gameModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_gameModel");
			SiloCatcher.NativeFieldInfoPtr_EXCHANGE_TRIGGER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "EXCHANGE_TRIGGER");
			SiloCatcher.NativeFieldInfoPtr_IS_ACTIVE_PARAMETER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "IS_ACTIVE_PARAMETER");
			SiloCatcher.NativeFieldInfoPtr__hasStarted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_hasStarted");
			SiloCatcher.NativeFieldInfoPtr__gadget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_gadget");
			SiloCatcher.NativeFieldInfoPtr__transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_transform");
			SiloCatcher.NativeFieldInfoPtr__collectedThisFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_collectedThisFrame");
			SiloCatcher.NativeFieldInfoPtr__storageSilo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_storageSilo");
			SiloCatcher.NativeFieldInfoPtr__ranchMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_ranchMetadata");
			SiloCatcher.NativeFieldInfoPtr__audioSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_audioSource");
			SiloCatcher.NativeFieldInfoPtr__accelerationInput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_accelerationInput");
			SiloCatcher.NativeFieldInfoPtr_EJECT_RATE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "EJECT_RATE");
			SiloCatcher.NativeFieldInfoPtr_EJECT_DIST = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "EJECT_DIST");
			SiloCatcher.NativeFieldInfoPtr_MAX_ANGLE_DEGS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "MAX_ANGLE_DEGS");
			SiloCatcher.NativeFieldInfoPtr_RAYCAST_LAYER_MASK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "RAYCAST_LAYER_MASK");
			SiloCatcher.NativeFieldInfoPtr__nextEject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_nextEject");
			SiloCatcher.NativeFieldInfoPtr__accelerationOutput = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, "_accelerationOutput");
			SiloCatcher.NativeMethodInfoPtr_get_Position_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665663);
			SiloCatcher.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665664);
			SiloCatcher.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665665);
			SiloCatcher.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665666);
			SiloCatcher.NativeMethodInfoPtr_RegisterToRanchMetadata_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665667);
			SiloCatcher.NativeMethodInfoPtr_DropContent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665668);
			SiloCatcher.NativeMethodInfoPtr_TryToActivate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665669);
			SiloCatcher.NativeMethodInfoPtr_IsActive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665670);
			SiloCatcher.NativeMethodInfoPtr_CanDroneDeposit_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665671);
			SiloCatcher.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665672);
			SiloCatcher.NativeMethodInfoPtr_LateUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665673);
			SiloCatcher.NativeMethodInfoPtr_Insert_Private_Boolean_IdentifiableType_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665674);
			SiloCatcher.NativeMethodInfoPtr_GetVacShootSpeedFactor_Public_Virtual_Final_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665675);
			SiloCatcher.NativeMethodInfoPtr_OnTriggerStay_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665676);
			SiloCatcher.NativeMethodInfoPtr_Remove_Private_Boolean_byref_IdentifiableType_byref_AmmoMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665677);
			SiloCatcher.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665678);
			SiloCatcher.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665679);
			SiloCatcher.NativeMethodInfoPtr_OnUserDestroyed_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665680);
			SiloCatcher.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr, 100665681);
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x00121320 File Offset: 0x0011F520
		public unsafe Vector3 Position
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 55090, RefRangeEnd = 55091, XrefRangeStart = 55089, XrefRangeEnd = 55090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_get_Position_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001531 RID: 5425 RVA: 0x0012135C File Offset: 0x0011F55C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55091, XrefRangeEnd = 55114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x00121390 File Offset: 0x0011F590
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55114, XrefRangeEnd = 55153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001533 RID: 5427 RVA: 0x001213C4 File Offset: 0x0011F5C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55153, XrefRangeEnd = 55172, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001534 RID: 5428 RVA: 0x001213F8 File Offset: 0x0011F5F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55172, XrefRangeEnd = 55188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterToRanchMetadata()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_RegisterToRanchMetadata_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001535 RID: 5429 RVA: 0x0012142C File Offset: 0x0011F62C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 55207, RefRangeEnd = 55208, XrefRangeStart = 55188, XrefRangeEnd = 55207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DropContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_DropContent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001536 RID: 5430 RVA: 0x00121460 File Offset: 0x0011F660
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 55218, RefRangeEnd = 55225, XrefRangeStart = 55208, XrefRangeEnd = 55218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryToActivate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_TryToActivate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x00121494 File Offset: 0x0011F694
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 55230, RefRangeEnd = 55233, XrefRangeStart = 55225, XrefRangeEnd = 55230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_IsActive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x001214D0 File Offset: 0x0011F6D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 55236, RefRangeEnd = 55237, XrefRangeStart = 55233, XrefRangeEnd = 55236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanDroneDeposit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_CanDroneDeposit_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001539 RID: 5433 RVA: 0x0012150C File Offset: 0x0011F70C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55237, XrefRangeEnd = 55304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x00121550 File Offset: 0x0011F750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55304, XrefRangeEnd = 55308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_LateUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x00121584 File Offset: 0x0011F784
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 55315, RefRangeEnd = 55316, XrefRangeStart = 55308, XrefRangeEnd = 55315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Insert(IdentifiableType id, GameObject inserted)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(inserted);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_Insert_Private_Boolean_IdentifiableType_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x001215E4 File Offset: 0x0011F7E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55316, XrefRangeEnd = 55318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual float GetVacShootSpeedFactor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_GetVacShootSpeedFactor_Public_Virtual_Final_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x00121620 File Offset: 0x0011F820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55318, XrefRangeEnd = 55383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerStay(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_OnTriggerStay_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600153E RID: 5438 RVA: 0x00121664 File Offset: 0x0011F864
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 55395, RefRangeEnd = 55396, XrefRangeStart = 55383, XrefRangeEnd = 55395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Remove(out IdentifiableType id, out AmmoSlot.AmmoMetadata metadata)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_Remove_Private_Boolean_byref_IdentifiableType_byref_AmmoMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			id = ((intPtr5 == 0) ? null : new IdentifiableType(intPtr5));
			IntPtr intPtr6 = intPtr2;
			metadata = ((intPtr6 == 0) ? null : new AmmoSlot.AmmoMetadata(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600153F RID: 5439 RVA: 0x001216E8 File Offset: 0x0011F8E8
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001540 RID: 5440 RVA: 0x0012172C File Offset: 0x0011F92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55396, XrefRangeEnd = 55429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001541 RID: 5441 RVA: 0x00121770 File Offset: 0x0011F970
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55429, XrefRangeEnd = 55430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnUserDestroyed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr_OnUserDestroyed_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001542 RID: 5442 RVA: 0x001217A4 File Offset: 0x0011F9A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 55430, XrefRangeEnd = 55448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SiloCatcher() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SiloCatcher>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloCatcher.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001543 RID: 5443 RVA: 0x0000D0FC File Offset: 0x0000B2FC
		public SiloCatcher(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001544 RID: 5444 RVA: 0x001217E0 File Offset: 0x0011F9E0
		// (set) Token: 0x06001545 RID: 5445 RVA: 0x0000D105 File Offset: 0x0000B305
		public unsafe SiloCatcherType Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr_Type)) = value;
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001546 RID: 5446 RVA: 0x00121808 File Offset: 0x0011FA08
		// (set) Token: 0x06001547 RID: 5447 RVA: 0x0000D120 File Offset: 0x0000B320
		public unsafe GameObject StoreFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr_StoreFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr_StoreFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001548 RID: 5448 RVA: 0x00121838 File Offset: 0x0011FA38
		// (set) Token: 0x06001549 RID: 5449 RVA: 0x0000D13F File Offset: 0x0000B33F
		public unsafe int SlotIdx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr_SlotIdx);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr_SlotIdx)) = value;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x0600154A RID: 5450 RVA: 0x00121860 File Offset: 0x0011FA60
		// (set) Token: 0x0600154B RID: 5451 RVA: 0x0000D15A File Offset: 0x0000B35A
		public unsafe bool DropContentsOnDestroy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr_DropContentsOnDestroy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr_DropContentsOnDestroy)) = value;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x0600154C RID: 5452 RVA: 0x00121888 File Offset: 0x0011FA88
		// (set) Token: 0x0600154D RID: 5453 RVA: 0x0000D175 File Offset: 0x0000B375
		public unsafe IdentifiableEventProducer _itemDepositedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__itemDepositedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__itemDepositedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x0600154E RID: 5454 RVA: 0x001218B8 File Offset: 0x0011FAB8
		// (set) Token: 0x0600154F RID: 5455 RVA: 0x0000D194 File Offset: 0x0000B394
		public unsafe Animator _depositorPortAnimator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__depositorPortAnimator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__depositorPortAnimator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001550 RID: 5456 RVA: 0x001218E8 File Offset: 0x0011FAE8
		// (set) Token: 0x06001551 RID: 5457 RVA: 0x0000D1B3 File Offset: 0x0000B3B3
		public unsafe RegionMember _regionMember
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__regionMember);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegionMember>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__regionMember), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001552 RID: 5458 RVA: 0x00121918 File Offset: 0x0011FB18
		// (set) Token: 0x06001553 RID: 5459 RVA: 0x0000D1D2 File Offset: 0x0000B3D2
		public unsafe GameModel _gameModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__gameModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__gameModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001554 RID: 5460 RVA: 0x00121948 File Offset: 0x0011FB48
		// (set) Token: 0x06001555 RID: 5461 RVA: 0x0000D1F1 File Offset: 0x0000B3F1
		public unsafe static int EXCHANGE_TRIGGER
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(SiloCatcher.NativeFieldInfoPtr_EXCHANGE_TRIGGER, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SiloCatcher.NativeFieldInfoPtr_EXCHANGE_TRIGGER, (void*)(&value));
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001556 RID: 5462 RVA: 0x00121964 File Offset: 0x0011FB64
		// (set) Token: 0x06001557 RID: 5463 RVA: 0x0000D1FF File Offset: 0x0000B3FF
		public unsafe static int IS_ACTIVE_PARAMETER
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(SiloCatcher.NativeFieldInfoPtr_IS_ACTIVE_PARAMETER, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SiloCatcher.NativeFieldInfoPtr_IS_ACTIVE_PARAMETER, (void*)(&value));
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001558 RID: 5464 RVA: 0x00121980 File Offset: 0x0011FB80
		// (set) Token: 0x06001559 RID: 5465 RVA: 0x0000D20D File Offset: 0x0000B40D
		public unsafe bool _hasStarted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__hasStarted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__hasStarted)) = value;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x0600155A RID: 5466 RVA: 0x001219A8 File Offset: 0x0011FBA8
		// (set) Token: 0x0600155B RID: 5467 RVA: 0x0000D228 File Offset: 0x0000B428
		public unsafe Gadget _gadget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__gadget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__gadget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x0600155C RID: 5468 RVA: 0x001219D8 File Offset: 0x0011FBD8
		// (set) Token: 0x0600155D RID: 5469 RVA: 0x0000D247 File Offset: 0x0000B447
		public unsafe Transform _transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__transform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__transform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x0600155E RID: 5470 RVA: 0x00121A08 File Offset: 0x0011FC08
		// (set) Token: 0x0600155F RID: 5471 RVA: 0x0000D266 File Offset: 0x0000B466
		public unsafe HashSet<GameObject> _collectedThisFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__collectedThisFrame);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__collectedThisFrame), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001560 RID: 5472 RVA: 0x00121A38 File Offset: 0x0011FC38
		// (set) Token: 0x06001561 RID: 5473 RVA: 0x0000D285 File Offset: 0x0000B485
		public unsafe SiloStorage _storageSilo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__storageSilo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SiloStorage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__storageSilo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001562 RID: 5474 RVA: 0x00121A68 File Offset: 0x0011FC68
		// (set) Token: 0x06001563 RID: 5475 RVA: 0x0000D2A4 File Offset: 0x0000B4A4
		public unsafe RanchMetadata _ranchMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__ranchMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__ranchMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001564 RID: 5476 RVA: 0x00121A98 File Offset: 0x0011FC98
		// (set) Token: 0x06001565 RID: 5477 RVA: 0x0000D2C3 File Offset: 0x0000B4C3
		public unsafe SECTR_AudioSource _audioSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__audioSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__audioSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001566 RID: 5478 RVA: 0x00121AC8 File Offset: 0x0011FCC8
		// (set) Token: 0x06001567 RID: 5479 RVA: 0x0000D2E2 File Offset: 0x0000B4E2
		public unsafe VacAccelerationHelper _accelerationInput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__accelerationInput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VacAccelerationHelper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__accelerationInput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001568 RID: 5480 RVA: 0x00121AF8 File Offset: 0x0011FCF8
		// (set) Token: 0x06001569 RID: 5481 RVA: 0x0000D301 File Offset: 0x0000B501
		public unsafe static float EJECT_RATE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(SiloCatcher.NativeFieldInfoPtr_EJECT_RATE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SiloCatcher.NativeFieldInfoPtr_EJECT_RATE, (void*)(&value));
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x00121B14 File Offset: 0x0011FD14
		// (set) Token: 0x0600156B RID: 5483 RVA: 0x0000D30F File Offset: 0x0000B50F
		public unsafe static float EJECT_DIST
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(SiloCatcher.NativeFieldInfoPtr_EJECT_DIST, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SiloCatcher.NativeFieldInfoPtr_EJECT_DIST, (void*)(&value));
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x0600156C RID: 5484 RVA: 0x00121B30 File Offset: 0x0011FD30
		// (set) Token: 0x0600156D RID: 5485 RVA: 0x0000D31D File Offset: 0x0000B51D
		public unsafe static float MAX_ANGLE_DEGS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(SiloCatcher.NativeFieldInfoPtr_MAX_ANGLE_DEGS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SiloCatcher.NativeFieldInfoPtr_MAX_ANGLE_DEGS, (void*)(&value));
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x0600156E RID: 5486 RVA: 0x00121B4C File Offset: 0x0011FD4C
		// (set) Token: 0x0600156F RID: 5487 RVA: 0x0000D32B File Offset: 0x0000B52B
		public unsafe static int RAYCAST_LAYER_MASK
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(SiloCatcher.NativeFieldInfoPtr_RAYCAST_LAYER_MASK, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SiloCatcher.NativeFieldInfoPtr_RAYCAST_LAYER_MASK, (void*)(&value));
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001570 RID: 5488 RVA: 0x00121B68 File Offset: 0x0011FD68
		// (set) Token: 0x06001571 RID: 5489 RVA: 0x0000D339 File Offset: 0x0000B539
		public unsafe double _nextEject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__nextEject);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__nextEject)) = value;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001572 RID: 5490 RVA: 0x00121B90 File Offset: 0x0011FD90
		// (set) Token: 0x06001573 RID: 5491 RVA: 0x0000D354 File Offset: 0x0000B554
		public unsafe VacAccelerationHelper _accelerationOutput
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__accelerationOutput);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VacAccelerationHelper>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloCatcher.NativeFieldInfoPtr__accelerationOutput), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D57 RID: 3415
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x04000D58 RID: 3416
		private static readonly IntPtr NativeFieldInfoPtr_StoreFX;

		// Token: 0x04000D59 RID: 3417
		private static readonly IntPtr NativeFieldInfoPtr_SlotIdx;

		// Token: 0x04000D5A RID: 3418
		private static readonly IntPtr NativeFieldInfoPtr_DropContentsOnDestroy;

		// Token: 0x04000D5B RID: 3419
		private static readonly IntPtr NativeFieldInfoPtr__itemDepositedEvent;

		// Token: 0x04000D5C RID: 3420
		private static readonly IntPtr NativeFieldInfoPtr__depositorPortAnimator;

		// Token: 0x04000D5D RID: 3421
		private static readonly IntPtr NativeFieldInfoPtr__regionMember;

		// Token: 0x04000D5E RID: 3422
		private static readonly IntPtr NativeFieldInfoPtr__gameModel;

		// Token: 0x04000D5F RID: 3423
		private static readonly IntPtr NativeFieldInfoPtr_EXCHANGE_TRIGGER;

		// Token: 0x04000D60 RID: 3424
		private static readonly IntPtr NativeFieldInfoPtr_IS_ACTIVE_PARAMETER;

		// Token: 0x04000D61 RID: 3425
		private static readonly IntPtr NativeFieldInfoPtr__hasStarted;

		// Token: 0x04000D62 RID: 3426
		private static readonly IntPtr NativeFieldInfoPtr__gadget;

		// Token: 0x04000D63 RID: 3427
		private static readonly IntPtr NativeFieldInfoPtr__transform;

		// Token: 0x04000D64 RID: 3428
		private static readonly IntPtr NativeFieldInfoPtr__collectedThisFrame;

		// Token: 0x04000D65 RID: 3429
		private static readonly IntPtr NativeFieldInfoPtr__storageSilo;

		// Token: 0x04000D66 RID: 3430
		private static readonly IntPtr NativeFieldInfoPtr__ranchMetadata;

		// Token: 0x04000D67 RID: 3431
		private static readonly IntPtr NativeFieldInfoPtr__audioSource;

		// Token: 0x04000D68 RID: 3432
		private static readonly IntPtr NativeFieldInfoPtr__accelerationInput;

		// Token: 0x04000D69 RID: 3433
		private static readonly IntPtr NativeFieldInfoPtr_EJECT_RATE;

		// Token: 0x04000D6A RID: 3434
		private static readonly IntPtr NativeFieldInfoPtr_EJECT_DIST;

		// Token: 0x04000D6B RID: 3435
		private static readonly IntPtr NativeFieldInfoPtr_MAX_ANGLE_DEGS;

		// Token: 0x04000D6C RID: 3436
		private static readonly IntPtr NativeFieldInfoPtr_RAYCAST_LAYER_MASK;

		// Token: 0x04000D6D RID: 3437
		private static readonly IntPtr NativeFieldInfoPtr__nextEject;

		// Token: 0x04000D6E RID: 3438
		private static readonly IntPtr NativeFieldInfoPtr__accelerationOutput;

		// Token: 0x04000D6F RID: 3439
		private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_get_Vector3_0;

		// Token: 0x04000D70 RID: 3440
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04000D71 RID: 3441
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04000D72 RID: 3442
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04000D73 RID: 3443
		private static readonly IntPtr NativeMethodInfoPtr_RegisterToRanchMetadata_Private_Void_0;

		// Token: 0x04000D74 RID: 3444
		private static readonly IntPtr NativeMethodInfoPtr_DropContent_Private_Void_0;

		// Token: 0x04000D75 RID: 3445
		private static readonly IntPtr NativeMethodInfoPtr_TryToActivate_Public_Void_0;

		// Token: 0x04000D76 RID: 3446
		private static readonly IntPtr NativeMethodInfoPtr_IsActive_Public_Boolean_0;

		// Token: 0x04000D77 RID: 3447
		private static readonly IntPtr NativeMethodInfoPtr_CanDroneDeposit_Public_Boolean_0;

		// Token: 0x04000D78 RID: 3448
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0;

		// Token: 0x04000D79 RID: 3449
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Public_Void_0;

		// Token: 0x04000D7A RID: 3450
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Private_Boolean_IdentifiableType_GameObject_0;

		// Token: 0x04000D7B RID: 3451
		private static readonly IntPtr NativeMethodInfoPtr_GetVacShootSpeedFactor_Public_Virtual_Final_New_Single_0;

		// Token: 0x04000D7C RID: 3452
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerStay_Public_Void_Collider_0;

		// Token: 0x04000D7D RID: 3453
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Private_Boolean_byref_IdentifiableType_byref_AmmoMetadata_0;

		// Token: 0x04000D7E RID: 3454
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0;

		// Token: 0x04000D7F RID: 3455
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0;

		// Token: 0x04000D80 RID: 3456
		private static readonly IntPtr NativeMethodInfoPtr_OnUserDestroyed_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000D81 RID: 3457
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
