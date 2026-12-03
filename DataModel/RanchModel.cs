using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Ranch;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D35 RID: 3381
	public class RanchModel : Object
	{
		// Token: 0x060117B7 RID: 71607 RVA: 0x0046A8E8 File Offset: 0x00468AE8
		// Note: this type is marked as 'beforefieldinit'.
		static RanchModel()
		{
			Il2CppClassPointerStore<RanchModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "RanchModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchModel>.NativeClassPtr);
			RanchModel.NativeFieldInfoPtr__participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, "_participant");
			RanchModel.NativeFieldInfoPtr__appliedPalettes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, "_appliedPalettes");
			RanchModel.NativeFieldInfoPtr__ranchCells = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, "_ranchCells");
			RanchModel.NativeFieldInfoPtr__allPalettes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, "_allPalettes");
			RanchModel.NativeFieldInfoPtr__allTargets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, "_allTargets");
			RanchModel.NativeMethodInfoPtr_Configure_Public_Void_PaletteList_PaletteTargetList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697727);
			RanchModel.NativeMethodInfoPtr_SetParticipant_Public_Void_IParticipant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697728);
			RanchModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697729);
			RanchModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697730);
			RanchModel.NativeMethodInfoPtr_InitializeRanchCellModel_Private_RanchCellModel_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697731);
			RanchModel.NativeMethodInfoPtr_RegisterRanchCell_Public_Void_String_Participant_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697732);
			RanchModel.NativeMethodInfoPtr_UnregisterRanchCell_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697733);
			RanchModel.NativeMethodInfoPtr_SetPalette_Public_Void_PaletteTarget_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697734);
			RanchModel.NativeMethodInfoPtr_GetPaletteForTarget_Public_Palette_PaletteTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697735);
			RanchModel.NativeMethodInfoPtr_GetAllAppliedPalettes_Public_IEnumerable_1_Palette_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697736);
			RanchModel.NativeMethodInfoPtr_Push_Public_Void_Dictionary_2_String_String_Dictionary_2_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697737);
			RanchModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Dictionary_2_String_String_byref_Dictionary_2_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697738);
			RanchModel.NativeMethodInfoPtr_ApplyPalettes_Public_Void_IReadOnlyDictionary_2_PaletteTarget_IPaletteApplicator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697739);
			RanchModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, 100697740);
		}

		// Token: 0x060117B8 RID: 71608 RVA: 0x0046AA94 File Offset: 0x00468C94
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 68901, RefRangeEnd = 68904, XrefRangeStart = 68901, XrefRangeEnd = 68904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Configure(PaletteList palettes, PaletteTargetList targets)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(palettes);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_Configure_Public_Void_PaletteList_PaletteTargetList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117B9 RID: 71609 RVA: 0x0046AAE8 File Offset: 0x00468CE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 77977, RefRangeEnd = 77979, XrefRangeStart = 77977, XrefRangeEnd = 77979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(RanchModel.IParticipant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_SetParticipant_Public_Void_IParticipant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117BA RID: 71610 RVA: 0x0046AB2C File Offset: 0x00468D2C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 350820, RefRangeEnd = 350822, XrefRangeStart = 350797, XrefRangeEnd = 350820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117BB RID: 71611 RVA: 0x0046AB60 File Offset: 0x00468D60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 350845, RefRangeEnd = 350847, XrefRangeStart = 350822, XrefRangeEnd = 350845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117BC RID: 71612 RVA: 0x0046AB94 File Offset: 0x00468D94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 350858, RefRangeEnd = 350860, XrefRangeStart = 350847, XrefRangeEnd = 350858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchCellModel InitializeRanchCellModel(string cellId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(cellId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_InitializeRanchCellModel_Private_RanchCellModel_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchCellModel>(intPtr3) : null;
		}

		// Token: 0x060117BD RID: 71613 RVA: 0x0046ABE4 File Offset: 0x00468DE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350872, RefRangeEnd = 350873, XrefRangeStart = 350860, XrefRangeEnd = 350872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterRanchCell(string cellId, RanchCellModel.Participant participant, bool expectingPush)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(cellId);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(participant);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expectingPush;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_RegisterRanchCell_Public_Void_String_Participant_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117BE RID: 71614 RVA: 0x0046AC48 File Offset: 0x00468E48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350878, RefRangeEnd = 350879, XrefRangeStart = 350873, XrefRangeEnd = 350878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterRanchCell(string cellId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(cellId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_UnregisterRanchCell_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117BF RID: 71615 RVA: 0x0046AC8C File Offset: 0x00468E8C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 350883, RefRangeEnd = 350886, XrefRangeStart = 350879, XrefRangeEnd = 350883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetPalette(PaletteTarget target, Palette palette)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(palette);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_SetPalette_Public_Void_PaletteTarget_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117C0 RID: 71616 RVA: 0x0046ACE0 File Offset: 0x00468EE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350889, RefRangeEnd = 350890, XrefRangeStart = 350886, XrefRangeEnd = 350889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Palette GetPaletteForTarget(PaletteTarget target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_GetPaletteForTarget_Public_Palette_PaletteTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Palette>(intPtr3) : null;
		}

		// Token: 0x060117C1 RID: 71617 RVA: 0x0046AD30 File Offset: 0x00468F30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350894, RefRangeEnd = 350895, XrefRangeStart = 350890, XrefRangeEnd = 350894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<Palette> GetAllAppliedPalettes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_GetAllAppliedPalettes_Public_IEnumerable_1_Palette_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Palette>>(intPtr3) : null;
		}

		// Token: 0x060117C2 RID: 71618 RVA: 0x0046AD70 File Offset: 0x00468F70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350948, RefRangeEnd = 350949, XrefRangeStart = 350895, XrefRangeEnd = 350948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(Dictionary<string, string> palettes, Dictionary<string, double> cellHibernationTimes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(palettes);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cellHibernationTimes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_Push_Public_Void_Dictionary_2_String_String_Dictionary_2_String_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117C3 RID: 71619 RVA: 0x0046ADC4 File Offset: 0x00468FC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351009, RefRangeEnd = 351010, XrefRangeStart = 350949, XrefRangeEnd = 351009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out Dictionary<string, string> palettes, out Dictionary<string, double> cellHibernationTimes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Dictionary_2_String_String_byref_Dictionary_2_String_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			palettes = ((intPtr5 == 0) ? null : new Dictionary<string, string>(intPtr5));
			IntPtr intPtr6 = intPtr2;
			cellHibernationTimes = ((intPtr6 == 0) ? null : new Dictionary<string, double>(intPtr6));
		}

		// Token: 0x060117C4 RID: 71620 RVA: 0x0046AE38 File Offset: 0x00469038
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351034, RefRangeEnd = 351035, XrefRangeStart = 351010, XrefRangeEnd = 351034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPalettes(IReadOnlyDictionary<PaletteTarget, IPaletteApplicator> applicators)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(applicators);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr_ApplyPalettes_Public_Void_IReadOnlyDictionary_2_PaletteTarget_IPaletteApplicator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117C5 RID: 71621 RVA: 0x0046AE7C File Offset: 0x0046907C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351050, RefRangeEnd = 351051, XrefRangeStart = 351035, XrefRangeEnd = 351050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117C6 RID: 71622 RVA: 0x00095A72 File Offset: 0x00093C72
		public RanchModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A48 RID: 23112
		// (get) Token: 0x060117C7 RID: 71623 RVA: 0x0046AEB8 File Offset: 0x004690B8
		// (set) Token: 0x060117C8 RID: 71624 RVA: 0x00095A7B File Offset: 0x00093C7B
		public unsafe RanchModel.IParticipant _participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchModel.NativeFieldInfoPtr__participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchModel.IParticipant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchModel.NativeFieldInfoPtr__participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A49 RID: 23113
		// (get) Token: 0x060117C9 RID: 71625 RVA: 0x0046AEE8 File Offset: 0x004690E8
		// (set) Token: 0x060117CA RID: 71626 RVA: 0x00095A9A File Offset: 0x00093C9A
		public unsafe Dictionary<PaletteTarget, Palette> _appliedPalettes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchModel.NativeFieldInfoPtr__appliedPalettes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<PaletteTarget, Palette>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchModel.NativeFieldInfoPtr__appliedPalettes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A4A RID: 23114
		// (get) Token: 0x060117CB RID: 71627 RVA: 0x0046AF18 File Offset: 0x00469118
		// (set) Token: 0x060117CC RID: 71628 RVA: 0x00095AB9 File Offset: 0x00093CB9
		public unsafe Dictionary<string, RanchCellModel> _ranchCells
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchModel.NativeFieldInfoPtr__ranchCells);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, RanchCellModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchModel.NativeFieldInfoPtr__ranchCells), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A4B RID: 23115
		// (get) Token: 0x060117CD RID: 71629 RVA: 0x0046AF48 File Offset: 0x00469148
		// (set) Token: 0x060117CE RID: 71630 RVA: 0x00095AD8 File Offset: 0x00093CD8
		public unsafe PaletteList _allPalettes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchModel.NativeFieldInfoPtr__allPalettes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchModel.NativeFieldInfoPtr__allPalettes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A4C RID: 23116
		// (get) Token: 0x060117CF RID: 71631 RVA: 0x0046AF78 File Offset: 0x00469178
		// (set) Token: 0x060117D0 RID: 71632 RVA: 0x00095AF7 File Offset: 0x00093CF7
		public unsafe PaletteTargetList _allTargets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchModel.NativeFieldInfoPtr__allTargets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PaletteTargetList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchModel.NativeFieldInfoPtr__allTargets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B5BB RID: 46523
		private static readonly IntPtr NativeFieldInfoPtr__participant;

		// Token: 0x0400B5BC RID: 46524
		private static readonly IntPtr NativeFieldInfoPtr__appliedPalettes;

		// Token: 0x0400B5BD RID: 46525
		private static readonly IntPtr NativeFieldInfoPtr__ranchCells;

		// Token: 0x0400B5BE RID: 46526
		private static readonly IntPtr NativeFieldInfoPtr__allPalettes;

		// Token: 0x0400B5BF RID: 46527
		private static readonly IntPtr NativeFieldInfoPtr__allTargets;

		// Token: 0x0400B5C0 RID: 46528
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Void_PaletteList_PaletteTargetList_0;

		// Token: 0x0400B5C1 RID: 46529
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_IParticipant_0;

		// Token: 0x0400B5C2 RID: 46530
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B5C3 RID: 46531
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B5C4 RID: 46532
		private static readonly IntPtr NativeMethodInfoPtr_InitializeRanchCellModel_Private_RanchCellModel_String_0;

		// Token: 0x0400B5C5 RID: 46533
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRanchCell_Public_Void_String_Participant_Boolean_0;

		// Token: 0x0400B5C6 RID: 46534
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterRanchCell_Public_Void_String_0;

		// Token: 0x0400B5C7 RID: 46535
		private static readonly IntPtr NativeMethodInfoPtr_SetPalette_Public_Void_PaletteTarget_Palette_0;

		// Token: 0x0400B5C8 RID: 46536
		private static readonly IntPtr NativeMethodInfoPtr_GetPaletteForTarget_Public_Palette_PaletteTarget_0;

		// Token: 0x0400B5C9 RID: 46537
		private static readonly IntPtr NativeMethodInfoPtr_GetAllAppliedPalettes_Public_IEnumerable_1_Palette_0;

		// Token: 0x0400B5CA RID: 46538
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Dictionary_2_String_String_Dictionary_2_String_Double_0;

		// Token: 0x0400B5CB RID: 46539
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Dictionary_2_String_String_byref_Dictionary_2_String_Double_0;

		// Token: 0x0400B5CC RID: 46540
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPalettes_Public_Void_IReadOnlyDictionary_2_PaletteTarget_IPaletteApplicator_0;

		// Token: 0x0400B5CD RID: 46541
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200189B RID: 6299
		public class IParticipant : Il2CppObjectBase
		{
			// Token: 0x06019C93 RID: 105619 RVA: 0x000D7545 File Offset: 0x000D5745
			// Note: this type is marked as 'beforefieldinit'.
			static IParticipant()
			{
				Il2CppClassPointerStore<RanchModel.IParticipant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchModel>.NativeClassPtr, "IParticipant");
				RanchModel.IParticipant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RanchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel.IParticipant>.NativeClassPtr, 100697741);
				RanchModel.IParticipant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RanchModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchModel.IParticipant>.NativeClassPtr, 100697742);
			}

			// Token: 0x06019C94 RID: 105620 RVA: 0x005FEA80 File Offset: 0x005FCC80
			[CallerCount(0)]
			public unsafe virtual void InitModel(RanchModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchModel.IParticipant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RanchModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C95 RID: 105621 RVA: 0x005FEAD0 File Offset: 0x005FCCD0
			[CallerCount(0)]
			public unsafe virtual void SetModel(RanchModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchModel.IParticipant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RanchModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C96 RID: 105622 RVA: 0x000D7583 File Offset: 0x000D5783
			public IParticipant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A44 RID: 68164
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RanchModel_0;

			// Token: 0x04010A45 RID: 68165
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RanchModel_0;
		}
	}
}
