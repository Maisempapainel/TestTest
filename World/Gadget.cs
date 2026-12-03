using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppMonomiPark.SlimeRancher.Springs;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000431 RID: 1073
	public class Gadget : Identifiable
	{
		// Token: 0x06005D51 RID: 23889 RVA: 0x00207230 File Offset: 0x00205430
		// Note: this type is marked as 'beforefieldinit'.
		static Gadget()
		{
			Il2CppClassPointerStore<Gadget>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "Gadget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Gadget>.NativeClassPtr);
			Gadget.NativeFieldInfoPtr_CooldownTimeGameHrs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "CooldownTimeGameHrs");
			Gadget.NativeFieldInfoPtr_FootprintRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "FootprintRadius");
			Gadget.NativeFieldInfoPtr_PlaceVFXOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "PlaceVFXOverride");
			Gadget.NativeFieldInfoPtr_PickedUpVFXOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "PickedUpVFXOverride");
			Gadget.NativeFieldInfoPtr_Bounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "Bounds");
			Gadget.NativeFieldInfoPtr_EnvironmentInteractionObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "EnvironmentInteractionObject");
			Gadget.NativeFieldInfoPtr_OverlayIgnoredObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "OverlayIgnoredObjects");
			Gadget.NativeFieldInfoPtr_CanBePickedUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "CanBePickedUp");
			Gadget.NativeFieldInfoPtr_AllowGadgetStackingOnTop = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "AllowGadgetStackingOnTop");
			Gadget.NativeFieldInfoPtr_CanStackOnStackableGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "CanStackOnStackableGadgets");
			Gadget.NativeFieldInfoPtr__BaseGadget_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "<BaseGadget>k__BackingField");
			Gadget.NativeFieldInfoPtr_IsInRanch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "IsInRanch");
			Gadget.NativeFieldInfoPtr_OnCooldownFinish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "OnCooldownFinish");
			Gadget.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_model");
			Gadget.NativeFieldInfoPtr__playerState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_playerState");
			Gadget.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_timeDir");
			Gadget.NativeFieldInfoPtr__gadgetDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_gadgetDir");
			Gadget.NativeFieldInfoPtr__regionRegistry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_regionRegistry");
			Gadget.NativeFieldInfoPtr__waitingObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_waitingObj");
			Gadget.NativeFieldInfoPtr__indicator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_indicator");
			Gadget.NativeFieldInfoPtr__lastWaitingMins = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_lastWaitingMins");
			Gadget.NativeFieldInfoPtr__isInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_isInitialized");
			Gadget.NativeFieldInfoPtr__triggeredCooldownOutro = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_triggeredCooldownOutro");
			Gadget.NativeFieldInfoPtr__chargeupTimePadding = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_chargeupTimePadding");
			Gadget.NativeFieldInfoPtr__groundedCheckVertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_groundedCheckVertices");
			Gadget.NativeFieldInfoPtr__placementSpring = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_placementSpring");
			Gadget.NativeFieldInfoPtr_GROUNDED_CHECK_RAY_MASK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "GROUNDED_CHECK_RAY_MASK");
			Gadget.NativeFieldInfoPtr_INITIAL_OVERLAP_CHECK_MASK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "INITIAL_OVERLAP_CHECK_MASK");
			Gadget.NativeFieldInfoPtr_INITIAL_OVERLAP_CHECK_FLOOR_TOLERANCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "INITIAL_OVERLAP_CHECK_FLOOR_TOLERANCE");
			Gadget.NativeFieldInfoPtr_OnGadgetPickedUpOrStored = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "OnGadgetPickedUpOrStored");
			Gadget.NativeFieldInfoPtr__pendingStackedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_pendingStackedGadgets");
			Gadget.NativeFieldInfoPtr__stackedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_stackedGadgets");
			Gadget.NativeFieldInfoPtr__updateIsInRanchRegions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "_updateIsInRanchRegions");
			Gadget.NativeMethodInfoPtr_get_BaseGadget_Public_get_Gadget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675395);
			Gadget.NativeMethodInfoPtr_set_BaseGadget_Public_set_Void_Gadget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675396);
			Gadget.NativeMethodInfoPtr_get_IdentTypeAsDefinition_Public_get_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675397);
			Gadget.NativeMethodInfoPtr_add_OnCooldownFinish_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675398);
			Gadget.NativeMethodInfoPtr_remove_OnCooldownFinish_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675399);
			Gadget.NativeMethodInfoPtr_add_OnGadgetPickedUpOrStored_Public_add_Void_OnGadgetPickedUpOrStoredDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675400);
			Gadget.NativeMethodInfoPtr_remove_OnGadgetPickedUpOrStored_Public_rem_Void_OnGadgetPickedUpOrStoredDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675401);
			Gadget.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675402);
			Gadget.NativeMethodInfoPtr_Initialize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675403);
			Gadget.NativeMethodInfoPtr_OnPlaced_Public_Void_SpringConfiguration_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675404);
			Gadget.NativeMethodInfoPtr_GadgetPickedUpOrStored_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675405);
			Gadget.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675406);
			Gadget.NativeMethodInfoPtr_GadgetModeValueChanged_Private_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675407);
			Gadget.NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675408);
			Gadget.NativeMethodInfoPtr_InitModel_Public_Virtual_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675409);
			Gadget.NativeMethodInfoPtr_SetModel_Public_Virtual_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675410);
			Gadget.NativeMethodInfoPtr_GetModel_Public_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675411);
			Gadget.NativeMethodInfoPtr_GetPrimaryDefinition_Public_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675412);
			Gadget.NativeMethodInfoPtr_Start_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675413);
			Gadget.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675414);
			Gadget.NativeMethodInfoPtr_ProcessPendingStackedGadgets_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675415);
			Gadget.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675416);
			Gadget.NativeMethodInfoPtr_IsGadgetInactive_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675417);
			Gadget.NativeMethodInfoPtr_InGadgetCooldown_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675418);
			Gadget.NativeMethodInfoPtr_InSpringAnimation_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675419);
			Gadget.NativeMethodInfoPtr_DestroyGadget_Public_Void_GameObject_SECTR_AudioCue_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675420);
			Gadget.NativeMethodInfoPtr_Demolish_Private_Void_GadgetModel_GameObject_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675421);
			Gadget.NativeMethodInfoPtr_DemolishPair_Private_Void_GadgetModel_GameObject_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675422);
			Gadget.NativeMethodInfoPtr_PickUp_Private_Void_GadgetModel_GameObject_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675423);
			Gadget.NativeMethodInfoPtr_ChangeVariant_Public_Void_GadgetDefinition_RegionRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675424);
			Gadget.NativeMethodInfoPtr_GetRefundDefinition_Private_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675425);
			Gadget.NativeMethodInfoPtr_IsOverlapping_Public_Boolean_Single_LayerMask_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675426);
			Gadget.NativeMethodInfoPtr_IsOverlapping_Public_Boolean_byref_GadgetOverlapInfo_Single_LayerMask_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675427);
			Gadget.NativeMethodInfoPtr_IsCompletelyGrounded_Public_Boolean_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675428);
			Gadget.NativeMethodInfoPtr_GetGadgetRadius_Public_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675429);
			Gadget.NativeMethodInfoPtr_AddStackedGadget_Public_Void_Gadget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675430);
			Gadget.NativeMethodInfoPtr_AddStackedGadgetImpl_Private_Boolean_Gadget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675431);
			Gadget.NativeMethodInfoPtr_HandleStackedGadgetDestroyed_Private_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675432);
			Gadget.NativeMethodInfoPtr_RemoveStackedGadget_Public_Void_Gadget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675433);
			Gadget.NativeMethodInfoPtr_GetStackedGadgets_Public_IReadOnlyList_1_Gadget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675434);
			Gadget.NativeMethodInfoPtr_UpdateIsInRanch_Public_Void_RegionRegistry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675435);
			Gadget.NativeMethodInfoPtr_TryGetBounds_Public_Virtual_Final_New_Boolean_byref_Bounds_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675436);
			Gadget.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget>.NativeClassPtr, 100675437);
		}

		// Token: 0x17001E18 RID: 7704
		// (get) Token: 0x06005D52 RID: 23890 RVA: 0x00207850 File Offset: 0x00205A50
		// (set) Token: 0x06005D53 RID: 23891 RVA: 0x00207890 File Offset: 0x00205A90
		public unsafe Gadget BaseGadget
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_get_BaseGadget_Public_get_Gadget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_set_BaseGadget_Public_set_Void_Gadget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17001E19 RID: 7705
		// (get) Token: 0x06005D54 RID: 23892 RVA: 0x002078D4 File Offset: 0x00205AD4
		public unsafe GadgetDefinition IdentTypeAsDefinition
		{
			[CallerCount(14)]
			[CachedScanResults(RefRangeStart = 139282, RefRangeEnd = 139296, XrefRangeStart = 139280, XrefRangeEnd = 139282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_get_IdentTypeAsDefinition_Public_get_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x06005D55 RID: 23893 RVA: 0x00207914 File Offset: 0x00205B14
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 139300, RefRangeEnd = 139305, XrefRangeStart = 139296, XrefRangeEnd = 139300, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnCooldownFinish(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_add_OnCooldownFinish_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D56 RID: 23894 RVA: 0x00207958 File Offset: 0x00205B58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139305, XrefRangeEnd = 139309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnCooldownFinish(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_remove_OnCooldownFinish_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D57 RID: 23895 RVA: 0x0020799C File Offset: 0x00205B9C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 139313, RefRangeEnd = 139315, XrefRangeStart = 139309, XrefRangeEnd = 139313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnGadgetPickedUpOrStored(Gadget.OnGadgetPickedUpOrStoredDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_add_OnGadgetPickedUpOrStored_Public_add_Void_OnGadgetPickedUpOrStoredDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D58 RID: 23896 RVA: 0x002079E0 File Offset: 0x00205BE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 139319, RefRangeEnd = 139320, XrefRangeStart = 139315, XrefRangeEnd = 139319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnGadgetPickedUpOrStored(Gadget.OnGadgetPickedUpOrStoredDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_remove_OnGadgetPickedUpOrStored_Public_rem_Void_OnGadgetPickedUpOrStoredDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D59 RID: 23897 RVA: 0x00207A24 File Offset: 0x00205C24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139320, XrefRangeEnd = 139322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Gadget.NativeMethodInfoPtr_Awake_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D5A RID: 23898 RVA: 0x00207A60 File Offset: 0x00205C60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 139346, RefRangeEnd = 139348, XrefRangeStart = 139322, XrefRangeEnd = 139346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_Initialize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D5B RID: 23899 RVA: 0x00207A94 File Offset: 0x00205C94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 139384, RefRangeEnd = 139385, XrefRangeStart = 139348, XrefRangeEnd = 139384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPlaced(SpringConfiguration springConfiguration, float nudgeAmount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(springConfiguration);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref nudgeAmount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_OnPlaced_Public_Void_SpringConfiguration_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D5C RID: 23900 RVA: 0x00207AE4 File Offset: 0x00205CE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 139385, RefRangeEnd = 139386, XrefRangeStart = 139385, XrefRangeEnd = 139385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GadgetPickedUpOrStored()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_GadgetPickedUpOrStored_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D5D RID: 23901 RVA: 0x00207B18 File Offset: 0x00205D18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139386, XrefRangeEnd = 139434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Gadget.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D5E RID: 23902 RVA: 0x00207B54 File Offset: 0x00205D54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139434, XrefRangeEnd = 139440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GadgetModeValueChanged(bool oldValue, bool newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldValue;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_GadgetModeValueChanged_Private_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D5F RID: 23903 RVA: 0x00207BA0 File Offset: 0x00205DA0
		[CallerCount(0)]
		public unsafe override ActorId GetActorId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Gadget.NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005D60 RID: 23904 RVA: 0x00207BE8 File Offset: 0x00205DE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139440, XrefRangeEnd = 139445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Gadget.NativeMethodInfoPtr_InitModel_Public_Virtual_New_Void_GadgetModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D61 RID: 23905 RVA: 0x00207C38 File Offset: 0x00205E38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139445, XrefRangeEnd = 139447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Gadget.NativeMethodInfoPtr_SetModel_Public_Virtual_New_Void_GadgetModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D62 RID: 23906 RVA: 0x00207C88 File Offset: 0x00205E88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 59708, RefRangeEnd = 59709, XrefRangeStart = 59708, XrefRangeEnd = 59709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetModel GetModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_GetModel_Public_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetModel>(intPtr3) : null;
		}

		// Token: 0x06005D63 RID: 23907 RVA: 0x00207CC8 File Offset: 0x00205EC8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 139449, RefRangeEnd = 139453, XrefRangeStart = 139447, XrefRangeEnd = 139449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetDefinition GetPrimaryDefinition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_GetPrimaryDefinition_Public_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
		}

		// Token: 0x06005D64 RID: 23908 RVA: 0x00207D08 File Offset: 0x00205F08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139453, XrefRangeEnd = 139530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Gadget.NativeMethodInfoPtr_Start_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D65 RID: 23909 RVA: 0x00207D44 File Offset: 0x00205F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139530, XrefRangeEnd = 139531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D66 RID: 23910 RVA: 0x00207D78 File Offset: 0x00205F78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 139628, RefRangeEnd = 139629, XrefRangeStart = 139531, XrefRangeEnd = 139628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessPendingStackedGadgets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_ProcessPendingStackedGadgets_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D67 RID: 23911 RVA: 0x00207DAC File Offset: 0x00205FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139629, XrefRangeEnd = 139678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D68 RID: 23912 RVA: 0x00207DE0 File Offset: 0x00205FE0
		[CallerCount(29)]
		[CachedScanResults(RefRangeStart = 139683, RefRangeEnd = 139712, XrefRangeStart = 139678, XrefRangeEnd = 139683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsGadgetInactive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_IsGadgetInactive_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005D69 RID: 23913 RVA: 0x00207E1C File Offset: 0x0020601C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 139717, RefRangeEnd = 139723, XrefRangeStart = 139712, XrefRangeEnd = 139717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InGadgetCooldown()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_InGadgetCooldown_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005D6A RID: 23914 RVA: 0x00207E58 File Offset: 0x00206058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139723, XrefRangeEnd = 139728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool InSpringAnimation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_InSpringAnimation_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005D6B RID: 23915 RVA: 0x00207E94 File Offset: 0x00206094
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 139776, RefRangeEnd = 139782, XrefRangeStart = 139728, XrefRangeEnd = 139776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyGadget(GameObject destroyFX = null, SECTR_AudioCue destroyCue = null, bool forceDestroy = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destroyFX);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destroyCue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceDestroy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_DestroyGadget_Public_Void_GameObject_SECTR_AudioCue_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D6C RID: 23916 RVA: 0x00207EF8 File Offset: 0x002060F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139782, XrefRangeEnd = 139797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Demolish(GadgetModel gadgetModel, GameObject destroyFX, SECTR_AudioCue destroyCue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destroyFX);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destroyCue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_Demolish_Private_Void_GadgetModel_GameObject_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D6D RID: 23917 RVA: 0x00207F60 File Offset: 0x00206160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139797, XrefRangeEnd = 139808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DemolishPair(GadgetModel gadgetModel, GameObject destroyFX, SECTR_AudioCue destroyCue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destroyFX);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destroyCue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_DemolishPair_Private_Void_GadgetModel_GameObject_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D6E RID: 23918 RVA: 0x00207FC8 File Offset: 0x002061C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139808, XrefRangeEnd = 139819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PickUp(GadgetModel gadgetModel, GameObject destroyFX, SECTR_AudioCue destroyCue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetModel);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destroyFX);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destroyCue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_PickUp_Private_Void_GadgetModel_GameObject_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D6F RID: 23919 RVA: 0x00208030 File Offset: 0x00206230
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 139844, RefRangeEnd = 139845, XrefRangeStart = 139819, XrefRangeEnd = 139844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeVariant(GadgetDefinition variant, RegionRegistry regionRegistry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(variant);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(regionRegistry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_ChangeVariant_Public_Void_GadgetDefinition_RegionRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D70 RID: 23920 RVA: 0x00208084 File Offset: 0x00206284
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 139849, RefRangeEnd = 139854, XrefRangeStart = 139845, XrefRangeEnd = 139849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetDefinition GetRefundDefinition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_GetRefundDefinition_Private_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
		}

		// Token: 0x06005D71 RID: 23921 RVA: 0x002080C4 File Offset: 0x002062C4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 139860, RefRangeEnd = 139864, XrefRangeStart = 139854, XrefRangeEnd = 139860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsOverlapping(float overlapPlacementFloorTolerance = 0f, LayerMask overlapLayerMask = default(LayerMask), bool skipIgnored = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref overlapPlacementFloorTolerance;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapLayerMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipIgnored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_IsOverlapping_Public_Boolean_Single_LayerMask_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005D72 RID: 23922 RVA: 0x0020812C File Offset: 0x0020632C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139864, XrefRangeEnd = 139866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsOverlapping(ref GadgetOverlapInfo overlapInfo, float overlapPlacementFloorTolerance = 0f, LayerMask overlapLayerMask = default(LayerMask), bool skipIgnored = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(overlapInfo));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapPlacementFloorTolerance;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapLayerMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipIgnored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_IsOverlapping_Public_Boolean_byref_GadgetOverlapInfo_Single_LayerMask_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005D73 RID: 23923 RVA: 0x002081AC File Offset: 0x002063AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 139867, RefRangeEnd = 139868, XrefRangeStart = 139866, XrefRangeEnd = 139867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCompletelyGrounded(float groundedCheckAdjustment = 0.2f, float groundedRaycastDistance = 0.5f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref groundedCheckAdjustment;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref groundedRaycastDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_IsCompletelyGrounded_Public_Boolean_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005D74 RID: 23924 RVA: 0x00208204 File Offset: 0x00206404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139868, XrefRangeEnd = 139876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetGadgetRadius(float defaultRadius = 1f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref defaultRadius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_GetGadgetRadius_Public_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005D75 RID: 23925 RVA: 0x00208250 File Offset: 0x00206450
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 139879, RefRangeEnd = 139880, XrefRangeStart = 139876, XrefRangeEnd = 139879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddStackedGadget(Gadget gadget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_AddStackedGadget_Public_Void_Gadget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D76 RID: 23926 RVA: 0x00208294 File Offset: 0x00206494
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 139900, RefRangeEnd = 139902, XrefRangeStart = 139880, XrefRangeEnd = 139900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddStackedGadgetImpl(Gadget gadget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_AddStackedGadgetImpl_Private_Boolean_Gadget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005D77 RID: 23927 RVA: 0x002082E4 File Offset: 0x002064E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139902, XrefRangeEnd = 139935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleStackedGadgetDestroyed(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_HandleStackedGadgetDestroyed_Private_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D78 RID: 23928 RVA: 0x00208328 File Offset: 0x00206528
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 139935, XrefRangeEnd = 139962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveStackedGadget(Gadget gadget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_RemoveStackedGadget_Public_Void_Gadget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D79 RID: 23929 RVA: 0x0020836C File Offset: 0x0020656C
		[CallerCount(0)]
		public unsafe IReadOnlyList<Gadget> GetStackedGadgets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_GetStackedGadgets_Public_IReadOnlyList_1_Gadget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<Gadget>>(intPtr3) : null;
		}

		// Token: 0x06005D7A RID: 23930 RVA: 0x002083AC File Offset: 0x002065AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 140002, RefRangeEnd = 140004, XrefRangeStart = 139962, XrefRangeEnd = 140002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateIsInRanch(RegionRegistry regionRegistry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(regionRegistry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_UpdateIsInRanch_Public_Void_RegionRegistry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D7B RID: 23931 RVA: 0x002083F0 File Offset: 0x002065F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140004, XrefRangeEnd = 140011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool TryGetBounds(out Bounds bounds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &bounds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr_TryGetBounds_Public_Virtual_Final_New_Boolean_byref_Bounds_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005D7C RID: 23932 RVA: 0x0020843C File Offset: 0x0020663C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140011, XrefRangeEnd = 140059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Gadget() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Gadget>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005D7D RID: 23933 RVA: 0x00032C5F File Offset: 0x00030E5F
		public Gadget(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001DF7 RID: 7671
		// (get) Token: 0x06005D7E RID: 23934 RVA: 0x00208478 File Offset: 0x00206678
		// (set) Token: 0x06005D7F RID: 23935 RVA: 0x00032C68 File Offset: 0x00030E68
		public unsafe float CooldownTimeGameHrs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_CooldownTimeGameHrs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_CooldownTimeGameHrs)) = value;
			}
		}

		// Token: 0x17001DF8 RID: 7672
		// (get) Token: 0x06005D80 RID: 23936 RVA: 0x002084A0 File Offset: 0x002066A0
		// (set) Token: 0x06005D81 RID: 23937 RVA: 0x00032C83 File Offset: 0x00030E83
		public unsafe float FootprintRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_FootprintRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_FootprintRadius)) = value;
			}
		}

		// Token: 0x17001DF9 RID: 7673
		// (get) Token: 0x06005D82 RID: 23938 RVA: 0x002084C8 File Offset: 0x002066C8
		// (set) Token: 0x06005D83 RID: 23939 RVA: 0x00032C9E File Offset: 0x00030E9E
		public unsafe GameObject PlaceVFXOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_PlaceVFXOverride);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_PlaceVFXOverride), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DFA RID: 7674
		// (get) Token: 0x06005D84 RID: 23940 RVA: 0x002084F8 File Offset: 0x002066F8
		// (set) Token: 0x06005D85 RID: 23941 RVA: 0x00032CBD File Offset: 0x00030EBD
		public unsafe GameObject PickedUpVFXOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_PickedUpVFXOverride);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_PickedUpVFXOverride), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DFB RID: 7675
		// (get) Token: 0x06005D86 RID: 23942 RVA: 0x00208528 File Offset: 0x00206728
		// (set) Token: 0x06005D87 RID: 23943 RVA: 0x00032CDC File Offset: 0x00030EDC
		public unsafe Collider Bounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_Bounds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Collider>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_Bounds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DFC RID: 7676
		// (get) Token: 0x06005D88 RID: 23944 RVA: 0x00208558 File Offset: 0x00206758
		// (set) Token: 0x06005D89 RID: 23945 RVA: 0x00032CFB File Offset: 0x00030EFB
		public unsafe GameObject EnvironmentInteractionObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_EnvironmentInteractionObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_EnvironmentInteractionObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DFD RID: 7677
		// (get) Token: 0x06005D8A RID: 23946 RVA: 0x00208588 File Offset: 0x00206788
		// (set) Token: 0x06005D8B RID: 23947 RVA: 0x00032D1A File Offset: 0x00030F1A
		public unsafe List<GameObject> OverlayIgnoredObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_OverlayIgnoredObjects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_OverlayIgnoredObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001DFE RID: 7678
		// (get) Token: 0x06005D8C RID: 23948 RVA: 0x002085B8 File Offset: 0x002067B8
		// (set) Token: 0x06005D8D RID: 23949 RVA: 0x00032D39 File Offset: 0x00030F39
		public unsafe bool CanBePickedUp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_CanBePickedUp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_CanBePickedUp)) = value;
			}
		}

		// Token: 0x17001DFF RID: 7679
		// (get) Token: 0x06005D8E RID: 23950 RVA: 0x002085E0 File Offset: 0x002067E0
		// (set) Token: 0x06005D8F RID: 23951 RVA: 0x00032D54 File Offset: 0x00030F54
		public unsafe bool AllowGadgetStackingOnTop
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_AllowGadgetStackingOnTop);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_AllowGadgetStackingOnTop)) = value;
			}
		}

		// Token: 0x17001E00 RID: 7680
		// (get) Token: 0x06005D90 RID: 23952 RVA: 0x00208608 File Offset: 0x00206808
		// (set) Token: 0x06005D91 RID: 23953 RVA: 0x00032D6F File Offset: 0x00030F6F
		public unsafe bool CanStackOnStackableGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_CanStackOnStackableGadgets);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_CanStackOnStackableGadgets)) = value;
			}
		}

		// Token: 0x17001E01 RID: 7681
		// (get) Token: 0x06005D92 RID: 23954 RVA: 0x00208630 File Offset: 0x00206830
		// (set) Token: 0x06005D93 RID: 23955 RVA: 0x00032D8A File Offset: 0x00030F8A
		public unsafe Gadget _BaseGadget_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__BaseGadget_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__BaseGadget_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E02 RID: 7682
		// (get) Token: 0x06005D94 RID: 23956 RVA: 0x00208660 File Offset: 0x00206860
		// (set) Token: 0x06005D95 RID: 23957 RVA: 0x00032DA9 File Offset: 0x00030FA9
		public unsafe ObservableValue<bool> IsInRanch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_IsInRanch);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableValue<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_IsInRanch), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E03 RID: 7683
		// (get) Token: 0x06005D96 RID: 23958 RVA: 0x00208690 File Offset: 0x00206890
		// (set) Token: 0x06005D97 RID: 23959 RVA: 0x00032DC8 File Offset: 0x00030FC8
		public unsafe Action OnCooldownFinish
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_OnCooldownFinish);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_OnCooldownFinish), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E04 RID: 7684
		// (get) Token: 0x06005D98 RID: 23960 RVA: 0x002086C0 File Offset: 0x002068C0
		// (set) Token: 0x06005D99 RID: 23961 RVA: 0x00032DE7 File Offset: 0x00030FE7
		public unsafe GadgetModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E05 RID: 7685
		// (get) Token: 0x06005D9A RID: 23962 RVA: 0x002086F0 File Offset: 0x002068F0
		// (set) Token: 0x06005D9B RID: 23963 RVA: 0x00032E06 File Offset: 0x00031006
		public unsafe PlayerState _playerState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__playerState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__playerState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E06 RID: 7686
		// (get) Token: 0x06005D9C RID: 23964 RVA: 0x00208720 File Offset: 0x00206920
		// (set) Token: 0x06005D9D RID: 23965 RVA: 0x00032E25 File Offset: 0x00031025
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E07 RID: 7687
		// (get) Token: 0x06005D9E RID: 23966 RVA: 0x00208750 File Offset: 0x00206950
		// (set) Token: 0x06005D9F RID: 23967 RVA: 0x00032E44 File Offset: 0x00031044
		public unsafe GadgetDirector _gadgetDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__gadgetDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__gadgetDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E08 RID: 7688
		// (get) Token: 0x06005DA0 RID: 23968 RVA: 0x00208780 File Offset: 0x00206980
		// (set) Token: 0x06005DA1 RID: 23969 RVA: 0x00032E63 File Offset: 0x00031063
		public unsafe RegionRegistry _regionRegistry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__regionRegistry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegionRegistry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__regionRegistry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E09 RID: 7689
		// (get) Token: 0x06005DA2 RID: 23970 RVA: 0x002087B0 File Offset: 0x002069B0
		// (set) Token: 0x06005DA3 RID: 23971 RVA: 0x00032E82 File Offset: 0x00031082
		public unsafe GameObject _waitingObj
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__waitingObj);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__waitingObj), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E0A RID: 7690
		// (get) Token: 0x06005DA4 RID: 23972 RVA: 0x002087E0 File Offset: 0x002069E0
		// (set) Token: 0x06005DA5 RID: 23973 RVA: 0x00032EA1 File Offset: 0x000310A1
		public unsafe ChargeupIndicator _indicator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__indicator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ChargeupIndicator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__indicator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E0B RID: 7691
		// (get) Token: 0x06005DA6 RID: 23974 RVA: 0x00208810 File Offset: 0x00206A10
		// (set) Token: 0x06005DA7 RID: 23975 RVA: 0x00032EC0 File Offset: 0x000310C0
		public unsafe int _lastWaitingMins
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__lastWaitingMins);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__lastWaitingMins)) = value;
			}
		}

		// Token: 0x17001E0C RID: 7692
		// (get) Token: 0x06005DA8 RID: 23976 RVA: 0x00208838 File Offset: 0x00206A38
		// (set) Token: 0x06005DA9 RID: 23977 RVA: 0x00032EDB File Offset: 0x000310DB
		public unsafe bool _isInitialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__isInitialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__isInitialized)) = value;
			}
		}

		// Token: 0x17001E0D RID: 7693
		// (get) Token: 0x06005DAA RID: 23978 RVA: 0x00208860 File Offset: 0x00206A60
		// (set) Token: 0x06005DAB RID: 23979 RVA: 0x00032EF6 File Offset: 0x000310F6
		public unsafe bool _triggeredCooldownOutro
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__triggeredCooldownOutro);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__triggeredCooldownOutro)) = value;
			}
		}

		// Token: 0x17001E0E RID: 7694
		// (get) Token: 0x06005DAC RID: 23980 RVA: 0x00208888 File Offset: 0x00206A88
		// (set) Token: 0x06005DAD RID: 23981 RVA: 0x00032F11 File Offset: 0x00031111
		public unsafe float _chargeupTimePadding
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__chargeupTimePadding);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__chargeupTimePadding)) = value;
			}
		}

		// Token: 0x17001E0F RID: 7695
		// (get) Token: 0x06005DAE RID: 23982 RVA: 0x002088B0 File Offset: 0x00206AB0
		// (set) Token: 0x06005DAF RID: 23983 RVA: 0x00032F2C File Offset: 0x0003112C
		public unsafe Il2CppStructArray<Vector3> _groundedCheckVertices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__groundedCheckVertices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__groundedCheckVertices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E10 RID: 7696
		// (get) Token: 0x06005DB0 RID: 23984 RVA: 0x002088E0 File Offset: 0x00206AE0
		// (set) Token: 0x06005DB1 RID: 23985 RVA: 0x00032F4B File Offset: 0x0003114B
		public unsafe Spring _placementSpring
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__placementSpring);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Spring>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__placementSpring), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E11 RID: 7697
		// (get) Token: 0x06005DB2 RID: 23986 RVA: 0x00208910 File Offset: 0x00206B10
		// (set) Token: 0x06005DB3 RID: 23987 RVA: 0x00032F6A File Offset: 0x0003116A
		public unsafe static int GROUNDED_CHECK_RAY_MASK
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(Gadget.NativeFieldInfoPtr_GROUNDED_CHECK_RAY_MASK, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Gadget.NativeFieldInfoPtr_GROUNDED_CHECK_RAY_MASK, (void*)(&value));
			}
		}

		// Token: 0x17001E12 RID: 7698
		// (get) Token: 0x06005DB4 RID: 23988 RVA: 0x0020892C File Offset: 0x00206B2C
		// (set) Token: 0x06005DB5 RID: 23989 RVA: 0x00032F78 File Offset: 0x00031178
		public unsafe static int INITIAL_OVERLAP_CHECK_MASK
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(Gadget.NativeFieldInfoPtr_INITIAL_OVERLAP_CHECK_MASK, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Gadget.NativeFieldInfoPtr_INITIAL_OVERLAP_CHECK_MASK, (void*)(&value));
			}
		}

		// Token: 0x17001E13 RID: 7699
		// (get) Token: 0x06005DB6 RID: 23990 RVA: 0x00208948 File Offset: 0x00206B48
		// (set) Token: 0x06005DB7 RID: 23991 RVA: 0x00032F86 File Offset: 0x00031186
		public unsafe static float INITIAL_OVERLAP_CHECK_FLOOR_TOLERANCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(Gadget.NativeFieldInfoPtr_INITIAL_OVERLAP_CHECK_FLOOR_TOLERANCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Gadget.NativeFieldInfoPtr_INITIAL_OVERLAP_CHECK_FLOOR_TOLERANCE, (void*)(&value));
			}
		}

		// Token: 0x17001E14 RID: 7700
		// (get) Token: 0x06005DB8 RID: 23992 RVA: 0x00208964 File Offset: 0x00206B64
		// (set) Token: 0x06005DB9 RID: 23993 RVA: 0x00032F94 File Offset: 0x00031194
		public unsafe Gadget.OnGadgetPickedUpOrStoredDelegate OnGadgetPickedUpOrStored
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_OnGadgetPickedUpOrStored);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget.OnGadgetPickedUpOrStoredDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr_OnGadgetPickedUpOrStored), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E15 RID: 7701
		// (get) Token: 0x06005DBA RID: 23994 RVA: 0x00208994 File Offset: 0x00206B94
		// (set) Token: 0x06005DBB RID: 23995 RVA: 0x00032FB3 File Offset: 0x000311B3
		public unsafe List<ActorId> _pendingStackedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__pendingStackedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ActorId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__pendingStackedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E16 RID: 7702
		// (get) Token: 0x06005DBC RID: 23996 RVA: 0x002089C4 File Offset: 0x00206BC4
		// (set) Token: 0x06005DBD RID: 23997 RVA: 0x00032FD2 File Offset: 0x000311D2
		public unsafe List<Gadget> _stackedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__stackedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Gadget>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Gadget.NativeFieldInfoPtr__stackedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E17 RID: 7703
		// (get) Token: 0x06005DBE RID: 23998 RVA: 0x002089F4 File Offset: 0x00206BF4
		// (set) Token: 0x06005DBF RID: 23999 RVA: 0x00032FF1 File Offset: 0x000311F1
		public unsafe static List<Region> _updateIsInRanchRegions
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Gadget.NativeFieldInfoPtr__updateIsInRanchRegions, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Region>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Gadget.NativeFieldInfoPtr__updateIsInRanchRegions, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003D15 RID: 15637
		private static readonly IntPtr NativeFieldInfoPtr_CooldownTimeGameHrs;

		// Token: 0x04003D16 RID: 15638
		private static readonly IntPtr NativeFieldInfoPtr_FootprintRadius;

		// Token: 0x04003D17 RID: 15639
		private static readonly IntPtr NativeFieldInfoPtr_PlaceVFXOverride;

		// Token: 0x04003D18 RID: 15640
		private static readonly IntPtr NativeFieldInfoPtr_PickedUpVFXOverride;

		// Token: 0x04003D19 RID: 15641
		private static readonly IntPtr NativeFieldInfoPtr_Bounds;

		// Token: 0x04003D1A RID: 15642
		private static readonly IntPtr NativeFieldInfoPtr_EnvironmentInteractionObject;

		// Token: 0x04003D1B RID: 15643
		private static readonly IntPtr NativeFieldInfoPtr_OverlayIgnoredObjects;

		// Token: 0x04003D1C RID: 15644
		private static readonly IntPtr NativeFieldInfoPtr_CanBePickedUp;

		// Token: 0x04003D1D RID: 15645
		private static readonly IntPtr NativeFieldInfoPtr_AllowGadgetStackingOnTop;

		// Token: 0x04003D1E RID: 15646
		private static readonly IntPtr NativeFieldInfoPtr_CanStackOnStackableGadgets;

		// Token: 0x04003D1F RID: 15647
		private static readonly IntPtr NativeFieldInfoPtr__BaseGadget_k__BackingField;

		// Token: 0x04003D20 RID: 15648
		private static readonly IntPtr NativeFieldInfoPtr_IsInRanch;

		// Token: 0x04003D21 RID: 15649
		private static readonly IntPtr NativeFieldInfoPtr_OnCooldownFinish;

		// Token: 0x04003D22 RID: 15650
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04003D23 RID: 15651
		private static readonly IntPtr NativeFieldInfoPtr__playerState;

		// Token: 0x04003D24 RID: 15652
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x04003D25 RID: 15653
		private static readonly IntPtr NativeFieldInfoPtr__gadgetDir;

		// Token: 0x04003D26 RID: 15654
		private static readonly IntPtr NativeFieldInfoPtr__regionRegistry;

		// Token: 0x04003D27 RID: 15655
		private static readonly IntPtr NativeFieldInfoPtr__waitingObj;

		// Token: 0x04003D28 RID: 15656
		private static readonly IntPtr NativeFieldInfoPtr__indicator;

		// Token: 0x04003D29 RID: 15657
		private static readonly IntPtr NativeFieldInfoPtr__lastWaitingMins;

		// Token: 0x04003D2A RID: 15658
		private static readonly IntPtr NativeFieldInfoPtr__isInitialized;

		// Token: 0x04003D2B RID: 15659
		private static readonly IntPtr NativeFieldInfoPtr__triggeredCooldownOutro;

		// Token: 0x04003D2C RID: 15660
		private static readonly IntPtr NativeFieldInfoPtr__chargeupTimePadding;

		// Token: 0x04003D2D RID: 15661
		private static readonly IntPtr NativeFieldInfoPtr__groundedCheckVertices;

		// Token: 0x04003D2E RID: 15662
		private static readonly IntPtr NativeFieldInfoPtr__placementSpring;

		// Token: 0x04003D2F RID: 15663
		private static readonly IntPtr NativeFieldInfoPtr_GROUNDED_CHECK_RAY_MASK;

		// Token: 0x04003D30 RID: 15664
		private static readonly IntPtr NativeFieldInfoPtr_INITIAL_OVERLAP_CHECK_MASK;

		// Token: 0x04003D31 RID: 15665
		private static readonly IntPtr NativeFieldInfoPtr_INITIAL_OVERLAP_CHECK_FLOOR_TOLERANCE;

		// Token: 0x04003D32 RID: 15666
		private static readonly IntPtr NativeFieldInfoPtr_OnGadgetPickedUpOrStored;

		// Token: 0x04003D33 RID: 15667
		private static readonly IntPtr NativeFieldInfoPtr__pendingStackedGadgets;

		// Token: 0x04003D34 RID: 15668
		private static readonly IntPtr NativeFieldInfoPtr__stackedGadgets;

		// Token: 0x04003D35 RID: 15669
		private static readonly IntPtr NativeFieldInfoPtr__updateIsInRanchRegions;

		// Token: 0x04003D36 RID: 15670
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseGadget_Public_get_Gadget_0;

		// Token: 0x04003D37 RID: 15671
		private static readonly IntPtr NativeMethodInfoPtr_set_BaseGadget_Public_set_Void_Gadget_0;

		// Token: 0x04003D38 RID: 15672
		private static readonly IntPtr NativeMethodInfoPtr_get_IdentTypeAsDefinition_Public_get_GadgetDefinition_0;

		// Token: 0x04003D39 RID: 15673
		private static readonly IntPtr NativeMethodInfoPtr_add_OnCooldownFinish_Public_add_Void_Action_0;

		// Token: 0x04003D3A RID: 15674
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnCooldownFinish_Public_rem_Void_Action_0;

		// Token: 0x04003D3B RID: 15675
		private static readonly IntPtr NativeMethodInfoPtr_add_OnGadgetPickedUpOrStored_Public_add_Void_OnGadgetPickedUpOrStoredDelegate_0;

		// Token: 0x04003D3C RID: 15676
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnGadgetPickedUpOrStored_Public_rem_Void_OnGadgetPickedUpOrStoredDelegate_0;

		// Token: 0x04003D3D RID: 15677
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Virtual_Void_0;

		// Token: 0x04003D3E RID: 15678
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_0;

		// Token: 0x04003D3F RID: 15679
		private static readonly IntPtr NativeMethodInfoPtr_OnPlaced_Public_Void_SpringConfiguration_Single_0;

		// Token: 0x04003D40 RID: 15680
		private static readonly IntPtr NativeMethodInfoPtr_GadgetPickedUpOrStored_Public_Void_0;

		// Token: 0x04003D41 RID: 15681
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0;

		// Token: 0x04003D42 RID: 15682
		private static readonly IntPtr NativeMethodInfoPtr_GadgetModeValueChanged_Private_Void_Boolean_Boolean_0;

		// Token: 0x04003D43 RID: 15683
		private static readonly IntPtr NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0;

		// Token: 0x04003D44 RID: 15684
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_New_Void_GadgetModel_0;

		// Token: 0x04003D45 RID: 15685
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_New_Void_GadgetModel_0;

		// Token: 0x04003D46 RID: 15686
		private static readonly IntPtr NativeMethodInfoPtr_GetModel_Public_GadgetModel_0;

		// Token: 0x04003D47 RID: 15687
		private static readonly IntPtr NativeMethodInfoPtr_GetPrimaryDefinition_Public_GadgetDefinition_0;

		// Token: 0x04003D48 RID: 15688
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Virtual_Void_0;

		// Token: 0x04003D49 RID: 15689
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x04003D4A RID: 15690
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPendingStackedGadgets_Private_Void_0;

		// Token: 0x04003D4B RID: 15691
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x04003D4C RID: 15692
		private static readonly IntPtr NativeMethodInfoPtr_IsGadgetInactive_Public_Boolean_0;

		// Token: 0x04003D4D RID: 15693
		private static readonly IntPtr NativeMethodInfoPtr_InGadgetCooldown_Public_Boolean_0;

		// Token: 0x04003D4E RID: 15694
		private static readonly IntPtr NativeMethodInfoPtr_InSpringAnimation_Public_Boolean_0;

		// Token: 0x04003D4F RID: 15695
		private static readonly IntPtr NativeMethodInfoPtr_DestroyGadget_Public_Void_GameObject_SECTR_AudioCue_Boolean_0;

		// Token: 0x04003D50 RID: 15696
		private static readonly IntPtr NativeMethodInfoPtr_Demolish_Private_Void_GadgetModel_GameObject_SECTR_AudioCue_0;

		// Token: 0x04003D51 RID: 15697
		private static readonly IntPtr NativeMethodInfoPtr_DemolishPair_Private_Void_GadgetModel_GameObject_SECTR_AudioCue_0;

		// Token: 0x04003D52 RID: 15698
		private static readonly IntPtr NativeMethodInfoPtr_PickUp_Private_Void_GadgetModel_GameObject_SECTR_AudioCue_0;

		// Token: 0x04003D53 RID: 15699
		private static readonly IntPtr NativeMethodInfoPtr_ChangeVariant_Public_Void_GadgetDefinition_RegionRegistry_0;

		// Token: 0x04003D54 RID: 15700
		private static readonly IntPtr NativeMethodInfoPtr_GetRefundDefinition_Private_GadgetDefinition_0;

		// Token: 0x04003D55 RID: 15701
		private static readonly IntPtr NativeMethodInfoPtr_IsOverlapping_Public_Boolean_Single_LayerMask_Boolean_0;

		// Token: 0x04003D56 RID: 15702
		private static readonly IntPtr NativeMethodInfoPtr_IsOverlapping_Public_Boolean_byref_GadgetOverlapInfo_Single_LayerMask_Boolean_0;

		// Token: 0x04003D57 RID: 15703
		private static readonly IntPtr NativeMethodInfoPtr_IsCompletelyGrounded_Public_Boolean_Single_Single_0;

		// Token: 0x04003D58 RID: 15704
		private static readonly IntPtr NativeMethodInfoPtr_GetGadgetRadius_Public_Single_Single_0;

		// Token: 0x04003D59 RID: 15705
		private static readonly IntPtr NativeMethodInfoPtr_AddStackedGadget_Public_Void_Gadget_0;

		// Token: 0x04003D5A RID: 15706
		private static readonly IntPtr NativeMethodInfoPtr_AddStackedGadgetImpl_Private_Boolean_Gadget_0;

		// Token: 0x04003D5B RID: 15707
		private static readonly IntPtr NativeMethodInfoPtr_HandleStackedGadgetDestroyed_Private_Void_GadgetModel_0;

		// Token: 0x04003D5C RID: 15708
		private static readonly IntPtr NativeMethodInfoPtr_RemoveStackedGadget_Public_Void_Gadget_0;

		// Token: 0x04003D5D RID: 15709
		private static readonly IntPtr NativeMethodInfoPtr_GetStackedGadgets_Public_IReadOnlyList_1_Gadget_0;

		// Token: 0x04003D5E RID: 15710
		private static readonly IntPtr NativeMethodInfoPtr_UpdateIsInRanch_Public_Void_RegionRegistry_0;

		// Token: 0x04003D5F RID: 15711
		private static readonly IntPtr NativeMethodInfoPtr_TryGetBounds_Public_Virtual_Final_New_Boolean_byref_Bounds_0;

		// Token: 0x04003D60 RID: 15712
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200135A RID: 4954
		public sealed class OnGadgetPickedUpOrStoredDelegate : MulticastDelegate
		{
			// Token: 0x06016479 RID: 91257 RVA: 0x00555550 File Offset: 0x00553750
			// Note: this type is marked as 'beforefieldinit'.
			static OnGadgetPickedUpOrStoredDelegate()
			{
				Il2CppClassPointerStore<Gadget.OnGadgetPickedUpOrStoredDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "OnGadgetPickedUpOrStoredDelegate");
				Gadget.OnGadgetPickedUpOrStoredDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget.OnGadgetPickedUpOrStoredDelegate>.NativeClassPtr, 100675439);
				Gadget.OnGadgetPickedUpOrStoredDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget.OnGadgetPickedUpOrStoredDelegate>.NativeClassPtr, 100675440);
				Gadget.OnGadgetPickedUpOrStoredDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget.OnGadgetPickedUpOrStoredDelegate>.NativeClassPtr, 100675441);
				Gadget.OnGadgetPickedUpOrStoredDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget.OnGadgetPickedUpOrStoredDelegate>.NativeClassPtr, 100675442);
			}

			// Token: 0x0601647A RID: 91258 RVA: 0x005555C4 File Offset: 0x005537C4
			[CallerCount(767)]
			[CachedScanResults(RefRangeStart = 7985, RefRangeEnd = 8752, XrefRangeStart = 7985, XrefRangeEnd = 8752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnGadgetPickedUpOrStoredDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Gadget.OnGadgetPickedUpOrStoredDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.OnGadgetPickedUpOrStoredDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601647B RID: 91259 RVA: 0x00555620 File Offset: 0x00553820
			[CallerCount(0)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.OnGadgetPickedUpOrStoredDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601647C RID: 91260 RVA: 0x00555654 File Offset: 0x00553854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.OnGadgetPickedUpOrStoredDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0601647D RID: 91261 RVA: 0x005556B8 File Offset: 0x005538B8
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.OnGadgetPickedUpOrStoredDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601647E RID: 91262 RVA: 0x000BD53F File Offset: 0x000BB73F
			public OnGadgetPickedUpOrStoredDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0601647F RID: 91263 RVA: 0x000BD548 File Offset: 0x000BB748
			public static implicit operator Gadget.OnGadgetPickedUpOrStoredDelegate(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<Gadget.OnGadgetPickedUpOrStoredDelegate>(A_0);
			}

			// Token: 0x06016480 RID: 91264 RVA: 0x000BD550 File Offset: 0x000BB750
			public static Gadget.OnGadgetPickedUpOrStoredDelegate operator +(Gadget.OnGadgetPickedUpOrStoredDelegate A_0, Gadget.OnGadgetPickedUpOrStoredDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Gadget.OnGadgetPickedUpOrStoredDelegate>();
			}

			// Token: 0x06016481 RID: 91265 RVA: 0x000BD55E File Offset: 0x000BB75E
			public static Gadget.OnGadgetPickedUpOrStoredDelegate operator -(Gadget.OnGadgetPickedUpOrStoredDelegate A_0, Gadget.OnGadgetPickedUpOrStoredDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<Gadget.OnGadgetPickedUpOrStoredDelegate>();
				}
				return result;
			}

			// Token: 0x0400E807 RID: 59399
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400E808 RID: 59400
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x0400E809 RID: 59401
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x0400E80A RID: 59402
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200135B RID: 4955
		[ObfuscatedName("MonomiPark.SlimeRancher.World.Gadget+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06016482 RID: 91266 RVA: 0x005556FC File Offset: 0x005538FC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<Gadget.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Gadget>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Gadget.__c>.NativeClassPtr);
				Gadget.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget.__c>.NativeClassPtr, "<>9");
				Gadget.__c.NativeFieldInfoPtr___9__46_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget.__c>.NativeClassPtr, "<>9__46_0");
				Gadget.__c.NativeFieldInfoPtr___9__78_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Gadget.__c>.NativeClassPtr, "<>9__78_0");
				Gadget.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget.__c>.NativeClassPtr, 100675444);
				Gadget.__c.NativeMethodInfoPtr__OnDestroy_b__46_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget.__c>.NativeClassPtr, 100675445);
				Gadget.__c.NativeMethodInfoPtr___ctor_b__78_0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Gadget.__c>.NativeClassPtr, 100675446);
			}

			// Token: 0x06016483 RID: 91267 RVA: 0x005557A0 File Offset: 0x005539A0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Gadget.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016484 RID: 91268 RVA: 0x005557DC File Offset: 0x005539DC
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OnDestroy_b__46_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.__c.NativeMethodInfoPtr__OnDestroy_b__46_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016485 RID: 91269 RVA: 0x00555810 File Offset: 0x00553A10
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__78_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Gadget.__c.NativeMethodInfoPtr___ctor_b__78_0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016486 RID: 91270 RVA: 0x000BD56F File Offset: 0x000BB76F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700738C RID: 29580
			// (get) Token: 0x06016487 RID: 91271 RVA: 0x00555844 File Offset: 0x00553A44
			// (set) Token: 0x06016488 RID: 91272 RVA: 0x000BD578 File Offset: 0x000BB778
			public unsafe static Gadget.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Gadget.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Gadget.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Gadget.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700738D RID: 29581
			// (get) Token: 0x06016489 RID: 91273 RVA: 0x0055586C File Offset: 0x00553A6C
			// (set) Token: 0x0601648A RID: 91274 RVA: 0x000BD58A File Offset: 0x000BB78A
			public unsafe static Action __9__46_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Gadget.__c.NativeFieldInfoPtr___9__46_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Gadget.__c.NativeFieldInfoPtr___9__46_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700738E RID: 29582
			// (get) Token: 0x0601648B RID: 91275 RVA: 0x00555894 File Offset: 0x00553A94
			// (set) Token: 0x0601648C RID: 91276 RVA: 0x000BD59C File Offset: 0x000BB79C
			public unsafe static Action __9__78_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(Gadget.__c.NativeFieldInfoPtr___9__78_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(Gadget.__c.NativeFieldInfoPtr___9__78_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E80B RID: 59403
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E80C RID: 59404
			private static readonly IntPtr NativeFieldInfoPtr___9__46_0;

			// Token: 0x0400E80D RID: 59405
			private static readonly IntPtr NativeFieldInfoPtr___9__78_0;

			// Token: 0x0400E80E RID: 59406
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E80F RID: 59407
			private static readonly IntPtr NativeMethodInfoPtr__OnDestroy_b__46_0_Internal_Void_0;

			// Token: 0x0400E810 RID: 59408
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__78_0_Internal_Void_0;
		}
	}
}
