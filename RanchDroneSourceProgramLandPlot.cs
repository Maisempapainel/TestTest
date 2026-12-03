using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C3C RID: 3132
	public class RanchDroneSourceProgramLandPlot : RanchDroneSourceProgramDynamic
	{
		// Token: 0x060101D8 RID: 66008 RVA: 0x0041F7FC File Offset: 0x0041D9FC
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramLandPlot()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramLandPlot");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr);
			RanchDroneSourceProgramLandPlot.NativeFieldInfoPtr__currentLandPlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, "_currentLandPlot");
			RanchDroneSourceProgramLandPlot.NativeFieldInfoPtr_grayListHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, "grayListHashCode");
			RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, 100694997);
			RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_GetLandPlotID_Protected_Abstract_Virtual_New_Id_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, 100694998);
			RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_Relevancy_Public_Virtual_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, 100694999);
			RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_Selected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, 100695000);
			RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, 100695001);
			RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, 100695002);
			RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, 100695003);
			RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_GetSources_Protected_Virtual_New_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, 100695004);
			RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_SourcePredicate_Protected_Virtual_Boolean_LandPlotMetadata_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, 100695005);
			RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, 100695006);
		}

		// Token: 0x060101D9 RID: 66009 RVA: 0x0041F91C File Offset: 0x0041DB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325149, XrefRangeEnd = 325150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramLandPlot(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel, IEnumerable<GameObjectActorModelIdentifiableIndex> cellObjIndices) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cellObjIndices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101DA RID: 66010 RVA: 0x0041F9C4 File Offset: 0x0041DBC4
		[CallerCount(0)]
		public unsafe virtual LandPlot.Id GetLandPlotID()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_GetLandPlotID_Protected_Abstract_Virtual_New_Id_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101DB RID: 66011 RVA: 0x0041FA0C File Offset: 0x0041DC0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325150, XrefRangeEnd = 325153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Relevancy(bool readOnly)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref readOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_Relevancy_Public_Virtual_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101DC RID: 66012 RVA: 0x0041FA60 File Offset: 0x0041DC60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325153, XrefRangeEnd = 325187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Selected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_Selected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101DD RID: 66013 RVA: 0x0041FA9C File Offset: 0x0041DC9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325187, XrefRangeEnd = 325226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101DE RID: 66014 RVA: 0x0041FAD8 File Offset: 0x0041DCD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325226, XrefRangeEnd = 325238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101DF RID: 66015 RVA: 0x0041FB20 File Offset: 0x0041DD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325238, XrefRangeEnd = 325346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Identifiable> GetSources(Predicate<IdentifiableType> predicate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Identifiable>>(intPtr3) : null;
		}

		// Token: 0x060101E0 RID: 66016 RVA: 0x0041FB7C File Offset: 0x0041DD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325346, XrefRangeEnd = 325363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerable<Identifiable> GetSources(Predicate<IdentifiableType> predicate, RanchMetadata.LandPlotMetadata metadata)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(predicate);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(metadata);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_GetSources_Protected_Virtual_New_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_LandPlotMetadata_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Identifiable>>(intPtr3) : null;
		}

		// Token: 0x060101E1 RID: 66017 RVA: 0x0041FBEC File Offset: 0x0041DDEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325363, XrefRangeEnd = 325364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool SourcePredicate(RanchMetadata.LandPlotMetadata metadata, GameObject source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(metadata);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_SourcePredicate_Protected_Virtual_Boolean_LandPlotMetadata_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101E2 RID: 66018 RVA: 0x0041FC58 File Offset: 0x0041DE58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325364, XrefRangeEnd = 325366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Orientation> GetTargetOrientations(Identifiable source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramLandPlot.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Identifiable_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x060101E3 RID: 66019 RVA: 0x0008A8BA File Offset: 0x00088ABA
		public RanchDroneSourceProgramLandPlot(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005370 RID: 21360
		// (get) Token: 0x060101E4 RID: 66020 RVA: 0x0041FCB4 File Offset: 0x0041DEB4
		// (set) Token: 0x060101E5 RID: 66021 RVA: 0x0008A8C3 File Offset: 0x00088AC3
		public unsafe RanchMetadata.LandPlotMetadata _currentLandPlot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.NativeFieldInfoPtr__currentLandPlot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata.LandPlotMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.NativeFieldInfoPtr__currentLandPlot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005371 RID: 21361
		// (get) Token: 0x060101E6 RID: 66022 RVA: 0x0041FCE4 File Offset: 0x0041DEE4
		// (set) Token: 0x060101E7 RID: 66023 RVA: 0x0008A8E2 File Offset: 0x00088AE2
		public Nullable<int> grayListHashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.NativeFieldInfoPtr_grayListHashCode);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.NativeFieldInfoPtr_grayListHashCode), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x0400A767 RID: 42855
		private static readonly IntPtr NativeFieldInfoPtr__currentLandPlot;

		// Token: 0x0400A768 RID: 42856
		private static readonly IntPtr NativeFieldInfoPtr_grayListHashCode;

		// Token: 0x0400A769 RID: 42857
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IEnumerable_1_GameObjectActorModelIdentifiableIndex_0;

		// Token: 0x0400A76A RID: 42858
		private static readonly IntPtr NativeMethodInfoPtr_GetLandPlotID_Protected_Abstract_Virtual_New_Id_0;

		// Token: 0x0400A76B RID: 42859
		private static readonly IntPtr NativeMethodInfoPtr_Relevancy_Public_Virtual_Boolean_Boolean_0;

		// Token: 0x0400A76C RID: 42860
		private static readonly IntPtr NativeMethodInfoPtr_Selected_Public_Virtual_Void_0;

		// Token: 0x0400A76D RID: 42861
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0;

		// Token: 0x0400A76E RID: 42862
		private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0;

		// Token: 0x0400A76F RID: 42863
		private static readonly IntPtr NativeMethodInfoPtr_GetSources_Protected_Virtual_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_0;

		// Token: 0x0400A770 RID: 42864
		private static readonly IntPtr NativeMethodInfoPtr_GetSources_Protected_Virtual_New_IEnumerable_1_Identifiable_Predicate_1_IdentifiableType_LandPlotMetadata_0;

		// Token: 0x0400A771 RID: 42865
		private static readonly IntPtr NativeMethodInfoPtr_SourcePredicate_Protected_Virtual_Boolean_LandPlotMetadata_GameObject_0;

		// Token: 0x0400A772 RID: 42866
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_Identifiable_0;

		// Token: 0x020017E9 RID: 6121
		public class Intermediate : Il2CppSystem.Object
		{
			// Token: 0x0601969F RID: 104095 RVA: 0x005ED018 File Offset: 0x005EB218
			// Note: this type is marked as 'beforefieldinit'.
			static Intermediate()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, "Intermediate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate>.NativeClassPtr);
				RanchDroneSourceProgramLandPlot.Intermediate.NativeFieldInfoPtr_metadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate>.NativeClassPtr, "metadata");
				RanchDroneSourceProgramLandPlot.Intermediate.NativeFieldInfoPtr_sources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate>.NativeClassPtr, "sources");
				RanchDroneSourceProgramLandPlot.Intermediate.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate>.NativeClassPtr, 100695007);
			}

			// Token: 0x060196A0 RID: 104096 RVA: 0x005ED080 File Offset: 0x005EB280
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Intermediate() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.Intermediate.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060196A1 RID: 104097 RVA: 0x000D4623 File Offset: 0x000D2823
			public Intermediate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081D4 RID: 33236
			// (get) Token: 0x060196A2 RID: 104098 RVA: 0x005ED0BC File Offset: 0x005EB2BC
			// (set) Token: 0x060196A3 RID: 104099 RVA: 0x000D462C File Offset: 0x000D282C
			public unsafe RanchMetadata.LandPlotMetadata metadata
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.Intermediate.NativeFieldInfoPtr_metadata);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata.LandPlotMetadata>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.Intermediate.NativeFieldInfoPtr_metadata), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081D5 RID: 33237
			// (get) Token: 0x060196A4 RID: 104100 RVA: 0x005ED0EC File Offset: 0x005EB2EC
			// (set) Token: 0x060196A5 RID: 104101 RVA: 0x000D464B File Offset: 0x000D284B
			public unsafe IEnumerable<Identifiable> sources
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.Intermediate.NativeFieldInfoPtr_sources);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<Identifiable>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.Intermediate.NativeFieldInfoPtr_sources), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106BA RID: 67258
			private static readonly IntPtr NativeFieldInfoPtr_metadata;

			// Token: 0x040106BB RID: 67259
			private static readonly IntPtr NativeFieldInfoPtr_sources;

			// Token: 0x040106BC RID: 67260
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020019CD RID: 6605
			public class Comparer : SRComparer<RanchDroneSourceProgramLandPlot.Intermediate>
			{
				// Token: 0x0601A803 RID: 108547 RVA: 0x000DD0E4 File Offset: 0x000DB2E4
				// Note: this type is marked as 'beforefieldinit'.
				static Comparer()
				{
					Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate.Comparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate>.NativeClassPtr, "Comparer");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate.Comparer>.NativeClassPtr);
					RanchDroneSourceProgramLandPlot.Intermediate.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate.Comparer>.NativeClassPtr, 100695008);
				}

				// Token: 0x0601A804 RID: 108548 RVA: 0x0061FA7C File Offset: 0x0061DC7C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325060, XrefRangeEnd = 325063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Comparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.Intermediate.Comparer>.NativeClassPtr))
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.Intermediate.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A805 RID: 108549 RVA: 0x000DD118 File Offset: 0x000DB318
				public Comparer(IntPtr pointer) : base(pointer)
				{
				}

				// Token: 0x04011188 RID: 70024
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
			}
		}

		// Token: 0x020017EA RID: 6122
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramLandPlot+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060196A6 RID: 104102 RVA: 0x005ED11C File Offset: 0x005EB31C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr);
				RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, "<>9");
				RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, "<>9__7_2");
				RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, "<>9__7_4");
				RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, "<>9__7_5");
				RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, "<>9__7_6");
				RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__8_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, "<>9__8_2");
				RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__8_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, "<>9__8_3");
				RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, 100695010);
				RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__7_2_Internal_Intermediate_Intermediate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, 100695011);
				RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__7_4_Internal_Boolean_Intermediate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, 100695012);
				RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__7_5_Internal_Int32_Intermediate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, 100695013);
				RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__7_6_Internal_IEnumerable_1_Identifiable_Intermediate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, 100695014);
				RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__8_2_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, 100695015);
				RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__8_3_Internal_IEnumerable_1_Identifiable_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr, 100695016);
			}

			// Token: 0x060196A7 RID: 104103 RVA: 0x005ED260 File Offset: 0x005EB460
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060196A8 RID: 104104 RVA: 0x005ED29C File Offset: 0x005EB49C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RanchDroneSourceProgramLandPlot.Intermediate _GetSources_b__7_2(RanchDroneSourceProgramLandPlot.Intermediate o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__7_2_Internal_Intermediate_Intermediate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramLandPlot.Intermediate>(intPtr3) : null;
			}

			// Token: 0x060196A9 RID: 104105 RVA: 0x005ED2EC File Offset: 0x005EB4EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325063, XrefRangeEnd = 325071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__7_4(RanchDroneSourceProgramLandPlot.Intermediate o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__7_4_Internal_Boolean_Intermediate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196AA RID: 104106 RVA: 0x005ED33C File Offset: 0x005EB53C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325071, XrefRangeEnd = 325075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _GetSources_b__7_5(RanchDroneSourceProgramLandPlot.Intermediate o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__7_5_Internal_Int32_Intermediate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196AB RID: 104107 RVA: 0x005ED38C File Offset: 0x005EB58C
			[CallerCount(0)]
			public unsafe IEnumerable<Identifiable> _GetSources_b__7_6(RanchDroneSourceProgramLandPlot.Intermediate o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__7_6_Internal_IEnumerable_1_Identifiable_Intermediate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Identifiable>>(intPtr3) : null;
			}

			// Token: 0x060196AC RID: 104108 RVA: 0x005ED3DC File Offset: 0x005EB5DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325075, XrefRangeEnd = 325076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__8_2(KeyValuePair<IdentifiableType, HashSet<Identifiable>> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__8_2_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196AD RID: 104109 RVA: 0x005ED430 File Offset: 0x005EB630
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325076, XrefRangeEnd = 325077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<Identifiable> _GetSources_b__8_3(KeyValuePair<IdentifiableType, HashSet<Identifiable>> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c.NativeMethodInfoPtr__GetSources_b__8_3_Internal_IEnumerable_1_Identifiable_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Identifiable>>(intPtr3) : null;
			}

			// Token: 0x060196AE RID: 104110 RVA: 0x000D466A File Offset: 0x000D286A
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081D6 RID: 33238
			// (get) Token: 0x060196AF RID: 104111 RVA: 0x005ED488 File Offset: 0x005EB688
			// (set) Token: 0x060196B0 RID: 104112 RVA: 0x000D4673 File Offset: 0x000D2873
			public unsafe static RanchDroneSourceProgramLandPlot.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramLandPlot.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081D7 RID: 33239
			// (get) Token: 0x060196B1 RID: 104113 RVA: 0x005ED4B0 File Offset: 0x005EB6B0
			// (set) Token: 0x060196B2 RID: 104114 RVA: 0x000D4685 File Offset: 0x000D2885
			public unsafe static Func<RanchDroneSourceProgramLandPlot.Intermediate, RanchDroneSourceProgramLandPlot.Intermediate> __9__7_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchDroneSourceProgramLandPlot.Intermediate, RanchDroneSourceProgramLandPlot.Intermediate>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081D8 RID: 33240
			// (get) Token: 0x060196B3 RID: 104115 RVA: 0x005ED4D8 File Offset: 0x005EB6D8
			// (set) Token: 0x060196B4 RID: 104116 RVA: 0x000D4697 File Offset: 0x000D2897
			public unsafe static Func<RanchDroneSourceProgramLandPlot.Intermediate, bool> __9__7_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchDroneSourceProgramLandPlot.Intermediate, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081D9 RID: 33241
			// (get) Token: 0x060196B5 RID: 104117 RVA: 0x005ED500 File Offset: 0x005EB700
			// (set) Token: 0x060196B6 RID: 104118 RVA: 0x000D46A9 File Offset: 0x000D28A9
			public unsafe static Func<RanchDroneSourceProgramLandPlot.Intermediate, int> __9__7_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchDroneSourceProgramLandPlot.Intermediate, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081DA RID: 33242
			// (get) Token: 0x060196B7 RID: 104119 RVA: 0x005ED528 File Offset: 0x005EB728
			// (set) Token: 0x060196B8 RID: 104120 RVA: 0x000D46BB File Offset: 0x000D28BB
			public unsafe static Func<RanchDroneSourceProgramLandPlot.Intermediate, IEnumerable<Identifiable>> __9__7_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchDroneSourceProgramLandPlot.Intermediate, IEnumerable<Identifiable>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__7_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081DB RID: 33243
			// (get) Token: 0x060196B9 RID: 104121 RVA: 0x005ED550 File Offset: 0x005EB750
			// (set) Token: 0x060196BA RID: 104122 RVA: 0x000D46CD File Offset: 0x000D28CD
			public unsafe static Func<KeyValuePair<IdentifiableType, HashSet<Identifiable>>, bool> __9__8_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__8_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, HashSet<Identifiable>>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__8_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081DC RID: 33244
			// (get) Token: 0x060196BB RID: 104123 RVA: 0x005ED578 File Offset: 0x005EB778
			// (set) Token: 0x060196BC RID: 104124 RVA: 0x000D46DF File Offset: 0x000D28DF
			public unsafe static Func<KeyValuePair<IdentifiableType, HashSet<Identifiable>>, IEnumerable<Identifiable>> __9__8_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__8_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, HashSet<Identifiable>>, IEnumerable<Identifiable>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSourceProgramLandPlot.__c.NativeFieldInfoPtr___9__8_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106BD RID: 67261
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040106BE RID: 67262
			private static readonly IntPtr NativeFieldInfoPtr___9__7_2;

			// Token: 0x040106BF RID: 67263
			private static readonly IntPtr NativeFieldInfoPtr___9__7_4;

			// Token: 0x040106C0 RID: 67264
			private static readonly IntPtr NativeFieldInfoPtr___9__7_5;

			// Token: 0x040106C1 RID: 67265
			private static readonly IntPtr NativeFieldInfoPtr___9__7_6;

			// Token: 0x040106C2 RID: 67266
			private static readonly IntPtr NativeFieldInfoPtr___9__8_2;

			// Token: 0x040106C3 RID: 67267
			private static readonly IntPtr NativeFieldInfoPtr___9__8_3;

			// Token: 0x040106C4 RID: 67268
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106C5 RID: 67269
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__7_2_Internal_Intermediate_Intermediate_0;

			// Token: 0x040106C6 RID: 67270
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__7_4_Internal_Boolean_Intermediate_0;

			// Token: 0x040106C7 RID: 67271
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__7_5_Internal_Int32_Intermediate_0;

			// Token: 0x040106C8 RID: 67272
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__7_6_Internal_IEnumerable_1_Identifiable_Intermediate_0;

			// Token: 0x040106C9 RID: 67273
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__8_2_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0;

			// Token: 0x040106CA RID: 67274
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__8_3_Internal_IEnumerable_1_Identifiable_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0;
		}

		// Token: 0x020017EB RID: 6123
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramLandPlot+<>c__DisplayClass7_0")]
		public sealed class __c__DisplayClass7_0 : Il2CppSystem.Object
		{
			// Token: 0x060196BD RID: 104125 RVA: 0x005ED5A0 File Offset: 0x005EB7A0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass7_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, "<>c__DisplayClass7_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0>.NativeClassPtr);
				RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0>.NativeClassPtr, "<>4__this");
				RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0>.NativeClassPtr, "predicate");
				RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0>.NativeClassPtr, 100695017);
				RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeMethodInfoPtr__GetSources_b__0_Internal_Boolean_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0>.NativeClassPtr, 100695018);
				RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Intermediate_LandPlotMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0>.NativeClassPtr, 100695019);
				RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeMethodInfoPtr__GetSources_b__3_Internal_Boolean_Intermediate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0>.NativeClassPtr, 100695020);
			}

			// Token: 0x060196BE RID: 104126 RVA: 0x005ED644 File Offset: 0x005EB844
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass7_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060196BF RID: 104127 RVA: 0x005ED680 File Offset: 0x005EB880
			[CallerCount(0)]
			public unsafe bool _GetSources_b__0(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeMethodInfoPtr__GetSources_b__0_Internal_Boolean_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196C0 RID: 104128 RVA: 0x005ED6D0 File Offset: 0x005EB8D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325077, XrefRangeEnd = 325083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RanchDroneSourceProgramLandPlot.Intermediate _GetSources_b__1(RanchMetadata.LandPlotMetadata m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Intermediate_LandPlotMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramLandPlot.Intermediate>(intPtr3) : null;
			}

			// Token: 0x060196C1 RID: 104129 RVA: 0x005ED720 File Offset: 0x005EB920
			[CallerCount(0)]
			public unsafe bool _GetSources_b__3(RanchDroneSourceProgramLandPlot.Intermediate o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(o);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeMethodInfoPtr__GetSources_b__3_Internal_Boolean_Intermediate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196C2 RID: 104130 RVA: 0x000D46F1 File Offset: 0x000D28F1
			public __c__DisplayClass7_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081DD RID: 33245
			// (get) Token: 0x060196C3 RID: 104131 RVA: 0x005ED770 File Offset: 0x005EB970
			// (set) Token: 0x060196C4 RID: 104132 RVA: 0x000D46FA File Offset: 0x000D28FA
			public unsafe RanchDroneSourceProgramLandPlot __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramLandPlot>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081DE RID: 33246
			// (get) Token: 0x060196C5 RID: 104133 RVA: 0x005ED7A0 File Offset: 0x005EB9A0
			// (set) Token: 0x060196C6 RID: 104134 RVA: 0x000D4719 File Offset: 0x000D2919
			public unsafe Predicate<IdentifiableType> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass7_0.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106CB RID: 67275
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x040106CC RID: 67276
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x040106CD RID: 67277
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106CE RID: 67278
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__0_Internal_Boolean_LandPlotMetadata_0;

			// Token: 0x040106CF RID: 67279
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_Internal_Intermediate_LandPlotMetadata_0;

			// Token: 0x040106D0 RID: 67280
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__3_Internal_Boolean_Intermediate_0;
		}

		// Token: 0x020017EC RID: 6124
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramLandPlot+<>c__DisplayClass8_0")]
		public sealed class __c__DisplayClass8_0 : Il2CppSystem.Object
		{
			// Token: 0x060196C7 RID: 104135 RVA: 0x005ED7D0 File Offset: 0x005EB9D0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass8_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr);
				RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr_predicate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr, "predicate");
				RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr, "<>4__this");
				RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr_metadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr, "metadata");
				RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr___9__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr, "<>9__1");
				RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr___9__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr, "<>9__4");
				RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr, 100695021);
				RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeMethodInfoPtr__GetSources_b__0_Internal_IEnumerable_1_Identifiable_TrackContainedIdentifiables_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr, 100695022);
				RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr, 100695023);
				RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeMethodInfoPtr__GetSources_b__4_Internal_Boolean_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr, 100695024);
			}

			// Token: 0x060196C8 RID: 104136 RVA: 0x005ED8B0 File Offset: 0x005EBAB0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass8_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060196C9 RID: 104137 RVA: 0x005ED8EC File Offset: 0x005EBAEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325083, XrefRangeEnd = 325138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<Identifiable> _GetSources_b__0(TrackContainedIdentifiables tracker)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tracker);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeMethodInfoPtr__GetSources_b__0_Internal_IEnumerable_1_Identifiable_TrackContainedIdentifiables_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Identifiable>>(intPtr3) : null;
			}

			// Token: 0x060196CA RID: 104138 RVA: 0x005ED93C File Offset: 0x005EBB3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325138, XrefRangeEnd = 325140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__1(KeyValuePair<IdentifiableType, HashSet<Identifiable>> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196CB RID: 104139 RVA: 0x005ED990 File Offset: 0x005EBB90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325140, XrefRangeEnd = 325149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetSources_b__4(Identifiable id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeMethodInfoPtr__GetSources_b__4_Internal_Boolean_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196CC RID: 104140 RVA: 0x000D4738 File Offset: 0x000D2938
			public __c__DisplayClass8_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081DF RID: 33247
			// (get) Token: 0x060196CD RID: 104141 RVA: 0x005ED9E0 File Offset: 0x005EBBE0
			// (set) Token: 0x060196CE RID: 104142 RVA: 0x000D4741 File Offset: 0x000D2941
			public unsafe Predicate<IdentifiableType> predicate
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr_predicate);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr_predicate), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081E0 RID: 33248
			// (get) Token: 0x060196CF RID: 104143 RVA: 0x005EDA10 File Offset: 0x005EBC10
			// (set) Token: 0x060196D0 RID: 104144 RVA: 0x000D4760 File Offset: 0x000D2960
			public unsafe RanchDroneSourceProgramLandPlot __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSourceProgramLandPlot>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081E1 RID: 33249
			// (get) Token: 0x060196D1 RID: 104145 RVA: 0x005EDA40 File Offset: 0x005EBC40
			// (set) Token: 0x060196D2 RID: 104146 RVA: 0x000D477F File Offset: 0x000D297F
			public unsafe RanchMetadata.LandPlotMetadata metadata
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr_metadata);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata.LandPlotMetadata>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr_metadata), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081E2 RID: 33250
			// (get) Token: 0x060196D3 RID: 104147 RVA: 0x005EDA70 File Offset: 0x005EBC70
			// (set) Token: 0x060196D4 RID: 104148 RVA: 0x000D479E File Offset: 0x000D299E
			public unsafe Func<KeyValuePair<IdentifiableType, HashSet<Identifiable>>, bool> __9__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr___9__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, HashSet<Identifiable>>, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr___9__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081E3 RID: 33251
			// (get) Token: 0x060196D5 RID: 104149 RVA: 0x005EDAA0 File Offset: 0x005EBCA0
			// (set) Token: 0x060196D6 RID: 104150 RVA: 0x000D47BD File Offset: 0x000D29BD
			public unsafe Func<Identifiable, bool> __9__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr___9__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Identifiable, bool>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramLandPlot.__c__DisplayClass8_0.NativeFieldInfoPtr___9__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106D1 RID: 67281
			private static readonly IntPtr NativeFieldInfoPtr_predicate;

			// Token: 0x040106D2 RID: 67282
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x040106D3 RID: 67283
			private static readonly IntPtr NativeFieldInfoPtr_metadata;

			// Token: 0x040106D4 RID: 67284
			private static readonly IntPtr NativeFieldInfoPtr___9__1;

			// Token: 0x040106D5 RID: 67285
			private static readonly IntPtr NativeFieldInfoPtr___9__4;

			// Token: 0x040106D6 RID: 67286
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106D7 RID: 67287
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__0_Internal_IEnumerable_1_Identifiable_TrackContainedIdentifiables_0;

			// Token: 0x040106D8 RID: 67288
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__1_Internal_Boolean_KeyValuePair_2_IdentifiableType_HashSet_1_Identifiable_0;

			// Token: 0x040106D9 RID: 67289
			private static readonly IntPtr NativeMethodInfoPtr__GetSources_b__4_Internal_Boolean_Identifiable_0;
		}
	}
}
