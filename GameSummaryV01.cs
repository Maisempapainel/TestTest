using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A8B RID: 2699
	public class GameSummaryV01 : PersistedDataSet
	{
		// Token: 0x0600DB1C RID: 56092 RVA: 0x003A2D44 File Offset: 0x003A0F44
		// Note: this type is marked as 'beforefieldinit'.
		static GameSummaryV01()
		{
			Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameSummaryV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr);
			GameSummaryV01.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "GameVersion");
			GameSummaryV01.NativeFieldInfoPtr_Currency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "Currency");
			GameSummaryV01.NativeFieldInfoPtr_PediaCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "PediaCount");
			GameSummaryV01.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "WorldTime");
			GameSummaryV01.NativeFieldInfoPtr_IsGameOver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "IsGameOver");
			GameSummaryV01.NativeFieldInfoPtr_TarrEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "TarrEnabled");
			GameSummaryV01.NativeFieldInfoPtr_FeralEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "FeralEnabled");
			GameSummaryV01.NativeFieldInfoPtr_ZoneId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "ZoneId");
			GameSummaryV01.NativeFieldInfoPtr_IconId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "IconId");
			GameSummaryV01.NativeFieldInfoPtr_SaveNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "SaveNumber");
			GameSummaryV01.NativeFieldInfoPtr_SaveTimestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, "SaveTimestamp");
			GameSummaryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, 100689673);
			GameSummaryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, 100689674);
			GameSummaryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, 100689675);
			GameSummaryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, 100689676);
			GameSummaryV01.NativeMethodInfoPtr_ReadDateTimeOffset_Private_DateTimeOffset_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, 100689677);
			GameSummaryV01.NativeMethodInfoPtr_WriteDateTimeOffset_Private_Void_BinaryWriter_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, 100689678);
			GameSummaryV01.NativeMethodInfoPtr_Load_Public_Static_GameSummaryV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, 100689679);
			GameSummaryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSummaryV01_GameSummaryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, 100689680);
			GameSummaryV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr, 100689681);
		}

		// Token: 0x1700457A RID: 17786
		// (get) Token: 0x0600DB1D RID: 56093 RVA: 0x003A2F04 File Offset: 0x003A1104
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263622, XrefRangeEnd = 263624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700457B RID: 17787
		// (get) Token: 0x0600DB1E RID: 56094 RVA: 0x003A2F48 File Offset: 0x003A1148
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DB1F RID: 56095 RVA: 0x003A2F90 File Offset: 0x003A1190
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263624, XrefRangeEnd = 263636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB20 RID: 56096 RVA: 0x003A2FE0 File Offset: 0x003A11E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263636, XrefRangeEnd = 263645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB21 RID: 56097 RVA: 0x003A3030 File Offset: 0x003A1230
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263645, XrefRangeEnd = 263650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTimeOffset ReadDateTimeOffset(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV01.NativeMethodInfoPtr_ReadDateTimeOffset_Private_DateTimeOffset_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600DB22 RID: 56098 RVA: 0x003A3080 File Offset: 0x003A1280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263650, XrefRangeEnd = 263659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteDateTimeOffset(BinaryWriter writer, DateTimeOffset dateTimeOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV01.NativeMethodInfoPtr_WriteDateTimeOffset_Private_Void_BinaryWriter_DateTimeOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB23 RID: 56099 RVA: 0x003A30D0 File Offset: 0x003A12D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263659, XrefRangeEnd = 263664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameSummaryV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV01.NativeMethodInfoPtr_Load_Public_Static_GameSummaryV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameSummaryV01>(intPtr3) : null;
		}

		// Token: 0x0600DB24 RID: 56100 RVA: 0x003A3114 File Offset: 0x003A1314
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameSummaryV01 expected, GameSummaryV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSummaryV01_GameSummaryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB25 RID: 56101 RVA: 0x003A315C File Offset: 0x003A135C
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameSummaryV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSummaryV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB26 RID: 56102 RVA: 0x00074DC5 File Offset: 0x00072FC5
		public GameSummaryV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700456F RID: 17775
		// (get) Token: 0x0600DB27 RID: 56103 RVA: 0x003A3198 File Offset: 0x003A1398
		// (set) Token: 0x0600DB28 RID: 56104 RVA: 0x00074DCE File Offset: 0x00072FCE
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004570 RID: 17776
		// (get) Token: 0x0600DB29 RID: 56105 RVA: 0x003A31C0 File Offset: 0x003A13C0
		// (set) Token: 0x0600DB2A RID: 56106 RVA: 0x00074DED File Offset: 0x00072FED
		public unsafe int Currency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_Currency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_Currency)) = value;
			}
		}

		// Token: 0x17004571 RID: 17777
		// (get) Token: 0x0600DB2B RID: 56107 RVA: 0x003A31E8 File Offset: 0x003A13E8
		// (set) Token: 0x0600DB2C RID: 56108 RVA: 0x00074E08 File Offset: 0x00073008
		public unsafe int PediaCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_PediaCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_PediaCount)) = value;
			}
		}

		// Token: 0x17004572 RID: 17778
		// (get) Token: 0x0600DB2D RID: 56109 RVA: 0x003A3210 File Offset: 0x003A1410
		// (set) Token: 0x0600DB2E RID: 56110 RVA: 0x00074E23 File Offset: 0x00073023
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17004573 RID: 17779
		// (get) Token: 0x0600DB2F RID: 56111 RVA: 0x003A3238 File Offset: 0x003A1438
		// (set) Token: 0x0600DB30 RID: 56112 RVA: 0x00074E3E File Offset: 0x0007303E
		public unsafe bool IsGameOver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_IsGameOver);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_IsGameOver)) = value;
			}
		}

		// Token: 0x17004574 RID: 17780
		// (get) Token: 0x0600DB31 RID: 56113 RVA: 0x003A3260 File Offset: 0x003A1460
		// (set) Token: 0x0600DB32 RID: 56114 RVA: 0x00074E59 File Offset: 0x00073059
		public unsafe bool TarrEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_TarrEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_TarrEnabled)) = value;
			}
		}

		// Token: 0x17004575 RID: 17781
		// (get) Token: 0x0600DB33 RID: 56115 RVA: 0x003A3288 File Offset: 0x003A1488
		// (set) Token: 0x0600DB34 RID: 56116 RVA: 0x00074E74 File Offset: 0x00073074
		public unsafe bool FeralEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_FeralEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_FeralEnabled)) = value;
			}
		}

		// Token: 0x17004576 RID: 17782
		// (get) Token: 0x0600DB35 RID: 56117 RVA: 0x003A32B0 File Offset: 0x003A14B0
		// (set) Token: 0x0600DB36 RID: 56118 RVA: 0x00074E8F File Offset: 0x0007308F
		public unsafe int ZoneId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_ZoneId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_ZoneId)) = value;
			}
		}

		// Token: 0x17004577 RID: 17783
		// (get) Token: 0x0600DB37 RID: 56119 RVA: 0x003A32D8 File Offset: 0x003A14D8
		// (set) Token: 0x0600DB38 RID: 56120 RVA: 0x00074EAA File Offset: 0x000730AA
		public unsafe int IconId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_IconId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_IconId)) = value;
			}
		}

		// Token: 0x17004578 RID: 17784
		// (get) Token: 0x0600DB39 RID: 56121 RVA: 0x003A3300 File Offset: 0x003A1500
		// (set) Token: 0x0600DB3A RID: 56122 RVA: 0x00074EC5 File Offset: 0x000730C5
		public unsafe ulong SaveNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_SaveNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_SaveNumber)) = value;
			}
		}

		// Token: 0x17004579 RID: 17785
		// (get) Token: 0x0600DB3B RID: 56123 RVA: 0x003A3328 File Offset: 0x003A1528
		// (set) Token: 0x0600DB3C RID: 56124 RVA: 0x00074EE0 File Offset: 0x000730E0
		public unsafe DateTimeOffset SaveTimestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_SaveTimestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV01.NativeFieldInfoPtr_SaveTimestamp)) = value;
			}
		}

		// Token: 0x04008ECE RID: 36558
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x04008ECF RID: 36559
		private static readonly IntPtr NativeFieldInfoPtr_Currency;

		// Token: 0x04008ED0 RID: 36560
		private static readonly IntPtr NativeFieldInfoPtr_PediaCount;

		// Token: 0x04008ED1 RID: 36561
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x04008ED2 RID: 36562
		private static readonly IntPtr NativeFieldInfoPtr_IsGameOver;

		// Token: 0x04008ED3 RID: 36563
		private static readonly IntPtr NativeFieldInfoPtr_TarrEnabled;

		// Token: 0x04008ED4 RID: 36564
		private static readonly IntPtr NativeFieldInfoPtr_FeralEnabled;

		// Token: 0x04008ED5 RID: 36565
		private static readonly IntPtr NativeFieldInfoPtr_ZoneId;

		// Token: 0x04008ED6 RID: 36566
		private static readonly IntPtr NativeFieldInfoPtr_IconId;

		// Token: 0x04008ED7 RID: 36567
		private static readonly IntPtr NativeFieldInfoPtr_SaveNumber;

		// Token: 0x04008ED8 RID: 36568
		private static readonly IntPtr NativeFieldInfoPtr_SaveTimestamp;

		// Token: 0x04008ED9 RID: 36569
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008EDA RID: 36570
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008EDB RID: 36571
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008EDC RID: 36572
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008EDD RID: 36573
		private static readonly IntPtr NativeMethodInfoPtr_ReadDateTimeOffset_Private_DateTimeOffset_BinaryReader_0;

		// Token: 0x04008EDE RID: 36574
		private static readonly IntPtr NativeMethodInfoPtr_WriteDateTimeOffset_Private_Void_BinaryWriter_DateTimeOffset_0;

		// Token: 0x04008EDF RID: 36575
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_GameSummaryV01_BinaryReader_0;

		// Token: 0x04008EE0 RID: 36576
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSummaryV01_GameSummaryV01_0;

		// Token: 0x04008EE1 RID: 36577
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
