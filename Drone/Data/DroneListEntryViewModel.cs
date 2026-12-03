using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x02000894 RID: 2196
	public class DroneListEntryViewModel : Object
	{
		// Token: 0x0600B257 RID: 45655 RVA: 0x0031F570 File Offset: 0x0031D770
		// Note: this type is marked as 'beforefieldinit'.
		static DroneListEntryViewModel()
		{
			Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneListEntryViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr);
			DroneListEntryViewModel.NativeFieldInfoPtr_HighlightToggled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, "HighlightToggled");
			DroneListEntryViewModel.NativeFieldInfoPtr_GoToInMapRequested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, "GoToInMapRequested");
			DroneListEntryViewModel.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, "Type");
			DroneListEntryViewModel.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, "ActorId");
			DroneListEntryViewModel.NativeFieldInfoPtr_FuelLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, "FuelLevel");
			DroneListEntryViewModel.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, "SceneGroup");
			DroneListEntryViewModel.NativeFieldInfoPtr_Target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, "Target");
			DroneListEntryViewModel.NativeFieldInfoPtr_Source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, "Source");
			DroneListEntryViewModel.NativeFieldInfoPtr_Destination = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, "Destination");
			DroneListEntryViewModel.NativeFieldInfoPtr_Zone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, "Zone");
			DroneListEntryViewModel.NativeMethodInfoPtr_add_HighlightToggled_Public_add_Void_Action_2_DroneListEntryViewModel_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, 100685144);
			DroneListEntryViewModel.NativeMethodInfoPtr_remove_HighlightToggled_Public_rem_Void_Action_2_DroneListEntryViewModel_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, 100685145);
			DroneListEntryViewModel.NativeMethodInfoPtr_add_GoToInMapRequested_Public_add_Void_Action_1_DroneListEntryViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, 100685146);
			DroneListEntryViewModel.NativeMethodInfoPtr_remove_GoToInMapRequested_Public_rem_Void_Action_1_DroneListEntryViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, 100685147);
			DroneListEntryViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneListEntryViewModel_Int64_Il2CppReferenceArray_1_SceneGroup_DroneTargetDefinitions_DroneSourceDefinitions_DroneSinkDefinitions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, 100685148);
			DroneListEntryViewModel.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, 100685149);
			DroneListEntryViewModel.NativeMethodInfoPtr__ctor_Public_Void_DroneDirector_TimeDirector_StationDroneModelPair_IDroneUIDefinitionSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, 100685150);
			DroneListEntryViewModel.NativeMethodInfoPtr_HighlightInMap_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, 100685151);
			DroneListEntryViewModel.NativeMethodInfoPtr_UnhighlightInMap_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, 100685152);
			DroneListEntryViewModel.NativeMethodInfoPtr_GoToInMap_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr, 100685153);
		}

		// Token: 0x0600B258 RID: 45656 RVA: 0x0031F730 File Offset: 0x0031D930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226703, XrefRangeEnd = 226708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_HighlightToggled(Action<DroneListEntryViewModel, bool> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListEntryViewModel.NativeMethodInfoPtr_add_HighlightToggled_Public_add_Void_Action_2_DroneListEntryViewModel_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B259 RID: 45657 RVA: 0x0031F774 File Offset: 0x0031D974
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226708, XrefRangeEnd = 226713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_HighlightToggled(Action<DroneListEntryViewModel, bool> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListEntryViewModel.NativeMethodInfoPtr_remove_HighlightToggled_Public_rem_Void_Action_2_DroneListEntryViewModel_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B25A RID: 45658 RVA: 0x0031F7B8 File Offset: 0x0031D9B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226713, XrefRangeEnd = 226718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GoToInMapRequested(Action<DroneListEntryViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListEntryViewModel.NativeMethodInfoPtr_add_GoToInMapRequested_Public_add_Void_Action_1_DroneListEntryViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B25B RID: 45659 RVA: 0x0031F7FC File Offset: 0x0031D9FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226718, XrefRangeEnd = 226723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GoToInMapRequested(Action<DroneListEntryViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListEntryViewModel.NativeMethodInfoPtr_remove_GoToInMapRequested_Public_rem_Void_Action_1_DroneListEntryViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B25C RID: 45660 RVA: 0x0031F840 File Offset: 0x0031DA40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226723, XrefRangeEnd = 226730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneListEntryViewModel MakeSample(long actorId, Il2CppReferenceArray<SceneGroup> sceneGroups, DroneTargetDefinitions targets, DroneSourceDefinitions sources, DroneSinkDefinitions destinations)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroups);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targets);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sources);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinations);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListEntryViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneListEntryViewModel_Int64_Il2CppReferenceArray_1_SceneGroup_DroneTargetDefinitions_DroneSourceDefinitions_DroneSinkDefinitions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneListEntryViewModel>(intPtr3) : null;
		}

		// Token: 0x0600B25D RID: 45661 RVA: 0x0031F8CC File Offset: 0x0031DACC
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneListEntryViewModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListEntryViewModel.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B25E RID: 45662 RVA: 0x0031F908 File Offset: 0x0031DB08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 226750, RefRangeEnd = 226751, XrefRangeStart = 226730, XrefRangeEnd = 226750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneListEntryViewModel(DroneDirector droneDirector, TimeDirector timeDirector, DroneDirector.StationDroneModelPair stationAndModel, IDroneUIDefinitionSource definitionSource) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneListEntryViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneDirector);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDirector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(stationAndModel));
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(definitionSource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListEntryViewModel.NativeMethodInfoPtr__ctor_Public_Void_DroneDirector_TimeDirector_StationDroneModelPair_IDroneUIDefinitionSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B25F RID: 45663 RVA: 0x0031F990 File Offset: 0x0031DB90
		[CallerCount(0)]
		public unsafe void HighlightInMap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListEntryViewModel.NativeMethodInfoPtr_HighlightInMap_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B260 RID: 45664 RVA: 0x0031F9C4 File Offset: 0x0031DBC4
		[CallerCount(0)]
		public unsafe void UnhighlightInMap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListEntryViewModel.NativeMethodInfoPtr_UnhighlightInMap_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B261 RID: 45665 RVA: 0x0031F9F8 File Offset: 0x0031DBF8
		[CallerCount(0)]
		public unsafe void GoToInMap()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListEntryViewModel.NativeMethodInfoPtr_GoToInMap_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B262 RID: 45666 RVA: 0x0005F5D0 File Offset: 0x0005D7D0
		public DroneListEntryViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003801 RID: 14337
		// (get) Token: 0x0600B263 RID: 45667 RVA: 0x0031FA2C File Offset: 0x0031DC2C
		// (set) Token: 0x0600B264 RID: 45668 RVA: 0x0005F5D9 File Offset: 0x0005D7D9
		public unsafe Action<DroneListEntryViewModel, bool> HighlightToggled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_HighlightToggled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneListEntryViewModel, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_HighlightToggled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003802 RID: 14338
		// (get) Token: 0x0600B265 RID: 45669 RVA: 0x0031FA5C File Offset: 0x0031DC5C
		// (set) Token: 0x0600B266 RID: 45670 RVA: 0x0005F5F8 File Offset: 0x0005D7F8
		public unsafe Action<DroneListEntryViewModel> GoToInMapRequested
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_GoToInMapRequested);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneListEntryViewModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_GoToInMapRequested), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003803 RID: 14339
		// (get) Token: 0x0600B267 RID: 45671 RVA: 0x0031FA8C File Offset: 0x0031DC8C
		// (set) Token: 0x0600B268 RID: 45672 RVA: 0x0005F617 File Offset: 0x0005D817
		public unsafe DroneType Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_Type)) = value;
			}
		}

		// Token: 0x17003804 RID: 14340
		// (get) Token: 0x0600B269 RID: 45673 RVA: 0x0031FAB4 File Offset: 0x0031DCB4
		// (set) Token: 0x0600B26A RID: 45674 RVA: 0x0005F632 File Offset: 0x0005D832
		public unsafe ActorId ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x17003805 RID: 14341
		// (get) Token: 0x0600B26B RID: 45675 RVA: 0x0031FADC File Offset: 0x0031DCDC
		// (set) Token: 0x0600B26C RID: 45676 RVA: 0x0005F64D File Offset: 0x0005D84D
		public unsafe float FuelLevel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_FuelLevel);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_FuelLevel)) = value;
			}
		}

		// Token: 0x17003806 RID: 14342
		// (get) Token: 0x0600B26D RID: 45677 RVA: 0x0031FB04 File Offset: 0x0031DD04
		// (set) Token: 0x0600B26E RID: 45678 RVA: 0x0005F668 File Offset: 0x0005D868
		public unsafe SceneGroup SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_SceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_SceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003807 RID: 14343
		// (get) Token: 0x0600B26F RID: 45679 RVA: 0x0031FB34 File Offset: 0x0031DD34
		// (set) Token: 0x0600B270 RID: 45680 RVA: 0x0005F687 File Offset: 0x0005D887
		public unsafe DroneProgramReadOnlyTargetViewModel Target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_Target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramReadOnlyTargetViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_Target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003808 RID: 14344
		// (get) Token: 0x0600B271 RID: 45681 RVA: 0x0031FB64 File Offset: 0x0031DD64
		// (set) Token: 0x0600B272 RID: 45682 RVA: 0x0005F6A6 File Offset: 0x0005D8A6
		public unsafe DroneProgramReadOnlySourceViewModel Source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_Source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramReadOnlySourceViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_Source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003809 RID: 14345
		// (get) Token: 0x0600B273 RID: 45683 RVA: 0x0031FB94 File Offset: 0x0031DD94
		// (set) Token: 0x0600B274 RID: 45684 RVA: 0x0005F6C5 File Offset: 0x0005D8C5
		public unsafe DroneProgramReadOnlyDestinationViewModel Destination
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_Destination);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramReadOnlyDestinationViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_Destination), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700380A RID: 14346
		// (get) Token: 0x0600B275 RID: 45685 RVA: 0x0031FBC4 File Offset: 0x0031DDC4
		// (set) Token: 0x0600B276 RID: 45686 RVA: 0x0005F6E4 File Offset: 0x0005D8E4
		public unsafe ZoneDefinition Zone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_Zone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListEntryViewModel.NativeFieldInfoPtr_Zone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040074B9 RID: 29881
		private static readonly IntPtr NativeFieldInfoPtr_HighlightToggled;

		// Token: 0x040074BA RID: 29882
		private static readonly IntPtr NativeFieldInfoPtr_GoToInMapRequested;

		// Token: 0x040074BB RID: 29883
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x040074BC RID: 29884
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x040074BD RID: 29885
		private static readonly IntPtr NativeFieldInfoPtr_FuelLevel;

		// Token: 0x040074BE RID: 29886
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x040074BF RID: 29887
		private static readonly IntPtr NativeFieldInfoPtr_Target;

		// Token: 0x040074C0 RID: 29888
		private static readonly IntPtr NativeFieldInfoPtr_Source;

		// Token: 0x040074C1 RID: 29889
		private static readonly IntPtr NativeFieldInfoPtr_Destination;

		// Token: 0x040074C2 RID: 29890
		private static readonly IntPtr NativeFieldInfoPtr_Zone;

		// Token: 0x040074C3 RID: 29891
		private static readonly IntPtr NativeMethodInfoPtr_add_HighlightToggled_Public_add_Void_Action_2_DroneListEntryViewModel_Boolean_0;

		// Token: 0x040074C4 RID: 29892
		private static readonly IntPtr NativeMethodInfoPtr_remove_HighlightToggled_Public_rem_Void_Action_2_DroneListEntryViewModel_Boolean_0;

		// Token: 0x040074C5 RID: 29893
		private static readonly IntPtr NativeMethodInfoPtr_add_GoToInMapRequested_Public_add_Void_Action_1_DroneListEntryViewModel_0;

		// Token: 0x040074C6 RID: 29894
		private static readonly IntPtr NativeMethodInfoPtr_remove_GoToInMapRequested_Public_rem_Void_Action_1_DroneListEntryViewModel_0;

		// Token: 0x040074C7 RID: 29895
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_DroneListEntryViewModel_Int64_Il2CppReferenceArray_1_SceneGroup_DroneTargetDefinitions_DroneSourceDefinitions_DroneSinkDefinitions_0;

		// Token: 0x040074C8 RID: 29896
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040074C9 RID: 29897
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneDirector_TimeDirector_StationDroneModelPair_IDroneUIDefinitionSource_0;

		// Token: 0x040074CA RID: 29898
		private static readonly IntPtr NativeMethodInfoPtr_HighlightInMap_Public_Void_0;

		// Token: 0x040074CB RID: 29899
		private static readonly IntPtr NativeMethodInfoPtr_UnhighlightInMap_Public_Void_0;

		// Token: 0x040074CC RID: 29900
		private static readonly IntPtr NativeMethodInfoPtr_GoToInMap_Public_Void_0;
	}
}
