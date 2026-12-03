using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A8C RID: 2700
	public class GameSummaryV02 : VersionedPersistedDataSet<GameSummaryV01>
	{
		// Token: 0x0600DB3D RID: 56125 RVA: 0x003A3350 File Offset: 0x003A1550
		// Note: this type is marked as 'beforefieldinit'.
		static GameSummaryV02()
		{
			Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GameSummaryV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr);
			GameSummaryV02.NativeFieldInfoPtr_GameVersion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "GameVersion");
			GameSummaryV02.NativeFieldInfoPtr_Currencies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "Currencies");
			GameSummaryV02.NativeFieldInfoPtr_PediaCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "PediaCount");
			GameSummaryV02.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "WorldTime");
			GameSummaryV02.NativeFieldInfoPtr_IsGameOver = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "IsGameOver");
			GameSummaryV02.NativeFieldInfoPtr_TarrEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "TarrEnabled");
			GameSummaryV02.NativeFieldInfoPtr_FeralEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "FeralEnabled");
			GameSummaryV02.NativeFieldInfoPtr_ZoneId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "ZoneId");
			GameSummaryV02.NativeFieldInfoPtr_IconId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "IconId");
			GameSummaryV02.NativeFieldInfoPtr_SaveNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "SaveNumber");
			GameSummaryV02.NativeFieldInfoPtr_SaveTimestamp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, "SaveTimestamp");
			GameSummaryV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, 100689682);
			GameSummaryV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, 100689683);
			GameSummaryV02.NativeMethodInfoPtr__ctor_Public_Void_GameSummaryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, 100689684);
			GameSummaryV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, 100689685);
			GameSummaryV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, 100689686);
			GameSummaryV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_GameSummaryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, 100689687);
			GameSummaryV02.NativeMethodInfoPtr_ReadDateTimeOffset_Private_DateTimeOffset_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, 100689688);
			GameSummaryV02.NativeMethodInfoPtr_WriteDateTimeOffset_Private_Void_BinaryWriter_DateTimeOffset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, 100689689);
			GameSummaryV02.NativeMethodInfoPtr_Load_Public_Static_GameSummaryV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, 100689690);
			GameSummaryV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSummaryV02_GameSummaryV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr, 100689691);
		}

		// Token: 0x17004587 RID: 17799
		// (get) Token: 0x0600DB3E RID: 56126 RVA: 0x003A3524 File Offset: 0x003A1724
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DB3F RID: 56127 RVA: 0x003A356C File Offset: 0x003A176C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 263678, RefRangeEnd = 263681, XrefRangeStart = 263664, XrefRangeEnd = 263678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameSummaryV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB40 RID: 56128 RVA: 0x003A35A8 File Offset: 0x003A17A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263681, XrefRangeEnd = 263695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameSummaryV02(GameSummaryV01 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameSummaryV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV02.NativeMethodInfoPtr__ctor_Public_Void_GameSummaryV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB41 RID: 56129 RVA: 0x003A35F4 File Offset: 0x003A17F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263695, XrefRangeEnd = 263711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB42 RID: 56130 RVA: 0x003A3644 File Offset: 0x003A1844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263711, XrefRangeEnd = 263723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB43 RID: 56131 RVA: 0x003A3694 File Offset: 0x003A1894
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263723, XrefRangeEnd = 263736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(GameSummaryV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GameSummaryV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_GameSummaryV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB44 RID: 56132 RVA: 0x003A36E4 File Offset: 0x003A18E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263736, XrefRangeEnd = 263741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DateTimeOffset ReadDateTimeOffset(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV02.NativeMethodInfoPtr_ReadDateTimeOffset_Private_DateTimeOffset_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600DB45 RID: 56133 RVA: 0x003A3734 File Offset: 0x003A1934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263741, XrefRangeEnd = 263750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void WriteDateTimeOffset(BinaryWriter writer, DateTimeOffset dateTimeOffset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeOffset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV02.NativeMethodInfoPtr_WriteDateTimeOffset_Private_Void_BinaryWriter_DateTimeOffset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB46 RID: 56134 RVA: 0x003A3784 File Offset: 0x003A1984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263750, XrefRangeEnd = 263755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GameSummaryV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV02.NativeMethodInfoPtr_Load_Public_Static_GameSummaryV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameSummaryV02>(intPtr3) : null;
		}

		// Token: 0x0600DB47 RID: 56135 RVA: 0x003A37C8 File Offset: 0x003A19C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263755, XrefRangeEnd = 263762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GameSummaryV02 expected, GameSummaryV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameSummaryV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSummaryV02_GameSummaryV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DB48 RID: 56136 RVA: 0x00074EFB File Offset: 0x000730FB
		public GameSummaryV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700457C RID: 17788
		// (get) Token: 0x0600DB49 RID: 56137 RVA: 0x003A3810 File Offset: 0x003A1A10
		// (set) Token: 0x0600DB4A RID: 56138 RVA: 0x00074F04 File Offset: 0x00073104
		public unsafe string GameVersion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_GameVersion);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_GameVersion), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700457D RID: 17789
		// (get) Token: 0x0600DB4B RID: 56139 RVA: 0x003A3838 File Offset: 0x003A1A38
		// (set) Token: 0x0600DB4C RID: 56140 RVA: 0x00074F23 File Offset: 0x00073123
		public unsafe List<CurrencyDataV01> Currencies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_Currencies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CurrencyDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_Currencies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700457E RID: 17790
		// (get) Token: 0x0600DB4D RID: 56141 RVA: 0x003A3868 File Offset: 0x003A1A68
		// (set) Token: 0x0600DB4E RID: 56142 RVA: 0x00074F42 File Offset: 0x00073142
		public unsafe int PediaCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_PediaCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_PediaCount)) = value;
			}
		}

		// Token: 0x1700457F RID: 17791
		// (get) Token: 0x0600DB4F RID: 56143 RVA: 0x003A3890 File Offset: 0x003A1A90
		// (set) Token: 0x0600DB50 RID: 56144 RVA: 0x00074F5D File Offset: 0x0007315D
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17004580 RID: 17792
		// (get) Token: 0x0600DB51 RID: 56145 RVA: 0x003A38B8 File Offset: 0x003A1AB8
		// (set) Token: 0x0600DB52 RID: 56146 RVA: 0x00074F78 File Offset: 0x00073178
		public unsafe bool IsGameOver
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_IsGameOver);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_IsGameOver)) = value;
			}
		}

		// Token: 0x17004581 RID: 17793
		// (get) Token: 0x0600DB53 RID: 56147 RVA: 0x003A38E0 File Offset: 0x003A1AE0
		// (set) Token: 0x0600DB54 RID: 56148 RVA: 0x00074F93 File Offset: 0x00073193
		public unsafe bool TarrEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_TarrEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_TarrEnabled)) = value;
			}
		}

		// Token: 0x17004582 RID: 17794
		// (get) Token: 0x0600DB55 RID: 56149 RVA: 0x003A3908 File Offset: 0x003A1B08
		// (set) Token: 0x0600DB56 RID: 56150 RVA: 0x00074FAE File Offset: 0x000731AE
		public unsafe bool FeralEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_FeralEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_FeralEnabled)) = value;
			}
		}

		// Token: 0x17004583 RID: 17795
		// (get) Token: 0x0600DB57 RID: 56151 RVA: 0x003A3930 File Offset: 0x003A1B30
		// (set) Token: 0x0600DB58 RID: 56152 RVA: 0x00074FC9 File Offset: 0x000731C9
		public unsafe int ZoneId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_ZoneId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_ZoneId)) = value;
			}
		}

		// Token: 0x17004584 RID: 17796
		// (get) Token: 0x0600DB59 RID: 56153 RVA: 0x003A3958 File Offset: 0x003A1B58
		// (set) Token: 0x0600DB5A RID: 56154 RVA: 0x00074FE4 File Offset: 0x000731E4
		public unsafe int IconId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_IconId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_IconId)) = value;
			}
		}

		// Token: 0x17004585 RID: 17797
		// (get) Token: 0x0600DB5B RID: 56155 RVA: 0x003A3980 File Offset: 0x003A1B80
		// (set) Token: 0x0600DB5C RID: 56156 RVA: 0x00074FFF File Offset: 0x000731FF
		public unsafe ulong SaveNumber
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_SaveNumber);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_SaveNumber)) = value;
			}
		}

		// Token: 0x17004586 RID: 17798
		// (get) Token: 0x0600DB5D RID: 56157 RVA: 0x003A39A8 File Offset: 0x003A1BA8
		// (set) Token: 0x0600DB5E RID: 56158 RVA: 0x0007501A File Offset: 0x0007321A
		public unsafe DateTimeOffset SaveTimestamp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_SaveTimestamp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GameSummaryV02.NativeFieldInfoPtr_SaveTimestamp)) = value;
			}
		}

		// Token: 0x04008EE2 RID: 36578
		private static readonly IntPtr NativeFieldInfoPtr_GameVersion;

		// Token: 0x04008EE3 RID: 36579
		private static readonly IntPtr NativeFieldInfoPtr_Currencies;

		// Token: 0x04008EE4 RID: 36580
		private static readonly IntPtr NativeFieldInfoPtr_PediaCount;

		// Token: 0x04008EE5 RID: 36581
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x04008EE6 RID: 36582
		private static readonly IntPtr NativeFieldInfoPtr_IsGameOver;

		// Token: 0x04008EE7 RID: 36583
		private static readonly IntPtr NativeFieldInfoPtr_TarrEnabled;

		// Token: 0x04008EE8 RID: 36584
		private static readonly IntPtr NativeFieldInfoPtr_FeralEnabled;

		// Token: 0x04008EE9 RID: 36585
		private static readonly IntPtr NativeFieldInfoPtr_ZoneId;

		// Token: 0x04008EEA RID: 36586
		private static readonly IntPtr NativeFieldInfoPtr_IconId;

		// Token: 0x04008EEB RID: 36587
		private static readonly IntPtr NativeFieldInfoPtr_SaveNumber;

		// Token: 0x04008EEC RID: 36588
		private static readonly IntPtr NativeFieldInfoPtr_SaveTimestamp;

		// Token: 0x04008EED RID: 36589
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008EEE RID: 36590
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008EEF RID: 36591
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_GameSummaryV01_0;

		// Token: 0x04008EF0 RID: 36592
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008EF1 RID: 36593
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008EF2 RID: 36594
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_GameSummaryV01_0;

		// Token: 0x04008EF3 RID: 36595
		private static readonly IntPtr NativeMethodInfoPtr_ReadDateTimeOffset_Private_DateTimeOffset_BinaryReader_0;

		// Token: 0x04008EF4 RID: 36596
		private static readonly IntPtr NativeMethodInfoPtr_WriteDateTimeOffset_Private_Void_BinaryWriter_DateTimeOffset_0;

		// Token: 0x04008EF5 RID: 36597
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_GameSummaryV02_BinaryReader_0;

		// Token: 0x04008EF6 RID: 36598
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GameSummaryV02_GameSummaryV02_0;
	}
}
