using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C2E RID: 3118
	public class RanchDroneSinkProgramFeeder : RanchDroneSinkProgramSiloStorage<RanchDroneSinkProgramFeeder.Destination>
	{
		// Token: 0x060100CF RID: 65743 RVA: 0x0041A84C File Offset: 0x00418A4C
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSinkProgramFeeder()
		{
			Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSinkProgramFeeder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr);
			RanchDroneSinkProgramFeeder.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr, 100694714);
			RanchDroneSinkProgramFeeder.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_Destination_IdentifiableType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr, 100694715);
			RanchDroneSinkProgramFeeder.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_Destination_IEnumerable_1_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr, 100694716);
		}

		// Token: 0x060100D0 RID: 65744 RVA: 0x0041A8B8 File Offset: 0x00418AB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 323251, RefRangeEnd = 323252, XrefRangeStart = 323234, XrefRangeEnd = 323251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSinkProgramFeeder(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, IdentifiableTypeGroup foodTypeGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(foodTypeGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100D1 RID: 65745 RVA: 0x0041A950 File Offset: 0x00418B50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323252, XrefRangeEnd = 323285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<RanchDroneSinkProgramFeeder.Destination> GetSinks(IdentifiableType id, bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramFeeder.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_Destination_IdentifiableType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchDroneSinkProgramFeeder.Destination>>(intPtr3) : null;
		}

		// Token: 0x060100D2 RID: 65746 RVA: 0x0041A9BC File Offset: 0x00418BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323285, XrefRangeEnd = 323307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<RanchDroneSinkProgramFeeder.Destination> Prioritize(IEnumerable<RanchDroneSinkProgramFeeder.Destination> destinations)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destinations);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramFeeder.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_Destination_IEnumerable_1_Destination_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchDroneSinkProgramFeeder.Destination>>(intPtr3) : null;
		}

		// Token: 0x060100D3 RID: 65747 RVA: 0x0008A310 File Offset: 0x00088510
		public RanchDroneSinkProgramFeeder(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A6A8 RID: 42664
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_IdentifiableTypeGroup_0;

		// Token: 0x0400A6A9 RID: 42665
		private static readonly IntPtr NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_Destination_IdentifiableType_Boolean_0;

		// Token: 0x0400A6AA RID: 42666
		private static readonly IntPtr NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_Destination_IEnumerable_1_Destination_0;

		// Token: 0x020017C2 RID: 6082
		public class Destination : RanchMetadata.StorageMetadata
		{
			// Token: 0x0601951A RID: 103706 RVA: 0x005E8640 File Offset: 0x005E6840
			// Note: this type is marked as 'beforefieldinit'.
			static Destination()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr, "Destination");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination>.NativeClassPtr);
				RanchDroneSinkProgramFeeder.Destination.NativeFieldInfoPtr_corral = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination>.NativeClassPtr, "corral");
				RanchDroneSinkProgramFeeder.Destination.NativeFieldInfoPtr_seeded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination>.NativeClassPtr, "seeded");
				RanchDroneSinkProgramFeeder.Destination.NativeMethodInfoPtr__ctor_Public_Void_StorageMetadata_LandPlotMetadata_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination>.NativeClassPtr, 100694717);
			}

			// Token: 0x0601951B RID: 103707 RVA: 0x005E86A8 File Offset: 0x005E68A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323181, XrefRangeEnd = 323192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Destination(RanchMetadata.StorageMetadata storage, RanchMetadata.LandPlotMetadata metadata, IdentifiableType id) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(storage);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(metadata);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.Destination.NativeMethodInfoPtr__ctor_Public_Void_StorageMetadata_LandPlotMetadata_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601951C RID: 103708 RVA: 0x000D3A87 File Offset: 0x000D1C87
			public Destination(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008168 RID: 33128
			// (get) Token: 0x0601951D RID: 103709 RVA: 0x005E8718 File Offset: 0x005E6918
			// (set) Token: 0x0601951E RID: 103710 RVA: 0x000D3A90 File Offset: 0x000D1C90
			public unsafe RanchDroneSinkProgramCorral.Destination corral
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.Destination.NativeFieldInfoPtr_corral);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramCorral.Destination>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.Destination.NativeFieldInfoPtr_corral), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008169 RID: 33129
			// (get) Token: 0x0601951F RID: 103711 RVA: 0x005E8748 File Offset: 0x005E6948
			// (set) Token: 0x06019520 RID: 103712 RVA: 0x000D3AAF File Offset: 0x000D1CAF
			public unsafe bool seeded
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.Destination.NativeFieldInfoPtr_seeded);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.Destination.NativeFieldInfoPtr_seeded)) = value;
				}
			}

			// Token: 0x040105D7 RID: 67031
			private static readonly IntPtr NativeFieldInfoPtr_corral;

			// Token: 0x040105D8 RID: 67032
			private static readonly IntPtr NativeFieldInfoPtr_seeded;

			// Token: 0x040105D9 RID: 67033
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StorageMetadata_LandPlotMetadata_IdentifiableType_0;

			// Token: 0x020019CC RID: 6604
			public class Comparer : SRComparer<RanchDroneSinkProgramFeeder.Destination>
			{
				// Token: 0x0601A7FE RID: 108542 RVA: 0x0061F9C4 File Offset: 0x0061DBC4
				// Note: this type is marked as 'beforefieldinit'.
				static Comparer()
				{
					Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination>.NativeClassPtr, "Comparer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer>.NativeClassPtr);
					RanchDroneSinkProgramFeeder.Destination.Comparer.NativeFieldInfoPtr_Default = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer>.NativeClassPtr, "Default");
					RanchDroneSinkProgramFeeder.Destination.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer>.NativeClassPtr, 100694718);
				}

				// Token: 0x0601A7FF RID: 108543 RVA: 0x0061FA18 File Offset: 0x0061DC18
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323178, XrefRangeEnd = 323181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Comparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.Destination.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A800 RID: 108544 RVA: 0x000DD0C9 File Offset: 0x000DB2C9
				public Comparer(IntPtr pointer) : base(pointer)
				{
				}

				// Token: 0x170086A1 RID: 34465
				// (get) Token: 0x0601A801 RID: 108545 RVA: 0x0061FA54 File Offset: 0x0061DC54
				// (set) Token: 0x0601A802 RID: 108546 RVA: 0x000DD0D2 File Offset: 0x000DB2D2
				public new unsafe static Comparer<RanchDroneSinkProgramFeeder.Destination> Default
				{
					get
					{
						IntPtr intPtr;
						IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramFeeder.Destination.Comparer.NativeFieldInfoPtr_Default, (void*)(&intPtr));
						IntPtr intPtr2 = intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparer<RanchDroneSinkProgramFeeder.Destination>>(intPtr2) : null;
					}
					set
					{
						IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramFeeder.Destination.Comparer.NativeFieldInfoPtr_Default, IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04011186 RID: 70022
				private static readonly IntPtr NativeFieldInfoPtr_Default;

				// Token: 0x04011187 RID: 70023
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

				// Token: 0x020019D3 RID: 6611
				[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramFeeder+Destination+Comparer+<>c")]
				[Serializable]
				public sealed class __c : Object
				{
					// Token: 0x0601A84E RID: 108622 RVA: 0x00620958 File Offset: 0x0061EB58
					// Note: this type is marked as 'beforefieldinit'.
					static __c()
					{
						Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer>.NativeClassPtr, "<>c");
						IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer.__c>.NativeClassPtr);
						RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer.__c>.NativeClassPtr, "<>9");
						RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer.__c>.NativeClassPtr, 100694721);
						RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_0_Internal_Boolean_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer.__c>.NativeClassPtr, 100694722);
						RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_1_Internal_Int32_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer.__c>.NativeClassPtr, 100694723);
						RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_2_Internal_Boolean_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer.__c>.NativeClassPtr, 100694724);
						RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_3_Internal_Int32_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer.__c>.NativeClassPtr, 100694725);
					}

					// Token: 0x0601A84F RID: 108623 RVA: 0x006209FC File Offset: 0x0061EBFC
					[CallerCount(3616)]
					[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.Destination.Comparer.__c>.NativeClassPtr))
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}

					// Token: 0x0601A850 RID: 108624 RVA: 0x00620A38 File Offset: 0x0061EC38
					[CallerCount(0)]
					public unsafe bool __cctor_b__2_0(RanchDroneSinkProgramFeeder.Destination m)
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_0_Internal_Boolean_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}

					// Token: 0x0601A851 RID: 108625 RVA: 0x00620A88 File Offset: 0x0061EC88
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323176, XrefRangeEnd = 323178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					public unsafe int __cctor_b__2_1(RanchDroneSinkProgramFeeder.Destination m)
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_1_Internal_Int32_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}

					// Token: 0x0601A852 RID: 108626 RVA: 0x00620AD8 File Offset: 0x0061ECD8
					[CallerCount(0)]
					public unsafe bool __cctor_b__2_2(RanchDroneSinkProgramFeeder.Destination m)
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_2_Internal_Boolean_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}

					// Token: 0x0601A853 RID: 108627 RVA: 0x00620B28 File Offset: 0x0061ED28
					[CallerCount(0)]
					public unsafe int __cctor_b__2_3(RanchDroneSinkProgramFeeder.Destination m)
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeMethodInfoPtr___cctor_b__2_3_Internal_Int32_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}

					// Token: 0x0601A854 RID: 108628 RVA: 0x000DD2F2 File Offset: 0x000DB4F2
					public __c(IntPtr pointer) : base(pointer)
					{
					}

					// Token: 0x170086B8 RID: 34488
					// (get) Token: 0x0601A855 RID: 108629 RVA: 0x00620B78 File Offset: 0x0061ED78
					// (set) Token: 0x0601A856 RID: 108630 RVA: 0x000DD2FB File Offset: 0x000DB4FB
					public unsafe static RanchDroneSinkProgramFeeder.Destination.Comparer.__c __9
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
							IntPtr intPtr2 = intPtr;
							return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramFeeder.Destination.Comparer.__c>(intPtr2) : null;
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramFeeder.Destination.Comparer.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
						}
					}

					// Token: 0x040111B7 RID: 70071
					private static readonly IntPtr NativeFieldInfoPtr___9;

					// Token: 0x040111B8 RID: 70072
					private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

					// Token: 0x040111B9 RID: 70073
					private static readonly IntPtr NativeMethodInfoPtr___cctor_b__2_0_Internal_Boolean_Destination_0;

					// Token: 0x040111BA RID: 70074
					private static readonly IntPtr NativeMethodInfoPtr___cctor_b__2_1_Internal_Int32_Destination_0;

					// Token: 0x040111BB RID: 70075
					private static readonly IntPtr NativeMethodInfoPtr___cctor_b__2_2_Internal_Boolean_Destination_0;

					// Token: 0x040111BC RID: 70076
					private static readonly IntPtr NativeMethodInfoPtr___cctor_b__2_3_Internal_Int32_Destination_0;
				}
			}
		}

		// Token: 0x020017C3 RID: 6083
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramFeeder+<>c")]
		[Serializable]
		public new sealed class __c : Object
		{
			// Token: 0x06019521 RID: 103713 RVA: 0x005E8770 File Offset: 0x005E6970
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c>.NativeClassPtr);
				RanchDroneSinkProgramFeeder.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c>.NativeClassPtr, "<>9");
				RanchDroneSinkProgramFeeder.__c.NativeFieldInfoPtr___9__1_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c>.NativeClassPtr, "<>9__1_1");
				RanchDroneSinkProgramFeeder.__c.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c>.NativeClassPtr, "<>9__2_0");
				RanchDroneSinkProgramFeeder.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c>.NativeClassPtr, 100694727);
				RanchDroneSinkProgramFeeder.__c.NativeMethodInfoPtr__GetSinks_b__1_1_Internal_Boolean_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c>.NativeClassPtr, 100694728);
				RanchDroneSinkProgramFeeder.__c.NativeMethodInfoPtr__Prioritize_b__2_0_Internal_Destination_Destination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c>.NativeClassPtr, 100694729);
			}

			// Token: 0x06019522 RID: 103714 RVA: 0x005E8814 File Offset: 0x005E6A14
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019523 RID: 103715 RVA: 0x005E8850 File Offset: 0x005E6A50
			[CallerCount(0)]
			public unsafe bool _GetSinks_b__1_1(RanchDroneSinkProgramFeeder.Destination m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.__c.NativeMethodInfoPtr__GetSinks_b__1_1_Internal_Boolean_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019524 RID: 103716 RVA: 0x005E88A0 File Offset: 0x005E6AA0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RanchDroneSinkProgramFeeder.Destination _Prioritize_b__2_0(RanchDroneSinkProgramFeeder.Destination d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.__c.NativeMethodInfoPtr__Prioritize_b__2_0_Internal_Destination_Destination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramFeeder.Destination>(intPtr3) : null;
			}

			// Token: 0x06019525 RID: 103717 RVA: 0x000D3ACA File Offset: 0x000D1CCA
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700816A RID: 33130
			// (get) Token: 0x06019526 RID: 103718 RVA: 0x005E88F0 File Offset: 0x005E6AF0
			// (set) Token: 0x06019527 RID: 103719 RVA: 0x000D3AD3 File Offset: 0x000D1CD3
			public unsafe static RanchDroneSinkProgramFeeder.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramFeeder.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramFeeder.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramFeeder.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700816B RID: 33131
			// (get) Token: 0x06019528 RID: 103720 RVA: 0x005E8918 File Offset: 0x005E6B18
			// (set) Token: 0x06019529 RID: 103721 RVA: 0x000D3AE5 File Offset: 0x000D1CE5
			public unsafe static Func<RanchDroneSinkProgramFeeder.Destination, bool> __9__1_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramFeeder.__c.NativeFieldInfoPtr___9__1_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchDroneSinkProgramFeeder.Destination, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramFeeder.__c.NativeFieldInfoPtr___9__1_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700816C RID: 33132
			// (get) Token: 0x0601952A RID: 103722 RVA: 0x005E8940 File Offset: 0x005E6B40
			// (set) Token: 0x0601952B RID: 103723 RVA: 0x000D3AF7 File Offset: 0x000D1CF7
			public unsafe static Func<RanchDroneSinkProgramFeeder.Destination, RanchDroneSinkProgramFeeder.Destination> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramFeeder.__c.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchDroneSinkProgramFeeder.Destination, RanchDroneSinkProgramFeeder.Destination>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramFeeder.__c.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105DA RID: 67034
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040105DB RID: 67035
			private static readonly IntPtr NativeFieldInfoPtr___9__1_1;

			// Token: 0x040105DC RID: 67036
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x040105DD RID: 67037
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040105DE RID: 67038
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__1_1_Internal_Boolean_Destination_0;

			// Token: 0x040105DF RID: 67039
			private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__2_0_Internal_Destination_Destination_0;
		}

		// Token: 0x020017C4 RID: 6084
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramFeeder+<>c__DisplayClass0_0")]
		public sealed class __c__DisplayClass0_0 : Object
		{
			// Token: 0x0601952C RID: 103724 RVA: 0x005E8968 File Offset: 0x005E6B68
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass0_0()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass0_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass0_0>.NativeClassPtr);
				RanchDroneSinkProgramFeeder.__c__DisplayClass0_0.NativeFieldInfoPtr_foodTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass0_0>.NativeClassPtr, "foodTypeGroup");
				RanchDroneSinkProgramFeeder.__c__DisplayClass0_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass0_0>.NativeClassPtr, 100694730);
				RanchDroneSinkProgramFeeder.__c__DisplayClass0_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass0_0>.NativeClassPtr, 100694731);
			}

			// Token: 0x0601952D RID: 103725 RVA: 0x005E89D0 File Offset: 0x005E6BD0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass0_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass0_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.__c__DisplayClass0_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601952E RID: 103726 RVA: 0x005E8A0C File Offset: 0x005E6C0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.__c__DisplayClass0_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601952F RID: 103727 RVA: 0x000D3B09 File Offset: 0x000D1D09
			public __c__DisplayClass0_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700816D RID: 33133
			// (get) Token: 0x06019530 RID: 103728 RVA: 0x005E8A5C File Offset: 0x005E6C5C
			// (set) Token: 0x06019531 RID: 103729 RVA: 0x000D3B12 File Offset: 0x000D1D12
			public unsafe IdentifiableTypeGroup foodTypeGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass0_0.NativeFieldInfoPtr_foodTypeGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass0_0.NativeFieldInfoPtr_foodTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105E0 RID: 67040
			private static readonly IntPtr NativeFieldInfoPtr_foodTypeGroup;

			// Token: 0x040105E1 RID: 67041
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040105E2 RID: 67042
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}

		// Token: 0x020017C5 RID: 6085
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramFeeder+<>c__DisplayClass1_0")]
		public sealed class __c__DisplayClass1_0 : Object
		{
			// Token: 0x06019532 RID: 103730 RVA: 0x005E8A8C File Offset: 0x005E6C8C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass1_0()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_0>.NativeClassPtr);
				RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_0>.NativeClassPtr, "id");
				RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeFieldInfoPtr_overflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_0>.NativeClassPtr, "overflow");
				RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeFieldInfoPtr___9__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_0>.NativeClassPtr, "<>9__2");
				RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_0>.NativeClassPtr, 100694732);
				RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSinks_b__0_Internal_IEnumerable_1_Destination_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_0>.NativeClassPtr, 100694733);
				RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSinks_b__2_Internal_Boolean_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_0>.NativeClassPtr, 100694734);
			}

			// Token: 0x06019533 RID: 103731 RVA: 0x005E8B30 File Offset: 0x005E6D30
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass1_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019534 RID: 103732 RVA: 0x005E8B6C File Offset: 0x005E6D6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323192, XrefRangeEnd = 323218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<RanchDroneSinkProgramFeeder.Destination> _GetSinks_b__0(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSinks_b__0_Internal_IEnumerable_1_Destination_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchDroneSinkProgramFeeder.Destination>>(intPtr3) : null;
			}

			// Token: 0x06019535 RID: 103733 RVA: 0x005E8BBC File Offset: 0x005E6DBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323218, XrefRangeEnd = 323220, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSinks_b__2(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSinks_b__2_Internal_Boolean_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019536 RID: 103734 RVA: 0x000D3B31 File Offset: 0x000D1D31
			public __c__DisplayClass1_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700816E RID: 33134
			// (get) Token: 0x06019537 RID: 103735 RVA: 0x005E8C0C File Offset: 0x005E6E0C
			// (set) Token: 0x06019538 RID: 103736 RVA: 0x000D3B3A File Offset: 0x000D1D3A
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700816F RID: 33135
			// (get) Token: 0x06019539 RID: 103737 RVA: 0x005E8C3C File Offset: 0x005E6E3C
			// (set) Token: 0x0601953A RID: 103738 RVA: 0x000D3B59 File Offset: 0x000D1D59
			public unsafe bool overflow
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeFieldInfoPtr_overflow);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeFieldInfoPtr_overflow)) = value;
				}
			}

			// Token: 0x17008170 RID: 33136
			// (get) Token: 0x0601953B RID: 103739 RVA: 0x005E8C64 File Offset: 0x005E6E64
			// (set) Token: 0x0601953C RID: 103740 RVA: 0x000D3B74 File Offset: 0x000D1D74
			public unsafe Func<RanchMetadata.StorageMetadata, bool> __9__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeFieldInfoPtr___9__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.StorageMetadata, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass1_0.NativeFieldInfoPtr___9__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105E3 RID: 67043
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x040105E4 RID: 67044
			private static readonly IntPtr NativeFieldInfoPtr_overflow;

			// Token: 0x040105E5 RID: 67045
			private static readonly IntPtr NativeFieldInfoPtr___9__2;

			// Token: 0x040105E6 RID: 67046
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040105E7 RID: 67047
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__0_Internal_IEnumerable_1_Destination_LandPlotMetadata_0;

			// Token: 0x040105E8 RID: 67048
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__2_Internal_Boolean_StorageMetadata_0;
		}

		// Token: 0x020017C6 RID: 6086
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramFeeder+<>c__DisplayClass1_1")]
		public sealed class __c__DisplayClass1_1 : Object
		{
			// Token: 0x0601953D RID: 103741 RVA: 0x005E8C94 File Offset: 0x005E6E94
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass1_1()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder>.NativeClassPtr, "<>c__DisplayClass1_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_1>.NativeClassPtr);
				RanchDroneSinkProgramFeeder.__c__DisplayClass1_1.NativeFieldInfoPtr_m = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_1>.NativeClassPtr, "m");
				RanchDroneSinkProgramFeeder.__c__DisplayClass1_1.NativeFieldInfoPtr_field_Public___c__DisplayClass1_0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_1>.NativeClassPtr, "CS$<>8__locals1");
				RanchDroneSinkProgramFeeder.__c__DisplayClass1_1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_1>.NativeClassPtr, 100694735);
				RanchDroneSinkProgramFeeder.__c__DisplayClass1_1.NativeMethodInfoPtr__GetSinks_b__3_Internal_Destination_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_1>.NativeClassPtr, 100694736);
			}

			// Token: 0x0601953E RID: 103742 RVA: 0x005E8D10 File Offset: 0x005E6F10
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass1_1() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramFeeder.__c__DisplayClass1_1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.__c__DisplayClass1_1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601953F RID: 103743 RVA: 0x005E8D4C File Offset: 0x005E6F4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323220, XrefRangeEnd = 323234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RanchDroneSinkProgramFeeder.Destination _GetSinks_b__3(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramFeeder.__c__DisplayClass1_1.NativeMethodInfoPtr__GetSinks_b__3_Internal_Destination_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramFeeder.Destination>(intPtr3) : null;
			}

			// Token: 0x06019540 RID: 103744 RVA: 0x000D3B93 File Offset: 0x000D1D93
			public __c__DisplayClass1_1(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008171 RID: 33137
			// (get) Token: 0x06019541 RID: 103745 RVA: 0x005E8D9C File Offset: 0x005E6F9C
			// (set) Token: 0x06019542 RID: 103746 RVA: 0x000D3B9C File Offset: 0x000D1D9C
			public unsafe RanchMetadata.LandPlotMetadata m
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass1_1.NativeFieldInfoPtr_m);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata.LandPlotMetadata>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass1_1.NativeFieldInfoPtr_m), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008172 RID: 33138
			// (get) Token: 0x06019543 RID: 103747 RVA: 0x005E8DCC File Offset: 0x005E6FCC
			// (set) Token: 0x06019544 RID: 103748 RVA: 0x000D3BBB File Offset: 0x000D1DBB
			public unsafe RanchDroneSinkProgramFeeder.__c__DisplayClass1_0 field_Public___c__DisplayClass1_0_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass1_1.NativeFieldInfoPtr_field_Public___c__DisplayClass1_0_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramFeeder.__c__DisplayClass1_0>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramFeeder.__c__DisplayClass1_1.NativeFieldInfoPtr_field_Public___c__DisplayClass1_0_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040105E9 RID: 67049
			private static readonly IntPtr NativeFieldInfoPtr_m;

			// Token: 0x040105EA RID: 67050
			private static readonly IntPtr NativeFieldInfoPtr_field_Public___c__DisplayClass1_0_0;

			// Token: 0x040105EB RID: 67051
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040105EC RID: 67052
			private static readonly IntPtr NativeMethodInfoPtr__GetSinks_b__3_Internal_Destination_StorageMetadata_0;
		}
	}
}
