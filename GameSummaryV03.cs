using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A8D RID: 2701
	public class GameSummaryV03 : VersionedPersistedDataSet<GameSummaryV02>
	{
		// Token: 0x0600DB5F RID: 56159 RVA: 0x003A39D0 File Offset: 0x003A1BD0
		// Note: this type is marked as 'beforefieldinit'.
		static GameSummaryV03()
		{
			Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameSummaryV03");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr);
			GameSummaryV03.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "GameVersion");
			GameSummaryV03.NativeFieldInfoPtr_Currencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "Currencies");
			GameSummaryV03.NativeFieldInfoPtr_SummaryTrackedEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "SummaryTrackedEvents");
			GameSummaryV03.NativeFieldInfoPtr_PediaCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "PediaCount");
			GameSummaryV03.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "WorldTime");
			GameSummaryV03.NativeFieldInfoPtr_IsGameOver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "IsGameOver");
			GameSummaryV03.NativeFieldInfoPtr_TarrEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "TarrEnabled");
			GameSummaryV03.NativeFieldInfoPtr_FeralEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "FeralEnabled");
			GameSummaryV03.NativeFieldInfoPtr_ZoneId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "ZoneId");
			GameSummaryV03.NativeFieldInfoPtr_IconId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "IconId");
			GameSummaryV03.NativeFieldInfoPtr_SaveNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "SaveNumber");
			GameSummaryV03.NativeFieldInfoPtr_SaveTimestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, "SaveTimestamp");
			GameSummaryV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, 100689692);
			GameSummaryV03.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, 100689693);
			GameSummaryV03.NativeMethodInfoPtr__ctor_Public_Void_GameSummaryV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, 100689694);
			GameSummaryV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, 100689695);
			GameSummaryV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, 100689696);
			GameSummaryV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_GameSummaryV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, 100689697);
			GameSummaryV03.NativeMethodInfoPtr_ReadDateTimeOffset_Private_Static_DateTimeOffset_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, 100689698);
			GameSummaryV03.NativeMethodInfoPtr_WriteDateTimeOffset_Private_Static_Void_BinaryWriter_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, 100689699);
			GameSummaryV03.NativeMethodInfoPtr_Load_Public_Static_GameSummaryV03_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, 100689700);
			GameSummaryV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSummaryV03_GameSummaryV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr, 100689701);
		}

		// Token: 0x17004594 RID: 17812
		// (get) Token: 0x0600DB60 RID: 56160 RVA: 0x003A3BB8 File Offset: 0x003A1DB8
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DB61 RID: 56161 RVA: 0x003A3C00 File Offset: 0x003A1E00
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 263783, RefRangeEnd = 263793, XrefRangeStart = 263762, XrefRangeEnd = 263783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameSummaryV03() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV03.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB62 RID: 56162 RVA: 0x003A3C3C File Offset: 0x003A1E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263793, XrefRangeEnd = 263814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameSummaryV03(GameSummaryV02 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSummaryV03>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV03.NativeMethodInfoPtr__ctor_Public_Void_GameSummaryV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB63 RID: 56163 RVA: 0x003A3C88 File Offset: 0x003A1E88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263814, XrefRangeEnd = 263834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB64 RID: 56164 RVA: 0x003A3CD8 File Offset: 0x003A1ED8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263834, XrefRangeEnd = 263849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB65 RID: 56165 RVA: 0x003A3D28 File Offset: 0x003A1F28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263849, XrefRangeEnd = 263857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(GameSummaryV02 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_GameSummaryV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB66 RID: 56166 RVA: 0x003A3D78 File Offset: 0x003A1F78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263857, XrefRangeEnd = 263862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DateTimeOffset ReadDateTimeOffset(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV03.NativeMethodInfoPtr_ReadDateTimeOffset_Private_Static_DateTimeOffset_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600DB67 RID: 56167 RVA: 0x003A3DBC File Offset: 0x003A1FBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263862, XrefRangeEnd = 263871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void WriteDateTimeOffset(BinaryWriter writer, DateTimeOffset dateTimeOffset)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV03.NativeMethodInfoPtr_WriteDateTimeOffset_Private_Static_Void_BinaryWriter_DateTimeOffset_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB68 RID: 56168 RVA: 0x003A3E00 File Offset: 0x003A2000
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 263876, RefRangeEnd = 263878, XrefRangeStart = 263871, XrefRangeEnd = 263876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameSummaryV03 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV03.NativeMethodInfoPtr_Load_Public_Static_GameSummaryV03_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameSummaryV03>(intPtr3) : null;
		}

		// Token: 0x0600DB69 RID: 56169 RVA: 0x003A3E44 File Offset: 0x003A2044
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 263892, RefRangeEnd = 263894, XrefRangeStart = 263878, XrefRangeEnd = 263892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameSummaryV03 expected, GameSummaryV03 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSummaryV03_GameSummaryV03_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB6A RID: 56170 RVA: 0x00075035 File Offset: 0x00073235
		public GameSummaryV03(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004588 RID: 17800
		// (get) Token: 0x0600DB6B RID: 56171 RVA: 0x003A3E8C File Offset: 0x003A208C
		// (set) Token: 0x0600DB6C RID: 56172 RVA: 0x0007503E File Offset: 0x0007323E
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004589 RID: 17801
		// (get) Token: 0x0600DB6D RID: 56173 RVA: 0x003A3EB4 File Offset: 0x003A20B4
		// (set) Token: 0x0600DB6E RID: 56174 RVA: 0x0007505D File Offset: 0x0007325D
		public unsafe List<CurrencyDataV01> Currencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_Currencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CurrencyDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_Currencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700458A RID: 17802
		// (get) Token: 0x0600DB6F RID: 56175 RVA: 0x003A3EE4 File Offset: 0x003A20E4
		// (set) Token: 0x0600DB70 RID: 56176 RVA: 0x0007507C File Offset: 0x0007327C
		public unsafe List<EventRecordEntryV01> SummaryTrackedEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_SummaryTrackedEvents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<EventRecordEntryV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_SummaryTrackedEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700458B RID: 17803
		// (get) Token: 0x0600DB71 RID: 56177 RVA: 0x003A3F14 File Offset: 0x003A2114
		// (set) Token: 0x0600DB72 RID: 56178 RVA: 0x0007509B File Offset: 0x0007329B
		public unsafe int PediaCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_PediaCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_PediaCount)) = value;
			}
		}

		// Token: 0x1700458C RID: 17804
		// (get) Token: 0x0600DB73 RID: 56179 RVA: 0x003A3F3C File Offset: 0x003A213C
		// (set) Token: 0x0600DB74 RID: 56180 RVA: 0x000750B6 File Offset: 0x000732B6
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x1700458D RID: 17805
		// (get) Token: 0x0600DB75 RID: 56181 RVA: 0x003A3F64 File Offset: 0x003A2164
		// (set) Token: 0x0600DB76 RID: 56182 RVA: 0x000750D1 File Offset: 0x000732D1
		public unsafe bool IsGameOver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_IsGameOver);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_IsGameOver)) = value;
			}
		}

		// Token: 0x1700458E RID: 17806
		// (get) Token: 0x0600DB77 RID: 56183 RVA: 0x003A3F8C File Offset: 0x003A218C
		// (set) Token: 0x0600DB78 RID: 56184 RVA: 0x000750EC File Offset: 0x000732EC
		public unsafe bool TarrEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_TarrEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_TarrEnabled)) = value;
			}
		}

		// Token: 0x1700458F RID: 17807
		// (get) Token: 0x0600DB79 RID: 56185 RVA: 0x003A3FB4 File Offset: 0x003A21B4
		// (set) Token: 0x0600DB7A RID: 56186 RVA: 0x00075107 File Offset: 0x00073307
		public unsafe bool FeralEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_FeralEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_FeralEnabled)) = value;
			}
		}

		// Token: 0x17004590 RID: 17808
		// (get) Token: 0x0600DB7B RID: 56187 RVA: 0x003A3FDC File Offset: 0x003A21DC
		// (set) Token: 0x0600DB7C RID: 56188 RVA: 0x00075122 File Offset: 0x00073322
		public unsafe int ZoneId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_ZoneId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_ZoneId)) = value;
			}
		}

		// Token: 0x17004591 RID: 17809
		// (get) Token: 0x0600DB7D RID: 56189 RVA: 0x003A4004 File Offset: 0x003A2204
		// (set) Token: 0x0600DB7E RID: 56190 RVA: 0x0007513D File Offset: 0x0007333D
		public unsafe int IconId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_IconId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_IconId)) = value;
			}
		}

		// Token: 0x17004592 RID: 17810
		// (get) Token: 0x0600DB7F RID: 56191 RVA: 0x003A402C File Offset: 0x003A222C
		// (set) Token: 0x0600DB80 RID: 56192 RVA: 0x00075158 File Offset: 0x00073358
		public unsafe ulong SaveNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_SaveNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_SaveNumber)) = value;
			}
		}

		// Token: 0x17004593 RID: 17811
		// (get) Token: 0x0600DB81 RID: 56193 RVA: 0x003A4054 File Offset: 0x003A2254
		// (set) Token: 0x0600DB82 RID: 56194 RVA: 0x00075173 File Offset: 0x00073373
		public unsafe DateTimeOffset SaveTimestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_SaveTimestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV03.NativeFieldInfoPtr_SaveTimestamp)) = value;
			}
		}

		// Token: 0x04008EF7 RID: 36599
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x04008EF8 RID: 36600
		private static readonly IntPtr NativeFieldInfoPtr_Currencies;

		// Token: 0x04008EF9 RID: 36601
		private static readonly IntPtr NativeFieldInfoPtr_SummaryTrackedEvents;

		// Token: 0x04008EFA RID: 36602
		private static readonly IntPtr NativeFieldInfoPtr_PediaCount;

		// Token: 0x04008EFB RID: 36603
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x04008EFC RID: 36604
		private static readonly IntPtr NativeFieldInfoPtr_IsGameOver;

		// Token: 0x04008EFD RID: 36605
		private static readonly IntPtr NativeFieldInfoPtr_TarrEnabled;

		// Token: 0x04008EFE RID: 36606
		private static readonly IntPtr NativeFieldInfoPtr_FeralEnabled;

		// Token: 0x04008EFF RID: 36607
		private static readonly IntPtr NativeFieldInfoPtr_ZoneId;

		// Token: 0x04008F00 RID: 36608
		private static readonly IntPtr NativeFieldInfoPtr_IconId;

		// Token: 0x04008F01 RID: 36609
		private static readonly IntPtr NativeFieldInfoPtr_SaveNumber;

		// Token: 0x04008F02 RID: 36610
		private static readonly IntPtr NativeFieldInfoPtr_SaveTimestamp;

		// Token: 0x04008F03 RID: 36611
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008F04 RID: 36612
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008F05 RID: 36613
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GameSummaryV02_0;

		// Token: 0x04008F06 RID: 36614
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008F07 RID: 36615
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008F08 RID: 36616
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_GameSummaryV02_0;

		// Token: 0x04008F09 RID: 36617
		private static readonly IntPtr NativeMethodInfoPtr_ReadDateTimeOffset_Private_Static_DateTimeOffset_BinaryReader_0;

		// Token: 0x04008F0A RID: 36618
		private static readonly IntPtr NativeMethodInfoPtr_WriteDateTimeOffset_Private_Static_Void_BinaryWriter_DateTimeOffset_0;

		// Token: 0x04008F0B RID: 36619
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_GameSummaryV03_BinaryReader_0;

		// Token: 0x04008F0C RID: 36620
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSummaryV03_GameSummaryV03_0;
	}
}
