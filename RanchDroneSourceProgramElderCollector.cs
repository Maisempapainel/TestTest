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
	// Token: 0x02000C38 RID: 3128
	public class RanchDroneSourceProgramElderCollector : RanchDroneSourceProgramSiloStorage
	{
		// Token: 0x060101C3 RID: 65987 RVA: 0x0041F0C0 File Offset: 0x0041D2C0
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramElderCollector()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramElderCollector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector>.NativeClassPtr);
			RanchDroneSourceProgramElderCollector.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector>.NativeClassPtr, 100694967);
			RanchDroneSourceProgramElderCollector.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector>.NativeClassPtr, 100694968);
		}

		// Token: 0x060101C4 RID: 65988 RVA: 0x0041F118 File Offset: 0x0041D318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324874, XrefRangeEnd = 324875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramElderCollector(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramElderCollector.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101C5 RID: 65989 RVA: 0x0041F1B0 File Offset: 0x0041D3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324875, XrefRangeEnd = 324925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<RanchMetadata.StorageMetadata> GetSources(Predicate<IdentifiableType> predicate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramElderCollector.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchMetadata.StorageMetadata>>(intPtr3) : null;
		}

		// Token: 0x060101C6 RID: 65990 RVA: 0x0008A877 File Offset: 0x00088A77
		public RanchDroneSourceProgramElderCollector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A75B RID: 42843
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0;

		// Token: 0x0400A75C RID: 42844
		private static readonly IntPtr NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0;

		// Token: 0x020017E2 RID: 6114
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramElderCollector+<>c")]
		[Serializable]
		public new sealed class __c : Object
		{
			// Token: 0x06019664 RID: 104036 RVA: 0x005EC54C File Offset: 0x005EA74C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c>.NativeClassPtr);
				RanchDroneSourceProgramElderCollector.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c>.NativeClassPtr, "<>9");
				RanchDroneSourceProgramElderCollector.__c.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c>.NativeClassPtr, "<>9__1_0");
				RanchDroneSourceProgramElderCollector.__c.NativeFieldInfoPtr___9__1_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c>.NativeClassPtr, "<>9__1_2");
				RanchDroneSourceProgramElderCollector.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c>.NativeClassPtr, 100694970);
				RanchDroneSourceProgramElderCollector.__c.NativeMethodInfoPtr__GetSources_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c>.NativeClassPtr, 100694971);
				RanchDroneSourceProgramElderCollector.__c.NativeMethodInfoPtr__GetSources_b__1_2_Internal_Int32_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c>.NativeClassPtr, 100694972);
			}

			// Token: 0x06019665 RID: 104037 RVA: 0x005EC5F0 File Offset: 0x005EA7F0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramElderCollector.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019666 RID: 104038 RVA: 0x005EC62C File Offset: 0x005EA82C
			[CallerCount(0)]
			public unsafe IEnumerable<RanchMetadata.StorageMetadata> _GetSources_b__1_0(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramElderCollector.__c.NativeMethodInfoPtr__GetSources_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchMetadata.StorageMetadata>>(intPtr3) : null;
			}

			// Token: 0x06019667 RID: 104039 RVA: 0x005EC67C File Offset: 0x005EA87C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _GetSources_b__1_2(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramElderCollector.__c.NativeMethodInfoPtr__GetSources_b__1_2_Internal_Int32_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019668 RID: 104040 RVA: 0x000D4484 File Offset: 0x000D2684
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081C6 RID: 33222
			// (get) Token: 0x06019669 RID: 104041 RVA: 0x005EC6CC File Offset: 0x005EA8CC
			// (set) Token: 0x0601966A RID: 104042 RVA: 0x000D448D File Offset: 0x000D268D
			public unsafe static RanchDroneSourceProgramElderCollector.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramElderCollector.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramElderCollector.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramElderCollector.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081C7 RID: 33223
			// (get) Token: 0x0601966B RID: 104043 RVA: 0x005EC6F4 File Offset: 0x005EA8F4
			// (set) Token: 0x0601966C RID: 104044 RVA: 0x000D449F File Offset: 0x000D269F
			public unsafe static Func<RanchMetadata.LandPlotMetadata, IEnumerable<RanchMetadata.StorageMetadata>> __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramElderCollector.__c.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.LandPlotMetadata, IEnumerable<RanchMetadata.StorageMetadata>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramElderCollector.__c.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081C8 RID: 33224
			// (get) Token: 0x0601966D RID: 104045 RVA: 0x005EC71C File Offset: 0x005EA91C
			// (set) Token: 0x0601966E RID: 104046 RVA: 0x000D44B1 File Offset: 0x000D26B1
			public unsafe static Func<RanchMetadata.StorageMetadata, int> __9__1_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramElderCollector.__c.NativeFieldInfoPtr___9__1_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.StorageMetadata, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramElderCollector.__c.NativeFieldInfoPtr___9__1_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401069B RID: 67227
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401069C RID: 67228
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x0401069D RID: 67229
			private static readonly IntPtr NativeFieldInfoPtr___9__1_2;

			// Token: 0x0401069E RID: 67230
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401069F RID: 67231
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0;

			// Token: 0x040106A0 RID: 67232
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_2_Internal_Int32_StorageMetadata_0;
		}

		// Token: 0x020017E3 RID: 6115
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramElderCollector+<>c__DisplayClass1_0")]
		public sealed class __c__DisplayClass1_0 : Object
		{
			// Token: 0x0601966F RID: 104047 RVA: 0x005EC744 File Offset: 0x005EA944
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass1_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0>.NativeClassPtr);
				RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0>.NativeClassPtr, "predicate");
				RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0>.NativeClassPtr, 100694973);
				RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0>.NativeClassPtr, 100694974);
			}

			// Token: 0x06019670 RID: 104048 RVA: 0x005EC7AC File Offset: 0x005EA9AC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass1_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019671 RID: 104049 RVA: 0x005EC7E8 File Offset: 0x005EA9E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324872, XrefRangeEnd = 324874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__1(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019672 RID: 104050 RVA: 0x000D44C3 File Offset: 0x000D26C3
			public __c__DisplayClass1_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081C9 RID: 33225
			// (get) Token: 0x06019673 RID: 104051 RVA: 0x005EC838 File Offset: 0x005EAA38
			// (set) Token: 0x06019674 RID: 104052 RVA: 0x000D44CC File Offset: 0x000D26CC
			public unsafe Predicate<IdentifiableType> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramElderCollector.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106A1 RID: 67233
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x040106A2 RID: 67234
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106A3 RID: 67235
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_StorageMetadata_0;
		}
	}
}
