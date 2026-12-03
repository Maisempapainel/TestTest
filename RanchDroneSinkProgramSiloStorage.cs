using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C33 RID: 3123
	public class RanchDroneSinkProgramSiloStorage<TSink> : RanchDroneSinkProgramBase<TSink> where TSink : RanchMetadata.StorageMetadata
	{
		// Token: 0x0601011F RID: 65823 RVA: 0x0041C268 File Offset: 0x0041A468
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSinkProgramSiloStorage()
		{
			Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSinkProgramSiloStorage`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSink>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeFieldInfoPtr__orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, "_orientation");
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694849);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694850);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694851);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694852);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694853);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_TSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694854);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_TSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694855);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694856);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694857);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694858);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694859);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694860);
			RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, 100694861);
		}

		// Token: 0x06010120 RID: 65824 RVA: 0x0041C3EC File Offset: 0x0041A5EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 323978, RefRangeEnd = 323980, XrefRangeStart = 323975, XrefRangeEnd = 323978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSinkProgramSiloStorage(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010121 RID: 65825 RVA: 0x0041C470 File Offset: 0x0041A670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323980, XrefRangeEnd = 323988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010122 RID: 65826 RVA: 0x0041C4AC File Offset: 0x0041A6AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323988, XrefRangeEnd = 324003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010123 RID: 65827 RVA: 0x0041C504 File Offset: 0x0041A704
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324003, XrefRangeEnd = 324005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010124 RID: 65828 RVA: 0x0041C55C File Offset: 0x0041A75C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324005, XrefRangeEnd = 324009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010125 RID: 65829 RVA: 0x0041C5A4 File Offset: 0x0041A7A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324009, XrefRangeEnd = 324011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetTargetGameObject(TSink sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TSink ptr4;
			if (!typeof(TSink).IsValueType)
			{
				TSink tsink = sink;
				if (!(tsink is string))
				{
					ref TSink ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsink as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsink as string);
				}
			}
			else
			{
				ptr4 = ref sink;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_TSink_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x06010126 RID: 65830 RVA: 0x0041C64C File Offset: 0x0041A84C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324011, XrefRangeEnd = 324016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Orientation> GetTargetOrientations(TSink sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TSink ptr4;
			if (!typeof(TSink).IsValueType)
			{
				TSink tsink = sink;
				if (!(tsink is string))
				{
					ref TSink ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsink as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsink as string);
				}
			}
			else
			{
				ptr4 = ref sink;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_TSink_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x06010127 RID: 65831 RVA: 0x0041C6F4 File Offset: 0x0041A8F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010128 RID: 65832 RVA: 0x0041C730 File Offset: 0x0041A930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324016, XrefRangeEnd = 324020, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010129 RID: 65833 RVA: 0x0041C76C File Offset: 0x0041A96C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601012A RID: 65834 RVA: 0x0041C7A8 File Offset: 0x0041A9A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324020, XrefRangeEnd = 324024, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OnAction_Deposit(bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601012B RID: 65835 RVA: 0x0041C7FC File Offset: 0x0041A9FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324024, XrefRangeEnd = 324032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IRanchDroneSinkProgram.FastForwardResponse FastForward(IdentifiableType id, bool overflow, double endTime, int maxFastForward)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxFastForward;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneSinkProgram.FastForwardResponse>(intPtr3) : null;
		}

		// Token: 0x0601012C RID: 65836 RVA: 0x0041C884 File Offset: 0x0041AA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324032, XrefRangeEnd = 324034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPathGenerationFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSiloStorage<TSink>.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601012D RID: 65837 RVA: 0x0008A450 File Offset: 0x00088650
		public RanchDroneSinkProgramSiloStorage(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005345 RID: 21317
		// (get) Token: 0x0601012E RID: 65838 RVA: 0x0041C8C0 File Offset: 0x0041AAC0
		// (set) Token: 0x0601012F RID: 65839 RVA: 0x0008A459 File Offset: 0x00088659
		public unsafe CatcherOrientation _orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>.NativeFieldInfoPtr__orientation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CatcherOrientation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>.NativeFieldInfoPtr__orientation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A6E5 RID: 42725
		private static readonly IntPtr NativeFieldInfoPtr__orientation;

		// Token: 0x0400A6E6 RID: 42726
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_0;

		// Token: 0x0400A6E7 RID: 42727
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0;

		// Token: 0x0400A6E8 RID: 42728
		private static readonly IntPtr NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0;

		// Token: 0x0400A6E9 RID: 42729
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0;

		// Token: 0x0400A6EA RID: 42730
		private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0;

		// Token: 0x0400A6EB RID: 42731
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_TSink_0;

		// Token: 0x0400A6EC RID: 42732
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_TSink_0;

		// Token: 0x0400A6ED RID: 42733
		private static readonly IntPtr NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0;

		// Token: 0x0400A6EE RID: 42734
		private static readonly IntPtr NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0;

		// Token: 0x0400A6EF RID: 42735
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0;

		// Token: 0x0400A6F0 RID: 42736
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0;

		// Token: 0x0400A6F1 RID: 42737
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0;

		// Token: 0x0400A6F2 RID: 42738
		private static readonly IntPtr NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0;

		// Token: 0x020017D6 RID: 6102
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramSiloStorage`1+<>c__DisplayClass3_0")]
		public sealed class __c__DisplayClass3_0 : Il2CppSystem.Object
		{
			// Token: 0x060195FE RID: 103934 RVA: 0x005EAF7C File Offset: 0x005E917C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass3_0()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, "<>c__DisplayClass3_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSink>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0>.NativeClassPtr);
				RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0>.NativeClassPtr, "id");
				RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0>.NativeClassPtr, 100694862);
				RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0.NativeMethodInfoPtr__GetAvailableSpace_b__0_Internal_Int32_Int32_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0>.NativeClassPtr, 100694863);
			}

			// Token: 0x060195FF RID: 103935 RVA: 0x005EB020 File Offset: 0x005E9220
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass3_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019600 RID: 103936 RVA: 0x005EB05C File Offset: 0x005E925C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323953, XrefRangeEnd = 323954, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _GetAvailableSpace_b__0(int accum, RanchMetadata.StorageMetadata d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref accum;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0.NativeMethodInfoPtr__GetAvailableSpace_b__0_Internal_Int32_Int32_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019601 RID: 103937 RVA: 0x000D41EB File Offset: 0x000D23EB
			public __c__DisplayClass3_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081AB RID: 33195
			// (get) Token: 0x06019602 RID: 103938 RVA: 0x005EB0B8 File Offset: 0x005E92B8
			// (set) Token: 0x06019603 RID: 103939 RVA: 0x000D41F4 File Offset: 0x000D23F4
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>.__c__DisplayClass3_0.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010658 RID: 67160
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04010659 RID: 67161
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401065A RID: 67162
			private static readonly IntPtr NativeMethodInfoPtr__GetAvailableSpace_b__0_Internal_Int32_Int32_StorageMetadata_0;
		}

		// Token: 0x020017D7 RID: 6103
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramSiloStorage`1+<GetTargetOrientations>d__7")]
		public sealed class _GetTargetOrientations_d__7 : Il2CppSystem.Object
		{
			// Token: 0x06019604 RID: 103940 RVA: 0x005EB0E8 File Offset: 0x005E92E8
			// Note: this type is marked as 'beforefieldinit'.
			static _GetTargetOrientations_d__7()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>>.NativeClassPtr, "<GetTargetOrientations>d__7"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSink>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr);
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, "<>1__state");
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, "<>2__current");
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, "<>l__initialThreadId");
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, "<>4__this");
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr_sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, "sink");
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___3__sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, "<>3__sink");
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, 100694864);
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, 100694865);
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, 100694866);
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, 100694867);
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, 100694868);
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, 100694869);
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, 100694870);
				RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr, 100694871);
			}

			// Token: 0x06019605 RID: 103941 RVA: 0x005EB268 File Offset: 0x005E9468
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetTargetOrientations_d__7(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019606 RID: 103942 RVA: 0x005EB2B0 File Offset: 0x005E94B0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019607 RID: 103943 RVA: 0x005EB2E4 File Offset: 0x005E94E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323954, XrefRangeEnd = 323959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170081B2 RID: 33202
			// (get) Token: 0x06019608 RID: 103944 RVA: 0x005EB320 File Offset: 0x005E9520
			public unsafe Orientation Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr3) : null;
				}
			}

			// Token: 0x06019609 RID: 103945 RVA: 0x005EB360 File Offset: 0x005E9560
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170081B3 RID: 33203
			// (get) Token: 0x0601960A RID: 103946 RVA: 0x005EB394 File Offset: 0x005E9594
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601960B RID: 103947 RVA: 0x005EB3D4 File Offset: 0x005E95D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323959, XrefRangeEnd = 323967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Orientation> System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Orientation>>(intPtr3) : null;
			}

			// Token: 0x0601960C RID: 103948 RVA: 0x005EB414 File Offset: 0x005E9614
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323967, XrefRangeEnd = 323975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0601960D RID: 103949 RVA: 0x000D4213 File Offset: 0x000D2413
			public _GetTargetOrientations_d__7(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081AC RID: 33196
			// (get) Token: 0x0601960E RID: 103950 RVA: 0x005EB454 File Offset: 0x005E9654
			// (set) Token: 0x0601960F RID: 103951 RVA: 0x000D421C File Offset: 0x000D241C
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170081AD RID: 33197
			// (get) Token: 0x06019610 RID: 103952 RVA: 0x005EB47C File Offset: 0x005E967C
			// (set) Token: 0x06019611 RID: 103953 RVA: 0x000D4237 File Offset: 0x000D2437
			public unsafe Orientation __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081AE RID: 33198
			// (get) Token: 0x06019612 RID: 103954 RVA: 0x005EB4AC File Offset: 0x005E96AC
			// (set) Token: 0x06019613 RID: 103955 RVA: 0x000D4256 File Offset: 0x000D2456
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x170081AF RID: 33199
			// (get) Token: 0x06019614 RID: 103956 RVA: 0x005EB4D4 File Offset: 0x005E96D4
			// (set) Token: 0x06019615 RID: 103957 RVA: 0x000D4271 File Offset: 0x000D2471
			public unsafe RanchDroneSinkProgramSiloStorage<TSink> __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramSiloStorage<TSink>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081B0 RID: 33200
			// (get) Token: 0x06019616 RID: 103958 RVA: 0x005EB504 File Offset: 0x005E9704
			// (set) Token: 0x06019617 RID: 103959 RVA: 0x005EB52C File Offset: 0x005E972C
			public unsafe TSink sink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr_sink);
					return IL2CPP.PointerToValueGeneric<TSink>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr_sink);
					Type typeFromHandle = typeof(TSink);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase);
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x170081B1 RID: 33201
			// (get) Token: 0x06019618 RID: 103960 RVA: 0x005EB5D4 File Offset: 0x005E97D4
			// (set) Token: 0x06019619 RID: 103961 RVA: 0x005EB5FC File Offset: 0x005E97FC
			public unsafe TSink __3__sink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___3__sink);
					return IL2CPP.PointerToValueGeneric<TSink>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSiloStorage<TSink>._GetTargetOrientations_d__7.NativeFieldInfoPtr___3__sink);
					Type typeFromHandle = typeof(TSink);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase);
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x0401065B RID: 67163
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0401065C RID: 67164
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0401065D RID: 67165
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x0401065E RID: 67166
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0401065F RID: 67167
			private static readonly IntPtr NativeFieldInfoPtr_sink;

			// Token: 0x04010660 RID: 67168
			private static readonly IntPtr NativeFieldInfoPtr___3__sink;

			// Token: 0x04010661 RID: 67169
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04010662 RID: 67170
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010663 RID: 67171
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04010664 RID: 67172
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0;

			// Token: 0x04010665 RID: 67173
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010666 RID: 67174
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04010667 RID: 67175
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0;

			// Token: 0x04010668 RID: 67176
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
