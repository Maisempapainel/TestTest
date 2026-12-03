using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C31 RID: 3121
	public class RanchDroneSinkProgramRefinery : RanchDroneSinkProgramBase<SiloCatcher>
	{
		// Token: 0x06010104 RID: 65796 RVA: 0x0041B950 File Offset: 0x00419B50
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSinkProgramRefinery()
		{
			Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSinkProgramRefinery");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr);
			RanchDroneSinkProgramRefinery.NativeFieldInfoPtr__gadgetDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, "_gadgetDir");
			RanchDroneSinkProgramRefinery.NativeFieldInfoPtr__orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, "_orientation");
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_GadgetDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694801);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694802);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694803);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694804);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694805);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694806);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694807);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694808);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694809);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694810);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_SiloCatcher_IdentifiableType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694811);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_SiloCatcher_IEnumerable_1_SiloCatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694812);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_SiloCatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694813);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_SiloCatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694814);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694815);
			RanchDroneSinkProgramRefinery.NativeMethodInfoPtr__Prioritize_b__14_1_Private_Single_SiloCatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, 100694816);
		}

		// Token: 0x06010105 RID: 65797 RVA: 0x0041BAE8 File Offset: 0x00419CE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323781, XrefRangeEnd = 323802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSinkProgramRefinery(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, GadgetDirector gadgetDir) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gadgetDir);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_GadgetDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010106 RID: 65798 RVA: 0x0041BB80 File Offset: 0x00419D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323802, XrefRangeEnd = 323810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010107 RID: 65799 RVA: 0x0041BBBC File Offset: 0x00419DBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010108 RID: 65800 RVA: 0x0041BBF8 File Offset: 0x00419DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010109 RID: 65801 RVA: 0x0041BC34 File Offset: 0x00419E34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601010A RID: 65802 RVA: 0x0041BC70 File Offset: 0x00419E70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323810, XrefRangeEnd = 323814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601010B RID: 65803 RVA: 0x0041BCB8 File Offset: 0x00419EB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323814, XrefRangeEnd = 323828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OnAction_Deposit(bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601010C RID: 65804 RVA: 0x0041BD0C File Offset: 0x00419F0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323828, XrefRangeEnd = 323832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601010D RID: 65805 RVA: 0x0041BD64 File Offset: 0x00419F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323832, XrefRangeEnd = 323835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601010E RID: 65806 RVA: 0x0041BDBC File Offset: 0x00419FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323835, XrefRangeEnd = 323848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IRanchDroneSinkProgram.FastForwardResponse FastForward(IdentifiableType id, bool overflow, double endTime, int maxFastForward)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxFastForward;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneSinkProgram.FastForwardResponse>(intPtr3) : null;
		}

		// Token: 0x0601010F RID: 65807 RVA: 0x0041BE44 File Offset: 0x0041A044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323848, XrefRangeEnd = 323855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<SiloCatcher> GetSinks(IdentifiableType id, bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_SiloCatcher_IdentifiableType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<SiloCatcher>>(intPtr3) : null;
		}

		// Token: 0x06010110 RID: 65808 RVA: 0x0041BEB0 File Offset: 0x0041A0B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323855, XrefRangeEnd = 323889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<SiloCatcher> Prioritize(IEnumerable<SiloCatcher> sinks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sinks);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_SiloCatcher_IEnumerable_1_SiloCatcher_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<SiloCatcher>>(intPtr3) : null;
		}

		// Token: 0x06010111 RID: 65809 RVA: 0x0041BF0C File Offset: 0x0041A10C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetTargetGameObject(SiloCatcher sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_SiloCatcher_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06010112 RID: 65810 RVA: 0x0041BF68 File Offset: 0x0041A168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323889, XrefRangeEnd = 323896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Orientation> GetTargetOrientations(SiloCatcher sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_SiloCatcher_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x06010113 RID: 65811 RVA: 0x0041BFC4 File Offset: 0x0041A1C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323896, XrefRangeEnd = 323898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPathGenerationFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramRefinery.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010114 RID: 65812 RVA: 0x0041C000 File Offset: 0x0041A200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float _Prioritize_b__14_1(SiloCatcher m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery.NativeMethodInfoPtr__Prioritize_b__14_1_Private_Single_SiloCatcher_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010115 RID: 65813 RVA: 0x0008A400 File Offset: 0x00088600
		public RanchDroneSinkProgramRefinery(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005343 RID: 21315
		// (get) Token: 0x06010116 RID: 65814 RVA: 0x0041C050 File Offset: 0x0041A250
		// (set) Token: 0x06010117 RID: 65815 RVA: 0x0008A409 File Offset: 0x00088609
		public unsafe GadgetDirector _gadgetDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery.NativeFieldInfoPtr__gadgetDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery.NativeFieldInfoPtr__gadgetDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005344 RID: 21316
		// (get) Token: 0x06010118 RID: 65816 RVA: 0x0041C080 File Offset: 0x0041A280
		// (set) Token: 0x06010119 RID: 65817 RVA: 0x0008A428 File Offset: 0x00088628
		public unsafe CatcherOrientation _orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery.NativeFieldInfoPtr__orientation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CatcherOrientation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery.NativeFieldInfoPtr__orientation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A6D0 RID: 42704
		private static readonly IntPtr NativeFieldInfoPtr__gadgetDir;

		// Token: 0x0400A6D1 RID: 42705
		private static readonly IntPtr NativeFieldInfoPtr__orientation;

		// Token: 0x0400A6D2 RID: 42706
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_GadgetDirector_0;

		// Token: 0x0400A6D3 RID: 42707
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0;

		// Token: 0x0400A6D4 RID: 42708
		private static readonly IntPtr NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0;

		// Token: 0x0400A6D5 RID: 42709
		private static readonly IntPtr NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0;

		// Token: 0x0400A6D6 RID: 42710
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0;

		// Token: 0x0400A6D7 RID: 42711
		private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0;

		// Token: 0x0400A6D8 RID: 42712
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0;

		// Token: 0x0400A6D9 RID: 42713
		private static readonly IntPtr NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0;

		// Token: 0x0400A6DA RID: 42714
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0;

		// Token: 0x0400A6DB RID: 42715
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0;

		// Token: 0x0400A6DC RID: 42716
		private static readonly IntPtr NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_SiloCatcher_IdentifiableType_Boolean_0;

		// Token: 0x0400A6DD RID: 42717
		private static readonly IntPtr NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_SiloCatcher_IEnumerable_1_SiloCatcher_0;

		// Token: 0x0400A6DE RID: 42718
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_SiloCatcher_0;

		// Token: 0x0400A6DF RID: 42719
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_SiloCatcher_0;

		// Token: 0x0400A6E0 RID: 42720
		private static readonly IntPtr NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0;

		// Token: 0x0400A6E1 RID: 42721
		private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__14_1_Private_Single_SiloCatcher_0;

		// Token: 0x020017CF RID: 6095
		public class Comparer : SRComparer<SiloCatcher>
		{
			// Token: 0x060195A7 RID: 103847 RVA: 0x000D3F0C File Offset: 0x000D210C
			// Note: this type is marked as 'beforefieldinit'.
			static Comparer()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.Comparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, "Comparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.Comparer>.NativeClassPtr);
				RanchDroneSinkProgramRefinery.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.Comparer>.NativeClassPtr, 100694817);
			}

			// Token: 0x060195A8 RID: 103848 RVA: 0x005E9FE8 File Offset: 0x005E81E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323713, XrefRangeEnd = 323716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Comparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.Comparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060195A9 RID: 103849 RVA: 0x000D3F40 File Offset: 0x000D2140
			public Comparer(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010626 RID: 67110
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020017D0 RID: 6096
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramRefinery+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060195AA RID: 103850 RVA: 0x005EA024 File Offset: 0x005E8224
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c>.NativeClassPtr);
				RanchDroneSinkProgramRefinery.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c>.NativeClassPtr, "<>9");
				RanchDroneSinkProgramRefinery.__c.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c>.NativeClassPtr, "<>9__14_0");
				RanchDroneSinkProgramRefinery.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c>.NativeClassPtr, 100694819);
				RanchDroneSinkProgramRefinery.__c.NativeMethodInfoPtr__Prioritize_b__14_0_Internal_SiloCatcher_SiloCatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c>.NativeClassPtr, 100694820);
			}

			// Token: 0x060195AB RID: 103851 RVA: 0x005EA0A0 File Offset: 0x005E82A0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060195AC RID: 103852 RVA: 0x005EA0DC File Offset: 0x005E82DC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SiloCatcher _Prioritize_b__14_0(SiloCatcher d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery.__c.NativeMethodInfoPtr__Prioritize_b__14_0_Internal_SiloCatcher_SiloCatcher_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SiloCatcher>(intPtr3) : null;
			}

			// Token: 0x060195AD RID: 103853 RVA: 0x000D3F49 File Offset: 0x000D2149
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008190 RID: 33168
			// (get) Token: 0x060195AE RID: 103854 RVA: 0x005EA12C File Offset: 0x005E832C
			// (set) Token: 0x060195AF RID: 103855 RVA: 0x000D3F52 File Offset: 0x000D2152
			public unsafe static RanchDroneSinkProgramRefinery.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramRefinery.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramRefinery.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramRefinery.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008191 RID: 33169
			// (get) Token: 0x060195B0 RID: 103856 RVA: 0x005EA154 File Offset: 0x005E8354
			// (set) Token: 0x060195B1 RID: 103857 RVA: 0x000D3F64 File Offset: 0x000D2164
			public unsafe static Func<SiloCatcher, SiloCatcher> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramRefinery.__c.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SiloCatcher, SiloCatcher>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramRefinery.__c.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010627 RID: 67111
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010628 RID: 67112
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x04010629 RID: 67113
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401062A RID: 67114
			private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__14_0_Internal_SiloCatcher_SiloCatcher_0;
		}

		// Token: 0x020017D1 RID: 6097
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramRefinery+<>c__DisplayClass2_0")]
		public sealed class __c__DisplayClass2_0 : Il2CppSystem.Object
		{
			// Token: 0x060195B2 RID: 103858 RVA: 0x005EA17C File Offset: 0x005E837C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass2_0()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c__DisplayClass2_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, "<>c__DisplayClass2_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c__DisplayClass2_0>.NativeClassPtr);
				RanchDroneSinkProgramRefinery.__c__DisplayClass2_0.NativeFieldInfoPtr_gadgetDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c__DisplayClass2_0>.NativeClassPtr, "gadgetDir");
				RanchDroneSinkProgramRefinery.__c__DisplayClass2_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c__DisplayClass2_0>.NativeClassPtr, 100694821);
				RanchDroneSinkProgramRefinery.__c__DisplayClass2_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c__DisplayClass2_0>.NativeClassPtr, 100694822);
			}

			// Token: 0x060195B3 RID: 103859 RVA: 0x005EA1E4 File Offset: 0x005E83E4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass2_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery.__c__DisplayClass2_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery.__c__DisplayClass2_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060195B4 RID: 103860 RVA: 0x005EA220 File Offset: 0x005E8420
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323716, XrefRangeEnd = 323718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery.__c__DisplayClass2_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060195B5 RID: 103861 RVA: 0x000D3F76 File Offset: 0x000D2176
			public __c__DisplayClass2_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008192 RID: 33170
			// (get) Token: 0x060195B6 RID: 103862 RVA: 0x005EA270 File Offset: 0x005E8470
			// (set) Token: 0x060195B7 RID: 103863 RVA: 0x000D3F7F File Offset: 0x000D217F
			public unsafe GadgetDirector gadgetDir
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery.__c__DisplayClass2_0.NativeFieldInfoPtr_gadgetDir);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery.__c__DisplayClass2_0.NativeFieldInfoPtr_gadgetDir), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401062B RID: 67115
			private static readonly IntPtr NativeFieldInfoPtr_gadgetDir;

			// Token: 0x0401062C RID: 67116
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401062D RID: 67117
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}

		// Token: 0x020017D2 RID: 6098
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramRefinery+<GetSinks>d__12")]
		public sealed class _GetSinks_d__12 : Il2CppSystem.Object
		{
			// Token: 0x060195B8 RID: 103864 RVA: 0x005EA2A0 File Offset: 0x005E84A0
			// Note: this type is marked as 'beforefieldinit'.
			static _GetSinks_d__12()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, "<GetSinks>d__12");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr);
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, "<>1__state");
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, "<>2__current");
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, "<>l__initialThreadId");
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr_overflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, "overflow");
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___3__overflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, "<>3__overflow");
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, "<>4__this");
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, "id");
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___3__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, "<>3__id");
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, "<>7__wrap1");
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, 100694823);
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, 100694824);
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, 100694825);
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, 100694826);
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_SiloCatcher__get_Current_Private_Virtual_Final_New_get_SiloCatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, 100694827);
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, 100694828);
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, 100694829);
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_SiloCatcher__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_SiloCatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, 100694830);
				RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr, 100694831);
			}

			// Token: 0x060195B9 RID: 103865 RVA: 0x005EA434 File Offset: 0x005E8634
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetSinks_d__12(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetSinks_d__12>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060195BA RID: 103866 RVA: 0x005EA47C File Offset: 0x005E867C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323718, XrefRangeEnd = 323723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060195BB RID: 103867 RVA: 0x005EA4B0 File Offset: 0x005E86B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323723, XrefRangeEnd = 323745, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060195BC RID: 103868 RVA: 0x005EA4EC File Offset: 0x005E86EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323745, XrefRangeEnd = 323748, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700819C RID: 33180
			// (get) Token: 0x060195BD RID: 103869 RVA: 0x005EA520 File Offset: 0x005E8720
			public unsafe SiloCatcher Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_SiloCatcher__get_Current_Private_Virtual_Final_New_get_SiloCatcher_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<SiloCatcher>(intPtr3) : null;
				}
			}

			// Token: 0x060195BE RID: 103870 RVA: 0x005EA560 File Offset: 0x005E8760
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323748, XrefRangeEnd = 323753, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700819D RID: 33181
			// (get) Token: 0x060195BF RID: 103871 RVA: 0x005EA594 File Offset: 0x005E8794
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060195C0 RID: 103872 RVA: 0x005EA5D4 File Offset: 0x005E87D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323753, XrefRangeEnd = 323762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<SiloCatcher> System_Collections_Generic_IEnumerable_SiloCatcher__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_SiloCatcher__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_SiloCatcher_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<SiloCatcher>>(intPtr3) : null;
			}

			// Token: 0x060195C1 RID: 103873 RVA: 0x005EA614 File Offset: 0x005E8814
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060195C2 RID: 103874 RVA: 0x000D3F9E File Offset: 0x000D219E
			public _GetSinks_d__12(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008193 RID: 33171
			// (get) Token: 0x060195C3 RID: 103875 RVA: 0x005EA654 File Offset: 0x005E8854
			// (set) Token: 0x060195C4 RID: 103876 RVA: 0x000D3FA7 File Offset: 0x000D21A7
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17008194 RID: 33172
			// (get) Token: 0x060195C5 RID: 103877 RVA: 0x005EA67C File Offset: 0x005E887C
			// (set) Token: 0x060195C6 RID: 103878 RVA: 0x000D3FC2 File Offset: 0x000D21C2
			public unsafe SiloCatcher __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SiloCatcher>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008195 RID: 33173
			// (get) Token: 0x060195C7 RID: 103879 RVA: 0x005EA6AC File Offset: 0x005E88AC
			// (set) Token: 0x060195C8 RID: 103880 RVA: 0x000D3FE1 File Offset: 0x000D21E1
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x17008196 RID: 33174
			// (get) Token: 0x060195C9 RID: 103881 RVA: 0x005EA6D4 File Offset: 0x005E88D4
			// (set) Token: 0x060195CA RID: 103882 RVA: 0x000D3FFC File Offset: 0x000D21FC
			public unsafe bool overflow
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr_overflow);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr_overflow)) = value;
				}
			}

			// Token: 0x17008197 RID: 33175
			// (get) Token: 0x060195CB RID: 103883 RVA: 0x005EA6FC File Offset: 0x005E88FC
			// (set) Token: 0x060195CC RID: 103884 RVA: 0x000D4017 File Offset: 0x000D2217
			public unsafe bool __3__overflow
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___3__overflow);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___3__overflow)) = value;
				}
			}

			// Token: 0x17008198 RID: 33176
			// (get) Token: 0x060195CD RID: 103885 RVA: 0x005EA724 File Offset: 0x005E8924
			// (set) Token: 0x060195CE RID: 103886 RVA: 0x000D4032 File Offset: 0x000D2232
			public unsafe RanchDroneSinkProgramRefinery __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramRefinery>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008199 RID: 33177
			// (get) Token: 0x060195CF RID: 103887 RVA: 0x005EA754 File Offset: 0x005E8954
			// (set) Token: 0x060195D0 RID: 103888 RVA: 0x000D4051 File Offset: 0x000D2251
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700819A RID: 33178
			// (get) Token: 0x060195D1 RID: 103889 RVA: 0x005EA784 File Offset: 0x005E8984
			// (set) Token: 0x060195D2 RID: 103890 RVA: 0x000D4070 File Offset: 0x000D2270
			public unsafe IdentifiableType __3__id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___3__id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___3__id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700819B RID: 33179
			// (get) Token: 0x060195D3 RID: 103891 RVA: 0x005EA7B4 File Offset: 0x005E89B4
			// (set) Token: 0x060195D4 RID: 103892 RVA: 0x000D408F File Offset: 0x000D228F
			public unsafe IEnumerator<SiloCatcher> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<SiloCatcher>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetSinks_d__12.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401062E RID: 67118
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0401062F RID: 67119
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04010630 RID: 67120
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x04010631 RID: 67121
			private static readonly IntPtr NativeFieldInfoPtr_overflow;

			// Token: 0x04010632 RID: 67122
			private static readonly IntPtr NativeFieldInfoPtr___3__overflow;

			// Token: 0x04010633 RID: 67123
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010634 RID: 67124
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04010635 RID: 67125
			private static readonly IntPtr NativeFieldInfoPtr___3__id;

			// Token: 0x04010636 RID: 67126
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x04010637 RID: 67127
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04010638 RID: 67128
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010639 RID: 67129
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0401063A RID: 67130
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0401063B RID: 67131
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_SiloCatcher__get_Current_Private_Virtual_Final_New_get_SiloCatcher_0;

			// Token: 0x0401063C RID: 67132
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0401063D RID: 67133
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0401063E RID: 67134
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_SiloCatcher__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_SiloCatcher_0;

			// Token: 0x0401063F RID: 67135
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x020017D3 RID: 6099
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramRefinery+<GetTargetOrientations>d__16")]
		public sealed class _GetTargetOrientations_d__16 : Il2CppSystem.Object
		{
			// Token: 0x060195D5 RID: 103893 RVA: 0x005EA7E4 File Offset: 0x005E89E4
			// Note: this type is marked as 'beforefieldinit'.
			static _GetTargetOrientations_d__16()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery>.NativeClassPtr, "<GetTargetOrientations>d__16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr);
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, "<>1__state");
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, "<>2__current");
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, "<>l__initialThreadId");
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, "<>4__this");
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr_sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, "sink");
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___3__sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, "<>3__sink");
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, 100694832);
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, 100694833);
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, 100694834);
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, 100694835);
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, 100694836);
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, 100694837);
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, 100694838);
				RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr, 100694839);
			}

			// Token: 0x060195D6 RID: 103894 RVA: 0x005EA928 File Offset: 0x005E8B28
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetTargetOrientations_d__16(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060195D7 RID: 103895 RVA: 0x005EA970 File Offset: 0x005E8B70
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060195D8 RID: 103896 RVA: 0x005EA9A4 File Offset: 0x005E8BA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323762, XrefRangeEnd = 323767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170081A4 RID: 33188
			// (get) Token: 0x060195D9 RID: 103897 RVA: 0x005EA9E0 File Offset: 0x005E8BE0
			public unsafe Orientation Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr3) : null;
				}
			}

			// Token: 0x060195DA RID: 103898 RVA: 0x005EAA20 File Offset: 0x005E8C20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323767, XrefRangeEnd = 323772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170081A5 RID: 33189
			// (get) Token: 0x060195DB RID: 103899 RVA: 0x005EAA54 File Offset: 0x005E8C54
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060195DC RID: 103900 RVA: 0x005EAA94 File Offset: 0x005E8C94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323772, XrefRangeEnd = 323781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Orientation> System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Orientation>>(intPtr3) : null;
			}

			// Token: 0x060195DD RID: 103901 RVA: 0x005EAAD4 File Offset: 0x005E8CD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060195DE RID: 103902 RVA: 0x000D40AE File Offset: 0x000D22AE
			public _GetTargetOrientations_d__16(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700819E RID: 33182
			// (get) Token: 0x060195DF RID: 103903 RVA: 0x005EAB14 File Offset: 0x005E8D14
			// (set) Token: 0x060195E0 RID: 103904 RVA: 0x000D40B7 File Offset: 0x000D22B7
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x1700819F RID: 33183
			// (get) Token: 0x060195E1 RID: 103905 RVA: 0x005EAB3C File Offset: 0x005E8D3C
			// (set) Token: 0x060195E2 RID: 103906 RVA: 0x000D40D2 File Offset: 0x000D22D2
			public unsafe Orientation __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081A0 RID: 33184
			// (get) Token: 0x060195E3 RID: 103907 RVA: 0x005EAB6C File Offset: 0x005E8D6C
			// (set) Token: 0x060195E4 RID: 103908 RVA: 0x000D40F1 File Offset: 0x000D22F1
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x170081A1 RID: 33185
			// (get) Token: 0x060195E5 RID: 103909 RVA: 0x005EAB94 File Offset: 0x005E8D94
			// (set) Token: 0x060195E6 RID: 103910 RVA: 0x000D410C File Offset: 0x000D230C
			public unsafe RanchDroneSinkProgramRefinery __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramRefinery>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081A2 RID: 33186
			// (get) Token: 0x060195E7 RID: 103911 RVA: 0x005EABC4 File Offset: 0x005E8DC4
			// (set) Token: 0x060195E8 RID: 103912 RVA: 0x000D412B File Offset: 0x000D232B
			public unsafe SiloCatcher sink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr_sink);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SiloCatcher>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr_sink), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081A3 RID: 33187
			// (get) Token: 0x060195E9 RID: 103913 RVA: 0x005EABF4 File Offset: 0x005E8DF4
			// (set) Token: 0x060195EA RID: 103914 RVA: 0x000D414A File Offset: 0x000D234A
			public unsafe SiloCatcher __3__sink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___3__sink);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SiloCatcher>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramRefinery._GetTargetOrientations_d__16.NativeFieldInfoPtr___3__sink), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010640 RID: 67136
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04010641 RID: 67137
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04010642 RID: 67138
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x04010643 RID: 67139
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010644 RID: 67140
			private static readonly IntPtr NativeFieldInfoPtr_sink;

			// Token: 0x04010645 RID: 67141
			private static readonly IntPtr NativeFieldInfoPtr___3__sink;

			// Token: 0x04010646 RID: 67142
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04010647 RID: 67143
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010648 RID: 67144
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04010649 RID: 67145
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0;

			// Token: 0x0401064A RID: 67146
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0401064B RID: 67147
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0401064C RID: 67148
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0;

			// Token: 0x0401064D RID: 67149
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
