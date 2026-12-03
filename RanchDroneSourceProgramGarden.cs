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
	// Token: 0x02000C3A RID: 3130
	public class RanchDroneSourceProgramGarden : RanchDroneSourceProgramLandPlot
	{
		// Token: 0x060101CB RID: 65995 RVA: 0x0041F390 File Offset: 0x0041D590
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramGarden()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramGarden");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr);
			RanchDroneSourceProgramGarden.NativeFieldInfoPtr__fruitGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr, "_fruitGroup");
			RanchDroneSourceProgramGarden.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_IdentifiableTypeGroup_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr, 100694979);
			RanchDroneSourceProgramGarden.NativeMethodInfoPtr_GetLandPlotID_Protected_Virtual_Id_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr, 100694980);
			RanchDroneSourceProgramGarden.NativeMethodInfoPtr_GetFastForwardGroups_Public_Virtual_IEnumerable_1_GatherGroup_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr, 100694981);
			RanchDroneSourceProgramGarden.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr, 100694982);
		}

		// Token: 0x060101CC RID: 65996 RVA: 0x0041F424 File Offset: 0x0041D624
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324952, XrefRangeEnd = 324969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramGarden(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel, IEnumerable<GameObjectActorModelIdentifiableIndex> cellObjIndices, IdentifiableTypeGroup veggieGroup, IdentifiableTypeGroup fruitGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cellObjIndices);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(veggieGroup);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fruitGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramGarden.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_IdentifiableTypeGroup_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101CD RID: 65997 RVA: 0x0041F4F4 File Offset: 0x0041D6F4
		[CallerCount(0)]
		public unsafe override LandPlot.Id GetLandPlotID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramGarden.NativeMethodInfoPtr_GetLandPlotID_Protected_Virtual_Id_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101CE RID: 65998 RVA: 0x0041F53C File Offset: 0x0041D73C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324969, XrefRangeEnd = 325032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<DroneFastForwarder.GatherGroup> GetFastForwardGroups(double startTime, double endTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref startTime;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramGarden.NativeMethodInfoPtr_GetFastForwardGroups_Public_Virtual_IEnumerable_1_GatherGroup_Double_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DroneFastForwarder.GatherGroup>>(intPtr3) : null;
		}

		// Token: 0x060101CF RID: 65999 RVA: 0x0041F5A4 File Offset: 0x0041D7A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325032, XrefRangeEnd = 325043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Orientation> GetTargetOrientations(Identifiable source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramGarden.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Identifiable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x060101D0 RID: 66000 RVA: 0x0008A889 File Offset: 0x00088A89
		public RanchDroneSourceProgramGarden(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700536F RID: 21359
		// (get) Token: 0x060101D1 RID: 66001 RVA: 0x0041F600 File Offset: 0x0041D800
		// (set) Token: 0x060101D2 RID: 66002 RVA: 0x0008A892 File Offset: 0x00088A92
		public unsafe IdentifiableTypeGroup _fruitGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramGarden.NativeFieldInfoPtr__fruitGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramGarden.NativeFieldInfoPtr__fruitGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A75F RID: 42847
		private static readonly IntPtr NativeFieldInfoPtr__fruitGroup;

		// Token: 0x0400A760 RID: 42848
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_IdentifiableTypeGroup_IdentifiableTypeGroup_0;

		// Token: 0x0400A761 RID: 42849
		private static readonly IntPtr NativeMethodInfoPtr_GetLandPlotID_Protected_Virtual_Id_0;

		// Token: 0x0400A762 RID: 42850
		private static readonly IntPtr NativeMethodInfoPtr_GetFastForwardGroups_Public_Virtual_IEnumerable_1_GatherGroup_Double_Double_0;

		// Token: 0x0400A763 RID: 42851
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Identifiable_0;

		// Token: 0x020017E5 RID: 6117
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramGarden+<>c")]
		[Serializable]
		public new sealed class __c : Object
		{
			// Token: 0x0601967D RID: 104061 RVA: 0x005EC9D0 File Offset: 0x005EABD0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c>.NativeClassPtr);
				RanchDroneSourceProgramGarden.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c>.NativeClassPtr, "<>9");
				RanchDroneSourceProgramGarden.__c.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c>.NativeClassPtr, "<>9__3_0");
				RanchDroneSourceProgramGarden.__c.NativeFieldInfoPtr___9__3_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c>.NativeClassPtr, "<>9__3_1");
				RanchDroneSourceProgramGarden.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c>.NativeClassPtr, 100694984);
				RanchDroneSourceProgramGarden.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__3_0_Internal_Boolean_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c>.NativeClassPtr, 100694985);
				RanchDroneSourceProgramGarden.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__3_1_Internal_IEnumerable_1_SpawnResource_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c>.NativeClassPtr, 100694986);
			}

			// Token: 0x0601967E RID: 104062 RVA: 0x005ECA74 File Offset: 0x005EAC74
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramGarden.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601967F RID: 104063 RVA: 0x005ECAB0 File Offset: 0x005EACB0
			[CallerCount(0)]
			public unsafe bool _GetFastForwardGroups_b__3_0(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramGarden.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__3_0_Internal_Boolean_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019680 RID: 104064 RVA: 0x005ECB00 File Offset: 0x005EAD00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324943, XrefRangeEnd = 324947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<SpawnResource> _GetFastForwardGroups_b__3_1(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramGarden.__c.NativeMethodInfoPtr__GetFastForwardGroups_b__3_1_Internal_IEnumerable_1_SpawnResource_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<SpawnResource>>(intPtr3) : null;
			}

			// Token: 0x06019681 RID: 104065 RVA: 0x000D4532 File Offset: 0x000D2732
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081CC RID: 33228
			// (get) Token: 0x06019682 RID: 104066 RVA: 0x005ECB50 File Offset: 0x005EAD50
			// (set) Token: 0x06019683 RID: 104067 RVA: 0x000D453B File Offset: 0x000D273B
			public unsafe static RanchDroneSourceProgramGarden.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramGarden.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramGarden.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramGarden.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081CD RID: 33229
			// (get) Token: 0x06019684 RID: 104068 RVA: 0x005ECB78 File Offset: 0x005EAD78
			// (set) Token: 0x06019685 RID: 104069 RVA: 0x000D454D File Offset: 0x000D274D
			public unsafe static Func<RanchMetadata.LandPlotMetadata, bool> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramGarden.__c.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.LandPlotMetadata, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramGarden.__c.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081CE RID: 33230
			// (get) Token: 0x06019686 RID: 104070 RVA: 0x005ECBA0 File Offset: 0x005EADA0
			// (set) Token: 0x06019687 RID: 104071 RVA: 0x000D455F File Offset: 0x000D275F
			public unsafe static Func<RanchMetadata.LandPlotMetadata, IEnumerable<SpawnResource>> __9__3_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramGarden.__c.NativeFieldInfoPtr___9__3_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchMetadata.LandPlotMetadata, IEnumerable<SpawnResource>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramGarden.__c.NativeFieldInfoPtr___9__3_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106A8 RID: 67240
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040106A9 RID: 67241
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x040106AA RID: 67242
			private static readonly IntPtr NativeFieldInfoPtr___9__3_1;

			// Token: 0x040106AB RID: 67243
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106AC RID: 67244
			private static readonly IntPtr NativeMethodInfoPtr__GetFastForwardGroups_b__3_0_Internal_Boolean_LandPlotMetadata_0;

			// Token: 0x040106AD RID: 67245
			private static readonly IntPtr NativeMethodInfoPtr__GetFastForwardGroups_b__3_1_Internal_IEnumerable_1_SpawnResource_LandPlotMetadata_0;
		}

		// Token: 0x020017E6 RID: 6118
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramGarden+<>c__DisplayClass1_0")]
		public sealed class __c__DisplayClass1_0 : Object
		{
			// Token: 0x06019688 RID: 104072 RVA: 0x005ECBC8 File Offset: 0x005EADC8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass1_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass1_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr, "<>c__DisplayClass1_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass1_0>.NativeClassPtr);
				RanchDroneSourceProgramGarden.__c__DisplayClass1_0.NativeFieldInfoPtr_veggieGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass1_0>.NativeClassPtr, "veggieGroup");
				RanchDroneSourceProgramGarden.__c__DisplayClass1_0.NativeFieldInfoPtr_fruitGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass1_0>.NativeClassPtr, "fruitGroup");
				RanchDroneSourceProgramGarden.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass1_0>.NativeClassPtr, 100694987);
				RanchDroneSourceProgramGarden.__c__DisplayClass1_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass1_0>.NativeClassPtr, 100694988);
			}

			// Token: 0x06019689 RID: 104073 RVA: 0x005ECC44 File Offset: 0x005EAE44
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass1_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass1_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramGarden.__c__DisplayClass1_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601968A RID: 104074 RVA: 0x005ECC80 File Offset: 0x005EAE80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324947, XrefRangeEnd = 324948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramGarden.__c__DisplayClass1_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601968B RID: 104075 RVA: 0x000D4571 File Offset: 0x000D2771
			public __c__DisplayClass1_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081CF RID: 33231
			// (get) Token: 0x0601968C RID: 104076 RVA: 0x005ECCD0 File Offset: 0x005EAED0
			// (set) Token: 0x0601968D RID: 104077 RVA: 0x000D457A File Offset: 0x000D277A
			public unsafe IdentifiableTypeGroup veggieGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramGarden.__c__DisplayClass1_0.NativeFieldInfoPtr_veggieGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramGarden.__c__DisplayClass1_0.NativeFieldInfoPtr_veggieGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081D0 RID: 33232
			// (get) Token: 0x0601968E RID: 104078 RVA: 0x005ECD00 File Offset: 0x005EAF00
			// (set) Token: 0x0601968F RID: 104079 RVA: 0x000D4599 File Offset: 0x000D2799
			public unsafe IdentifiableTypeGroup fruitGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramGarden.__c__DisplayClass1_0.NativeFieldInfoPtr_fruitGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramGarden.__c__DisplayClass1_0.NativeFieldInfoPtr_fruitGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106AE RID: 67246
			private static readonly IntPtr NativeFieldInfoPtr_veggieGroup;

			// Token: 0x040106AF RID: 67247
			private static readonly IntPtr NativeFieldInfoPtr_fruitGroup;

			// Token: 0x040106B0 RID: 67248
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106B1 RID: 67249
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}

		// Token: 0x020017E7 RID: 6119
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramGarden+<>c__DisplayClass3_0")]
		public sealed class __c__DisplayClass3_0 : Object
		{
			// Token: 0x06019690 RID: 104080 RVA: 0x005ECD30 File Offset: 0x005EAF30
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass3_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass3_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramGarden>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass3_0>.NativeClassPtr);
				RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeFieldInfoPtr_endTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass3_0>.NativeClassPtr, "endTime");
				RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass3_0>.NativeClassPtr, "<>4__this");
				RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass3_0>.NativeClassPtr, 100694989);
				RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeMethodInfoPtr__GetFastForwardGroups_b__2_Internal_IEnumerable_1_GatherGroup_SpawnResource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass3_0>.NativeClassPtr, 100694990);
				RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeMethodInfoPtr__GetFastForwardGroups_b__3_Internal_Boolean_GatherGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass3_0>.NativeClassPtr, 100694991);
			}

			// Token: 0x06019691 RID: 104081 RVA: 0x005ECDC0 File Offset: 0x005EAFC0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass3_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramGarden.__c__DisplayClass3_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019692 RID: 104082 RVA: 0x005ECDFC File Offset: 0x005EAFFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324948, XrefRangeEnd = 324950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<DroneFastForwarder.GatherGroup> _GetFastForwardGroups_b__2(SpawnResource r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeMethodInfoPtr__GetFastForwardGroups_b__2_Internal_IEnumerable_1_GatherGroup_SpawnResource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DroneFastForwarder.GatherGroup>>(intPtr3) : null;
			}

			// Token: 0x06019693 RID: 104083 RVA: 0x005ECE4C File Offset: 0x005EB04C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324950, XrefRangeEnd = 324952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetFastForwardGroups_b__3(DroneFastForwarder.GatherGroup g)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(g);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeMethodInfoPtr__GetFastForwardGroups_b__3_Internal_Boolean_GatherGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019694 RID: 104084 RVA: 0x000D45B8 File Offset: 0x000D27B8
			public __c__DisplayClass3_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081D1 RID: 33233
			// (get) Token: 0x06019695 RID: 104085 RVA: 0x005ECE9C File Offset: 0x005EB09C
			// (set) Token: 0x06019696 RID: 104086 RVA: 0x000D45C1 File Offset: 0x000D27C1
			public unsafe double endTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeFieldInfoPtr_endTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeFieldInfoPtr_endTime)) = value;
				}
			}

			// Token: 0x170081D2 RID: 33234
			// (get) Token: 0x06019697 RID: 104087 RVA: 0x005ECEC4 File Offset: 0x005EB0C4
			// (set) Token: 0x06019698 RID: 104088 RVA: 0x000D45DC File Offset: 0x000D27DC
			public unsafe RanchDroneSourceProgramGarden __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramGarden>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramGarden.__c__DisplayClass3_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106B2 RID: 67250
			private static readonly IntPtr NativeFieldInfoPtr_endTime;

			// Token: 0x040106B3 RID: 67251
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x040106B4 RID: 67252
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106B5 RID: 67253
			private static readonly IntPtr NativeMethodInfoPtr__GetFastForwardGroups_b__2_Internal_IEnumerable_1_GatherGroup_SpawnResource_0;

			// Token: 0x040106B6 RID: 67254
			private static readonly IntPtr NativeMethodInfoPtr__GetFastForwardGroups_b__3_Internal_Boolean_GatherGroup_0;
		}
	}
}
