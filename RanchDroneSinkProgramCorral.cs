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
	// Token: 0x02000C2D RID: 3117
	public class RanchDroneSinkProgramCorral : RanchDroneSinkProgramBase<RanchDroneSinkProgramCorral.Destination>
	{
		// Token: 0x060100AE RID: 65710 RVA: 0x00419F38 File Offset: 0x00418138
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSinkProgramCorral()
		{
			Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSinkProgramCorral");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr);
			RanchDroneSinkProgramCorral.NativeFieldInfoPtr_FOODS_PER_SLIME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "FOODS_PER_SLIME");
			RanchDroneSinkProgramCorral.NativeFieldInfoPtr_MINIMUM_DELIVERY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "MINIMUM_DELIVERY");
			RanchDroneSinkProgramCorral.NativeFieldInfoPtr__dumpLoopAnimHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "_dumpLoopAnimHash");
			RanchDroneSinkProgramCorral.NativeFieldInfoPtr_dropCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "dropCount");
			RanchDroneSinkProgramCorral.NativeFieldInfoPtr__eatersTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "_eatersTypeGroup");
			RanchDroneSinkProgramCorral.NativeFieldInfoPtr__fireSlimeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "_fireSlimeType");
			RanchDroneSinkProgramCorral.NativeFieldInfoPtr__puddleSlimeType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "_puddleSlimeType");
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_get_BooleanParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694667);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694668);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_get_ShouldFaceTargetOnArrival_Protected_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694669);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_IdentifiableTypeGroup_IdentifiableType_IdentifiableType_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694670);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694671);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694672);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_Destination_IdentifiableType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694673);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_Destination_IEnumerable_1_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694674);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694675);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694676);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694677);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694678);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694679);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694680);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694681);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694682);
			RanchDroneSinkProgramCorral.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, 100694683);
		}

		// Token: 0x17005339 RID: 21305
		// (get) Token: 0x060100AF RID: 65711 RVA: 0x0041A148 File Offset: 0x00418348
		public unsafe override QuantumDroneAnimator.BooleanParameter ActionAnimParam
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_get_BooleanParameter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700533A RID: 21306
		// (get) Token: 0x060100B0 RID: 65712 RVA: 0x0041A190 File Offset: 0x00418390
		public unsafe override int ActionLoopAnimHash
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700533B RID: 21307
		// (get) Token: 0x060100B1 RID: 65713 RVA: 0x0041A1D8 File Offset: 0x004183D8
		public unsafe override bool ShouldFaceTargetOnArrival
		{
			[CallerCount(228)]
			[CachedScanResults(RefRangeStart = 39905, RefRangeEnd = 40133, XrefRangeStart = 39905, XrefRangeEnd = 40133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_get_ShouldFaceTargetOnArrival_Protected_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060100B2 RID: 65714 RVA: 0x0041A220 File Offset: 0x00418420
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 323015, RefRangeEnd = 323016, XrefRangeStart = 322989, XrefRangeEnd = 323015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSinkProgramCorral(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, IdentifiableTypeGroup eatersTypeGroup, IdentifiableType fireSlimeType, IdentifiableType puddleSlimeType, IdentifiableTypeGroup foodTypeGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eatersTypeGroup);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fireSlimeType);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(puddleSlimeType);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(foodTypeGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_IdentifiableTypeGroup_IdentifiableType_IdentifiableType_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100B3 RID: 65715 RVA: 0x0041A2F0 File Offset: 0x004184F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323016, XrefRangeEnd = 323034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100B4 RID: 65716 RVA: 0x0041A348 File Offset: 0x00418548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323034, XrefRangeEnd = 323052, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100B5 RID: 65717 RVA: 0x0041A3A0 File Offset: 0x004185A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323052, XrefRangeEnd = 323102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<RanchDroneSinkProgramCorral.Destination> GetSinks(IdentifiableType id, bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_Destination_IdentifiableType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchDroneSinkProgramCorral.Destination>>(intPtr3) : null;
		}

		// Token: 0x060100B6 RID: 65718 RVA: 0x0041A40C File Offset: 0x0041860C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323102, XrefRangeEnd = 323124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<RanchDroneSinkProgramCorral.Destination> Prioritize(IEnumerable<RanchDroneSinkProgramCorral.Destination> destinations)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destinations);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_Destination_IEnumerable_1_Destination_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchDroneSinkProgramCorral.Destination>>(intPtr3) : null;
		}

		// Token: 0x060100B7 RID: 65719 RVA: 0x0041A468 File Offset: 0x00418668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323124, XrefRangeEnd = 323130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Orientation> GetTargetOrientations(RanchDroneSinkProgramCorral.Destination destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Destination_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x060100B8 RID: 65720 RVA: 0x0041A4C4 File Offset: 0x004186C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323130, XrefRangeEnd = 323135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100B9 RID: 65721 RVA: 0x0041A500 File Offset: 0x00418700
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323135, XrefRangeEnd = 323137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100BA RID: 65722 RVA: 0x0041A53C File Offset: 0x0041873C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100BB RID: 65723 RVA: 0x0041A578 File Offset: 0x00418778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323137, XrefRangeEnd = 323140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100BC RID: 65724 RVA: 0x0041A5C0 File Offset: 0x004187C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323140, XrefRangeEnd = 323143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetTargetGameObject(RanchDroneSinkProgramCorral.Destination sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_Destination_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060100BD RID: 65725 RVA: 0x0041A61C File Offset: 0x0041881C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323143, XrefRangeEnd = 323151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100BE RID: 65726 RVA: 0x0041A658 File Offset: 0x00418858
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323151, XrefRangeEnd = 323155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OnAction_Deposit(bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100BF RID: 65727 RVA: 0x0041A6AC File Offset: 0x004188AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323155, XrefRangeEnd = 323176, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IRanchDroneSinkProgram.FastForwardResponse FastForward(IdentifiableType id, bool overflow, double endTime, int maxFastForward)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxFastForward;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramCorral.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneSinkProgram.FastForwardResponse>(intPtr3) : null;
		}

		// Token: 0x060100C0 RID: 65728 RVA: 0x0008A258 File Offset: 0x00088458
		public RanchDroneSinkProgramCorral(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005332 RID: 21298
		// (get) Token: 0x060100C1 RID: 65729 RVA: 0x0041A734 File Offset: 0x00418934
		// (set) Token: 0x060100C2 RID: 65730 RVA: 0x0008A261 File Offset: 0x00088461
		public unsafe static float FOODS_PER_SLIME
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.NativeFieldInfoPtr_FOODS_PER_SLIME, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.NativeFieldInfoPtr_FOODS_PER_SLIME, (void*)(&value));
			}
		}

		// Token: 0x17005333 RID: 21299
		// (get) Token: 0x060100C3 RID: 65731 RVA: 0x0041A750 File Offset: 0x00418950
		// (set) Token: 0x060100C4 RID: 65732 RVA: 0x0008A26F File Offset: 0x0008846F
		public unsafe static int MINIMUM_DELIVERY
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.NativeFieldInfoPtr_MINIMUM_DELIVERY, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.NativeFieldInfoPtr_MINIMUM_DELIVERY, (void*)(&value));
			}
		}

		// Token: 0x17005334 RID: 21300
		// (get) Token: 0x060100C5 RID: 65733 RVA: 0x0041A76C File Offset: 0x0041896C
		// (set) Token: 0x060100C6 RID: 65734 RVA: 0x0008A27D File Offset: 0x0008847D
		public unsafe int _dumpLoopAnimHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.NativeFieldInfoPtr__dumpLoopAnimHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.NativeFieldInfoPtr__dumpLoopAnimHash)) = value;
			}
		}

		// Token: 0x17005335 RID: 21301
		// (get) Token: 0x060100C7 RID: 65735 RVA: 0x0041A794 File Offset: 0x00418994
		// (set) Token: 0x060100C8 RID: 65736 RVA: 0x0008A298 File Offset: 0x00088498
		public unsafe int dropCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.NativeFieldInfoPtr_dropCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.NativeFieldInfoPtr_dropCount)) = value;
			}
		}

		// Token: 0x17005336 RID: 21302
		// (get) Token: 0x060100C9 RID: 65737 RVA: 0x0041A7BC File Offset: 0x004189BC
		// (set) Token: 0x060100CA RID: 65738 RVA: 0x0008A2B3 File Offset: 0x000884B3
		public unsafe IdentifiableTypeGroup _eatersTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.NativeFieldInfoPtr__eatersTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.NativeFieldInfoPtr__eatersTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005337 RID: 21303
		// (get) Token: 0x060100CB RID: 65739 RVA: 0x0041A7EC File Offset: 0x004189EC
		// (set) Token: 0x060100CC RID: 65740 RVA: 0x0008A2D2 File Offset: 0x000884D2
		public unsafe IdentifiableType _fireSlimeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.NativeFieldInfoPtr__fireSlimeType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.NativeFieldInfoPtr__fireSlimeType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005338 RID: 21304
		// (get) Token: 0x060100CD RID: 65741 RVA: 0x0041A81C File Offset: 0x00418A1C
		// (set) Token: 0x060100CE RID: 65742 RVA: 0x0008A2F1 File Offset: 0x000884F1
		public unsafe IdentifiableType _puddleSlimeType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.NativeFieldInfoPtr__puddleSlimeType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.NativeFieldInfoPtr__puddleSlimeType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A690 RID: 42640
		private static readonly IntPtr NativeFieldInfoPtr_FOODS_PER_SLIME;

		// Token: 0x0400A691 RID: 42641
		private static readonly IntPtr NativeFieldInfoPtr_MINIMUM_DELIVERY;

		// Token: 0x0400A692 RID: 42642
		private static readonly IntPtr NativeFieldInfoPtr__dumpLoopAnimHash;

		// Token: 0x0400A693 RID: 42643
		private static readonly IntPtr NativeFieldInfoPtr_dropCount;

		// Token: 0x0400A694 RID: 42644
		private static readonly IntPtr NativeFieldInfoPtr__eatersTypeGroup;

		// Token: 0x0400A695 RID: 42645
		private static readonly IntPtr NativeFieldInfoPtr__fireSlimeType;

		// Token: 0x0400A696 RID: 42646
		private static readonly IntPtr NativeFieldInfoPtr__puddleSlimeType;

		// Token: 0x0400A697 RID: 42647
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionAnimParam_Protected_Virtual_get_BooleanParameter_0;

		// Token: 0x0400A698 RID: 42648
		private static readonly IntPtr NativeMethodInfoPtr_get_ActionLoopAnimHash_Protected_Virtual_get_Int32_0;

		// Token: 0x0400A699 RID: 42649
		private static readonly IntPtr NativeMethodInfoPtr_get_ShouldFaceTargetOnArrival_Protected_Virtual_get_Boolean_0;

		// Token: 0x0400A69A RID: 42650
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_IdentifiableTypeGroup_IdentifiableType_IdentifiableType_IdentifiableTypeGroup_0;

		// Token: 0x0400A69B RID: 42651
		private static readonly IntPtr NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0;

		// Token: 0x0400A69C RID: 42652
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0;

		// Token: 0x0400A69D RID: 42653
		private static readonly IntPtr NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_Destination_IdentifiableType_Boolean_0;

		// Token: 0x0400A69E RID: 42654
		private static readonly IntPtr NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_Destination_IEnumerable_1_Destination_0;

		// Token: 0x0400A69F RID: 42655
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Destination_0;

		// Token: 0x0400A6A0 RID: 42656
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0;

		// Token: 0x0400A6A1 RID: 42657
		private static readonly IntPtr NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0;

		// Token: 0x0400A6A2 RID: 42658
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0;

		// Token: 0x0400A6A3 RID: 42659
		private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0;

		// Token: 0x0400A6A4 RID: 42660
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_Destination_0;

		// Token: 0x0400A6A5 RID: 42661
		private static readonly IntPtr NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0;

		// Token: 0x0400A6A6 RID: 42662
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0;

		// Token: 0x0400A6A7 RID: 42663
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0;

		// Token: 0x020017BD RID: 6077
		public class Destination : Il2CppSystem.Object
		{
			// Token: 0x060194DA RID: 103642 RVA: 0x005E7A30 File Offset: 0x005E5C30
			// Note: this type is marked as 'beforefieldinit'.
			static Destination()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "Destination");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr);
				RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_Metadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr, "Metadata");
				RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_Available = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr, "Available");
				RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_AnyEat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr, "AnyEat");
				RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_AnyFavorite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr, "AnyFavorite");
				RanchDroneSinkProgramCorral.Destination.NativeMethodInfoPtr__ctor_Public_Void_LandPlotMetadata_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr, 100694684);
				RanchDroneSinkProgramCorral.Destination.NativeMethodInfoPtr_CanCancel_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr, 100694685);
			}

			// Token: 0x060194DB RID: 103643 RVA: 0x005E7AD4 File Offset: 0x005E5CD4
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 322945, RefRangeEnd = 322949, XrefRangeStart = 322883, XrefRangeEnd = 322945, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Destination(RanchMetadata.LandPlotMetadata metadata, IdentifiableType id) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(metadata);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.Destination.NativeMethodInfoPtr__ctor_Public_Void_LandPlotMetadata_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060194DC RID: 103644 RVA: 0x005E7B34 File Offset: 0x005E5D34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322949, XrefRangeEnd = 322954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool CanCancel()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.Destination.NativeMethodInfoPtr_CanCancel_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060194DD RID: 103645 RVA: 0x000D38AD File Offset: 0x000D1AAD
			public Destination(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008155 RID: 33109
			// (get) Token: 0x060194DE RID: 103646 RVA: 0x005E7B70 File Offset: 0x005E5D70
			// (set) Token: 0x060194DF RID: 103647 RVA: 0x000D38B6 File Offset: 0x000D1AB6
			public unsafe RanchMetadata.LandPlotMetadata Metadata
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_Metadata);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata.LandPlotMetadata>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_Metadata), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008156 RID: 33110
			// (get) Token: 0x060194E0 RID: 103648 RVA: 0x005E7BA0 File Offset: 0x005E5DA0
			// (set) Token: 0x060194E1 RID: 103649 RVA: 0x000D38D5 File Offset: 0x000D1AD5
			public unsafe int Available
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_Available);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_Available)) = value;
				}
			}

			// Token: 0x17008157 RID: 33111
			// (get) Token: 0x060194E2 RID: 103650 RVA: 0x005E7BC8 File Offset: 0x005E5DC8
			// (set) Token: 0x060194E3 RID: 103651 RVA: 0x000D38F0 File Offset: 0x000D1AF0
			public unsafe bool AnyEat
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_AnyEat);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_AnyEat)) = value;
				}
			}

			// Token: 0x17008158 RID: 33112
			// (get) Token: 0x060194E4 RID: 103652 RVA: 0x005E7BF0 File Offset: 0x005E5DF0
			// (set) Token: 0x060194E5 RID: 103653 RVA: 0x000D390B File Offset: 0x000D1B0B
			public unsafe bool AnyFavorite
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_AnyFavorite);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.Destination.NativeFieldInfoPtr_AnyFavorite)) = value;
				}
			}

			// Token: 0x040105B2 RID: 66994
			private static readonly IntPtr NativeFieldInfoPtr_Metadata;

			// Token: 0x040105B3 RID: 66995
			private static readonly IntPtr NativeFieldInfoPtr_Available;

			// Token: 0x040105B4 RID: 66996
			private static readonly IntPtr NativeFieldInfoPtr_AnyEat;

			// Token: 0x040105B5 RID: 66997
			private static readonly IntPtr NativeFieldInfoPtr_AnyFavorite;

			// Token: 0x040105B6 RID: 66998
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LandPlotMetadata_IdentifiableType_0;

			// Token: 0x040105B7 RID: 66999
			private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Public_Boolean_0;

			// Token: 0x020019CA RID: 6602
			public class Comparer : SRComparer<RanchDroneSinkProgramCorral.Destination>
			{
				// Token: 0x0601A7F1 RID: 108529 RVA: 0x0061F7B4 File Offset: 0x0061D9B4
				// Note: this type is marked as 'beforefieldinit'.
				static Comparer()
				{
					Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr, "Comparer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer>.NativeClassPtr);
					RanchDroneSinkProgramCorral.Destination.Comparer.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer>.NativeClassPtr, "Default");
					RanchDroneSinkProgramCorral.Destination.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer>.NativeClassPtr, 100694686);
				}

				// Token: 0x0601A7F2 RID: 108530 RVA: 0x0061F808 File Offset: 0x0061DA08
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322880, XrefRangeEnd = 322883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Comparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.Destination.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A7F3 RID: 108531 RVA: 0x000DD081 File Offset: 0x000DB281
				public Comparer(IntPtr pointer) : base(pointer)
				{
				}

				// Token: 0x1700869E RID: 34462
				// (get) Token: 0x0601A7F4 RID: 108532 RVA: 0x0061F844 File Offset: 0x0061DA44
				// (set) Token: 0x0601A7F5 RID: 108533 RVA: 0x000DD08A File Offset: 0x000DB28A
				public new unsafe static Comparer<RanchDroneSinkProgramCorral.Destination> Default
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.Destination.Comparer.NativeFieldInfoPtr_Default, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparer<RanchDroneSinkProgramCorral.Destination>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.Destination.Comparer.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04011180 RID: 70016
				private static readonly IntPtr NativeFieldInfoPtr_Default;

				// Token: 0x04011181 RID: 70017
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x020019D2 RID: 6610
				[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramCorral+Destination+Comparer+<>c")]
				[Serializable]
				public sealed class __c : Il2CppSystem.Object
				{
					// Token: 0x0601A847 RID: 108615 RVA: 0x006207D8 File Offset: 0x0061E9D8
					// Note: this type is marked as 'beforefieldinit'.
					static __c()
					{
						Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer>.NativeClassPtr, "<>c");
						IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer.__c>.NativeClassPtr);
						RanchDroneSinkProgramCorral.Destination.Comparer.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer.__c>.NativeClassPtr, "<>9");
						RanchDroneSinkProgramCorral.Destination.Comparer.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer.__c>.NativeClassPtr, 100694689);
						RanchDroneSinkProgramCorral.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_0_Internal_Boolean_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer.__c>.NativeClassPtr, 100694690);
						RanchDroneSinkProgramCorral.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_1_Internal_Int32_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer.__c>.NativeClassPtr, 100694691);
					}

					// Token: 0x0601A848 RID: 108616 RVA: 0x00620854 File Offset: 0x0061EA54
					[CallerCount(3616)]
					[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.Comparer.__c>.NativeClassPtr))
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.Destination.Comparer.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}

					// Token: 0x0601A849 RID: 108617 RVA: 0x00620890 File Offset: 0x0061EA90
					[CallerCount(0)]
					public unsafe bool __cctor_b__2_0(RanchDroneSinkProgramCorral.Destination m)
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_0_Internal_Boolean_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}

					// Token: 0x0601A84A RID: 108618 RVA: 0x006208E0 File Offset: 0x0061EAE0
					[CallerCount(0)]
					public unsafe int __cctor_b__2_1(RanchDroneSinkProgramCorral.Destination m)
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_1_Internal_Int32_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}

					// Token: 0x0601A84B RID: 108619 RVA: 0x000DD2D7 File Offset: 0x000DB4D7
					public __c(IntPtr pointer) : base(pointer)
					{
					}

					// Token: 0x170086B7 RID: 34487
					// (get) Token: 0x0601A84C RID: 108620 RVA: 0x00620930 File Offset: 0x0061EB30
					// (set) Token: 0x0601A84D RID: 108621 RVA: 0x000DD2E0 File Offset: 0x000DB4E0
					public unsafe static RanchDroneSinkProgramCorral.Destination.Comparer.__c __9
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.Destination.Comparer.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
							IntPtr intPtr2 = intPtr;
							return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCorral.Destination.Comparer.__c>(intPtr2) : null;
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.Destination.Comparer.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
						}
					}

					// Token: 0x040111B3 RID: 70067
					private static readonly IntPtr NativeFieldInfoPtr___9;

					// Token: 0x040111B4 RID: 70068
					private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

					// Token: 0x040111B5 RID: 70069
					private static readonly IntPtr NativeMethodInfoPtr___cctor_b__2_0_Internal_Boolean_Destination_0;

					// Token: 0x040111B6 RID: 70070
					private static readonly IntPtr NativeMethodInfoPtr___cctor_b__2_1_Internal_Int32_Destination_0;
				}
			}

			// Token: 0x020019CB RID: 6603
			[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramCorral+Destination+<>c")]
			[Serializable]
			public sealed class __c : Il2CppSystem.Object
			{
				// Token: 0x0601A7F6 RID: 108534 RVA: 0x0061F86C File Offset: 0x0061DA6C
				// Note: this type is marked as 'beforefieldinit'.
				static __c()
				{
					Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination>.NativeClassPtr, "<>c");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.__c>.NativeClassPtr);
					RanchDroneSinkProgramCorral.Destination.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.__c>.NativeClassPtr, "<>9");
					RanchDroneSinkProgramCorral.Destination.__c.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.__c>.NativeClassPtr, "<>9__5_0");
					RanchDroneSinkProgramCorral.Destination.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.__c>.NativeClassPtr, 100694693);
					RanchDroneSinkProgramCorral.Destination.__c.NativeMethodInfoPtr___ctor_b__5_0_Internal_Boolean_EatMapEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.__c>.NativeClassPtr, 100694694);
				}

				// Token: 0x0601A7F7 RID: 108535 RVA: 0x0061F8E8 File Offset: 0x0061DAE8
				[CallerCount(3616)]
				[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.Destination.__c>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.Destination.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A7F8 RID: 108536 RVA: 0x0061F924 File Offset: 0x0061DB24
				[CallerCount(0)]
				public unsafe bool __ctor_b__5_0(SlimeDiet.EatMapEntry e)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.Destination.__c.NativeMethodInfoPtr___ctor_b__5_0_Internal_Boolean_EatMapEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0601A7F9 RID: 108537 RVA: 0x000DD09C File Offset: 0x000DB29C
				public __c(IntPtr pointer) : base(pointer)
				{
				}

				// Token: 0x1700869F RID: 34463
				// (get) Token: 0x0601A7FA RID: 108538 RVA: 0x0061F974 File Offset: 0x0061DB74
				// (set) Token: 0x0601A7FB RID: 108539 RVA: 0x000DD0A5 File Offset: 0x000DB2A5
				public unsafe static RanchDroneSinkProgramCorral.Destination.__c __9
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.Destination.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCorral.Destination.__c>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.Destination.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x170086A0 RID: 34464
				// (get) Token: 0x0601A7FC RID: 108540 RVA: 0x0061F99C File Offset: 0x0061DB9C
				// (set) Token: 0x0601A7FD RID: 108541 RVA: 0x000DD0B7 File Offset: 0x000DB2B7
				public unsafe static Func<SlimeDiet.EatMapEntry, bool> __9__5_0
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.Destination.__c.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SlimeDiet.EatMapEntry, bool>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.Destination.__c.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04011182 RID: 70018
				private static readonly IntPtr NativeFieldInfoPtr___9;

				// Token: 0x04011183 RID: 70019
				private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

				// Token: 0x04011184 RID: 70020
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x04011185 RID: 70021
				private static readonly IntPtr NativeMethodInfoPtr___ctor_b__5_0_Internal_Boolean_EatMapEntry_0;
			}
		}

		// Token: 0x020017BE RID: 6078
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramCorral+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060194E6 RID: 103654 RVA: 0x005E7C18 File Offset: 0x005E5E18
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr);
				RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, "<>9");
				RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, "<>9__14_0");
				RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__15_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, "<>9__15_0");
				RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__16_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, "<>9__16_0");
				RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__16_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, "<>9__16_2");
				RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, "<>9__17_0");
				RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, 100694696);
				RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__GetAvailableSpace_b__14_0_Internal_Int32_Int32_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, 100694697);
				RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__HasAvailableSpace_b__15_0_Internal_Boolean_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, 100694698);
				RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__GetSinks_b__16_0_Internal_Boolean_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, 100694699);
				RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__GetSinks_b__16_2_Internal_Boolean_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, 100694700);
				RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__Prioritize_b__17_0_Internal_Destination_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr, 100694701);
			}

			// Token: 0x060194E7 RID: 103655 RVA: 0x005E7D34 File Offset: 0x005E5F34
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060194E8 RID: 103656 RVA: 0x005E7D70 File Offset: 0x005E5F70
			[CallerCount(0)]
			public unsafe int _GetAvailableSpace_b__14_0(int cd, RanchDroneSinkProgramCorral.Destination m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref cd;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__GetAvailableSpace_b__14_0_Internal_Int32_Int32_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060194E9 RID: 103657 RVA: 0x005E7DCC File Offset: 0x005E5FCC
			[CallerCount(0)]
			public unsafe bool _HasAvailableSpace_b__15_0(RanchDroneSinkProgramCorral.Destination m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__HasAvailableSpace_b__15_0_Internal_Boolean_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060194EA RID: 103658 RVA: 0x005E7E1C File Offset: 0x005E601C
			[CallerCount(0)]
			public unsafe bool _GetSinks_b__16_0(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__GetSinks_b__16_0_Internal_Boolean_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060194EB RID: 103659 RVA: 0x005E7E6C File Offset: 0x005E606C
			[CallerCount(0)]
			public unsafe bool _GetSinks_b__16_2(RanchDroneSinkProgramCorral.Destination m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__GetSinks_b__16_2_Internal_Boolean_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060194EC RID: 103660 RVA: 0x005E7EBC File Offset: 0x005E60BC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RanchDroneSinkProgramCorral.Destination _Prioritize_b__17_0(RanchDroneSinkProgramCorral.Destination d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.__c.NativeMethodInfoPtr__Prioritize_b__17_0_Internal_Destination_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCorral.Destination>(intPtr3) : null;
			}

			// Token: 0x060194ED RID: 103661 RVA: 0x000D3926 File Offset: 0x000D1B26
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008159 RID: 33113
			// (get) Token: 0x060194EE RID: 103662 RVA: 0x005E7F0C File Offset: 0x005E610C
			// (set) Token: 0x060194EF RID: 103663 RVA: 0x000D392F File Offset: 0x000D1B2F
			public unsafe static RanchDroneSinkProgramCorral.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCorral.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700815A RID: 33114
			// (get) Token: 0x060194F0 RID: 103664 RVA: 0x005E7F34 File Offset: 0x005E6134
			// (set) Token: 0x060194F1 RID: 103665 RVA: 0x000D3941 File Offset: 0x000D1B41
			public unsafe static Func<int, RanchDroneSinkProgramCorral.Destination, int> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, RanchDroneSinkProgramCorral.Destination, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700815B RID: 33115
			// (get) Token: 0x060194F2 RID: 103666 RVA: 0x005E7F5C File Offset: 0x005E615C
			// (set) Token: 0x060194F3 RID: 103667 RVA: 0x000D3953 File Offset: 0x000D1B53
			public unsafe static Func<RanchDroneSinkProgramCorral.Destination, bool> __9__15_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__15_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchDroneSinkProgramCorral.Destination, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__15_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700815C RID: 33116
			// (get) Token: 0x060194F4 RID: 103668 RVA: 0x005E7F84 File Offset: 0x005E6184
			// (set) Token: 0x060194F5 RID: 103669 RVA: 0x000D3965 File Offset: 0x000D1B65
			public unsafe static Func<RanchMetadata.LandPlotMetadata, bool> __9__16_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__16_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.LandPlotMetadata, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__16_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700815D RID: 33117
			// (get) Token: 0x060194F6 RID: 103670 RVA: 0x005E7FAC File Offset: 0x005E61AC
			// (set) Token: 0x060194F7 RID: 103671 RVA: 0x000D3977 File Offset: 0x000D1B77
			public unsafe static Func<RanchDroneSinkProgramCorral.Destination, bool> __9__16_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__16_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchDroneSinkProgramCorral.Destination, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__16_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700815E RID: 33118
			// (get) Token: 0x060194F8 RID: 103672 RVA: 0x005E7FD4 File Offset: 0x005E61D4
			// (set) Token: 0x060194F9 RID: 103673 RVA: 0x000D3989 File Offset: 0x000D1B89
			public unsafe static Func<RanchDroneSinkProgramCorral.Destination, RanchDroneSinkProgramCorral.Destination> __9__17_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchDroneSinkProgramCorral.Destination, RanchDroneSinkProgramCorral.Destination>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramCorral.__c.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105B8 RID: 67000
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040105B9 RID: 67001
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x040105BA RID: 67002
			private static readonly IntPtr NativeFieldInfoPtr___9__15_0;

			// Token: 0x040105BB RID: 67003
			private static readonly IntPtr NativeFieldInfoPtr___9__16_0;

			// Token: 0x040105BC RID: 67004
			private static readonly IntPtr NativeFieldInfoPtr___9__16_2;

			// Token: 0x040105BD RID: 67005
			private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

			// Token: 0x040105BE RID: 67006
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040105BF RID: 67007
			private static readonly IntPtr NativeMethodInfoPtr__GetAvailableSpace_b__14_0_Internal_Int32_Int32_Destination_0;

			// Token: 0x040105C0 RID: 67008
			private static readonly IntPtr NativeMethodInfoPtr__HasAvailableSpace_b__15_0_Internal_Boolean_Destination_0;

			// Token: 0x040105C1 RID: 67009
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__16_0_Internal_Boolean_LandPlotMetadata_0;

			// Token: 0x040105C2 RID: 67010
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__16_2_Internal_Boolean_Destination_0;

			// Token: 0x040105C3 RID: 67011
			private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__17_0_Internal_Destination_Destination_0;
		}

		// Token: 0x020017BF RID: 6079
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramCorral+<>c__DisplayClass13_0")]
		public sealed class __c__DisplayClass13_0 : Il2CppSystem.Object
		{
			// Token: 0x060194FA RID: 103674 RVA: 0x005E7FFC File Offset: 0x005E61FC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass13_0()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass13_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass13_0>.NativeClassPtr);
				RanchDroneSinkProgramCorral.__c__DisplayClass13_0.NativeFieldInfoPtr_foodTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass13_0>.NativeClassPtr, "foodTypeGroup");
				RanchDroneSinkProgramCorral.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass13_0>.NativeClassPtr, 100694702);
				RanchDroneSinkProgramCorral.__c__DisplayClass13_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass13_0>.NativeClassPtr, 100694703);
			}

			// Token: 0x060194FB RID: 103675 RVA: 0x005E8064 File Offset: 0x005E6264
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass13_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass13_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060194FC RID: 103676 RVA: 0x005E80A0 File Offset: 0x005E62A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322954, XrefRangeEnd = 322956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.__c__DisplayClass13_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060194FD RID: 103677 RVA: 0x000D399B File Offset: 0x000D1B9B
			public __c__DisplayClass13_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700815F RID: 33119
			// (get) Token: 0x060194FE RID: 103678 RVA: 0x005E80F0 File Offset: 0x005E62F0
			// (set) Token: 0x060194FF RID: 103679 RVA: 0x000D39A4 File Offset: 0x000D1BA4
			public unsafe IdentifiableTypeGroup foodTypeGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.__c__DisplayClass13_0.NativeFieldInfoPtr_foodTypeGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.__c__DisplayClass13_0.NativeFieldInfoPtr_foodTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105C4 RID: 67012
			private static readonly IntPtr NativeFieldInfoPtr_foodTypeGroup;

			// Token: 0x040105C5 RID: 67013
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040105C6 RID: 67014
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}

		// Token: 0x020017C0 RID: 6080
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramCorral+<>c__DisplayClass16_0")]
		public sealed class __c__DisplayClass16_0 : Il2CppSystem.Object
		{
			// Token: 0x06019500 RID: 103680 RVA: 0x005E8120 File Offset: 0x005E6320
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass16_0()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass16_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "<>c__DisplayClass16_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass16_0>.NativeClassPtr);
				RanchDroneSinkProgramCorral.__c__DisplayClass16_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass16_0>.NativeClassPtr, "id");
				RanchDroneSinkProgramCorral.__c__DisplayClass16_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass16_0>.NativeClassPtr, 100694704);
				RanchDroneSinkProgramCorral.__c__DisplayClass16_0.NativeMethodInfoPtr__GetSinks_b__1_Internal_Destination_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass16_0>.NativeClassPtr, 100694705);
			}

			// Token: 0x06019501 RID: 103681 RVA: 0x005E8188 File Offset: 0x005E6388
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass16_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCorral.__c__DisplayClass16_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.__c__DisplayClass16_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019502 RID: 103682 RVA: 0x005E81C4 File Offset: 0x005E63C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322956, XrefRangeEnd = 322960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RanchDroneSinkProgramCorral.Destination _GetSinks_b__1(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral.__c__DisplayClass16_0.NativeMethodInfoPtr__GetSinks_b__1_Internal_Destination_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCorral.Destination>(intPtr3) : null;
			}

			// Token: 0x06019503 RID: 103683 RVA: 0x000D39C3 File Offset: 0x000D1BC3
			public __c__DisplayClass16_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008160 RID: 33120
			// (get) Token: 0x06019504 RID: 103684 RVA: 0x005E8214 File Offset: 0x005E6414
			// (set) Token: 0x06019505 RID: 103685 RVA: 0x000D39CC File Offset: 0x000D1BCC
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.__c__DisplayClass16_0.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral.__c__DisplayClass16_0.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105C7 RID: 67015
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x040105C8 RID: 67016
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040105C9 RID: 67017
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__1_Internal_Destination_LandPlotMetadata_0;
		}

		// Token: 0x020017C1 RID: 6081
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramCorral+<GetTargetOrientations>d__18")]
		public sealed class _GetTargetOrientations_d__18 : Il2CppSystem.Object
		{
			// Token: 0x06019506 RID: 103686 RVA: 0x005E8244 File Offset: 0x005E6444
			// Note: this type is marked as 'beforefieldinit'.
			static _GetTargetOrientations_d__18()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramCorral>.NativeClassPtr, "<GetTargetOrientations>d__18");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr);
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, "<>1__state");
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, "<>2__current");
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, "<>l__initialThreadId");
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr_destination = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, "destination");
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___3__destination = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, "<>3__destination");
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, 100694706);
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, 100694707);
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, 100694708);
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, 100694709);
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, 100694710);
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, 100694711);
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, 100694712);
				RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr, 100694713);
			}

			// Token: 0x06019507 RID: 103687 RVA: 0x005E8374 File Offset: 0x005E6574
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetTargetOrientations_d__18(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramCorral._GetTargetOrientations_d__18>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019508 RID: 103688 RVA: 0x005E83BC File Offset: 0x005E65BC
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019509 RID: 103689 RVA: 0x005E83F0 File Offset: 0x005E65F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322960, XrefRangeEnd = 322976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17008166 RID: 33126
			// (get) Token: 0x0601950A RID: 103690 RVA: 0x005E842C File Offset: 0x005E662C
			public unsafe Orientation Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr3) : null;
				}
			}

			// Token: 0x0601950B RID: 103691 RVA: 0x005E846C File Offset: 0x005E666C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322976, XrefRangeEnd = 322981, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17008167 RID: 33127
			// (get) Token: 0x0601950C RID: 103692 RVA: 0x005E84A0 File Offset: 0x005E66A0
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601950D RID: 103693 RVA: 0x005E84E0 File Offset: 0x005E66E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322981, XrefRangeEnd = 322989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Orientation> System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Orientation>>(intPtr3) : null;
			}

			// Token: 0x0601950E RID: 103694 RVA: 0x005E8520 File Offset: 0x005E6720
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0601950F RID: 103695 RVA: 0x000D39EB File Offset: 0x000D1BEB
			public _GetTargetOrientations_d__18(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008161 RID: 33121
			// (get) Token: 0x06019510 RID: 103696 RVA: 0x005E8560 File Offset: 0x005E6760
			// (set) Token: 0x06019511 RID: 103697 RVA: 0x000D39F4 File Offset: 0x000D1BF4
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17008162 RID: 33122
			// (get) Token: 0x06019512 RID: 103698 RVA: 0x005E8588 File Offset: 0x005E6788
			// (set) Token: 0x06019513 RID: 103699 RVA: 0x000D3A0F File Offset: 0x000D1C0F
			public unsafe Orientation __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008163 RID: 33123
			// (get) Token: 0x06019514 RID: 103700 RVA: 0x005E85B8 File Offset: 0x005E67B8
			// (set) Token: 0x06019515 RID: 103701 RVA: 0x000D3A2E File Offset: 0x000D1C2E
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x17008164 RID: 33124
			// (get) Token: 0x06019516 RID: 103702 RVA: 0x005E85E0 File Offset: 0x005E67E0
			// (set) Token: 0x06019517 RID: 103703 RVA: 0x000D3A49 File Offset: 0x000D1C49
			public unsafe RanchDroneSinkProgramCorral.Destination destination
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr_destination);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCorral.Destination>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr_destination), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008165 RID: 33125
			// (get) Token: 0x06019518 RID: 103704 RVA: 0x005E8610 File Offset: 0x005E6810
			// (set) Token: 0x06019519 RID: 103705 RVA: 0x000D3A68 File Offset: 0x000D1C68
			public unsafe RanchDroneSinkProgramCorral.Destination __3__destination
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___3__destination);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCorral.Destination>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramCorral._GetTargetOrientations_d__18.NativeFieldInfoPtr___3__destination), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105CA RID: 67018
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x040105CB RID: 67019
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x040105CC RID: 67020
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x040105CD RID: 67021
			private static readonly IntPtr NativeFieldInfoPtr_destination;

			// Token: 0x040105CE RID: 67022
			private static readonly IntPtr NativeFieldInfoPtr___3__destination;

			// Token: 0x040105CF RID: 67023
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040105D0 RID: 67024
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040105D1 RID: 67025
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040105D2 RID: 67026
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0;

			// Token: 0x040105D3 RID: 67027
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040105D4 RID: 67028
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040105D5 RID: 67029
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0;

			// Token: 0x040105D6 RID: 67030
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
