using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D05 RID: 3333
	public class AppearancesModel : Object
	{
		// Token: 0x06011282 RID: 70274 RVA: 0x00455A9C File Offset: 0x00453C9C
		// Note: this type is marked as 'beforefieldinit'.
		static AppearancesModel()
		{
			Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "AppearancesModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr);
			AppearancesModel.NativeFieldInfoPtr_unlocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, "unlocks");
			AppearancesModel.NativeFieldInfoPtr_selections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, "selections");
			AppearancesModel.NativeFieldInfoPtr__AppearanceSelections_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, "<AppearanceSelections>k__BackingField");
			AppearancesModel.NativeFieldInfoPtr_tarrTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, "tarrTypeGroup");
			AppearancesModel.NativeFieldInfoPtr_participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, "participant");
			AppearancesModel.NativeMethodInfoPtr_get_AppearanceSelections_Public_get_AppearanceSelections_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696837);
			AppearancesModel.NativeMethodInfoPtr_set_AppearanceSelections_Private_set_Void_AppearanceSelections_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696838);
			AppearancesModel.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696839);
			AppearancesModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696840);
			AppearancesModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696841);
			AppearancesModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696842);
			AppearancesModel.NativeMethodInfoPtr_OnAppearanceUnlocked_Private_Void_SlimeDefinition_SlimeAppearance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696843);
			AppearancesModel.NativeMethodInfoPtr_OnAppearanceSelected_Private_Void_SlimeDefinition_SlimeAppearance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696844);
			AppearancesModel.NativeMethodInfoPtr_OnAppearanceLocked_Private_Void_SlimeDefinition_SlimeAppearance_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696845);
			AppearancesModel.NativeMethodInfoPtr_Push_Public_Void_AppearancesV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696846);
			AppearancesModel.NativeMethodInfoPtr_Pull_Public_AppearancesV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696847);
			AppearancesModel.NativeMethodInfoPtr_ShouldPersistSlimeAppearanceInfo_Private_Boolean_SlimeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, 100696848);
		}

		// Token: 0x170058FB RID: 22779
		// (get) Token: 0x06011283 RID: 70275 RVA: 0x00455C20 File Offset: 0x00453E20
		// (set) Token: 0x06011284 RID: 70276 RVA: 0x00455C60 File Offset: 0x00453E60
		public unsafe AppearanceSelections AppearanceSelections
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_get_AppearanceSelections_Public_get_AppearanceSelections_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppearanceSelections>(intPtr3) : null;
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 47699, RefRangeEnd = 47708, XrefRangeStart = 47699, XrefRangeEnd = 47708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_set_AppearanceSelections_Private_set_Void_AppearanceSelections_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06011285 RID: 70277 RVA: 0x00455CA4 File Offset: 0x00453EA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342743, RefRangeEnd = 342744, XrefRangeStart = 342700, XrefRangeEnd = 342743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppearancesModel(IdentifiableTypeGroup tarrTypeGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(tarrTypeGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011286 RID: 70278 RVA: 0x00455CF0 File Offset: 0x00453EF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342751, RefRangeEnd = 342752, XrefRangeStart = 342744, XrefRangeEnd = 342751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(AppearancesModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011287 RID: 70279 RVA: 0x00455D34 File Offset: 0x00453F34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 342755, RefRangeEnd = 342758, XrefRangeStart = 342752, XrefRangeEnd = 342755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011288 RID: 70280 RVA: 0x00455D68 File Offset: 0x00453F68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 342761, RefRangeEnd = 342764, XrefRangeStart = 342758, XrefRangeEnd = 342761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011289 RID: 70281 RVA: 0x00455D9C File Offset: 0x00453F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342764, XrefRangeEnd = 342780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAppearanceUnlocked(SlimeDefinition slime, SlimeAppearance appearance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slime);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(appearance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_OnAppearanceUnlocked_Private_Void_SlimeDefinition_SlimeAppearance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601128A RID: 70282 RVA: 0x00455DF0 File Offset: 0x00453FF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342780, XrefRangeEnd = 342784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAppearanceSelected(SlimeDefinition slime, SlimeAppearance appearance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slime);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(appearance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_OnAppearanceSelected_Private_Void_SlimeDefinition_SlimeAppearance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601128B RID: 70283 RVA: 0x00455E44 File Offset: 0x00454044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342784, XrefRangeEnd = 342791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnAppearanceLocked(SlimeDefinition slime, SlimeAppearance appearance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slime);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(appearance);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_OnAppearanceLocked_Private_Void_SlimeDefinition_SlimeAppearance_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601128C RID: 70284 RVA: 0x00455E98 File Offset: 0x00454098
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342868, RefRangeEnd = 342870, XrefRangeStart = 342791, XrefRangeEnd = 342868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(AppearancesV01 persistence, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_Push_Public_Void_AppearancesV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601128D RID: 70285 RVA: 0x00455EEC File Offset: 0x004540EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342928, RefRangeEnd = 342929, XrefRangeStart = 342870, XrefRangeEnd = 342928, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppearancesV01 Pull(ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_Pull_Public_AppearancesV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppearancesV01>(intPtr3) : null;
		}

		// Token: 0x0601128E RID: 70286 RVA: 0x00455F3C File Offset: 0x0045413C
		[CallerCount(0)]
		public unsafe bool ShouldPersistSlimeAppearanceInfo(SlimeDefinition slimeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slimeId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.NativeMethodInfoPtr_ShouldPersistSlimeAppearanceInfo_Private_Boolean_SlimeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601128F RID: 70287 RVA: 0x00093743 File Offset: 0x00091943
		public AppearancesModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170058F6 RID: 22774
		// (get) Token: 0x06011290 RID: 70288 RVA: 0x00455F8C File Offset: 0x0045418C
		// (set) Token: 0x06011291 RID: 70289 RVA: 0x0009374C File Offset: 0x0009194C
		public unsafe Dictionary<IdentifiableType, HashSet<SlimeAppearance.AppearanceSaveSet>> unlocks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.NativeFieldInfoPtr_unlocks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, HashSet<SlimeAppearance.AppearanceSaveSet>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.NativeFieldInfoPtr_unlocks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170058F7 RID: 22775
		// (get) Token: 0x06011292 RID: 70290 RVA: 0x00455FBC File Offset: 0x004541BC
		// (set) Token: 0x06011293 RID: 70291 RVA: 0x0009376B File Offset: 0x0009196B
		public unsafe Dictionary<IdentifiableType, SlimeAppearance.AppearanceSaveSet> selections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.NativeFieldInfoPtr_selections);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, SlimeAppearance.AppearanceSaveSet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.NativeFieldInfoPtr_selections), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170058F8 RID: 22776
		// (get) Token: 0x06011294 RID: 70292 RVA: 0x00455FEC File Offset: 0x004541EC
		// (set) Token: 0x06011295 RID: 70293 RVA: 0x0009378A File Offset: 0x0009198A
		public unsafe AppearanceSelections _AppearanceSelections_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.NativeFieldInfoPtr__AppearanceSelections_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearanceSelections>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.NativeFieldInfoPtr__AppearanceSelections_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170058F9 RID: 22777
		// (get) Token: 0x06011296 RID: 70294 RVA: 0x0045601C File Offset: 0x0045421C
		// (set) Token: 0x06011297 RID: 70295 RVA: 0x000937A9 File Offset: 0x000919A9
		public unsafe IdentifiableTypeGroup tarrTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.NativeFieldInfoPtr_tarrTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.NativeFieldInfoPtr_tarrTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170058FA RID: 22778
		// (get) Token: 0x06011298 RID: 70296 RVA: 0x0045604C File Offset: 0x0045424C
		// (set) Token: 0x06011299 RID: 70297 RVA: 0x000937C8 File Offset: 0x000919C8
		public unsafe AppearancesModel.Participant participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.NativeFieldInfoPtr_participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.NativeFieldInfoPtr_participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B209 RID: 45577
		private static readonly IntPtr NativeFieldInfoPtr_unlocks;

		// Token: 0x0400B20A RID: 45578
		private static readonly IntPtr NativeFieldInfoPtr_selections;

		// Token: 0x0400B20B RID: 45579
		private static readonly IntPtr NativeFieldInfoPtr__AppearanceSelections_k__BackingField;

		// Token: 0x0400B20C RID: 45580
		private static readonly IntPtr NativeFieldInfoPtr_tarrTypeGroup;

		// Token: 0x0400B20D RID: 45581
		private static readonly IntPtr NativeFieldInfoPtr_participant;

		// Token: 0x0400B20E RID: 45582
		private static readonly IntPtr NativeMethodInfoPtr_get_AppearanceSelections_Public_get_AppearanceSelections_0;

		// Token: 0x0400B20F RID: 45583
		private static readonly IntPtr NativeMethodInfoPtr_set_AppearanceSelections_Private_set_Void_AppearanceSelections_0;

		// Token: 0x0400B210 RID: 45584
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IdentifiableTypeGroup_0;

		// Token: 0x0400B211 RID: 45585
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B212 RID: 45586
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B213 RID: 45587
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B214 RID: 45588
		private static readonly IntPtr NativeMethodInfoPtr_OnAppearanceUnlocked_Private_Void_SlimeDefinition_SlimeAppearance_0;

		// Token: 0x0400B215 RID: 45589
		private static readonly IntPtr NativeMethodInfoPtr_OnAppearanceSelected_Private_Void_SlimeDefinition_SlimeAppearance_0;

		// Token: 0x0400B216 RID: 45590
		private static readonly IntPtr NativeMethodInfoPtr_OnAppearanceLocked_Private_Void_SlimeDefinition_SlimeAppearance_0;

		// Token: 0x0400B217 RID: 45591
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_AppearancesV01_ILoadReferenceTranslation_0;

		// Token: 0x0400B218 RID: 45592
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_AppearancesV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B219 RID: 45593
		private static readonly IntPtr NativeMethodInfoPtr_ShouldPersistSlimeAppearanceInfo_Private_Boolean_SlimeDefinition_0;

		// Token: 0x0200184C RID: 6220
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019A30 RID: 105008 RVA: 0x000D6282 File Offset: 0x000D4482
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<AppearancesModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, "Participant");
				AppearancesModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_AppearancesModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel.Participant>.NativeClassPtr, 100696849);
				AppearancesModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_AppearancesModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel.Participant>.NativeClassPtr, 100696850);
			}

			// Token: 0x06019A31 RID: 105009 RVA: 0x005F75DC File Offset: 0x005F57DC
			[CallerCount(0)]
			public unsafe virtual void InitModel(AppearancesModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AppearancesModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_AppearancesModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A32 RID: 105010 RVA: 0x005F762C File Offset: 0x005F582C
			[CallerCount(0)]
			public unsafe virtual void SetModel(AppearancesModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AppearancesModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_AppearancesModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A33 RID: 105011 RVA: 0x000D62C0 File Offset: 0x000D44C0
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040108F8 RID: 67832
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_AppearancesModel_0;

			// Token: 0x040108F9 RID: 67833
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_AppearancesModel_0;
		}

		// Token: 0x0200184D RID: 6221
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.AppearancesModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019A34 RID: 105012 RVA: 0x005F767C File Offset: 0x005F587C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<AppearancesModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppearancesModel.__c>.NativeClassPtr);
				AppearancesModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesModel.__c>.NativeClassPtr, "<>9");
				AppearancesModel.__c.NativeFieldInfoPtr___9__17_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesModel.__c>.NativeClassPtr, "<>9__17_1");
				AppearancesModel.__c.NativeFieldInfoPtr___9__17_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesModel.__c>.NativeClassPtr, "<>9__17_3");
				AppearancesModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel.__c>.NativeClassPtr, 100696852);
				AppearancesModel.__c.NativeMethodInfoPtr__Pull_b__17_1_Internal_List_1_AppearanceSaveSet_KeyValuePair_2_IdentifiableType_HashSet_1_AppearanceSaveSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel.__c>.NativeClassPtr, 100696853);
				AppearancesModel.__c.NativeMethodInfoPtr__Pull_b__17_3_Internal_AppearanceSaveSet_KeyValuePair_2_IdentifiableType_AppearanceSaveSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel.__c>.NativeClassPtr, 100696854);
			}

			// Token: 0x06019A35 RID: 105013 RVA: 0x005F7720 File Offset: 0x005F5920
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppearancesModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A36 RID: 105014 RVA: 0x005F775C File Offset: 0x005F595C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342685, XrefRangeEnd = 342689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe List<SlimeAppearance.AppearanceSaveSet> _Pull_b__17_1(KeyValuePair<IdentifiableType, HashSet<SlimeAppearance.AppearanceSaveSet>> keyValuePair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(keyValuePair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.__c.NativeMethodInfoPtr__Pull_b__17_1_Internal_List_1_AppearanceSaveSet_KeyValuePair_2_IdentifiableType_HashSet_1_AppearanceSaveSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<SlimeAppearance.AppearanceSaveSet>>(intPtr3) : null;
			}

			// Token: 0x06019A37 RID: 105015 RVA: 0x005F77B4 File Offset: 0x005F59B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342689, XrefRangeEnd = 342690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SlimeAppearance.AppearanceSaveSet _Pull_b__17_3(KeyValuePair<IdentifiableType, SlimeAppearance.AppearanceSaveSet> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.__c.NativeMethodInfoPtr__Pull_b__17_3_Internal_AppearanceSaveSet_KeyValuePair_2_IdentifiableType_AppearanceSaveSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019A38 RID: 105016 RVA: 0x000D62C9 File Offset: 0x000D44C9
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082C7 RID: 33479
			// (get) Token: 0x06019A39 RID: 105017 RVA: 0x005F7808 File Offset: 0x005F5A08
			// (set) Token: 0x06019A3A RID: 105018 RVA: 0x000D62D2 File Offset: 0x000D44D2
			public unsafe static AppearancesModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082C8 RID: 33480
			// (get) Token: 0x06019A3B RID: 105019 RVA: 0x005F7830 File Offset: 0x005F5A30
			// (set) Token: 0x06019A3C RID: 105020 RVA: 0x000D62E4 File Offset: 0x000D44E4
			public unsafe static Func<KeyValuePair<IdentifiableType, HashSet<SlimeAppearance.AppearanceSaveSet>>, List<SlimeAppearance.AppearanceSaveSet>> __9__17_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesModel.__c.NativeFieldInfoPtr___9__17_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, HashSet<SlimeAppearance.AppearanceSaveSet>>, List<SlimeAppearance.AppearanceSaveSet>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesModel.__c.NativeFieldInfoPtr___9__17_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082C9 RID: 33481
			// (get) Token: 0x06019A3D RID: 105021 RVA: 0x005F7858 File Offset: 0x005F5A58
			// (set) Token: 0x06019A3E RID: 105022 RVA: 0x000D62F6 File Offset: 0x000D44F6
			public unsafe static Func<KeyValuePair<IdentifiableType, SlimeAppearance.AppearanceSaveSet>, SlimeAppearance.AppearanceSaveSet> __9__17_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesModel.__c.NativeFieldInfoPtr___9__17_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, SlimeAppearance.AppearanceSaveSet>, SlimeAppearance.AppearanceSaveSet>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesModel.__c.NativeFieldInfoPtr___9__17_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040108FA RID: 67834
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040108FB RID: 67835
			private static readonly IntPtr NativeFieldInfoPtr___9__17_1;

			// Token: 0x040108FC RID: 67836
			private static readonly IntPtr NativeFieldInfoPtr___9__17_3;

			// Token: 0x040108FD RID: 67837
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040108FE RID: 67838
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__17_1_Internal_List_1_AppearanceSaveSet_KeyValuePair_2_IdentifiableType_HashSet_1_AppearanceSaveSet_0;

			// Token: 0x040108FF RID: 67839
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__17_3_Internal_AppearanceSaveSet_KeyValuePair_2_IdentifiableType_AppearanceSaveSet_0;
		}

		// Token: 0x0200184E RID: 6222
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.AppearancesModel+<>c__DisplayClass17_0")]
		public sealed class __c__DisplayClass17_0 : Object
		{
			// Token: 0x06019A3F RID: 105023 RVA: 0x005F7880 File Offset: 0x005F5A80
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass17_0()
			{
				Il2CppClassPointerStore<AppearancesModel.__c__DisplayClass17_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AppearancesModel>.NativeClassPtr, "<>c__DisplayClass17_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppearancesModel.__c__DisplayClass17_0>.NativeClassPtr);
				AppearancesModel.__c__DisplayClass17_0.NativeFieldInfoPtr_lookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesModel.__c__DisplayClass17_0>.NativeClassPtr, "lookups");
				AppearancesModel.__c__DisplayClass17_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel.__c__DisplayClass17_0>.NativeClassPtr, 100696855);
				AppearancesModel.__c__DisplayClass17_0.NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_HashSet_1_AppearanceSaveSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel.__c__DisplayClass17_0>.NativeClassPtr, 100696856);
				AppearancesModel.__c__DisplayClass17_0.NativeMethodInfoPtr__Pull_b__2_Internal_Int32_KeyValuePair_2_IdentifiableType_AppearanceSaveSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesModel.__c__DisplayClass17_0>.NativeClassPtr, 100696857);
			}

			// Token: 0x06019A40 RID: 105024 RVA: 0x005F78FC File Offset: 0x005F5AFC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass17_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppearancesModel.__c__DisplayClass17_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.__c__DisplayClass17_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A41 RID: 105025 RVA: 0x005F7938 File Offset: 0x005F5B38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342690, XrefRangeEnd = 342695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__0(KeyValuePair<IdentifiableType, HashSet<SlimeAppearance.AppearanceSaveSet>> keyValuePair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(keyValuePair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.__c__DisplayClass17_0.NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_HashSet_1_AppearanceSaveSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019A42 RID: 105026 RVA: 0x005F798C File Offset: 0x005F5B8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342695, XrefRangeEnd = 342700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__2(KeyValuePair<IdentifiableType, SlimeAppearance.AppearanceSaveSet> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesModel.__c__DisplayClass17_0.NativeMethodInfoPtr__Pull_b__2_Internal_Int32_KeyValuePair_2_IdentifiableType_AppearanceSaveSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019A43 RID: 105027 RVA: 0x000D6308 File Offset: 0x000D4508
			public __c__DisplayClass17_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082CA RID: 33482
			// (get) Token: 0x06019A44 RID: 105028 RVA: 0x005F79E0 File Offset: 0x005F5BE0
			// (set) Token: 0x06019A45 RID: 105029 RVA: 0x000D6311 File Offset: 0x000D4511
			public unsafe ISaveReferenceTranslation lookups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.__c__DisplayClass17_0.NativeFieldInfoPtr_lookups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISaveReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesModel.__c__DisplayClass17_0.NativeFieldInfoPtr_lookups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010900 RID: 67840
			private static readonly IntPtr NativeFieldInfoPtr_lookups;

			// Token: 0x04010901 RID: 67841
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010902 RID: 67842
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_HashSet_1_AppearanceSaveSet_0;

			// Token: 0x04010903 RID: 67843
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__2_Internal_Int32_KeyValuePair_2_IdentifiableType_AppearanceSaveSet_0;
		}
	}
}
