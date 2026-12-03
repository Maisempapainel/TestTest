using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D4F RID: 3407
	public class UpgradeModel : Object
	{
		// Token: 0x06011944 RID: 72004 RVA: 0x00470254 File Offset: 0x0046E454
		// Note: this type is marked as 'beforefieldinit'.
		static UpgradeModel()
		{
			Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "UpgradeModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr);
			UpgradeModel.NativeFieldInfoPtr_participants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, "participants");
			UpgradeModel.NativeFieldInfoPtr_OnUpgradeChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, "OnUpgradeChanged");
			UpgradeModel.NativeFieldInfoPtr_upgradeDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, "upgradeDefinitions");
			UpgradeModel.NativeFieldInfoPtr_upgradeLevels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, "upgradeLevels");
			UpgradeModel.NativeMethodInfoPtr_AddParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697946);
			UpgradeModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697947);
			UpgradeModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697948);
			UpgradeModel.NativeMethodInfoPtr__ctor_Public_Void_UpgradeDefinitionList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697949);
			UpgradeModel.NativeMethodInfoPtr_add_OnUpgradeChanged_Public_add_Void_OnUpgradeChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697950);
			UpgradeModel.NativeMethodInfoPtr_remove_OnUpgradeChanged_Public_rem_Void_OnUpgradeChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697951);
			UpgradeModel.NativeMethodInfoPtr_GetEnumerableUpgradeDefinitions_Public_IEnumerable_1_UpgradeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697952);
			UpgradeModel.NativeMethodInfoPtr_GetUpgradeLevel_Public_Int32_UpgradeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697953);
			UpgradeModel.NativeMethodInfoPtr_IncrementUpgradeLevel_Public_Boolean_UpgradeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697954);
			UpgradeModel.NativeMethodInfoPtr_SetUpgradeLevel_Public_Void_UpgradeDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697955);
			UpgradeModel.NativeMethodInfoPtr_ClearUpgrades_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697956);
			UpgradeModel.NativeMethodInfoPtr_Push_Public_Void_Dictionary_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697957);
			UpgradeModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Dictionary_2_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697958);
			UpgradeModel.NativeMethodInfoPtr_CountUniqueUpgrades_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, 100697959);
		}

		// Token: 0x06011945 RID: 72005 RVA: 0x004703EC File Offset: 0x0046E5EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 352896, RefRangeEnd = 352898, XrefRangeStart = 352890, XrefRangeEnd = 352896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddParticipant(UpgradeModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_AddParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011946 RID: 72006 RVA: 0x00470430 File Offset: 0x0046E630
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 352916, RefRangeEnd = 352919, XrefRangeStart = 352898, XrefRangeEnd = 352916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011947 RID: 72007 RVA: 0x00470464 File Offset: 0x0046E664
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 352937, RefRangeEnd = 352940, XrefRangeStart = 352919, XrefRangeEnd = 352937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011948 RID: 72008 RVA: 0x00470498 File Offset: 0x0046E698
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353000, RefRangeEnd = 353001, XrefRangeStart = 352940, XrefRangeEnd = 353000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UpgradeModel(UpgradeDefinitionList definitions) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definitions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr__ctor_Public_Void_UpgradeDefinitionList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011949 RID: 72009 RVA: 0x004704E4 File Offset: 0x0046E6E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353005, RefRangeEnd = 353006, XrefRangeStart = 353001, XrefRangeEnd = 353005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnUpgradeChanged(UpgradeModel.OnUpgradeChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_add_OnUpgradeChanged_Public_add_Void_OnUpgradeChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601194A RID: 72010 RVA: 0x00470528 File Offset: 0x0046E728
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353010, RefRangeEnd = 353011, XrefRangeStart = 353006, XrefRangeEnd = 353010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnUpgradeChanged(UpgradeModel.OnUpgradeChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_remove_OnUpgradeChanged_Public_rem_Void_OnUpgradeChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601194B RID: 72011 RVA: 0x0047056C File Offset: 0x0046E76C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 353014, RefRangeEnd = 353016, XrefRangeStart = 353011, XrefRangeEnd = 353014, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<UpgradeDefinition> GetEnumerableUpgradeDefinitions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_GetEnumerableUpgradeDefinitions_Public_IEnumerable_1_UpgradeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<UpgradeDefinition>>(intPtr3) : null;
		}

		// Token: 0x0601194C RID: 72012 RVA: 0x004705AC File Offset: 0x0046E7AC
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 353032, RefRangeEnd = 353051, XrefRangeStart = 353016, XrefRangeEnd = 353032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetUpgradeLevel(UpgradeDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_GetUpgradeLevel_Public_Int32_UpgradeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601194D RID: 72013 RVA: 0x004705FC File Offset: 0x0046E7FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353059, RefRangeEnd = 353060, XrefRangeStart = 353051, XrefRangeEnd = 353059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IncrementUpgradeLevel(UpgradeDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_IncrementUpgradeLevel_Public_Boolean_UpgradeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601194E RID: 72014 RVA: 0x0047064C File Offset: 0x0046E84C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 353081, RefRangeEnd = 353083, XrefRangeStart = 353060, XrefRangeEnd = 353081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetUpgradeLevel(UpgradeDefinition definition, int level)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref level;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_SetUpgradeLevel_Public_Void_UpgradeDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601194F RID: 72015 RVA: 0x0047069C File Offset: 0x0046E89C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353104, RefRangeEnd = 353105, XrefRangeStart = 353083, XrefRangeEnd = 353104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearUpgrades()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_ClearUpgrades_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011950 RID: 72016 RVA: 0x004706D0 File Offset: 0x0046E8D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353135, RefRangeEnd = 353136, XrefRangeStart = 353105, XrefRangeEnd = 353135, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(Dictionary<int, int> savedUpgrades)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(savedUpgrades);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_Push_Public_Void_Dictionary_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011951 RID: 72017 RVA: 0x00470714 File Offset: 0x0046E914
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353143, RefRangeEnd = 353144, XrefRangeStart = 353136, XrefRangeEnd = 353143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out Dictionary<int, int> savedUpgrades)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Dictionary_2_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			savedUpgrades = ((intPtr4 == 0) ? null : new Dictionary<int, int>(intPtr4));
		}

		// Token: 0x06011952 RID: 72018 RVA: 0x00470768 File Offset: 0x0046E968
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 353159, RefRangeEnd = 353162, XrefRangeStart = 353144, XrefRangeEnd = 353159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CountUniqueUpgrades()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.NativeMethodInfoPtr_CountUniqueUpgrades_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011953 RID: 72019 RVA: 0x000965E9 File Offset: 0x000947E9
		public UpgradeModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005AAC RID: 23212
		// (get) Token: 0x06011954 RID: 72020 RVA: 0x004707A4 File Offset: 0x0046E9A4
		// (set) Token: 0x06011955 RID: 72021 RVA: 0x000965F2 File Offset: 0x000947F2
		public unsafe List<UpgradeModel.Participant> participants
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeModel.NativeFieldInfoPtr_participants);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UpgradeModel.Participant>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeModel.NativeFieldInfoPtr_participants), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AAD RID: 23213
		// (get) Token: 0x06011956 RID: 72022 RVA: 0x004707D4 File Offset: 0x0046E9D4
		// (set) Token: 0x06011957 RID: 72023 RVA: 0x00096611 File Offset: 0x00094811
		public unsafe UpgradeModel.OnUpgradeChangedDelegate OnUpgradeChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeModel.NativeFieldInfoPtr_OnUpgradeChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeModel.OnUpgradeChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeModel.NativeFieldInfoPtr_OnUpgradeChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AAE RID: 23214
		// (get) Token: 0x06011958 RID: 72024 RVA: 0x00470804 File Offset: 0x0046EA04
		// (set) Token: 0x06011959 RID: 72025 RVA: 0x00096630 File Offset: 0x00094830
		public unsafe UpgradeDefinitionList upgradeDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeModel.NativeFieldInfoPtr_upgradeDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeDefinitionList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeModel.NativeFieldInfoPtr_upgradeDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AAF RID: 23215
		// (get) Token: 0x0601195A RID: 72026 RVA: 0x00470834 File Offset: 0x0046EA34
		// (set) Token: 0x0601195B RID: 72027 RVA: 0x0009664F File Offset: 0x0009484F
		public unsafe Dictionary<int, int> upgradeLevels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeModel.NativeFieldInfoPtr_upgradeLevels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeModel.NativeFieldInfoPtr_upgradeLevels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B6BC RID: 46780
		private static readonly IntPtr NativeFieldInfoPtr_participants;

		// Token: 0x0400B6BD RID: 46781
		private static readonly IntPtr NativeFieldInfoPtr_OnUpgradeChanged;

		// Token: 0x0400B6BE RID: 46782
		private static readonly IntPtr NativeFieldInfoPtr_upgradeDefinitions;

		// Token: 0x0400B6BF RID: 46783
		private static readonly IntPtr NativeFieldInfoPtr_upgradeLevels;

		// Token: 0x0400B6C0 RID: 46784
		private static readonly IntPtr NativeMethodInfoPtr_AddParticipant_Public_Void_Participant_0;

		// Token: 0x0400B6C1 RID: 46785
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B6C2 RID: 46786
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B6C3 RID: 46787
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_UpgradeDefinitionList_0;

		// Token: 0x0400B6C4 RID: 46788
		private static readonly IntPtr NativeMethodInfoPtr_add_OnUpgradeChanged_Public_add_Void_OnUpgradeChangedDelegate_0;

		// Token: 0x0400B6C5 RID: 46789
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnUpgradeChanged_Public_rem_Void_OnUpgradeChangedDelegate_0;

		// Token: 0x0400B6C6 RID: 46790
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerableUpgradeDefinitions_Public_IEnumerable_1_UpgradeDefinition_0;

		// Token: 0x0400B6C7 RID: 46791
		private static readonly IntPtr NativeMethodInfoPtr_GetUpgradeLevel_Public_Int32_UpgradeDefinition_0;

		// Token: 0x0400B6C8 RID: 46792
		private static readonly IntPtr NativeMethodInfoPtr_IncrementUpgradeLevel_Public_Boolean_UpgradeDefinition_0;

		// Token: 0x0400B6C9 RID: 46793
		private static readonly IntPtr NativeMethodInfoPtr_SetUpgradeLevel_Public_Void_UpgradeDefinition_Int32_0;

		// Token: 0x0400B6CA RID: 46794
		private static readonly IntPtr NativeMethodInfoPtr_ClearUpgrades_Public_Void_0;

		// Token: 0x0400B6CB RID: 46795
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Dictionary_2_Int32_Int32_0;

		// Token: 0x0400B6CC RID: 46796
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Dictionary_2_Int32_Int32_0;

		// Token: 0x0400B6CD RID: 46797
		private static readonly IntPtr NativeMethodInfoPtr_CountUniqueUpgrades_Public_Int32_0;

		// Token: 0x020018AF RID: 6319
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019D0B RID: 105739 RVA: 0x000D79FF File Offset: 0x000D5BFF
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<UpgradeModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, "Participant");
				UpgradeModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_UpgradeModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel.Participant>.NativeClassPtr, 100697960);
				UpgradeModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_UpgradeModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel.Participant>.NativeClassPtr, 100697961);
			}

			// Token: 0x06019D0C RID: 105740 RVA: 0x005FFF8C File Offset: 0x005FE18C
			[CallerCount(0)]
			public unsafe virtual void InitModel(UpgradeModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_UpgradeModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D0D RID: 105741 RVA: 0x005FFFDC File Offset: 0x005FE1DC
			[CallerCount(0)]
			public unsafe virtual void SetModel(UpgradeModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_UpgradeModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D0E RID: 105742 RVA: 0x000D7A3D File Offset: 0x000D5C3D
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A82 RID: 68226
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_UpgradeModel_0;

			// Token: 0x04010A83 RID: 68227
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_UpgradeModel_0;
		}

		// Token: 0x020018B0 RID: 6320
		public sealed class OnUpgradeChangedDelegate : MulticastDelegate
		{
			// Token: 0x06019D0F RID: 105743 RVA: 0x0060002C File Offset: 0x005FE22C
			// Note: this type is marked as 'beforefieldinit'.
			static OnUpgradeChangedDelegate()
			{
				Il2CppClassPointerStore<UpgradeModel.OnUpgradeChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, "OnUpgradeChangedDelegate");
				UpgradeModel.OnUpgradeChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel.OnUpgradeChangedDelegate>.NativeClassPtr, 100697962);
				UpgradeModel.OnUpgradeChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_UpgradeDefinition_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel.OnUpgradeChangedDelegate>.NativeClassPtr, 100697963);
				UpgradeModel.OnUpgradeChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_UpgradeDefinition_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel.OnUpgradeChangedDelegate>.NativeClassPtr, 100697964);
				UpgradeModel.OnUpgradeChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel.OnUpgradeChangedDelegate>.NativeClassPtr, 100697965);
			}

			// Token: 0x06019D10 RID: 105744 RVA: 0x006000A0 File Offset: 0x005FE2A0
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 348829, RefRangeEnd = 348838, XrefRangeStart = 348829, XrefRangeEnd = 348838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnUpgradeChangedDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradeModel.OnUpgradeChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.OnUpgradeChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D11 RID: 105745 RVA: 0x006000FC File Offset: 0x005FE2FC
			[CallerCount(0)]
			public unsafe void Invoke(UpgradeDefinition upgrade, int from, int to)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(upgrade);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.OnUpgradeChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_UpgradeDefinition_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D12 RID: 105746 RVA: 0x0060015C File Offset: 0x005FE35C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(UpgradeDefinition upgrade, int from, int to, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(upgrade);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref from;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref to;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.OnUpgradeChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_UpgradeDefinition_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019D13 RID: 105747 RVA: 0x006001F0 File Offset: 0x005FE3F0
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.OnUpgradeChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D14 RID: 105748 RVA: 0x000D7A46 File Offset: 0x000D5C46
			public OnUpgradeChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019D15 RID: 105749 RVA: 0x000D7A4F File Offset: 0x000D5C4F
			public static implicit operator UpgradeModel.OnUpgradeChangedDelegate(Action<UpgradeDefinition, int, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<UpgradeModel.OnUpgradeChangedDelegate>(A_0);
			}

			// Token: 0x06019D16 RID: 105750 RVA: 0x000D7A57 File Offset: 0x000D5C57
			public static UpgradeModel.OnUpgradeChangedDelegate operator +(UpgradeModel.OnUpgradeChangedDelegate A_0, UpgradeModel.OnUpgradeChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<UpgradeModel.OnUpgradeChangedDelegate>();
			}

			// Token: 0x06019D17 RID: 105751 RVA: 0x000D7A65 File Offset: 0x000D5C65
			public static UpgradeModel.OnUpgradeChangedDelegate operator -(UpgradeModel.OnUpgradeChangedDelegate A_0, UpgradeModel.OnUpgradeChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<UpgradeModel.OnUpgradeChangedDelegate>();
				}
				return result;
			}

			// Token: 0x04010A84 RID: 68228
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04010A85 RID: 68229
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_UpgradeDefinition_Int32_Int32_0;

			// Token: 0x04010A86 RID: 68230
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_UpgradeDefinition_Int32_Int32_AsyncCallback_Object_0;

			// Token: 0x04010A87 RID: 68231
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x020018B1 RID: 6321
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.UpgradeModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019D18 RID: 105752 RVA: 0x00600234 File Offset: 0x005FE434
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<UpgradeModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UpgradeModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpgradeModel.__c>.NativeClassPtr);
				UpgradeModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeModel.__c>.NativeClassPtr, "<>9");
				UpgradeModel.__c.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeModel.__c>.NativeClassPtr, "<>9__5_0");
				UpgradeModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel.__c>.NativeClassPtr, 100697967);
				UpgradeModel.__c.NativeMethodInfoPtr___ctor_b__5_0_Internal_Void_UpgradeDefinition_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeModel.__c>.NativeClassPtr, 100697968);
			}

			// Token: 0x06019D19 RID: 105753 RVA: 0x006002B0 File Offset: 0x005FE4B0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradeModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D1A RID: 105754 RVA: 0x006002EC File Offset: 0x005FE4EC
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__5_0(UpgradeDefinition <p0>, int <p1>, int <p2>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(<p0>);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref <p1>;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref <p2>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeModel.__c.NativeMethodInfoPtr___ctor_b__5_0_Internal_Void_UpgradeDefinition_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D1B RID: 105755 RVA: 0x000D7A76 File Offset: 0x000D5C76
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700834E RID: 33614
			// (get) Token: 0x06019D1C RID: 105756 RVA: 0x0060034C File Offset: 0x005FE54C
			// (set) Token: 0x06019D1D RID: 105757 RVA: 0x000D7A7F File Offset: 0x000D5C7F
			public unsafe static UpgradeModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700834F RID: 33615
			// (get) Token: 0x06019D1E RID: 105758 RVA: 0x00600374 File Offset: 0x005FE574
			// (set) Token: 0x06019D1F RID: 105759 RVA: 0x000D7A91 File Offset: 0x000D5C91
			public unsafe static UpgradeModel.OnUpgradeChangedDelegate __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeModel.__c.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeModel.OnUpgradeChangedDelegate>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeModel.__c.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A88 RID: 68232
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010A89 RID: 68233
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x04010A8A RID: 68234
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A8B RID: 68235
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__5_0_Internal_Void_UpgradeDefinition_Int32_Int32_0;
		}
	}
}
