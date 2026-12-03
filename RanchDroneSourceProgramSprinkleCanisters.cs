using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C42 RID: 3138
	public class RanchDroneSourceProgramSprinkleCanisters : RanchDroneSourceProgramSiloStorage
	{
		// Token: 0x06010210 RID: 66064 RVA: 0x004209C8 File Offset: 0x0041EBC8
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramSprinkleCanisters()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramSprinkleCanisters");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters>.NativeClassPtr);
			RanchDroneSourceProgramSprinkleCanisters.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters>.NativeClassPtr, 100695079);
			RanchDroneSourceProgramSprinkleCanisters.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters>.NativeClassPtr, 100695080);
		}

		// Token: 0x06010211 RID: 66065 RVA: 0x00420A20 File Offset: 0x0041EC20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325643, XrefRangeEnd = 325658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramSprinkleCanisters(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel, IdentifiableType sprinkleType) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprinkleType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSprinkleCanisters.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010212 RID: 66066 RVA: 0x00420AC8 File Offset: 0x0041ECC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325658, XrefRangeEnd = 325683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<RanchMetadata.StorageMetadata> GetSources(Predicate<IdentifiableType> predicate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSprinkleCanisters.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchMetadata.StorageMetadata>>(intPtr3) : null;
		}

		// Token: 0x06010213 RID: 66067 RVA: 0x0008A992 File Offset: 0x00088B92
		public RanchDroneSourceProgramSprinkleCanisters(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A78E RID: 42894
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IdentifiableType_0;

		// Token: 0x0400A78F RID: 42895
		private static readonly IntPtr NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0;

		// Token: 0x020017F6 RID: 6134
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramSprinkleCanisters+<>c__DisplayClass0_0")]
		public sealed class __c__DisplayClass0_0 : Object
		{
			// Token: 0x0601972E RID: 104238 RVA: 0x005EEAF0 File Offset: 0x005ECCF0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass0_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0>.NativeClassPtr);
				RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0.NativeFieldInfoPtr_sprinkleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0>.NativeClassPtr, "sprinkleType");
				RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0>.NativeClassPtr, 100695081);
				RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0>.NativeClassPtr, 100695082);
			}

			// Token: 0x0601972F RID: 104239 RVA: 0x005EEB58 File Offset: 0x005ECD58
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass0_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019730 RID: 104240 RVA: 0x005EEB94 File Offset: 0x005ECD94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019731 RID: 104241 RVA: 0x000D4A3B File Offset: 0x000D2C3B
			public __c__DisplayClass0_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081FB RID: 33275
			// (get) Token: 0x06019732 RID: 104242 RVA: 0x005EEBE4 File Offset: 0x005ECDE4
			// (set) Token: 0x06019733 RID: 104243 RVA: 0x000D4A44 File Offset: 0x000D2C44
			public unsafe IdentifiableType sprinkleType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0.NativeFieldInfoPtr_sprinkleType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass0_0.NativeFieldInfoPtr_sprinkleType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401070A RID: 67338
			private static readonly IntPtr NativeFieldInfoPtr_sprinkleType;

			// Token: 0x0401070B RID: 67339
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401070C RID: 67340
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}

		// Token: 0x020017F7 RID: 6135
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramSprinkleCanisters+<>c__DisplayClass1_0")]
		public sealed class __c__DisplayClass1_0 : Object
		{
			// Token: 0x06019734 RID: 104244 RVA: 0x005EEC14 File Offset: 0x005ECE14
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass1_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0>.NativeClassPtr);
				RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0>.NativeClassPtr, "predicate");
				RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0>.NativeClassPtr, "<>4__this");
				RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0>.NativeClassPtr, 100695083);
				RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSources_b__0_Internal_Boolean_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0>.NativeClassPtr, 100695084);
				RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Single_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0>.NativeClassPtr, 100695085);
			}

			// Token: 0x06019735 RID: 104245 RVA: 0x005EECA4 File Offset: 0x005ECEA4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass1_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019736 RID: 104246 RVA: 0x005EECE0 File Offset: 0x005ECEE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__0(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSources_b__0_Internal_Boolean_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019737 RID: 104247 RVA: 0x005EED30 File Offset: 0x005ECF30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325640, XrefRangeEnd = 325643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _GetSources_b__1(RanchMetadata.StorageMetadata i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Single_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019738 RID: 104248 RVA: 0x000D4A63 File Offset: 0x000D2C63
			public __c__DisplayClass1_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081FC RID: 33276
			// (get) Token: 0x06019739 RID: 104249 RVA: 0x005EED80 File Offset: 0x005ECF80
			// (set) Token: 0x0601973A RID: 104250 RVA: 0x000D4A6C File Offset: 0x000D2C6C
			public unsafe Predicate<IdentifiableType> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081FD RID: 33277
			// (get) Token: 0x0601973B RID: 104251 RVA: 0x005EEDB0 File Offset: 0x005ECFB0
			// (set) Token: 0x0601973C RID: 104252 RVA: 0x000D4A8B File Offset: 0x000D2C8B
			public unsafe RanchDroneSourceProgramSprinkleCanisters __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramSprinkleCanisters>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSprinkleCanisters.__c__DisplayClass1_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401070D RID: 67341
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x0401070E RID: 67342
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0401070F RID: 67343
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010710 RID: 67344
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__0_Internal_Boolean_StorageMetadata_0;

			// Token: 0x04010711 RID: 67345
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_Internal_Single_StorageMetadata_0;
		}
	}
}
