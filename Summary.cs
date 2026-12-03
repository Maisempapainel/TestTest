using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AEC RID: 2796
	public class Summary : Object
	{
		// Token: 0x0600E5E9 RID: 58857 RVA: 0x003C457C File Offset: 0x003C277C
		// Note: this type is marked as 'beforefieldinit'.
		static Summary()
		{
			Il2CppClassPointerStore<Summary>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "Summary");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Summary>.NativeClassPtr);
			Summary.NativeFieldInfoPtr_Name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "Name");
			Summary.NativeFieldInfoPtr_DisplayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "DisplayName");
			Summary.NativeFieldInfoPtr_SaveSlotIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "SaveSlotIndex");
			Summary.NativeFieldInfoPtr_IconId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "IconId");
			Summary.NativeFieldInfoPtr_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "Version");
			Summary.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "WorldTime");
			Summary.NativeFieldInfoPtr_PediaCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "PediaCount");
			Summary.NativeFieldInfoPtr_IsInvalid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "IsInvalid");
			Summary.NativeFieldInfoPtr_GameOver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "GameOver");
			Summary.NativeFieldInfoPtr_SaveTimestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "SaveTimestamp");
			Summary.NativeFieldInfoPtr_SaveName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "SaveName");
			Summary.NativeFieldInfoPtr_SaveNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "SaveNumber");
			Summary.NativeFieldInfoPtr_TarrEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "TarrEnabled");
			Summary.NativeFieldInfoPtr_FeralEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "FeralEnabled");
			Summary.NativeFieldInfoPtr_ZoneDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "ZoneDef");
			Summary.NativeFieldInfoPtr__currencyPersistenceIdToCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "_currencyPersistenceIdToCount");
			Summary.NativeFieldInfoPtr__gameEventToCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Summary>.NativeClassPtr, "_gameEventToCount");
			Summary.NativeMethodInfoPtr_get_SaveIdentifier_Public_get_GameSaveIdentifier_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690938);
			Summary.NativeMethodInfoPtr_get_Currency_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690939);
			Summary.NativeMethodInfoPtr_CreateFromGame_Public_Static_Summary_GameV11_ILoadReferenceTranslation_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690940);
			Summary.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690941);
			Summary.NativeMethodInfoPtr__ctor_Private_Void_String_String_Int32_String_ILoadReferenceTranslation_GameSummaryV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690942);
			Summary.NativeMethodInfoPtr_MakeEventKey_Private_Static_String_EventRecordEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690943);
			Summary.NativeMethodInfoPtr_MakeEventKey_Private_Static_String_IGameEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690944);
			Summary.NativeMethodInfoPtr_MakeEventKeyImpl_Private_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690945);
			Summary.NativeMethodInfoPtr_CreateForUnreadableGameMaybeThisShouldJustReturnNull_Public_Static_Summary_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690946);
			Summary.NativeMethodInfoPtr_HasGameEvent_Public_Boolean_IGameEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690947);
			Summary.NativeMethodInfoPtr_GetCurrencyCount_Public_Int32_ICurrency_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690948);
			Summary.NativeMethodInfoPtr_GetCurrencyCountByPersistenceId_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690949);
			Summary.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Summary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Summary>.NativeClassPtr, 100690950);
		}

		// Token: 0x170049A6 RID: 18854
		// (get) Token: 0x0600E5EA RID: 58858 RVA: 0x003C4804 File Offset: 0x003C2A04
		public unsafe GameSaveIdentifier SaveIdentifier
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 287987, RefRangeEnd = 287990, XrefRangeStart = 287986, XrefRangeEnd = 287987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_get_SaveIdentifier_Public_get_GameSaveIdentifier_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new GameSaveIdentifier(pointer);
			}
		}

		// Token: 0x170049A7 RID: 18855
		// (get) Token: 0x0600E5EB RID: 58859 RVA: 0x003C483C File Offset: 0x003C2A3C
		public unsafe int Currency
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 287993, RefRangeEnd = 287995, XrefRangeStart = 287990, XrefRangeEnd = 287993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_get_Currency_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E5EC RID: 58860 RVA: 0x003C4878 File Offset: 0x003C2A78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 287999, RefRangeEnd = 288002, XrefRangeStart = 287995, XrefRangeEnd = 287999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Summary CreateFromGame(GameV11 game, ILoadReferenceTranslation loadReferenceTranslation, string saveName)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(game);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(saveName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_CreateFromGame_Public_Static_Summary_GameV11_ILoadReferenceTranslation_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Summary>(intPtr3) : null;
		}

		// Token: 0x0600E5ED RID: 58861 RVA: 0x003C48E0 File Offset: 0x003C2AE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288002, XrefRangeEnd = 288017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Summary() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Summary>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5EE RID: 58862 RVA: 0x003C491C File Offset: 0x003C2B1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 288088, RefRangeEnd = 288089, XrefRangeStart = 288017, XrefRangeEnd = 288088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Summary(string name, string displayName, int saveSlot, string saveName, ILoadReferenceTranslation loadReferenceTranslation, GameSummaryV03 summary) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Summary>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(displayName);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref saveSlot;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(saveName);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(loadReferenceTranslation);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(summary);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr__ctor_Private_Void_String_String_Int32_String_ILoadReferenceTranslation_GameSummaryV03_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5EF RID: 58863 RVA: 0x003C49C0 File Offset: 0x003C2BC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288089, XrefRangeEnd = 288093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MakeEventKey(EventRecordEntryV01 evt)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_MakeEventKey_Private_Static_String_EventRecordEntryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600E5F0 RID: 58864 RVA: 0x003C49FC File Offset: 0x003C2BFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288093, XrefRangeEnd = 288102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MakeEventKey(IGameEvent evt)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_MakeEventKey_Private_Static_String_IGameEvent_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600E5F1 RID: 58865 RVA: 0x003C4A38 File Offset: 0x003C2C38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288102, XrefRangeEnd = 288105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string MakeEventKeyImpl(string eventKey, string dataKey)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(eventKey);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(dataKey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_MakeEventKeyImpl_Private_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600E5F2 RID: 58866 RVA: 0x003C4A88 File Offset: 0x003C2C88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 288139, RefRangeEnd = 288141, XrefRangeStart = 288105, XrefRangeEnd = 288139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Summary CreateForUnreadableGameMaybeThisShouldJustReturnNull(string name)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_CreateForUnreadableGameMaybeThisShouldJustReturnNull_Public_Static_Summary_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Summary>(intPtr3) : null;
		}

		// Token: 0x0600E5F3 RID: 58867 RVA: 0x003C4ACC File Offset: 0x003C2CCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 288152, RefRangeEnd = 288153, XrefRangeStart = 288141, XrefRangeEnd = 288152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasGameEvent(IGameEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_HasGameEvent_Public_Boolean_IGameEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600E5F4 RID: 58868 RVA: 0x003C4B1C File Offset: 0x003C2D1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288153, XrefRangeEnd = 288159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCurrencyCount(ICurrency currency)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(currency);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_GetCurrencyCount_Public_Int32_ICurrency_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600E5F5 RID: 58869 RVA: 0x003C4B6C File Offset: 0x003C2D6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 288162, RefRangeEnd = 288163, XrefRangeStart = 288159, XrefRangeEnd = 288162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCurrencyCountByPersistenceId(int currencyPersistenceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref currencyPersistenceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_GetCurrencyCountByPersistenceId_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600E5F6 RID: 58870 RVA: 0x003C4BB8 File Offset: 0x003C2DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288163, XrefRangeEnd = 288168, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int CompareTo(Summary other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Summary.NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Summary_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600E5F7 RID: 58871 RVA: 0x0007B8E7 File Offset: 0x00079AE7
		public Summary(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004995 RID: 18837
		// (get) Token: 0x0600E5F8 RID: 58872 RVA: 0x003C4C08 File Offset: 0x003C2E08
		// (set) Token: 0x0600E5F9 RID: 58873 RVA: 0x0007B8F0 File Offset: 0x00079AF0
		public unsafe string Name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_Name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_Name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004996 RID: 18838
		// (get) Token: 0x0600E5FA RID: 58874 RVA: 0x003C4C30 File Offset: 0x003C2E30
		// (set) Token: 0x0600E5FB RID: 58875 RVA: 0x0007B90F File Offset: 0x00079B0F
		public unsafe string DisplayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_DisplayName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_DisplayName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004997 RID: 18839
		// (get) Token: 0x0600E5FC RID: 58876 RVA: 0x003C4C58 File Offset: 0x003C2E58
		// (set) Token: 0x0600E5FD RID: 58877 RVA: 0x0007B92E File Offset: 0x00079B2E
		public unsafe int SaveSlotIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_SaveSlotIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_SaveSlotIndex)) = value;
			}
		}

		// Token: 0x17004998 RID: 18840
		// (get) Token: 0x0600E5FE RID: 58878 RVA: 0x003C4C80 File Offset: 0x003C2E80
		// (set) Token: 0x0600E5FF RID: 58879 RVA: 0x0007B949 File Offset: 0x00079B49
		public unsafe GameIconDefinition IconId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_IconId);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_IconId), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004999 RID: 18841
		// (get) Token: 0x0600E600 RID: 58880 RVA: 0x003C4CB0 File Offset: 0x003C2EB0
		// (set) Token: 0x0600E601 RID: 58881 RVA: 0x0007B968 File Offset: 0x00079B68
		public unsafe string Version
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_Version);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_Version), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700499A RID: 18842
		// (get) Token: 0x0600E602 RID: 58882 RVA: 0x003C4CD8 File Offset: 0x003C2ED8
		// (set) Token: 0x0600E603 RID: 58883 RVA: 0x0007B987 File Offset: 0x00079B87
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x1700499B RID: 18843
		// (get) Token: 0x0600E604 RID: 58884 RVA: 0x003C4D00 File Offset: 0x003C2F00
		// (set) Token: 0x0600E605 RID: 58885 RVA: 0x0007B9A2 File Offset: 0x00079BA2
		public unsafe int PediaCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_PediaCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_PediaCount)) = value;
			}
		}

		// Token: 0x1700499C RID: 18844
		// (get) Token: 0x0600E606 RID: 58886 RVA: 0x003C4D28 File Offset: 0x003C2F28
		// (set) Token: 0x0600E607 RID: 58887 RVA: 0x0007B9BD File Offset: 0x00079BBD
		public unsafe bool IsInvalid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_IsInvalid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_IsInvalid)) = value;
			}
		}

		// Token: 0x1700499D RID: 18845
		// (get) Token: 0x0600E608 RID: 58888 RVA: 0x003C4D50 File Offset: 0x003C2F50
		// (set) Token: 0x0600E609 RID: 58889 RVA: 0x0007B9D8 File Offset: 0x00079BD8
		public unsafe bool GameOver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_GameOver);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_GameOver)) = value;
			}
		}

		// Token: 0x1700499E RID: 18846
		// (get) Token: 0x0600E60A RID: 58890 RVA: 0x003C4D78 File Offset: 0x003C2F78
		// (set) Token: 0x0600E60B RID: 58891 RVA: 0x0007B9F3 File Offset: 0x00079BF3
		public unsafe DateTimeOffset SaveTimestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_SaveTimestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_SaveTimestamp)) = value;
			}
		}

		// Token: 0x1700499F RID: 18847
		// (get) Token: 0x0600E60C RID: 58892 RVA: 0x003C4DA0 File Offset: 0x003C2FA0
		// (set) Token: 0x0600E60D RID: 58893 RVA: 0x0007BA0E File Offset: 0x00079C0E
		public unsafe string SaveName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_SaveName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_SaveName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170049A0 RID: 18848
		// (get) Token: 0x0600E60E RID: 58894 RVA: 0x003C4DC8 File Offset: 0x003C2FC8
		// (set) Token: 0x0600E60F RID: 58895 RVA: 0x0007BA2D File Offset: 0x00079C2D
		public unsafe ulong SaveNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_SaveNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_SaveNumber)) = value;
			}
		}

		// Token: 0x170049A1 RID: 18849
		// (get) Token: 0x0600E610 RID: 58896 RVA: 0x003C4DF0 File Offset: 0x003C2FF0
		// (set) Token: 0x0600E611 RID: 58897 RVA: 0x0007BA48 File Offset: 0x00079C48
		public unsafe bool TarrEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_TarrEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_TarrEnabled)) = value;
			}
		}

		// Token: 0x170049A2 RID: 18850
		// (get) Token: 0x0600E612 RID: 58898 RVA: 0x003C4E18 File Offset: 0x003C3018
		// (set) Token: 0x0600E613 RID: 58899 RVA: 0x0007BA63 File Offset: 0x00079C63
		public unsafe bool FeralEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_FeralEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_FeralEnabled)) = value;
			}
		}

		// Token: 0x170049A3 RID: 18851
		// (get) Token: 0x0600E614 RID: 58900 RVA: 0x003C4E40 File Offset: 0x003C3040
		// (set) Token: 0x0600E615 RID: 58901 RVA: 0x0007BA7E File Offset: 0x00079C7E
		public unsafe ZoneDefinition ZoneDef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_ZoneDef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr_ZoneDef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049A4 RID: 18852
		// (get) Token: 0x0600E616 RID: 58902 RVA: 0x003C4E70 File Offset: 0x003C3070
		// (set) Token: 0x0600E617 RID: 58903 RVA: 0x0007BA9D File Offset: 0x00079C9D
		public unsafe Dictionary<int, int> _currencyPersistenceIdToCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr__currencyPersistenceIdToCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr__currencyPersistenceIdToCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049A5 RID: 18853
		// (get) Token: 0x0600E618 RID: 58904 RVA: 0x003C4EA0 File Offset: 0x003C30A0
		// (set) Token: 0x0600E619 RID: 58905 RVA: 0x0007BABC File Offset: 0x00079CBC
		public unsafe Dictionary<string, int> _gameEventToCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr__gameEventToCount);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Summary.NativeFieldInfoPtr__gameEventToCount), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009565 RID: 38245
		private static readonly IntPtr NativeFieldInfoPtr_Name;

		// Token: 0x04009566 RID: 38246
		private static readonly IntPtr NativeFieldInfoPtr_DisplayName;

		// Token: 0x04009567 RID: 38247
		private static readonly IntPtr NativeFieldInfoPtr_SaveSlotIndex;

		// Token: 0x04009568 RID: 38248
		private static readonly IntPtr NativeFieldInfoPtr_IconId;

		// Token: 0x04009569 RID: 38249
		private static readonly IntPtr NativeFieldInfoPtr_Version;

		// Token: 0x0400956A RID: 38250
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x0400956B RID: 38251
		private static readonly IntPtr NativeFieldInfoPtr_PediaCount;

		// Token: 0x0400956C RID: 38252
		private static readonly IntPtr NativeFieldInfoPtr_IsInvalid;

		// Token: 0x0400956D RID: 38253
		private static readonly IntPtr NativeFieldInfoPtr_GameOver;

		// Token: 0x0400956E RID: 38254
		private static readonly IntPtr NativeFieldInfoPtr_SaveTimestamp;

		// Token: 0x0400956F RID: 38255
		private static readonly IntPtr NativeFieldInfoPtr_SaveName;

		// Token: 0x04009570 RID: 38256
		private static readonly IntPtr NativeFieldInfoPtr_SaveNumber;

		// Token: 0x04009571 RID: 38257
		private static readonly IntPtr NativeFieldInfoPtr_TarrEnabled;

		// Token: 0x04009572 RID: 38258
		private static readonly IntPtr NativeFieldInfoPtr_FeralEnabled;

		// Token: 0x04009573 RID: 38259
		private static readonly IntPtr NativeFieldInfoPtr_ZoneDef;

		// Token: 0x04009574 RID: 38260
		private static readonly IntPtr NativeFieldInfoPtr__currencyPersistenceIdToCount;

		// Token: 0x04009575 RID: 38261
		private static readonly IntPtr NativeFieldInfoPtr__gameEventToCount;

		// Token: 0x04009576 RID: 38262
		private static readonly IntPtr NativeMethodInfoPtr_get_SaveIdentifier_Public_get_GameSaveIdentifier_0;

		// Token: 0x04009577 RID: 38263
		private static readonly IntPtr NativeMethodInfoPtr_get_Currency_Public_get_Int32_0;

		// Token: 0x04009578 RID: 38264
		private static readonly IntPtr NativeMethodInfoPtr_CreateFromGame_Public_Static_Summary_GameV11_ILoadReferenceTranslation_String_0;

		// Token: 0x04009579 RID: 38265
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x0400957A RID: 38266
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_String_String_Int32_String_ILoadReferenceTranslation_GameSummaryV03_0;

		// Token: 0x0400957B RID: 38267
		private static readonly IntPtr NativeMethodInfoPtr_MakeEventKey_Private_Static_String_EventRecordEntryV01_0;

		// Token: 0x0400957C RID: 38268
		private static readonly IntPtr NativeMethodInfoPtr_MakeEventKey_Private_Static_String_IGameEvent_0;

		// Token: 0x0400957D RID: 38269
		private static readonly IntPtr NativeMethodInfoPtr_MakeEventKeyImpl_Private_Static_String_String_String_0;

		// Token: 0x0400957E RID: 38270
		private static readonly IntPtr NativeMethodInfoPtr_CreateForUnreadableGameMaybeThisShouldJustReturnNull_Public_Static_Summary_String_0;

		// Token: 0x0400957F RID: 38271
		private static readonly IntPtr NativeMethodInfoPtr_HasGameEvent_Public_Boolean_IGameEvent_0;

		// Token: 0x04009580 RID: 38272
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrencyCount_Public_Int32_ICurrency_0;

		// Token: 0x04009581 RID: 38273
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrencyCountByPersistenceId_Private_Int32_Int32_0;

		// Token: 0x04009582 RID: 38274
		private static readonly IntPtr NativeMethodInfoPtr_CompareTo_Public_Virtual_Final_New_Int32_Summary_0;
	}
}
