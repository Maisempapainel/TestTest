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
	// Token: 0x02000C35 RID: 3125
	public class RanchDroneSourceProgramCoop : RanchDroneSourceProgramLandPlot
	{
		// Token: 0x06010175 RID: 65909 RVA: 0x0041DB54 File Offset: 0x0041BD54
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramCoop()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramCoop");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr);
			RanchDroneSourceProgramCoop.NativeFieldInfoPtr__henType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "_henType");
			RanchDroneSourceProgramCoop.NativeFieldInfoPtr__roosterType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "_roosterType");
			RanchDroneSourceProgramCoop.NativeFieldInfoPtr__meatGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "_meatGroup");
			RanchDroneSourceProgramCoop.NativeFieldInfoPtr__commonHenGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "_commonHenGroup");
			RanchDroneSourceProgramCoop.NativeFieldInfoPtr__rareHenGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "_rareHenGroup");
			RanchDroneSourceProgramCoop.NativeFieldInfoPtr__roosterMinRemaining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "_roosterMinRemaining");
			RanchDroneSourceProgramCoop.NativeFieldInfoPtr__rareHenMinRemainingEach = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "_rareHenMinRemainingEach");
			RanchDroneSourceProgramCoop.NativeFieldInfoPtr__henMinRemaining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "_henMinRemaining");
			RanchDroneSourceProgramCoop.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_IdentifiableTypeGroup_IdentifiableType_IdentifiableType_IdentifiableTypeGroup_IdentifiableTypeGroup_IdentifiableTypeGroup_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, 100694914);
			RanchDroneSourceProgramCoop.NativeMethodInfoPtr_GetLandPlotID_Protected_Virtual_Id_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, 100694915);
			RanchDroneSourceProgramCoop.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, 100694916);
			RanchDroneSourceProgramCoop.NativeMethodInfoPtr_GetMaxPickup_Protected_Virtual_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, 100694917);
			RanchDroneSourceProgramCoop.NativeMethodInfoPtr_GetSkipCount_Private_Int32_IdentifiableType_TrackContainedIdentifiables_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, 100694918);
		}

		// Token: 0x06010176 RID: 65910 RVA: 0x0041DC88 File Offset: 0x0041BE88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324299, XrefRangeEnd = 324319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramCoop(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel, IEnumerable<GameObjectActorModelIdentifiableIndex> cellObjIndices, IdentifiableTypeGroup animalGroup, IdentifiableType henType, IdentifiableType roosterType, IdentifiableTypeGroup meatGroup, IdentifiableTypeGroup commonHenGroup, IdentifiableTypeGroup rareHenGroup, int roosterMinRemaining, int rareHenMinRemainingEach, int henMinRemaining) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cellObjIndices);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(animalGroup);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(henType);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(roosterType);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(meatGroup);
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(commonHenGroup);
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rareHenGroup);
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref roosterMinRemaining;
			ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rareHenMinRemainingEach;
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref henMinRemaining;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramCoop.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_IdentifiableTypeGroup_IdentifiableType_IdentifiableType_IdentifiableTypeGroup_IdentifiableTypeGroup_IdentifiableTypeGroup_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010177 RID: 65911 RVA: 0x0041DDD4 File Offset: 0x0041BFD4
		[CallerCount(0)]
		public unsafe override LandPlot.Id GetLandPlotID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramCoop.NativeMethodInfoPtr_GetLandPlotID_Protected_Virtual_Id_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010178 RID: 65912 RVA: 0x0041DE1C File Offset: 0x0041C01C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324319, XrefRangeEnd = 324376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Identifiable> GetSources(Predicate<IdentifiableType> predicate, RanchMetadata.LandPlotMetadata metadata)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(metadata);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramCoop.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_LandPlotMetadata_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Identifiable>>(intPtr3) : null;
		}

		// Token: 0x06010179 RID: 65913 RVA: 0x0041DE8C File Offset: 0x0041C08C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324376, XrefRangeEnd = 324388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetMaxPickup(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramCoop.NativeMethodInfoPtr_GetMaxPickup_Protected_Virtual_Int32_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601017A RID: 65914 RVA: 0x0041DEE4 File Offset: 0x0041C0E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 324402, RefRangeEnd = 324404, XrefRangeStart = 324388, XrefRangeEnd = 324402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetSkipCount(IdentifiableType id, TrackContainedIdentifiables container)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(container);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramCoop.NativeMethodInfoPtr_GetSkipCount_Private_Int32_IdentifiableType_TrackContainedIdentifiables_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601017B RID: 65915 RVA: 0x0008A65F File Offset: 0x0008885F
		public RanchDroneSourceProgramCoop(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700535B RID: 21339
		// (get) Token: 0x0601017C RID: 65916 RVA: 0x0041DF44 File Offset: 0x0041C144
		// (set) Token: 0x0601017D RID: 65917 RVA: 0x0008A668 File Offset: 0x00088868
		public unsafe IdentifiableType _henType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__henType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__henType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700535C RID: 21340
		// (get) Token: 0x0601017E RID: 65918 RVA: 0x0041DF74 File Offset: 0x0041C174
		// (set) Token: 0x0601017F RID: 65919 RVA: 0x0008A687 File Offset: 0x00088887
		public unsafe IdentifiableType _roosterType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__roosterType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__roosterType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700535D RID: 21341
		// (get) Token: 0x06010180 RID: 65920 RVA: 0x0041DFA4 File Offset: 0x0041C1A4
		// (set) Token: 0x06010181 RID: 65921 RVA: 0x0008A6A6 File Offset: 0x000888A6
		public unsafe IdentifiableTypeGroup _meatGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__meatGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__meatGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700535E RID: 21342
		// (get) Token: 0x06010182 RID: 65922 RVA: 0x0041DFD4 File Offset: 0x0041C1D4
		// (set) Token: 0x06010183 RID: 65923 RVA: 0x0008A6C5 File Offset: 0x000888C5
		public unsafe IdentifiableTypeGroup _commonHenGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__commonHenGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__commonHenGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700535F RID: 21343
		// (get) Token: 0x06010184 RID: 65924 RVA: 0x0041E004 File Offset: 0x0041C204
		// (set) Token: 0x06010185 RID: 65925 RVA: 0x0008A6E4 File Offset: 0x000888E4
		public unsafe IdentifiableTypeGroup _rareHenGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__rareHenGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__rareHenGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005360 RID: 21344
		// (get) Token: 0x06010186 RID: 65926 RVA: 0x0041E034 File Offset: 0x0041C234
		// (set) Token: 0x06010187 RID: 65927 RVA: 0x0008A703 File Offset: 0x00088903
		public unsafe int _roosterMinRemaining
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__roosterMinRemaining);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__roosterMinRemaining)) = value;
			}
		}

		// Token: 0x17005361 RID: 21345
		// (get) Token: 0x06010188 RID: 65928 RVA: 0x0041E05C File Offset: 0x0041C25C
		// (set) Token: 0x06010189 RID: 65929 RVA: 0x0008A71E File Offset: 0x0008891E
		public unsafe int _rareHenMinRemainingEach
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__rareHenMinRemainingEach);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__rareHenMinRemainingEach)) = value;
			}
		}

		// Token: 0x17005362 RID: 21346
		// (get) Token: 0x0601018A RID: 65930 RVA: 0x0041E084 File Offset: 0x0041C284
		// (set) Token: 0x0601018B RID: 65931 RVA: 0x0008A739 File Offset: 0x00088939
		public unsafe int _henMinRemaining
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__henMinRemaining);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.NativeFieldInfoPtr__henMinRemaining)) = value;
			}
		}

		// Token: 0x0400A725 RID: 42789
		private static readonly IntPtr NativeFieldInfoPtr__henType;

		// Token: 0x0400A726 RID: 42790
		private static readonly IntPtr NativeFieldInfoPtr__roosterType;

		// Token: 0x0400A727 RID: 42791
		private static readonly IntPtr NativeFieldInfoPtr__meatGroup;

		// Token: 0x0400A728 RID: 42792
		private static readonly IntPtr NativeFieldInfoPtr__commonHenGroup;

		// Token: 0x0400A729 RID: 42793
		private static readonly IntPtr NativeFieldInfoPtr__rareHenGroup;

		// Token: 0x0400A72A RID: 42794
		private static readonly IntPtr NativeFieldInfoPtr__roosterMinRemaining;

		// Token: 0x0400A72B RID: 42795
		private static readonly IntPtr NativeFieldInfoPtr__rareHenMinRemainingEach;

		// Token: 0x0400A72C RID: 42796
		private static readonly IntPtr NativeFieldInfoPtr__henMinRemaining;

		// Token: 0x0400A72D RID: 42797
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_IdentifiableTypeGroup_IdentifiableType_IdentifiableType_IdentifiableTypeGroup_IdentifiableTypeGroup_IdentifiableTypeGroup_Int32_Int32_Int32_0;

		// Token: 0x0400A72E RID: 42798
		private static readonly IntPtr NativeMethodInfoPtr_GetLandPlotID_Protected_Virtual_Id_0;

		// Token: 0x0400A72F RID: 42799
		private static readonly IntPtr NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_LandPlotMetadata_0;

		// Token: 0x0400A730 RID: 42800
		private static readonly IntPtr NativeMethodInfoPtr_GetMaxPickup_Protected_Virtual_Int32_IdentifiableType_0;

		// Token: 0x0400A731 RID: 42801
		private static readonly IntPtr NativeMethodInfoPtr_GetSkipCount_Private_Int32_IdentifiableType_TrackContainedIdentifiables_0;

		// Token: 0x020017DC RID: 6108
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramCoop+<>c")]
		[Serializable]
		public new sealed class __c : Object
		{
			// Token: 0x06019631 RID: 103985 RVA: 0x005EBBA4 File Offset: 0x005E9DA4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c>.NativeClassPtr);
				RanchDroneSourceProgramCoop.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c>.NativeClassPtr, "<>9");
				RanchDroneSourceProgramCoop.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c>.NativeClassPtr, "<>9__10_1");
				RanchDroneSourceProgramCoop.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c>.NativeClassPtr, 100694920);
				RanchDroneSourceProgramCoop.__c.NativeMethodInfoPtr__GetSources_b__10_1_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c>.NativeClassPtr, 100694921);
			}

			// Token: 0x06019632 RID: 103986 RVA: 0x005EBC20 File Offset: 0x005E9E20
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramCoop.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019633 RID: 103987 RVA: 0x005EBC5C File Offset: 0x005E9E5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324287, XrefRangeEnd = 324288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__10_1(KeyValuePair<IdentifiableType, HashSet<Identifiable>> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramCoop.__c.NativeMethodInfoPtr__GetSources_b__10_1_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019634 RID: 103988 RVA: 0x000D431F File Offset: 0x000D251F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081B9 RID: 33209
			// (get) Token: 0x06019635 RID: 103989 RVA: 0x005EBCB0 File Offset: 0x005E9EB0
			// (set) Token: 0x06019636 RID: 103990 RVA: 0x000D4328 File Offset: 0x000D2528
			public unsafe static RanchDroneSourceProgramCoop.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramCoop.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramCoop.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramCoop.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081BA RID: 33210
			// (get) Token: 0x06019637 RID: 103991 RVA: 0x005EBCD8 File Offset: 0x005E9ED8
			// (set) Token: 0x06019638 RID: 103992 RVA: 0x000D433A File Offset: 0x000D253A
			public unsafe static Func<KeyValuePair<IdentifiableType, HashSet<Identifiable>>, bool> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramCoop.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, HashSet<Identifiable>>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramCoop.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401067C RID: 67196
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401067D RID: 67197
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x0401067E RID: 67198
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401067F RID: 67199
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__10_1_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0;
		}

		// Token: 0x020017DD RID: 6109
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramCoop+<>c__DisplayClass10_0")]
		public sealed class __c__DisplayClass10_0 : Object
		{
			// Token: 0x06019639 RID: 103993 RVA: 0x005EBD00 File Offset: 0x005E9F00
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass10_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr);
				RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr, "predicate");
				RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr, "<>4__this");
				RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr_container = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr, "container");
				RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr_metadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr, "metadata");
				RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr, 100694922);
				RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeMethodInfoPtr__GetSources_b__0_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr, 100694923);
				RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeMethodInfoPtr__GetSources_b__2_Internal_IEnumerable_1_Identifiable_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr, 100694924);
				RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeMethodInfoPtr__GetSources_b__3_Internal_Boolean_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr, 100694925);
			}

			// Token: 0x0601963A RID: 103994 RVA: 0x005EBDCC File Offset: 0x005E9FCC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass10_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass10_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601963B RID: 103995 RVA: 0x005EBE08 File Offset: 0x005EA008
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324288, XrefRangeEnd = 324290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__0(KeyValuePair<IdentifiableType, HashSet<Identifiable>> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeMethodInfoPtr__GetSources_b__0_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601963C RID: 103996 RVA: 0x005EBE5C File Offset: 0x005EA05C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324290, XrefRangeEnd = 324297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<Identifiable> _GetSources_b__2(KeyValuePair<IdentifiableType, HashSet<Identifiable>> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeMethodInfoPtr__GetSources_b__2_Internal_IEnumerable_1_Identifiable_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Identifiable>>(intPtr3) : null;
			}

			// Token: 0x0601963D RID: 103997 RVA: 0x005EBEB4 File Offset: 0x005EA0B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 324297, XrefRangeEnd = 324299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__3(Identifiable s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeMethodInfoPtr__GetSources_b__3_Internal_Boolean_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601963E RID: 103998 RVA: 0x000D434C File Offset: 0x000D254C
			public __c__DisplayClass10_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081BB RID: 33211
			// (get) Token: 0x0601963F RID: 103999 RVA: 0x005EBF04 File Offset: 0x005EA104
			// (set) Token: 0x06019640 RID: 104000 RVA: 0x000D4355 File Offset: 0x000D2555
			public unsafe Predicate<IdentifiableType> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081BC RID: 33212
			// (get) Token: 0x06019641 RID: 104001 RVA: 0x005EBF34 File Offset: 0x005EA134
			// (set) Token: 0x06019642 RID: 104002 RVA: 0x000D4374 File Offset: 0x000D2574
			public unsafe RanchDroneSourceProgramCoop __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramCoop>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081BD RID: 33213
			// (get) Token: 0x06019643 RID: 104003 RVA: 0x005EBF64 File Offset: 0x005EA164
			// (set) Token: 0x06019644 RID: 104004 RVA: 0x000D4393 File Offset: 0x000D2593
			public unsafe TrackContainedIdentifiables container
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr_container);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TrackContainedIdentifiables>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr_container), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081BE RID: 33214
			// (get) Token: 0x06019645 RID: 104005 RVA: 0x005EBF94 File Offset: 0x005EA194
			// (set) Token: 0x06019646 RID: 104006 RVA: 0x000D43B2 File Offset: 0x000D25B2
			public unsafe RanchMetadata.LandPlotMetadata metadata
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr_metadata);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata.LandPlotMetadata>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.__c__DisplayClass10_0.NativeFieldInfoPtr_metadata), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010680 RID: 67200
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x04010681 RID: 67201
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010682 RID: 67202
			private static readonly IntPtr NativeFieldInfoPtr_container;

			// Token: 0x04010683 RID: 67203
			private static readonly IntPtr NativeFieldInfoPtr_metadata;

			// Token: 0x04010684 RID: 67204
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010685 RID: 67205
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__0_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0;

			// Token: 0x04010686 RID: 67206
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__2_Internal_IEnumerable_1_Identifiable_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0;

			// Token: 0x04010687 RID: 67207
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__3_Internal_Boolean_Identifiable_0;
		}

		// Token: 0x020017DE RID: 6110
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramCoop+<>c__DisplayClass8_0")]
		public new sealed class __c__DisplayClass8_0 : Object
		{
			// Token: 0x06019647 RID: 104007 RVA: 0x005EBFC4 File Offset: 0x005EA1C4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass8_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass8_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramCoop>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass8_0>.NativeClassPtr);
				RanchDroneSourceProgramCoop.__c__DisplayClass8_0.NativeFieldInfoPtr_animalGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass8_0>.NativeClassPtr, "animalGroup");
				RanchDroneSourceProgramCoop.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass8_0>.NativeClassPtr, 100694926);
				RanchDroneSourceProgramCoop.__c__DisplayClass8_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass8_0>.NativeClassPtr, 100694927);
			}

			// Token: 0x06019648 RID: 104008 RVA: 0x005EC02C File Offset: 0x005EA22C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass8_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramCoop.__c__DisplayClass8_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramCoop.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019649 RID: 104009 RVA: 0x005EC068 File Offset: 0x005EA268
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramCoop.__c__DisplayClass8_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601964A RID: 104010 RVA: 0x000D43D1 File Offset: 0x000D25D1
			public __c__DisplayClass8_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081BF RID: 33215
			// (get) Token: 0x0601964B RID: 104011 RVA: 0x005EC0B8 File Offset: 0x005EA2B8
			// (set) Token: 0x0601964C RID: 104012 RVA: 0x000D43DA File Offset: 0x000D25DA
			public unsafe IdentifiableTypeGroup animalGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.__c__DisplayClass8_0.NativeFieldInfoPtr_animalGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramCoop.__c__DisplayClass8_0.NativeFieldInfoPtr_animalGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010688 RID: 67208
			private static readonly IntPtr NativeFieldInfoPtr_animalGroup;

			// Token: 0x04010689 RID: 67209
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401068A RID: 67210
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}
	}
}
