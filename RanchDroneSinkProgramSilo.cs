using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C32 RID: 3122
	public class RanchDroneSinkProgramSilo : RanchDroneSinkProgramSiloStorage<RanchMetadata.StorageMetadata>
	{
		// Token: 0x0601011A RID: 65818 RVA: 0x0041C0B0 File Offset: 0x0041A2B0
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSinkProgramSilo()
		{
			Il2CppClassPointerStore<RanchDroneSinkProgramSilo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSinkProgramSilo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramSilo>.NativeClassPtr);
			RanchDroneSinkProgramSilo.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSilo>.NativeClassPtr, 100694840);
			RanchDroneSinkProgramSilo.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_StorageMetadata_IdentifiableType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSilo>.NativeClassPtr, 100694841);
			RanchDroneSinkProgramSilo.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_StorageMetadata_IEnumerable_1_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSilo>.NativeClassPtr, 100694842);
		}

		// Token: 0x0601011B RID: 65819 RVA: 0x0041C11C File Offset: 0x0041A31C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 323901, RefRangeEnd = 323902, XrefRangeStart = 323898, XrefRangeEnd = 323901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSinkProgramSilo(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramSilo>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSilo.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601011C RID: 65820 RVA: 0x0041C1A0 File Offset: 0x0041A3A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323902, XrefRangeEnd = 323935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<RanchMetadata.StorageMetadata> GetSinks(IdentifiableType id, bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSilo.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_StorageMetadata_IdentifiableType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchMetadata.StorageMetadata>>(intPtr3) : null;
		}

		// Token: 0x0601011D RID: 65821 RVA: 0x0041C20C File Offset: 0x0041A40C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323935, XrefRangeEnd = 323953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<RanchMetadata.StorageMetadata> Prioritize(IEnumerable<RanchMetadata.StorageMetadata> destinations)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destinations);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramSilo.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_StorageMetadata_IEnumerable_1_StorageMetadata_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchMetadata.StorageMetadata>>(intPtr3) : null;
		}

		// Token: 0x0601011E RID: 65822 RVA: 0x0008A447 File Offset: 0x00088647
		public RanchDroneSinkProgramSilo(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A6E2 RID: 42722
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_0;

		// Token: 0x0400A6E3 RID: 42723
		private static readonly IntPtr NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_StorageMetadata_IdentifiableType_Boolean_0;

		// Token: 0x0400A6E4 RID: 42724
		private static readonly IntPtr NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_StorageMetadata_IEnumerable_1_StorageMetadata_0;

		// Token: 0x020017D4 RID: 6100
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramSilo+<>c")]
		[Serializable]
		public new sealed class __c : Object
		{
			// Token: 0x060195EB RID: 103915 RVA: 0x005EAC24 File Offset: 0x005E8E24
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramSilo>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c>.NativeClassPtr);
				RanchDroneSinkProgramSilo.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c>.NativeClassPtr, "<>9");
				RanchDroneSinkProgramSilo.__c.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c>.NativeClassPtr, "<>9__1_0");
				RanchDroneSinkProgramSilo.__c.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c>.NativeClassPtr, "<>9__2_0");
				RanchDroneSinkProgramSilo.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c>.NativeClassPtr, 100694844);
				RanchDroneSinkProgramSilo.__c.NativeMethodInfoPtr__GetSinks_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c>.NativeClassPtr, 100694845);
				RanchDroneSinkProgramSilo.__c.NativeMethodInfoPtr__Prioritize_b__2_0_Internal_Int32_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c>.NativeClassPtr, 100694846);
			}

			// Token: 0x060195EC RID: 103916 RVA: 0x005EACC8 File Offset: 0x005E8EC8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSilo.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060195ED RID: 103917 RVA: 0x005EAD04 File Offset: 0x005E8F04
			[CallerCount(0)]
			public unsafe IEnumerable<RanchMetadata.StorageMetadata> _GetSinks_b__1_0(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSilo.__c.NativeMethodInfoPtr__GetSinks_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchMetadata.StorageMetadata>>(intPtr3) : null;
			}

			// Token: 0x060195EE RID: 103918 RVA: 0x005EAD54 File Offset: 0x005E8F54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Prioritize_b__2_0(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSilo.__c.NativeMethodInfoPtr__Prioritize_b__2_0_Internal_Int32_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060195EF RID: 103919 RVA: 0x000D4169 File Offset: 0x000D2369
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081A6 RID: 33190
			// (get) Token: 0x060195F0 RID: 103920 RVA: 0x005EADA4 File Offset: 0x005E8FA4
			// (set) Token: 0x060195F1 RID: 103921 RVA: 0x000D4172 File Offset: 0x000D2372
			public unsafe static RanchDroneSinkProgramSilo.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramSilo.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramSilo.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramSilo.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081A7 RID: 33191
			// (get) Token: 0x060195F2 RID: 103922 RVA: 0x005EADCC File Offset: 0x005E8FCC
			// (set) Token: 0x060195F3 RID: 103923 RVA: 0x000D4184 File Offset: 0x000D2384
			public unsafe static Func<RanchMetadata.LandPlotMetadata, IEnumerable<RanchMetadata.StorageMetadata>> __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramSilo.__c.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.LandPlotMetadata, IEnumerable<RanchMetadata.StorageMetadata>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramSilo.__c.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081A8 RID: 33192
			// (get) Token: 0x060195F4 RID: 103924 RVA: 0x005EADF4 File Offset: 0x005E8FF4
			// (set) Token: 0x060195F5 RID: 103925 RVA: 0x000D4196 File Offset: 0x000D2396
			public unsafe static Func<RanchMetadata.StorageMetadata, int> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramSilo.__c.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.StorageMetadata, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramSilo.__c.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401064E RID: 67150
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401064F RID: 67151
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x04010650 RID: 67152
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x04010651 RID: 67153
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010652 RID: 67154
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0;

			// Token: 0x04010653 RID: 67155
			private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__2_0_Internal_Int32_StorageMetadata_0;
		}

		// Token: 0x020017D5 RID: 6101
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramSilo+<>c__DisplayClass1_0")]
		public sealed class __c__DisplayClass1_0 : Object
		{
			// Token: 0x060195F6 RID: 103926 RVA: 0x005EAE1C File Offset: 0x005E901C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass1_0()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c__DisplayClass1_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramSilo>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c__DisplayClass1_0>.NativeClassPtr);
				RanchDroneSinkProgramSilo.__c__DisplayClass1_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c__DisplayClass1_0>.NativeClassPtr, "id");
				RanchDroneSinkProgramSilo.__c__DisplayClass1_0.NativeFieldInfoPtr_overflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c__DisplayClass1_0>.NativeClassPtr, "overflow");
				RanchDroneSinkProgramSilo.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c__DisplayClass1_0>.NativeClassPtr, 100694847);
				RanchDroneSinkProgramSilo.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSinks_b__1_Internal_Boolean_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c__DisplayClass1_0>.NativeClassPtr, 100694848);
			}

			// Token: 0x060195F7 RID: 103927 RVA: 0x005EAE98 File Offset: 0x005E9098
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass1_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramSilo.__c__DisplayClass1_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSilo.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060195F8 RID: 103928 RVA: 0x005EAED4 File Offset: 0x005E90D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSinks_b__1(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramSilo.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSinks_b__1_Internal_Boolean_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060195F9 RID: 103929 RVA: 0x000D41A8 File Offset: 0x000D23A8
			public __c__DisplayClass1_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081A9 RID: 33193
			// (get) Token: 0x060195FA RID: 103930 RVA: 0x005EAF24 File Offset: 0x005E9124
			// (set) Token: 0x060195FB RID: 103931 RVA: 0x000D41B1 File Offset: 0x000D23B1
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSilo.__c__DisplayClass1_0.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSilo.__c__DisplayClass1_0.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081AA RID: 33194
			// (get) Token: 0x060195FC RID: 103932 RVA: 0x005EAF54 File Offset: 0x005E9154
			// (set) Token: 0x060195FD RID: 103933 RVA: 0x000D41D0 File Offset: 0x000D23D0
			public unsafe bool overflow
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSilo.__c__DisplayClass1_0.NativeFieldInfoPtr_overflow);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramSilo.__c__DisplayClass1_0.NativeFieldInfoPtr_overflow)) = value;
				}
			}

			// Token: 0x04010654 RID: 67156
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04010655 RID: 67157
			private static readonly IntPtr NativeFieldInfoPtr_overflow;

			// Token: 0x04010656 RID: 67158
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010657 RID: 67159
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__1_Internal_Boolean_StorageMetadata_0;
		}
	}
}
