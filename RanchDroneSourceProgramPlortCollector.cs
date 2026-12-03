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
	// Token: 0x02000C3E RID: 3134
	public class RanchDroneSourceProgramPlortCollector : RanchDroneSourceProgramSiloStorage
	{
		// Token: 0x060101EC RID: 66028 RVA: 0x0041FEA8 File Offset: 0x0041E0A8
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramPlortCollector()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramPlortCollector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector>.NativeClassPtr);
			RanchDroneSourceProgramPlortCollector.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector>.NativeClassPtr, 100695029);
			RanchDroneSourceProgramPlortCollector.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector>.NativeClassPtr, 100695030);
		}

		// Token: 0x060101ED RID: 66029 RVA: 0x0041FF00 File Offset: 0x0041E100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325383, XrefRangeEnd = 325398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramPlortCollector(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel, IdentifiableTypeGroup plortTypeGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(plortTypeGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramPlortCollector.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101EE RID: 66030 RVA: 0x0041FFA8 File Offset: 0x0041E1A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325398, XrefRangeEnd = 325448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<RanchMetadata.StorageMetadata> GetSources(Predicate<IdentifiableType> predicate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramPlortCollector.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchMetadata.StorageMetadata>>(intPtr3) : null;
		}

		// Token: 0x060101EF RID: 66031 RVA: 0x0008A919 File Offset: 0x00088B19
		public RanchDroneSourceProgramPlortCollector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A775 RID: 42869
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IdentifiableTypeGroup_0;

		// Token: 0x0400A776 RID: 42870
		private static readonly IntPtr NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0;

		// Token: 0x020017EE RID: 6126
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramPlortCollector+<>c")]
		[Serializable]
		public new sealed class __c : Object
		{
			// Token: 0x060196DF RID: 104159 RVA: 0x005EDC38 File Offset: 0x005EBE38
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c>.NativeClassPtr);
				RanchDroneSourceProgramPlortCollector.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c>.NativeClassPtr, "<>9");
				RanchDroneSourceProgramPlortCollector.__c.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c>.NativeClassPtr, "<>9__1_0");
				RanchDroneSourceProgramPlortCollector.__c.NativeFieldInfoPtr___9__1_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c>.NativeClassPtr, "<>9__1_2");
				RanchDroneSourceProgramPlortCollector.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c>.NativeClassPtr, 100695032);
				RanchDroneSourceProgramPlortCollector.__c.NativeMethodInfoPtr__GetSources_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c>.NativeClassPtr, 100695033);
				RanchDroneSourceProgramPlortCollector.__c.NativeMethodInfoPtr__GetSources_b__1_2_Internal_Int32_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c>.NativeClassPtr, 100695034);
			}

			// Token: 0x060196E0 RID: 104160 RVA: 0x005EDCDC File Offset: 0x005EBEDC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramPlortCollector.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060196E1 RID: 104161 RVA: 0x005EDD18 File Offset: 0x005EBF18
			[CallerCount(0)]
			public unsafe IEnumerable<RanchMetadata.StorageMetadata> _GetSources_b__1_0(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramPlortCollector.__c.NativeMethodInfoPtr__GetSources_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchMetadata.StorageMetadata>>(intPtr3) : null;
			}

			// Token: 0x060196E2 RID: 104162 RVA: 0x005EDD68 File Offset: 0x005EBF68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _GetSources_b__1_2(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramPlortCollector.__c.NativeMethodInfoPtr__GetSources_b__1_2_Internal_Int32_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196E3 RID: 104163 RVA: 0x000D4823 File Offset: 0x000D2A23
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081E6 RID: 33254
			// (get) Token: 0x060196E4 RID: 104164 RVA: 0x005EDDB8 File Offset: 0x005EBFB8
			// (set) Token: 0x060196E5 RID: 104165 RVA: 0x000D482C File Offset: 0x000D2A2C
			public unsafe static RanchDroneSourceProgramPlortCollector.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramPlortCollector.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramPlortCollector.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramPlortCollector.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081E7 RID: 33255
			// (get) Token: 0x060196E6 RID: 104166 RVA: 0x005EDDE0 File Offset: 0x005EBFE0
			// (set) Token: 0x060196E7 RID: 104167 RVA: 0x000D483E File Offset: 0x000D2A3E
			public unsafe static Func<RanchMetadata.LandPlotMetadata, IEnumerable<RanchMetadata.StorageMetadata>> __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramPlortCollector.__c.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.LandPlotMetadata, IEnumerable<RanchMetadata.StorageMetadata>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramPlortCollector.__c.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081E8 RID: 33256
			// (get) Token: 0x060196E8 RID: 104168 RVA: 0x005EDE08 File Offset: 0x005EC008
			// (set) Token: 0x060196E9 RID: 104169 RVA: 0x000D4850 File Offset: 0x000D2A50
			public unsafe static Func<RanchMetadata.StorageMetadata, int> __9__1_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramPlortCollector.__c.NativeFieldInfoPtr___9__1_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.StorageMetadata, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramPlortCollector.__c.NativeFieldInfoPtr___9__1_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106DE RID: 67294
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040106DF RID: 67295
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x040106E0 RID: 67296
			private static readonly IntPtr NativeFieldInfoPtr___9__1_2;

			// Token: 0x040106E1 RID: 67297
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106E2 RID: 67298
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0;

			// Token: 0x040106E3 RID: 67299
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_2_Internal_Int32_StorageMetadata_0;
		}

		// Token: 0x020017EF RID: 6127
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramPlortCollector+<>c__DisplayClass0_0")]
		public sealed class __c__DisplayClass0_0 : Object
		{
			// Token: 0x060196EA RID: 104170 RVA: 0x005EDE30 File Offset: 0x005EC030
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass0_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0>.NativeClassPtr);
				RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0.NativeFieldInfoPtr_plortTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0>.NativeClassPtr, "plortTypeGroup");
				RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0>.NativeClassPtr, 100695035);
				RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0>.NativeClassPtr, 100695036);
			}

			// Token: 0x060196EB RID: 104171 RVA: 0x005EDE98 File Offset: 0x005EC098
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass0_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060196EC RID: 104172 RVA: 0x005EDED4 File Offset: 0x005EC0D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196ED RID: 104173 RVA: 0x000D4862 File Offset: 0x000D2A62
			public __c__DisplayClass0_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081E9 RID: 33257
			// (get) Token: 0x060196EE RID: 104174 RVA: 0x005EDF24 File Offset: 0x005EC124
			// (set) Token: 0x060196EF RID: 104175 RVA: 0x000D486B File Offset: 0x000D2A6B
			public unsafe IdentifiableTypeGroup plortTypeGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0.NativeFieldInfoPtr_plortTypeGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramPlortCollector.__c__DisplayClass0_0.NativeFieldInfoPtr_plortTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106E4 RID: 67300
			private static readonly IntPtr NativeFieldInfoPtr_plortTypeGroup;

			// Token: 0x040106E5 RID: 67301
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106E6 RID: 67302
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}

		// Token: 0x020017F0 RID: 6128
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramPlortCollector+<>c__DisplayClass1_0")]
		public sealed class __c__DisplayClass1_0 : Object
		{
			// Token: 0x060196F0 RID: 104176 RVA: 0x005EDF54 File Offset: 0x005EC154
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass1_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0>.NativeClassPtr);
				RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0>.NativeClassPtr, "predicate");
				RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0>.NativeClassPtr, 100695037);
				RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0>.NativeClassPtr, 100695038);
			}

			// Token: 0x060196F1 RID: 104177 RVA: 0x005EDFBC File Offset: 0x005EC1BC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass1_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060196F2 RID: 104178 RVA: 0x005EDFF8 File Offset: 0x005EC1F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__1(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196F3 RID: 104179 RVA: 0x000D488A File Offset: 0x000D2A8A
			public __c__DisplayClass1_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081EA RID: 33258
			// (get) Token: 0x060196F4 RID: 104180 RVA: 0x005EE048 File Offset: 0x005EC248
			// (set) Token: 0x060196F5 RID: 104181 RVA: 0x000D4893 File Offset: 0x000D2A93
			public unsafe Predicate<IdentifiableType> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramPlortCollector.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106E7 RID: 67303
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x040106E8 RID: 67304
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106E9 RID: 67305
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_StorageMetadata_0;
		}
	}
}
