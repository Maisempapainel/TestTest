using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x02000895 RID: 2197
	public class DroneListViewModel : Object
	{
		// Token: 0x0600B277 RID: 45687 RVA: 0x0031FBF4 File Offset: 0x0031DDF4
		// Note: this type is marked as 'beforefieldinit'.
		static DroneListViewModel()
		{
			Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneListViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr);
			DroneListViewModel.NativeFieldInfoPtr_EntryHighlightToggled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, "EntryHighlightToggled");
			DroneListViewModel.NativeFieldInfoPtr_GoToEntryInMapRequested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, "GoToEntryInMapRequested");
			DroneListViewModel.NativeFieldInfoPtr__drones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, "_drones");
			DroneListViewModel.NativeMethodInfoPtr_add_EntryHighlightToggled_Public_add_Void_Action_2_DroneListEntryViewModel_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685154);
			DroneListViewModel.NativeMethodInfoPtr_remove_EntryHighlightToggled_Public_rem_Void_Action_2_DroneListEntryViewModel_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685155);
			DroneListViewModel.NativeMethodInfoPtr_add_GoToEntryInMapRequested_Public_add_Void_Action_1_DroneListEntryViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685156);
			DroneListViewModel.NativeMethodInfoPtr_remove_GoToEntryInMapRequested_Public_rem_Void_Action_1_DroneListEntryViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685157);
			DroneListViewModel.NativeMethodInfoPtr_get_Drones_Public_get_IReadOnlyList_1_DroneListEntryViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685158);
			DroneListViewModel.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685159);
			DroneListViewModel.NativeMethodInfoPtr__ctor_Public_Void_DroneDirector_TimeDirector_IDroneUIDefinitionSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685160);
			DroneListViewModel.NativeMethodInfoPtr_ForwardGoToRequested_Private_Void_DroneListEntryViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685161);
			DroneListViewModel.NativeMethodInfoPtr_ForwardEntryHighlightToggled_Private_Void_DroneListEntryViewModel_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685162);
			DroneListViewModel.NativeMethodInfoPtr_MakeIds_Private_Static_IEnumerable_1_Int64_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685163);
			DroneListViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneListViewModel_IDroneUIDefinitionSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685164);
			DroneListViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneListViewModel_IEnumerable_1_Int64_IDroneUIDefinitionSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, 100685165);
		}

		// Token: 0x0600B278 RID: 45688 RVA: 0x0031FD50 File Offset: 0x0031DF50
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 226776, RefRangeEnd = 226777, XrefRangeStart = 226771, XrefRangeEnd = 226776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_EntryHighlightToggled(Action<DroneListEntryViewModel, bool> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr_add_EntryHighlightToggled_Public_add_Void_Action_2_DroneListEntryViewModel_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B279 RID: 45689 RVA: 0x0031FD94 File Offset: 0x0031DF94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226777, XrefRangeEnd = 226782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_EntryHighlightToggled(Action<DroneListEntryViewModel, bool> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr_remove_EntryHighlightToggled_Public_rem_Void_Action_2_DroneListEntryViewModel_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B27A RID: 45690 RVA: 0x0031FDD8 File Offset: 0x0031DFD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 226787, RefRangeEnd = 226788, XrefRangeStart = 226782, XrefRangeEnd = 226787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_GoToEntryInMapRequested(Action<DroneListEntryViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr_add_GoToEntryInMapRequested_Public_add_Void_Action_1_DroneListEntryViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B27B RID: 45691 RVA: 0x0031FE1C File Offset: 0x0031E01C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226788, XrefRangeEnd = 226793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_GoToEntryInMapRequested(Action<DroneListEntryViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr_remove_GoToEntryInMapRequested_Public_rem_Void_Action_1_DroneListEntryViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700380E RID: 14350
		// (get) Token: 0x0600B27C RID: 45692 RVA: 0x0031FE60 File Offset: 0x0031E060
		public unsafe IReadOnlyList<DroneListEntryViewModel> Drones
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr_get_Drones_Public_get_IReadOnlyList_1_DroneListEntryViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DroneListEntryViewModel>>(intPtr3) : null;
			}
		}

		// Token: 0x0600B27D RID: 45693 RVA: 0x0031FEA0 File Offset: 0x0031E0A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226793, XrefRangeEnd = 226801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneListViewModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B27E RID: 45694 RVA: 0x0031FEDC File Offset: 0x0031E0DC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 226858, RefRangeEnd = 226861, XrefRangeStart = 226801, XrefRangeEnd = 226858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneListViewModel(DroneDirector droneDirector, TimeDirector timeDirector, IDroneUIDefinitionSource definitionSource) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneDirector);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDirector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(definitionSource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr__ctor_Public_Void_DroneDirector_TimeDirector_IDroneUIDefinitionSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B27F RID: 45695 RVA: 0x0031FF4C File Offset: 0x0031E14C
		[CallerCount(0)]
		public unsafe void ForwardGoToRequested(DroneListEntryViewModel entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr_ForwardGoToRequested_Private_Void_DroneListEntryViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B280 RID: 45696 RVA: 0x0031FF90 File Offset: 0x0031E190
		[CallerCount(0)]
		public unsafe void ForwardEntryHighlightToggled(DroneListEntryViewModel entry, bool shouldHighlight)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shouldHighlight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr_ForwardEntryHighlightToggled_Private_Void_DroneListEntryViewModel_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B281 RID: 45697 RVA: 0x0031FFE0 File Offset: 0x0031E1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226861, XrefRangeEnd = 226866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<long> MakeIds(int count)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr_MakeIds_Private_Static_IEnumerable_1_Int64_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<long>>(intPtr3) : null;
		}

		// Token: 0x0600B282 RID: 45698 RVA: 0x00320020 File Offset: 0x0031E220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226866, XrefRangeEnd = 226887, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneListViewModel MakeSample(IDroneUIDefinitionSource sources)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sources);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneListViewModel_IDroneUIDefinitionSource_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneListViewModel>(intPtr3) : null;
		}

		// Token: 0x0600B283 RID: 45699 RVA: 0x00320064 File Offset: 0x0031E264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226887, XrefRangeEnd = 226898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneListViewModel MakeSample(IEnumerable<long> actorIdSource, IDroneUIDefinitionSource sampleSources)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actorIdSource);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sampleSources);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel.NativeMethodInfoPtr_MakeSample_Public_Static_DroneListViewModel_IEnumerable_1_Int64_IDroneUIDefinitionSource_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneListViewModel>(intPtr3) : null;
		}

		// Token: 0x0600B284 RID: 45700 RVA: 0x0005F703 File Offset: 0x0005D903
		public DroneListViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700380B RID: 14347
		// (get) Token: 0x0600B285 RID: 45701 RVA: 0x003200BC File Offset: 0x0031E2BC
		// (set) Token: 0x0600B286 RID: 45702 RVA: 0x0005F70C File Offset: 0x0005D90C
		public unsafe Action<DroneListEntryViewModel, bool> EntryHighlightToggled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel.NativeFieldInfoPtr_EntryHighlightToggled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneListEntryViewModel, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel.NativeFieldInfoPtr_EntryHighlightToggled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700380C RID: 14348
		// (get) Token: 0x0600B287 RID: 45703 RVA: 0x003200EC File Offset: 0x0031E2EC
		// (set) Token: 0x0600B288 RID: 45704 RVA: 0x0005F72B File Offset: 0x0005D92B
		public unsafe Action<DroneListEntryViewModel> GoToEntryInMapRequested
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel.NativeFieldInfoPtr_GoToEntryInMapRequested);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneListEntryViewModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel.NativeFieldInfoPtr_GoToEntryInMapRequested), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700380D RID: 14349
		// (get) Token: 0x0600B289 RID: 45705 RVA: 0x0032011C File Offset: 0x0031E31C
		// (set) Token: 0x0600B28A RID: 45706 RVA: 0x0005F74A File Offset: 0x0005D94A
		public unsafe List<DroneListEntryViewModel> _drones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel.NativeFieldInfoPtr__drones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneListEntryViewModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel.NativeFieldInfoPtr__drones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040074CD RID: 29901
		private static readonly IntPtr NativeFieldInfoPtr_EntryHighlightToggled;

		// Token: 0x040074CE RID: 29902
		private static readonly IntPtr NativeFieldInfoPtr_GoToEntryInMapRequested;

		// Token: 0x040074CF RID: 29903
		private static readonly IntPtr NativeFieldInfoPtr__drones;

		// Token: 0x040074D0 RID: 29904
		private static readonly IntPtr NativeMethodInfoPtr_add_EntryHighlightToggled_Public_add_Void_Action_2_DroneListEntryViewModel_Boolean_0;

		// Token: 0x040074D1 RID: 29905
		private static readonly IntPtr NativeMethodInfoPtr_remove_EntryHighlightToggled_Public_rem_Void_Action_2_DroneListEntryViewModel_Boolean_0;

		// Token: 0x040074D2 RID: 29906
		private static readonly IntPtr NativeMethodInfoPtr_add_GoToEntryInMapRequested_Public_add_Void_Action_1_DroneListEntryViewModel_0;

		// Token: 0x040074D3 RID: 29907
		private static readonly IntPtr NativeMethodInfoPtr_remove_GoToEntryInMapRequested_Public_rem_Void_Action_1_DroneListEntryViewModel_0;

		// Token: 0x040074D4 RID: 29908
		private static readonly IntPtr NativeMethodInfoPtr_get_Drones_Public_get_IReadOnlyList_1_DroneListEntryViewModel_0;

		// Token: 0x040074D5 RID: 29909
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040074D6 RID: 29910
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneDirector_TimeDirector_IDroneUIDefinitionSource_0;

		// Token: 0x040074D7 RID: 29911
		private static readonly IntPtr NativeMethodInfoPtr_ForwardGoToRequested_Private_Void_DroneListEntryViewModel_0;

		// Token: 0x040074D8 RID: 29912
		private static readonly IntPtr NativeMethodInfoPtr_ForwardEntryHighlightToggled_Private_Void_DroneListEntryViewModel_Boolean_0;

		// Token: 0x040074D9 RID: 29913
		private static readonly IntPtr NativeMethodInfoPtr_MakeIds_Private_Static_IEnumerable_1_Int64_Int32_0;

		// Token: 0x040074DA RID: 29914
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_DroneListViewModel_IDroneUIDefinitionSource_0;

		// Token: 0x040074DB RID: 29915
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_DroneListViewModel_IEnumerable_1_Int64_IDroneUIDefinitionSource_0;

		// Token: 0x0200159F RID: 5535
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.Data.DroneListViewModel+<MakeIds>d__13")]
		public sealed class _MakeIds_d__13 : Object
		{
			// Token: 0x060176AC RID: 95916 RVA: 0x0058A790 File Offset: 0x00588990
			// Note: this type is marked as 'beforefieldinit'.
			static _MakeIds_d__13()
			{
				Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneListViewModel>.NativeClassPtr, "<MakeIds>d__13");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr);
				DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, "<>1__state");
				DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, "<>2__current");
				DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, "<>l__initialThreadId");
				DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, "count");
				DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___3__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, "<>3__count");
				DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr__index_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, "<index>5__2");
				DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, 100685166);
				DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, 100685167);
				DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, 100685168);
				DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Int64__get_Current_Private_Virtual_Final_New_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, 100685169);
				DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, 100685170);
				DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, 100685171);
				DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Int64__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, 100685172);
				DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr, 100685173);
			}

			// Token: 0x060176AD RID: 95917 RVA: 0x0058A8D4 File Offset: 0x00588AD4
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _MakeIds_d__13(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneListViewModel._MakeIds_d__13>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176AE RID: 95918 RVA: 0x0058A91C File Offset: 0x00588B1C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176AF RID: 95919 RVA: 0x0058A950 File Offset: 0x00588B50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226751, XrefRangeEnd = 226757, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17007869 RID: 30825
			// (get) Token: 0x060176B0 RID: 95920 RVA: 0x0058A98C File Offset: 0x00588B8C
			public unsafe long Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Int64__get_Current_Private_Virtual_Final_New_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060176B1 RID: 95921 RVA: 0x0058A9C8 File Offset: 0x00588BC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226757, XrefRangeEnd = 226762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700786A RID: 30826
			// (get) Token: 0x060176B2 RID: 95922 RVA: 0x0058A9FC File Offset: 0x00588BFC
			public unsafe Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226762, XrefRangeEnd = 226764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060176B3 RID: 95923 RVA: 0x0058AA3C File Offset: 0x00588C3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226764, XrefRangeEnd = 226771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<long> System_Collections_Generic_IEnumerable_System_Int64__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Int64__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<long>>(intPtr3) : null;
			}

			// Token: 0x060176B4 RID: 95924 RVA: 0x0058AA7C File Offset: 0x00588C7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListViewModel._MakeIds_d__13.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060176B5 RID: 95925 RVA: 0x000C69E5 File Offset: 0x000C4BE5
			public _MakeIds_d__13(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007863 RID: 30819
			// (get) Token: 0x060176B6 RID: 95926 RVA: 0x0058AABC File Offset: 0x00588CBC
			// (set) Token: 0x060176B7 RID: 95927 RVA: 0x000C69EE File Offset: 0x000C4BEE
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17007864 RID: 30820
			// (get) Token: 0x060176B8 RID: 95928 RVA: 0x0058AAE4 File Offset: 0x00588CE4
			// (set) Token: 0x060176B9 RID: 95929 RVA: 0x000C6A09 File Offset: 0x000C4C09
			public unsafe long __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___2__current);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___2__current)) = value;
				}
			}

			// Token: 0x17007865 RID: 30821
			// (get) Token: 0x060176BA RID: 95930 RVA: 0x0058AB0C File Offset: 0x00588D0C
			// (set) Token: 0x060176BB RID: 95931 RVA: 0x000C6A24 File Offset: 0x000C4C24
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x17007866 RID: 30822
			// (get) Token: 0x060176BC RID: 95932 RVA: 0x0058AB34 File Offset: 0x00588D34
			// (set) Token: 0x060176BD RID: 95933 RVA: 0x000C6A3F File Offset: 0x000C4C3F
			public unsafe int count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr_count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr_count)) = value;
				}
			}

			// Token: 0x17007867 RID: 30823
			// (get) Token: 0x060176BE RID: 95934 RVA: 0x0058AB5C File Offset: 0x00588D5C
			// (set) Token: 0x060176BF RID: 95935 RVA: 0x000C6A5A File Offset: 0x000C4C5A
			public unsafe int __3__count
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___3__count);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr___3__count)) = value;
				}
			}

			// Token: 0x17007868 RID: 30824
			// (get) Token: 0x060176C0 RID: 95936 RVA: 0x0058AB84 File Offset: 0x00588D84
			// (set) Token: 0x060176C1 RID: 95937 RVA: 0x000C6A75 File Offset: 0x000C4C75
			public unsafe int _index_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr__index_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListViewModel._MakeIds_d__13.NativeFieldInfoPtr__index_5__2)) = value;
				}
			}

			// Token: 0x0400F276 RID: 62070
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400F277 RID: 62071
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400F278 RID: 62072
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x0400F279 RID: 62073
			private static readonly IntPtr NativeFieldInfoPtr_count;

			// Token: 0x0400F27A RID: 62074
			private static readonly IntPtr NativeFieldInfoPtr___3__count;

			// Token: 0x0400F27B RID: 62075
			private static readonly IntPtr NativeFieldInfoPtr__index_5__2;

			// Token: 0x0400F27C RID: 62076
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400F27D RID: 62077
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400F27E RID: 62078
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400F27F RID: 62079
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Int64__get_Current_Private_Virtual_Final_New_get_Int64_0;

			// Token: 0x0400F280 RID: 62080
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400F281 RID: 62081
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400F282 RID: 62082
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_System_Int64__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Int64_0;

			// Token: 0x0400F283 RID: 62083
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
