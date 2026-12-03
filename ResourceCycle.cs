using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200023E RID: 574
	public class ResourceCycle : RegisteredBehaviourType<ResourceCycle>
	{
		// Token: 0x0600357D RID: 13693 RVA: 0x00184224 File Offset: 0x00182424
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceCycle()
		{
			Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ResourceCycle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr);
			ResourceCycle.NativeFieldInfoPtr_UnripeGameHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "UnripeGameHours");
			ResourceCycle.NativeFieldInfoPtr_RipeGameHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "RipeGameHours");
			ResourceCycle.NativeFieldInfoPtr_EdibleGameHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "EdibleGameHours");
			ResourceCycle.NativeFieldInfoPtr_RottenGameHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "RottenGameHours");
			ResourceCycle.NativeFieldInfoPtr_RottenMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "RottenMat");
			ResourceCycle.NativeFieldInfoPtr_DestroyFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "DestroyFX");
			ResourceCycle.NativeFieldInfoPtr_ReleaseCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "ReleaseCue");
			ResourceCycle.NativeFieldInfoPtr_ToShake = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "ToShake");
			ResourceCycle.NativeFieldInfoPtr_VacuumableWhenRipe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "VacuumableWhenRipe");
			ResourceCycle.NativeFieldInfoPtr__onDetachment = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_onDetachment");
			ResourceCycle.NativeFieldInfoPtr_AddEjectionForce = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "AddEjectionForce");
			ResourceCycle.NativeFieldInfoPtr_ReleasePrepTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "ReleasePrepTime");
			ResourceCycle.NativeFieldInfoPtr_IgniteFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "IgniteFX");
			ResourceCycle.NativeFieldInfoPtr__vacuumable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_vacuumable");
			ResourceCycle.NativeFieldInfoPtr__mainRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_mainRenderer");
			ResourceCycle.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_timeDir");
			ResourceCycle.NativeFieldInfoPtr__joint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_joint");
			ResourceCycle.NativeFieldInfoPtr__defaultScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_defaultScale");
			ResourceCycle.NativeFieldInfoPtr__additionalRipenessDelegate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_additionalRipenessDelegate");
			ResourceCycle.NativeFieldInfoPtr__preparingToRelease = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_preparingToRelease");
			ResourceCycle.NativeFieldInfoPtr__releaseAt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_releaseAt");
			ResourceCycle.NativeFieldInfoPtr__rotInProgressMat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_rotInProgressMat");
			ResourceCycle.NativeFieldInfoPtr_EJECT_TORQUE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "EJECT_TORQUE");
			ResourceCycle.NativeFieldInfoPtr_EJECT_FORCE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "EJECT_FORCE");
			ResourceCycle.NativeFieldInfoPtr_UNRIPE_SCALE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "UNRIPE_SCALE");
			ResourceCycle.NativeFieldInfoPtr_RIPEN_SCALE_TIME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "RIPEN_SCALE_TIME");
			ResourceCycle.NativeFieldInfoPtr_VIBRATE_AMPLITUDE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "VIBRATE_AMPLITUDE");
			ResourceCycle.NativeFieldInfoPtr_ROT_PROGRESS_PER_SEC = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "ROT_PROGRESS_PER_SEC");
			ResourceCycle.NativeFieldInfoPtr_ROT_SHADER_PARAM = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "ROT_SHADER_PARAM");
			ResourceCycle.NativeFieldInfoPtr__hasVacuumable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_hasVacuumable");
			ResourceCycle.NativeFieldInfoPtr__body = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_body");
			ResourceCycle.NativeFieldInfoPtr__toShakeDefaultPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_toShakeDefaultPos");
			ResourceCycle.NativeFieldInfoPtr__vibrateAmplitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_vibrateAmplitude");
			ResourceCycle.NativeFieldInfoPtr__ident = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_ident");
			ResourceCycle.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_model");
			ResourceCycle.NativeFieldInfoPtr__preservative = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "_preservative");
			ResourceCycle.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669227);
			ResourceCycle.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669228);
			ResourceCycle.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ActorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669229);
			ResourceCycle.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ActorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669230);
			ResourceCycle.NativeMethodInfoPtr_Attach_Public_Void_Joint_AdditionalRipeness_DetachmentEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669231);
			ResourceCycle.NativeMethodInfoPtr_Reattach_Public_Void_Joint_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669232);
			ResourceCycle.NativeMethodInfoPtr_Detach_Public_Void_AdditionalRipeness_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669233);
			ResourceCycle.NativeMethodInfoPtr_DetachFromJoint_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669234);
			ResourceCycle.NativeMethodInfoPtr_AttachPreservative_Public_Void_MiracleMix_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669235);
			ResourceCycle.NativeMethodInfoPtr_DetachPreservative_Public_Void_MiracleMix_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669236);
			ResourceCycle.NativeMethodInfoPtr_Ignite_Public_Virtual_Final_New_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669237);
			ResourceCycle.NativeMethodInfoPtr_ImmediatelyRipen_Public_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669238);
			ResourceCycle.NativeMethodInfoPtr_ImmediatelyRot_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669239);
			ResourceCycle.NativeMethodInfoPtr_Vary_Public_Static_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669240);
			ResourceCycle.NativeMethodInfoPtr_UpdateInstance_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669241);
			ResourceCycle.NativeMethodInfoPtr_UpdateToNow_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669242);
			ResourceCycle.NativeMethodInfoPtr_WouldProgressToRotten_Public_Boolean_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669243);
			ResourceCycle.NativeMethodInfoPtr_GuessStateAtTime_Public_State_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669244);
			ResourceCycle.NativeMethodInfoPtr_ProgressResource_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669245);
			ResourceCycle.NativeMethodInfoPtr_DestroyWithFX_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669246);
			ResourceCycle.NativeMethodInfoPtr_Ripen_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669247);
			ResourceCycle.NativeMethodInfoPtr_MakeEdible_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669248);
			ResourceCycle.NativeMethodInfoPtr_Rot_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669249);
			ResourceCycle.NativeMethodInfoPtr_GetState_Internal_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669250);
			ResourceCycle.NativeMethodInfoPtr_AdvanceProgressTime_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669251);
			ResourceCycle.NativeMethodInfoPtr_Eject_Public_Void_Rigidbody_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669252);
			ResourceCycle.NativeMethodInfoPtr_SetInitState_Private_Void_State_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669253);
			ResourceCycle.NativeMethodInfoPtr_SetRotten_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669254);
			ResourceCycle.NativeMethodInfoPtr_AttachToNearest_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669255);
			ResourceCycle.NativeMethodInfoPtr_GetNearest_Private_Boolean_IEnumerable_1_T_Single_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669256);
			ResourceCycle.NativeMethodInfoPtr_GetNearestIdHandler_Private_Boolean_IEnumerable_1_T_Single_byref_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669257);
			ResourceCycle.NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669258);
			ResourceCycle.NativeMethodInfoPtr_ResetStaticState_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669259);
			ResourceCycle.NativeMethodInfoPtr_get_UpdateFunctions_Protected_Virtual_get_RegisteredUpdateFunctions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669260);
			ResourceCycle.NativeMethodInfoPtr_GetUpdateAllAction_Protected_Virtual_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669261);
			ResourceCycle.NativeMethodInfoPtr_UpdateAllInstances_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669262);
			ResourceCycle.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, 100669263);
		}

		// Token: 0x0600357E RID: 13694 RVA: 0x00184808 File Offset: 0x00182A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90548, XrefRangeEnd = 90579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600357F RID: 13695 RVA: 0x0018483C File Offset: 0x00182A3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90579, XrefRangeEnd = 90598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCycle.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003580 RID: 13696 RVA: 0x00184878 File Offset: 0x00182A78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90598, XrefRangeEnd = 90602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(ActorModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ActorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003581 RID: 13697 RVA: 0x001848BC File Offset: 0x00182ABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90602, XrefRangeEnd = 90611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(ActorModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ActorModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003582 RID: 13698 RVA: 0x00184900 File Offset: 0x00182B00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 90629, RefRangeEnd = 90633, XrefRangeStart = 90611, XrefRangeEnd = 90629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Attach(Joint joint, ResourceCycle.AdditionalRipeness additionalRipenessDelegate = null, ResourceCycle.DetachmentEvent detachmentDelegate = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(joint);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(additionalRipenessDelegate);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(detachmentDelegate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_Attach_Public_Void_Joint_AdditionalRipeness_DetachmentEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003583 RID: 13699 RVA: 0x00184968 File Offset: 0x00182B68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 90643, RefRangeEnd = 90644, XrefRangeStart = 90633, XrefRangeEnd = 90643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reattach(Joint joint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(joint);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_Reattach_Public_Void_Joint_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003584 RID: 13700 RVA: 0x001849AC File Offset: 0x00182BAC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 90655, RefRangeEnd = 90658, XrefRangeStart = 90644, XrefRangeEnd = 90655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Detach(ResourceCycle.AdditionalRipeness additionalRipenessDelegate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(additionalRipenessDelegate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_Detach_Public_Void_AdditionalRipeness_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003585 RID: 13701 RVA: 0x001849F0 File Offset: 0x00182BF0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 90674, RefRangeEnd = 90678, XrefRangeStart = 90658, XrefRangeEnd = 90674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DetachFromJoint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_DetachFromJoint_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003586 RID: 13702 RVA: 0x00184A24 File Offset: 0x00182C24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 90688, RefRangeEnd = 90689, XrefRangeStart = 90678, XrefRangeEnd = 90688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AttachPreservative(MiracleMix preservative)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(preservative);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_AttachPreservative_Public_Void_MiracleMix_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003587 RID: 13703 RVA: 0x00184A68 File Offset: 0x00182C68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 90692, RefRangeEnd = 90695, XrefRangeStart = 90689, XrefRangeEnd = 90692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DetachPreservative(MiracleMix preservative)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(preservative);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_DetachPreservative_Public_Void_MiracleMix_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003588 RID: 13704 RVA: 0x00184AAC File Offset: 0x00182CAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90695, XrefRangeEnd = 90707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Ignite(GameObject igniter)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(igniter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_Ignite_Public_Virtual_Final_New_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003589 RID: 13705 RVA: 0x00184AF0 File Offset: 0x00182CF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90707, XrefRangeEnd = 90709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImmediatelyRipen(float bonusRipenessHours)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref bonusRipenessHours;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_ImmediatelyRipen_Public_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600358A RID: 13706 RVA: 0x00184B30 File Offset: 0x00182D30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 90711, RefRangeEnd = 90712, XrefRangeStart = 90709, XrefRangeEnd = 90711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ImmediatelyRot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_ImmediatelyRot_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600358B RID: 13707 RVA: 0x00184B64 File Offset: 0x00182D64
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 90717, RefRangeEnd = 90721, XrefRangeStart = 90712, XrefRangeEnd = 90717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Vary(float val)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref val;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_Vary_Public_Static_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600358C RID: 13708 RVA: 0x00184BA4 File Offset: 0x00182DA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 90761, RefRangeEnd = 90762, XrefRangeStart = 90721, XrefRangeEnd = 90761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateInstance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_UpdateInstance_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600358D RID: 13709 RVA: 0x00184BD8 File Offset: 0x00182DD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90762, XrefRangeEnd = 90764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateToNow()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_UpdateToNow_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600358E RID: 13710 RVA: 0x00184C0C File Offset: 0x00182E0C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 90765, RefRangeEnd = 90766, XrefRangeStart = 90764, XrefRangeEnd = 90765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WouldProgressToRotten(double spawnTime, double worldTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref spawnTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_WouldProgressToRotten_Public_Boolean_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600358F RID: 13711 RVA: 0x00184C64 File Offset: 0x00182E64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 90767, RefRangeEnd = 90769, XrefRangeStart = 90766, XrefRangeEnd = 90767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceCycle.State GuessStateAtTime(double atTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref atTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_GuessStateAtTime_Public_State_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003590 RID: 13712 RVA: 0x00184CB0 File Offset: 0x00182EB0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 90813, RefRangeEnd = 90817, XrefRangeStart = 90769, XrefRangeEnd = 90813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProgressResource(double nextProgressionTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref nextProgressionTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_ProgressResource_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003591 RID: 13713 RVA: 0x00184CF0 File Offset: 0x00182EF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 90833, RefRangeEnd = 90835, XrefRangeStart = 90817, XrefRangeEnd = 90833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyWithFX(bool shouldSkipFX = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref shouldSkipFX;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_DestroyWithFX_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003592 RID: 13714 RVA: 0x00184D30 File Offset: 0x00182F30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 90838, RefRangeEnd = 90839, XrefRangeStart = 90835, XrefRangeEnd = 90838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Ripen()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_Ripen_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003593 RID: 13715 RVA: 0x00184D64 File Offset: 0x00182F64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 90857, RefRangeEnd = 90859, XrefRangeStart = 90839, XrefRangeEnd = 90857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MakeEdible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_MakeEdible_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003594 RID: 13716 RVA: 0x00184D98 File Offset: 0x00182F98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 90867, RefRangeEnd = 90869, XrefRangeStart = 90859, XrefRangeEnd = 90867, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Rot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_Rot_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003595 RID: 13717 RVA: 0x00184DCC File Offset: 0x00182FCC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 90869, RefRangeEnd = 90876, XrefRangeStart = 90869, XrefRangeEnd = 90869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceCycle.State GetState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_GetState_Internal_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003596 RID: 13718 RVA: 0x00184E08 File Offset: 0x00183008
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 90881, RefRangeEnd = 90884, XrefRangeStart = 90876, XrefRangeEnd = 90881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AdvanceProgressTime(float progressBaseAmount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref progressBaseAmount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_AdvanceProgressTime_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x00184E48 File Offset: 0x00183048
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 90903, RefRangeEnd = 90906, XrefRangeStart = 90884, XrefRangeEnd = 90903, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Eject(Rigidbody rigidbody)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(rigidbody);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_Eject_Public_Void_Rigidbody_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x00184E8C File Offset: 0x0018308C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 90928, RefRangeEnd = 90929, XrefRangeStart = 90906, XrefRangeEnd = 90928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInitState(ResourceCycle.State state, double progressTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progressTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_SetInitState_Private_Void_State_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x00184ED8 File Offset: 0x001830D8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 90942, RefRangeEnd = 90945, XrefRangeStart = 90929, XrefRangeEnd = 90942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRotten(bool immediate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref immediate;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_SetRotten_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600359A RID: 13722 RVA: 0x00184F18 File Offset: 0x00183118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90945, XrefRangeEnd = 90959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AttachToNearest()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_AttachToNearest_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x00184F54 File Offset: 0x00183154
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 90978, RefRangeEnd = 90980, XrefRangeStart = 90959, XrefRangeEnd = 90978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetNearest<T>(IEnumerable<T> items, float distance, out T picked) where T : PositionalModel
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(items);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref picked;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.MethodInfoStoreGeneric_GetNearest_Private_Boolean_IEnumerable_1_T_Single_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				picked = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x00185000 File Offset: 0x00183200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90980, XrefRangeEnd = 91005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetNearestIdHandler<T>(IEnumerable<T> items, float distance, out T picked) where T : IdHandler
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(items);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distance;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(T).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref picked;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.MethodInfoStoreGeneric_GetNearestIdHandler_Private_Boolean_IEnumerable_1_T_Single_byref_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(T).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				picked = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<T>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x0600359D RID: 13725 RVA: 0x001850AC File Offset: 0x001832AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91005, XrefRangeEnd = 91007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetDebugHUDText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600359E RID: 13726 RVA: 0x001850E4 File Offset: 0x001832E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91007, XrefRangeEnd = 91010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResetStaticState()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_ResetStaticState_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x0600359F RID: 13727 RVA: 0x0018510C File Offset: 0x0018330C
		public unsafe override RegisteredUpdateFunctions UpdateFunctions
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCycle.NativeMethodInfoPtr_get_UpdateFunctions_Protected_Virtual_get_RegisteredUpdateFunctions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060035A0 RID: 13728 RVA: 0x00185154 File Offset: 0x00183354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91010, XrefRangeEnd = 91021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Action GetUpdateAllAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCycle.NativeMethodInfoPtr_GetUpdateAllAction_Protected_Virtual_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
		}

		// Token: 0x060035A1 RID: 13729 RVA: 0x001851A0 File Offset: 0x001833A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91021, XrefRangeEnd = 91027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateAllInstances()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr_UpdateAllInstances_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060035A2 RID: 13730 RVA: 0x001851C8 File Offset: 0x001833C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91027, XrefRangeEnd = 91030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceCycle() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060035A3 RID: 13731 RVA: 0x0001E907 File Offset: 0x0001CB07
		public ResourceCycle(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x060035A4 RID: 13732 RVA: 0x00185204 File Offset: 0x00183404
		// (set) Token: 0x060035A5 RID: 13733 RVA: 0x0001E910 File Offset: 0x0001CB10
		public unsafe float UnripeGameHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_UnripeGameHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_UnripeGameHours)) = value;
			}
		}

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x060035A6 RID: 13734 RVA: 0x0018522C File Offset: 0x0018342C
		// (set) Token: 0x060035A7 RID: 13735 RVA: 0x0001E92B File Offset: 0x0001CB2B
		public unsafe float RipeGameHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_RipeGameHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_RipeGameHours)) = value;
			}
		}

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x060035A8 RID: 13736 RVA: 0x00185254 File Offset: 0x00183454
		// (set) Token: 0x060035A9 RID: 13737 RVA: 0x0001E946 File Offset: 0x0001CB46
		public unsafe float EdibleGameHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_EdibleGameHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_EdibleGameHours)) = value;
			}
		}

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x060035AA RID: 13738 RVA: 0x0018527C File Offset: 0x0018347C
		// (set) Token: 0x060035AB RID: 13739 RVA: 0x0001E961 File Offset: 0x0001CB61
		public unsafe float RottenGameHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_RottenGameHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_RottenGameHours)) = value;
			}
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x060035AC RID: 13740 RVA: 0x001852A4 File Offset: 0x001834A4
		// (set) Token: 0x060035AD RID: 13741 RVA: 0x0001E97C File Offset: 0x0001CB7C
		public unsafe Material RottenMat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_RottenMat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_RottenMat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x060035AE RID: 13742 RVA: 0x001852D4 File Offset: 0x001834D4
		// (set) Token: 0x060035AF RID: 13743 RVA: 0x0001E99B File Offset: 0x0001CB9B
		public unsafe GameObject DestroyFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_DestroyFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_DestroyFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x060035B0 RID: 13744 RVA: 0x00185304 File Offset: 0x00183504
		// (set) Token: 0x060035B1 RID: 13745 RVA: 0x0001E9BA File Offset: 0x0001CBBA
		public unsafe SECTR_AudioCue ReleaseCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_ReleaseCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_ReleaseCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x060035B2 RID: 13746 RVA: 0x00185334 File Offset: 0x00183534
		// (set) Token: 0x060035B3 RID: 13747 RVA: 0x0001E9D9 File Offset: 0x0001CBD9
		public unsafe Transform ToShake
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_ToShake);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_ToShake), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x060035B4 RID: 13748 RVA: 0x00185364 File Offset: 0x00183564
		// (set) Token: 0x060035B5 RID: 13749 RVA: 0x0001E9F8 File Offset: 0x0001CBF8
		public unsafe bool VacuumableWhenRipe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_VacuumableWhenRipe);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_VacuumableWhenRipe)) = value;
			}
		}

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x060035B6 RID: 13750 RVA: 0x0018538C File Offset: 0x0018358C
		// (set) Token: 0x060035B7 RID: 13751 RVA: 0x0001EA13 File Offset: 0x0001CC13
		public unsafe ResourceCycle.DetachmentEvent _onDetachment
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__onDetachment);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceCycle.DetachmentEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__onDetachment), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x060035B8 RID: 13752 RVA: 0x001853BC File Offset: 0x001835BC
		// (set) Token: 0x060035B9 RID: 13753 RVA: 0x0001EA32 File Offset: 0x0001CC32
		public unsafe bool AddEjectionForce
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_AddEjectionForce);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_AddEjectionForce)) = value;
			}
		}

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x060035BA RID: 13754 RVA: 0x001853E4 File Offset: 0x001835E4
		// (set) Token: 0x060035BB RID: 13755 RVA: 0x0001EA4D File Offset: 0x0001CC4D
		public unsafe float ReleasePrepTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_ReleasePrepTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_ReleasePrepTime)) = value;
			}
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x060035BC RID: 13756 RVA: 0x0018540C File Offset: 0x0018360C
		// (set) Token: 0x060035BD RID: 13757 RVA: 0x0001EA68 File Offset: 0x0001CC68
		public unsafe GameObject IgniteFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_IgniteFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr_IgniteFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x060035BE RID: 13758 RVA: 0x0018543C File Offset: 0x0018363C
		// (set) Token: 0x060035BF RID: 13759 RVA: 0x0001EA87 File Offset: 0x0001CC87
		public unsafe Vacuumable _vacuumable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__vacuumable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vacuumable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__vacuumable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x060035C0 RID: 13760 RVA: 0x0018546C File Offset: 0x0018366C
		// (set) Token: 0x060035C1 RID: 13761 RVA: 0x0001EAA6 File Offset: 0x0001CCA6
		public unsafe Renderer _mainRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__mainRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__mainRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x060035C2 RID: 13762 RVA: 0x0018549C File Offset: 0x0018369C
		// (set) Token: 0x060035C3 RID: 13763 RVA: 0x0001EAC5 File Offset: 0x0001CCC5
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x060035C4 RID: 13764 RVA: 0x001854CC File Offset: 0x001836CC
		// (set) Token: 0x060035C5 RID: 13765 RVA: 0x0001EAE4 File Offset: 0x0001CCE4
		public unsafe SafeJointReference _joint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__joint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SafeJointReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__joint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x060035C6 RID: 13766 RVA: 0x001854FC File Offset: 0x001836FC
		// (set) Token: 0x060035C7 RID: 13767 RVA: 0x0001EB03 File Offset: 0x0001CD03
		public unsafe Vector3 _defaultScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__defaultScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__defaultScale)) = value;
			}
		}

		// Token: 0x17001171 RID: 4465
		// (get) Token: 0x060035C8 RID: 13768 RVA: 0x00185524 File Offset: 0x00183724
		// (set) Token: 0x060035C9 RID: 13769 RVA: 0x0001EB1E File Offset: 0x0001CD1E
		public unsafe ResourceCycle.AdditionalRipeness _additionalRipenessDelegate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__additionalRipenessDelegate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceCycle.AdditionalRipeness>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__additionalRipenessDelegate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x060035CA RID: 13770 RVA: 0x00185554 File Offset: 0x00183754
		// (set) Token: 0x060035CB RID: 13771 RVA: 0x0001EB3D File Offset: 0x0001CD3D
		public unsafe bool _preparingToRelease
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__preparingToRelease);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__preparingToRelease)) = value;
			}
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x060035CC RID: 13772 RVA: 0x0018557C File Offset: 0x0018377C
		// (set) Token: 0x060035CD RID: 13773 RVA: 0x0001EB58 File Offset: 0x0001CD58
		public unsafe double _releaseAt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__releaseAt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__releaseAt)) = value;
			}
		}

		// Token: 0x17001174 RID: 4468
		// (get) Token: 0x060035CE RID: 13774 RVA: 0x001855A4 File Offset: 0x001837A4
		// (set) Token: 0x060035CF RID: 13775 RVA: 0x0001EB73 File Offset: 0x0001CD73
		public unsafe Material _rotInProgressMat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__rotInProgressMat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__rotInProgressMat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001175 RID: 4469
		// (get) Token: 0x060035D0 RID: 13776 RVA: 0x001855D4 File Offset: 0x001837D4
		// (set) Token: 0x060035D1 RID: 13777 RVA: 0x0001EB92 File Offset: 0x0001CD92
		public unsafe static float EJECT_TORQUE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCycle.NativeFieldInfoPtr_EJECT_TORQUE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCycle.NativeFieldInfoPtr_EJECT_TORQUE, (void*)(&value));
			}
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x060035D2 RID: 13778 RVA: 0x001855F0 File Offset: 0x001837F0
		// (set) Token: 0x060035D3 RID: 13779 RVA: 0x0001EBA0 File Offset: 0x0001CDA0
		public unsafe static float EJECT_FORCE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCycle.NativeFieldInfoPtr_EJECT_FORCE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCycle.NativeFieldInfoPtr_EJECT_FORCE, (void*)(&value));
			}
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x060035D4 RID: 13780 RVA: 0x0018560C File Offset: 0x0018380C
		// (set) Token: 0x060035D5 RID: 13781 RVA: 0x0001EBAE File Offset: 0x0001CDAE
		public unsafe static float UNRIPE_SCALE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCycle.NativeFieldInfoPtr_UNRIPE_SCALE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCycle.NativeFieldInfoPtr_UNRIPE_SCALE, (void*)(&value));
			}
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x060035D6 RID: 13782 RVA: 0x00185628 File Offset: 0x00183828
		// (set) Token: 0x060035D7 RID: 13783 RVA: 0x0001EBBC File Offset: 0x0001CDBC
		public unsafe static float RIPEN_SCALE_TIME
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCycle.NativeFieldInfoPtr_RIPEN_SCALE_TIME, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCycle.NativeFieldInfoPtr_RIPEN_SCALE_TIME, (void*)(&value));
			}
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x060035D8 RID: 13784 RVA: 0x00185644 File Offset: 0x00183844
		// (set) Token: 0x060035D9 RID: 13785 RVA: 0x0001EBCA File Offset: 0x0001CDCA
		public unsafe static float VIBRATE_AMPLITUDE
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCycle.NativeFieldInfoPtr_VIBRATE_AMPLITUDE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCycle.NativeFieldInfoPtr_VIBRATE_AMPLITUDE, (void*)(&value));
			}
		}

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x060035DA RID: 13786 RVA: 0x00185660 File Offset: 0x00183860
		// (set) Token: 0x060035DB RID: 13787 RVA: 0x0001EBD8 File Offset: 0x0001CDD8
		public unsafe static float ROT_PROGRESS_PER_SEC
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCycle.NativeFieldInfoPtr_ROT_PROGRESS_PER_SEC, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCycle.NativeFieldInfoPtr_ROT_PROGRESS_PER_SEC, (void*)(&value));
			}
		}

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x060035DC RID: 13788 RVA: 0x0018567C File Offset: 0x0018387C
		// (set) Token: 0x060035DD RID: 13789 RVA: 0x0001EBE6 File Offset: 0x0001CDE6
		public unsafe static string ROT_SHADER_PARAM
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ResourceCycle.NativeFieldInfoPtr_ROT_SHADER_PARAM, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCycle.NativeFieldInfoPtr_ROT_SHADER_PARAM, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x060035DE RID: 13790 RVA: 0x0018569C File Offset: 0x0018389C
		// (set) Token: 0x060035DF RID: 13791 RVA: 0x0001EBF8 File Offset: 0x0001CDF8
		public unsafe bool _hasVacuumable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__hasVacuumable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__hasVacuumable)) = value;
			}
		}

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x060035E0 RID: 13792 RVA: 0x001856C4 File Offset: 0x001838C4
		// (set) Token: 0x060035E1 RID: 13793 RVA: 0x0001EC13 File Offset: 0x0001CE13
		public unsafe Rigidbody _body
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__body);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__body), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x060035E2 RID: 13794 RVA: 0x001856F4 File Offset: 0x001838F4
		// (set) Token: 0x060035E3 RID: 13795 RVA: 0x0001EC32 File Offset: 0x0001CE32
		public unsafe Vector3 _toShakeDefaultPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__toShakeDefaultPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__toShakeDefaultPos)) = value;
			}
		}

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x060035E4 RID: 13796 RVA: 0x0018571C File Offset: 0x0018391C
		// (set) Token: 0x060035E5 RID: 13797 RVA: 0x0001EC4D File Offset: 0x0001CE4D
		public unsafe float _vibrateAmplitude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__vibrateAmplitude);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__vibrateAmplitude)) = value;
			}
		}

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x060035E6 RID: 13798 RVA: 0x00185744 File Offset: 0x00183944
		// (set) Token: 0x060035E7 RID: 13799 RVA: 0x0001EC68 File Offset: 0x0001CE68
		public unsafe Identifiable _ident
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__ident);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Identifiable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__ident), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x060035E8 RID: 13800 RVA: 0x00185774 File Offset: 0x00183974
		// (set) Token: 0x060035E9 RID: 13801 RVA: 0x0001EC87 File Offset: 0x0001CE87
		public unsafe ProduceModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProduceModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x060035EA RID: 13802 RVA: 0x001857A4 File Offset: 0x001839A4
		// (set) Token: 0x060035EB RID: 13803 RVA: 0x0001ECA6 File Offset: 0x0001CEA6
		public unsafe MiracleMix _preservative
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__preservative);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MiracleMix>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.NativeFieldInfoPtr__preservative), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002182 RID: 8578
		private static readonly IntPtr NativeFieldInfoPtr_UnripeGameHours;

		// Token: 0x04002183 RID: 8579
		private static readonly IntPtr NativeFieldInfoPtr_RipeGameHours;

		// Token: 0x04002184 RID: 8580
		private static readonly IntPtr NativeFieldInfoPtr_EdibleGameHours;

		// Token: 0x04002185 RID: 8581
		private static readonly IntPtr NativeFieldInfoPtr_RottenGameHours;

		// Token: 0x04002186 RID: 8582
		private static readonly IntPtr NativeFieldInfoPtr_RottenMat;

		// Token: 0x04002187 RID: 8583
		private static readonly IntPtr NativeFieldInfoPtr_DestroyFX;

		// Token: 0x04002188 RID: 8584
		private static readonly IntPtr NativeFieldInfoPtr_ReleaseCue;

		// Token: 0x04002189 RID: 8585
		private static readonly IntPtr NativeFieldInfoPtr_ToShake;

		// Token: 0x0400218A RID: 8586
		private static readonly IntPtr NativeFieldInfoPtr_VacuumableWhenRipe;

		// Token: 0x0400218B RID: 8587
		private static readonly IntPtr NativeFieldInfoPtr__onDetachment;

		// Token: 0x0400218C RID: 8588
		private static readonly IntPtr NativeFieldInfoPtr_AddEjectionForce;

		// Token: 0x0400218D RID: 8589
		private static readonly IntPtr NativeFieldInfoPtr_ReleasePrepTime;

		// Token: 0x0400218E RID: 8590
		private static readonly IntPtr NativeFieldInfoPtr_IgniteFX;

		// Token: 0x0400218F RID: 8591
		private static readonly IntPtr NativeFieldInfoPtr__vacuumable;

		// Token: 0x04002190 RID: 8592
		private static readonly IntPtr NativeFieldInfoPtr__mainRenderer;

		// Token: 0x04002191 RID: 8593
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x04002192 RID: 8594
		private static readonly IntPtr NativeFieldInfoPtr__joint;

		// Token: 0x04002193 RID: 8595
		private static readonly IntPtr NativeFieldInfoPtr__defaultScale;

		// Token: 0x04002194 RID: 8596
		private static readonly IntPtr NativeFieldInfoPtr__additionalRipenessDelegate;

		// Token: 0x04002195 RID: 8597
		private static readonly IntPtr NativeFieldInfoPtr__preparingToRelease;

		// Token: 0x04002196 RID: 8598
		private static readonly IntPtr NativeFieldInfoPtr__releaseAt;

		// Token: 0x04002197 RID: 8599
		private static readonly IntPtr NativeFieldInfoPtr__rotInProgressMat;

		// Token: 0x04002198 RID: 8600
		private static readonly IntPtr NativeFieldInfoPtr_EJECT_TORQUE;

		// Token: 0x04002199 RID: 8601
		private static readonly IntPtr NativeFieldInfoPtr_EJECT_FORCE;

		// Token: 0x0400219A RID: 8602
		private static readonly IntPtr NativeFieldInfoPtr_UNRIPE_SCALE;

		// Token: 0x0400219B RID: 8603
		private static readonly IntPtr NativeFieldInfoPtr_RIPEN_SCALE_TIME;

		// Token: 0x0400219C RID: 8604
		private static readonly IntPtr NativeFieldInfoPtr_VIBRATE_AMPLITUDE;

		// Token: 0x0400219D RID: 8605
		private static readonly IntPtr NativeFieldInfoPtr_ROT_PROGRESS_PER_SEC;

		// Token: 0x0400219E RID: 8606
		private static readonly IntPtr NativeFieldInfoPtr_ROT_SHADER_PARAM;

		// Token: 0x0400219F RID: 8607
		private static readonly IntPtr NativeFieldInfoPtr__hasVacuumable;

		// Token: 0x040021A0 RID: 8608
		private static readonly IntPtr NativeFieldInfoPtr__body;

		// Token: 0x040021A1 RID: 8609
		private static readonly IntPtr NativeFieldInfoPtr__toShakeDefaultPos;

		// Token: 0x040021A2 RID: 8610
		private static readonly IntPtr NativeFieldInfoPtr__vibrateAmplitude;

		// Token: 0x040021A3 RID: 8611
		private static readonly IntPtr NativeFieldInfoPtr__ident;

		// Token: 0x040021A4 RID: 8612
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x040021A5 RID: 8613
		private static readonly IntPtr NativeFieldInfoPtr__preservative;

		// Token: 0x040021A6 RID: 8614
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x040021A7 RID: 8615
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0;

		// Token: 0x040021A8 RID: 8616
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ActorModel_0;

		// Token: 0x040021A9 RID: 8617
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ActorModel_0;

		// Token: 0x040021AA RID: 8618
		private static readonly IntPtr NativeMethodInfoPtr_Attach_Public_Void_Joint_AdditionalRipeness_DetachmentEvent_0;

		// Token: 0x040021AB RID: 8619
		private static readonly IntPtr NativeMethodInfoPtr_Reattach_Public_Void_Joint_0;

		// Token: 0x040021AC RID: 8620
		private static readonly IntPtr NativeMethodInfoPtr_Detach_Public_Void_AdditionalRipeness_0;

		// Token: 0x040021AD RID: 8621
		private static readonly IntPtr NativeMethodInfoPtr_DetachFromJoint_Private_Void_0;

		// Token: 0x040021AE RID: 8622
		private static readonly IntPtr NativeMethodInfoPtr_AttachPreservative_Public_Void_MiracleMix_0;

		// Token: 0x040021AF RID: 8623
		private static readonly IntPtr NativeMethodInfoPtr_DetachPreservative_Public_Void_MiracleMix_0;

		// Token: 0x040021B0 RID: 8624
		private static readonly IntPtr NativeMethodInfoPtr_Ignite_Public_Virtual_Final_New_Void_GameObject_0;

		// Token: 0x040021B1 RID: 8625
		private static readonly IntPtr NativeMethodInfoPtr_ImmediatelyRipen_Public_Void_Single_0;

		// Token: 0x040021B2 RID: 8626
		private static readonly IntPtr NativeMethodInfoPtr_ImmediatelyRot_Public_Void_0;

		// Token: 0x040021B3 RID: 8627
		private static readonly IntPtr NativeMethodInfoPtr_Vary_Public_Static_Single_Single_0;

		// Token: 0x040021B4 RID: 8628
		private static readonly IntPtr NativeMethodInfoPtr_UpdateInstance_Private_Void_0;

		// Token: 0x040021B5 RID: 8629
		private static readonly IntPtr NativeMethodInfoPtr_UpdateToNow_Public_Void_0;

		// Token: 0x040021B6 RID: 8630
		private static readonly IntPtr NativeMethodInfoPtr_WouldProgressToRotten_Public_Boolean_Double_Double_0;

		// Token: 0x040021B7 RID: 8631
		private static readonly IntPtr NativeMethodInfoPtr_GuessStateAtTime_Public_State_Double_0;

		// Token: 0x040021B8 RID: 8632
		private static readonly IntPtr NativeMethodInfoPtr_ProgressResource_Public_Void_Double_0;

		// Token: 0x040021B9 RID: 8633
		private static readonly IntPtr NativeMethodInfoPtr_DestroyWithFX_Public_Void_Boolean_0;

		// Token: 0x040021BA RID: 8634
		private static readonly IntPtr NativeMethodInfoPtr_Ripen_Private_Void_0;

		// Token: 0x040021BB RID: 8635
		private static readonly IntPtr NativeMethodInfoPtr_MakeEdible_Private_Void_0;

		// Token: 0x040021BC RID: 8636
		private static readonly IntPtr NativeMethodInfoPtr_Rot_Private_Void_0;

		// Token: 0x040021BD RID: 8637
		private static readonly IntPtr NativeMethodInfoPtr_GetState_Internal_State_0;

		// Token: 0x040021BE RID: 8638
		private static readonly IntPtr NativeMethodInfoPtr_AdvanceProgressTime_Private_Void_Single_0;

		// Token: 0x040021BF RID: 8639
		private static readonly IntPtr NativeMethodInfoPtr_Eject_Public_Void_Rigidbody_0;

		// Token: 0x040021C0 RID: 8640
		private static readonly IntPtr NativeMethodInfoPtr_SetInitState_Private_Void_State_Double_0;

		// Token: 0x040021C1 RID: 8641
		private static readonly IntPtr NativeMethodInfoPtr_SetRotten_Private_Void_Boolean_0;

		// Token: 0x040021C2 RID: 8642
		private static readonly IntPtr NativeMethodInfoPtr_AttachToNearest_Private_Boolean_0;

		// Token: 0x040021C3 RID: 8643
		private static readonly IntPtr NativeMethodInfoPtr_GetNearest_Private_Boolean_IEnumerable_1_T_Single_byref_T_0;

		// Token: 0x040021C4 RID: 8644
		private static readonly IntPtr NativeMethodInfoPtr_GetNearestIdHandler_Private_Boolean_IEnumerable_1_T_Single_byref_T_0;

		// Token: 0x040021C5 RID: 8645
		private static readonly IntPtr NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0;

		// Token: 0x040021C6 RID: 8646
		private static readonly IntPtr NativeMethodInfoPtr_ResetStaticState_Private_Static_Void_0;

		// Token: 0x040021C7 RID: 8647
		private static readonly IntPtr NativeMethodInfoPtr_get_UpdateFunctions_Protected_Virtual_get_RegisteredUpdateFunctions_0;

		// Token: 0x040021C8 RID: 8648
		private static readonly IntPtr NativeMethodInfoPtr_GetUpdateAllAction_Protected_Virtual_Action_0;

		// Token: 0x040021C9 RID: 8649
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAllInstances_Private_Static_Void_0;

		// Token: 0x040021CA RID: 8650
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200109D RID: 4253
		[OriginalName("Assembly-CSharp.dll", "", "State")]
		[Serializable]
		public enum State
		{
			// Token: 0x0400D5EA RID: 54762
			UNRIPE,
			// Token: 0x0400D5EB RID: 54763
			RIPE,
			// Token: 0x0400D5EC RID: 54764
			EDIBLE,
			// Token: 0x0400D5ED RID: 54765
			ROTTEN
		}

		// Token: 0x0200109E RID: 4254
		[Serializable]
		public class CycleData : Il2CppSystem.Object
		{
			// Token: 0x06014B16 RID: 84758 RVA: 0x00505C6C File Offset: 0x00503E6C
			// Note: this type is marked as 'beforefieldinit'.
			static CycleData()
			{
				Il2CppClassPointerStore<ResourceCycle.CycleData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "CycleData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceCycle.CycleData>.NativeClassPtr);
				ResourceCycle.CycleData.NativeFieldInfoPtr_State = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle.CycleData>.NativeClassPtr, "State");
				ResourceCycle.CycleData.NativeFieldInfoPtr_ProgressTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycle.CycleData>.NativeClassPtr, "ProgressTime");
				ResourceCycle.CycleData.NativeMethodInfoPtr__ctor_Public_Void_State_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.CycleData>.NativeClassPtr, 100669264);
				ResourceCycle.CycleData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.CycleData>.NativeClassPtr, 100669265);
				ResourceCycle.CycleData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.CycleData>.NativeClassPtr, 100669266);
				ResourceCycle.CycleData.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.CycleData>.NativeClassPtr, 100669267);
			}

			// Token: 0x06014B17 RID: 84759 RVA: 0x00505D10 File Offset: 0x00503F10
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 90379, RefRangeEnd = 90380, XrefRangeStart = 90378, XrefRangeEnd = 90379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CycleData(ResourceCycle.State state, float progressTime) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceCycle.CycleData>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref state;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progressTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.CycleData.NativeMethodInfoPtr__ctor_Public_Void_State_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B18 RID: 84760 RVA: 0x00505D68 File Offset: 0x00503F68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90380, XrefRangeEnd = 90382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override bool Equals(Il2CppSystem.Object o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCycle.CycleData.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014B19 RID: 84761 RVA: 0x00505DC0 File Offset: 0x00503FC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90382, XrefRangeEnd = 90384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCycle.CycleData.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014B1A RID: 84762 RVA: 0x00505E08 File Offset: 0x00504008
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 90384, XrefRangeEnd = 90391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCycle.CycleData.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06014B1B RID: 84763 RVA: 0x000B1869 File Offset: 0x000AFA69
			public CycleData(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006A8D RID: 27277
			// (get) Token: 0x06014B1C RID: 84764 RVA: 0x00505E4C File Offset: 0x0050404C
			// (set) Token: 0x06014B1D RID: 84765 RVA: 0x000B1872 File Offset: 0x000AFA72
			public unsafe ResourceCycle.State State
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.CycleData.NativeFieldInfoPtr_State);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.CycleData.NativeFieldInfoPtr_State)) = value;
				}
			}

			// Token: 0x17006A8E RID: 27278
			// (get) Token: 0x06014B1E RID: 84766 RVA: 0x00505E74 File Offset: 0x00504074
			// (set) Token: 0x06014B1F RID: 84767 RVA: 0x000B188D File Offset: 0x000AFA8D
			public unsafe float ProgressTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.CycleData.NativeFieldInfoPtr_ProgressTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycle.CycleData.NativeFieldInfoPtr_ProgressTime)) = value;
				}
			}

			// Token: 0x0400D5EE RID: 54766
			private static readonly IntPtr NativeFieldInfoPtr_State;

			// Token: 0x0400D5EF RID: 54767
			private static readonly IntPtr NativeFieldInfoPtr_ProgressTime;

			// Token: 0x0400D5F0 RID: 54768
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_State_Single_0;

			// Token: 0x0400D5F1 RID: 54769
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

			// Token: 0x0400D5F2 RID: 54770
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x0400D5F3 RID: 54771
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
		}

		// Token: 0x0200109F RID: 4255
		public sealed class AdditionalRipeness : MulticastDelegate
		{
			// Token: 0x06014B20 RID: 84768 RVA: 0x00505E9C File Offset: 0x0050409C
			// Note: this type is marked as 'beforefieldinit'.
			static AdditionalRipeness()
			{
				Il2CppClassPointerStore<ResourceCycle.AdditionalRipeness>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "AdditionalRipeness");
				ResourceCycle.AdditionalRipeness.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.AdditionalRipeness>.NativeClassPtr, 100669268);
				ResourceCycle.AdditionalRipeness.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.AdditionalRipeness>.NativeClassPtr, 100669269);
				ResourceCycle.AdditionalRipeness.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.AdditionalRipeness>.NativeClassPtr, 100669270);
				ResourceCycle.AdditionalRipeness.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Single_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.AdditionalRipeness>.NativeClassPtr, 100669271);
			}

			// Token: 0x06014B21 RID: 84769 RVA: 0x00505F10 File Offset: 0x00504110
			[CallerCount(154)]
			[CachedScanResults(RefRangeStart = 90394, RefRangeEnd = 90548, XrefRangeStart = 90391, XrefRangeEnd = 90394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AdditionalRipeness(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceCycle.AdditionalRipeness>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.AdditionalRipeness.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B22 RID: 84770 RVA: 0x00505F6C File Offset: 0x0050416C
			[CallerCount(0)]
			public unsafe float Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.AdditionalRipeness.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014B23 RID: 84771 RVA: 0x00505FA8 File Offset: 0x005041A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.AdditionalRipeness.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06014B24 RID: 84772 RVA: 0x0050600C File Offset: 0x0050420C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.AdditionalRipeness.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Single_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014B25 RID: 84773 RVA: 0x000B18A8 File Offset: 0x000AFAA8
			public AdditionalRipeness(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06014B26 RID: 84774 RVA: 0x000B18B1 File Offset: 0x000AFAB1
			public static implicit operator ResourceCycle.AdditionalRipeness(Func<float> A_0)
			{
				return DelegateSupport.ConvertDelegate<ResourceCycle.AdditionalRipeness>(A_0);
			}

			// Token: 0x06014B27 RID: 84775 RVA: 0x000B18B9 File Offset: 0x000AFAB9
			public static ResourceCycle.AdditionalRipeness operator +(ResourceCycle.AdditionalRipeness A_0, ResourceCycle.AdditionalRipeness A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ResourceCycle.AdditionalRipeness>();
			}

			// Token: 0x06014B28 RID: 84776 RVA: 0x000B18C7 File Offset: 0x000AFAC7
			public static ResourceCycle.AdditionalRipeness operator -(ResourceCycle.AdditionalRipeness A_0, ResourceCycle.AdditionalRipeness A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<ResourceCycle.AdditionalRipeness>();
				}
				return result;
			}

			// Token: 0x0400D5F4 RID: 54772
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400D5F5 RID: 54773
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Single_0;

			// Token: 0x0400D5F6 RID: 54774
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x0400D5F7 RID: 54775
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Single_IAsyncResult_0;
		}

		// Token: 0x020010A0 RID: 4256
		public sealed class DetachmentEvent : MulticastDelegate
		{
			// Token: 0x06014B29 RID: 84777 RVA: 0x0050605C File Offset: 0x0050425C
			// Note: this type is marked as 'beforefieldinit'.
			static DetachmentEvent()
			{
				Il2CppClassPointerStore<ResourceCycle.DetachmentEvent>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr, "DetachmentEvent");
				ResourceCycle.DetachmentEvent.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.DetachmentEvent>.NativeClassPtr, 100669272);
				ResourceCycle.DetachmentEvent.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.DetachmentEvent>.NativeClassPtr, 100669273);
				ResourceCycle.DetachmentEvent.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.DetachmentEvent>.NativeClassPtr, 100669274);
				ResourceCycle.DetachmentEvent.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycle.DetachmentEvent>.NativeClassPtr, 100669275);
			}

			// Token: 0x06014B2A RID: 84778 RVA: 0x005060D0 File Offset: 0x005042D0
			[CallerCount(767)]
			[CachedScanResults(RefRangeStart = 7985, RefRangeEnd = 8752, XrefRangeStart = 7985, XrefRangeEnd = 8752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DetachmentEvent(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceCycle.DetachmentEvent>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.DetachmentEvent.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B2B RID: 84779 RVA: 0x0050612C File Offset: 0x0050432C
			[CallerCount(0)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.DetachmentEvent.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B2C RID: 84780 RVA: 0x00506160 File Offset: 0x00504360
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.DetachmentEvent.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06014B2D RID: 84781 RVA: 0x005061C4 File Offset: 0x005043C4
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycle.DetachmentEvent.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B2E RID: 84782 RVA: 0x000B18D8 File Offset: 0x000AFAD8
			public DetachmentEvent(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06014B2F RID: 84783 RVA: 0x000B18E1 File Offset: 0x000AFAE1
			public static implicit operator ResourceCycle.DetachmentEvent(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<ResourceCycle.DetachmentEvent>(A_0);
			}

			// Token: 0x06014B30 RID: 84784 RVA: 0x000B18E9 File Offset: 0x000AFAE9
			public static ResourceCycle.DetachmentEvent operator +(ResourceCycle.DetachmentEvent A_0, ResourceCycle.DetachmentEvent A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ResourceCycle.DetachmentEvent>();
			}

			// Token: 0x06014B31 RID: 84785 RVA: 0x000B18F7 File Offset: 0x000AFAF7
			public static ResourceCycle.DetachmentEvent operator -(ResourceCycle.DetachmentEvent A_0, ResourceCycle.DetachmentEvent A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<ResourceCycle.DetachmentEvent>();
				}
				return result;
			}

			// Token: 0x0400D5F8 RID: 54776
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400D5F9 RID: 54777
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x0400D5FA RID: 54778
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x0400D5FB RID: 54779
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x020010A1 RID: 4257
		private sealed class MethodInfoStoreGeneric_GetNearest_Private_Boolean_IEnumerable_1_T_Single_byref_T_0<T>
		{
			// Token: 0x0400D5FC RID: 54780
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ResourceCycle.NativeMethodInfoPtr_GetNearest_Private_Boolean_IEnumerable_1_T_Single_byref_T_0, Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}

		// Token: 0x020010A2 RID: 4258
		private sealed class MethodInfoStoreGeneric_GetNearestIdHandler_Private_Boolean_IEnumerable_1_T_Single_byref_T_0<T>
		{
			// Token: 0x0400D5FD RID: 54781
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ResourceCycle.NativeMethodInfoPtr_GetNearestIdHandler_Private_Boolean_IEnumerable_1_T_Single_byref_T_0, Il2CppClassPointerStore<ResourceCycle>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}
	}
}
