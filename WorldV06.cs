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
	// Token: 0x02000B04 RID: 2820
	public class WorldV06 : VersionedPersistedDataSet<WorldV05>
	{
		// Token: 0x0600E83D RID: 59453 RVA: 0x003CBC18 File Offset: 0x003C9E18
		// Note: this type is marked as 'beforefieldinit'.
		static WorldV06()
		{
			Il2CppClassPointerStore<WorldV06>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WorldV06");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV06>.NativeClassPtr);
			WorldV06.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "WorldTime");
			WorldV06.NativeFieldInfoPtr_WorldTimeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "WorldTimeStart");
			WorldV06.NativeFieldInfoPtr_WorldTimeFastForwarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "WorldTimeFastForwarded");
			WorldV06.NativeFieldInfoPtr_EconSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "EconSeed");
			WorldV06.NativeFieldInfoPtr_DailyOfferCreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "DailyOfferCreateTime");
			WorldV06.NativeFieldInfoPtr_LastOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "LastOfferRancherIds");
			WorldV06.NativeFieldInfoPtr_PendingOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "PendingOfferRancherIds");
			WorldV06.NativeFieldInfoPtr_WeatherUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "WeatherUntil");
			WorldV06.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "Weather");
			WorldV06.NativeFieldInfoPtr_EconSaturations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "EconSaturations");
			WorldV06.NativeFieldInfoPtr_PrevDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "PrevDayPlortValues");
			WorldV06.NativeFieldInfoPtr_CurrDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "CurrDayPlortValues");
			WorldV06.NativeFieldInfoPtr_AnimalSpawnerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "AnimalSpawnerTimes");
			WorldV06.NativeFieldInfoPtr_SpawnerTriggerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "SpawnerTriggerTimes");
			WorldV06.NativeFieldInfoPtr_Gordos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "Gordos");
			WorldV06.NativeFieldInfoPtr_ResourceSpawnerWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "ResourceSpawnerWater");
			WorldV06.NativeFieldInfoPtr_PlacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "PlacedGadgets");
			WorldV06.NativeFieldInfoPtr_TreasurePods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "TreasurePods");
			WorldV06.NativeFieldInfoPtr_Switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "Switches");
			WorldV06.NativeFieldInfoPtr_PuzzleSlotsFilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "PuzzleSlotsFilled");
			WorldV06.NativeFieldInfoPtr_PlortDepositorAmounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "PlortDepositorAmounts");
			WorldV06.NativeFieldInfoPtr_OccupiedPhaseSites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "OccupiedPhaseSites");
			WorldV06.NativeFieldInfoPtr_InitialDynamicObjectSpawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "InitialDynamicObjectSpawned");
			WorldV06.NativeFieldInfoPtr_ActiveGingerPatches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "ActiveGingerPatches");
			WorldV06.NativeFieldInfoPtr_ResearchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "ResearchDrones");
			WorldV06.NativeFieldInfoPtr_ResourceNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "ResourceNodes");
			WorldV06.NativeFieldInfoPtr_StabilizingFieldSpawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "StabilizingFieldSpawners");
			WorldV06.NativeFieldInfoPtr_PrismaDisruptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "PrismaDisruptions");
			WorldV06.NativeFieldInfoPtr_PrismaBarriers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "PrismaBarriers");
			WorldV06.NativeFieldInfoPtr_SanctuaryRooms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "SanctuaryRooms");
			WorldV06.NativeFieldInfoPtr_SprinkleCanisters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "SprinkleCanisters");
			WorldV06.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, 100691561);
			WorldV06.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, 100691562);
			WorldV06.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, 100691563);
			WorldV06.NativeMethodInfoPtr__ctor_Public_Void_WorldV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, 100691564);
			WorldV06.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, 100691565);
			WorldV06.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, 100691566);
			WorldV06.NativeMethodInfoPtr_Load_Public_Static_WorldV06_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, 100691567);
			WorldV06.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV06_WorldV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, 100691568);
			WorldV06.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, 100691569);
		}

		// Token: 0x17004A96 RID: 19094
		// (get) Token: 0x0600E83E RID: 59454 RVA: 0x003CBF68 File Offset: 0x003CA168
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 296587, XrefRangeEnd = 296589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV06.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004A97 RID: 19095
		// (get) Token: 0x0600E83F RID: 59455 RVA: 0x003CBFAC File Offset: 0x003CA1AC
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV06.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E840 RID: 59456 RVA: 0x003CBFF4 File Offset: 0x003CA1F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 296597, RefRangeEnd = 296598, XrefRangeStart = 296589, XrefRangeEnd = 296597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV06() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV06>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E841 RID: 59457 RVA: 0x003CC030 File Offset: 0x003CA230
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 296606, RefRangeEnd = 296607, XrefRangeStart = 296598, XrefRangeEnd = 296606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV06(WorldV05 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV06>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.NativeMethodInfoPtr__ctor_Public_Void_WorldV05_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E842 RID: 59458 RVA: 0x003CC07C File Offset: 0x003CA27C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 296607, XrefRangeEnd = 297260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV06.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E843 RID: 59459 RVA: 0x003CC0CC File Offset: 0x003CA2CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 297260, XrefRangeEnd = 297874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV06.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E844 RID: 59460 RVA: 0x003CC11C File Offset: 0x003CA31C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 297886, RefRangeEnd = 297887, XrefRangeStart = 297874, XrefRangeEnd = 297886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WorldV06 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.NativeMethodInfoPtr_Load_Public_Static_WorldV06_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldV06>(intPtr3) : null;
		}

		// Token: 0x0600E845 RID: 59461 RVA: 0x003CC160 File Offset: 0x003CA360
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 298250, RefRangeEnd = 298251, XrefRangeStart = 297887, XrefRangeEnd = 298250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WorldV06 expected, WorldV06 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV06_WorldV06_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E846 RID: 59462 RVA: 0x003CC1A8 File Offset: 0x003CA3A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 298251, XrefRangeEnd = 298309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(WorldV05 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV06.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV05_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E847 RID: 59463 RVA: 0x0007CF4B File Offset: 0x0007B14B
		public WorldV06(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004A77 RID: 19063
		// (get) Token: 0x0600E848 RID: 59464 RVA: 0x003CC1F8 File Offset: 0x003CA3F8
		// (set) Token: 0x0600E849 RID: 59465 RVA: 0x0007CF54 File Offset: 0x0007B154
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17004A78 RID: 19064
		// (get) Token: 0x0600E84A RID: 59466 RVA: 0x003CC220 File Offset: 0x003CA420
		// (set) Token: 0x0600E84B RID: 59467 RVA: 0x0007CF6F File Offset: 0x0007B16F
		public unsafe double WorldTimeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_WorldTimeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_WorldTimeStart)) = value;
			}
		}

		// Token: 0x17004A79 RID: 19065
		// (get) Token: 0x0600E84C RID: 59468 RVA: 0x003CC248 File Offset: 0x003CA448
		// (set) Token: 0x0600E84D RID: 59469 RVA: 0x0007CF8A File Offset: 0x0007B18A
		public unsafe double WorldTimeFastForwarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_WorldTimeFastForwarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_WorldTimeFastForwarded)) = value;
			}
		}

		// Token: 0x17004A7A RID: 19066
		// (get) Token: 0x0600E84E RID: 59470 RVA: 0x003CC270 File Offset: 0x003CA470
		// (set) Token: 0x0600E84F RID: 59471 RVA: 0x0007CFA5 File Offset: 0x0007B1A5
		public unsafe float EconSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_EconSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_EconSeed)) = value;
			}
		}

		// Token: 0x17004A7B RID: 19067
		// (get) Token: 0x0600E850 RID: 59472 RVA: 0x003CC298 File Offset: 0x003CA498
		// (set) Token: 0x0600E851 RID: 59473 RVA: 0x0007CFC0 File Offset: 0x0007B1C0
		public unsafe double DailyOfferCreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_DailyOfferCreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_DailyOfferCreateTime)) = value;
			}
		}

		// Token: 0x17004A7C RID: 19068
		// (get) Token: 0x0600E852 RID: 59474 RVA: 0x003CC2C0 File Offset: 0x003CA4C0
		// (set) Token: 0x0600E853 RID: 59475 RVA: 0x0007CFDB File Offset: 0x0007B1DB
		public unsafe List<string> LastOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_LastOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_LastOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A7D RID: 19069
		// (get) Token: 0x0600E854 RID: 59476 RVA: 0x003CC2F0 File Offset: 0x003CA4F0
		// (set) Token: 0x0600E855 RID: 59477 RVA: 0x0007CFFA File Offset: 0x0007B1FA
		public unsafe List<string> PendingOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PendingOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PendingOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A7E RID: 19070
		// (get) Token: 0x0600E856 RID: 59478 RVA: 0x003CC320 File Offset: 0x003CA520
		// (set) Token: 0x0600E857 RID: 59479 RVA: 0x0007D019 File Offset: 0x0007B219
		public unsafe double WeatherUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_WeatherUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_WeatherUntil)) = value;
			}
		}

		// Token: 0x17004A7F RID: 19071
		// (get) Token: 0x0600E858 RID: 59480 RVA: 0x003CC348 File Offset: 0x003CA548
		// (set) Token: 0x0600E859 RID: 59481 RVA: 0x0007D034 File Offset: 0x0007B234
		public unsafe AmbianceDirector.Weather Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_Weather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_Weather)) = value;
			}
		}

		// Token: 0x17004A80 RID: 19072
		// (get) Token: 0x0600E85A RID: 59482 RVA: 0x003CC370 File Offset: 0x003CA570
		// (set) Token: 0x0600E85B RID: 59483 RVA: 0x0007D04F File Offset: 0x0007B24F
		public unsafe Dictionary<int, float> EconSaturations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_EconSaturations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_EconSaturations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A81 RID: 19073
		// (get) Token: 0x0600E85C RID: 59484 RVA: 0x003CC3A0 File Offset: 0x003CA5A0
		// (set) Token: 0x0600E85D RID: 59485 RVA: 0x0007D06E File Offset: 0x0007B26E
		public unsafe Dictionary<int, float> PrevDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PrevDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PrevDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A82 RID: 19074
		// (get) Token: 0x0600E85E RID: 59486 RVA: 0x003CC3D0 File Offset: 0x003CA5D0
		// (set) Token: 0x0600E85F RID: 59487 RVA: 0x0007D08D File Offset: 0x0007B28D
		public unsafe Dictionary<int, float> CurrDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_CurrDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_CurrDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A83 RID: 19075
		// (get) Token: 0x0600E860 RID: 59488 RVA: 0x003CC400 File Offset: 0x003CA600
		// (set) Token: 0x0600E861 RID: 59489 RVA: 0x0007D0AC File Offset: 0x0007B2AC
		public unsafe Dictionary<Vector3V01, double> AnimalSpawnerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_AnimalSpawnerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_AnimalSpawnerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A84 RID: 19076
		// (get) Token: 0x0600E862 RID: 59490 RVA: 0x003CC430 File Offset: 0x003CA630
		// (set) Token: 0x0600E863 RID: 59491 RVA: 0x0007D0CB File Offset: 0x0007B2CB
		public unsafe Dictionary<Vector3V01, double> SpawnerTriggerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_SpawnerTriggerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_SpawnerTriggerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A85 RID: 19077
		// (get) Token: 0x0600E864 RID: 59492 RVA: 0x003CC460 File Offset: 0x003CA660
		// (set) Token: 0x0600E865 RID: 59493 RVA: 0x0007D0EA File Offset: 0x0007B2EA
		public unsafe Dictionary<string, GordoV01> Gordos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_Gordos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_Gordos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A86 RID: 19078
		// (get) Token: 0x0600E866 RID: 59494 RVA: 0x003CC490 File Offset: 0x003CA690
		// (set) Token: 0x0600E867 RID: 59495 RVA: 0x0007D109 File Offset: 0x0007B309
		public unsafe Dictionary<Vector3V01, ResourceWaterV01> ResourceSpawnerWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_ResourceSpawnerWater);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, ResourceWaterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_ResourceSpawnerWater), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A87 RID: 19079
		// (get) Token: 0x0600E868 RID: 59496 RVA: 0x003CC4C0 File Offset: 0x003CA6C0
		// (set) Token: 0x0600E869 RID: 59497 RVA: 0x0007D128 File Offset: 0x0007B328
		public unsafe List<PlacedGadgetV07> PlacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PlacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PlacedGadgetV07>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PlacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A88 RID: 19080
		// (get) Token: 0x0600E86A RID: 59498 RVA: 0x003CC4F0 File Offset: 0x003CA6F0
		// (set) Token: 0x0600E86B RID: 59499 RVA: 0x0007D147 File Offset: 0x0007B347
		public unsafe Dictionary<string, TreasurePodV01> TreasurePods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_TreasurePods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_TreasurePods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A89 RID: 19081
		// (get) Token: 0x0600E86C RID: 59500 RVA: 0x003CC520 File Offset: 0x003CA720
		// (set) Token: 0x0600E86D RID: 59501 RVA: 0x0007D166 File Offset: 0x0007B366
		public unsafe Dictionary<string, SwitchHandler.State> Switches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_Switches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SwitchHandler.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_Switches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A8A RID: 19082
		// (get) Token: 0x0600E86E RID: 59502 RVA: 0x003CC550 File Offset: 0x003CA750
		// (set) Token: 0x0600E86F RID: 59503 RVA: 0x0007D185 File Offset: 0x0007B385
		public unsafe Dictionary<string, bool> PuzzleSlotsFilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PuzzleSlotsFilled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PuzzleSlotsFilled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A8B RID: 19083
		// (get) Token: 0x0600E870 RID: 59504 RVA: 0x003CC580 File Offset: 0x003CA780
		// (set) Token: 0x0600E871 RID: 59505 RVA: 0x0007D1A4 File Offset: 0x0007B3A4
		public unsafe Dictionary<string, int> PlortDepositorAmounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PlortDepositorAmounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PlortDepositorAmounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A8C RID: 19084
		// (get) Token: 0x0600E872 RID: 59506 RVA: 0x003CC5B0 File Offset: 0x003CA7B0
		// (set) Token: 0x0600E873 RID: 59507 RVA: 0x0007D1C3 File Offset: 0x0007B3C3
		public unsafe Dictionary<string, bool> OccupiedPhaseSites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_OccupiedPhaseSites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_OccupiedPhaseSites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A8D RID: 19085
		// (get) Token: 0x0600E874 RID: 59508 RVA: 0x003CC5E0 File Offset: 0x003CA7E0
		// (set) Token: 0x0600E875 RID: 59509 RVA: 0x0007D1E2 File Offset: 0x0007B3E2
		public unsafe Dictionary<string, bool> InitialDynamicObjectSpawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_InitialDynamicObjectSpawned);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_InitialDynamicObjectSpawned), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A8E RID: 19086
		// (get) Token: 0x0600E876 RID: 59510 RVA: 0x003CC610 File Offset: 0x003CA810
		// (set) Token: 0x0600E877 RID: 59511 RVA: 0x0007D201 File Offset: 0x0007B401
		public unsafe List<string> ActiveGingerPatches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_ActiveGingerPatches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_ActiveGingerPatches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A8F RID: 19087
		// (get) Token: 0x0600E878 RID: 59512 RVA: 0x003CC640 File Offset: 0x003CA840
		// (set) Token: 0x0600E879 RID: 59513 RVA: 0x0007D220 File Offset: 0x0007B420
		public unsafe Dictionary<string, ResearchDroneV01> ResearchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_ResearchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_ResearchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A90 RID: 19088
		// (get) Token: 0x0600E87A RID: 59514 RVA: 0x003CC670 File Offset: 0x003CA870
		// (set) Token: 0x0600E87B RID: 59515 RVA: 0x0007D23F File Offset: 0x0007B43F
		public unsafe Dictionary<string, ResourceNodeV01> ResourceNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_ResourceNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceNodeV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_ResourceNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A91 RID: 19089
		// (get) Token: 0x0600E87C RID: 59516 RVA: 0x003CC6A0 File Offset: 0x003CA8A0
		// (set) Token: 0x0600E87D RID: 59517 RVA: 0x0007D25E File Offset: 0x0007B45E
		public unsafe Dictionary<string, StabilizingFieldSpawnerV01> StabilizingFieldSpawners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_StabilizingFieldSpawners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StabilizingFieldSpawnerV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_StabilizingFieldSpawners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A92 RID: 19090
		// (get) Token: 0x0600E87E RID: 59518 RVA: 0x003CC6D0 File Offset: 0x003CA8D0
		// (set) Token: 0x0600E87F RID: 59519 RVA: 0x0007D27D File Offset: 0x0007B47D
		public unsafe PrismaDisruptionsV01 PrismaDisruptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PrismaDisruptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PrismaDisruptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A93 RID: 19091
		// (get) Token: 0x0600E880 RID: 59520 RVA: 0x003CC700 File Offset: 0x003CA900
		// (set) Token: 0x0600E881 RID: 59521 RVA: 0x0007D29C File Offset: 0x0007B49C
		public unsafe Dictionary<string, PrismaBarrierV01> PrismaBarriers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PrismaBarriers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PrismaBarrierV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_PrismaBarriers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A94 RID: 19092
		// (get) Token: 0x0600E882 RID: 59522 RVA: 0x003CC730 File Offset: 0x003CA930
		// (set) Token: 0x0600E883 RID: 59523 RVA: 0x0007D2BB File Offset: 0x0007B4BB
		public unsafe Dictionary<string, SanctuaryRoomV01> SanctuaryRooms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_SanctuaryRooms);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SanctuaryRoomV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_SanctuaryRooms), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A95 RID: 19093
		// (get) Token: 0x0600E884 RID: 59524 RVA: 0x003CC760 File Offset: 0x003CA960
		// (set) Token: 0x0600E885 RID: 59525 RVA: 0x0007D2DA File Offset: 0x0007B4DA
		public unsafe Dictionary<string, SprinkleCanisterV01> SprinkleCanisters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_SprinkleCanisters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SprinkleCanisterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV06.NativeFieldInfoPtr_SprinkleCanisters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040096D0 RID: 38608
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x040096D1 RID: 38609
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeStart;

		// Token: 0x040096D2 RID: 38610
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeFastForwarded;

		// Token: 0x040096D3 RID: 38611
		private static readonly IntPtr NativeFieldInfoPtr_EconSeed;

		// Token: 0x040096D4 RID: 38612
		private static readonly IntPtr NativeFieldInfoPtr_DailyOfferCreateTime;

		// Token: 0x040096D5 RID: 38613
		private static readonly IntPtr NativeFieldInfoPtr_LastOfferRancherIds;

		// Token: 0x040096D6 RID: 38614
		private static readonly IntPtr NativeFieldInfoPtr_PendingOfferRancherIds;

		// Token: 0x040096D7 RID: 38615
		private static readonly IntPtr NativeFieldInfoPtr_WeatherUntil;

		// Token: 0x040096D8 RID: 38616
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x040096D9 RID: 38617
		private static readonly IntPtr NativeFieldInfoPtr_EconSaturations;

		// Token: 0x040096DA RID: 38618
		private static readonly IntPtr NativeFieldInfoPtr_PrevDayPlortValues;

		// Token: 0x040096DB RID: 38619
		private static readonly IntPtr NativeFieldInfoPtr_CurrDayPlortValues;

		// Token: 0x040096DC RID: 38620
		private static readonly IntPtr NativeFieldInfoPtr_AnimalSpawnerTimes;

		// Token: 0x040096DD RID: 38621
		private static readonly IntPtr NativeFieldInfoPtr_SpawnerTriggerTimes;

		// Token: 0x040096DE RID: 38622
		private static readonly IntPtr NativeFieldInfoPtr_Gordos;

		// Token: 0x040096DF RID: 38623
		private static readonly IntPtr NativeFieldInfoPtr_ResourceSpawnerWater;

		// Token: 0x040096E0 RID: 38624
		private static readonly IntPtr NativeFieldInfoPtr_PlacedGadgets;

		// Token: 0x040096E1 RID: 38625
		private static readonly IntPtr NativeFieldInfoPtr_TreasurePods;

		// Token: 0x040096E2 RID: 38626
		private static readonly IntPtr NativeFieldInfoPtr_Switches;

		// Token: 0x040096E3 RID: 38627
		private static readonly IntPtr NativeFieldInfoPtr_PuzzleSlotsFilled;

		// Token: 0x040096E4 RID: 38628
		private static readonly IntPtr NativeFieldInfoPtr_PlortDepositorAmounts;

		// Token: 0x040096E5 RID: 38629
		private static readonly IntPtr NativeFieldInfoPtr_OccupiedPhaseSites;

		// Token: 0x040096E6 RID: 38630
		private static readonly IntPtr NativeFieldInfoPtr_InitialDynamicObjectSpawned;

		// Token: 0x040096E7 RID: 38631
		private static readonly IntPtr NativeFieldInfoPtr_ActiveGingerPatches;

		// Token: 0x040096E8 RID: 38632
		private static readonly IntPtr NativeFieldInfoPtr_ResearchDrones;

		// Token: 0x040096E9 RID: 38633
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodes;

		// Token: 0x040096EA RID: 38634
		private static readonly IntPtr NativeFieldInfoPtr_StabilizingFieldSpawners;

		// Token: 0x040096EB RID: 38635
		private static readonly IntPtr NativeFieldInfoPtr_PrismaDisruptions;

		// Token: 0x040096EC RID: 38636
		private static readonly IntPtr NativeFieldInfoPtr_PrismaBarriers;

		// Token: 0x040096ED RID: 38637
		private static readonly IntPtr NativeFieldInfoPtr_SanctuaryRooms;

		// Token: 0x040096EE RID: 38638
		private static readonly IntPtr NativeFieldInfoPtr_SprinkleCanisters;

		// Token: 0x040096EF RID: 38639
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040096F0 RID: 38640
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040096F1 RID: 38641
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040096F2 RID: 38642
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WorldV05_0;

		// Token: 0x040096F3 RID: 38643
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040096F4 RID: 38644
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040096F5 RID: 38645
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WorldV06_BinaryReader_0;

		// Token: 0x040096F6 RID: 38646
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV06_WorldV06_0;

		// Token: 0x040096F7 RID: 38647
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV05_0;

		// Token: 0x02001709 RID: 5897
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.WorldV06+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018A38 RID: 100920 RVA: 0x005C73D0 File Offset: 0x005C55D0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldV06>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr);
				WorldV06.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9");
				WorldV06.__c.NativeFieldInfoPtr___9__37_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_0");
				WorldV06.__c.NativeFieldInfoPtr___9__37_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_1");
				WorldV06.__c.NativeFieldInfoPtr___9__37_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_2");
				WorldV06.__c.NativeFieldInfoPtr___9__37_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_3");
				WorldV06.__c.NativeFieldInfoPtr___9__37_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_4");
				WorldV06.__c.NativeFieldInfoPtr___9__37_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_5");
				WorldV06.__c.NativeFieldInfoPtr___9__37_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_6");
				WorldV06.__c.NativeFieldInfoPtr___9__37_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_7");
				WorldV06.__c.NativeFieldInfoPtr___9__37_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_8");
				WorldV06.__c.NativeFieldInfoPtr___9__37_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_9");
				WorldV06.__c.NativeFieldInfoPtr___9__37_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_10");
				WorldV06.__c.NativeFieldInfoPtr___9__37_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_11");
				WorldV06.__c.NativeFieldInfoPtr___9__37_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_12");
				WorldV06.__c.NativeFieldInfoPtr___9__37_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_13");
				WorldV06.__c.NativeFieldInfoPtr___9__37_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_14");
				WorldV06.__c.NativeFieldInfoPtr___9__37_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_15");
				WorldV06.__c.NativeFieldInfoPtr___9__37_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_16");
				WorldV06.__c.NativeFieldInfoPtr___9__37_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_17");
				WorldV06.__c.NativeFieldInfoPtr___9__37_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_18");
				WorldV06.__c.NativeFieldInfoPtr___9__37_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_19");
				WorldV06.__c.NativeFieldInfoPtr___9__37_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_20");
				WorldV06.__c.NativeFieldInfoPtr___9__37_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_21");
				WorldV06.__c.NativeFieldInfoPtr___9__37_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_22");
				WorldV06.__c.NativeFieldInfoPtr___9__37_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_23");
				WorldV06.__c.NativeFieldInfoPtr___9__37_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_24");
				WorldV06.__c.NativeFieldInfoPtr___9__37_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_25");
				WorldV06.__c.NativeFieldInfoPtr___9__37_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_26");
				WorldV06.__c.NativeFieldInfoPtr___9__37_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_27");
				WorldV06.__c.NativeFieldInfoPtr___9__37_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_28");
				WorldV06.__c.NativeFieldInfoPtr___9__37_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_29");
				WorldV06.__c.NativeFieldInfoPtr___9__37_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_30");
				WorldV06.__c.NativeFieldInfoPtr___9__37_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_31");
				WorldV06.__c.NativeFieldInfoPtr___9__37_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_32");
				WorldV06.__c.NativeFieldInfoPtr___9__37_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_33");
				WorldV06.__c.NativeFieldInfoPtr___9__37_34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_34");
				WorldV06.__c.NativeFieldInfoPtr___9__37_35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_35");
				WorldV06.__c.NativeFieldInfoPtr___9__37_36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_36");
				WorldV06.__c.NativeFieldInfoPtr___9__37_37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_37");
				WorldV06.__c.NativeFieldInfoPtr___9__37_38 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_38");
				WorldV06.__c.NativeFieldInfoPtr___9__37_39 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_39");
				WorldV06.__c.NativeFieldInfoPtr___9__37_40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_40");
				WorldV06.__c.NativeFieldInfoPtr___9__37_41 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__37_41");
				WorldV06.__c.NativeFieldInfoPtr___9__38_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_0");
				WorldV06.__c.NativeFieldInfoPtr___9__38_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_1");
				WorldV06.__c.NativeFieldInfoPtr___9__38_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_2");
				WorldV06.__c.NativeFieldInfoPtr___9__38_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_3");
				WorldV06.__c.NativeFieldInfoPtr___9__38_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_4");
				WorldV06.__c.NativeFieldInfoPtr___9__38_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_5");
				WorldV06.__c.NativeFieldInfoPtr___9__38_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_6");
				WorldV06.__c.NativeFieldInfoPtr___9__38_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_7");
				WorldV06.__c.NativeFieldInfoPtr___9__38_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_8");
				WorldV06.__c.NativeFieldInfoPtr___9__38_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_9");
				WorldV06.__c.NativeFieldInfoPtr___9__38_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_10");
				WorldV06.__c.NativeFieldInfoPtr___9__38_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_11");
				WorldV06.__c.NativeFieldInfoPtr___9__38_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_12");
				WorldV06.__c.NativeFieldInfoPtr___9__38_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_13");
				WorldV06.__c.NativeFieldInfoPtr___9__38_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_14");
				WorldV06.__c.NativeFieldInfoPtr___9__38_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_15");
				WorldV06.__c.NativeFieldInfoPtr___9__38_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_16");
				WorldV06.__c.NativeFieldInfoPtr___9__38_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_17");
				WorldV06.__c.NativeFieldInfoPtr___9__38_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_18");
				WorldV06.__c.NativeFieldInfoPtr___9__38_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_19");
				WorldV06.__c.NativeFieldInfoPtr___9__38_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_20");
				WorldV06.__c.NativeFieldInfoPtr___9__38_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_21");
				WorldV06.__c.NativeFieldInfoPtr___9__38_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_22");
				WorldV06.__c.NativeFieldInfoPtr___9__38_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_23");
				WorldV06.__c.NativeFieldInfoPtr___9__38_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_24");
				WorldV06.__c.NativeFieldInfoPtr___9__38_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_25");
				WorldV06.__c.NativeFieldInfoPtr___9__38_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_26");
				WorldV06.__c.NativeFieldInfoPtr___9__38_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_27");
				WorldV06.__c.NativeFieldInfoPtr___9__38_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_28");
				WorldV06.__c.NativeFieldInfoPtr___9__38_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_29");
				WorldV06.__c.NativeFieldInfoPtr___9__38_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_30");
				WorldV06.__c.NativeFieldInfoPtr___9__38_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_31");
				WorldV06.__c.NativeFieldInfoPtr___9__38_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_32");
				WorldV06.__c.NativeFieldInfoPtr___9__38_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_33");
				WorldV06.__c.NativeFieldInfoPtr___9__38_34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_34");
				WorldV06.__c.NativeFieldInfoPtr___9__38_35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_35");
				WorldV06.__c.NativeFieldInfoPtr___9__38_36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_36");
				WorldV06.__c.NativeFieldInfoPtr___9__38_37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_37");
				WorldV06.__c.NativeFieldInfoPtr___9__38_38 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_38");
				WorldV06.__c.NativeFieldInfoPtr___9__38_39 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_39");
				WorldV06.__c.NativeFieldInfoPtr___9__38_40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__38_40");
				WorldV06.__c.NativeFieldInfoPtr___9__40_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_0");
				WorldV06.__c.NativeFieldInfoPtr___9__40_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_1");
				WorldV06.__c.NativeFieldInfoPtr___9__40_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_2");
				WorldV06.__c.NativeFieldInfoPtr___9__40_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_3");
				WorldV06.__c.NativeFieldInfoPtr___9__40_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_4");
				WorldV06.__c.NativeFieldInfoPtr___9__40_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_5");
				WorldV06.__c.NativeFieldInfoPtr___9__40_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_6");
				WorldV06.__c.NativeFieldInfoPtr___9__40_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_7");
				WorldV06.__c.NativeFieldInfoPtr___9__40_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_8");
				WorldV06.__c.NativeFieldInfoPtr___9__40_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_9");
				WorldV06.__c.NativeFieldInfoPtr___9__40_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_10");
				WorldV06.__c.NativeFieldInfoPtr___9__40_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_11");
				WorldV06.__c.NativeFieldInfoPtr___9__40_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_12");
				WorldV06.__c.NativeFieldInfoPtr___9__40_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__40_13");
				WorldV06.__c.NativeFieldInfoPtr___9__41_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, "<>9__41_0");
				WorldV06.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691571);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691572);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691573);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691574);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_3_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691575);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691576);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_5_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691577);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_6_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691578);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_7_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691579);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_8_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691580);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_9_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691581);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_10_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691582);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_11_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691583);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_12_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691584);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_13_Internal_GordoV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691585);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_14_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691586);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_15_Internal_ResourceWaterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691587);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_16_Internal_PlacedGadgetV07_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691588);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_17_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691589);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_18_Internal_TreasurePodV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691590);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_19_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691591);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_20_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691592);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_21_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691593);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_22_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691594);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_23_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691595);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_24_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691596);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_25_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691597);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_26_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691598);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_27_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691599);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_28_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691600);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_29_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691601);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_30_Internal_ResearchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691602);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_31_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691603);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_32_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691604);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_33_Internal_ResourceNodeV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691605);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_34_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691606);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691607);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_36_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691608);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_37_Internal_PrismaBarrierV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691609);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_38_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691610);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_39_Internal_SanctuaryRoomV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691611);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_40_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691612);
				WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_41_Internal_SprinkleCanisterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691613);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691614);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691615);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691616);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_3_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691617);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691618);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_5_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691619);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_6_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691620);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_7_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691621);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_8_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691622);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_9_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691623);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_10_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691624);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_11_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691625);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_12_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691626);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_13_Internal_Void_BinaryWriter_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691627);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_14_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691628);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_15_Internal_Void_BinaryWriter_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691629);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_16_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691630);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_17_Internal_Void_BinaryWriter_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691631);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_18_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691632);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_19_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691633);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_20_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691634);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_21_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691635);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_22_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691636);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_23_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691637);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_24_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691638);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_25_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691639);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_26_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691640);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_27_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691641);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_28_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691642);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_29_Internal_Void_BinaryWriter_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691643);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_30_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691644);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_31_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691645);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_32_Internal_Void_BinaryWriter_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691646);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_33_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691647);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691648);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_35_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691649);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691650);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_37_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691651);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_38_Internal_Void_BinaryWriter_SanctuaryRoomV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691652);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_39_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691653);
				WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691654);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_0_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691655);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_1_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691656);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_2_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691657);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691658);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_4_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691659);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_5_Internal_Void_GordoV01_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691660);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691661);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_7_Internal_Void_TreasurePodV01_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691662);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_8_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691663);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_9_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691664);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_10_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691665);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_11_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691666);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_12_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691667);
				WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691668);
				WorldV06.__c.NativeMethodInfoPtr__UpgradeFrom_b__41_0_Internal_PlacedGadgetV07_PlacedGadgetV06_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr, 100691669);
			}

			// Token: 0x06018A39 RID: 100921 RVA: 0x005C8374 File Offset: 0x005C6574
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV06.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A3A RID: 100922 RVA: 0x005C83B0 File Offset: 0x005C65B0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A3B RID: 100923 RVA: 0x005C83F8 File Offset: 0x005C65F8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A3C RID: 100924 RVA: 0x005C8440 File Offset: 0x005C6640
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__37_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A3D RID: 100925 RVA: 0x005C8490 File Offset: 0x005C6690
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__37_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_3_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A3E RID: 100926 RVA: 0x005C84E0 File Offset: 0x005C66E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__37_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A3F RID: 100927 RVA: 0x005C8530 File Offset: 0x005C6730
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__37_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_5_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A40 RID: 100928 RVA: 0x005C8580 File Offset: 0x005C6780
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__37_6(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_6_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A41 RID: 100929 RVA: 0x005C85D0 File Offset: 0x005C67D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__37_7(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_7_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A42 RID: 100930 RVA: 0x005C8620 File Offset: 0x005C6820
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__37_8(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_8_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018A43 RID: 100931 RVA: 0x005C8670 File Offset: 0x005C6870
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__37_9(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_9_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A44 RID: 100932 RVA: 0x005C86C0 File Offset: 0x005C68C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__37_10(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_10_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018A45 RID: 100933 RVA: 0x005C8710 File Offset: 0x005C6910
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__37_11(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_11_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A46 RID: 100934 RVA: 0x005C8760 File Offset: 0x005C6960
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_12(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_12_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A47 RID: 100935 RVA: 0x005C87A8 File Offset: 0x005C69A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GordoV01 _LoadData_b__37_13(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_13_Internal_GordoV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoV01>(intPtr3) : null;
			}

			// Token: 0x06018A48 RID: 100936 RVA: 0x005C87F8 File Offset: 0x005C69F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__37_14(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_14_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018A49 RID: 100937 RVA: 0x005C8848 File Offset: 0x005C6A48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceWaterV01 _LoadData_b__37_15(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_15_Internal_ResourceWaterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceWaterV01>(intPtr3) : null;
			}

			// Token: 0x06018A4A RID: 100938 RVA: 0x005C8898 File Offset: 0x005C6A98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 296580, XrefRangeEnd = 296581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV07 _LoadData_b__37_16(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_16_Internal_PlacedGadgetV07_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV07>(intPtr3) : null;
			}

			// Token: 0x06018A4B RID: 100939 RVA: 0x005C88E8 File Offset: 0x005C6AE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_17(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_17_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A4C RID: 100940 RVA: 0x005C8930 File Offset: 0x005C6B30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreasurePodV01 _LoadData_b__37_18(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_18_Internal_TreasurePodV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodV01>(intPtr3) : null;
			}

			// Token: 0x06018A4D RID: 100941 RVA: 0x005C8980 File Offset: 0x005C6B80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_19(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_19_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A4E RID: 100942 RVA: 0x005C89C8 File Offset: 0x005C6BC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SwitchHandler.State _LoadData_b__37_20(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_20_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A4F RID: 100943 RVA: 0x005C8A18 File Offset: 0x005C6C18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_21(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_21_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A50 RID: 100944 RVA: 0x005C8A60 File Offset: 0x005C6C60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__37_22(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_22_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A51 RID: 100945 RVA: 0x005C8AB0 File Offset: 0x005C6CB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_23(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_23_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A52 RID: 100946 RVA: 0x005C8AF8 File Offset: 0x005C6CF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__37_24(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_24_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A53 RID: 100947 RVA: 0x005C8B48 File Offset: 0x005C6D48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_25(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_25_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A54 RID: 100948 RVA: 0x005C8B90 File Offset: 0x005C6D90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__37_26(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_26_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A55 RID: 100949 RVA: 0x005C8BE0 File Offset: 0x005C6DE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_27(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_27_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A56 RID: 100950 RVA: 0x005C8C28 File Offset: 0x005C6E28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__37_28(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_28_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018A57 RID: 100951 RVA: 0x005C8C78 File Offset: 0x005C6E78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_29(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_29_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A58 RID: 100952 RVA: 0x005C8CC0 File Offset: 0x005C6EC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResearchDroneV01 _LoadData_b__37_30(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_30_Internal_ResearchDroneV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneV01>(intPtr3) : null;
			}

			// Token: 0x06018A59 RID: 100953 RVA: 0x005C8D10 File Offset: 0x005C6F10
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_31(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_31_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A5A RID: 100954 RVA: 0x005C8D58 File Offset: 0x005C6F58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_32(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_32_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A5B RID: 100955 RVA: 0x005C8DA0 File Offset: 0x005C6FA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceNodeV01 _LoadData_b__37_33(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_33_Internal_ResourceNodeV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr3) : null;
			}

			// Token: 0x06018A5C RID: 100956 RVA: 0x005C8DF0 File Offset: 0x005C6FF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_34(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_34_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A5D RID: 100957 RVA: 0x005C8E38 File Offset: 0x005C7038
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StabilizingFieldSpawnerV01 _LoadData_b__37_35(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StabilizingFieldSpawnerV01>(intPtr3) : null;
			}

			// Token: 0x06018A5E RID: 100958 RVA: 0x005C8E88 File Offset: 0x005C7088
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_36(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_36_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A5F RID: 100959 RVA: 0x005C8ED0 File Offset: 0x005C70D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PrismaBarrierV01 _LoadData_b__37_37(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_37_Internal_PrismaBarrierV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaBarrierV01>(intPtr3) : null;
			}

			// Token: 0x06018A60 RID: 100960 RVA: 0x005C8F20 File Offset: 0x005C7120
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_38(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_38_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A61 RID: 100961 RVA: 0x005C8F68 File Offset: 0x005C7168
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 296581, XrefRangeEnd = 296582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SanctuaryRoomV01 _LoadData_b__37_39(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_39_Internal_SanctuaryRoomV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomV01>(intPtr3) : null;
			}

			// Token: 0x06018A62 RID: 100962 RVA: 0x005C8FB8 File Offset: 0x005C71B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__37_40(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_40_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A63 RID: 100963 RVA: 0x005C9000 File Offset: 0x005C7200
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 296582, XrefRangeEnd = 296583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SprinkleCanisterV01 _LoadData_b__37_41(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__LoadData_b__37_41_Internal_SprinkleCanisterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SprinkleCanisterV01>(intPtr3) : null;
			}

			// Token: 0x06018A64 RID: 100964 RVA: 0x005C9050 File Offset: 0x005C7250
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__38_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A65 RID: 100965 RVA: 0x005C9098 File Offset: 0x005C7298
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__38_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A66 RID: 100966 RVA: 0x005C90E0 File Offset: 0x005C72E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A67 RID: 100967 RVA: 0x005C9130 File Offset: 0x005C7330
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_3(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_3_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A68 RID: 100968 RVA: 0x005C9180 File Offset: 0x005C7380
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_4(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A69 RID: 100969 RVA: 0x005C91D0 File Offset: 0x005C73D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_5(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_5_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A6A RID: 100970 RVA: 0x005C9220 File Offset: 0x005C7420
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_6(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_6_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A6B RID: 100971 RVA: 0x005C9270 File Offset: 0x005C7470
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_7(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_7_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A6C RID: 100972 RVA: 0x005C92C0 File Offset: 0x005C74C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_8(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_8_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A6D RID: 100973 RVA: 0x005C9314 File Offset: 0x005C7514
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_9(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_9_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A6E RID: 100974 RVA: 0x005C9364 File Offset: 0x005C7564
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_10(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_10_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A6F RID: 100975 RVA: 0x005C93B8 File Offset: 0x005C75B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_11(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_11_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A70 RID: 100976 RVA: 0x005C9408 File Offset: 0x005C7608
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_12(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_12_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A71 RID: 100977 RVA: 0x005C945C File Offset: 0x005C765C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_13(BinaryWriter w, GordoV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_13_Internal_Void_BinaryWriter_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A72 RID: 100978 RVA: 0x005C94B0 File Offset: 0x005C76B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_14(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_14_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A73 RID: 100979 RVA: 0x005C9504 File Offset: 0x005C7704
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_15(BinaryWriter w, ResourceWaterV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_15_Internal_Void_BinaryWriter_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A74 RID: 100980 RVA: 0x005C9558 File Offset: 0x005C7758
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_16(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_16_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A75 RID: 100981 RVA: 0x005C95AC File Offset: 0x005C77AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_17(BinaryWriter w, TreasurePodV01 tp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_17_Internal_Void_BinaryWriter_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A76 RID: 100982 RVA: 0x005C9600 File Offset: 0x005C7800
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_18(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_18_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A77 RID: 100983 RVA: 0x005C9654 File Offset: 0x005C7854
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_19(BinaryWriter w, SwitchHandler.State val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_19_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A78 RID: 100984 RVA: 0x005C96A4 File Offset: 0x005C78A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_20(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_20_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A79 RID: 100985 RVA: 0x005C96F8 File Offset: 0x005C78F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_21(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_21_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A7A RID: 100986 RVA: 0x005C9748 File Offset: 0x005C7948
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_22(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_22_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A7B RID: 100987 RVA: 0x005C979C File Offset: 0x005C799C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_23(BinaryWriter w, int val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_23_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A7C RID: 100988 RVA: 0x005C97EC File Offset: 0x005C79EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_24(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_24_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A7D RID: 100989 RVA: 0x005C9840 File Offset: 0x005C7A40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_25(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_25_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A7E RID: 100990 RVA: 0x005C9890 File Offset: 0x005C7A90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_26(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_26_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A7F RID: 100991 RVA: 0x005C98E4 File Offset: 0x005C7AE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_27(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_27_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A80 RID: 100992 RVA: 0x005C9934 File Offset: 0x005C7B34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_28(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_28_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A81 RID: 100993 RVA: 0x005C9988 File Offset: 0x005C7B88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_29(BinaryWriter w, ResearchDroneV01 drone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drone);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_29_Internal_Void_BinaryWriter_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A82 RID: 100994 RVA: 0x005C99DC File Offset: 0x005C7BDC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__38_30(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_30_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018A83 RID: 100995 RVA: 0x005C9A24 File Offset: 0x005C7C24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_31(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_31_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A84 RID: 100996 RVA: 0x005C9A78 File Offset: 0x005C7C78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_32(BinaryWriter w, ResourceNodeV01 node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_32_Internal_Void_BinaryWriter_ResourceNodeV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A85 RID: 100997 RVA: 0x005C9ACC File Offset: 0x005C7CCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_33(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_33_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A86 RID: 100998 RVA: 0x005C9B20 File Offset: 0x005C7D20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_34(BinaryWriter w, StabilizingFieldSpawnerV01 spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A87 RID: 100999 RVA: 0x005C9B74 File Offset: 0x005C7D74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_35(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_35_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A88 RID: 101000 RVA: 0x005C9BC8 File Offset: 0x005C7DC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_36(BinaryWriter w, PrismaBarrierV01 spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A89 RID: 101001 RVA: 0x005C9C1C File Offset: 0x005C7E1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_37(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_37_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A8A RID: 101002 RVA: 0x005C9C70 File Offset: 0x005C7E70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_38(BinaryWriter w, SanctuaryRoomV01 room)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(room);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_38_Internal_Void_BinaryWriter_SanctuaryRoomV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A8B RID: 101003 RVA: 0x005C9CC4 File Offset: 0x005C7EC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_39(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_39_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A8C RID: 101004 RVA: 0x005C9D18 File Offset: 0x005C7F18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__38_40(BinaryWriter w, SprinkleCanisterV01 room)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(room);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__WriteData_b__38_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A8D RID: 101005 RVA: 0x005C9D6C File Offset: 0x005C7F6C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_0(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_0_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A8E RID: 101006 RVA: 0x005C9DB8 File Offset: 0x005C7FB8
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_1(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_1_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A8F RID: 101007 RVA: 0x005C9E04 File Offset: 0x005C8004
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_2(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_2_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A90 RID: 101008 RVA: 0x005C9E50 File Offset: 0x005C8050
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A91 RID: 101009 RVA: 0x005C9E9C File Offset: 0x005C809C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_4(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_4_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A92 RID: 101010 RVA: 0x005C9EE8 File Offset: 0x005C80E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_5(GordoV01 e, GordoV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_5_Internal_Void_GordoV01_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A93 RID: 101011 RVA: 0x005C9F3C File Offset: 0x005C813C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_6(ResourceWaterV01 e, ResourceWaterV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A94 RID: 101012 RVA: 0x005C9F90 File Offset: 0x005C8190
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_7(TreasurePodV01 e, TreasurePodV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_7_Internal_Void_TreasurePodV01_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A95 RID: 101013 RVA: 0x005C9FE4 File Offset: 0x005C81E4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_8(SwitchHandler.State e, SwitchHandler.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_8_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A96 RID: 101014 RVA: 0x005CA030 File Offset: 0x005C8230
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_9(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_9_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A97 RID: 101015 RVA: 0x005CA07C File Offset: 0x005C827C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_10(int e, int a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_10_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A98 RID: 101016 RVA: 0x005CA0C8 File Offset: 0x005C82C8
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_11(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_11_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A99 RID: 101017 RVA: 0x005CA114 File Offset: 0x005C8314
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_12(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_12_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A9A RID: 101018 RVA: 0x005CA160 File Offset: 0x005C8360
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__40_13(ResearchDroneV01 droneExpected, ResearchDroneV01 droneActual)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneExpected);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneActual);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__AssertAreEqual_b__40_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018A9B RID: 101019 RVA: 0x005CA1B4 File Offset: 0x005C83B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 296583, XrefRangeEnd = 296587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV07 _UpgradeFrom_b__41_0(PlacedGadgetV06 g)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(g);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV06.__c.NativeMethodInfoPtr__UpgradeFrom_b__41_0_Internal_PlacedGadgetV07_PlacedGadgetV06_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV07>(intPtr3) : null;
			}

			// Token: 0x06018A9C RID: 101020 RVA: 0x000CED3D File Offset: 0x000CCF3D
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007E33 RID: 32307
			// (get) Token: 0x06018A9D RID: 101021 RVA: 0x005CA204 File Offset: 0x005C8404
			// (set) Token: 0x06018A9E RID: 101022 RVA: 0x000CED46 File Offset: 0x000CCF46
			public unsafe static WorldV06.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV06.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E34 RID: 32308
			// (get) Token: 0x06018A9F RID: 101023 RVA: 0x005CA22C File Offset: 0x005C842C
			// (set) Token: 0x06018AA0 RID: 101024 RVA: 0x000CED58 File Offset: 0x000CCF58
			public unsafe static Func<string, string> __9__37_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E35 RID: 32309
			// (get) Token: 0x06018AA1 RID: 101025 RVA: 0x005CA254 File Offset: 0x005C8454
			// (set) Token: 0x06018AA2 RID: 101026 RVA: 0x000CED6A File Offset: 0x000CCF6A
			public unsafe static Func<string, string> __9__37_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E36 RID: 32310
			// (get) Token: 0x06018AA3 RID: 101027 RVA: 0x005CA27C File Offset: 0x005C847C
			// (set) Token: 0x06018AA4 RID: 101028 RVA: 0x000CED7C File Offset: 0x000CCF7C
			public unsafe static Func<BinaryReader, int> __9__37_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E37 RID: 32311
			// (get) Token: 0x06018AA5 RID: 101029 RVA: 0x005CA2A4 File Offset: 0x005C84A4
			// (set) Token: 0x06018AA6 RID: 101030 RVA: 0x000CED8E File Offset: 0x000CCF8E
			public unsafe static Func<BinaryReader, float> __9__37_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E38 RID: 32312
			// (get) Token: 0x06018AA7 RID: 101031 RVA: 0x005CA2CC File Offset: 0x005C84CC
			// (set) Token: 0x06018AA8 RID: 101032 RVA: 0x000CEDA0 File Offset: 0x000CCFA0
			public unsafe static Func<BinaryReader, int> __9__37_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E39 RID: 32313
			// (get) Token: 0x06018AA9 RID: 101033 RVA: 0x005CA2F4 File Offset: 0x005C84F4
			// (set) Token: 0x06018AAA RID: 101034 RVA: 0x000CEDB2 File Offset: 0x000CCFB2
			public unsafe static Func<BinaryReader, float> __9__37_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E3A RID: 32314
			// (get) Token: 0x06018AAB RID: 101035 RVA: 0x005CA31C File Offset: 0x005C851C
			// (set) Token: 0x06018AAC RID: 101036 RVA: 0x000CEDC4 File Offset: 0x000CCFC4
			public unsafe static Func<BinaryReader, int> __9__37_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E3B RID: 32315
			// (get) Token: 0x06018AAD RID: 101037 RVA: 0x005CA344 File Offset: 0x005C8544
			// (set) Token: 0x06018AAE RID: 101038 RVA: 0x000CEDD6 File Offset: 0x000CCFD6
			public unsafe static Func<BinaryReader, float> __9__37_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E3C RID: 32316
			// (get) Token: 0x06018AAF RID: 101039 RVA: 0x005CA36C File Offset: 0x005C856C
			// (set) Token: 0x06018AB0 RID: 101040 RVA: 0x000CEDE8 File Offset: 0x000CCFE8
			public unsafe static Func<BinaryReader, Vector3V01> __9__37_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E3D RID: 32317
			// (get) Token: 0x06018AB1 RID: 101041 RVA: 0x005CA394 File Offset: 0x005C8594
			// (set) Token: 0x06018AB2 RID: 101042 RVA: 0x000CEDFA File Offset: 0x000CCFFA
			public unsafe static Func<BinaryReader, double> __9__37_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E3E RID: 32318
			// (get) Token: 0x06018AB3 RID: 101043 RVA: 0x005CA3BC File Offset: 0x005C85BC
			// (set) Token: 0x06018AB4 RID: 101044 RVA: 0x000CEE0C File Offset: 0x000CD00C
			public unsafe static Func<BinaryReader, Vector3V01> __9__37_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E3F RID: 32319
			// (get) Token: 0x06018AB5 RID: 101045 RVA: 0x005CA3E4 File Offset: 0x005C85E4
			// (set) Token: 0x06018AB6 RID: 101046 RVA: 0x000CEE1E File Offset: 0x000CD01E
			public unsafe static Func<BinaryReader, double> __9__37_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E40 RID: 32320
			// (get) Token: 0x06018AB7 RID: 101047 RVA: 0x005CA40C File Offset: 0x005C860C
			// (set) Token: 0x06018AB8 RID: 101048 RVA: 0x000CEE30 File Offset: 0x000CD030
			public unsafe static Func<BinaryReader, string> __9__37_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E41 RID: 32321
			// (get) Token: 0x06018AB9 RID: 101049 RVA: 0x005CA434 File Offset: 0x005C8634
			// (set) Token: 0x06018ABA RID: 101050 RVA: 0x000CEE42 File Offset: 0x000CD042
			public unsafe static Func<BinaryReader, GordoV01> __9__37_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E42 RID: 32322
			// (get) Token: 0x06018ABB RID: 101051 RVA: 0x005CA45C File Offset: 0x005C865C
			// (set) Token: 0x06018ABC RID: 101052 RVA: 0x000CEE54 File Offset: 0x000CD054
			public unsafe static Func<BinaryReader, Vector3V01> __9__37_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E43 RID: 32323
			// (get) Token: 0x06018ABD RID: 101053 RVA: 0x005CA484 File Offset: 0x005C8684
			// (set) Token: 0x06018ABE RID: 101054 RVA: 0x000CEE66 File Offset: 0x000CD066
			public unsafe static Func<BinaryReader, ResourceWaterV01> __9__37_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E44 RID: 32324
			// (get) Token: 0x06018ABF RID: 101055 RVA: 0x005CA4AC File Offset: 0x005C86AC
			// (set) Token: 0x06018AC0 RID: 101056 RVA: 0x000CEE78 File Offset: 0x000CD078
			public unsafe static Func<BinaryReader, PlacedGadgetV07> __9__37_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PlacedGadgetV07>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E45 RID: 32325
			// (get) Token: 0x06018AC1 RID: 101057 RVA: 0x005CA4D4 File Offset: 0x005C86D4
			// (set) Token: 0x06018AC2 RID: 101058 RVA: 0x000CEE8A File Offset: 0x000CD08A
			public unsafe static Func<BinaryReader, string> __9__37_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E46 RID: 32326
			// (get) Token: 0x06018AC3 RID: 101059 RVA: 0x005CA4FC File Offset: 0x005C86FC
			// (set) Token: 0x06018AC4 RID: 101060 RVA: 0x000CEE9C File Offset: 0x000CD09C
			public unsafe static Func<BinaryReader, TreasurePodV01> __9__37_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E47 RID: 32327
			// (get) Token: 0x06018AC5 RID: 101061 RVA: 0x005CA524 File Offset: 0x005C8724
			// (set) Token: 0x06018AC6 RID: 101062 RVA: 0x000CEEAE File Offset: 0x000CD0AE
			public unsafe static Func<BinaryReader, string> __9__37_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E48 RID: 32328
			// (get) Token: 0x06018AC7 RID: 101063 RVA: 0x005CA54C File Offset: 0x005C874C
			// (set) Token: 0x06018AC8 RID: 101064 RVA: 0x000CEEC0 File Offset: 0x000CD0C0
			public unsafe static Func<BinaryReader, SwitchHandler.State> __9__37_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E49 RID: 32329
			// (get) Token: 0x06018AC9 RID: 101065 RVA: 0x005CA574 File Offset: 0x005C8774
			// (set) Token: 0x06018ACA RID: 101066 RVA: 0x000CEED2 File Offset: 0x000CD0D2
			public unsafe static Func<BinaryReader, string> __9__37_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E4A RID: 32330
			// (get) Token: 0x06018ACB RID: 101067 RVA: 0x005CA59C File Offset: 0x005C879C
			// (set) Token: 0x06018ACC RID: 101068 RVA: 0x000CEEE4 File Offset: 0x000CD0E4
			public unsafe static Func<BinaryReader, bool> __9__37_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E4B RID: 32331
			// (get) Token: 0x06018ACD RID: 101069 RVA: 0x005CA5C4 File Offset: 0x005C87C4
			// (set) Token: 0x06018ACE RID: 101070 RVA: 0x000CEEF6 File Offset: 0x000CD0F6
			public unsafe static Func<BinaryReader, string> __9__37_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E4C RID: 32332
			// (get) Token: 0x06018ACF RID: 101071 RVA: 0x005CA5EC File Offset: 0x005C87EC
			// (set) Token: 0x06018AD0 RID: 101072 RVA: 0x000CEF08 File Offset: 0x000CD108
			public unsafe static Func<BinaryReader, int> __9__37_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E4D RID: 32333
			// (get) Token: 0x06018AD1 RID: 101073 RVA: 0x005CA614 File Offset: 0x005C8814
			// (set) Token: 0x06018AD2 RID: 101074 RVA: 0x000CEF1A File Offset: 0x000CD11A
			public unsafe static Func<BinaryReader, string> __9__37_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E4E RID: 32334
			// (get) Token: 0x06018AD3 RID: 101075 RVA: 0x005CA63C File Offset: 0x005C883C
			// (set) Token: 0x06018AD4 RID: 101076 RVA: 0x000CEF2C File Offset: 0x000CD12C
			public unsafe static Func<BinaryReader, bool> __9__37_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E4F RID: 32335
			// (get) Token: 0x06018AD5 RID: 101077 RVA: 0x005CA664 File Offset: 0x005C8864
			// (set) Token: 0x06018AD6 RID: 101078 RVA: 0x000CEF3E File Offset: 0x000CD13E
			public unsafe static Func<BinaryReader, string> __9__37_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E50 RID: 32336
			// (get) Token: 0x06018AD7 RID: 101079 RVA: 0x005CA68C File Offset: 0x005C888C
			// (set) Token: 0x06018AD8 RID: 101080 RVA: 0x000CEF50 File Offset: 0x000CD150
			public unsafe static Func<BinaryReader, bool> __9__37_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E51 RID: 32337
			// (get) Token: 0x06018AD9 RID: 101081 RVA: 0x005CA6B4 File Offset: 0x005C88B4
			// (set) Token: 0x06018ADA RID: 101082 RVA: 0x000CEF62 File Offset: 0x000CD162
			public unsafe static Func<BinaryReader, string> __9__37_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E52 RID: 32338
			// (get) Token: 0x06018ADB RID: 101083 RVA: 0x005CA6DC File Offset: 0x005C88DC
			// (set) Token: 0x06018ADC RID: 101084 RVA: 0x000CEF74 File Offset: 0x000CD174
			public unsafe static Func<BinaryReader, ResearchDroneV01> __9__37_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E53 RID: 32339
			// (get) Token: 0x06018ADD RID: 101085 RVA: 0x005CA704 File Offset: 0x005C8904
			// (set) Token: 0x06018ADE RID: 101086 RVA: 0x000CEF86 File Offset: 0x000CD186
			public unsafe static Func<string, string> __9__37_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E54 RID: 32340
			// (get) Token: 0x06018ADF RID: 101087 RVA: 0x005CA72C File Offset: 0x005C892C
			// (set) Token: 0x06018AE0 RID: 101088 RVA: 0x000CEF98 File Offset: 0x000CD198
			public unsafe static Func<BinaryReader, string> __9__37_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E55 RID: 32341
			// (get) Token: 0x06018AE1 RID: 101089 RVA: 0x005CA754 File Offset: 0x005C8954
			// (set) Token: 0x06018AE2 RID: 101090 RVA: 0x000CEFAA File Offset: 0x000CD1AA
			public unsafe static Func<BinaryReader, ResourceNodeV01> __9__37_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E56 RID: 32342
			// (get) Token: 0x06018AE3 RID: 101091 RVA: 0x005CA77C File Offset: 0x005C897C
			// (set) Token: 0x06018AE4 RID: 101092 RVA: 0x000CEFBC File Offset: 0x000CD1BC
			public unsafe static Func<BinaryReader, string> __9__37_34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E57 RID: 32343
			// (get) Token: 0x06018AE5 RID: 101093 RVA: 0x005CA7A4 File Offset: 0x005C89A4
			// (set) Token: 0x06018AE6 RID: 101094 RVA: 0x000CEFCE File Offset: 0x000CD1CE
			public unsafe static Func<BinaryReader, StabilizingFieldSpawnerV01> __9__37_35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, StabilizingFieldSpawnerV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E58 RID: 32344
			// (get) Token: 0x06018AE7 RID: 101095 RVA: 0x005CA7CC File Offset: 0x005C89CC
			// (set) Token: 0x06018AE8 RID: 101096 RVA: 0x000CEFE0 File Offset: 0x000CD1E0
			public unsafe static Func<BinaryReader, string> __9__37_36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E59 RID: 32345
			// (get) Token: 0x06018AE9 RID: 101097 RVA: 0x005CA7F4 File Offset: 0x005C89F4
			// (set) Token: 0x06018AEA RID: 101098 RVA: 0x000CEFF2 File Offset: 0x000CD1F2
			public unsafe static Func<BinaryReader, PrismaBarrierV01> __9__37_37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PrismaBarrierV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E5A RID: 32346
			// (get) Token: 0x06018AEB RID: 101099 RVA: 0x005CA81C File Offset: 0x005C8A1C
			// (set) Token: 0x06018AEC RID: 101100 RVA: 0x000CF004 File Offset: 0x000CD204
			public unsafe static Func<BinaryReader, string> __9__37_38
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_38, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_38, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E5B RID: 32347
			// (get) Token: 0x06018AED RID: 101101 RVA: 0x005CA844 File Offset: 0x005C8A44
			// (set) Token: 0x06018AEE RID: 101102 RVA: 0x000CF016 File Offset: 0x000CD216
			public unsafe static Func<BinaryReader, SanctuaryRoomV01> __9__37_39
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_39, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SanctuaryRoomV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_39, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E5C RID: 32348
			// (get) Token: 0x06018AEF RID: 101103 RVA: 0x005CA86C File Offset: 0x005C8A6C
			// (set) Token: 0x06018AF0 RID: 101104 RVA: 0x000CF028 File Offset: 0x000CD228
			public unsafe static Func<BinaryReader, string> __9__37_40
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_40, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_40, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E5D RID: 32349
			// (get) Token: 0x06018AF1 RID: 101105 RVA: 0x005CA894 File Offset: 0x005C8A94
			// (set) Token: 0x06018AF2 RID: 101106 RVA: 0x000CF03A File Offset: 0x000CD23A
			public unsafe static Func<BinaryReader, SprinkleCanisterV01> __9__37_41
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__37_41, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SprinkleCanisterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__37_41, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E5E RID: 32350
			// (get) Token: 0x06018AF3 RID: 101107 RVA: 0x005CA8BC File Offset: 0x005C8ABC
			// (set) Token: 0x06018AF4 RID: 101108 RVA: 0x000CF04C File Offset: 0x000CD24C
			public unsafe static Func<string, string> __9__38_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E5F RID: 32351
			// (get) Token: 0x06018AF5 RID: 101109 RVA: 0x005CA8E4 File Offset: 0x005C8AE4
			// (set) Token: 0x06018AF6 RID: 101110 RVA: 0x000CF05E File Offset: 0x000CD25E
			public unsafe static Func<string, string> __9__38_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E60 RID: 32352
			// (get) Token: 0x06018AF7 RID: 101111 RVA: 0x005CA90C File Offset: 0x005C8B0C
			// (set) Token: 0x06018AF8 RID: 101112 RVA: 0x000CF070 File Offset: 0x000CD270
			public unsafe static Action<BinaryWriter, int> __9__38_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E61 RID: 32353
			// (get) Token: 0x06018AF9 RID: 101113 RVA: 0x005CA934 File Offset: 0x005C8B34
			// (set) Token: 0x06018AFA RID: 101114 RVA: 0x000CF082 File Offset: 0x000CD282
			public unsafe static Action<BinaryWriter, float> __9__38_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E62 RID: 32354
			// (get) Token: 0x06018AFB RID: 101115 RVA: 0x005CA95C File Offset: 0x005C8B5C
			// (set) Token: 0x06018AFC RID: 101116 RVA: 0x000CF094 File Offset: 0x000CD294
			public unsafe static Action<BinaryWriter, int> __9__38_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E63 RID: 32355
			// (get) Token: 0x06018AFD RID: 101117 RVA: 0x005CA984 File Offset: 0x005C8B84
			// (set) Token: 0x06018AFE RID: 101118 RVA: 0x000CF0A6 File Offset: 0x000CD2A6
			public unsafe static Action<BinaryWriter, float> __9__38_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E64 RID: 32356
			// (get) Token: 0x06018AFF RID: 101119 RVA: 0x005CA9AC File Offset: 0x005C8BAC
			// (set) Token: 0x06018B00 RID: 101120 RVA: 0x000CF0B8 File Offset: 0x000CD2B8
			public unsafe static Action<BinaryWriter, int> __9__38_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E65 RID: 32357
			// (get) Token: 0x06018B01 RID: 101121 RVA: 0x005CA9D4 File Offset: 0x005C8BD4
			// (set) Token: 0x06018B02 RID: 101122 RVA: 0x000CF0CA File Offset: 0x000CD2CA
			public unsafe static Action<BinaryWriter, float> __9__38_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E66 RID: 32358
			// (get) Token: 0x06018B03 RID: 101123 RVA: 0x005CA9FC File Offset: 0x005C8BFC
			// (set) Token: 0x06018B04 RID: 101124 RVA: 0x000CF0DC File Offset: 0x000CD2DC
			public unsafe static Action<BinaryWriter, Vector3V01> __9__38_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E67 RID: 32359
			// (get) Token: 0x06018B05 RID: 101125 RVA: 0x005CAA24 File Offset: 0x005C8C24
			// (set) Token: 0x06018B06 RID: 101126 RVA: 0x000CF0EE File Offset: 0x000CD2EE
			public unsafe static Action<BinaryWriter, double> __9__38_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E68 RID: 32360
			// (get) Token: 0x06018B07 RID: 101127 RVA: 0x005CAA4C File Offset: 0x005C8C4C
			// (set) Token: 0x06018B08 RID: 101128 RVA: 0x000CF100 File Offset: 0x000CD300
			public unsafe static Action<BinaryWriter, Vector3V01> __9__38_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E69 RID: 32361
			// (get) Token: 0x06018B09 RID: 101129 RVA: 0x005CAA74 File Offset: 0x005C8C74
			// (set) Token: 0x06018B0A RID: 101130 RVA: 0x000CF112 File Offset: 0x000CD312
			public unsafe static Action<BinaryWriter, double> __9__38_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E6A RID: 32362
			// (get) Token: 0x06018B0B RID: 101131 RVA: 0x005CAA9C File Offset: 0x005C8C9C
			// (set) Token: 0x06018B0C RID: 101132 RVA: 0x000CF124 File Offset: 0x000CD324
			public unsafe static Action<BinaryWriter, string> __9__38_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E6B RID: 32363
			// (get) Token: 0x06018B0D RID: 101133 RVA: 0x005CAAC4 File Offset: 0x005C8CC4
			// (set) Token: 0x06018B0E RID: 101134 RVA: 0x000CF136 File Offset: 0x000CD336
			public unsafe static Action<BinaryWriter, GordoV01> __9__38_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E6C RID: 32364
			// (get) Token: 0x06018B0F RID: 101135 RVA: 0x005CAAEC File Offset: 0x005C8CEC
			// (set) Token: 0x06018B10 RID: 101136 RVA: 0x000CF148 File Offset: 0x000CD348
			public unsafe static Action<BinaryWriter, Vector3V01> __9__38_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E6D RID: 32365
			// (get) Token: 0x06018B11 RID: 101137 RVA: 0x005CAB14 File Offset: 0x005C8D14
			// (set) Token: 0x06018B12 RID: 101138 RVA: 0x000CF15A File Offset: 0x000CD35A
			public unsafe static Action<BinaryWriter, ResourceWaterV01> __9__38_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E6E RID: 32366
			// (get) Token: 0x06018B13 RID: 101139 RVA: 0x005CAB3C File Offset: 0x005C8D3C
			// (set) Token: 0x06018B14 RID: 101140 RVA: 0x000CF16C File Offset: 0x000CD36C
			public unsafe static Action<BinaryWriter, string> __9__38_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E6F RID: 32367
			// (get) Token: 0x06018B15 RID: 101141 RVA: 0x005CAB64 File Offset: 0x005C8D64
			// (set) Token: 0x06018B16 RID: 101142 RVA: 0x000CF17E File Offset: 0x000CD37E
			public unsafe static Action<BinaryWriter, TreasurePodV01> __9__38_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E70 RID: 32368
			// (get) Token: 0x06018B17 RID: 101143 RVA: 0x005CAB8C File Offset: 0x005C8D8C
			// (set) Token: 0x06018B18 RID: 101144 RVA: 0x000CF190 File Offset: 0x000CD390
			public unsafe static Action<BinaryWriter, string> __9__38_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E71 RID: 32369
			// (get) Token: 0x06018B19 RID: 101145 RVA: 0x005CABB4 File Offset: 0x005C8DB4
			// (set) Token: 0x06018B1A RID: 101146 RVA: 0x000CF1A2 File Offset: 0x000CD3A2
			public unsafe static Action<BinaryWriter, SwitchHandler.State> __9__38_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E72 RID: 32370
			// (get) Token: 0x06018B1B RID: 101147 RVA: 0x005CABDC File Offset: 0x005C8DDC
			// (set) Token: 0x06018B1C RID: 101148 RVA: 0x000CF1B4 File Offset: 0x000CD3B4
			public unsafe static Action<BinaryWriter, string> __9__38_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E73 RID: 32371
			// (get) Token: 0x06018B1D RID: 101149 RVA: 0x005CAC04 File Offset: 0x005C8E04
			// (set) Token: 0x06018B1E RID: 101150 RVA: 0x000CF1C6 File Offset: 0x000CD3C6
			public unsafe static Action<BinaryWriter, bool> __9__38_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E74 RID: 32372
			// (get) Token: 0x06018B1F RID: 101151 RVA: 0x005CAC2C File Offset: 0x005C8E2C
			// (set) Token: 0x06018B20 RID: 101152 RVA: 0x000CF1D8 File Offset: 0x000CD3D8
			public unsafe static Action<BinaryWriter, string> __9__38_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E75 RID: 32373
			// (get) Token: 0x06018B21 RID: 101153 RVA: 0x005CAC54 File Offset: 0x005C8E54
			// (set) Token: 0x06018B22 RID: 101154 RVA: 0x000CF1EA File Offset: 0x000CD3EA
			public unsafe static Action<BinaryWriter, int> __9__38_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E76 RID: 32374
			// (get) Token: 0x06018B23 RID: 101155 RVA: 0x005CAC7C File Offset: 0x005C8E7C
			// (set) Token: 0x06018B24 RID: 101156 RVA: 0x000CF1FC File Offset: 0x000CD3FC
			public unsafe static Action<BinaryWriter, string> __9__38_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E77 RID: 32375
			// (get) Token: 0x06018B25 RID: 101157 RVA: 0x005CACA4 File Offset: 0x005C8EA4
			// (set) Token: 0x06018B26 RID: 101158 RVA: 0x000CF20E File Offset: 0x000CD40E
			public unsafe static Action<BinaryWriter, bool> __9__38_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E78 RID: 32376
			// (get) Token: 0x06018B27 RID: 101159 RVA: 0x005CACCC File Offset: 0x005C8ECC
			// (set) Token: 0x06018B28 RID: 101160 RVA: 0x000CF220 File Offset: 0x000CD420
			public unsafe static Action<BinaryWriter, string> __9__38_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E79 RID: 32377
			// (get) Token: 0x06018B29 RID: 101161 RVA: 0x005CACF4 File Offset: 0x005C8EF4
			// (set) Token: 0x06018B2A RID: 101162 RVA: 0x000CF232 File Offset: 0x000CD432
			public unsafe static Action<BinaryWriter, bool> __9__38_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E7A RID: 32378
			// (get) Token: 0x06018B2B RID: 101163 RVA: 0x005CAD1C File Offset: 0x005C8F1C
			// (set) Token: 0x06018B2C RID: 101164 RVA: 0x000CF244 File Offset: 0x000CD444
			public unsafe static Action<BinaryWriter, string> __9__38_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E7B RID: 32379
			// (get) Token: 0x06018B2D RID: 101165 RVA: 0x005CAD44 File Offset: 0x005C8F44
			// (set) Token: 0x06018B2E RID: 101166 RVA: 0x000CF256 File Offset: 0x000CD456
			public unsafe static Action<BinaryWriter, ResearchDroneV01> __9__38_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E7C RID: 32380
			// (get) Token: 0x06018B2F RID: 101167 RVA: 0x005CAD6C File Offset: 0x005C8F6C
			// (set) Token: 0x06018B30 RID: 101168 RVA: 0x000CF268 File Offset: 0x000CD468
			public unsafe static Func<string, string> __9__38_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E7D RID: 32381
			// (get) Token: 0x06018B31 RID: 101169 RVA: 0x005CAD94 File Offset: 0x005C8F94
			// (set) Token: 0x06018B32 RID: 101170 RVA: 0x000CF27A File Offset: 0x000CD47A
			public unsafe static Action<BinaryWriter, string> __9__38_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E7E RID: 32382
			// (get) Token: 0x06018B33 RID: 101171 RVA: 0x005CADBC File Offset: 0x005C8FBC
			// (set) Token: 0x06018B34 RID: 101172 RVA: 0x000CF28C File Offset: 0x000CD48C
			public unsafe static Action<BinaryWriter, ResourceNodeV01> __9__38_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E7F RID: 32383
			// (get) Token: 0x06018B35 RID: 101173 RVA: 0x005CADE4 File Offset: 0x005C8FE4
			// (set) Token: 0x06018B36 RID: 101174 RVA: 0x000CF29E File Offset: 0x000CD49E
			public unsafe static Action<BinaryWriter, string> __9__38_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E80 RID: 32384
			// (get) Token: 0x06018B37 RID: 101175 RVA: 0x005CAE0C File Offset: 0x005C900C
			// (set) Token: 0x06018B38 RID: 101176 RVA: 0x000CF2B0 File Offset: 0x000CD4B0
			public unsafe static Action<BinaryWriter, StabilizingFieldSpawnerV01> __9__38_34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, StabilizingFieldSpawnerV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E81 RID: 32385
			// (get) Token: 0x06018B39 RID: 101177 RVA: 0x005CAE34 File Offset: 0x005C9034
			// (set) Token: 0x06018B3A RID: 101178 RVA: 0x000CF2C2 File Offset: 0x000CD4C2
			public unsafe static Action<BinaryWriter, string> __9__38_35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E82 RID: 32386
			// (get) Token: 0x06018B3B RID: 101179 RVA: 0x005CAE5C File Offset: 0x005C905C
			// (set) Token: 0x06018B3C RID: 101180 RVA: 0x000CF2D4 File Offset: 0x000CD4D4
			public unsafe static Action<BinaryWriter, PrismaBarrierV01> __9__38_36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, PrismaBarrierV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E83 RID: 32387
			// (get) Token: 0x06018B3D RID: 101181 RVA: 0x005CAE84 File Offset: 0x005C9084
			// (set) Token: 0x06018B3E RID: 101182 RVA: 0x000CF2E6 File Offset: 0x000CD4E6
			public unsafe static Action<BinaryWriter, string> __9__38_37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E84 RID: 32388
			// (get) Token: 0x06018B3F RID: 101183 RVA: 0x005CAEAC File Offset: 0x005C90AC
			// (set) Token: 0x06018B40 RID: 101184 RVA: 0x000CF2F8 File Offset: 0x000CD4F8
			public unsafe static Action<BinaryWriter, SanctuaryRoomV01> __9__38_38
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_38, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SanctuaryRoomV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_38, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E85 RID: 32389
			// (get) Token: 0x06018B41 RID: 101185 RVA: 0x005CAED4 File Offset: 0x005C90D4
			// (set) Token: 0x06018B42 RID: 101186 RVA: 0x000CF30A File Offset: 0x000CD50A
			public unsafe static Action<BinaryWriter, string> __9__38_39
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_39, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_39, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E86 RID: 32390
			// (get) Token: 0x06018B43 RID: 101187 RVA: 0x005CAEFC File Offset: 0x005C90FC
			// (set) Token: 0x06018B44 RID: 101188 RVA: 0x000CF31C File Offset: 0x000CD51C
			public unsafe static Action<BinaryWriter, SprinkleCanisterV01> __9__38_40
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__38_40, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SprinkleCanisterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__38_40, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E87 RID: 32391
			// (get) Token: 0x06018B45 RID: 101189 RVA: 0x005CAF24 File Offset: 0x005C9124
			// (set) Token: 0x06018B46 RID: 101190 RVA: 0x000CF32E File Offset: 0x000CD52E
			public unsafe static Action<float, float> __9__40_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E88 RID: 32392
			// (get) Token: 0x06018B47 RID: 101191 RVA: 0x005CAF4C File Offset: 0x005C914C
			// (set) Token: 0x06018B48 RID: 101192 RVA: 0x000CF340 File Offset: 0x000CD540
			public unsafe static Action<float, float> __9__40_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E89 RID: 32393
			// (get) Token: 0x06018B49 RID: 101193 RVA: 0x005CAF74 File Offset: 0x005C9174
			// (set) Token: 0x06018B4A RID: 101194 RVA: 0x000CF352 File Offset: 0x000CD552
			public unsafe static Action<float, float> __9__40_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E8A RID: 32394
			// (get) Token: 0x06018B4B RID: 101195 RVA: 0x005CAF9C File Offset: 0x005C919C
			// (set) Token: 0x06018B4C RID: 101196 RVA: 0x000CF364 File Offset: 0x000CD564
			public unsafe static Action<double, double> __9__40_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E8B RID: 32395
			// (get) Token: 0x06018B4D RID: 101197 RVA: 0x005CAFC4 File Offset: 0x005C91C4
			// (set) Token: 0x06018B4E RID: 101198 RVA: 0x000CF376 File Offset: 0x000CD576
			public unsafe static Action<double, double> __9__40_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E8C RID: 32396
			// (get) Token: 0x06018B4F RID: 101199 RVA: 0x005CAFEC File Offset: 0x005C91EC
			// (set) Token: 0x06018B50 RID: 101200 RVA: 0x000CF388 File Offset: 0x000CD588
			public unsafe static Action<GordoV01, GordoV01> __9__40_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GordoV01, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E8D RID: 32397
			// (get) Token: 0x06018B51 RID: 101201 RVA: 0x005CB014 File Offset: 0x005C9214
			// (set) Token: 0x06018B52 RID: 101202 RVA: 0x000CF39A File Offset: 0x000CD59A
			public unsafe static Action<ResourceWaterV01, ResourceWaterV01> __9__40_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResourceWaterV01, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E8E RID: 32398
			// (get) Token: 0x06018B53 RID: 101203 RVA: 0x005CB03C File Offset: 0x005C923C
			// (set) Token: 0x06018B54 RID: 101204 RVA: 0x000CF3AC File Offset: 0x000CD5AC
			public unsafe static Action<TreasurePodV01, TreasurePodV01> __9__40_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TreasurePodV01, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E8F RID: 32399
			// (get) Token: 0x06018B55 RID: 101205 RVA: 0x005CB064 File Offset: 0x005C9264
			// (set) Token: 0x06018B56 RID: 101206 RVA: 0x000CF3BE File Offset: 0x000CD5BE
			public unsafe static Action<SwitchHandler.State, SwitchHandler.State> __9__40_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<SwitchHandler.State, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E90 RID: 32400
			// (get) Token: 0x06018B57 RID: 101207 RVA: 0x005CB08C File Offset: 0x005C928C
			// (set) Token: 0x06018B58 RID: 101208 RVA: 0x000CF3D0 File Offset: 0x000CD5D0
			public unsafe static Action<bool, bool> __9__40_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E91 RID: 32401
			// (get) Token: 0x06018B59 RID: 101209 RVA: 0x005CB0B4 File Offset: 0x005C92B4
			// (set) Token: 0x06018B5A RID: 101210 RVA: 0x000CF3E2 File Offset: 0x000CD5E2
			public unsafe static Action<int, int> __9__40_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E92 RID: 32402
			// (get) Token: 0x06018B5B RID: 101211 RVA: 0x005CB0DC File Offset: 0x005C92DC
			// (set) Token: 0x06018B5C RID: 101212 RVA: 0x000CF3F4 File Offset: 0x000CD5F4
			public unsafe static Action<bool, bool> __9__40_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E93 RID: 32403
			// (get) Token: 0x06018B5D RID: 101213 RVA: 0x005CB104 File Offset: 0x005C9304
			// (set) Token: 0x06018B5E RID: 101214 RVA: 0x000CF406 File Offset: 0x000CD606
			public unsafe static Action<bool, bool> __9__40_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E94 RID: 32404
			// (get) Token: 0x06018B5F RID: 101215 RVA: 0x005CB12C File Offset: 0x005C932C
			// (set) Token: 0x06018B60 RID: 101216 RVA: 0x000CF418 File Offset: 0x000CD618
			public unsafe static Action<ResearchDroneV01, ResearchDroneV01> __9__40_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__40_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneV01, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__40_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E95 RID: 32405
			// (get) Token: 0x06018B61 RID: 101217 RVA: 0x005CB154 File Offset: 0x005C9354
			// (set) Token: 0x06018B62 RID: 101218 RVA: 0x000CF42A File Offset: 0x000CD62A
			public unsafe static Func<PlacedGadgetV06, PlacedGadgetV07> __9__41_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV06.__c.NativeFieldInfoPtr___9__41_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<PlacedGadgetV06, PlacedGadgetV07>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV06.__c.NativeFieldInfoPtr___9__41_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FEEF RID: 65263
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FEF0 RID: 65264
			private static readonly IntPtr NativeFieldInfoPtr___9__37_0;

			// Token: 0x0400FEF1 RID: 65265
			private static readonly IntPtr NativeFieldInfoPtr___9__37_1;

			// Token: 0x0400FEF2 RID: 65266
			private static readonly IntPtr NativeFieldInfoPtr___9__37_2;

			// Token: 0x0400FEF3 RID: 65267
			private static readonly IntPtr NativeFieldInfoPtr___9__37_3;

			// Token: 0x0400FEF4 RID: 65268
			private static readonly IntPtr NativeFieldInfoPtr___9__37_4;

			// Token: 0x0400FEF5 RID: 65269
			private static readonly IntPtr NativeFieldInfoPtr___9__37_5;

			// Token: 0x0400FEF6 RID: 65270
			private static readonly IntPtr NativeFieldInfoPtr___9__37_6;

			// Token: 0x0400FEF7 RID: 65271
			private static readonly IntPtr NativeFieldInfoPtr___9__37_7;

			// Token: 0x0400FEF8 RID: 65272
			private static readonly IntPtr NativeFieldInfoPtr___9__37_8;

			// Token: 0x0400FEF9 RID: 65273
			private static readonly IntPtr NativeFieldInfoPtr___9__37_9;

			// Token: 0x0400FEFA RID: 65274
			private static readonly IntPtr NativeFieldInfoPtr___9__37_10;

			// Token: 0x0400FEFB RID: 65275
			private static readonly IntPtr NativeFieldInfoPtr___9__37_11;

			// Token: 0x0400FEFC RID: 65276
			private static readonly IntPtr NativeFieldInfoPtr___9__37_12;

			// Token: 0x0400FEFD RID: 65277
			private static readonly IntPtr NativeFieldInfoPtr___9__37_13;

			// Token: 0x0400FEFE RID: 65278
			private static readonly IntPtr NativeFieldInfoPtr___9__37_14;

			// Token: 0x0400FEFF RID: 65279
			private static readonly IntPtr NativeFieldInfoPtr___9__37_15;

			// Token: 0x0400FF00 RID: 65280
			private static readonly IntPtr NativeFieldInfoPtr___9__37_16;

			// Token: 0x0400FF01 RID: 65281
			private static readonly IntPtr NativeFieldInfoPtr___9__37_17;

			// Token: 0x0400FF02 RID: 65282
			private static readonly IntPtr NativeFieldInfoPtr___9__37_18;

			// Token: 0x0400FF03 RID: 65283
			private static readonly IntPtr NativeFieldInfoPtr___9__37_19;

			// Token: 0x0400FF04 RID: 65284
			private static readonly IntPtr NativeFieldInfoPtr___9__37_20;

			// Token: 0x0400FF05 RID: 65285
			private static readonly IntPtr NativeFieldInfoPtr___9__37_21;

			// Token: 0x0400FF06 RID: 65286
			private static readonly IntPtr NativeFieldInfoPtr___9__37_22;

			// Token: 0x0400FF07 RID: 65287
			private static readonly IntPtr NativeFieldInfoPtr___9__37_23;

			// Token: 0x0400FF08 RID: 65288
			private static readonly IntPtr NativeFieldInfoPtr___9__37_24;

			// Token: 0x0400FF09 RID: 65289
			private static readonly IntPtr NativeFieldInfoPtr___9__37_25;

			// Token: 0x0400FF0A RID: 65290
			private static readonly IntPtr NativeFieldInfoPtr___9__37_26;

			// Token: 0x0400FF0B RID: 65291
			private static readonly IntPtr NativeFieldInfoPtr___9__37_27;

			// Token: 0x0400FF0C RID: 65292
			private static readonly IntPtr NativeFieldInfoPtr___9__37_28;

			// Token: 0x0400FF0D RID: 65293
			private static readonly IntPtr NativeFieldInfoPtr___9__37_29;

			// Token: 0x0400FF0E RID: 65294
			private static readonly IntPtr NativeFieldInfoPtr___9__37_30;

			// Token: 0x0400FF0F RID: 65295
			private static readonly IntPtr NativeFieldInfoPtr___9__37_31;

			// Token: 0x0400FF10 RID: 65296
			private static readonly IntPtr NativeFieldInfoPtr___9__37_32;

			// Token: 0x0400FF11 RID: 65297
			private static readonly IntPtr NativeFieldInfoPtr___9__37_33;

			// Token: 0x0400FF12 RID: 65298
			private static readonly IntPtr NativeFieldInfoPtr___9__37_34;

			// Token: 0x0400FF13 RID: 65299
			private static readonly IntPtr NativeFieldInfoPtr___9__37_35;

			// Token: 0x0400FF14 RID: 65300
			private static readonly IntPtr NativeFieldInfoPtr___9__37_36;

			// Token: 0x0400FF15 RID: 65301
			private static readonly IntPtr NativeFieldInfoPtr___9__37_37;

			// Token: 0x0400FF16 RID: 65302
			private static readonly IntPtr NativeFieldInfoPtr___9__37_38;

			// Token: 0x0400FF17 RID: 65303
			private static readonly IntPtr NativeFieldInfoPtr___9__37_39;

			// Token: 0x0400FF18 RID: 65304
			private static readonly IntPtr NativeFieldInfoPtr___9__37_40;

			// Token: 0x0400FF19 RID: 65305
			private static readonly IntPtr NativeFieldInfoPtr___9__37_41;

			// Token: 0x0400FF1A RID: 65306
			private static readonly IntPtr NativeFieldInfoPtr___9__38_0;

			// Token: 0x0400FF1B RID: 65307
			private static readonly IntPtr NativeFieldInfoPtr___9__38_1;

			// Token: 0x0400FF1C RID: 65308
			private static readonly IntPtr NativeFieldInfoPtr___9__38_2;

			// Token: 0x0400FF1D RID: 65309
			private static readonly IntPtr NativeFieldInfoPtr___9__38_3;

			// Token: 0x0400FF1E RID: 65310
			private static readonly IntPtr NativeFieldInfoPtr___9__38_4;

			// Token: 0x0400FF1F RID: 65311
			private static readonly IntPtr NativeFieldInfoPtr___9__38_5;

			// Token: 0x0400FF20 RID: 65312
			private static readonly IntPtr NativeFieldInfoPtr___9__38_6;

			// Token: 0x0400FF21 RID: 65313
			private static readonly IntPtr NativeFieldInfoPtr___9__38_7;

			// Token: 0x0400FF22 RID: 65314
			private static readonly IntPtr NativeFieldInfoPtr___9__38_8;

			// Token: 0x0400FF23 RID: 65315
			private static readonly IntPtr NativeFieldInfoPtr___9__38_9;

			// Token: 0x0400FF24 RID: 65316
			private static readonly IntPtr NativeFieldInfoPtr___9__38_10;

			// Token: 0x0400FF25 RID: 65317
			private static readonly IntPtr NativeFieldInfoPtr___9__38_11;

			// Token: 0x0400FF26 RID: 65318
			private static readonly IntPtr NativeFieldInfoPtr___9__38_12;

			// Token: 0x0400FF27 RID: 65319
			private static readonly IntPtr NativeFieldInfoPtr___9__38_13;

			// Token: 0x0400FF28 RID: 65320
			private static readonly IntPtr NativeFieldInfoPtr___9__38_14;

			// Token: 0x0400FF29 RID: 65321
			private static readonly IntPtr NativeFieldInfoPtr___9__38_15;

			// Token: 0x0400FF2A RID: 65322
			private static readonly IntPtr NativeFieldInfoPtr___9__38_16;

			// Token: 0x0400FF2B RID: 65323
			private static readonly IntPtr NativeFieldInfoPtr___9__38_17;

			// Token: 0x0400FF2C RID: 65324
			private static readonly IntPtr NativeFieldInfoPtr___9__38_18;

			// Token: 0x0400FF2D RID: 65325
			private static readonly IntPtr NativeFieldInfoPtr___9__38_19;

			// Token: 0x0400FF2E RID: 65326
			private static readonly IntPtr NativeFieldInfoPtr___9__38_20;

			// Token: 0x0400FF2F RID: 65327
			private static readonly IntPtr NativeFieldInfoPtr___9__38_21;

			// Token: 0x0400FF30 RID: 65328
			private static readonly IntPtr NativeFieldInfoPtr___9__38_22;

			// Token: 0x0400FF31 RID: 65329
			private static readonly IntPtr NativeFieldInfoPtr___9__38_23;

			// Token: 0x0400FF32 RID: 65330
			private static readonly IntPtr NativeFieldInfoPtr___9__38_24;

			// Token: 0x0400FF33 RID: 65331
			private static readonly IntPtr NativeFieldInfoPtr___9__38_25;

			// Token: 0x0400FF34 RID: 65332
			private static readonly IntPtr NativeFieldInfoPtr___9__38_26;

			// Token: 0x0400FF35 RID: 65333
			private static readonly IntPtr NativeFieldInfoPtr___9__38_27;

			// Token: 0x0400FF36 RID: 65334
			private static readonly IntPtr NativeFieldInfoPtr___9__38_28;

			// Token: 0x0400FF37 RID: 65335
			private static readonly IntPtr NativeFieldInfoPtr___9__38_29;

			// Token: 0x0400FF38 RID: 65336
			private static readonly IntPtr NativeFieldInfoPtr___9__38_30;

			// Token: 0x0400FF39 RID: 65337
			private static readonly IntPtr NativeFieldInfoPtr___9__38_31;

			// Token: 0x0400FF3A RID: 65338
			private static readonly IntPtr NativeFieldInfoPtr___9__38_32;

			// Token: 0x0400FF3B RID: 65339
			private static readonly IntPtr NativeFieldInfoPtr___9__38_33;

			// Token: 0x0400FF3C RID: 65340
			private static readonly IntPtr NativeFieldInfoPtr___9__38_34;

			// Token: 0x0400FF3D RID: 65341
			private static readonly IntPtr NativeFieldInfoPtr___9__38_35;

			// Token: 0x0400FF3E RID: 65342
			private static readonly IntPtr NativeFieldInfoPtr___9__38_36;

			// Token: 0x0400FF3F RID: 65343
			private static readonly IntPtr NativeFieldInfoPtr___9__38_37;

			// Token: 0x0400FF40 RID: 65344
			private static readonly IntPtr NativeFieldInfoPtr___9__38_38;

			// Token: 0x0400FF41 RID: 65345
			private static readonly IntPtr NativeFieldInfoPtr___9__38_39;

			// Token: 0x0400FF42 RID: 65346
			private static readonly IntPtr NativeFieldInfoPtr___9__38_40;

			// Token: 0x0400FF43 RID: 65347
			private static readonly IntPtr NativeFieldInfoPtr___9__40_0;

			// Token: 0x0400FF44 RID: 65348
			private static readonly IntPtr NativeFieldInfoPtr___9__40_1;

			// Token: 0x0400FF45 RID: 65349
			private static readonly IntPtr NativeFieldInfoPtr___9__40_2;

			// Token: 0x0400FF46 RID: 65350
			private static readonly IntPtr NativeFieldInfoPtr___9__40_3;

			// Token: 0x0400FF47 RID: 65351
			private static readonly IntPtr NativeFieldInfoPtr___9__40_4;

			// Token: 0x0400FF48 RID: 65352
			private static readonly IntPtr NativeFieldInfoPtr___9__40_5;

			// Token: 0x0400FF49 RID: 65353
			private static readonly IntPtr NativeFieldInfoPtr___9__40_6;

			// Token: 0x0400FF4A RID: 65354
			private static readonly IntPtr NativeFieldInfoPtr___9__40_7;

			// Token: 0x0400FF4B RID: 65355
			private static readonly IntPtr NativeFieldInfoPtr___9__40_8;

			// Token: 0x0400FF4C RID: 65356
			private static readonly IntPtr NativeFieldInfoPtr___9__40_9;

			// Token: 0x0400FF4D RID: 65357
			private static readonly IntPtr NativeFieldInfoPtr___9__40_10;

			// Token: 0x0400FF4E RID: 65358
			private static readonly IntPtr NativeFieldInfoPtr___9__40_11;

			// Token: 0x0400FF4F RID: 65359
			private static readonly IntPtr NativeFieldInfoPtr___9__40_12;

			// Token: 0x0400FF50 RID: 65360
			private static readonly IntPtr NativeFieldInfoPtr___9__40_13;

			// Token: 0x0400FF51 RID: 65361
			private static readonly IntPtr NativeFieldInfoPtr___9__41_0;

			// Token: 0x0400FF52 RID: 65362
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FF53 RID: 65363
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_0_Internal_String_String_0;

			// Token: 0x0400FF54 RID: 65364
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_1_Internal_String_String_0;

			// Token: 0x0400FF55 RID: 65365
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FF56 RID: 65366
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_3_Internal_Single_BinaryReader_0;

			// Token: 0x0400FF57 RID: 65367
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FF58 RID: 65368
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_5_Internal_Single_BinaryReader_0;

			// Token: 0x0400FF59 RID: 65369
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_6_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FF5A RID: 65370
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_7_Internal_Single_BinaryReader_0;

			// Token: 0x0400FF5B RID: 65371
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_8_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FF5C RID: 65372
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_9_Internal_Double_BinaryReader_0;

			// Token: 0x0400FF5D RID: 65373
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_10_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FF5E RID: 65374
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_11_Internal_Double_BinaryReader_0;

			// Token: 0x0400FF5F RID: 65375
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_12_Internal_String_BinaryReader_0;

			// Token: 0x0400FF60 RID: 65376
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_13_Internal_GordoV01_BinaryReader_0;

			// Token: 0x0400FF61 RID: 65377
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_14_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FF62 RID: 65378
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_15_Internal_ResourceWaterV01_BinaryReader_0;

			// Token: 0x0400FF63 RID: 65379
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_16_Internal_PlacedGadgetV07_BinaryReader_0;

			// Token: 0x0400FF64 RID: 65380
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_17_Internal_String_BinaryReader_0;

			// Token: 0x0400FF65 RID: 65381
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_18_Internal_TreasurePodV01_BinaryReader_0;

			// Token: 0x0400FF66 RID: 65382
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_19_Internal_String_BinaryReader_0;

			// Token: 0x0400FF67 RID: 65383
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_20_Internal_State_BinaryReader_0;

			// Token: 0x0400FF68 RID: 65384
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_21_Internal_String_BinaryReader_0;

			// Token: 0x0400FF69 RID: 65385
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_22_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FF6A RID: 65386
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_23_Internal_String_BinaryReader_0;

			// Token: 0x0400FF6B RID: 65387
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_24_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FF6C RID: 65388
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_25_Internal_String_BinaryReader_0;

			// Token: 0x0400FF6D RID: 65389
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_26_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FF6E RID: 65390
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_27_Internal_String_BinaryReader_0;

			// Token: 0x0400FF6F RID: 65391
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_28_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FF70 RID: 65392
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_29_Internal_String_BinaryReader_0;

			// Token: 0x0400FF71 RID: 65393
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_30_Internal_ResearchDroneV01_BinaryReader_0;

			// Token: 0x0400FF72 RID: 65394
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_31_Internal_String_String_0;

			// Token: 0x0400FF73 RID: 65395
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_32_Internal_String_BinaryReader_0;

			// Token: 0x0400FF74 RID: 65396
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_33_Internal_ResourceNodeV01_BinaryReader_0;

			// Token: 0x0400FF75 RID: 65397
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_34_Internal_String_BinaryReader_0;

			// Token: 0x0400FF76 RID: 65398
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0;

			// Token: 0x0400FF77 RID: 65399
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_36_Internal_String_BinaryReader_0;

			// Token: 0x0400FF78 RID: 65400
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_37_Internal_PrismaBarrierV01_BinaryReader_0;

			// Token: 0x0400FF79 RID: 65401
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_38_Internal_String_BinaryReader_0;

			// Token: 0x0400FF7A RID: 65402
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_39_Internal_SanctuaryRoomV01_BinaryReader_0;

			// Token: 0x0400FF7B RID: 65403
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_40_Internal_String_BinaryReader_0;

			// Token: 0x0400FF7C RID: 65404
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__37_41_Internal_SprinkleCanisterV01_BinaryReader_0;

			// Token: 0x0400FF7D RID: 65405
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_0_Internal_String_String_0;

			// Token: 0x0400FF7E RID: 65406
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_1_Internal_String_String_0;

			// Token: 0x0400FF7F RID: 65407
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FF80 RID: 65408
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_3_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FF81 RID: 65409
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FF82 RID: 65410
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_5_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FF83 RID: 65411
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_6_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FF84 RID: 65412
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_7_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FF85 RID: 65413
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_8_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FF86 RID: 65414
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_9_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FF87 RID: 65415
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_10_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FF88 RID: 65416
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_11_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FF89 RID: 65417
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_12_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FF8A RID: 65418
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_13_Internal_Void_BinaryWriter_GordoV01_0;

			// Token: 0x0400FF8B RID: 65419
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_14_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FF8C RID: 65420
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_15_Internal_Void_BinaryWriter_ResourceWaterV01_0;

			// Token: 0x0400FF8D RID: 65421
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_16_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FF8E RID: 65422
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_17_Internal_Void_BinaryWriter_TreasurePodV01_0;

			// Token: 0x0400FF8F RID: 65423
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_18_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FF90 RID: 65424
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_19_Internal_Void_BinaryWriter_State_0;

			// Token: 0x0400FF91 RID: 65425
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_20_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FF92 RID: 65426
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_21_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FF93 RID: 65427
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_22_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FF94 RID: 65428
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_23_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FF95 RID: 65429
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_24_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FF96 RID: 65430
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_25_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FF97 RID: 65431
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_26_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FF98 RID: 65432
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_27_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FF99 RID: 65433
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_28_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FF9A RID: 65434
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_29_Internal_Void_BinaryWriter_ResearchDroneV01_0;

			// Token: 0x0400FF9B RID: 65435
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_30_Internal_String_String_0;

			// Token: 0x0400FF9C RID: 65436
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_31_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FF9D RID: 65437
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_32_Internal_Void_BinaryWriter_ResourceNodeV01_0;

			// Token: 0x0400FF9E RID: 65438
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_33_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FF9F RID: 65439
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0;

			// Token: 0x0400FFA0 RID: 65440
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_35_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FFA1 RID: 65441
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0;

			// Token: 0x0400FFA2 RID: 65442
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_37_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FFA3 RID: 65443
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_38_Internal_Void_BinaryWriter_SanctuaryRoomV01_0;

			// Token: 0x0400FFA4 RID: 65444
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_39_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FFA5 RID: 65445
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__38_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0;

			// Token: 0x0400FFA6 RID: 65446
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_0_Internal_Void_Single_Single_0;

			// Token: 0x0400FFA7 RID: 65447
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_1_Internal_Void_Single_Single_0;

			// Token: 0x0400FFA8 RID: 65448
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_2_Internal_Void_Single_Single_0;

			// Token: 0x0400FFA9 RID: 65449
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_3_Internal_Void_Double_Double_0;

			// Token: 0x0400FFAA RID: 65450
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_4_Internal_Void_Double_Double_0;

			// Token: 0x0400FFAB RID: 65451
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_5_Internal_Void_GordoV01_GordoV01_0;

			// Token: 0x0400FFAC RID: 65452
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0;

			// Token: 0x0400FFAD RID: 65453
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_7_Internal_Void_TreasurePodV01_TreasurePodV01_0;

			// Token: 0x0400FFAE RID: 65454
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_8_Internal_Void_State_State_0;

			// Token: 0x0400FFAF RID: 65455
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_9_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FFB0 RID: 65456
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_10_Internal_Void_Int32_Int32_0;

			// Token: 0x0400FFB1 RID: 65457
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_11_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FFB2 RID: 65458
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_12_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FFB3 RID: 65459
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__40_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0;

			// Token: 0x0400FFB4 RID: 65460
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeFrom_b__41_0_Internal_PlacedGadgetV07_PlacedGadgetV06_0;
		}
	}
}
