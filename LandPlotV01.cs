using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A9F RID: 2719
	public class LandPlotV01 : PersistedDataSet
	{
		// Token: 0x0600DE6A RID: 56938 RVA: 0x003ACADC File Offset: 0x003AACDC
		// Note: this type is marked as 'beforefieldinit'.
		static LandPlotV01()
		{
			Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "LandPlotV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr);
			LandPlotV01.NativeFieldInfoPtr_FeederNextTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "FeederNextTime");
			LandPlotV01.NativeFieldInfoPtr_FeederPendingCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "FeederPendingCount");
			LandPlotV01.NativeFieldInfoPtr_FeederCycleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "FeederCycleSpeed");
			LandPlotV01.NativeFieldInfoPtr_CollectorNextTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "CollectorNextTime");
			LandPlotV01.NativeFieldInfoPtr_AttachedDeathTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "AttachedDeathTime");
			LandPlotV01.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "TypeId");
			LandPlotV01.NativeFieldInfoPtr_ResourceGrowerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "ResourceGrowerId");
			LandPlotV01.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "ID");
			LandPlotV01.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "Upgrades");
			LandPlotV01.NativeFieldInfoPtr_SiloAmmo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "SiloAmmo");
			LandPlotV01.NativeFieldInfoPtr_SiloActivatorIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "SiloActivatorIndices");
			LandPlotV01.NativeFieldInfoPtr_AshUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "AshUnits");
			LandPlotV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, 100689899);
			LandPlotV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, 100689900);
			LandPlotV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, 100689901);
			LandPlotV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, 100689902);
			LandPlotV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, 100689903);
			LandPlotV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_LandPlotV01_LandPlotV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, 100689904);
		}

		// Token: 0x170046D3 RID: 18131
		// (get) Token: 0x0600DE6B RID: 56939 RVA: 0x003ACC74 File Offset: 0x003AAE74
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268841, XrefRangeEnd = 268843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170046D4 RID: 18132
		// (get) Token: 0x0600DE6C RID: 56940 RVA: 0x003ACCB8 File Offset: 0x003AAEB8
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DE6D RID: 56941 RVA: 0x003ACD00 File Offset: 0x003AAF00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268843, XrefRangeEnd = 268858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LandPlotV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE6E RID: 56942 RVA: 0x003ACD3C File Offset: 0x003AAF3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268858, XrefRangeEnd = 268925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE6F RID: 56943 RVA: 0x003ACD8C File Offset: 0x003AAF8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268925, XrefRangeEnd = 268992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE70 RID: 56944 RVA: 0x003ACDDC File Offset: 0x003AAFDC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 269026, RefRangeEnd = 269027, XrefRangeStart = 268992, XrefRangeEnd = 269026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(LandPlotV01 expected, LandPlotV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_LandPlotV01_LandPlotV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE71 RID: 56945 RVA: 0x000771F7 File Offset: 0x000753F7
		public LandPlotV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046C7 RID: 18119
		// (get) Token: 0x0600DE72 RID: 56946 RVA: 0x003ACE24 File Offset: 0x003AB024
		// (set) Token: 0x0600DE73 RID: 56947 RVA: 0x00077200 File Offset: 0x00075400
		public unsafe double FeederNextTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_FeederNextTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_FeederNextTime)) = value;
			}
		}

		// Token: 0x170046C8 RID: 18120
		// (get) Token: 0x0600DE74 RID: 56948 RVA: 0x003ACE4C File Offset: 0x003AB04C
		// (set) Token: 0x0600DE75 RID: 56949 RVA: 0x0007721B File Offset: 0x0007541B
		public unsafe int FeederPendingCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_FeederPendingCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_FeederPendingCount)) = value;
			}
		}

		// Token: 0x170046C9 RID: 18121
		// (get) Token: 0x0600DE76 RID: 56950 RVA: 0x003ACE74 File Offset: 0x003AB074
		// (set) Token: 0x0600DE77 RID: 56951 RVA: 0x00077236 File Offset: 0x00075436
		public unsafe SlimeFeeder.FeedSpeed FeederCycleSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_FeederCycleSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_FeederCycleSpeed)) = value;
			}
		}

		// Token: 0x170046CA RID: 18122
		// (get) Token: 0x0600DE78 RID: 56952 RVA: 0x003ACE9C File Offset: 0x003AB09C
		// (set) Token: 0x0600DE79 RID: 56953 RVA: 0x00077251 File Offset: 0x00075451
		public unsafe double CollectorNextTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_CollectorNextTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_CollectorNextTime)) = value;
			}
		}

		// Token: 0x170046CB RID: 18123
		// (get) Token: 0x0600DE7A RID: 56954 RVA: 0x003ACEC4 File Offset: 0x003AB0C4
		// (set) Token: 0x0600DE7B RID: 56955 RVA: 0x0007726C File Offset: 0x0007546C
		public unsafe double AttachedDeathTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_AttachedDeathTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_AttachedDeathTime)) = value;
			}
		}

		// Token: 0x170046CC RID: 18124
		// (get) Token: 0x0600DE7C RID: 56956 RVA: 0x003ACEEC File Offset: 0x003AB0EC
		// (set) Token: 0x0600DE7D RID: 56957 RVA: 0x00077287 File Offset: 0x00075487
		public unsafe LandPlot.Id TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x170046CD RID: 18125
		// (get) Token: 0x0600DE7E RID: 56958 RVA: 0x003ACF14 File Offset: 0x003AB114
		// (set) Token: 0x0600DE7F RID: 56959 RVA: 0x000772A2 File Offset: 0x000754A2
		public unsafe int ResourceGrowerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_ResourceGrowerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_ResourceGrowerId)) = value;
			}
		}

		// Token: 0x170046CE RID: 18126
		// (get) Token: 0x0600DE80 RID: 56960 RVA: 0x003ACF3C File Offset: 0x003AB13C
		// (set) Token: 0x0600DE81 RID: 56961 RVA: 0x000772BD File Offset: 0x000754BD
		public unsafe string ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_ID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_ID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170046CF RID: 18127
		// (get) Token: 0x0600DE82 RID: 56962 RVA: 0x003ACF64 File Offset: 0x003AB164
		// (set) Token: 0x0600DE83 RID: 56963 RVA: 0x000772DC File Offset: 0x000754DC
		public unsafe List<LandPlot.Upgrade> Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LandPlot.Upgrade>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046D0 RID: 18128
		// (get) Token: 0x0600DE84 RID: 56964 RVA: 0x003ACF94 File Offset: 0x003AB194
		// (set) Token: 0x0600DE85 RID: 56965 RVA: 0x000772FB File Offset: 0x000754FB
		public unsafe Dictionary<string, List<AmmoDataV01>> SiloAmmo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_SiloAmmo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, List<AmmoDataV01>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_SiloAmmo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046D1 RID: 18129
		// (get) Token: 0x0600DE86 RID: 56966 RVA: 0x003ACFC4 File Offset: 0x003AB1C4
		// (set) Token: 0x0600DE87 RID: 56967 RVA: 0x0007731A File Offset: 0x0007551A
		public unsafe List<int> SiloActivatorIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_SiloActivatorIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_SiloActivatorIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046D2 RID: 18130
		// (get) Token: 0x0600DE88 RID: 56968 RVA: 0x003ACFF4 File Offset: 0x003AB1F4
		// (set) Token: 0x0600DE89 RID: 56969 RVA: 0x00077339 File Offset: 0x00075539
		public unsafe float AshUnits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_AshUnits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.NativeFieldInfoPtr_AshUnits)) = value;
			}
		}

		// Token: 0x040090C9 RID: 37065
		private static readonly IntPtr NativeFieldInfoPtr_FeederNextTime;

		// Token: 0x040090CA RID: 37066
		private static readonly IntPtr NativeFieldInfoPtr_FeederPendingCount;

		// Token: 0x040090CB RID: 37067
		private static readonly IntPtr NativeFieldInfoPtr_FeederCycleSpeed;

		// Token: 0x040090CC RID: 37068
		private static readonly IntPtr NativeFieldInfoPtr_CollectorNextTime;

		// Token: 0x040090CD RID: 37069
		private static readonly IntPtr NativeFieldInfoPtr_AttachedDeathTime;

		// Token: 0x040090CE RID: 37070
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x040090CF RID: 37071
		private static readonly IntPtr NativeFieldInfoPtr_ResourceGrowerId;

		// Token: 0x040090D0 RID: 37072
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x040090D1 RID: 37073
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x040090D2 RID: 37074
		private static readonly IntPtr NativeFieldInfoPtr_SiloAmmo;

		// Token: 0x040090D3 RID: 37075
		private static readonly IntPtr NativeFieldInfoPtr_SiloActivatorIndices;

		// Token: 0x040090D4 RID: 37076
		private static readonly IntPtr NativeFieldInfoPtr_AshUnits;

		// Token: 0x040090D5 RID: 37077
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040090D6 RID: 37078
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040090D7 RID: 37079
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040090D8 RID: 37080
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040090D9 RID: 37081
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040090DA RID: 37082
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_LandPlotV01_LandPlotV01_0;

		// Token: 0x0200169E RID: 5790
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.LandPlotV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017FC6 RID: 98246 RVA: 0x005A57D0 File Offset: 0x005A39D0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr);
				LandPlotV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, "<>9");
				LandPlotV01.__c.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, "<>9__17_0");
				LandPlotV01.__c.NativeFieldInfoPtr___9__17_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, "<>9__17_1");
				LandPlotV01.__c.NativeFieldInfoPtr___9__17_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, "<>9__17_3");
				LandPlotV01.__c.NativeFieldInfoPtr___9__18_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, "<>9__18_0");
				LandPlotV01.__c.NativeFieldInfoPtr___9__18_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, "<>9__18_1");
				LandPlotV01.__c.NativeFieldInfoPtr___9__18_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, "<>9__18_2");
				LandPlotV01.__c.NativeFieldInfoPtr___9__18_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, "<>9__18_3");
				LandPlotV01.__c.NativeFieldInfoPtr___9__19_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, "<>9__19_0");
				LandPlotV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, 100689906);
				LandPlotV01.__c.NativeMethodInfoPtr__LoadData_b__17_0_Internal_Upgrade_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, 100689907);
				LandPlotV01.__c.NativeMethodInfoPtr__LoadData_b__17_1_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, 100689908);
				LandPlotV01.__c.NativeMethodInfoPtr__LoadData_b__17_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, 100689909);
				LandPlotV01.__c.NativeMethodInfoPtr__WriteData_b__18_0_Internal_Int32_Upgrade_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, 100689910);
				LandPlotV01.__c.NativeMethodInfoPtr__WriteData_b__18_1_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, 100689911);
				LandPlotV01.__c.NativeMethodInfoPtr__WriteData_b__18_2_Internal_Void_BinaryWriter_List_1_AmmoDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, 100689912);
				LandPlotV01.__c.NativeMethodInfoPtr__WriteData_b__18_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, 100689913);
				LandPlotV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__19_0_Internal_Void_List_1_AmmoDataV01_List_1_AmmoDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr, 100689914);
			}

			// Token: 0x06017FC7 RID: 98247 RVA: 0x005A5964 File Offset: 0x005A3B64
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlotV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FC8 RID: 98248 RVA: 0x005A59A0 File Offset: 0x005A3BA0
			[CallerCount(0)]
			public unsafe LandPlot.Upgrade _LoadData_b__17_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c.NativeMethodInfoPtr__LoadData_b__17_0_Internal_Upgrade_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017FC9 RID: 98249 RVA: 0x005A59EC File Offset: 0x005A3BEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__17_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c.NativeMethodInfoPtr__LoadData_b__17_1_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06017FCA RID: 98250 RVA: 0x005A5A34 File Offset: 0x005A3C34
			[CallerCount(0)]
			public unsafe int _LoadData_b__17_3(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c.NativeMethodInfoPtr__LoadData_b__17_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017FCB RID: 98251 RVA: 0x005A5A80 File Offset: 0x005A3C80
			[CallerCount(0)]
			public unsafe int _WriteData_b__18_0(LandPlot.Upgrade v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c.NativeMethodInfoPtr__WriteData_b__18_0_Internal_Int32_Upgrade_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017FCC RID: 98252 RVA: 0x005A5ACC File Offset: 0x005A3CCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__18_1(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c.NativeMethodInfoPtr__WriteData_b__18_1_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FCD RID: 98253 RVA: 0x005A5B20 File Offset: 0x005A3D20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268834, XrefRangeEnd = 268837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__18_2(BinaryWriter w, List<AmmoDataV01> val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c.NativeMethodInfoPtr__WriteData_b__18_2_Internal_Void_BinaryWriter_List_1_AmmoDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FCE RID: 98254 RVA: 0x005A5B74 File Offset: 0x005A3D74
			[CallerCount(0)]
			public unsafe int _WriteData_b__18_3(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c.NativeMethodInfoPtr__WriteData_b__18_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017FCF RID: 98255 RVA: 0x005A5BC0 File Offset: 0x005A3DC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268837, XrefRangeEnd = 268838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__19_0(List<AmmoDataV01> e, List<AmmoDataV01> a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__19_0_Internal_Void_List_1_AmmoDataV01_List_1_AmmoDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FD0 RID: 98256 RVA: 0x000CAE47 File Offset: 0x000C9047
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AFD RID: 31485
			// (get) Token: 0x06017FD1 RID: 98257 RVA: 0x005A5C14 File Offset: 0x005A3E14
			// (set) Token: 0x06017FD2 RID: 98258 RVA: 0x000CAE50 File Offset: 0x000C9050
			public unsafe static LandPlotV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlotV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AFE RID: 31486
			// (get) Token: 0x06017FD3 RID: 98259 RVA: 0x005A5C3C File Offset: 0x005A3E3C
			// (set) Token: 0x06017FD4 RID: 98260 RVA: 0x000CAE62 File Offset: 0x000C9062
			public unsafe static Func<int, LandPlot.Upgrade> __9__17_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV01.__c.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, LandPlot.Upgrade>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV01.__c.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AFF RID: 31487
			// (get) Token: 0x06017FD5 RID: 98261 RVA: 0x005A5C64 File Offset: 0x005A3E64
			// (set) Token: 0x06017FD6 RID: 98262 RVA: 0x000CAE74 File Offset: 0x000C9074
			public unsafe static Func<BinaryReader, string> __9__17_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV01.__c.NativeFieldInfoPtr___9__17_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV01.__c.NativeFieldInfoPtr___9__17_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B00 RID: 31488
			// (get) Token: 0x06017FD7 RID: 98263 RVA: 0x005A5C8C File Offset: 0x005A3E8C
			// (set) Token: 0x06017FD8 RID: 98264 RVA: 0x000CAE86 File Offset: 0x000C9086
			public unsafe static Func<int, int> __9__17_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV01.__c.NativeFieldInfoPtr___9__17_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV01.__c.NativeFieldInfoPtr___9__17_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B01 RID: 31489
			// (get) Token: 0x06017FD9 RID: 98265 RVA: 0x005A5CB4 File Offset: 0x005A3EB4
			// (set) Token: 0x06017FDA RID: 98266 RVA: 0x000CAE98 File Offset: 0x000C9098
			public unsafe static Func<LandPlot.Upgrade, int> __9__18_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV01.__c.NativeFieldInfoPtr___9__18_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LandPlot.Upgrade, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV01.__c.NativeFieldInfoPtr___9__18_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B02 RID: 31490
			// (get) Token: 0x06017FDB RID: 98267 RVA: 0x005A5CDC File Offset: 0x005A3EDC
			// (set) Token: 0x06017FDC RID: 98268 RVA: 0x000CAEAA File Offset: 0x000C90AA
			public unsafe static Action<BinaryWriter, string> __9__18_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV01.__c.NativeFieldInfoPtr___9__18_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV01.__c.NativeFieldInfoPtr___9__18_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B03 RID: 31491
			// (get) Token: 0x06017FDD RID: 98269 RVA: 0x005A5D04 File Offset: 0x005A3F04
			// (set) Token: 0x06017FDE RID: 98270 RVA: 0x000CAEBC File Offset: 0x000C90BC
			public unsafe static Action<BinaryWriter, List<AmmoDataV01>> __9__18_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV01.__c.NativeFieldInfoPtr___9__18_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, List<AmmoDataV01>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV01.__c.NativeFieldInfoPtr___9__18_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B04 RID: 31492
			// (get) Token: 0x06017FDF RID: 98271 RVA: 0x005A5D2C File Offset: 0x005A3F2C
			// (set) Token: 0x06017FE0 RID: 98272 RVA: 0x000CAECE File Offset: 0x000C90CE
			public unsafe static Func<int, int> __9__18_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV01.__c.NativeFieldInfoPtr___9__18_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV01.__c.NativeFieldInfoPtr___9__18_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B05 RID: 31493
			// (get) Token: 0x06017FE1 RID: 98273 RVA: 0x005A5D54 File Offset: 0x005A3F54
			// (set) Token: 0x06017FE2 RID: 98274 RVA: 0x000CAEE0 File Offset: 0x000C90E0
			public unsafe static Action<List<AmmoDataV01>, List<AmmoDataV01>> __9__19_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV01.__c.NativeFieldInfoPtr___9__19_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<AmmoDataV01>, List<AmmoDataV01>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV01.__c.NativeFieldInfoPtr___9__19_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F854 RID: 63572
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F855 RID: 63573
			private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

			// Token: 0x0400F856 RID: 63574
			private static readonly IntPtr NativeFieldInfoPtr___9__17_1;

			// Token: 0x0400F857 RID: 63575
			private static readonly IntPtr NativeFieldInfoPtr___9__17_3;

			// Token: 0x0400F858 RID: 63576
			private static readonly IntPtr NativeFieldInfoPtr___9__18_0;

			// Token: 0x0400F859 RID: 63577
			private static readonly IntPtr NativeFieldInfoPtr___9__18_1;

			// Token: 0x0400F85A RID: 63578
			private static readonly IntPtr NativeFieldInfoPtr___9__18_2;

			// Token: 0x0400F85B RID: 63579
			private static readonly IntPtr NativeFieldInfoPtr___9__18_3;

			// Token: 0x0400F85C RID: 63580
			private static readonly IntPtr NativeFieldInfoPtr___9__19_0;

			// Token: 0x0400F85D RID: 63581
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F85E RID: 63582
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__17_0_Internal_Upgrade_Int32_0;

			// Token: 0x0400F85F RID: 63583
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__17_1_Internal_String_BinaryReader_0;

			// Token: 0x0400F860 RID: 63584
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__17_3_Internal_Int32_Int32_0;

			// Token: 0x0400F861 RID: 63585
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__18_0_Internal_Int32_Upgrade_0;

			// Token: 0x0400F862 RID: 63586
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__18_1_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400F863 RID: 63587
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__18_2_Internal_Void_BinaryWriter_List_1_AmmoDataV01_0;

			// Token: 0x0400F864 RID: 63588
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__18_3_Internal_Int32_Int32_0;

			// Token: 0x0400F865 RID: 63589
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__19_0_Internal_Void_List_1_AmmoDataV01_List_1_AmmoDataV01_0;
		}

		// Token: 0x0200169F RID: 5791
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.LandPlotV01+<>c__DisplayClass17_0")]
		public sealed class __c__DisplayClass17_0 : Object
		{
			// Token: 0x06017FE3 RID: 98275 RVA: 0x005A5D7C File Offset: 0x005A3F7C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass17_0()
			{
				Il2CppClassPointerStore<LandPlotV01.__c__DisplayClass17_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LandPlotV01>.NativeClassPtr, "<>c__DisplayClass17_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlotV01.__c__DisplayClass17_0>.NativeClassPtr);
				LandPlotV01.__c__DisplayClass17_0.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV01.__c__DisplayClass17_0>.NativeClassPtr, "reader");
				LandPlotV01.__c__DisplayClass17_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c__DisplayClass17_0>.NativeClassPtr, 100689915);
				LandPlotV01.__c__DisplayClass17_0.NativeMethodInfoPtr__LoadData_b__2_Internal_List_1_AmmoDataV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV01.__c__DisplayClass17_0>.NativeClassPtr, 100689916);
			}

			// Token: 0x06017FE4 RID: 98276 RVA: 0x005A5DE4 File Offset: 0x005A3FE4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass17_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlotV01.__c__DisplayClass17_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c__DisplayClass17_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FE5 RID: 98277 RVA: 0x005A5E20 File Offset: 0x005A4020
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268838, XrefRangeEnd = 268841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe List<AmmoDataV01> _LoadData_b__2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV01.__c__DisplayClass17_0.NativeMethodInfoPtr__LoadData_b__2_Internal_List_1_AmmoDataV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr3) : null;
			}

			// Token: 0x06017FE6 RID: 98278 RVA: 0x000CAEF2 File Offset: 0x000C90F2
			public __c__DisplayClass17_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B06 RID: 31494
			// (get) Token: 0x06017FE7 RID: 98279 RVA: 0x005A5E70 File Offset: 0x005A4070
			// (set) Token: 0x06017FE8 RID: 98280 RVA: 0x000CAEFB File Offset: 0x000C90FB
			public unsafe BinaryReader reader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.__c__DisplayClass17_0.NativeFieldInfoPtr_reader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV01.__c__DisplayClass17_0.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F866 RID: 63590
			private static readonly IntPtr NativeFieldInfoPtr_reader;

			// Token: 0x0400F867 RID: 63591
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F868 RID: 63592
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__2_Internal_List_1_AmmoDataV01_BinaryReader_0;
		}
	}
}
