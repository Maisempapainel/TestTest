using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C2F RID: 3119
	public class RanchDroneSinkProgramIncinerator : RanchDroneSinkProgramBase<Incinerate>
	{
		// Token: 0x060100D4 RID: 65748 RVA: 0x0041AA18 File Offset: 0x00418C18
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSinkProgramIncinerator()
		{
			Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSinkProgramIncinerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr);
			RanchDroneSinkProgramIncinerator.NativeFieldInfoPtr__dropCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, "_dropCount");
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694737);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694738);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694739);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_Incinerate_IdentifiableType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694740);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_Incinerate_IEnumerable_1_Incinerate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694741);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_Incinerate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694742);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Incinerate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694743);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694744);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694745);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694746);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694747);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694748);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694749);
			RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr__Prioritize_b__6_2_Private_Single_Incinerate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, 100694750);
		}

		// Token: 0x060100D5 RID: 65749 RVA: 0x0041AB74 File Offset: 0x00418D74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323314, XrefRangeEnd = 323334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSinkProgramIncinerator(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, IdentifiableTypeGroup foodTypeGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(foodTypeGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100D6 RID: 65750 RVA: 0x0041AC0C File Offset: 0x00418E0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323334, XrefRangeEnd = 323352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100D7 RID: 65751 RVA: 0x0041AC64 File Offset: 0x00418E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323352, XrefRangeEnd = 323370, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100D8 RID: 65752 RVA: 0x0041ACBC File Offset: 0x00418EBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323370, XrefRangeEnd = 323406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Incinerate> GetSinks(IdentifiableType id, bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_Incinerate_IdentifiableType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Incinerate>>(intPtr3) : null;
		}

		// Token: 0x060100D9 RID: 65753 RVA: 0x0041AD28 File Offset: 0x00418F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323406, XrefRangeEnd = 323457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Incinerate> Prioritize(IEnumerable<Incinerate> destinations)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destinations);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_Incinerate_IEnumerable_1_Incinerate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Incinerate>>(intPtr3) : null;
		}

		// Token: 0x060100DA RID: 65754 RVA: 0x0041AD84 File Offset: 0x00418F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetTargetGameObject(Incinerate sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_Incinerate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060100DB RID: 65755 RVA: 0x0041ADE0 File Offset: 0x00418FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323457, XrefRangeEnd = 323459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Orientation> GetTargetOrientations(Incinerate sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Incinerate_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x060100DC RID: 65756 RVA: 0x0041AE3C File Offset: 0x0041903C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323459, XrefRangeEnd = 323462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100DD RID: 65757 RVA: 0x0041AE78 File Offset: 0x00419078
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323462, XrefRangeEnd = 323467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100DE RID: 65758 RVA: 0x0041AEB4 File Offset: 0x004190B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100DF RID: 65759 RVA: 0x0041AEF0 File Offset: 0x004190F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100E0 RID: 65760 RVA: 0x0041AF2C File Offset: 0x0041912C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323467, XrefRangeEnd = 323483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OnAction_Deposit(bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100E1 RID: 65761 RVA: 0x0041AF80 File Offset: 0x00419180
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323483, XrefRangeEnd = 323493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IRanchDroneSinkProgram.FastForwardResponse FastForward(IdentifiableType id, bool overflow, double endTime, int maxFastForward)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxFastForward;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneSinkProgram.FastForwardResponse>(intPtr3) : null;
		}

		// Token: 0x060100E2 RID: 65762 RVA: 0x0041B008 File Offset: 0x00419208
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323493, XrefRangeEnd = 323497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float _Prioritize_b__6_2(Incinerate i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.NativeMethodInfoPtr__Prioritize_b__6_2_Private_Single_Incinerate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100E3 RID: 65763 RVA: 0x0008A319 File Offset: 0x00088519
		public RanchDroneSinkProgramIncinerator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700533C RID: 21308
		// (get) Token: 0x060100E4 RID: 65764 RVA: 0x0041B058 File Offset: 0x00419258
		// (set) Token: 0x060100E5 RID: 65765 RVA: 0x0008A322 File Offset: 0x00088522
		public unsafe int _dropCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramIncinerator.NativeFieldInfoPtr__dropCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramIncinerator.NativeFieldInfoPtr__dropCount)) = value;
			}
		}

		// Token: 0x0400A6AB RID: 42667
		private static readonly IntPtr NativeFieldInfoPtr__dropCount;

		// Token: 0x0400A6AC RID: 42668
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_IdentifiableTypeGroup_0;

		// Token: 0x0400A6AD RID: 42669
		private static readonly IntPtr NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0;

		// Token: 0x0400A6AE RID: 42670
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0;

		// Token: 0x0400A6AF RID: 42671
		private static readonly IntPtr NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_Incinerate_IdentifiableType_Boolean_0;

		// Token: 0x0400A6B0 RID: 42672
		private static readonly IntPtr NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_Incinerate_IEnumerable_1_Incinerate_0;

		// Token: 0x0400A6B1 RID: 42673
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_Incinerate_0;

		// Token: 0x0400A6B2 RID: 42674
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Incinerate_0;

		// Token: 0x0400A6B3 RID: 42675
		private static readonly IntPtr NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0;

		// Token: 0x0400A6B4 RID: 42676
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0;

		// Token: 0x0400A6B5 RID: 42677
		private static readonly IntPtr NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0;

		// Token: 0x0400A6B6 RID: 42678
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0;

		// Token: 0x0400A6B7 RID: 42679
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0;

		// Token: 0x0400A6B8 RID: 42680
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0;

		// Token: 0x0400A6B9 RID: 42681
		private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__6_2_Private_Single_Incinerate_0;

		// Token: 0x020017C7 RID: 6087
		public class Comparer : SRComparer<Incinerate>
		{
			// Token: 0x06019545 RID: 103749 RVA: 0x000D3BDA File Offset: 0x000D1DDA
			// Note: this type is marked as 'beforefieldinit'.
			static Comparer()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.Comparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, "Comparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.Comparer>.NativeClassPtr);
				RanchDroneSinkProgramIncinerator.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.Comparer>.NativeClassPtr, 100694751);
			}

			// Token: 0x06019546 RID: 103750 RVA: 0x005E8DFC File Offset: 0x005E6FFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323307, XrefRangeEnd = 323310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Comparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.Comparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019547 RID: 103751 RVA: 0x000D3C0E File Offset: 0x000D1E0E
			public Comparer(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040105ED RID: 67053
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020017C8 RID: 6088
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramIncinerator+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019548 RID: 103752 RVA: 0x005E8E38 File Offset: 0x005E7038
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr);
				RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, "<>9");
				RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, "<>9__2_0");
				RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, "<>9__3_0");
				RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, "<>9__4_0");
				RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__4_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, "<>9__4_1");
				RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, "<>9__6_0");
				RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, "<>9__6_1");
				RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, 100694753);
				RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__GetAvailableSpace_b__2_0_Internal_Int32_Int32_Incinerate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, 100694754);
				RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__HasAvailableSpace_b__3_0_Internal_Boolean_Incinerate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, 100694755);
				RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__GetSinks_b__4_0_Internal_IEnumerable_1_Incinerate_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, 100694756);
				RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__GetSinks_b__4_1_Internal_Boolean_Incinerate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, 100694757);
				RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__Prioritize_b__6_0_Internal_Incinerate_Incinerate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, 100694758);
				RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__Prioritize_b__6_1_Internal_Int32_Incinerate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr, 100694759);
			}

			// Token: 0x06019549 RID: 103753 RVA: 0x005E8F7C File Offset: 0x005E717C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601954A RID: 103754 RVA: 0x005E8FB8 File Offset: 0x005E71B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323310, XrefRangeEnd = 323311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _GetAvailableSpace_b__2_0(int agg, Incinerate i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref agg;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__GetAvailableSpace_b__2_0_Internal_Int32_Int32_Incinerate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601954B RID: 103755 RVA: 0x005E9014 File Offset: 0x005E7214
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323311, XrefRangeEnd = 323312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _HasAvailableSpace_b__3_0(Incinerate i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__HasAvailableSpace_b__3_0_Internal_Boolean_Incinerate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601954C RID: 103756 RVA: 0x005E9064 File Offset: 0x005E7264
			[CallerCount(0)]
			public unsafe IEnumerable<Incinerate> _GetSinks_b__4_0(RanchMetadata.LandPlotMetadata i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__GetSinks_b__4_0_Internal_IEnumerable_1_Incinerate_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Incinerate>>(intPtr3) : null;
			}

			// Token: 0x0601954D RID: 103757 RVA: 0x005E90B4 File Offset: 0x005E72B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSinks_b__4_1(Incinerate i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__GetSinks_b__4_1_Internal_Boolean_Incinerate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601954E RID: 103758 RVA: 0x005E9104 File Offset: 0x005E7304
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Incinerate _Prioritize_b__6_0(Incinerate d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__Prioritize_b__6_0_Internal_Incinerate_Incinerate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Incinerate>(intPtr3) : null;
			}

			// Token: 0x0601954F RID: 103759 RVA: 0x005E9154 File Offset: 0x005E7354
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323312, XrefRangeEnd = 323314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Prioritize_b__6_1(Incinerate i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.__c.NativeMethodInfoPtr__Prioritize_b__6_1_Internal_Int32_Incinerate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019550 RID: 103760 RVA: 0x000D3C17 File Offset: 0x000D1E17
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008173 RID: 33139
			// (get) Token: 0x06019551 RID: 103761 RVA: 0x005E91A4 File Offset: 0x005E73A4
			// (set) Token: 0x06019552 RID: 103762 RVA: 0x000D3C20 File Offset: 0x000D1E20
			public unsafe static RanchDroneSinkProgramIncinerator.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramIncinerator.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008174 RID: 33140
			// (get) Token: 0x06019553 RID: 103763 RVA: 0x005E91CC File Offset: 0x005E73CC
			// (set) Token: 0x06019554 RID: 103764 RVA: 0x000D3C32 File Offset: 0x000D1E32
			public unsafe static Func<int, Incinerate, int> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, Incinerate, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008175 RID: 33141
			// (get) Token: 0x06019555 RID: 103765 RVA: 0x005E91F4 File Offset: 0x005E73F4
			// (set) Token: 0x06019556 RID: 103766 RVA: 0x000D3C44 File Offset: 0x000D1E44
			public unsafe static Func<Incinerate, bool> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Incinerate, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008176 RID: 33142
			// (get) Token: 0x06019557 RID: 103767 RVA: 0x005E921C File Offset: 0x005E741C
			// (set) Token: 0x06019558 RID: 103768 RVA: 0x000D3C56 File Offset: 0x000D1E56
			public unsafe static Func<RanchMetadata.LandPlotMetadata, IEnumerable<Incinerate>> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.LandPlotMetadata, IEnumerable<Incinerate>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008177 RID: 33143
			// (get) Token: 0x06019559 RID: 103769 RVA: 0x005E9244 File Offset: 0x005E7444
			// (set) Token: 0x0601955A RID: 103770 RVA: 0x000D3C68 File Offset: 0x000D1E68
			public unsafe static Func<Incinerate, bool> __9__4_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__4_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Incinerate, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__4_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008178 RID: 33144
			// (get) Token: 0x0601955B RID: 103771 RVA: 0x005E926C File Offset: 0x005E746C
			// (set) Token: 0x0601955C RID: 103772 RVA: 0x000D3C7A File Offset: 0x000D1E7A
			public unsafe static Func<Incinerate, Incinerate> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Incinerate, Incinerate>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008179 RID: 33145
			// (get) Token: 0x0601955D RID: 103773 RVA: 0x005E9294 File Offset: 0x005E7494
			// (set) Token: 0x0601955E RID: 103774 RVA: 0x000D3C8C File Offset: 0x000D1E8C
			public unsafe static Func<Incinerate, int> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Incinerate, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramIncinerator.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105EE RID: 67054
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040105EF RID: 67055
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040105F0 RID: 67056
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x040105F1 RID: 67057
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x040105F2 RID: 67058
			private static readonly IntPtr NativeFieldInfoPtr___9__4_1;

			// Token: 0x040105F3 RID: 67059
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x040105F4 RID: 67060
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x040105F5 RID: 67061
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040105F6 RID: 67062
			private static readonly IntPtr NativeMethodInfoPtr__GetAvailableSpace_b__2_0_Internal_Int32_Int32_Incinerate_0;

			// Token: 0x040105F7 RID: 67063
			private static readonly IntPtr NativeMethodInfoPtr__HasAvailableSpace_b__3_0_Internal_Boolean_Incinerate_0;

			// Token: 0x040105F8 RID: 67064
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__4_0_Internal_IEnumerable_1_Incinerate_LandPlotMetadata_0;

			// Token: 0x040105F9 RID: 67065
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__4_1_Internal_Boolean_Incinerate_0;

			// Token: 0x040105FA RID: 67066
			private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__6_0_Internal_Incinerate_Incinerate_0;

			// Token: 0x040105FB RID: 67067
			private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__6_1_Internal_Int32_Incinerate_0;
		}

		// Token: 0x020017C9 RID: 6089
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramIncinerator+<>c__DisplayClass1_0")]
		public sealed class __c__DisplayClass1_0 : Il2CppSystem.Object
		{
			// Token: 0x0601955F RID: 103775 RVA: 0x005E92BC File Offset: 0x005E74BC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass1_0()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0>.NativeClassPtr);
				RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0.NativeFieldInfoPtr_foodTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0>.NativeClassPtr, "foodTypeGroup");
				RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0>.NativeClassPtr, 100694760);
				RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0>.NativeClassPtr, 100694761);
			}

			// Token: 0x06019560 RID: 103776 RVA: 0x005E9324 File Offset: 0x005E7524
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass1_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019561 RID: 103777 RVA: 0x005E9360 File Offset: 0x005E7560
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019562 RID: 103778 RVA: 0x000D3C9E File Offset: 0x000D1E9E
			public __c__DisplayClass1_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700817A RID: 33146
			// (get) Token: 0x06019563 RID: 103779 RVA: 0x005E93B0 File Offset: 0x005E75B0
			// (set) Token: 0x06019564 RID: 103780 RVA: 0x000D3CA7 File Offset: 0x000D1EA7
			public unsafe IdentifiableTypeGroup foodTypeGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0.NativeFieldInfoPtr_foodTypeGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramIncinerator.__c__DisplayClass1_0.NativeFieldInfoPtr_foodTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105FC RID: 67068
			private static readonly IntPtr NativeFieldInfoPtr_foodTypeGroup;

			// Token: 0x040105FD RID: 67069
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040105FE RID: 67070
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}
	}
}
