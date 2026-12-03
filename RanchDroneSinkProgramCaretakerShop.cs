using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone.Productivity;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C2C RID: 3116
	public class RanchDroneSinkProgramCaretakerShop : RanchDroneSinkProgramBase<ScorePlort>
	{
		// Token: 0x06010092 RID: 65682 RVA: 0x004196D4 File Offset: 0x004178D4
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSinkProgramCaretakerShop()
		{
			Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSinkProgramCaretakerShop");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr);
			RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__eventStore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, "_eventStore");
			RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__sceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, "_sceneGroup");
			RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__sprinkleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, "_sprinkleType");
			RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__sprinkleCurrencyDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, "_sprinkleCurrencyDef");
			RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, "_orientation");
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_IdentifiableType_CurrencyDefinition_RanchDroneMove_IEventStore_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694628);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694629);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694630);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694631);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694632);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694633);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694634);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694635);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694636);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694637);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_ScorePlort_IdentifiableType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694638);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_ScorePlort_IEnumerable_1_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694639);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694640);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694641);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694642);
			RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr__Prioritize_b__17_1_Private_Single_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, 100694643);
		}

		// Token: 0x06010093 RID: 65683 RVA: 0x004198A8 File Offset: 0x00417AA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322753, XrefRangeEnd = 322777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSinkProgramCaretakerShop(RanchDrone drone, TimeDirector timeDir, RanchMetadata metadata, IdentifiableType sprinkleType, CurrencyDefinition sprinkleCurrencyDef, RanchDroneMove moveController, IEventStore eventStore, SceneGroup sceneGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(metadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprinkleType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprinkleCurrencyDef);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventStore);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_IdentifiableType_CurrencyDefinition_RanchDroneMove_IEventStore_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010094 RID: 65684 RVA: 0x00419978 File Offset: 0x00417B78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322777, XrefRangeEnd = 322785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010095 RID: 65685 RVA: 0x004199B4 File Offset: 0x00417BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322785, XrefRangeEnd = 322788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010096 RID: 65686 RVA: 0x004199F0 File Offset: 0x00417BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322788, XrefRangeEnd = 322791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010097 RID: 65687 RVA: 0x00419A2C File Offset: 0x00417C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010098 RID: 65688 RVA: 0x00419A68 File Offset: 0x00417C68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322791, XrefRangeEnd = 322795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010099 RID: 65689 RVA: 0x00419AB0 File Offset: 0x00417CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322795, XrefRangeEnd = 322810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OnAction_Deposit(bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601009A RID: 65690 RVA: 0x00419B04 File Offset: 0x00417D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322810, XrefRangeEnd = 322813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601009B RID: 65691 RVA: 0x00419B5C File Offset: 0x00417D5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322813, XrefRangeEnd = 322816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601009C RID: 65692 RVA: 0x00419BB4 File Offset: 0x00417DB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322816, XrefRangeEnd = 322828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IRanchDroneSinkProgram.FastForwardResponse FastForward(IdentifiableType id, bool overflow, double endTime, int maxFastForward)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxFastForward;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneSinkProgram.FastForwardResponse>(intPtr3) : null;
		}

		// Token: 0x0601009D RID: 65693 RVA: 0x00419C3C File Offset: 0x00417E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322828, XrefRangeEnd = 322835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<ScorePlort> GetSinks(IdentifiableType id, bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_ScorePlort_IdentifiableType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ScorePlort>>(intPtr3) : null;
		}

		// Token: 0x0601009E RID: 65694 RVA: 0x00419CA8 File Offset: 0x00417EA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322835, XrefRangeEnd = 322869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<ScorePlort> Prioritize(IEnumerable<ScorePlort> sinks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sinks);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_ScorePlort_IEnumerable_1_ScorePlort_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ScorePlort>>(intPtr3) : null;
		}

		// Token: 0x0601009F RID: 65695 RVA: 0x00419D04 File Offset: 0x00417F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetTargetGameObject(ScorePlort sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_ScorePlort_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060100A0 RID: 65696 RVA: 0x00419D60 File Offset: 0x00417F60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322869, XrefRangeEnd = 322876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Orientation> GetTargetOrientations(ScorePlort sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_ScorePlort_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x060100A1 RID: 65697 RVA: 0x00419DBC File Offset: 0x00417FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322876, XrefRangeEnd = 322878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPathGenerationFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100A2 RID: 65698 RVA: 0x00419DF8 File Offset: 0x00417FF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322878, XrefRangeEnd = 322880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float _Prioritize_b__17_1(ScorePlort m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop.NativeMethodInfoPtr__Prioritize_b__17_1_Private_Single_ScorePlort_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100A3 RID: 65699 RVA: 0x0008A1B4 File Offset: 0x000883B4
		public RanchDroneSinkProgramCaretakerShop(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700532D RID: 21293
		// (get) Token: 0x060100A4 RID: 65700 RVA: 0x00419E48 File Offset: 0x00418048
		// (set) Token: 0x060100A5 RID: 65701 RVA: 0x0008A1BD File Offset: 0x000883BD
		public unsafe IEventStore _eventStore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__eventStore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEventStore>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__eventStore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700532E RID: 21294
		// (get) Token: 0x060100A6 RID: 65702 RVA: 0x00419E78 File Offset: 0x00418078
		// (set) Token: 0x060100A7 RID: 65703 RVA: 0x0008A1DC File Offset: 0x000883DC
		public unsafe SceneGroup _sceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__sceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__sceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700532F RID: 21295
		// (get) Token: 0x060100A8 RID: 65704 RVA: 0x00419EA8 File Offset: 0x004180A8
		// (set) Token: 0x060100A9 RID: 65705 RVA: 0x0008A1FB File Offset: 0x000883FB
		public unsafe IdentifiableType _sprinkleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__sprinkleType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__sprinkleType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005330 RID: 21296
		// (get) Token: 0x060100AA RID: 65706 RVA: 0x00419ED8 File Offset: 0x004180D8
		// (set) Token: 0x060100AB RID: 65707 RVA: 0x0008A21A File Offset: 0x0008841A
		public unsafe CurrencyDefinition _sprinkleCurrencyDef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__sprinkleCurrencyDef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CurrencyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__sprinkleCurrencyDef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005331 RID: 21297
		// (get) Token: 0x060100AC RID: 65708 RVA: 0x00419F08 File Offset: 0x00418108
		// (set) Token: 0x060100AD RID: 65709 RVA: 0x0008A239 File Offset: 0x00088439
		public unsafe CatcherOrientation _orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__orientation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CatcherOrientation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.NativeFieldInfoPtr__orientation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A67B RID: 42619
		private static readonly IntPtr NativeFieldInfoPtr__eventStore;

		// Token: 0x0400A67C RID: 42620
		private static readonly IntPtr NativeFieldInfoPtr__sceneGroup;

		// Token: 0x0400A67D RID: 42621
		private static readonly IntPtr NativeFieldInfoPtr__sprinkleType;

		// Token: 0x0400A67E RID: 42622
		private static readonly IntPtr NativeFieldInfoPtr__sprinkleCurrencyDef;

		// Token: 0x0400A67F RID: 42623
		private static readonly IntPtr NativeFieldInfoPtr__orientation;

		// Token: 0x0400A680 RID: 42624
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_IdentifiableType_CurrencyDefinition_RanchDroneMove_IEventStore_SceneGroup_0;

		// Token: 0x0400A681 RID: 42625
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0;

		// Token: 0x0400A682 RID: 42626
		private static readonly IntPtr NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0;

		// Token: 0x0400A683 RID: 42627
		private static readonly IntPtr NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0;

		// Token: 0x0400A684 RID: 42628
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0;

		// Token: 0x0400A685 RID: 42629
		private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0;

		// Token: 0x0400A686 RID: 42630
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0;

		// Token: 0x0400A687 RID: 42631
		private static readonly IntPtr NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0;

		// Token: 0x0400A688 RID: 42632
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0;

		// Token: 0x0400A689 RID: 42633
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0;

		// Token: 0x0400A68A RID: 42634
		private static readonly IntPtr NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_ScorePlort_IdentifiableType_Boolean_0;

		// Token: 0x0400A68B RID: 42635
		private static readonly IntPtr NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_ScorePlort_IEnumerable_1_ScorePlort_0;

		// Token: 0x0400A68C RID: 42636
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_ScorePlort_0;

		// Token: 0x0400A68D RID: 42637
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_ScorePlort_0;

		// Token: 0x0400A68E RID: 42638
		private static readonly IntPtr NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0;

		// Token: 0x0400A68F RID: 42639
		private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__17_1_Private_Single_ScorePlort_0;

		// Token: 0x020017B8 RID: 6072
		public class Comparer : SRComparer<ScorePlort>
		{
			// Token: 0x0601949A RID: 103578 RVA: 0x000D3686 File Offset: 0x000D1886
			// Note: this type is marked as 'beforefieldinit'.
			static Comparer()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.Comparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, "Comparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.Comparer>.NativeClassPtr);
				RanchDroneSinkProgramCaretakerShop.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.Comparer>.NativeClassPtr, 100694644);
			}

			// Token: 0x0601949B RID: 103579 RVA: 0x005E6E6C File Offset: 0x005E506C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322683, XrefRangeEnd = 322686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Comparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.Comparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601949C RID: 103580 RVA: 0x000D36BA File Offset: 0x000D18BA
			public Comparer(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0401058C RID: 66956
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020017B9 RID: 6073
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramCaretakerShop+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x0601949D RID: 103581 RVA: 0x005E6EA8 File Offset: 0x005E50A8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c>.NativeClassPtr);
				RanchDroneSinkProgramCaretakerShop.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c>.NativeClassPtr, "<>9");
				RanchDroneSinkProgramCaretakerShop.__c.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c>.NativeClassPtr, "<>9__17_0");
				RanchDroneSinkProgramCaretakerShop.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c>.NativeClassPtr, 100694646);
				RanchDroneSinkProgramCaretakerShop.__c.NativeMethodInfoPtr__Prioritize_b__17_0_Internal_ScorePlort_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c>.NativeClassPtr, 100694647);
			}

			// Token: 0x0601949E RID: 103582 RVA: 0x005E6F24 File Offset: 0x005E5124
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601949F RID: 103583 RVA: 0x005E6F60 File Offset: 0x005E5160
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ScorePlort _Prioritize_b__17_0(ScorePlort d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop.__c.NativeMethodInfoPtr__Prioritize_b__17_0_Internal_ScorePlort_ScorePlort_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScorePlort>(intPtr3) : null;
			}

			// Token: 0x060194A0 RID: 103584 RVA: 0x000D36C3 File Offset: 0x000D18C3
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008141 RID: 33089
			// (get) Token: 0x060194A1 RID: 103585 RVA: 0x005E6FB0 File Offset: 0x005E51B0
			// (set) Token: 0x060194A2 RID: 103586 RVA: 0x000D36CC File Offset: 0x000D18CC
			public unsafe static RanchDroneSinkProgramCaretakerShop.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCaretakerShop.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCaretakerShop.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCaretakerShop.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008142 RID: 33090
			// (get) Token: 0x060194A3 RID: 103587 RVA: 0x005E6FD8 File Offset: 0x005E51D8
			// (set) Token: 0x060194A4 RID: 103588 RVA: 0x000D36DE File Offset: 0x000D18DE
			public unsafe static Func<ScorePlort, ScorePlort> __9__17_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCaretakerShop.__c.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ScorePlort, ScorePlort>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCaretakerShop.__c.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401058D RID: 66957
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401058E RID: 66958
			private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

			// Token: 0x0401058F RID: 66959
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010590 RID: 66960
			private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__17_0_Internal_ScorePlort_ScorePlort_0;
		}

		// Token: 0x020017BA RID: 6074
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramCaretakerShop+<>c__DisplayClass5_0")]
		public sealed class __c__DisplayClass5_0 : Il2CppSystem.Object
		{
			// Token: 0x060194A5 RID: 103589 RVA: 0x005E7000 File Offset: 0x005E5200
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass5_0()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0>.NativeClassPtr);
				RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0.NativeFieldInfoPtr_sprinkleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0>.NativeClassPtr, "sprinkleType");
				RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0>.NativeClassPtr, 100694648);
				RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0>.NativeClassPtr, 100694649);
			}

			// Token: 0x060194A6 RID: 103590 RVA: 0x005E7068 File Offset: 0x005E5268
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass5_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060194A7 RID: 103591 RVA: 0x005E70A4 File Offset: 0x005E52A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322686, XrefRangeEnd = 322688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060194A8 RID: 103592 RVA: 0x000D36F0 File Offset: 0x000D18F0
			public __c__DisplayClass5_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008143 RID: 33091
			// (get) Token: 0x060194A9 RID: 103593 RVA: 0x005E70F4 File Offset: 0x005E52F4
			// (set) Token: 0x060194AA RID: 103594 RVA: 0x000D36F9 File Offset: 0x000D18F9
			public unsafe IdentifiableType sprinkleType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0.NativeFieldInfoPtr_sprinkleType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop.__c__DisplayClass5_0.NativeFieldInfoPtr_sprinkleType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010591 RID: 66961
			private static readonly IntPtr NativeFieldInfoPtr_sprinkleType;

			// Token: 0x04010592 RID: 66962
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010593 RID: 66963
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}

		// Token: 0x020017BB RID: 6075
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramCaretakerShop+<GetSinks>d__15")]
		public sealed class _GetSinks_d__15 : Il2CppSystem.Object
		{
			// Token: 0x060194AB RID: 103595 RVA: 0x005E7124 File Offset: 0x005E5324
			// Note: this type is marked as 'beforefieldinit'.
			static _GetSinks_d__15()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, "<GetSinks>d__15");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr);
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, "<>1__state");
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, "<>2__current");
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, "<>l__initialThreadId");
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, "<>4__this");
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, "id");
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___3__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, "<>3__id");
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, "<>7__wrap1");
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, 100694650);
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, 100694651);
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, 100694652);
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, 100694653);
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_ScorePlort__get_Current_Private_Virtual_Final_New_get_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, 100694654);
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, 100694655);
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, 100694656);
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_ScorePlort__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, 100694657);
				RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr, 100694658);
			}

			// Token: 0x060194AC RID: 103596 RVA: 0x005E7290 File Offset: 0x005E5490
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetSinks_d__15(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetSinks_d__15>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060194AD RID: 103597 RVA: 0x005E72D8 File Offset: 0x005E54D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322688, XrefRangeEnd = 322693, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060194AE RID: 103598 RVA: 0x005E730C File Offset: 0x005E550C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322693, XrefRangeEnd = 322717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060194AF RID: 103599 RVA: 0x005E7348 File Offset: 0x005E5548
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322717, XrefRangeEnd = 322720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700814B RID: 33099
			// (get) Token: 0x060194B0 RID: 103600 RVA: 0x005E737C File Offset: 0x005E557C
			public unsafe ScorePlort Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_ScorePlort__get_Current_Private_Virtual_Final_New_get_ScorePlort_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScorePlort>(intPtr3) : null;
				}
			}

			// Token: 0x060194B1 RID: 103601 RVA: 0x005E73BC File Offset: 0x005E55BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322720, XrefRangeEnd = 322725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700814C RID: 33100
			// (get) Token: 0x060194B2 RID: 103602 RVA: 0x005E73F0 File Offset: 0x005E55F0
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060194B3 RID: 103603 RVA: 0x005E7430 File Offset: 0x005E5630
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322725, XrefRangeEnd = 322734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<ScorePlort> System_Collections_Generic_IEnumerable_ScorePlort__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_ScorePlort__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ScorePlort_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<ScorePlort>>(intPtr3) : null;
			}

			// Token: 0x060194B4 RID: 103604 RVA: 0x005E7470 File Offset: 0x005E5670
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060194B5 RID: 103605 RVA: 0x000D3718 File Offset: 0x000D1918
			public _GetSinks_d__15(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008144 RID: 33092
			// (get) Token: 0x060194B6 RID: 103606 RVA: 0x005E74B0 File Offset: 0x005E56B0
			// (set) Token: 0x060194B7 RID: 103607 RVA: 0x000D3721 File Offset: 0x000D1921
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17008145 RID: 33093
			// (get) Token: 0x060194B8 RID: 103608 RVA: 0x005E74D8 File Offset: 0x005E56D8
			// (set) Token: 0x060194B9 RID: 103609 RVA: 0x000D373C File Offset: 0x000D193C
			public unsafe ScorePlort __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScorePlort>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008146 RID: 33094
			// (get) Token: 0x060194BA RID: 103610 RVA: 0x005E7508 File Offset: 0x005E5708
			// (set) Token: 0x060194BB RID: 103611 RVA: 0x000D375B File Offset: 0x000D195B
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x17008147 RID: 33095
			// (get) Token: 0x060194BC RID: 103612 RVA: 0x005E7530 File Offset: 0x005E5730
			// (set) Token: 0x060194BD RID: 103613 RVA: 0x000D3776 File Offset: 0x000D1976
			public unsafe RanchDroneSinkProgramCaretakerShop __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCaretakerShop>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008148 RID: 33096
			// (get) Token: 0x060194BE RID: 103614 RVA: 0x005E7560 File Offset: 0x005E5760
			// (set) Token: 0x060194BF RID: 103615 RVA: 0x000D3795 File Offset: 0x000D1995
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008149 RID: 33097
			// (get) Token: 0x060194C0 RID: 103616 RVA: 0x005E7590 File Offset: 0x005E5790
			// (set) Token: 0x060194C1 RID: 103617 RVA: 0x000D37B4 File Offset: 0x000D19B4
			public unsafe IdentifiableType __3__id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___3__id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___3__id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700814A RID: 33098
			// (get) Token: 0x060194C2 RID: 103618 RVA: 0x005E75C0 File Offset: 0x005E57C0
			// (set) Token: 0x060194C3 RID: 103619 RVA: 0x000D37D3 File Offset: 0x000D19D3
			public unsafe IEnumerator<ScorePlort> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<ScorePlort>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetSinks_d__15.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010594 RID: 66964
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04010595 RID: 66965
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04010596 RID: 66966
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x04010597 RID: 66967
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010598 RID: 66968
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04010599 RID: 66969
			private static readonly IntPtr NativeFieldInfoPtr___3__id;

			// Token: 0x0401059A RID: 66970
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0401059B RID: 66971
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0401059C RID: 66972
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0401059D RID: 66973
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0401059E RID: 66974
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0401059F RID: 66975
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_ScorePlort__get_Current_Private_Virtual_Final_New_get_ScorePlort_0;

			// Token: 0x040105A0 RID: 66976
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040105A1 RID: 66977
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040105A2 RID: 66978
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_ScorePlort__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ScorePlort_0;

			// Token: 0x040105A3 RID: 66979
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x020017BC RID: 6076
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramCaretakerShop+<GetTargetOrientations>d__19")]
		public sealed class _GetTargetOrientations_d__19 : Il2CppSystem.Object
		{
			// Token: 0x060194C4 RID: 103620 RVA: 0x005E75F0 File Offset: 0x005E57F0
			// Note: this type is marked as 'beforefieldinit'.
			static _GetTargetOrientations_d__19()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop>.NativeClassPtr, "<GetTargetOrientations>d__19");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr);
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, "<>1__state");
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, "<>2__current");
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, "<>l__initialThreadId");
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, "<>4__this");
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr_sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, "sink");
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___3__sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, "<>3__sink");
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, 100694659);
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, 100694660);
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, 100694661);
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, 100694662);
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, 100694663);
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, 100694664);
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, 100694665);
				RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr, 100694666);
			}

			// Token: 0x060194C5 RID: 103621 RVA: 0x005E7734 File Offset: 0x005E5934
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetTargetOrientations_d__19(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060194C6 RID: 103622 RVA: 0x005E777C File Offset: 0x005E597C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060194C7 RID: 103623 RVA: 0x005E77B0 File Offset: 0x005E59B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322734, XrefRangeEnd = 322739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17008153 RID: 33107
			// (get) Token: 0x060194C8 RID: 103624 RVA: 0x005E77EC File Offset: 0x005E59EC
			public unsafe Orientation Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr3) : null;
				}
			}

			// Token: 0x060194C9 RID: 103625 RVA: 0x005E782C File Offset: 0x005E5A2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322739, XrefRangeEnd = 322744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17008154 RID: 33108
			// (get) Token: 0x060194CA RID: 103626 RVA: 0x005E7860 File Offset: 0x005E5A60
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060194CB RID: 103627 RVA: 0x005E78A0 File Offset: 0x005E5AA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322744, XrefRangeEnd = 322753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Orientation> System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Orientation>>(intPtr3) : null;
			}

			// Token: 0x060194CC RID: 103628 RVA: 0x005E78E0 File Offset: 0x005E5AE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060194CD RID: 103629 RVA: 0x000D37F2 File Offset: 0x000D19F2
			public _GetTargetOrientations_d__19(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700814D RID: 33101
			// (get) Token: 0x060194CE RID: 103630 RVA: 0x005E7920 File Offset: 0x005E5B20
			// (set) Token: 0x060194CF RID: 103631 RVA: 0x000D37FB File Offset: 0x000D19FB
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x1700814E RID: 33102
			// (get) Token: 0x060194D0 RID: 103632 RVA: 0x005E7948 File Offset: 0x005E5B48
			// (set) Token: 0x060194D1 RID: 103633 RVA: 0x000D3816 File Offset: 0x000D1A16
			public unsafe Orientation __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700814F RID: 33103
			// (get) Token: 0x060194D2 RID: 103634 RVA: 0x005E7978 File Offset: 0x005E5B78
			// (set) Token: 0x060194D3 RID: 103635 RVA: 0x000D3835 File Offset: 0x000D1A35
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x17008150 RID: 33104
			// (get) Token: 0x060194D4 RID: 103636 RVA: 0x005E79A0 File Offset: 0x005E5BA0
			// (set) Token: 0x060194D5 RID: 103637 RVA: 0x000D3850 File Offset: 0x000D1A50
			public unsafe RanchDroneSinkProgramCaretakerShop __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCaretakerShop>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008151 RID: 33105
			// (get) Token: 0x060194D6 RID: 103638 RVA: 0x005E79D0 File Offset: 0x005E5BD0
			// (set) Token: 0x060194D7 RID: 103639 RVA: 0x000D386F File Offset: 0x000D1A6F
			public unsafe ScorePlort sink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr_sink);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScorePlort>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr_sink), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008152 RID: 33106
			// (get) Token: 0x060194D8 RID: 103640 RVA: 0x005E7A00 File Offset: 0x005E5C00
			// (set) Token: 0x060194D9 RID: 103641 RVA: 0x000D388E File Offset: 0x000D1A8E
			public unsafe ScorePlort __3__sink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___3__sink);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScorePlort>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCaretakerShop._GetTargetOrientations_d__19.NativeFieldInfoPtr___3__sink), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105A4 RID: 66980
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x040105A5 RID: 66981
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x040105A6 RID: 66982
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x040105A7 RID: 66983
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x040105A8 RID: 66984
			private static readonly IntPtr NativeFieldInfoPtr_sink;

			// Token: 0x040105A9 RID: 66985
			private static readonly IntPtr NativeFieldInfoPtr___3__sink;

			// Token: 0x040105AA RID: 66986
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040105AB RID: 66987
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040105AC RID: 66988
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040105AD RID: 66989
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0;

			// Token: 0x040105AE RID: 66990
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040105AF RID: 66991
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040105B0 RID: 66992
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0;

			// Token: 0x040105B1 RID: 66993
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
