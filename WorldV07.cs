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
	// Token: 0x02000B05 RID: 2821
	public class WorldV07 : VersionedPersistedDataSet<WorldV06>
	{
		// Token: 0x0600E886 RID: 59526 RVA: 0x003CC790 File Offset: 0x003CA990
		// Note: this type is marked as 'beforefieldinit'.
		static WorldV07()
		{
			Il2CppClassPointerStore<WorldV07>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WorldV07");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV07>.NativeClassPtr);
			WorldV07.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "WorldTime");
			WorldV07.NativeFieldInfoPtr_WorldTimeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "WorldTimeStart");
			WorldV07.NativeFieldInfoPtr_WorldTimeFastForwarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "WorldTimeFastForwarded");
			WorldV07.NativeFieldInfoPtr_EconSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "EconSeed");
			WorldV07.NativeFieldInfoPtr_DailyOfferCreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "DailyOfferCreateTime");
			WorldV07.NativeFieldInfoPtr_LastOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "LastOfferRancherIds");
			WorldV07.NativeFieldInfoPtr_PendingOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "PendingOfferRancherIds");
			WorldV07.NativeFieldInfoPtr_WeatherUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "WeatherUntil");
			WorldV07.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "Weather");
			WorldV07.NativeFieldInfoPtr_EconSaturations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "EconSaturations");
			WorldV07.NativeFieldInfoPtr_PrevDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "PrevDayPlortValues");
			WorldV07.NativeFieldInfoPtr_CurrDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "CurrDayPlortValues");
			WorldV07.NativeFieldInfoPtr_AnimalSpawnerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "AnimalSpawnerTimes");
			WorldV07.NativeFieldInfoPtr_SpawnerTriggerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "SpawnerTriggerTimes");
			WorldV07.NativeFieldInfoPtr_Gordos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "Gordos");
			WorldV07.NativeFieldInfoPtr_ResourceSpawnerWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "ResourceSpawnerWater");
			WorldV07.NativeFieldInfoPtr_PlacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "PlacedGadgets");
			WorldV07.NativeFieldInfoPtr_TreasurePods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "TreasurePods");
			WorldV07.NativeFieldInfoPtr_Switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "Switches");
			WorldV07.NativeFieldInfoPtr_PuzzleSlotsFilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "PuzzleSlotsFilled");
			WorldV07.NativeFieldInfoPtr_PlortDepositorAmounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "PlortDepositorAmounts");
			WorldV07.NativeFieldInfoPtr_OccupiedPhaseSites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "OccupiedPhaseSites");
			WorldV07.NativeFieldInfoPtr_InitialDynamicObjectSpawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "InitialDynamicObjectSpawned");
			WorldV07.NativeFieldInfoPtr_ActiveGingerPatches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "ActiveGingerPatches");
			WorldV07.NativeFieldInfoPtr_ResearchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "ResearchDrones");
			WorldV07.NativeFieldInfoPtr_ResourceNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "ResourceNodes");
			WorldV07.NativeFieldInfoPtr_StabilizingFieldSpawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "StabilizingFieldSpawners");
			WorldV07.NativeFieldInfoPtr_PrismaDisruptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "PrismaDisruptions");
			WorldV07.NativeFieldInfoPtr_PrismaBarriers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "PrismaBarriers");
			WorldV07.NativeFieldInfoPtr_SanctuaryRooms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "SanctuaryRooms");
			WorldV07.NativeFieldInfoPtr_SprinkleCanisters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "SprinkleCanisters");
			WorldV07.NativeFieldInfoPtr_DecoSpawner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "DecoSpawner");
			WorldV07.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, 100691670);
			WorldV07.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, 100691671);
			WorldV07.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, 100691672);
			WorldV07.NativeMethodInfoPtr__ctor_Public_Void_WorldV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, 100691673);
			WorldV07.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, 100691674);
			WorldV07.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, 100691675);
			WorldV07.NativeMethodInfoPtr_Load_Public_Static_WorldV07_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, 100691676);
			WorldV07.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV07_WorldV07_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, 100691677);
			WorldV07.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, 100691678);
		}

		// Token: 0x17004AB8 RID: 19128
		// (get) Token: 0x0600E887 RID: 59527 RVA: 0x003CCAF4 File Offset: 0x003CACF4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 298310, XrefRangeEnd = 298312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV07.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004AB9 RID: 19129
		// (get) Token: 0x0600E888 RID: 59528 RVA: 0x003CCB38 File Offset: 0x003CAD38
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV07.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E889 RID: 59529 RVA: 0x003CCB80 File Offset: 0x003CAD80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 298312, XrefRangeEnd = 298332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV07() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV07>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E88A RID: 59530 RVA: 0x003CCBBC File Offset: 0x003CADBC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 298352, RefRangeEnd = 298353, XrefRangeStart = 298332, XrefRangeEnd = 298352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV07(WorldV06 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV07>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.NativeMethodInfoPtr__ctor_Public_Void_WorldV06_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E88B RID: 59531 RVA: 0x003CCC08 File Offset: 0x003CAE08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 298353, XrefRangeEnd = 299008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV07.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E88C RID: 59532 RVA: 0x003CCC58 File Offset: 0x003CAE58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 299008, XrefRangeEnd = 299625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV07.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E88D RID: 59533 RVA: 0x003CCCA8 File Offset: 0x003CAEA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 299625, XrefRangeEnd = 299649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WorldV07 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.NativeMethodInfoPtr_Load_Public_Static_WorldV07_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldV07>(intPtr3) : null;
		}

		// Token: 0x0600E88E RID: 59534 RVA: 0x003CCCEC File Offset: 0x003CAEEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 299649, XrefRangeEnd = 300013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WorldV07 expected, WorldV07 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV07_WorldV07_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E88F RID: 59535 RVA: 0x003CCD34 File Offset: 0x003CAF34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 300013, XrefRangeEnd = 300065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(WorldV06 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV07.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV06_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E890 RID: 59536 RVA: 0x0007D2F9 File Offset: 0x0007B4F9
		public WorldV07(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004A98 RID: 19096
		// (get) Token: 0x0600E891 RID: 59537 RVA: 0x003CCD84 File Offset: 0x003CAF84
		// (set) Token: 0x0600E892 RID: 59538 RVA: 0x0007D302 File Offset: 0x0007B502
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17004A99 RID: 19097
		// (get) Token: 0x0600E893 RID: 59539 RVA: 0x003CCDAC File Offset: 0x003CAFAC
		// (set) Token: 0x0600E894 RID: 59540 RVA: 0x0007D31D File Offset: 0x0007B51D
		public unsafe double WorldTimeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_WorldTimeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_WorldTimeStart)) = value;
			}
		}

		// Token: 0x17004A9A RID: 19098
		// (get) Token: 0x0600E895 RID: 59541 RVA: 0x003CCDD4 File Offset: 0x003CAFD4
		// (set) Token: 0x0600E896 RID: 59542 RVA: 0x0007D338 File Offset: 0x0007B538
		public unsafe double WorldTimeFastForwarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_WorldTimeFastForwarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_WorldTimeFastForwarded)) = value;
			}
		}

		// Token: 0x17004A9B RID: 19099
		// (get) Token: 0x0600E897 RID: 59543 RVA: 0x003CCDFC File Offset: 0x003CAFFC
		// (set) Token: 0x0600E898 RID: 59544 RVA: 0x0007D353 File Offset: 0x0007B553
		public unsafe float EconSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_EconSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_EconSeed)) = value;
			}
		}

		// Token: 0x17004A9C RID: 19100
		// (get) Token: 0x0600E899 RID: 59545 RVA: 0x003CCE24 File Offset: 0x003CB024
		// (set) Token: 0x0600E89A RID: 59546 RVA: 0x0007D36E File Offset: 0x0007B56E
		public unsafe double DailyOfferCreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_DailyOfferCreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_DailyOfferCreateTime)) = value;
			}
		}

		// Token: 0x17004A9D RID: 19101
		// (get) Token: 0x0600E89B RID: 59547 RVA: 0x003CCE4C File Offset: 0x003CB04C
		// (set) Token: 0x0600E89C RID: 59548 RVA: 0x0007D389 File Offset: 0x0007B589
		public unsafe List<string> LastOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_LastOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_LastOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A9E RID: 19102
		// (get) Token: 0x0600E89D RID: 59549 RVA: 0x003CCE7C File Offset: 0x003CB07C
		// (set) Token: 0x0600E89E RID: 59550 RVA: 0x0007D3A8 File Offset: 0x0007B5A8
		public unsafe List<string> PendingOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PendingOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PendingOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A9F RID: 19103
		// (get) Token: 0x0600E89F RID: 59551 RVA: 0x003CCEAC File Offset: 0x003CB0AC
		// (set) Token: 0x0600E8A0 RID: 59552 RVA: 0x0007D3C7 File Offset: 0x0007B5C7
		public unsafe double WeatherUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_WeatherUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_WeatherUntil)) = value;
			}
		}

		// Token: 0x17004AA0 RID: 19104
		// (get) Token: 0x0600E8A1 RID: 59553 RVA: 0x003CCED4 File Offset: 0x003CB0D4
		// (set) Token: 0x0600E8A2 RID: 59554 RVA: 0x0007D3E2 File Offset: 0x0007B5E2
		public unsafe AmbianceDirector.Weather Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_Weather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_Weather)) = value;
			}
		}

		// Token: 0x17004AA1 RID: 19105
		// (get) Token: 0x0600E8A3 RID: 59555 RVA: 0x003CCEFC File Offset: 0x003CB0FC
		// (set) Token: 0x0600E8A4 RID: 59556 RVA: 0x0007D3FD File Offset: 0x0007B5FD
		public unsafe Dictionary<int, float> EconSaturations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_EconSaturations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_EconSaturations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AA2 RID: 19106
		// (get) Token: 0x0600E8A5 RID: 59557 RVA: 0x003CCF2C File Offset: 0x003CB12C
		// (set) Token: 0x0600E8A6 RID: 59558 RVA: 0x0007D41C File Offset: 0x0007B61C
		public unsafe Dictionary<int, float> PrevDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PrevDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PrevDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AA3 RID: 19107
		// (get) Token: 0x0600E8A7 RID: 59559 RVA: 0x003CCF5C File Offset: 0x003CB15C
		// (set) Token: 0x0600E8A8 RID: 59560 RVA: 0x0007D43B File Offset: 0x0007B63B
		public unsafe Dictionary<int, float> CurrDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_CurrDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_CurrDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AA4 RID: 19108
		// (get) Token: 0x0600E8A9 RID: 59561 RVA: 0x003CCF8C File Offset: 0x003CB18C
		// (set) Token: 0x0600E8AA RID: 59562 RVA: 0x0007D45A File Offset: 0x0007B65A
		public unsafe Dictionary<Vector3V01, double> AnimalSpawnerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_AnimalSpawnerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_AnimalSpawnerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AA5 RID: 19109
		// (get) Token: 0x0600E8AB RID: 59563 RVA: 0x003CCFBC File Offset: 0x003CB1BC
		// (set) Token: 0x0600E8AC RID: 59564 RVA: 0x0007D479 File Offset: 0x0007B679
		public unsafe Dictionary<Vector3V01, double> SpawnerTriggerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_SpawnerTriggerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_SpawnerTriggerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AA6 RID: 19110
		// (get) Token: 0x0600E8AD RID: 59565 RVA: 0x003CCFEC File Offset: 0x003CB1EC
		// (set) Token: 0x0600E8AE RID: 59566 RVA: 0x0007D498 File Offset: 0x0007B698
		public unsafe Dictionary<string, GordoV01> Gordos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_Gordos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_Gordos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AA7 RID: 19111
		// (get) Token: 0x0600E8AF RID: 59567 RVA: 0x003CD01C File Offset: 0x003CB21C
		// (set) Token: 0x0600E8B0 RID: 59568 RVA: 0x0007D4B7 File Offset: 0x0007B6B7
		public unsafe Dictionary<Vector3V01, ResourceWaterV01> ResourceSpawnerWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_ResourceSpawnerWater);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, ResourceWaterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_ResourceSpawnerWater), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AA8 RID: 19112
		// (get) Token: 0x0600E8B1 RID: 59569 RVA: 0x003CD04C File Offset: 0x003CB24C
		// (set) Token: 0x0600E8B2 RID: 59570 RVA: 0x0007D4D6 File Offset: 0x0007B6D6
		public unsafe List<PlacedGadgetV07> PlacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PlacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PlacedGadgetV07>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PlacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AA9 RID: 19113
		// (get) Token: 0x0600E8B3 RID: 59571 RVA: 0x003CD07C File Offset: 0x003CB27C
		// (set) Token: 0x0600E8B4 RID: 59572 RVA: 0x0007D4F5 File Offset: 0x0007B6F5
		public unsafe Dictionary<string, TreasurePodV01> TreasurePods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_TreasurePods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_TreasurePods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AAA RID: 19114
		// (get) Token: 0x0600E8B5 RID: 59573 RVA: 0x003CD0AC File Offset: 0x003CB2AC
		// (set) Token: 0x0600E8B6 RID: 59574 RVA: 0x0007D514 File Offset: 0x0007B714
		public unsafe Dictionary<string, SwitchHandler.State> Switches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_Switches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SwitchHandler.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_Switches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AAB RID: 19115
		// (get) Token: 0x0600E8B7 RID: 59575 RVA: 0x003CD0DC File Offset: 0x003CB2DC
		// (set) Token: 0x0600E8B8 RID: 59576 RVA: 0x0007D533 File Offset: 0x0007B733
		public unsafe Dictionary<string, bool> PuzzleSlotsFilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PuzzleSlotsFilled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PuzzleSlotsFilled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AAC RID: 19116
		// (get) Token: 0x0600E8B9 RID: 59577 RVA: 0x003CD10C File Offset: 0x003CB30C
		// (set) Token: 0x0600E8BA RID: 59578 RVA: 0x0007D552 File Offset: 0x0007B752
		public unsafe Dictionary<string, int> PlortDepositorAmounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PlortDepositorAmounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PlortDepositorAmounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AAD RID: 19117
		// (get) Token: 0x0600E8BB RID: 59579 RVA: 0x003CD13C File Offset: 0x003CB33C
		// (set) Token: 0x0600E8BC RID: 59580 RVA: 0x0007D571 File Offset: 0x0007B771
		public unsafe Dictionary<string, bool> OccupiedPhaseSites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_OccupiedPhaseSites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_OccupiedPhaseSites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AAE RID: 19118
		// (get) Token: 0x0600E8BD RID: 59581 RVA: 0x003CD16C File Offset: 0x003CB36C
		// (set) Token: 0x0600E8BE RID: 59582 RVA: 0x0007D590 File Offset: 0x0007B790
		public unsafe Dictionary<string, bool> InitialDynamicObjectSpawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_InitialDynamicObjectSpawned);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_InitialDynamicObjectSpawned), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AAF RID: 19119
		// (get) Token: 0x0600E8BF RID: 59583 RVA: 0x003CD19C File Offset: 0x003CB39C
		// (set) Token: 0x0600E8C0 RID: 59584 RVA: 0x0007D5AF File Offset: 0x0007B7AF
		public unsafe List<string> ActiveGingerPatches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_ActiveGingerPatches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_ActiveGingerPatches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AB0 RID: 19120
		// (get) Token: 0x0600E8C1 RID: 59585 RVA: 0x003CD1CC File Offset: 0x003CB3CC
		// (set) Token: 0x0600E8C2 RID: 59586 RVA: 0x0007D5CE File Offset: 0x0007B7CE
		public unsafe Dictionary<string, ResearchDroneV01> ResearchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_ResearchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_ResearchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AB1 RID: 19121
		// (get) Token: 0x0600E8C3 RID: 59587 RVA: 0x003CD1FC File Offset: 0x003CB3FC
		// (set) Token: 0x0600E8C4 RID: 59588 RVA: 0x0007D5ED File Offset: 0x0007B7ED
		public unsafe Dictionary<string, ResourceNodeV01> ResourceNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_ResourceNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceNodeV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_ResourceNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AB2 RID: 19122
		// (get) Token: 0x0600E8C5 RID: 59589 RVA: 0x003CD22C File Offset: 0x003CB42C
		// (set) Token: 0x0600E8C6 RID: 59590 RVA: 0x0007D60C File Offset: 0x0007B80C
		public unsafe Dictionary<string, StabilizingFieldSpawnerV01> StabilizingFieldSpawners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_StabilizingFieldSpawners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StabilizingFieldSpawnerV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_StabilizingFieldSpawners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AB3 RID: 19123
		// (get) Token: 0x0600E8C7 RID: 59591 RVA: 0x003CD25C File Offset: 0x003CB45C
		// (set) Token: 0x0600E8C8 RID: 59592 RVA: 0x0007D62B File Offset: 0x0007B82B
		public unsafe PrismaDisruptionsV01 PrismaDisruptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PrismaDisruptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PrismaDisruptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AB4 RID: 19124
		// (get) Token: 0x0600E8C9 RID: 59593 RVA: 0x003CD28C File Offset: 0x003CB48C
		// (set) Token: 0x0600E8CA RID: 59594 RVA: 0x0007D64A File Offset: 0x0007B84A
		public unsafe Dictionary<string, PrismaBarrierV01> PrismaBarriers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PrismaBarriers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PrismaBarrierV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_PrismaBarriers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AB5 RID: 19125
		// (get) Token: 0x0600E8CB RID: 59595 RVA: 0x003CD2BC File Offset: 0x003CB4BC
		// (set) Token: 0x0600E8CC RID: 59596 RVA: 0x0007D669 File Offset: 0x0007B869
		public unsafe Dictionary<string, SanctuaryRoomV02> SanctuaryRooms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_SanctuaryRooms);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SanctuaryRoomV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_SanctuaryRooms), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AB6 RID: 19126
		// (get) Token: 0x0600E8CD RID: 59597 RVA: 0x003CD2EC File Offset: 0x003CB4EC
		// (set) Token: 0x0600E8CE RID: 59598 RVA: 0x0007D688 File Offset: 0x0007B888
		public unsafe Dictionary<string, SprinkleCanisterV01> SprinkleCanisters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_SprinkleCanisters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SprinkleCanisterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_SprinkleCanisters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AB7 RID: 19127
		// (get) Token: 0x0600E8CF RID: 59599 RVA: 0x003CD31C File Offset: 0x003CB51C
		// (set) Token: 0x0600E8D0 RID: 59600 RVA: 0x0007D6A7 File Offset: 0x0007B8A7
		public unsafe DecoSpawnerV01 DecoSpawner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_DecoSpawner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoSpawnerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV07.NativeFieldInfoPtr_DecoSpawner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040096F8 RID: 38648
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x040096F9 RID: 38649
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeStart;

		// Token: 0x040096FA RID: 38650
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeFastForwarded;

		// Token: 0x040096FB RID: 38651
		private static readonly IntPtr NativeFieldInfoPtr_EconSeed;

		// Token: 0x040096FC RID: 38652
		private static readonly IntPtr NativeFieldInfoPtr_DailyOfferCreateTime;

		// Token: 0x040096FD RID: 38653
		private static readonly IntPtr NativeFieldInfoPtr_LastOfferRancherIds;

		// Token: 0x040096FE RID: 38654
		private static readonly IntPtr NativeFieldInfoPtr_PendingOfferRancherIds;

		// Token: 0x040096FF RID: 38655
		private static readonly IntPtr NativeFieldInfoPtr_WeatherUntil;

		// Token: 0x04009700 RID: 38656
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x04009701 RID: 38657
		private static readonly IntPtr NativeFieldInfoPtr_EconSaturations;

		// Token: 0x04009702 RID: 38658
		private static readonly IntPtr NativeFieldInfoPtr_PrevDayPlortValues;

		// Token: 0x04009703 RID: 38659
		private static readonly IntPtr NativeFieldInfoPtr_CurrDayPlortValues;

		// Token: 0x04009704 RID: 38660
		private static readonly IntPtr NativeFieldInfoPtr_AnimalSpawnerTimes;

		// Token: 0x04009705 RID: 38661
		private static readonly IntPtr NativeFieldInfoPtr_SpawnerTriggerTimes;

		// Token: 0x04009706 RID: 38662
		private static readonly IntPtr NativeFieldInfoPtr_Gordos;

		// Token: 0x04009707 RID: 38663
		private static readonly IntPtr NativeFieldInfoPtr_ResourceSpawnerWater;

		// Token: 0x04009708 RID: 38664
		private static readonly IntPtr NativeFieldInfoPtr_PlacedGadgets;

		// Token: 0x04009709 RID: 38665
		private static readonly IntPtr NativeFieldInfoPtr_TreasurePods;

		// Token: 0x0400970A RID: 38666
		private static readonly IntPtr NativeFieldInfoPtr_Switches;

		// Token: 0x0400970B RID: 38667
		private static readonly IntPtr NativeFieldInfoPtr_PuzzleSlotsFilled;

		// Token: 0x0400970C RID: 38668
		private static readonly IntPtr NativeFieldInfoPtr_PlortDepositorAmounts;

		// Token: 0x0400970D RID: 38669
		private static readonly IntPtr NativeFieldInfoPtr_OccupiedPhaseSites;

		// Token: 0x0400970E RID: 38670
		private static readonly IntPtr NativeFieldInfoPtr_InitialDynamicObjectSpawned;

		// Token: 0x0400970F RID: 38671
		private static readonly IntPtr NativeFieldInfoPtr_ActiveGingerPatches;

		// Token: 0x04009710 RID: 38672
		private static readonly IntPtr NativeFieldInfoPtr_ResearchDrones;

		// Token: 0x04009711 RID: 38673
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodes;

		// Token: 0x04009712 RID: 38674
		private static readonly IntPtr NativeFieldInfoPtr_StabilizingFieldSpawners;

		// Token: 0x04009713 RID: 38675
		private static readonly IntPtr NativeFieldInfoPtr_PrismaDisruptions;

		// Token: 0x04009714 RID: 38676
		private static readonly IntPtr NativeFieldInfoPtr_PrismaBarriers;

		// Token: 0x04009715 RID: 38677
		private static readonly IntPtr NativeFieldInfoPtr_SanctuaryRooms;

		// Token: 0x04009716 RID: 38678
		private static readonly IntPtr NativeFieldInfoPtr_SprinkleCanisters;

		// Token: 0x04009717 RID: 38679
		private static readonly IntPtr NativeFieldInfoPtr_DecoSpawner;

		// Token: 0x04009718 RID: 38680
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009719 RID: 38681
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400971A RID: 38682
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400971B RID: 38683
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WorldV06_0;

		// Token: 0x0400971C RID: 38684
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400971D RID: 38685
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400971E RID: 38686
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WorldV07_BinaryReader_0;

		// Token: 0x0400971F RID: 38687
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV07_WorldV07_0;

		// Token: 0x04009720 RID: 38688
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV06_0;

		// Token: 0x0200170A RID: 5898
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.WorldV07+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018B63 RID: 101219 RVA: 0x005CB17C File Offset: 0x005C937C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldV07>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr);
				WorldV07.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9");
				WorldV07.__c.NativeFieldInfoPtr___9__38_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_0");
				WorldV07.__c.NativeFieldInfoPtr___9__38_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_1");
				WorldV07.__c.NativeFieldInfoPtr___9__38_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_2");
				WorldV07.__c.NativeFieldInfoPtr___9__38_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_3");
				WorldV07.__c.NativeFieldInfoPtr___9__38_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_4");
				WorldV07.__c.NativeFieldInfoPtr___9__38_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_5");
				WorldV07.__c.NativeFieldInfoPtr___9__38_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_6");
				WorldV07.__c.NativeFieldInfoPtr___9__38_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_7");
				WorldV07.__c.NativeFieldInfoPtr___9__38_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_8");
				WorldV07.__c.NativeFieldInfoPtr___9__38_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_9");
				WorldV07.__c.NativeFieldInfoPtr___9__38_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_10");
				WorldV07.__c.NativeFieldInfoPtr___9__38_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_11");
				WorldV07.__c.NativeFieldInfoPtr___9__38_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_12");
				WorldV07.__c.NativeFieldInfoPtr___9__38_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_13");
				WorldV07.__c.NativeFieldInfoPtr___9__38_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_14");
				WorldV07.__c.NativeFieldInfoPtr___9__38_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_15");
				WorldV07.__c.NativeFieldInfoPtr___9__38_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_16");
				WorldV07.__c.NativeFieldInfoPtr___9__38_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_17");
				WorldV07.__c.NativeFieldInfoPtr___9__38_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_18");
				WorldV07.__c.NativeFieldInfoPtr___9__38_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_19");
				WorldV07.__c.NativeFieldInfoPtr___9__38_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_20");
				WorldV07.__c.NativeFieldInfoPtr___9__38_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_21");
				WorldV07.__c.NativeFieldInfoPtr___9__38_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_22");
				WorldV07.__c.NativeFieldInfoPtr___9__38_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_23");
				WorldV07.__c.NativeFieldInfoPtr___9__38_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_24");
				WorldV07.__c.NativeFieldInfoPtr___9__38_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_25");
				WorldV07.__c.NativeFieldInfoPtr___9__38_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_26");
				WorldV07.__c.NativeFieldInfoPtr___9__38_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_27");
				WorldV07.__c.NativeFieldInfoPtr___9__38_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_28");
				WorldV07.__c.NativeFieldInfoPtr___9__38_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_29");
				WorldV07.__c.NativeFieldInfoPtr___9__38_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_30");
				WorldV07.__c.NativeFieldInfoPtr___9__38_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_31");
				WorldV07.__c.NativeFieldInfoPtr___9__38_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_32");
				WorldV07.__c.NativeFieldInfoPtr___9__38_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_33");
				WorldV07.__c.NativeFieldInfoPtr___9__38_34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_34");
				WorldV07.__c.NativeFieldInfoPtr___9__38_35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_35");
				WorldV07.__c.NativeFieldInfoPtr___9__38_36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_36");
				WorldV07.__c.NativeFieldInfoPtr___9__38_37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_37");
				WorldV07.__c.NativeFieldInfoPtr___9__38_38 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_38");
				WorldV07.__c.NativeFieldInfoPtr___9__38_39 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_39");
				WorldV07.__c.NativeFieldInfoPtr___9__38_40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_40");
				WorldV07.__c.NativeFieldInfoPtr___9__38_41 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__38_41");
				WorldV07.__c.NativeFieldInfoPtr___9__39_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_0");
				WorldV07.__c.NativeFieldInfoPtr___9__39_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_1");
				WorldV07.__c.NativeFieldInfoPtr___9__39_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_2");
				WorldV07.__c.NativeFieldInfoPtr___9__39_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_3");
				WorldV07.__c.NativeFieldInfoPtr___9__39_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_4");
				WorldV07.__c.NativeFieldInfoPtr___9__39_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_5");
				WorldV07.__c.NativeFieldInfoPtr___9__39_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_6");
				WorldV07.__c.NativeFieldInfoPtr___9__39_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_7");
				WorldV07.__c.NativeFieldInfoPtr___9__39_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_8");
				WorldV07.__c.NativeFieldInfoPtr___9__39_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_9");
				WorldV07.__c.NativeFieldInfoPtr___9__39_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_10");
				WorldV07.__c.NativeFieldInfoPtr___9__39_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_11");
				WorldV07.__c.NativeFieldInfoPtr___9__39_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_12");
				WorldV07.__c.NativeFieldInfoPtr___9__39_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_13");
				WorldV07.__c.NativeFieldInfoPtr___9__39_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_14");
				WorldV07.__c.NativeFieldInfoPtr___9__39_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_15");
				WorldV07.__c.NativeFieldInfoPtr___9__39_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_16");
				WorldV07.__c.NativeFieldInfoPtr___9__39_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_17");
				WorldV07.__c.NativeFieldInfoPtr___9__39_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_18");
				WorldV07.__c.NativeFieldInfoPtr___9__39_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_19");
				WorldV07.__c.NativeFieldInfoPtr___9__39_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_20");
				WorldV07.__c.NativeFieldInfoPtr___9__39_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_21");
				WorldV07.__c.NativeFieldInfoPtr___9__39_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_22");
				WorldV07.__c.NativeFieldInfoPtr___9__39_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_23");
				WorldV07.__c.NativeFieldInfoPtr___9__39_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_24");
				WorldV07.__c.NativeFieldInfoPtr___9__39_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_25");
				WorldV07.__c.NativeFieldInfoPtr___9__39_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_26");
				WorldV07.__c.NativeFieldInfoPtr___9__39_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_27");
				WorldV07.__c.NativeFieldInfoPtr___9__39_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_28");
				WorldV07.__c.NativeFieldInfoPtr___9__39_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_29");
				WorldV07.__c.NativeFieldInfoPtr___9__39_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_30");
				WorldV07.__c.NativeFieldInfoPtr___9__39_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_31");
				WorldV07.__c.NativeFieldInfoPtr___9__39_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_32");
				WorldV07.__c.NativeFieldInfoPtr___9__39_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_33");
				WorldV07.__c.NativeFieldInfoPtr___9__39_34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_34");
				WorldV07.__c.NativeFieldInfoPtr___9__39_35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_35");
				WorldV07.__c.NativeFieldInfoPtr___9__39_36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_36");
				WorldV07.__c.NativeFieldInfoPtr___9__39_37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_37");
				WorldV07.__c.NativeFieldInfoPtr___9__39_38 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_38");
				WorldV07.__c.NativeFieldInfoPtr___9__39_39 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_39");
				WorldV07.__c.NativeFieldInfoPtr___9__39_40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__39_40");
				WorldV07.__c.NativeFieldInfoPtr___9__41_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_0");
				WorldV07.__c.NativeFieldInfoPtr___9__41_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_1");
				WorldV07.__c.NativeFieldInfoPtr___9__41_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_2");
				WorldV07.__c.NativeFieldInfoPtr___9__41_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_3");
				WorldV07.__c.NativeFieldInfoPtr___9__41_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_4");
				WorldV07.__c.NativeFieldInfoPtr___9__41_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_5");
				WorldV07.__c.NativeFieldInfoPtr___9__41_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_6");
				WorldV07.__c.NativeFieldInfoPtr___9__41_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_7");
				WorldV07.__c.NativeFieldInfoPtr___9__41_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_8");
				WorldV07.__c.NativeFieldInfoPtr___9__41_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_9");
				WorldV07.__c.NativeFieldInfoPtr___9__41_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_10");
				WorldV07.__c.NativeFieldInfoPtr___9__41_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_11");
				WorldV07.__c.NativeFieldInfoPtr___9__41_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_12");
				WorldV07.__c.NativeFieldInfoPtr___9__41_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, "<>9__41_13");
				WorldV07.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691680);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691681);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691682);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691683);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_3_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691684);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691685);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_5_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691686);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_6_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691687);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_7_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691688);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_8_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691689);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_9_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691690);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_10_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691691);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_11_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691692);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_12_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691693);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_13_Internal_GordoV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691694);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_14_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691695);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_15_Internal_ResourceWaterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691696);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_16_Internal_PlacedGadgetV07_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691697);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_17_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691698);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_18_Internal_TreasurePodV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691699);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_19_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691700);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_20_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691701);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_21_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691702);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_22_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691703);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_23_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691704);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_24_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691705);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_25_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691706);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_26_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691707);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_27_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691708);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_28_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691709);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_29_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691710);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_30_Internal_ResearchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691711);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_31_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691712);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_32_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691713);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_33_Internal_ResourceNodeV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691714);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_34_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691715);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691716);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_36_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691717);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_37_Internal_PrismaBarrierV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691718);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_38_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691719);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_39_Internal_SanctuaryRoomV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691720);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_40_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691721);
				WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_41_Internal_SprinkleCanisterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691722);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691723);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691724);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691725);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_3_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691726);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691727);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_5_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691728);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_6_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691729);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_7_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691730);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_8_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691731);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_9_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691732);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_10_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691733);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_11_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691734);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_12_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691735);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_13_Internal_Void_BinaryWriter_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691736);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_14_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691737);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_15_Internal_Void_BinaryWriter_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691738);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_16_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691739);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_17_Internal_Void_BinaryWriter_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691740);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_18_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691741);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_19_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691742);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_20_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691743);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_21_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691744);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_22_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691745);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_23_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691746);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_24_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691747);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_25_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691748);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_26_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691749);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_27_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691750);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_28_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691751);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_29_Internal_Void_BinaryWriter_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691752);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_30_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691753);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_31_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691754);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_32_Internal_Void_BinaryWriter_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691755);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_33_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691756);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691757);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_35_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691758);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691759);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_37_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691760);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_38_Internal_Void_BinaryWriter_SanctuaryRoomV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691761);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_39_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691762);
				WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691763);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_0_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691764);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_1_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691765);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_2_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691766);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691767);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_4_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691768);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_5_Internal_Void_GordoV01_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691769);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691770);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_7_Internal_Void_TreasurePodV01_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691771);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_8_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691772);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_9_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691773);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_10_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691774);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_11_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691775);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_12_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691776);
				WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr, 100691777);
			}

			// Token: 0x06018B64 RID: 101220 RVA: 0x005CC0F8 File Offset: 0x005CA2F8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV07.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B65 RID: 101221 RVA: 0x005CC134 File Offset: 0x005CA334
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B66 RID: 101222 RVA: 0x005CC17C File Offset: 0x005CA37C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B67 RID: 101223 RVA: 0x005CC1C4 File Offset: 0x005CA3C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__38_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B68 RID: 101224 RVA: 0x005CC214 File Offset: 0x005CA414
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__38_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_3_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B69 RID: 101225 RVA: 0x005CC264 File Offset: 0x005CA464
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__38_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B6A RID: 101226 RVA: 0x005CC2B4 File Offset: 0x005CA4B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__38_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_5_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B6B RID: 101227 RVA: 0x005CC304 File Offset: 0x005CA504
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__38_6(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_6_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B6C RID: 101228 RVA: 0x005CC354 File Offset: 0x005CA554
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__38_7(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_7_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B6D RID: 101229 RVA: 0x005CC3A4 File Offset: 0x005CA5A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__38_8(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_8_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018B6E RID: 101230 RVA: 0x005CC3F4 File Offset: 0x005CA5F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__38_9(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_9_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B6F RID: 101231 RVA: 0x005CC444 File Offset: 0x005CA644
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__38_10(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_10_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018B70 RID: 101232 RVA: 0x005CC494 File Offset: 0x005CA694
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__38_11(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_11_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B71 RID: 101233 RVA: 0x005CC4E4 File Offset: 0x005CA6E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_12(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_12_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B72 RID: 101234 RVA: 0x005CC52C File Offset: 0x005CA72C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GordoV01 _LoadData_b__38_13(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_13_Internal_GordoV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoV01>(intPtr3) : null;
			}

			// Token: 0x06018B73 RID: 101235 RVA: 0x005CC57C File Offset: 0x005CA77C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__38_14(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_14_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018B74 RID: 101236 RVA: 0x005CC5CC File Offset: 0x005CA7CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceWaterV01 _LoadData_b__38_15(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_15_Internal_ResourceWaterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceWaterV01>(intPtr3) : null;
			}

			// Token: 0x06018B75 RID: 101237 RVA: 0x005CC61C File Offset: 0x005CA81C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV07 _LoadData_b__38_16(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_16_Internal_PlacedGadgetV07_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV07>(intPtr3) : null;
			}

			// Token: 0x06018B76 RID: 101238 RVA: 0x005CC66C File Offset: 0x005CA86C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_17(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_17_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B77 RID: 101239 RVA: 0x005CC6B4 File Offset: 0x005CA8B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreasurePodV01 _LoadData_b__38_18(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_18_Internal_TreasurePodV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodV01>(intPtr3) : null;
			}

			// Token: 0x06018B78 RID: 101240 RVA: 0x005CC704 File Offset: 0x005CA904
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_19(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_19_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B79 RID: 101241 RVA: 0x005CC74C File Offset: 0x005CA94C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SwitchHandler.State _LoadData_b__38_20(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_20_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B7A RID: 101242 RVA: 0x005CC79C File Offset: 0x005CA99C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_21(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_21_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B7B RID: 101243 RVA: 0x005CC7E4 File Offset: 0x005CA9E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__38_22(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_22_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B7C RID: 101244 RVA: 0x005CC834 File Offset: 0x005CAA34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_23(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_23_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B7D RID: 101245 RVA: 0x005CC87C File Offset: 0x005CAA7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__38_24(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_24_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B7E RID: 101246 RVA: 0x005CC8CC File Offset: 0x005CAACC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_25(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_25_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B7F RID: 101247 RVA: 0x005CC914 File Offset: 0x005CAB14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__38_26(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_26_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B80 RID: 101248 RVA: 0x005CC964 File Offset: 0x005CAB64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_27(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_27_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B81 RID: 101249 RVA: 0x005CC9AC File Offset: 0x005CABAC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__38_28(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_28_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018B82 RID: 101250 RVA: 0x005CC9FC File Offset: 0x005CABFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_29(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_29_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B83 RID: 101251 RVA: 0x005CCA44 File Offset: 0x005CAC44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResearchDroneV01 _LoadData_b__38_30(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_30_Internal_ResearchDroneV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneV01>(intPtr3) : null;
			}

			// Token: 0x06018B84 RID: 101252 RVA: 0x005CCA94 File Offset: 0x005CAC94
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_31(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_31_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B85 RID: 101253 RVA: 0x005CCADC File Offset: 0x005CACDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_32(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_32_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B86 RID: 101254 RVA: 0x005CCB24 File Offset: 0x005CAD24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceNodeV01 _LoadData_b__38_33(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_33_Internal_ResourceNodeV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr3) : null;
			}

			// Token: 0x06018B87 RID: 101255 RVA: 0x005CCB74 File Offset: 0x005CAD74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_34(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_34_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B88 RID: 101256 RVA: 0x005CCBBC File Offset: 0x005CADBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StabilizingFieldSpawnerV01 _LoadData_b__38_35(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StabilizingFieldSpawnerV01>(intPtr3) : null;
			}

			// Token: 0x06018B89 RID: 101257 RVA: 0x005CCC0C File Offset: 0x005CAE0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_36(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_36_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B8A RID: 101258 RVA: 0x005CCC54 File Offset: 0x005CAE54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PrismaBarrierV01 _LoadData_b__38_37(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_37_Internal_PrismaBarrierV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaBarrierV01>(intPtr3) : null;
			}

			// Token: 0x06018B8B RID: 101259 RVA: 0x005CCCA4 File Offset: 0x005CAEA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_38(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_38_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B8C RID: 101260 RVA: 0x005CCCEC File Offset: 0x005CAEEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 298309, XrefRangeEnd = 298310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SanctuaryRoomV02 _LoadData_b__38_39(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_39_Internal_SanctuaryRoomV02_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomV02>(intPtr3) : null;
			}

			// Token: 0x06018B8D RID: 101261 RVA: 0x005CCD3C File Offset: 0x005CAF3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__38_40(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_40_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B8E RID: 101262 RVA: 0x005CCD84 File Offset: 0x005CAF84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SprinkleCanisterV01 _LoadData_b__38_41(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__LoadData_b__38_41_Internal_SprinkleCanisterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SprinkleCanisterV01>(intPtr3) : null;
			}

			// Token: 0x06018B8F RID: 101263 RVA: 0x005CCDD4 File Offset: 0x005CAFD4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__39_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B90 RID: 101264 RVA: 0x005CCE1C File Offset: 0x005CB01C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__39_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018B91 RID: 101265 RVA: 0x005CCE64 File Offset: 0x005CB064
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B92 RID: 101266 RVA: 0x005CCEB4 File Offset: 0x005CB0B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_3(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_3_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B93 RID: 101267 RVA: 0x005CCF04 File Offset: 0x005CB104
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_4(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B94 RID: 101268 RVA: 0x005CCF54 File Offset: 0x005CB154
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_5(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_5_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B95 RID: 101269 RVA: 0x005CCFA4 File Offset: 0x005CB1A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_6(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_6_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B96 RID: 101270 RVA: 0x005CCFF4 File Offset: 0x005CB1F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_7(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_7_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B97 RID: 101271 RVA: 0x005CD044 File Offset: 0x005CB244
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_8(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_8_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B98 RID: 101272 RVA: 0x005CD098 File Offset: 0x005CB298
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_9(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_9_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B99 RID: 101273 RVA: 0x005CD0E8 File Offset: 0x005CB2E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_10(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_10_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B9A RID: 101274 RVA: 0x005CD13C File Offset: 0x005CB33C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_11(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_11_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B9B RID: 101275 RVA: 0x005CD18C File Offset: 0x005CB38C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_12(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_12_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B9C RID: 101276 RVA: 0x005CD1E0 File Offset: 0x005CB3E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_13(BinaryWriter w, GordoV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_13_Internal_Void_BinaryWriter_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B9D RID: 101277 RVA: 0x005CD234 File Offset: 0x005CB434
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_14(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_14_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B9E RID: 101278 RVA: 0x005CD288 File Offset: 0x005CB488
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_15(BinaryWriter w, ResourceWaterV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_15_Internal_Void_BinaryWriter_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018B9F RID: 101279 RVA: 0x005CD2DC File Offset: 0x005CB4DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_16(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_16_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BA0 RID: 101280 RVA: 0x005CD330 File Offset: 0x005CB530
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_17(BinaryWriter w, TreasurePodV01 tp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_17_Internal_Void_BinaryWriter_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BA1 RID: 101281 RVA: 0x005CD384 File Offset: 0x005CB584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_18(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_18_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BA2 RID: 101282 RVA: 0x005CD3D8 File Offset: 0x005CB5D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_19(BinaryWriter w, SwitchHandler.State val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_19_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BA3 RID: 101283 RVA: 0x005CD428 File Offset: 0x005CB628
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_20(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_20_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BA4 RID: 101284 RVA: 0x005CD47C File Offset: 0x005CB67C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_21(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_21_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BA5 RID: 101285 RVA: 0x005CD4CC File Offset: 0x005CB6CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_22(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_22_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BA6 RID: 101286 RVA: 0x005CD520 File Offset: 0x005CB720
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_23(BinaryWriter w, int val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_23_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BA7 RID: 101287 RVA: 0x005CD570 File Offset: 0x005CB770
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_24(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_24_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BA8 RID: 101288 RVA: 0x005CD5C4 File Offset: 0x005CB7C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_25(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_25_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BA9 RID: 101289 RVA: 0x005CD614 File Offset: 0x005CB814
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_26(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_26_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BAA RID: 101290 RVA: 0x005CD668 File Offset: 0x005CB868
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_27(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_27_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BAB RID: 101291 RVA: 0x005CD6B8 File Offset: 0x005CB8B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_28(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_28_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BAC RID: 101292 RVA: 0x005CD70C File Offset: 0x005CB90C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_29(BinaryWriter w, ResearchDroneV01 drone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drone);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_29_Internal_Void_BinaryWriter_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BAD RID: 101293 RVA: 0x005CD760 File Offset: 0x005CB960
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__39_30(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_30_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018BAE RID: 101294 RVA: 0x005CD7A8 File Offset: 0x005CB9A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_31(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_31_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BAF RID: 101295 RVA: 0x005CD7FC File Offset: 0x005CB9FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_32(BinaryWriter w, ResourceNodeV01 node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_32_Internal_Void_BinaryWriter_ResourceNodeV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BB0 RID: 101296 RVA: 0x005CD850 File Offset: 0x005CBA50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_33(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_33_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BB1 RID: 101297 RVA: 0x005CD8A4 File Offset: 0x005CBAA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_34(BinaryWriter w, StabilizingFieldSpawnerV01 spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BB2 RID: 101298 RVA: 0x005CD8F8 File Offset: 0x005CBAF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_35(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_35_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BB3 RID: 101299 RVA: 0x005CD94C File Offset: 0x005CBB4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_36(BinaryWriter w, PrismaBarrierV01 spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BB4 RID: 101300 RVA: 0x005CD9A0 File Offset: 0x005CBBA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_37(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_37_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BB5 RID: 101301 RVA: 0x005CD9F4 File Offset: 0x005CBBF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_38(BinaryWriter w, SanctuaryRoomV02 room)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(room);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_38_Internal_Void_BinaryWriter_SanctuaryRoomV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BB6 RID: 101302 RVA: 0x005CDA48 File Offset: 0x005CBC48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_39(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_39_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BB7 RID: 101303 RVA: 0x005CDA9C File Offset: 0x005CBC9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__39_40(BinaryWriter w, SprinkleCanisterV01 room)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(room);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__WriteData_b__39_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BB8 RID: 101304 RVA: 0x005CDAF0 File Offset: 0x005CBCF0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_0(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_0_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BB9 RID: 101305 RVA: 0x005CDB3C File Offset: 0x005CBD3C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_1(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_1_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BBA RID: 101306 RVA: 0x005CDB88 File Offset: 0x005CBD88
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_2(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_2_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BBB RID: 101307 RVA: 0x005CDBD4 File Offset: 0x005CBDD4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BBC RID: 101308 RVA: 0x005CDC20 File Offset: 0x005CBE20
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_4(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_4_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BBD RID: 101309 RVA: 0x005CDC6C File Offset: 0x005CBE6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_5(GordoV01 e, GordoV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_5_Internal_Void_GordoV01_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BBE RID: 101310 RVA: 0x005CDCC0 File Offset: 0x005CBEC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_6(ResourceWaterV01 e, ResourceWaterV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BBF RID: 101311 RVA: 0x005CDD14 File Offset: 0x005CBF14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_7(TreasurePodV01 e, TreasurePodV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_7_Internal_Void_TreasurePodV01_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BC0 RID: 101312 RVA: 0x005CDD68 File Offset: 0x005CBF68
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_8(SwitchHandler.State e, SwitchHandler.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_8_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BC1 RID: 101313 RVA: 0x005CDDB4 File Offset: 0x005CBFB4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_9(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_9_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BC2 RID: 101314 RVA: 0x005CDE00 File Offset: 0x005CC000
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_10(int e, int a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_10_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BC3 RID: 101315 RVA: 0x005CDE4C File Offset: 0x005CC04C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_11(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_11_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BC4 RID: 101316 RVA: 0x005CDE98 File Offset: 0x005CC098
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_12(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_12_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BC5 RID: 101317 RVA: 0x005CDEE4 File Offset: 0x005CC0E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__41_13(ResearchDroneV01 droneExpected, ResearchDroneV01 droneActual)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneExpected);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneActual);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV07.__c.NativeMethodInfoPtr__AssertAreEqual_b__41_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018BC6 RID: 101318 RVA: 0x000CF43C File Offset: 0x000CD63C
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007E96 RID: 32406
			// (get) Token: 0x06018BC7 RID: 101319 RVA: 0x005CDF38 File Offset: 0x005CC138
			// (set) Token: 0x06018BC8 RID: 101320 RVA: 0x000CF445 File Offset: 0x000CD645
			public unsafe static WorldV07.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV07.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E97 RID: 32407
			// (get) Token: 0x06018BC9 RID: 101321 RVA: 0x005CDF60 File Offset: 0x005CC160
			// (set) Token: 0x06018BCA RID: 101322 RVA: 0x000CF457 File Offset: 0x000CD657
			public unsafe static Func<string, string> __9__38_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E98 RID: 32408
			// (get) Token: 0x06018BCB RID: 101323 RVA: 0x005CDF88 File Offset: 0x005CC188
			// (set) Token: 0x06018BCC RID: 101324 RVA: 0x000CF469 File Offset: 0x000CD669
			public unsafe static Func<string, string> __9__38_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E99 RID: 32409
			// (get) Token: 0x06018BCD RID: 101325 RVA: 0x005CDFB0 File Offset: 0x005CC1B0
			// (set) Token: 0x06018BCE RID: 101326 RVA: 0x000CF47B File Offset: 0x000CD67B
			public unsafe static Func<BinaryReader, int> __9__38_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E9A RID: 32410
			// (get) Token: 0x06018BCF RID: 101327 RVA: 0x005CDFD8 File Offset: 0x005CC1D8
			// (set) Token: 0x06018BD0 RID: 101328 RVA: 0x000CF48D File Offset: 0x000CD68D
			public unsafe static Func<BinaryReader, float> __9__38_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E9B RID: 32411
			// (get) Token: 0x06018BD1 RID: 101329 RVA: 0x005CE000 File Offset: 0x005CC200
			// (set) Token: 0x06018BD2 RID: 101330 RVA: 0x000CF49F File Offset: 0x000CD69F
			public unsafe static Func<BinaryReader, int> __9__38_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E9C RID: 32412
			// (get) Token: 0x06018BD3 RID: 101331 RVA: 0x005CE028 File Offset: 0x005CC228
			// (set) Token: 0x06018BD4 RID: 101332 RVA: 0x000CF4B1 File Offset: 0x000CD6B1
			public unsafe static Func<BinaryReader, float> __9__38_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E9D RID: 32413
			// (get) Token: 0x06018BD5 RID: 101333 RVA: 0x005CE050 File Offset: 0x005CC250
			// (set) Token: 0x06018BD6 RID: 101334 RVA: 0x000CF4C3 File Offset: 0x000CD6C3
			public unsafe static Func<BinaryReader, int> __9__38_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E9E RID: 32414
			// (get) Token: 0x06018BD7 RID: 101335 RVA: 0x005CE078 File Offset: 0x005CC278
			// (set) Token: 0x06018BD8 RID: 101336 RVA: 0x000CF4D5 File Offset: 0x000CD6D5
			public unsafe static Func<BinaryReader, float> __9__38_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E9F RID: 32415
			// (get) Token: 0x06018BD9 RID: 101337 RVA: 0x005CE0A0 File Offset: 0x005CC2A0
			// (set) Token: 0x06018BDA RID: 101338 RVA: 0x000CF4E7 File Offset: 0x000CD6E7
			public unsafe static Func<BinaryReader, Vector3V01> __9__38_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EA0 RID: 32416
			// (get) Token: 0x06018BDB RID: 101339 RVA: 0x005CE0C8 File Offset: 0x005CC2C8
			// (set) Token: 0x06018BDC RID: 101340 RVA: 0x000CF4F9 File Offset: 0x000CD6F9
			public unsafe static Func<BinaryReader, double> __9__38_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EA1 RID: 32417
			// (get) Token: 0x06018BDD RID: 101341 RVA: 0x005CE0F0 File Offset: 0x005CC2F0
			// (set) Token: 0x06018BDE RID: 101342 RVA: 0x000CF50B File Offset: 0x000CD70B
			public unsafe static Func<BinaryReader, Vector3V01> __9__38_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EA2 RID: 32418
			// (get) Token: 0x06018BDF RID: 101343 RVA: 0x005CE118 File Offset: 0x005CC318
			// (set) Token: 0x06018BE0 RID: 101344 RVA: 0x000CF51D File Offset: 0x000CD71D
			public unsafe static Func<BinaryReader, double> __9__38_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EA3 RID: 32419
			// (get) Token: 0x06018BE1 RID: 101345 RVA: 0x005CE140 File Offset: 0x005CC340
			// (set) Token: 0x06018BE2 RID: 101346 RVA: 0x000CF52F File Offset: 0x000CD72F
			public unsafe static Func<BinaryReader, string> __9__38_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EA4 RID: 32420
			// (get) Token: 0x06018BE3 RID: 101347 RVA: 0x005CE168 File Offset: 0x005CC368
			// (set) Token: 0x06018BE4 RID: 101348 RVA: 0x000CF541 File Offset: 0x000CD741
			public unsafe static Func<BinaryReader, GordoV01> __9__38_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EA5 RID: 32421
			// (get) Token: 0x06018BE5 RID: 101349 RVA: 0x005CE190 File Offset: 0x005CC390
			// (set) Token: 0x06018BE6 RID: 101350 RVA: 0x000CF553 File Offset: 0x000CD753
			public unsafe static Func<BinaryReader, Vector3V01> __9__38_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EA6 RID: 32422
			// (get) Token: 0x06018BE7 RID: 101351 RVA: 0x005CE1B8 File Offset: 0x005CC3B8
			// (set) Token: 0x06018BE8 RID: 101352 RVA: 0x000CF565 File Offset: 0x000CD765
			public unsafe static Func<BinaryReader, ResourceWaterV01> __9__38_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EA7 RID: 32423
			// (get) Token: 0x06018BE9 RID: 101353 RVA: 0x005CE1E0 File Offset: 0x005CC3E0
			// (set) Token: 0x06018BEA RID: 101354 RVA: 0x000CF577 File Offset: 0x000CD777
			public unsafe static Func<BinaryReader, PlacedGadgetV07> __9__38_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PlacedGadgetV07>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EA8 RID: 32424
			// (get) Token: 0x06018BEB RID: 101355 RVA: 0x005CE208 File Offset: 0x005CC408
			// (set) Token: 0x06018BEC RID: 101356 RVA: 0x000CF589 File Offset: 0x000CD789
			public unsafe static Func<BinaryReader, string> __9__38_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EA9 RID: 32425
			// (get) Token: 0x06018BED RID: 101357 RVA: 0x005CE230 File Offset: 0x005CC430
			// (set) Token: 0x06018BEE RID: 101358 RVA: 0x000CF59B File Offset: 0x000CD79B
			public unsafe static Func<BinaryReader, TreasurePodV01> __9__38_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EAA RID: 32426
			// (get) Token: 0x06018BEF RID: 101359 RVA: 0x005CE258 File Offset: 0x005CC458
			// (set) Token: 0x06018BF0 RID: 101360 RVA: 0x000CF5AD File Offset: 0x000CD7AD
			public unsafe static Func<BinaryReader, string> __9__38_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EAB RID: 32427
			// (get) Token: 0x06018BF1 RID: 101361 RVA: 0x005CE280 File Offset: 0x005CC480
			// (set) Token: 0x06018BF2 RID: 101362 RVA: 0x000CF5BF File Offset: 0x000CD7BF
			public unsafe static Func<BinaryReader, SwitchHandler.State> __9__38_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EAC RID: 32428
			// (get) Token: 0x06018BF3 RID: 101363 RVA: 0x005CE2A8 File Offset: 0x005CC4A8
			// (set) Token: 0x06018BF4 RID: 101364 RVA: 0x000CF5D1 File Offset: 0x000CD7D1
			public unsafe static Func<BinaryReader, string> __9__38_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EAD RID: 32429
			// (get) Token: 0x06018BF5 RID: 101365 RVA: 0x005CE2D0 File Offset: 0x005CC4D0
			// (set) Token: 0x06018BF6 RID: 101366 RVA: 0x000CF5E3 File Offset: 0x000CD7E3
			public unsafe static Func<BinaryReader, bool> __9__38_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EAE RID: 32430
			// (get) Token: 0x06018BF7 RID: 101367 RVA: 0x005CE2F8 File Offset: 0x005CC4F8
			// (set) Token: 0x06018BF8 RID: 101368 RVA: 0x000CF5F5 File Offset: 0x000CD7F5
			public unsafe static Func<BinaryReader, string> __9__38_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EAF RID: 32431
			// (get) Token: 0x06018BF9 RID: 101369 RVA: 0x005CE320 File Offset: 0x005CC520
			// (set) Token: 0x06018BFA RID: 101370 RVA: 0x000CF607 File Offset: 0x000CD807
			public unsafe static Func<BinaryReader, int> __9__38_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EB0 RID: 32432
			// (get) Token: 0x06018BFB RID: 101371 RVA: 0x005CE348 File Offset: 0x005CC548
			// (set) Token: 0x06018BFC RID: 101372 RVA: 0x000CF619 File Offset: 0x000CD819
			public unsafe static Func<BinaryReader, string> __9__38_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EB1 RID: 32433
			// (get) Token: 0x06018BFD RID: 101373 RVA: 0x005CE370 File Offset: 0x005CC570
			// (set) Token: 0x06018BFE RID: 101374 RVA: 0x000CF62B File Offset: 0x000CD82B
			public unsafe static Func<BinaryReader, bool> __9__38_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EB2 RID: 32434
			// (get) Token: 0x06018BFF RID: 101375 RVA: 0x005CE398 File Offset: 0x005CC598
			// (set) Token: 0x06018C00 RID: 101376 RVA: 0x000CF63D File Offset: 0x000CD83D
			public unsafe static Func<BinaryReader, string> __9__38_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EB3 RID: 32435
			// (get) Token: 0x06018C01 RID: 101377 RVA: 0x005CE3C0 File Offset: 0x005CC5C0
			// (set) Token: 0x06018C02 RID: 101378 RVA: 0x000CF64F File Offset: 0x000CD84F
			public unsafe static Func<BinaryReader, bool> __9__38_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EB4 RID: 32436
			// (get) Token: 0x06018C03 RID: 101379 RVA: 0x005CE3E8 File Offset: 0x005CC5E8
			// (set) Token: 0x06018C04 RID: 101380 RVA: 0x000CF661 File Offset: 0x000CD861
			public unsafe static Func<BinaryReader, string> __9__38_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EB5 RID: 32437
			// (get) Token: 0x06018C05 RID: 101381 RVA: 0x005CE410 File Offset: 0x005CC610
			// (set) Token: 0x06018C06 RID: 101382 RVA: 0x000CF673 File Offset: 0x000CD873
			public unsafe static Func<BinaryReader, ResearchDroneV01> __9__38_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EB6 RID: 32438
			// (get) Token: 0x06018C07 RID: 101383 RVA: 0x005CE438 File Offset: 0x005CC638
			// (set) Token: 0x06018C08 RID: 101384 RVA: 0x000CF685 File Offset: 0x000CD885
			public unsafe static Func<string, string> __9__38_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EB7 RID: 32439
			// (get) Token: 0x06018C09 RID: 101385 RVA: 0x005CE460 File Offset: 0x005CC660
			// (set) Token: 0x06018C0A RID: 101386 RVA: 0x000CF697 File Offset: 0x000CD897
			public unsafe static Func<BinaryReader, string> __9__38_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EB8 RID: 32440
			// (get) Token: 0x06018C0B RID: 101387 RVA: 0x005CE488 File Offset: 0x005CC688
			// (set) Token: 0x06018C0C RID: 101388 RVA: 0x000CF6A9 File Offset: 0x000CD8A9
			public unsafe static Func<BinaryReader, ResourceNodeV01> __9__38_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EB9 RID: 32441
			// (get) Token: 0x06018C0D RID: 101389 RVA: 0x005CE4B0 File Offset: 0x005CC6B0
			// (set) Token: 0x06018C0E RID: 101390 RVA: 0x000CF6BB File Offset: 0x000CD8BB
			public unsafe static Func<BinaryReader, string> __9__38_34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EBA RID: 32442
			// (get) Token: 0x06018C0F RID: 101391 RVA: 0x005CE4D8 File Offset: 0x005CC6D8
			// (set) Token: 0x06018C10 RID: 101392 RVA: 0x000CF6CD File Offset: 0x000CD8CD
			public unsafe static Func<BinaryReader, StabilizingFieldSpawnerV01> __9__38_35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, StabilizingFieldSpawnerV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EBB RID: 32443
			// (get) Token: 0x06018C11 RID: 101393 RVA: 0x005CE500 File Offset: 0x005CC700
			// (set) Token: 0x06018C12 RID: 101394 RVA: 0x000CF6DF File Offset: 0x000CD8DF
			public unsafe static Func<BinaryReader, string> __9__38_36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EBC RID: 32444
			// (get) Token: 0x06018C13 RID: 101395 RVA: 0x005CE528 File Offset: 0x005CC728
			// (set) Token: 0x06018C14 RID: 101396 RVA: 0x000CF6F1 File Offset: 0x000CD8F1
			public unsafe static Func<BinaryReader, PrismaBarrierV01> __9__38_37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PrismaBarrierV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EBD RID: 32445
			// (get) Token: 0x06018C15 RID: 101397 RVA: 0x005CE550 File Offset: 0x005CC750
			// (set) Token: 0x06018C16 RID: 101398 RVA: 0x000CF703 File Offset: 0x000CD903
			public unsafe static Func<BinaryReader, string> __9__38_38
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_38, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_38, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EBE RID: 32446
			// (get) Token: 0x06018C17 RID: 101399 RVA: 0x005CE578 File Offset: 0x005CC778
			// (set) Token: 0x06018C18 RID: 101400 RVA: 0x000CF715 File Offset: 0x000CD915
			public unsafe static Func<BinaryReader, SanctuaryRoomV02> __9__38_39
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_39, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SanctuaryRoomV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_39, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EBF RID: 32447
			// (get) Token: 0x06018C19 RID: 101401 RVA: 0x005CE5A0 File Offset: 0x005CC7A0
			// (set) Token: 0x06018C1A RID: 101402 RVA: 0x000CF727 File Offset: 0x000CD927
			public unsafe static Func<BinaryReader, string> __9__38_40
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_40, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_40, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EC0 RID: 32448
			// (get) Token: 0x06018C1B RID: 101403 RVA: 0x005CE5C8 File Offset: 0x005CC7C8
			// (set) Token: 0x06018C1C RID: 101404 RVA: 0x000CF739 File Offset: 0x000CD939
			public unsafe static Func<BinaryReader, SprinkleCanisterV01> __9__38_41
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__38_41, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SprinkleCanisterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__38_41, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EC1 RID: 32449
			// (get) Token: 0x06018C1D RID: 101405 RVA: 0x005CE5F0 File Offset: 0x005CC7F0
			// (set) Token: 0x06018C1E RID: 101406 RVA: 0x000CF74B File Offset: 0x000CD94B
			public unsafe static Func<string, string> __9__39_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EC2 RID: 32450
			// (get) Token: 0x06018C1F RID: 101407 RVA: 0x005CE618 File Offset: 0x005CC818
			// (set) Token: 0x06018C20 RID: 101408 RVA: 0x000CF75D File Offset: 0x000CD95D
			public unsafe static Func<string, string> __9__39_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EC3 RID: 32451
			// (get) Token: 0x06018C21 RID: 101409 RVA: 0x005CE640 File Offset: 0x005CC840
			// (set) Token: 0x06018C22 RID: 101410 RVA: 0x000CF76F File Offset: 0x000CD96F
			public unsafe static Action<BinaryWriter, int> __9__39_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EC4 RID: 32452
			// (get) Token: 0x06018C23 RID: 101411 RVA: 0x005CE668 File Offset: 0x005CC868
			// (set) Token: 0x06018C24 RID: 101412 RVA: 0x000CF781 File Offset: 0x000CD981
			public unsafe static Action<BinaryWriter, float> __9__39_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EC5 RID: 32453
			// (get) Token: 0x06018C25 RID: 101413 RVA: 0x005CE690 File Offset: 0x005CC890
			// (set) Token: 0x06018C26 RID: 101414 RVA: 0x000CF793 File Offset: 0x000CD993
			public unsafe static Action<BinaryWriter, int> __9__39_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EC6 RID: 32454
			// (get) Token: 0x06018C27 RID: 101415 RVA: 0x005CE6B8 File Offset: 0x005CC8B8
			// (set) Token: 0x06018C28 RID: 101416 RVA: 0x000CF7A5 File Offset: 0x000CD9A5
			public unsafe static Action<BinaryWriter, float> __9__39_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EC7 RID: 32455
			// (get) Token: 0x06018C29 RID: 101417 RVA: 0x005CE6E0 File Offset: 0x005CC8E0
			// (set) Token: 0x06018C2A RID: 101418 RVA: 0x000CF7B7 File Offset: 0x000CD9B7
			public unsafe static Action<BinaryWriter, int> __9__39_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EC8 RID: 32456
			// (get) Token: 0x06018C2B RID: 101419 RVA: 0x005CE708 File Offset: 0x005CC908
			// (set) Token: 0x06018C2C RID: 101420 RVA: 0x000CF7C9 File Offset: 0x000CD9C9
			public unsafe static Action<BinaryWriter, float> __9__39_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EC9 RID: 32457
			// (get) Token: 0x06018C2D RID: 101421 RVA: 0x005CE730 File Offset: 0x005CC930
			// (set) Token: 0x06018C2E RID: 101422 RVA: 0x000CF7DB File Offset: 0x000CD9DB
			public unsafe static Action<BinaryWriter, Vector3V01> __9__39_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ECA RID: 32458
			// (get) Token: 0x06018C2F RID: 101423 RVA: 0x005CE758 File Offset: 0x005CC958
			// (set) Token: 0x06018C30 RID: 101424 RVA: 0x000CF7ED File Offset: 0x000CD9ED
			public unsafe static Action<BinaryWriter, double> __9__39_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ECB RID: 32459
			// (get) Token: 0x06018C31 RID: 101425 RVA: 0x005CE780 File Offset: 0x005CC980
			// (set) Token: 0x06018C32 RID: 101426 RVA: 0x000CF7FF File Offset: 0x000CD9FF
			public unsafe static Action<BinaryWriter, Vector3V01> __9__39_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ECC RID: 32460
			// (get) Token: 0x06018C33 RID: 101427 RVA: 0x005CE7A8 File Offset: 0x005CC9A8
			// (set) Token: 0x06018C34 RID: 101428 RVA: 0x000CF811 File Offset: 0x000CDA11
			public unsafe static Action<BinaryWriter, double> __9__39_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ECD RID: 32461
			// (get) Token: 0x06018C35 RID: 101429 RVA: 0x005CE7D0 File Offset: 0x005CC9D0
			// (set) Token: 0x06018C36 RID: 101430 RVA: 0x000CF823 File Offset: 0x000CDA23
			public unsafe static Action<BinaryWriter, string> __9__39_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ECE RID: 32462
			// (get) Token: 0x06018C37 RID: 101431 RVA: 0x005CE7F8 File Offset: 0x005CC9F8
			// (set) Token: 0x06018C38 RID: 101432 RVA: 0x000CF835 File Offset: 0x000CDA35
			public unsafe static Action<BinaryWriter, GordoV01> __9__39_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ECF RID: 32463
			// (get) Token: 0x06018C39 RID: 101433 RVA: 0x005CE820 File Offset: 0x005CCA20
			// (set) Token: 0x06018C3A RID: 101434 RVA: 0x000CF847 File Offset: 0x000CDA47
			public unsafe static Action<BinaryWriter, Vector3V01> __9__39_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ED0 RID: 32464
			// (get) Token: 0x06018C3B RID: 101435 RVA: 0x005CE848 File Offset: 0x005CCA48
			// (set) Token: 0x06018C3C RID: 101436 RVA: 0x000CF859 File Offset: 0x000CDA59
			public unsafe static Action<BinaryWriter, ResourceWaterV01> __9__39_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ED1 RID: 32465
			// (get) Token: 0x06018C3D RID: 101437 RVA: 0x005CE870 File Offset: 0x005CCA70
			// (set) Token: 0x06018C3E RID: 101438 RVA: 0x000CF86B File Offset: 0x000CDA6B
			public unsafe static Action<BinaryWriter, string> __9__39_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ED2 RID: 32466
			// (get) Token: 0x06018C3F RID: 101439 RVA: 0x005CE898 File Offset: 0x005CCA98
			// (set) Token: 0x06018C40 RID: 101440 RVA: 0x000CF87D File Offset: 0x000CDA7D
			public unsafe static Action<BinaryWriter, TreasurePodV01> __9__39_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ED3 RID: 32467
			// (get) Token: 0x06018C41 RID: 101441 RVA: 0x005CE8C0 File Offset: 0x005CCAC0
			// (set) Token: 0x06018C42 RID: 101442 RVA: 0x000CF88F File Offset: 0x000CDA8F
			public unsafe static Action<BinaryWriter, string> __9__39_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ED4 RID: 32468
			// (get) Token: 0x06018C43 RID: 101443 RVA: 0x005CE8E8 File Offset: 0x005CCAE8
			// (set) Token: 0x06018C44 RID: 101444 RVA: 0x000CF8A1 File Offset: 0x000CDAA1
			public unsafe static Action<BinaryWriter, SwitchHandler.State> __9__39_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ED5 RID: 32469
			// (get) Token: 0x06018C45 RID: 101445 RVA: 0x005CE910 File Offset: 0x005CCB10
			// (set) Token: 0x06018C46 RID: 101446 RVA: 0x000CF8B3 File Offset: 0x000CDAB3
			public unsafe static Action<BinaryWriter, string> __9__39_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ED6 RID: 32470
			// (get) Token: 0x06018C47 RID: 101447 RVA: 0x005CE938 File Offset: 0x005CCB38
			// (set) Token: 0x06018C48 RID: 101448 RVA: 0x000CF8C5 File Offset: 0x000CDAC5
			public unsafe static Action<BinaryWriter, bool> __9__39_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ED7 RID: 32471
			// (get) Token: 0x06018C49 RID: 101449 RVA: 0x005CE960 File Offset: 0x005CCB60
			// (set) Token: 0x06018C4A RID: 101450 RVA: 0x000CF8D7 File Offset: 0x000CDAD7
			public unsafe static Action<BinaryWriter, string> __9__39_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ED8 RID: 32472
			// (get) Token: 0x06018C4B RID: 101451 RVA: 0x005CE988 File Offset: 0x005CCB88
			// (set) Token: 0x06018C4C RID: 101452 RVA: 0x000CF8E9 File Offset: 0x000CDAE9
			public unsafe static Action<BinaryWriter, int> __9__39_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ED9 RID: 32473
			// (get) Token: 0x06018C4D RID: 101453 RVA: 0x005CE9B0 File Offset: 0x005CCBB0
			// (set) Token: 0x06018C4E RID: 101454 RVA: 0x000CF8FB File Offset: 0x000CDAFB
			public unsafe static Action<BinaryWriter, string> __9__39_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EDA RID: 32474
			// (get) Token: 0x06018C4F RID: 101455 RVA: 0x005CE9D8 File Offset: 0x005CCBD8
			// (set) Token: 0x06018C50 RID: 101456 RVA: 0x000CF90D File Offset: 0x000CDB0D
			public unsafe static Action<BinaryWriter, bool> __9__39_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EDB RID: 32475
			// (get) Token: 0x06018C51 RID: 101457 RVA: 0x005CEA00 File Offset: 0x005CCC00
			// (set) Token: 0x06018C52 RID: 101458 RVA: 0x000CF91F File Offset: 0x000CDB1F
			public unsafe static Action<BinaryWriter, string> __9__39_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EDC RID: 32476
			// (get) Token: 0x06018C53 RID: 101459 RVA: 0x005CEA28 File Offset: 0x005CCC28
			// (set) Token: 0x06018C54 RID: 101460 RVA: 0x000CF931 File Offset: 0x000CDB31
			public unsafe static Action<BinaryWriter, bool> __9__39_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EDD RID: 32477
			// (get) Token: 0x06018C55 RID: 101461 RVA: 0x005CEA50 File Offset: 0x005CCC50
			// (set) Token: 0x06018C56 RID: 101462 RVA: 0x000CF943 File Offset: 0x000CDB43
			public unsafe static Action<BinaryWriter, string> __9__39_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EDE RID: 32478
			// (get) Token: 0x06018C57 RID: 101463 RVA: 0x005CEA78 File Offset: 0x005CCC78
			// (set) Token: 0x06018C58 RID: 101464 RVA: 0x000CF955 File Offset: 0x000CDB55
			public unsafe static Action<BinaryWriter, ResearchDroneV01> __9__39_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EDF RID: 32479
			// (get) Token: 0x06018C59 RID: 101465 RVA: 0x005CEAA0 File Offset: 0x005CCCA0
			// (set) Token: 0x06018C5A RID: 101466 RVA: 0x000CF967 File Offset: 0x000CDB67
			public unsafe static Func<string, string> __9__39_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EE0 RID: 32480
			// (get) Token: 0x06018C5B RID: 101467 RVA: 0x005CEAC8 File Offset: 0x005CCCC8
			// (set) Token: 0x06018C5C RID: 101468 RVA: 0x000CF979 File Offset: 0x000CDB79
			public unsafe static Action<BinaryWriter, string> __9__39_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EE1 RID: 32481
			// (get) Token: 0x06018C5D RID: 101469 RVA: 0x005CEAF0 File Offset: 0x005CCCF0
			// (set) Token: 0x06018C5E RID: 101470 RVA: 0x000CF98B File Offset: 0x000CDB8B
			public unsafe static Action<BinaryWriter, ResourceNodeV01> __9__39_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EE2 RID: 32482
			// (get) Token: 0x06018C5F RID: 101471 RVA: 0x005CEB18 File Offset: 0x005CCD18
			// (set) Token: 0x06018C60 RID: 101472 RVA: 0x000CF99D File Offset: 0x000CDB9D
			public unsafe static Action<BinaryWriter, string> __9__39_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EE3 RID: 32483
			// (get) Token: 0x06018C61 RID: 101473 RVA: 0x005CEB40 File Offset: 0x005CCD40
			// (set) Token: 0x06018C62 RID: 101474 RVA: 0x000CF9AF File Offset: 0x000CDBAF
			public unsafe static Action<BinaryWriter, StabilizingFieldSpawnerV01> __9__39_34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, StabilizingFieldSpawnerV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EE4 RID: 32484
			// (get) Token: 0x06018C63 RID: 101475 RVA: 0x005CEB68 File Offset: 0x005CCD68
			// (set) Token: 0x06018C64 RID: 101476 RVA: 0x000CF9C1 File Offset: 0x000CDBC1
			public unsafe static Action<BinaryWriter, string> __9__39_35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EE5 RID: 32485
			// (get) Token: 0x06018C65 RID: 101477 RVA: 0x005CEB90 File Offset: 0x005CCD90
			// (set) Token: 0x06018C66 RID: 101478 RVA: 0x000CF9D3 File Offset: 0x000CDBD3
			public unsafe static Action<BinaryWriter, PrismaBarrierV01> __9__39_36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, PrismaBarrierV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EE6 RID: 32486
			// (get) Token: 0x06018C67 RID: 101479 RVA: 0x005CEBB8 File Offset: 0x005CCDB8
			// (set) Token: 0x06018C68 RID: 101480 RVA: 0x000CF9E5 File Offset: 0x000CDBE5
			public unsafe static Action<BinaryWriter, string> __9__39_37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EE7 RID: 32487
			// (get) Token: 0x06018C69 RID: 101481 RVA: 0x005CEBE0 File Offset: 0x005CCDE0
			// (set) Token: 0x06018C6A RID: 101482 RVA: 0x000CF9F7 File Offset: 0x000CDBF7
			public unsafe static Action<BinaryWriter, SanctuaryRoomV02> __9__39_38
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_38, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SanctuaryRoomV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_38, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EE8 RID: 32488
			// (get) Token: 0x06018C6B RID: 101483 RVA: 0x005CEC08 File Offset: 0x005CCE08
			// (set) Token: 0x06018C6C RID: 101484 RVA: 0x000CFA09 File Offset: 0x000CDC09
			public unsafe static Action<BinaryWriter, string> __9__39_39
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_39, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_39, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EE9 RID: 32489
			// (get) Token: 0x06018C6D RID: 101485 RVA: 0x005CEC30 File Offset: 0x005CCE30
			// (set) Token: 0x06018C6E RID: 101486 RVA: 0x000CFA1B File Offset: 0x000CDC1B
			public unsafe static Action<BinaryWriter, SprinkleCanisterV01> __9__39_40
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__39_40, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SprinkleCanisterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__39_40, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EEA RID: 32490
			// (get) Token: 0x06018C6F RID: 101487 RVA: 0x005CEC58 File Offset: 0x005CCE58
			// (set) Token: 0x06018C70 RID: 101488 RVA: 0x000CFA2D File Offset: 0x000CDC2D
			public unsafe static Action<float, float> __9__41_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EEB RID: 32491
			// (get) Token: 0x06018C71 RID: 101489 RVA: 0x005CEC80 File Offset: 0x005CCE80
			// (set) Token: 0x06018C72 RID: 101490 RVA: 0x000CFA3F File Offset: 0x000CDC3F
			public unsafe static Action<float, float> __9__41_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EEC RID: 32492
			// (get) Token: 0x06018C73 RID: 101491 RVA: 0x005CECA8 File Offset: 0x005CCEA8
			// (set) Token: 0x06018C74 RID: 101492 RVA: 0x000CFA51 File Offset: 0x000CDC51
			public unsafe static Action<float, float> __9__41_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EED RID: 32493
			// (get) Token: 0x06018C75 RID: 101493 RVA: 0x005CECD0 File Offset: 0x005CCED0
			// (set) Token: 0x06018C76 RID: 101494 RVA: 0x000CFA63 File Offset: 0x000CDC63
			public unsafe static Action<double, double> __9__41_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EEE RID: 32494
			// (get) Token: 0x06018C77 RID: 101495 RVA: 0x005CECF8 File Offset: 0x005CCEF8
			// (set) Token: 0x06018C78 RID: 101496 RVA: 0x000CFA75 File Offset: 0x000CDC75
			public unsafe static Action<double, double> __9__41_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EEF RID: 32495
			// (get) Token: 0x06018C79 RID: 101497 RVA: 0x005CED20 File Offset: 0x005CCF20
			// (set) Token: 0x06018C7A RID: 101498 RVA: 0x000CFA87 File Offset: 0x000CDC87
			public unsafe static Action<GordoV01, GordoV01> __9__41_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GordoV01, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EF0 RID: 32496
			// (get) Token: 0x06018C7B RID: 101499 RVA: 0x005CED48 File Offset: 0x005CCF48
			// (set) Token: 0x06018C7C RID: 101500 RVA: 0x000CFA99 File Offset: 0x000CDC99
			public unsafe static Action<ResourceWaterV01, ResourceWaterV01> __9__41_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResourceWaterV01, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EF1 RID: 32497
			// (get) Token: 0x06018C7D RID: 101501 RVA: 0x005CED70 File Offset: 0x005CCF70
			// (set) Token: 0x06018C7E RID: 101502 RVA: 0x000CFAAB File Offset: 0x000CDCAB
			public unsafe static Action<TreasurePodV01, TreasurePodV01> __9__41_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TreasurePodV01, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EF2 RID: 32498
			// (get) Token: 0x06018C7F RID: 101503 RVA: 0x005CED98 File Offset: 0x005CCF98
			// (set) Token: 0x06018C80 RID: 101504 RVA: 0x000CFABD File Offset: 0x000CDCBD
			public unsafe static Action<SwitchHandler.State, SwitchHandler.State> __9__41_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<SwitchHandler.State, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EF3 RID: 32499
			// (get) Token: 0x06018C81 RID: 101505 RVA: 0x005CEDC0 File Offset: 0x005CCFC0
			// (set) Token: 0x06018C82 RID: 101506 RVA: 0x000CFACF File Offset: 0x000CDCCF
			public unsafe static Action<bool, bool> __9__41_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EF4 RID: 32500
			// (get) Token: 0x06018C83 RID: 101507 RVA: 0x005CEDE8 File Offset: 0x005CCFE8
			// (set) Token: 0x06018C84 RID: 101508 RVA: 0x000CFAE1 File Offset: 0x000CDCE1
			public unsafe static Action<int, int> __9__41_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EF5 RID: 32501
			// (get) Token: 0x06018C85 RID: 101509 RVA: 0x005CEE10 File Offset: 0x005CD010
			// (set) Token: 0x06018C86 RID: 101510 RVA: 0x000CFAF3 File Offset: 0x000CDCF3
			public unsafe static Action<bool, bool> __9__41_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EF6 RID: 32502
			// (get) Token: 0x06018C87 RID: 101511 RVA: 0x005CEE38 File Offset: 0x005CD038
			// (set) Token: 0x06018C88 RID: 101512 RVA: 0x000CFB05 File Offset: 0x000CDD05
			public unsafe static Action<bool, bool> __9__41_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EF7 RID: 32503
			// (get) Token: 0x06018C89 RID: 101513 RVA: 0x005CEE60 File Offset: 0x005CD060
			// (set) Token: 0x06018C8A RID: 101514 RVA: 0x000CFB17 File Offset: 0x000CDD17
			public unsafe static Action<ResearchDroneV01, ResearchDroneV01> __9__41_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV07.__c.NativeFieldInfoPtr___9__41_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneV01, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV07.__c.NativeFieldInfoPtr___9__41_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FFB5 RID: 65461
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FFB6 RID: 65462
			private static readonly IntPtr NativeFieldInfoPtr___9__38_0;

			// Token: 0x0400FFB7 RID: 65463
			private static readonly IntPtr NativeFieldInfoPtr___9__38_1;

			// Token: 0x0400FFB8 RID: 65464
			private static readonly IntPtr NativeFieldInfoPtr___9__38_2;

			// Token: 0x0400FFB9 RID: 65465
			private static readonly IntPtr NativeFieldInfoPtr___9__38_3;

			// Token: 0x0400FFBA RID: 65466
			private static readonly IntPtr NativeFieldInfoPtr___9__38_4;

			// Token: 0x0400FFBB RID: 65467
			private static readonly IntPtr NativeFieldInfoPtr___9__38_5;

			// Token: 0x0400FFBC RID: 65468
			private static readonly IntPtr NativeFieldInfoPtr___9__38_6;

			// Token: 0x0400FFBD RID: 65469
			private static readonly IntPtr NativeFieldInfoPtr___9__38_7;

			// Token: 0x0400FFBE RID: 65470
			private static readonly IntPtr NativeFieldInfoPtr___9__38_8;

			// Token: 0x0400FFBF RID: 65471
			private static readonly IntPtr NativeFieldInfoPtr___9__38_9;

			// Token: 0x0400FFC0 RID: 65472
			private static readonly IntPtr NativeFieldInfoPtr___9__38_10;

			// Token: 0x0400FFC1 RID: 65473
			private static readonly IntPtr NativeFieldInfoPtr___9__38_11;

			// Token: 0x0400FFC2 RID: 65474
			private static readonly IntPtr NativeFieldInfoPtr___9__38_12;

			// Token: 0x0400FFC3 RID: 65475
			private static readonly IntPtr NativeFieldInfoPtr___9__38_13;

			// Token: 0x0400FFC4 RID: 65476
			private static readonly IntPtr NativeFieldInfoPtr___9__38_14;

			// Token: 0x0400FFC5 RID: 65477
			private static readonly IntPtr NativeFieldInfoPtr___9__38_15;

			// Token: 0x0400FFC6 RID: 65478
			private static readonly IntPtr NativeFieldInfoPtr___9__38_16;

			// Token: 0x0400FFC7 RID: 65479
			private static readonly IntPtr NativeFieldInfoPtr___9__38_17;

			// Token: 0x0400FFC8 RID: 65480
			private static readonly IntPtr NativeFieldInfoPtr___9__38_18;

			// Token: 0x0400FFC9 RID: 65481
			private static readonly IntPtr NativeFieldInfoPtr___9__38_19;

			// Token: 0x0400FFCA RID: 65482
			private static readonly IntPtr NativeFieldInfoPtr___9__38_20;

			// Token: 0x0400FFCB RID: 65483
			private static readonly IntPtr NativeFieldInfoPtr___9__38_21;

			// Token: 0x0400FFCC RID: 65484
			private static readonly IntPtr NativeFieldInfoPtr___9__38_22;

			// Token: 0x0400FFCD RID: 65485
			private static readonly IntPtr NativeFieldInfoPtr___9__38_23;

			// Token: 0x0400FFCE RID: 65486
			private static readonly IntPtr NativeFieldInfoPtr___9__38_24;

			// Token: 0x0400FFCF RID: 65487
			private static readonly IntPtr NativeFieldInfoPtr___9__38_25;

			// Token: 0x0400FFD0 RID: 65488
			private static readonly IntPtr NativeFieldInfoPtr___9__38_26;

			// Token: 0x0400FFD1 RID: 65489
			private static readonly IntPtr NativeFieldInfoPtr___9__38_27;

			// Token: 0x0400FFD2 RID: 65490
			private static readonly IntPtr NativeFieldInfoPtr___9__38_28;

			// Token: 0x0400FFD3 RID: 65491
			private static readonly IntPtr NativeFieldInfoPtr___9__38_29;

			// Token: 0x0400FFD4 RID: 65492
			private static readonly IntPtr NativeFieldInfoPtr___9__38_30;

			// Token: 0x0400FFD5 RID: 65493
			private static readonly IntPtr NativeFieldInfoPtr___9__38_31;

			// Token: 0x0400FFD6 RID: 65494
			private static readonly IntPtr NativeFieldInfoPtr___9__38_32;

			// Token: 0x0400FFD7 RID: 65495
			private static readonly IntPtr NativeFieldInfoPtr___9__38_33;

			// Token: 0x0400FFD8 RID: 65496
			private static readonly IntPtr NativeFieldInfoPtr___9__38_34;

			// Token: 0x0400FFD9 RID: 65497
			private static readonly IntPtr NativeFieldInfoPtr___9__38_35;

			// Token: 0x0400FFDA RID: 65498
			private static readonly IntPtr NativeFieldInfoPtr___9__38_36;

			// Token: 0x0400FFDB RID: 65499
			private static readonly IntPtr NativeFieldInfoPtr___9__38_37;

			// Token: 0x0400FFDC RID: 65500
			private static readonly IntPtr NativeFieldInfoPtr___9__38_38;

			// Token: 0x0400FFDD RID: 65501
			private static readonly IntPtr NativeFieldInfoPtr___9__38_39;

			// Token: 0x0400FFDE RID: 65502
			private static readonly IntPtr NativeFieldInfoPtr___9__38_40;

			// Token: 0x0400FFDF RID: 65503
			private static readonly IntPtr NativeFieldInfoPtr___9__38_41;

			// Token: 0x0400FFE0 RID: 65504
			private static readonly IntPtr NativeFieldInfoPtr___9__39_0;

			// Token: 0x0400FFE1 RID: 65505
			private static readonly IntPtr NativeFieldInfoPtr___9__39_1;

			// Token: 0x0400FFE2 RID: 65506
			private static readonly IntPtr NativeFieldInfoPtr___9__39_2;

			// Token: 0x0400FFE3 RID: 65507
			private static readonly IntPtr NativeFieldInfoPtr___9__39_3;

			// Token: 0x0400FFE4 RID: 65508
			private static readonly IntPtr NativeFieldInfoPtr___9__39_4;

			// Token: 0x0400FFE5 RID: 65509
			private static readonly IntPtr NativeFieldInfoPtr___9__39_5;

			// Token: 0x0400FFE6 RID: 65510
			private static readonly IntPtr NativeFieldInfoPtr___9__39_6;

			// Token: 0x0400FFE7 RID: 65511
			private static readonly IntPtr NativeFieldInfoPtr___9__39_7;

			// Token: 0x0400FFE8 RID: 65512
			private static readonly IntPtr NativeFieldInfoPtr___9__39_8;

			// Token: 0x0400FFE9 RID: 65513
			private static readonly IntPtr NativeFieldInfoPtr___9__39_9;

			// Token: 0x0400FFEA RID: 65514
			private static readonly IntPtr NativeFieldInfoPtr___9__39_10;

			// Token: 0x0400FFEB RID: 65515
			private static readonly IntPtr NativeFieldInfoPtr___9__39_11;

			// Token: 0x0400FFEC RID: 65516
			private static readonly IntPtr NativeFieldInfoPtr___9__39_12;

			// Token: 0x0400FFED RID: 65517
			private static readonly IntPtr NativeFieldInfoPtr___9__39_13;

			// Token: 0x0400FFEE RID: 65518
			private static readonly IntPtr NativeFieldInfoPtr___9__39_14;

			// Token: 0x0400FFEF RID: 65519
			private static readonly IntPtr NativeFieldInfoPtr___9__39_15;

			// Token: 0x0400FFF0 RID: 65520
			private static readonly IntPtr NativeFieldInfoPtr___9__39_16;

			// Token: 0x0400FFF1 RID: 65521
			private static readonly IntPtr NativeFieldInfoPtr___9__39_17;

			// Token: 0x0400FFF2 RID: 65522
			private static readonly IntPtr NativeFieldInfoPtr___9__39_18;

			// Token: 0x0400FFF3 RID: 65523
			private static readonly IntPtr NativeFieldInfoPtr___9__39_19;

			// Token: 0x0400FFF4 RID: 65524
			private static readonly IntPtr NativeFieldInfoPtr___9__39_20;

			// Token: 0x0400FFF5 RID: 65525
			private static readonly IntPtr NativeFieldInfoPtr___9__39_21;

			// Token: 0x0400FFF6 RID: 65526
			private static readonly IntPtr NativeFieldInfoPtr___9__39_22;

			// Token: 0x0400FFF7 RID: 65527
			private static readonly IntPtr NativeFieldInfoPtr___9__39_23;

			// Token: 0x0400FFF8 RID: 65528
			private static readonly IntPtr NativeFieldInfoPtr___9__39_24;

			// Token: 0x0400FFF9 RID: 65529
			private static readonly IntPtr NativeFieldInfoPtr___9__39_25;

			// Token: 0x0400FFFA RID: 65530
			private static readonly IntPtr NativeFieldInfoPtr___9__39_26;

			// Token: 0x0400FFFB RID: 65531
			private static readonly IntPtr NativeFieldInfoPtr___9__39_27;

			// Token: 0x0400FFFC RID: 65532
			private static readonly IntPtr NativeFieldInfoPtr___9__39_28;

			// Token: 0x0400FFFD RID: 65533
			private static readonly IntPtr NativeFieldInfoPtr___9__39_29;

			// Token: 0x0400FFFE RID: 65534
			private static readonly IntPtr NativeFieldInfoPtr___9__39_30;

			// Token: 0x0400FFFF RID: 65535
			private static readonly IntPtr NativeFieldInfoPtr___9__39_31;

			// Token: 0x04010000 RID: 65536
			private static readonly IntPtr NativeFieldInfoPtr___9__39_32;

			// Token: 0x04010001 RID: 65537
			private static readonly IntPtr NativeFieldInfoPtr___9__39_33;

			// Token: 0x04010002 RID: 65538
			private static readonly IntPtr NativeFieldInfoPtr___9__39_34;

			// Token: 0x04010003 RID: 65539
			private static readonly IntPtr NativeFieldInfoPtr___9__39_35;

			// Token: 0x04010004 RID: 65540
			private static readonly IntPtr NativeFieldInfoPtr___9__39_36;

			// Token: 0x04010005 RID: 65541
			private static readonly IntPtr NativeFieldInfoPtr___9__39_37;

			// Token: 0x04010006 RID: 65542
			private static readonly IntPtr NativeFieldInfoPtr___9__39_38;

			// Token: 0x04010007 RID: 65543
			private static readonly IntPtr NativeFieldInfoPtr___9__39_39;

			// Token: 0x04010008 RID: 65544
			private static readonly IntPtr NativeFieldInfoPtr___9__39_40;

			// Token: 0x04010009 RID: 65545
			private static readonly IntPtr NativeFieldInfoPtr___9__41_0;

			// Token: 0x0401000A RID: 65546
			private static readonly IntPtr NativeFieldInfoPtr___9__41_1;

			// Token: 0x0401000B RID: 65547
			private static readonly IntPtr NativeFieldInfoPtr___9__41_2;

			// Token: 0x0401000C RID: 65548
			private static readonly IntPtr NativeFieldInfoPtr___9__41_3;

			// Token: 0x0401000D RID: 65549
			private static readonly IntPtr NativeFieldInfoPtr___9__41_4;

			// Token: 0x0401000E RID: 65550
			private static readonly IntPtr NativeFieldInfoPtr___9__41_5;

			// Token: 0x0401000F RID: 65551
			private static readonly IntPtr NativeFieldInfoPtr___9__41_6;

			// Token: 0x04010010 RID: 65552
			private static readonly IntPtr NativeFieldInfoPtr___9__41_7;

			// Token: 0x04010011 RID: 65553
			private static readonly IntPtr NativeFieldInfoPtr___9__41_8;

			// Token: 0x04010012 RID: 65554
			private static readonly IntPtr NativeFieldInfoPtr___9__41_9;

			// Token: 0x04010013 RID: 65555
			private static readonly IntPtr NativeFieldInfoPtr___9__41_10;

			// Token: 0x04010014 RID: 65556
			private static readonly IntPtr NativeFieldInfoPtr___9__41_11;

			// Token: 0x04010015 RID: 65557
			private static readonly IntPtr NativeFieldInfoPtr___9__41_12;

			// Token: 0x04010016 RID: 65558
			private static readonly IntPtr NativeFieldInfoPtr___9__41_13;

			// Token: 0x04010017 RID: 65559
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010018 RID: 65560
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_0_Internal_String_String_0;

			// Token: 0x04010019 RID: 65561
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_1_Internal_String_String_0;

			// Token: 0x0401001A RID: 65562
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0401001B RID: 65563
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_3_Internal_Single_BinaryReader_0;

			// Token: 0x0401001C RID: 65564
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0401001D RID: 65565
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_5_Internal_Single_BinaryReader_0;

			// Token: 0x0401001E RID: 65566
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_6_Internal_Int32_BinaryReader_0;

			// Token: 0x0401001F RID: 65567
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_7_Internal_Single_BinaryReader_0;

			// Token: 0x04010020 RID: 65568
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_8_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x04010021 RID: 65569
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_9_Internal_Double_BinaryReader_0;

			// Token: 0x04010022 RID: 65570
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_10_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x04010023 RID: 65571
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_11_Internal_Double_BinaryReader_0;

			// Token: 0x04010024 RID: 65572
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_12_Internal_String_BinaryReader_0;

			// Token: 0x04010025 RID: 65573
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_13_Internal_GordoV01_BinaryReader_0;

			// Token: 0x04010026 RID: 65574
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_14_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x04010027 RID: 65575
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_15_Internal_ResourceWaterV01_BinaryReader_0;

			// Token: 0x04010028 RID: 65576
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_16_Internal_PlacedGadgetV07_BinaryReader_0;

			// Token: 0x04010029 RID: 65577
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_17_Internal_String_BinaryReader_0;

			// Token: 0x0401002A RID: 65578
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_18_Internal_TreasurePodV01_BinaryReader_0;

			// Token: 0x0401002B RID: 65579
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_19_Internal_String_BinaryReader_0;

			// Token: 0x0401002C RID: 65580
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_20_Internal_State_BinaryReader_0;

			// Token: 0x0401002D RID: 65581
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_21_Internal_String_BinaryReader_0;

			// Token: 0x0401002E RID: 65582
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_22_Internal_Boolean_BinaryReader_0;

			// Token: 0x0401002F RID: 65583
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_23_Internal_String_BinaryReader_0;

			// Token: 0x04010030 RID: 65584
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_24_Internal_Int32_BinaryReader_0;

			// Token: 0x04010031 RID: 65585
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_25_Internal_String_BinaryReader_0;

			// Token: 0x04010032 RID: 65586
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_26_Internal_Boolean_BinaryReader_0;

			// Token: 0x04010033 RID: 65587
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_27_Internal_String_BinaryReader_0;

			// Token: 0x04010034 RID: 65588
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_28_Internal_Boolean_BinaryReader_0;

			// Token: 0x04010035 RID: 65589
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_29_Internal_String_BinaryReader_0;

			// Token: 0x04010036 RID: 65590
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_30_Internal_ResearchDroneV01_BinaryReader_0;

			// Token: 0x04010037 RID: 65591
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_31_Internal_String_String_0;

			// Token: 0x04010038 RID: 65592
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_32_Internal_String_BinaryReader_0;

			// Token: 0x04010039 RID: 65593
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_33_Internal_ResourceNodeV01_BinaryReader_0;

			// Token: 0x0401003A RID: 65594
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_34_Internal_String_BinaryReader_0;

			// Token: 0x0401003B RID: 65595
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0;

			// Token: 0x0401003C RID: 65596
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_36_Internal_String_BinaryReader_0;

			// Token: 0x0401003D RID: 65597
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_37_Internal_PrismaBarrierV01_BinaryReader_0;

			// Token: 0x0401003E RID: 65598
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_38_Internal_String_BinaryReader_0;

			// Token: 0x0401003F RID: 65599
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_39_Internal_SanctuaryRoomV02_BinaryReader_0;

			// Token: 0x04010040 RID: 65600
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_40_Internal_String_BinaryReader_0;

			// Token: 0x04010041 RID: 65601
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__38_41_Internal_SprinkleCanisterV01_BinaryReader_0;

			// Token: 0x04010042 RID: 65602
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_0_Internal_String_String_0;

			// Token: 0x04010043 RID: 65603
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_1_Internal_String_String_0;

			// Token: 0x04010044 RID: 65604
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x04010045 RID: 65605
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_3_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x04010046 RID: 65606
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x04010047 RID: 65607
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_5_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x04010048 RID: 65608
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_6_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x04010049 RID: 65609
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_7_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0401004A RID: 65610
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_8_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0401004B RID: 65611
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_9_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0401004C RID: 65612
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_10_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0401004D RID: 65613
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_11_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0401004E RID: 65614
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_12_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401004F RID: 65615
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_13_Internal_Void_BinaryWriter_GordoV01_0;

			// Token: 0x04010050 RID: 65616
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_14_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x04010051 RID: 65617
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_15_Internal_Void_BinaryWriter_ResourceWaterV01_0;

			// Token: 0x04010052 RID: 65618
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_16_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010053 RID: 65619
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_17_Internal_Void_BinaryWriter_TreasurePodV01_0;

			// Token: 0x04010054 RID: 65620
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_18_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010055 RID: 65621
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_19_Internal_Void_BinaryWriter_State_0;

			// Token: 0x04010056 RID: 65622
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_20_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010057 RID: 65623
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_21_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x04010058 RID: 65624
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_22_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010059 RID: 65625
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_23_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0401005A RID: 65626
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_24_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401005B RID: 65627
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_25_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0401005C RID: 65628
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_26_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401005D RID: 65629
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_27_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0401005E RID: 65630
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_28_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401005F RID: 65631
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_29_Internal_Void_BinaryWriter_ResearchDroneV01_0;

			// Token: 0x04010060 RID: 65632
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_30_Internal_String_String_0;

			// Token: 0x04010061 RID: 65633
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_31_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010062 RID: 65634
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_32_Internal_Void_BinaryWriter_ResourceNodeV01_0;

			// Token: 0x04010063 RID: 65635
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_33_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010064 RID: 65636
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0;

			// Token: 0x04010065 RID: 65637
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_35_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010066 RID: 65638
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0;

			// Token: 0x04010067 RID: 65639
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_37_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010068 RID: 65640
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_38_Internal_Void_BinaryWriter_SanctuaryRoomV02_0;

			// Token: 0x04010069 RID: 65641
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_39_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401006A RID: 65642
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__39_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0;

			// Token: 0x0401006B RID: 65643
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_0_Internal_Void_Single_Single_0;

			// Token: 0x0401006C RID: 65644
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_1_Internal_Void_Single_Single_0;

			// Token: 0x0401006D RID: 65645
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_2_Internal_Void_Single_Single_0;

			// Token: 0x0401006E RID: 65646
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_3_Internal_Void_Double_Double_0;

			// Token: 0x0401006F RID: 65647
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_4_Internal_Void_Double_Double_0;

			// Token: 0x04010070 RID: 65648
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_5_Internal_Void_GordoV01_GordoV01_0;

			// Token: 0x04010071 RID: 65649
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0;

			// Token: 0x04010072 RID: 65650
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_7_Internal_Void_TreasurePodV01_TreasurePodV01_0;

			// Token: 0x04010073 RID: 65651
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_8_Internal_Void_State_State_0;

			// Token: 0x04010074 RID: 65652
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_9_Internal_Void_Boolean_Boolean_0;

			// Token: 0x04010075 RID: 65653
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_10_Internal_Void_Int32_Int32_0;

			// Token: 0x04010076 RID: 65654
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_11_Internal_Void_Boolean_Boolean_0;

			// Token: 0x04010077 RID: 65655
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_12_Internal_Void_Boolean_Boolean_0;

			// Token: 0x04010078 RID: 65656
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__41_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0;
		}
	}
}
