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
	// Token: 0x02000C40 RID: 3136
	public class RanchDroneSourceProgramSilo : RanchDroneSourceProgramSiloStorage
	{
		// Token: 0x060101F5 RID: 66037 RVA: 0x004201D0 File Offset: 0x0041E3D0
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramSilo()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramSilo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramSilo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramSilo>.NativeClassPtr);
			RanchDroneSourceProgramSilo.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSilo>.NativeClassPtr, 100695044);
			RanchDroneSourceProgramSilo.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSilo>.NativeClassPtr, 100695045);
		}

		// Token: 0x060101F6 RID: 66038 RVA: 0x00420228 File Offset: 0x0041E428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramSilo(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramSilo>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSilo.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101F7 RID: 66039 RVA: 0x004202C0 File Offset: 0x0041E4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325465, XrefRangeEnd = 325515, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<RanchMetadata.StorageMetadata> GetSources(Predicate<IdentifiableType> predicate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramSilo.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchMetadata.StorageMetadata>>(intPtr3) : null;
		}

		// Token: 0x060101F8 RID: 66040 RVA: 0x0008A92B File Offset: 0x00088B2B
		public RanchDroneSourceProgramSilo(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A77A RID: 42874
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_0;

		// Token: 0x0400A77B RID: 42875
		private static readonly IntPtr NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_StorageMetadata_Predicate_1_IdentifiableType_0;

		// Token: 0x020017F2 RID: 6130
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramSilo+<>c")]
		[Serializable]
		public new sealed class __c : Object
		{
			// Token: 0x060196FC RID: 104188 RVA: 0x005EE19C File Offset: 0x005EC39C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramSilo>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c>.NativeClassPtr);
				RanchDroneSourceProgramSilo.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c>.NativeClassPtr, "<>9");
				RanchDroneSourceProgramSilo.__c.NativeFieldInfoPtr___9__1_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c>.NativeClassPtr, "<>9__1_0");
				RanchDroneSourceProgramSilo.__c.NativeFieldInfoPtr___9__1_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c>.NativeClassPtr, "<>9__1_2");
				RanchDroneSourceProgramSilo.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c>.NativeClassPtr, 100695047);
				RanchDroneSourceProgramSilo.__c.NativeMethodInfoPtr__GetSources_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c>.NativeClassPtr, 100695048);
				RanchDroneSourceProgramSilo.__c.NativeMethodInfoPtr__GetSources_b__1_2_Internal_Int32_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c>.NativeClassPtr, 100695049);
			}

			// Token: 0x060196FD RID: 104189 RVA: 0x005EE240 File Offset: 0x005EC440
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSilo.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060196FE RID: 104190 RVA: 0x005EE27C File Offset: 0x005EC47C
			[CallerCount(0)]
			public unsafe IEnumerable<RanchMetadata.StorageMetadata> _GetSources_b__1_0(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSilo.__c.NativeMethodInfoPtr__GetSources_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchMetadata.StorageMetadata>>(intPtr3) : null;
			}

			// Token: 0x060196FF RID: 104191 RVA: 0x005EE2CC File Offset: 0x005EC4CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _GetSources_b__1_2(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSilo.__c.NativeMethodInfoPtr__GetSources_b__1_2_Internal_Int32_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019700 RID: 104192 RVA: 0x000D48DA File Offset: 0x000D2ADA
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081EC RID: 33260
			// (get) Token: 0x06019701 RID: 104193 RVA: 0x005EE31C File Offset: 0x005EC51C
			// (set) Token: 0x06019702 RID: 104194 RVA: 0x000D48E3 File Offset: 0x000D2AE3
			public unsafe static RanchDroneSourceProgramSilo.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramSilo.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramSilo.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramSilo.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081ED RID: 33261
			// (get) Token: 0x06019703 RID: 104195 RVA: 0x005EE344 File Offset: 0x005EC544
			// (set) Token: 0x06019704 RID: 104196 RVA: 0x000D48F5 File Offset: 0x000D2AF5
			public unsafe static Func<RanchMetadata.LandPlotMetadata, IEnumerable<RanchMetadata.StorageMetadata>> __9__1_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramSilo.__c.NativeFieldInfoPtr___9__1_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.LandPlotMetadata, IEnumerable<RanchMetadata.StorageMetadata>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramSilo.__c.NativeFieldInfoPtr___9__1_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081EE RID: 33262
			// (get) Token: 0x06019705 RID: 104197 RVA: 0x005EE36C File Offset: 0x005EC56C
			// (set) Token: 0x06019706 RID: 104198 RVA: 0x000D4907 File Offset: 0x000D2B07
			public unsafe static Func<RanchMetadata.StorageMetadata, int> __9__1_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramSilo.__c.NativeFieldInfoPtr___9__1_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.StorageMetadata, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramSilo.__c.NativeFieldInfoPtr___9__1_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106ED RID: 67309
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040106EE RID: 67310
			private static readonly IntPtr NativeFieldInfoPtr___9__1_0;

			// Token: 0x040106EF RID: 67311
			private static readonly IntPtr NativeFieldInfoPtr___9__1_2;

			// Token: 0x040106F0 RID: 67312
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106F1 RID: 67313
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_0_Internal_IEnumerable_1_StorageMetadata_LandPlotMetadata_0;

			// Token: 0x040106F2 RID: 67314
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_2_Internal_Int32_StorageMetadata_0;
		}

		// Token: 0x020017F3 RID: 6131
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramSilo+<>c__DisplayClass1_0")]
		public sealed class __c__DisplayClass1_0 : Object
		{
			// Token: 0x06019707 RID: 104199 RVA: 0x005EE394 File Offset: 0x005EC594
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass1_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c__DisplayClass1_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramSilo>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c__DisplayClass1_0>.NativeClassPtr);
				RanchDroneSourceProgramSilo.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c__DisplayClass1_0>.NativeClassPtr, "predicate");
				RanchDroneSourceProgramSilo.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c__DisplayClass1_0>.NativeClassPtr, 100695050);
				RanchDroneSourceProgramSilo.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c__DisplayClass1_0>.NativeClassPtr, 100695051);
			}

			// Token: 0x06019708 RID: 104200 RVA: 0x005EE3FC File Offset: 0x005EC5FC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass1_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramSilo.__c__DisplayClass1_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSilo.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019709 RID: 104201 RVA: 0x005EE438 File Offset: 0x005EC638
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__1(RanchMetadata.StorageMetadata s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramSilo.__c__DisplayClass1_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601970A RID: 104202 RVA: 0x000D4919 File Offset: 0x000D2B19
			public __c__DisplayClass1_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081EF RID: 33263
			// (get) Token: 0x0601970B RID: 104203 RVA: 0x005EE488 File Offset: 0x005EC688
			// (set) Token: 0x0601970C RID: 104204 RVA: 0x000D4922 File Offset: 0x000D2B22
			public unsafe Predicate<IdentifiableType> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSilo.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramSilo.__c__DisplayClass1_0.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106F3 RID: 67315
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x040106F4 RID: 67316
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106F5 RID: 67317
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_StorageMetadata_0;
		}
	}
}
