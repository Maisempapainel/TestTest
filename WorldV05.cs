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
	// Token: 0x02000B03 RID: 2819
	public class WorldV05 : VersionedPersistedDataSet<WorldV04>
	{
		// Token: 0x0600E7F8 RID: 59384 RVA: 0x003CB128 File Offset: 0x003C9328
		// Note: this type is marked as 'beforefieldinit'.
		static WorldV05()
		{
			Il2CppClassPointerStore<WorldV05>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WorldV05");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV05>.NativeClassPtr);
			WorldV05.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "WorldTime");
			WorldV05.NativeFieldInfoPtr_WorldTimeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "WorldTimeStart");
			WorldV05.NativeFieldInfoPtr_WorldTimeFastForwarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "WorldTimeFastForwarded");
			WorldV05.NativeFieldInfoPtr_EconSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "EconSeed");
			WorldV05.NativeFieldInfoPtr_DailyOfferCreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "DailyOfferCreateTime");
			WorldV05.NativeFieldInfoPtr_LastOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "LastOfferRancherIds");
			WorldV05.NativeFieldInfoPtr_PendingOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "PendingOfferRancherIds");
			WorldV05.NativeFieldInfoPtr_WeatherUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "WeatherUntil");
			WorldV05.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "Weather");
			WorldV05.NativeFieldInfoPtr_EconSaturations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "EconSaturations");
			WorldV05.NativeFieldInfoPtr_PrevDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "PrevDayPlortValues");
			WorldV05.NativeFieldInfoPtr_CurrDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "CurrDayPlortValues");
			WorldV05.NativeFieldInfoPtr_AnimalSpawnerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "AnimalSpawnerTimes");
			WorldV05.NativeFieldInfoPtr_SpawnerTriggerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "SpawnerTriggerTimes");
			WorldV05.NativeFieldInfoPtr_Gordos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "Gordos");
			WorldV05.NativeFieldInfoPtr_ResourceSpawnerWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "ResourceSpawnerWater");
			WorldV05.NativeFieldInfoPtr_PlacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "PlacedGadgets");
			WorldV05.NativeFieldInfoPtr_TreasurePods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "TreasurePods");
			WorldV05.NativeFieldInfoPtr_Switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "Switches");
			WorldV05.NativeFieldInfoPtr_PuzzleSlotsFilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "PuzzleSlotsFilled");
			WorldV05.NativeFieldInfoPtr_PlortDepositorAmounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "PlortDepositorAmounts");
			WorldV05.NativeFieldInfoPtr_OccupiedPhaseSites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "OccupiedPhaseSites");
			WorldV05.NativeFieldInfoPtr_InitialDynamicObjectSpawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "InitialDynamicObjectSpawned");
			WorldV05.NativeFieldInfoPtr_ActiveGingerPatches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "ActiveGingerPatches");
			WorldV05.NativeFieldInfoPtr_ResearchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "ResearchDrones");
			WorldV05.NativeFieldInfoPtr_ResourceNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "ResourceNodes");
			WorldV05.NativeFieldInfoPtr_StabilizingFieldSpawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "StabilizingFieldSpawners");
			WorldV05.NativeFieldInfoPtr_PrismaDisruptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "PrismaDisruptions");
			WorldV05.NativeFieldInfoPtr_PrismaBarriers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "PrismaBarriers");
			WorldV05.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, 100691460);
			WorldV05.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, 100691461);
			WorldV05.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, 100691462);
			WorldV05.NativeMethodInfoPtr__ctor_Public_Void_WorldV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, 100691463);
			WorldV05.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, 100691464);
			WorldV05.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, 100691465);
			WorldV05.NativeMethodInfoPtr_Load_Public_Static_WorldV05_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, 100691466);
			WorldV05.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV05_WorldV05_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, 100691467);
			WorldV05.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, 100691468);
		}

		// Token: 0x17004A75 RID: 19061
		// (get) Token: 0x0600E7F9 RID: 59385 RVA: 0x003CB450 File Offset: 0x003C9650
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 295006, XrefRangeEnd = 295008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV05.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004A76 RID: 19062
		// (get) Token: 0x0600E7FA RID: 59386 RVA: 0x003CB494 File Offset: 0x003C9694
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV05.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E7FB RID: 59387 RVA: 0x003CB4DC File Offset: 0x003C96DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 295016, RefRangeEnd = 295020, XrefRangeStart = 295008, XrefRangeEnd = 295016, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV05() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV05>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E7FC RID: 59388 RVA: 0x003CB518 File Offset: 0x003C9718
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 295028, RefRangeEnd = 295029, XrefRangeStart = 295020, XrefRangeEnd = 295028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV05(WorldV04 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV05>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.NativeMethodInfoPtr__ctor_Public_Void_WorldV04_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E7FD RID: 59389 RVA: 0x003CB564 File Offset: 0x003C9764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 295029, XrefRangeEnd = 295620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV05.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E7FE RID: 59390 RVA: 0x003CB5B4 File Offset: 0x003C97B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 295620, XrefRangeEnd = 296174, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV05.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E7FF RID: 59391 RVA: 0x003CB604 File Offset: 0x003C9804
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 296186, RefRangeEnd = 296190, XrefRangeStart = 296174, XrefRangeEnd = 296186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WorldV05 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.NativeMethodInfoPtr_Load_Public_Static_WorldV05_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldV05>(intPtr3) : null;
		}

		// Token: 0x0600E800 RID: 59392 RVA: 0x003CB648 File Offset: 0x003C9848
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 296510, RefRangeEnd = 296514, XrefRangeStart = 296190, XrefRangeEnd = 296510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WorldV05 expected, WorldV05 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV05_WorldV05_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E801 RID: 59393 RVA: 0x003CB690 File Offset: 0x003C9890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 296514, XrefRangeEnd = 296580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(WorldV04 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV05.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV04_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E802 RID: 59394 RVA: 0x0007CBDB File Offset: 0x0007ADDB
		public WorldV05(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004A58 RID: 19032
		// (get) Token: 0x0600E803 RID: 59395 RVA: 0x003CB6E0 File Offset: 0x003C98E0
		// (set) Token: 0x0600E804 RID: 59396 RVA: 0x0007CBE4 File Offset: 0x0007ADE4
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17004A59 RID: 19033
		// (get) Token: 0x0600E805 RID: 59397 RVA: 0x003CB708 File Offset: 0x003C9908
		// (set) Token: 0x0600E806 RID: 59398 RVA: 0x0007CBFF File Offset: 0x0007ADFF
		public unsafe double WorldTimeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_WorldTimeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_WorldTimeStart)) = value;
			}
		}

		// Token: 0x17004A5A RID: 19034
		// (get) Token: 0x0600E807 RID: 59399 RVA: 0x003CB730 File Offset: 0x003C9930
		// (set) Token: 0x0600E808 RID: 59400 RVA: 0x0007CC1A File Offset: 0x0007AE1A
		public unsafe double WorldTimeFastForwarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_WorldTimeFastForwarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_WorldTimeFastForwarded)) = value;
			}
		}

		// Token: 0x17004A5B RID: 19035
		// (get) Token: 0x0600E809 RID: 59401 RVA: 0x003CB758 File Offset: 0x003C9958
		// (set) Token: 0x0600E80A RID: 59402 RVA: 0x0007CC35 File Offset: 0x0007AE35
		public unsafe float EconSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_EconSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_EconSeed)) = value;
			}
		}

		// Token: 0x17004A5C RID: 19036
		// (get) Token: 0x0600E80B RID: 59403 RVA: 0x003CB780 File Offset: 0x003C9980
		// (set) Token: 0x0600E80C RID: 59404 RVA: 0x0007CC50 File Offset: 0x0007AE50
		public unsafe double DailyOfferCreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_DailyOfferCreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_DailyOfferCreateTime)) = value;
			}
		}

		// Token: 0x17004A5D RID: 19037
		// (get) Token: 0x0600E80D RID: 59405 RVA: 0x003CB7A8 File Offset: 0x003C99A8
		// (set) Token: 0x0600E80E RID: 59406 RVA: 0x0007CC6B File Offset: 0x0007AE6B
		public unsafe List<string> LastOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_LastOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_LastOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A5E RID: 19038
		// (get) Token: 0x0600E80F RID: 59407 RVA: 0x003CB7D8 File Offset: 0x003C99D8
		// (set) Token: 0x0600E810 RID: 59408 RVA: 0x0007CC8A File Offset: 0x0007AE8A
		public unsafe List<string> PendingOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PendingOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PendingOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A5F RID: 19039
		// (get) Token: 0x0600E811 RID: 59409 RVA: 0x003CB808 File Offset: 0x003C9A08
		// (set) Token: 0x0600E812 RID: 59410 RVA: 0x0007CCA9 File Offset: 0x0007AEA9
		public unsafe double WeatherUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_WeatherUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_WeatherUntil)) = value;
			}
		}

		// Token: 0x17004A60 RID: 19040
		// (get) Token: 0x0600E813 RID: 59411 RVA: 0x003CB830 File Offset: 0x003C9A30
		// (set) Token: 0x0600E814 RID: 59412 RVA: 0x0007CCC4 File Offset: 0x0007AEC4
		public unsafe AmbianceDirector.Weather Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_Weather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_Weather)) = value;
			}
		}

		// Token: 0x17004A61 RID: 19041
		// (get) Token: 0x0600E815 RID: 59413 RVA: 0x003CB858 File Offset: 0x003C9A58
		// (set) Token: 0x0600E816 RID: 59414 RVA: 0x0007CCDF File Offset: 0x0007AEDF
		public unsafe Dictionary<int, float> EconSaturations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_EconSaturations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_EconSaturations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A62 RID: 19042
		// (get) Token: 0x0600E817 RID: 59415 RVA: 0x003CB888 File Offset: 0x003C9A88
		// (set) Token: 0x0600E818 RID: 59416 RVA: 0x0007CCFE File Offset: 0x0007AEFE
		public unsafe Dictionary<int, float> PrevDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PrevDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PrevDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A63 RID: 19043
		// (get) Token: 0x0600E819 RID: 59417 RVA: 0x003CB8B8 File Offset: 0x003C9AB8
		// (set) Token: 0x0600E81A RID: 59418 RVA: 0x0007CD1D File Offset: 0x0007AF1D
		public unsafe Dictionary<int, float> CurrDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_CurrDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_CurrDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A64 RID: 19044
		// (get) Token: 0x0600E81B RID: 59419 RVA: 0x003CB8E8 File Offset: 0x003C9AE8
		// (set) Token: 0x0600E81C RID: 59420 RVA: 0x0007CD3C File Offset: 0x0007AF3C
		public unsafe Dictionary<Vector3V01, double> AnimalSpawnerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_AnimalSpawnerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_AnimalSpawnerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A65 RID: 19045
		// (get) Token: 0x0600E81D RID: 59421 RVA: 0x003CB918 File Offset: 0x003C9B18
		// (set) Token: 0x0600E81E RID: 59422 RVA: 0x0007CD5B File Offset: 0x0007AF5B
		public unsafe Dictionary<Vector3V01, double> SpawnerTriggerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_SpawnerTriggerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_SpawnerTriggerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A66 RID: 19046
		// (get) Token: 0x0600E81F RID: 59423 RVA: 0x003CB948 File Offset: 0x003C9B48
		// (set) Token: 0x0600E820 RID: 59424 RVA: 0x0007CD7A File Offset: 0x0007AF7A
		public unsafe Dictionary<string, GordoV01> Gordos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_Gordos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_Gordos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A67 RID: 19047
		// (get) Token: 0x0600E821 RID: 59425 RVA: 0x003CB978 File Offset: 0x003C9B78
		// (set) Token: 0x0600E822 RID: 59426 RVA: 0x0007CD99 File Offset: 0x0007AF99
		public unsafe Dictionary<Vector3V01, ResourceWaterV01> ResourceSpawnerWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_ResourceSpawnerWater);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, ResourceWaterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_ResourceSpawnerWater), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A68 RID: 19048
		// (get) Token: 0x0600E823 RID: 59427 RVA: 0x003CB9A8 File Offset: 0x003C9BA8
		// (set) Token: 0x0600E824 RID: 59428 RVA: 0x0007CDB8 File Offset: 0x0007AFB8
		public unsafe List<PlacedGadgetV06> PlacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PlacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PlacedGadgetV06>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PlacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A69 RID: 19049
		// (get) Token: 0x0600E825 RID: 59429 RVA: 0x003CB9D8 File Offset: 0x003C9BD8
		// (set) Token: 0x0600E826 RID: 59430 RVA: 0x0007CDD7 File Offset: 0x0007AFD7
		public unsafe Dictionary<string, TreasurePodV01> TreasurePods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_TreasurePods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_TreasurePods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A6A RID: 19050
		// (get) Token: 0x0600E827 RID: 59431 RVA: 0x003CBA08 File Offset: 0x003C9C08
		// (set) Token: 0x0600E828 RID: 59432 RVA: 0x0007CDF6 File Offset: 0x0007AFF6
		public unsafe Dictionary<string, SwitchHandler.State> Switches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_Switches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SwitchHandler.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_Switches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A6B RID: 19051
		// (get) Token: 0x0600E829 RID: 59433 RVA: 0x003CBA38 File Offset: 0x003C9C38
		// (set) Token: 0x0600E82A RID: 59434 RVA: 0x0007CE15 File Offset: 0x0007B015
		public unsafe Dictionary<string, bool> PuzzleSlotsFilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PuzzleSlotsFilled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PuzzleSlotsFilled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A6C RID: 19052
		// (get) Token: 0x0600E82B RID: 59435 RVA: 0x003CBA68 File Offset: 0x003C9C68
		// (set) Token: 0x0600E82C RID: 59436 RVA: 0x0007CE34 File Offset: 0x0007B034
		public unsafe Dictionary<string, int> PlortDepositorAmounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PlortDepositorAmounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PlortDepositorAmounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A6D RID: 19053
		// (get) Token: 0x0600E82D RID: 59437 RVA: 0x003CBA98 File Offset: 0x003C9C98
		// (set) Token: 0x0600E82E RID: 59438 RVA: 0x0007CE53 File Offset: 0x0007B053
		public unsafe Dictionary<string, bool> OccupiedPhaseSites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_OccupiedPhaseSites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_OccupiedPhaseSites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A6E RID: 19054
		// (get) Token: 0x0600E82F RID: 59439 RVA: 0x003CBAC8 File Offset: 0x003C9CC8
		// (set) Token: 0x0600E830 RID: 59440 RVA: 0x0007CE72 File Offset: 0x0007B072
		public unsafe Dictionary<string, bool> InitialDynamicObjectSpawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_InitialDynamicObjectSpawned);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_InitialDynamicObjectSpawned), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A6F RID: 19055
		// (get) Token: 0x0600E831 RID: 59441 RVA: 0x003CBAF8 File Offset: 0x003C9CF8
		// (set) Token: 0x0600E832 RID: 59442 RVA: 0x0007CE91 File Offset: 0x0007B091
		public unsafe List<string> ActiveGingerPatches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_ActiveGingerPatches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_ActiveGingerPatches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A70 RID: 19056
		// (get) Token: 0x0600E833 RID: 59443 RVA: 0x003CBB28 File Offset: 0x003C9D28
		// (set) Token: 0x0600E834 RID: 59444 RVA: 0x0007CEB0 File Offset: 0x0007B0B0
		public unsafe Dictionary<string, ResearchDroneV01> ResearchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_ResearchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_ResearchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A71 RID: 19057
		// (get) Token: 0x0600E835 RID: 59445 RVA: 0x003CBB58 File Offset: 0x003C9D58
		// (set) Token: 0x0600E836 RID: 59446 RVA: 0x0007CECF File Offset: 0x0007B0CF
		public unsafe Dictionary<string, ResourceNodeV01> ResourceNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_ResourceNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceNodeV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_ResourceNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A72 RID: 19058
		// (get) Token: 0x0600E837 RID: 59447 RVA: 0x003CBB88 File Offset: 0x003C9D88
		// (set) Token: 0x0600E838 RID: 59448 RVA: 0x0007CEEE File Offset: 0x0007B0EE
		public unsafe Dictionary<string, StabilizingFieldSpawnerV01> StabilizingFieldSpawners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_StabilizingFieldSpawners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StabilizingFieldSpawnerV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_StabilizingFieldSpawners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A73 RID: 19059
		// (get) Token: 0x0600E839 RID: 59449 RVA: 0x003CBBB8 File Offset: 0x003C9DB8
		// (set) Token: 0x0600E83A RID: 59450 RVA: 0x0007CF0D File Offset: 0x0007B10D
		public unsafe PrismaDisruptionsV01 PrismaDisruptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PrismaDisruptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PrismaDisruptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A74 RID: 19060
		// (get) Token: 0x0600E83B RID: 59451 RVA: 0x003CBBE8 File Offset: 0x003C9DE8
		// (set) Token: 0x0600E83C RID: 59452 RVA: 0x0007CF2C File Offset: 0x0007B12C
		public unsafe Dictionary<string, PrismaBarrierV01> PrismaBarriers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PrismaBarriers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PrismaBarrierV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV05.NativeFieldInfoPtr_PrismaBarriers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040096AA RID: 38570
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x040096AB RID: 38571
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeStart;

		// Token: 0x040096AC RID: 38572
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeFastForwarded;

		// Token: 0x040096AD RID: 38573
		private static readonly IntPtr NativeFieldInfoPtr_EconSeed;

		// Token: 0x040096AE RID: 38574
		private static readonly IntPtr NativeFieldInfoPtr_DailyOfferCreateTime;

		// Token: 0x040096AF RID: 38575
		private static readonly IntPtr NativeFieldInfoPtr_LastOfferRancherIds;

		// Token: 0x040096B0 RID: 38576
		private static readonly IntPtr NativeFieldInfoPtr_PendingOfferRancherIds;

		// Token: 0x040096B1 RID: 38577
		private static readonly IntPtr NativeFieldInfoPtr_WeatherUntil;

		// Token: 0x040096B2 RID: 38578
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x040096B3 RID: 38579
		private static readonly IntPtr NativeFieldInfoPtr_EconSaturations;

		// Token: 0x040096B4 RID: 38580
		private static readonly IntPtr NativeFieldInfoPtr_PrevDayPlortValues;

		// Token: 0x040096B5 RID: 38581
		private static readonly IntPtr NativeFieldInfoPtr_CurrDayPlortValues;

		// Token: 0x040096B6 RID: 38582
		private static readonly IntPtr NativeFieldInfoPtr_AnimalSpawnerTimes;

		// Token: 0x040096B7 RID: 38583
		private static readonly IntPtr NativeFieldInfoPtr_SpawnerTriggerTimes;

		// Token: 0x040096B8 RID: 38584
		private static readonly IntPtr NativeFieldInfoPtr_Gordos;

		// Token: 0x040096B9 RID: 38585
		private static readonly IntPtr NativeFieldInfoPtr_ResourceSpawnerWater;

		// Token: 0x040096BA RID: 38586
		private static readonly IntPtr NativeFieldInfoPtr_PlacedGadgets;

		// Token: 0x040096BB RID: 38587
		private static readonly IntPtr NativeFieldInfoPtr_TreasurePods;

		// Token: 0x040096BC RID: 38588
		private static readonly IntPtr NativeFieldInfoPtr_Switches;

		// Token: 0x040096BD RID: 38589
		private static readonly IntPtr NativeFieldInfoPtr_PuzzleSlotsFilled;

		// Token: 0x040096BE RID: 38590
		private static readonly IntPtr NativeFieldInfoPtr_PlortDepositorAmounts;

		// Token: 0x040096BF RID: 38591
		private static readonly IntPtr NativeFieldInfoPtr_OccupiedPhaseSites;

		// Token: 0x040096C0 RID: 38592
		private static readonly IntPtr NativeFieldInfoPtr_InitialDynamicObjectSpawned;

		// Token: 0x040096C1 RID: 38593
		private static readonly IntPtr NativeFieldInfoPtr_ActiveGingerPatches;

		// Token: 0x040096C2 RID: 38594
		private static readonly IntPtr NativeFieldInfoPtr_ResearchDrones;

		// Token: 0x040096C3 RID: 38595
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodes;

		// Token: 0x040096C4 RID: 38596
		private static readonly IntPtr NativeFieldInfoPtr_StabilizingFieldSpawners;

		// Token: 0x040096C5 RID: 38597
		private static readonly IntPtr NativeFieldInfoPtr_PrismaDisruptions;

		// Token: 0x040096C6 RID: 38598
		private static readonly IntPtr NativeFieldInfoPtr_PrismaBarriers;

		// Token: 0x040096C7 RID: 38599
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040096C8 RID: 38600
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040096C9 RID: 38601
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040096CA RID: 38602
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WorldV04_0;

		// Token: 0x040096CB RID: 38603
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040096CC RID: 38604
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040096CD RID: 38605
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WorldV05_BinaryReader_0;

		// Token: 0x040096CE RID: 38606
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV05_WorldV05_0;

		// Token: 0x040096CF RID: 38607
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV04_0;

		// Token: 0x02001708 RID: 5896
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.WorldV05+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018925 RID: 100645 RVA: 0x005C3B24 File Offset: 0x005C1D24
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldV05>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr);
				WorldV05.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9");
				WorldV05.__c.NativeFieldInfoPtr___9__35_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_0");
				WorldV05.__c.NativeFieldInfoPtr___9__35_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_1");
				WorldV05.__c.NativeFieldInfoPtr___9__35_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_2");
				WorldV05.__c.NativeFieldInfoPtr___9__35_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_3");
				WorldV05.__c.NativeFieldInfoPtr___9__35_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_4");
				WorldV05.__c.NativeFieldInfoPtr___9__35_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_5");
				WorldV05.__c.NativeFieldInfoPtr___9__35_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_6");
				WorldV05.__c.NativeFieldInfoPtr___9__35_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_7");
				WorldV05.__c.NativeFieldInfoPtr___9__35_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_8");
				WorldV05.__c.NativeFieldInfoPtr___9__35_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_9");
				WorldV05.__c.NativeFieldInfoPtr___9__35_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_10");
				WorldV05.__c.NativeFieldInfoPtr___9__35_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_11");
				WorldV05.__c.NativeFieldInfoPtr___9__35_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_12");
				WorldV05.__c.NativeFieldInfoPtr___9__35_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_13");
				WorldV05.__c.NativeFieldInfoPtr___9__35_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_14");
				WorldV05.__c.NativeFieldInfoPtr___9__35_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_15");
				WorldV05.__c.NativeFieldInfoPtr___9__35_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_16");
				WorldV05.__c.NativeFieldInfoPtr___9__35_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_17");
				WorldV05.__c.NativeFieldInfoPtr___9__35_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_18");
				WorldV05.__c.NativeFieldInfoPtr___9__35_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_19");
				WorldV05.__c.NativeFieldInfoPtr___9__35_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_20");
				WorldV05.__c.NativeFieldInfoPtr___9__35_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_21");
				WorldV05.__c.NativeFieldInfoPtr___9__35_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_22");
				WorldV05.__c.NativeFieldInfoPtr___9__35_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_23");
				WorldV05.__c.NativeFieldInfoPtr___9__35_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_24");
				WorldV05.__c.NativeFieldInfoPtr___9__35_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_25");
				WorldV05.__c.NativeFieldInfoPtr___9__35_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_26");
				WorldV05.__c.NativeFieldInfoPtr___9__35_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_27");
				WorldV05.__c.NativeFieldInfoPtr___9__35_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_28");
				WorldV05.__c.NativeFieldInfoPtr___9__35_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_29");
				WorldV05.__c.NativeFieldInfoPtr___9__35_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_30");
				WorldV05.__c.NativeFieldInfoPtr___9__35_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_31");
				WorldV05.__c.NativeFieldInfoPtr___9__35_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_32");
				WorldV05.__c.NativeFieldInfoPtr___9__35_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_33");
				WorldV05.__c.NativeFieldInfoPtr___9__35_34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_34");
				WorldV05.__c.NativeFieldInfoPtr___9__35_35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_35");
				WorldV05.__c.NativeFieldInfoPtr___9__35_36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_36");
				WorldV05.__c.NativeFieldInfoPtr___9__35_37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__35_37");
				WorldV05.__c.NativeFieldInfoPtr___9__36_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_0");
				WorldV05.__c.NativeFieldInfoPtr___9__36_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_1");
				WorldV05.__c.NativeFieldInfoPtr___9__36_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_2");
				WorldV05.__c.NativeFieldInfoPtr___9__36_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_3");
				WorldV05.__c.NativeFieldInfoPtr___9__36_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_4");
				WorldV05.__c.NativeFieldInfoPtr___9__36_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_5");
				WorldV05.__c.NativeFieldInfoPtr___9__36_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_6");
				WorldV05.__c.NativeFieldInfoPtr___9__36_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_7");
				WorldV05.__c.NativeFieldInfoPtr___9__36_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_8");
				WorldV05.__c.NativeFieldInfoPtr___9__36_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_9");
				WorldV05.__c.NativeFieldInfoPtr___9__36_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_10");
				WorldV05.__c.NativeFieldInfoPtr___9__36_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_11");
				WorldV05.__c.NativeFieldInfoPtr___9__36_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_12");
				WorldV05.__c.NativeFieldInfoPtr___9__36_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_13");
				WorldV05.__c.NativeFieldInfoPtr___9__36_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_14");
				WorldV05.__c.NativeFieldInfoPtr___9__36_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_15");
				WorldV05.__c.NativeFieldInfoPtr___9__36_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_16");
				WorldV05.__c.NativeFieldInfoPtr___9__36_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_17");
				WorldV05.__c.NativeFieldInfoPtr___9__36_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_18");
				WorldV05.__c.NativeFieldInfoPtr___9__36_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_19");
				WorldV05.__c.NativeFieldInfoPtr___9__36_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_20");
				WorldV05.__c.NativeFieldInfoPtr___9__36_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_21");
				WorldV05.__c.NativeFieldInfoPtr___9__36_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_22");
				WorldV05.__c.NativeFieldInfoPtr___9__36_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_23");
				WorldV05.__c.NativeFieldInfoPtr___9__36_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_24");
				WorldV05.__c.NativeFieldInfoPtr___9__36_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_25");
				WorldV05.__c.NativeFieldInfoPtr___9__36_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_26");
				WorldV05.__c.NativeFieldInfoPtr___9__36_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_27");
				WorldV05.__c.NativeFieldInfoPtr___9__36_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_28");
				WorldV05.__c.NativeFieldInfoPtr___9__36_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_29");
				WorldV05.__c.NativeFieldInfoPtr___9__36_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_30");
				WorldV05.__c.NativeFieldInfoPtr___9__36_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_31");
				WorldV05.__c.NativeFieldInfoPtr___9__36_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_32");
				WorldV05.__c.NativeFieldInfoPtr___9__36_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_33");
				WorldV05.__c.NativeFieldInfoPtr___9__36_34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_34");
				WorldV05.__c.NativeFieldInfoPtr___9__36_35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_35");
				WorldV05.__c.NativeFieldInfoPtr___9__36_36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__36_36");
				WorldV05.__c.NativeFieldInfoPtr___9__38_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_0");
				WorldV05.__c.NativeFieldInfoPtr___9__38_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_1");
				WorldV05.__c.NativeFieldInfoPtr___9__38_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_2");
				WorldV05.__c.NativeFieldInfoPtr___9__38_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_3");
				WorldV05.__c.NativeFieldInfoPtr___9__38_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_4");
				WorldV05.__c.NativeFieldInfoPtr___9__38_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_5");
				WorldV05.__c.NativeFieldInfoPtr___9__38_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_6");
				WorldV05.__c.NativeFieldInfoPtr___9__38_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_7");
				WorldV05.__c.NativeFieldInfoPtr___9__38_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_8");
				WorldV05.__c.NativeFieldInfoPtr___9__38_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_9");
				WorldV05.__c.NativeFieldInfoPtr___9__38_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_10");
				WorldV05.__c.NativeFieldInfoPtr___9__38_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_11");
				WorldV05.__c.NativeFieldInfoPtr___9__38_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_12");
				WorldV05.__c.NativeFieldInfoPtr___9__38_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__38_13");
				WorldV05.__c.NativeFieldInfoPtr___9__39_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, "<>9__39_0");
				WorldV05.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691470);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691471);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691472);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691473);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_3_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691474);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691475);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_5_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691476);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_6_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691477);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_7_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691478);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_8_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691479);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_9_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691480);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_10_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691481);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_11_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691482);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_12_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691483);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_13_Internal_GordoV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691484);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_14_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691485);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_15_Internal_ResourceWaterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691486);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_16_Internal_PlacedGadgetV06_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691487);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_17_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691488);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_18_Internal_TreasurePodV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691489);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_19_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691490);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_20_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691491);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_21_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691492);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_22_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691493);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_23_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691494);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_24_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691495);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_25_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691496);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_26_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691497);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_27_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691498);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_28_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691499);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_29_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691500);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_30_Internal_ResearchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691501);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_31_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691502);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_32_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691503);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_33_Internal_ResourceNodeV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691504);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_34_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691505);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691506);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_36_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691507);
				WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_37_Internal_PrismaBarrierV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691508);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691509);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691510);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691511);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_3_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691512);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691513);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_5_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691514);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_6_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691515);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_7_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691516);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_8_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691517);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_9_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691518);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_10_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691519);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_11_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691520);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_12_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691521);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_13_Internal_Void_BinaryWriter_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691522);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_14_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691523);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_15_Internal_Void_BinaryWriter_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691524);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_16_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691525);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_17_Internal_Void_BinaryWriter_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691526);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_18_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691527);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_19_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691528);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_20_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691529);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_21_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691530);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_22_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691531);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_23_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691532);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_24_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691533);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_25_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691534);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_26_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691535);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_27_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691536);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_28_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691537);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_29_Internal_Void_BinaryWriter_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691538);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_30_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691539);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_31_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691540);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_32_Internal_Void_BinaryWriter_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691541);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_33_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691542);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691543);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_35_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691544);
				WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691545);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_0_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691546);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_1_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691547);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_2_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691548);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691549);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_4_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691550);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_5_Internal_Void_GordoV01_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691551);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691552);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_7_Internal_Void_TreasurePodV01_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691553);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_8_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691554);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_9_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691555);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_10_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691556);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_11_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691557);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_12_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691558);
				WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691559);
				WorldV05.__c.NativeMethodInfoPtr__UpgradeFrom_b__39_0_Internal_PlacedGadgetV06_PlacedGadgetV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr, 100691560);
			}

			// Token: 0x06018926 RID: 100646 RVA: 0x005C4988 File Offset: 0x005C2B88
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV05.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018927 RID: 100647 RVA: 0x005C49C4 File Offset: 0x005C2BC4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018928 RID: 100648 RVA: 0x005C4A0C File Offset: 0x005C2C0C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018929 RID: 100649 RVA: 0x005C4A54 File Offset: 0x005C2C54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__35_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601892A RID: 100650 RVA: 0x005C4AA4 File Offset: 0x005C2CA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__35_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_3_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601892B RID: 100651 RVA: 0x005C4AF4 File Offset: 0x005C2CF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__35_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601892C RID: 100652 RVA: 0x005C4B44 File Offset: 0x005C2D44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__35_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_5_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601892D RID: 100653 RVA: 0x005C4B94 File Offset: 0x005C2D94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__35_6(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_6_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601892E RID: 100654 RVA: 0x005C4BE4 File Offset: 0x005C2DE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__35_7(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_7_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601892F RID: 100655 RVA: 0x005C4C34 File Offset: 0x005C2E34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294985, XrefRangeEnd = 294986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__35_8(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_8_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018930 RID: 100656 RVA: 0x005C4C84 File Offset: 0x005C2E84
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__35_9(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_9_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018931 RID: 100657 RVA: 0x005C4CD4 File Offset: 0x005C2ED4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__35_10(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_10_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018932 RID: 100658 RVA: 0x005C4D24 File Offset: 0x005C2F24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__35_11(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_11_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018933 RID: 100659 RVA: 0x005C4D74 File Offset: 0x005C2F74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_12(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_12_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018934 RID: 100660 RVA: 0x005C4DBC File Offset: 0x005C2FBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GordoV01 _LoadData_b__35_13(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_13_Internal_GordoV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoV01>(intPtr3) : null;
			}

			// Token: 0x06018935 RID: 100661 RVA: 0x005C4E0C File Offset: 0x005C300C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__35_14(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_14_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018936 RID: 100662 RVA: 0x005C4E5C File Offset: 0x005C305C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceWaterV01 _LoadData_b__35_15(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_15_Internal_ResourceWaterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceWaterV01>(intPtr3) : null;
			}

			// Token: 0x06018937 RID: 100663 RVA: 0x005C4EAC File Offset: 0x005C30AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294986, XrefRangeEnd = 294987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV06 _LoadData_b__35_16(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_16_Internal_PlacedGadgetV06_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV06>(intPtr3) : null;
			}

			// Token: 0x06018938 RID: 100664 RVA: 0x005C4EFC File Offset: 0x005C30FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_17(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_17_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018939 RID: 100665 RVA: 0x005C4F44 File Offset: 0x005C3144
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreasurePodV01 _LoadData_b__35_18(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_18_Internal_TreasurePodV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodV01>(intPtr3) : null;
			}

			// Token: 0x0601893A RID: 100666 RVA: 0x005C4F94 File Offset: 0x005C3194
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_19(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_19_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601893B RID: 100667 RVA: 0x005C4FDC File Offset: 0x005C31DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SwitchHandler.State _LoadData_b__35_20(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_20_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601893C RID: 100668 RVA: 0x005C502C File Offset: 0x005C322C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_21(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_21_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601893D RID: 100669 RVA: 0x005C5074 File Offset: 0x005C3274
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__35_22(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_22_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601893E RID: 100670 RVA: 0x005C50C4 File Offset: 0x005C32C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_23(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_23_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601893F RID: 100671 RVA: 0x005C510C File Offset: 0x005C330C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__35_24(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_24_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018940 RID: 100672 RVA: 0x005C515C File Offset: 0x005C335C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_25(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_25_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018941 RID: 100673 RVA: 0x005C51A4 File Offset: 0x005C33A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__35_26(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_26_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018942 RID: 100674 RVA: 0x005C51F4 File Offset: 0x005C33F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_27(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_27_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018943 RID: 100675 RVA: 0x005C523C File Offset: 0x005C343C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__35_28(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_28_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018944 RID: 100676 RVA: 0x005C528C File Offset: 0x005C348C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_29(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_29_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018945 RID: 100677 RVA: 0x005C52D4 File Offset: 0x005C34D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResearchDroneV01 _LoadData_b__35_30(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_30_Internal_ResearchDroneV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneV01>(intPtr3) : null;
			}

			// Token: 0x06018946 RID: 100678 RVA: 0x005C5324 File Offset: 0x005C3524
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_31(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_31_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018947 RID: 100679 RVA: 0x005C536C File Offset: 0x005C356C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_32(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_32_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018948 RID: 100680 RVA: 0x005C53B4 File Offset: 0x005C35B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceNodeV01 _LoadData_b__35_33(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_33_Internal_ResourceNodeV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr3) : null;
			}

			// Token: 0x06018949 RID: 100681 RVA: 0x005C5404 File Offset: 0x005C3604
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_34(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_34_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601894A RID: 100682 RVA: 0x005C544C File Offset: 0x005C364C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294987, XrefRangeEnd = 294988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StabilizingFieldSpawnerV01 _LoadData_b__35_35(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StabilizingFieldSpawnerV01>(intPtr3) : null;
			}

			// Token: 0x0601894B RID: 100683 RVA: 0x005C549C File Offset: 0x005C369C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__35_36(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_36_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601894C RID: 100684 RVA: 0x005C54E4 File Offset: 0x005C36E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294988, XrefRangeEnd = 294989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PrismaBarrierV01 _LoadData_b__35_37(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__LoadData_b__35_37_Internal_PrismaBarrierV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaBarrierV01>(intPtr3) : null;
			}

			// Token: 0x0601894D RID: 100685 RVA: 0x005C5534 File Offset: 0x005C3734
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__36_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601894E RID: 100686 RVA: 0x005C557C File Offset: 0x005C377C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__36_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601894F RID: 100687 RVA: 0x005C55C4 File Offset: 0x005C37C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018950 RID: 100688 RVA: 0x005C5614 File Offset: 0x005C3814
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_3(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_3_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018951 RID: 100689 RVA: 0x005C5664 File Offset: 0x005C3864
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_4(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018952 RID: 100690 RVA: 0x005C56B4 File Offset: 0x005C38B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_5(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_5_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018953 RID: 100691 RVA: 0x005C5704 File Offset: 0x005C3904
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_6(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_6_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018954 RID: 100692 RVA: 0x005C5754 File Offset: 0x005C3954
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_7(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_7_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018955 RID: 100693 RVA: 0x005C57A4 File Offset: 0x005C39A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_8(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_8_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018956 RID: 100694 RVA: 0x005C57F8 File Offset: 0x005C39F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_9(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_9_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018957 RID: 100695 RVA: 0x005C5848 File Offset: 0x005C3A48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_10(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_10_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018958 RID: 100696 RVA: 0x005C589C File Offset: 0x005C3A9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_11(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_11_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018959 RID: 100697 RVA: 0x005C58EC File Offset: 0x005C3AEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_12(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_12_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601895A RID: 100698 RVA: 0x005C5940 File Offset: 0x005C3B40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_13(BinaryWriter w, GordoV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_13_Internal_Void_BinaryWriter_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601895B RID: 100699 RVA: 0x005C5994 File Offset: 0x005C3B94
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_14(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_14_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601895C RID: 100700 RVA: 0x005C59E8 File Offset: 0x005C3BE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_15(BinaryWriter w, ResourceWaterV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_15_Internal_Void_BinaryWriter_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601895D RID: 100701 RVA: 0x005C5A3C File Offset: 0x005C3C3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_16(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_16_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601895E RID: 100702 RVA: 0x005C5A90 File Offset: 0x005C3C90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_17(BinaryWriter w, TreasurePodV01 tp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_17_Internal_Void_BinaryWriter_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601895F RID: 100703 RVA: 0x005C5AE4 File Offset: 0x005C3CE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_18(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_18_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018960 RID: 100704 RVA: 0x005C5B38 File Offset: 0x005C3D38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_19(BinaryWriter w, SwitchHandler.State val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_19_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018961 RID: 100705 RVA: 0x005C5B88 File Offset: 0x005C3D88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_20(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_20_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018962 RID: 100706 RVA: 0x005C5BDC File Offset: 0x005C3DDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_21(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_21_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018963 RID: 100707 RVA: 0x005C5C2C File Offset: 0x005C3E2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_22(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_22_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018964 RID: 100708 RVA: 0x005C5C80 File Offset: 0x005C3E80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_23(BinaryWriter w, int val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_23_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018965 RID: 100709 RVA: 0x005C5CD0 File Offset: 0x005C3ED0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_24(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_24_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018966 RID: 100710 RVA: 0x005C5D24 File Offset: 0x005C3F24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_25(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_25_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018967 RID: 100711 RVA: 0x005C5D74 File Offset: 0x005C3F74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_26(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_26_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018968 RID: 100712 RVA: 0x005C5DC8 File Offset: 0x005C3FC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_27(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_27_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018969 RID: 100713 RVA: 0x005C5E18 File Offset: 0x005C4018
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_28(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_28_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601896A RID: 100714 RVA: 0x005C5E6C File Offset: 0x005C406C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_29(BinaryWriter w, ResearchDroneV01 drone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drone);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_29_Internal_Void_BinaryWriter_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601896B RID: 100715 RVA: 0x005C5EC0 File Offset: 0x005C40C0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__36_30(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_30_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601896C RID: 100716 RVA: 0x005C5F08 File Offset: 0x005C4108
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_31(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_31_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601896D RID: 100717 RVA: 0x005C5F5C File Offset: 0x005C415C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_32(BinaryWriter w, ResourceNodeV01 node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_32_Internal_Void_BinaryWriter_ResourceNodeV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601896E RID: 100718 RVA: 0x005C5FB0 File Offset: 0x005C41B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_33(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_33_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601896F RID: 100719 RVA: 0x005C6004 File Offset: 0x005C4204
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_34(BinaryWriter w, StabilizingFieldSpawnerV01 spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018970 RID: 100720 RVA: 0x005C6058 File Offset: 0x005C4258
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_35(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_35_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018971 RID: 100721 RVA: 0x005C60AC File Offset: 0x005C42AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__36_36(BinaryWriter w, PrismaBarrierV01 spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__WriteData_b__36_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018972 RID: 100722 RVA: 0x005C6100 File Offset: 0x005C4300
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_0(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_0_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018973 RID: 100723 RVA: 0x005C614C File Offset: 0x005C434C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_1(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_1_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018974 RID: 100724 RVA: 0x005C6198 File Offset: 0x005C4398
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_2(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_2_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018975 RID: 100725 RVA: 0x005C61E4 File Offset: 0x005C43E4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018976 RID: 100726 RVA: 0x005C6230 File Offset: 0x005C4430
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_4(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_4_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018977 RID: 100727 RVA: 0x005C627C File Offset: 0x005C447C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_5(GordoV01 e, GordoV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_5_Internal_Void_GordoV01_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018978 RID: 100728 RVA: 0x005C62D0 File Offset: 0x005C44D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_6(ResourceWaterV01 e, ResourceWaterV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018979 RID: 100729 RVA: 0x005C6324 File Offset: 0x005C4524
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294989, XrefRangeEnd = 294990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_7(TreasurePodV01 e, TreasurePodV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_7_Internal_Void_TreasurePodV01_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601897A RID: 100730 RVA: 0x005C6378 File Offset: 0x005C4578
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_8(SwitchHandler.State e, SwitchHandler.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_8_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601897B RID: 100731 RVA: 0x005C63C4 File Offset: 0x005C45C4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_9(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_9_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601897C RID: 100732 RVA: 0x005C6410 File Offset: 0x005C4610
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_10(int e, int a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_10_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601897D RID: 100733 RVA: 0x005C645C File Offset: 0x005C465C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_11(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_11_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601897E RID: 100734 RVA: 0x005C64A8 File Offset: 0x005C46A8
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_12(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_12_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601897F RID: 100735 RVA: 0x005C64F4 File Offset: 0x005C46F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__38_13(ResearchDroneV01 droneExpected, ResearchDroneV01 droneActual)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneExpected);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneActual);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__AssertAreEqual_b__38_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018980 RID: 100736 RVA: 0x005C6548 File Offset: 0x005C4748
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294990, XrefRangeEnd = 295006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV06 _UpgradeFrom_b__39_0(PlacedGadgetV02 gadgetV02)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetV02);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV05.__c.NativeMethodInfoPtr__UpgradeFrom_b__39_0_Internal_PlacedGadgetV06_PlacedGadgetV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV06>(intPtr3) : null;
			}

			// Token: 0x06018981 RID: 100737 RVA: 0x000CE6CE File Offset: 0x000CC8CE
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007DD8 RID: 32216
			// (get) Token: 0x06018982 RID: 100738 RVA: 0x005C6598 File Offset: 0x005C4798
			// (set) Token: 0x06018983 RID: 100739 RVA: 0x000CE6D7 File Offset: 0x000CC8D7
			public unsafe static WorldV05.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV05.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DD9 RID: 32217
			// (get) Token: 0x06018984 RID: 100740 RVA: 0x005C65C0 File Offset: 0x005C47C0
			// (set) Token: 0x06018985 RID: 100741 RVA: 0x000CE6E9 File Offset: 0x000CC8E9
			public unsafe static Func<string, string> __9__35_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DDA RID: 32218
			// (get) Token: 0x06018986 RID: 100742 RVA: 0x005C65E8 File Offset: 0x005C47E8
			// (set) Token: 0x06018987 RID: 100743 RVA: 0x000CE6FB File Offset: 0x000CC8FB
			public unsafe static Func<string, string> __9__35_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DDB RID: 32219
			// (get) Token: 0x06018988 RID: 100744 RVA: 0x005C6610 File Offset: 0x005C4810
			// (set) Token: 0x06018989 RID: 100745 RVA: 0x000CE70D File Offset: 0x000CC90D
			public unsafe static Func<BinaryReader, int> __9__35_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DDC RID: 32220
			// (get) Token: 0x0601898A RID: 100746 RVA: 0x005C6638 File Offset: 0x005C4838
			// (set) Token: 0x0601898B RID: 100747 RVA: 0x000CE71F File Offset: 0x000CC91F
			public unsafe static Func<BinaryReader, float> __9__35_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DDD RID: 32221
			// (get) Token: 0x0601898C RID: 100748 RVA: 0x005C6660 File Offset: 0x005C4860
			// (set) Token: 0x0601898D RID: 100749 RVA: 0x000CE731 File Offset: 0x000CC931
			public unsafe static Func<BinaryReader, int> __9__35_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DDE RID: 32222
			// (get) Token: 0x0601898E RID: 100750 RVA: 0x005C6688 File Offset: 0x005C4888
			// (set) Token: 0x0601898F RID: 100751 RVA: 0x000CE743 File Offset: 0x000CC943
			public unsafe static Func<BinaryReader, float> __9__35_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DDF RID: 32223
			// (get) Token: 0x06018990 RID: 100752 RVA: 0x005C66B0 File Offset: 0x005C48B0
			// (set) Token: 0x06018991 RID: 100753 RVA: 0x000CE755 File Offset: 0x000CC955
			public unsafe static Func<BinaryReader, int> __9__35_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DE0 RID: 32224
			// (get) Token: 0x06018992 RID: 100754 RVA: 0x005C66D8 File Offset: 0x005C48D8
			// (set) Token: 0x06018993 RID: 100755 RVA: 0x000CE767 File Offset: 0x000CC967
			public unsafe static Func<BinaryReader, float> __9__35_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DE1 RID: 32225
			// (get) Token: 0x06018994 RID: 100756 RVA: 0x005C6700 File Offset: 0x005C4900
			// (set) Token: 0x06018995 RID: 100757 RVA: 0x000CE779 File Offset: 0x000CC979
			public unsafe static Func<BinaryReader, Vector3V01> __9__35_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DE2 RID: 32226
			// (get) Token: 0x06018996 RID: 100758 RVA: 0x005C6728 File Offset: 0x005C4928
			// (set) Token: 0x06018997 RID: 100759 RVA: 0x000CE78B File Offset: 0x000CC98B
			public unsafe static Func<BinaryReader, double> __9__35_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DE3 RID: 32227
			// (get) Token: 0x06018998 RID: 100760 RVA: 0x005C6750 File Offset: 0x005C4950
			// (set) Token: 0x06018999 RID: 100761 RVA: 0x000CE79D File Offset: 0x000CC99D
			public unsafe static Func<BinaryReader, Vector3V01> __9__35_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DE4 RID: 32228
			// (get) Token: 0x0601899A RID: 100762 RVA: 0x005C6778 File Offset: 0x005C4978
			// (set) Token: 0x0601899B RID: 100763 RVA: 0x000CE7AF File Offset: 0x000CC9AF
			public unsafe static Func<BinaryReader, double> __9__35_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DE5 RID: 32229
			// (get) Token: 0x0601899C RID: 100764 RVA: 0x005C67A0 File Offset: 0x005C49A0
			// (set) Token: 0x0601899D RID: 100765 RVA: 0x000CE7C1 File Offset: 0x000CC9C1
			public unsafe static Func<BinaryReader, string> __9__35_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DE6 RID: 32230
			// (get) Token: 0x0601899E RID: 100766 RVA: 0x005C67C8 File Offset: 0x005C49C8
			// (set) Token: 0x0601899F RID: 100767 RVA: 0x000CE7D3 File Offset: 0x000CC9D3
			public unsafe static Func<BinaryReader, GordoV01> __9__35_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DE7 RID: 32231
			// (get) Token: 0x060189A0 RID: 100768 RVA: 0x005C67F0 File Offset: 0x005C49F0
			// (set) Token: 0x060189A1 RID: 100769 RVA: 0x000CE7E5 File Offset: 0x000CC9E5
			public unsafe static Func<BinaryReader, Vector3V01> __9__35_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DE8 RID: 32232
			// (get) Token: 0x060189A2 RID: 100770 RVA: 0x005C6818 File Offset: 0x005C4A18
			// (set) Token: 0x060189A3 RID: 100771 RVA: 0x000CE7F7 File Offset: 0x000CC9F7
			public unsafe static Func<BinaryReader, ResourceWaterV01> __9__35_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DE9 RID: 32233
			// (get) Token: 0x060189A4 RID: 100772 RVA: 0x005C6840 File Offset: 0x005C4A40
			// (set) Token: 0x060189A5 RID: 100773 RVA: 0x000CE809 File Offset: 0x000CCA09
			public unsafe static Func<BinaryReader, PlacedGadgetV06> __9__35_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PlacedGadgetV06>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DEA RID: 32234
			// (get) Token: 0x060189A6 RID: 100774 RVA: 0x005C6868 File Offset: 0x005C4A68
			// (set) Token: 0x060189A7 RID: 100775 RVA: 0x000CE81B File Offset: 0x000CCA1B
			public unsafe static Func<BinaryReader, string> __9__35_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DEB RID: 32235
			// (get) Token: 0x060189A8 RID: 100776 RVA: 0x005C6890 File Offset: 0x005C4A90
			// (set) Token: 0x060189A9 RID: 100777 RVA: 0x000CE82D File Offset: 0x000CCA2D
			public unsafe static Func<BinaryReader, TreasurePodV01> __9__35_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DEC RID: 32236
			// (get) Token: 0x060189AA RID: 100778 RVA: 0x005C68B8 File Offset: 0x005C4AB8
			// (set) Token: 0x060189AB RID: 100779 RVA: 0x000CE83F File Offset: 0x000CCA3F
			public unsafe static Func<BinaryReader, string> __9__35_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DED RID: 32237
			// (get) Token: 0x060189AC RID: 100780 RVA: 0x005C68E0 File Offset: 0x005C4AE0
			// (set) Token: 0x060189AD RID: 100781 RVA: 0x000CE851 File Offset: 0x000CCA51
			public unsafe static Func<BinaryReader, SwitchHandler.State> __9__35_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DEE RID: 32238
			// (get) Token: 0x060189AE RID: 100782 RVA: 0x005C6908 File Offset: 0x005C4B08
			// (set) Token: 0x060189AF RID: 100783 RVA: 0x000CE863 File Offset: 0x000CCA63
			public unsafe static Func<BinaryReader, string> __9__35_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DEF RID: 32239
			// (get) Token: 0x060189B0 RID: 100784 RVA: 0x005C6930 File Offset: 0x005C4B30
			// (set) Token: 0x060189B1 RID: 100785 RVA: 0x000CE875 File Offset: 0x000CCA75
			public unsafe static Func<BinaryReader, bool> __9__35_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DF0 RID: 32240
			// (get) Token: 0x060189B2 RID: 100786 RVA: 0x005C6958 File Offset: 0x005C4B58
			// (set) Token: 0x060189B3 RID: 100787 RVA: 0x000CE887 File Offset: 0x000CCA87
			public unsafe static Func<BinaryReader, string> __9__35_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DF1 RID: 32241
			// (get) Token: 0x060189B4 RID: 100788 RVA: 0x005C6980 File Offset: 0x005C4B80
			// (set) Token: 0x060189B5 RID: 100789 RVA: 0x000CE899 File Offset: 0x000CCA99
			public unsafe static Func<BinaryReader, int> __9__35_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DF2 RID: 32242
			// (get) Token: 0x060189B6 RID: 100790 RVA: 0x005C69A8 File Offset: 0x005C4BA8
			// (set) Token: 0x060189B7 RID: 100791 RVA: 0x000CE8AB File Offset: 0x000CCAAB
			public unsafe static Func<BinaryReader, string> __9__35_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DF3 RID: 32243
			// (get) Token: 0x060189B8 RID: 100792 RVA: 0x005C69D0 File Offset: 0x005C4BD0
			// (set) Token: 0x060189B9 RID: 100793 RVA: 0x000CE8BD File Offset: 0x000CCABD
			public unsafe static Func<BinaryReader, bool> __9__35_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DF4 RID: 32244
			// (get) Token: 0x060189BA RID: 100794 RVA: 0x005C69F8 File Offset: 0x005C4BF8
			// (set) Token: 0x060189BB RID: 100795 RVA: 0x000CE8CF File Offset: 0x000CCACF
			public unsafe static Func<BinaryReader, string> __9__35_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DF5 RID: 32245
			// (get) Token: 0x060189BC RID: 100796 RVA: 0x005C6A20 File Offset: 0x005C4C20
			// (set) Token: 0x060189BD RID: 100797 RVA: 0x000CE8E1 File Offset: 0x000CCAE1
			public unsafe static Func<BinaryReader, bool> __9__35_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DF6 RID: 32246
			// (get) Token: 0x060189BE RID: 100798 RVA: 0x005C6A48 File Offset: 0x005C4C48
			// (set) Token: 0x060189BF RID: 100799 RVA: 0x000CE8F3 File Offset: 0x000CCAF3
			public unsafe static Func<BinaryReader, string> __9__35_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DF7 RID: 32247
			// (get) Token: 0x060189C0 RID: 100800 RVA: 0x005C6A70 File Offset: 0x005C4C70
			// (set) Token: 0x060189C1 RID: 100801 RVA: 0x000CE905 File Offset: 0x000CCB05
			public unsafe static Func<BinaryReader, ResearchDroneV01> __9__35_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DF8 RID: 32248
			// (get) Token: 0x060189C2 RID: 100802 RVA: 0x005C6A98 File Offset: 0x005C4C98
			// (set) Token: 0x060189C3 RID: 100803 RVA: 0x000CE917 File Offset: 0x000CCB17
			public unsafe static Func<string, string> __9__35_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DF9 RID: 32249
			// (get) Token: 0x060189C4 RID: 100804 RVA: 0x005C6AC0 File Offset: 0x005C4CC0
			// (set) Token: 0x060189C5 RID: 100805 RVA: 0x000CE929 File Offset: 0x000CCB29
			public unsafe static Func<BinaryReader, string> __9__35_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DFA RID: 32250
			// (get) Token: 0x060189C6 RID: 100806 RVA: 0x005C6AE8 File Offset: 0x005C4CE8
			// (set) Token: 0x060189C7 RID: 100807 RVA: 0x000CE93B File Offset: 0x000CCB3B
			public unsafe static Func<BinaryReader, ResourceNodeV01> __9__35_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DFB RID: 32251
			// (get) Token: 0x060189C8 RID: 100808 RVA: 0x005C6B10 File Offset: 0x005C4D10
			// (set) Token: 0x060189C9 RID: 100809 RVA: 0x000CE94D File Offset: 0x000CCB4D
			public unsafe static Func<BinaryReader, string> __9__35_34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DFC RID: 32252
			// (get) Token: 0x060189CA RID: 100810 RVA: 0x005C6B38 File Offset: 0x005C4D38
			// (set) Token: 0x060189CB RID: 100811 RVA: 0x000CE95F File Offset: 0x000CCB5F
			public unsafe static Func<BinaryReader, StabilizingFieldSpawnerV01> __9__35_35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, StabilizingFieldSpawnerV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DFD RID: 32253
			// (get) Token: 0x060189CC RID: 100812 RVA: 0x005C6B60 File Offset: 0x005C4D60
			// (set) Token: 0x060189CD RID: 100813 RVA: 0x000CE971 File Offset: 0x000CCB71
			public unsafe static Func<BinaryReader, string> __9__35_36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DFE RID: 32254
			// (get) Token: 0x060189CE RID: 100814 RVA: 0x005C6B88 File Offset: 0x005C4D88
			// (set) Token: 0x060189CF RID: 100815 RVA: 0x000CE983 File Offset: 0x000CCB83
			public unsafe static Func<BinaryReader, PrismaBarrierV01> __9__35_37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__35_37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PrismaBarrierV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__35_37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DFF RID: 32255
			// (get) Token: 0x060189D0 RID: 100816 RVA: 0x005C6BB0 File Offset: 0x005C4DB0
			// (set) Token: 0x060189D1 RID: 100817 RVA: 0x000CE995 File Offset: 0x000CCB95
			public unsafe static Func<string, string> __9__36_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E00 RID: 32256
			// (get) Token: 0x060189D2 RID: 100818 RVA: 0x005C6BD8 File Offset: 0x005C4DD8
			// (set) Token: 0x060189D3 RID: 100819 RVA: 0x000CE9A7 File Offset: 0x000CCBA7
			public unsafe static Func<string, string> __9__36_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E01 RID: 32257
			// (get) Token: 0x060189D4 RID: 100820 RVA: 0x005C6C00 File Offset: 0x005C4E00
			// (set) Token: 0x060189D5 RID: 100821 RVA: 0x000CE9B9 File Offset: 0x000CCBB9
			public unsafe static Action<BinaryWriter, int> __9__36_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E02 RID: 32258
			// (get) Token: 0x060189D6 RID: 100822 RVA: 0x005C6C28 File Offset: 0x005C4E28
			// (set) Token: 0x060189D7 RID: 100823 RVA: 0x000CE9CB File Offset: 0x000CCBCB
			public unsafe static Action<BinaryWriter, float> __9__36_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E03 RID: 32259
			// (get) Token: 0x060189D8 RID: 100824 RVA: 0x005C6C50 File Offset: 0x005C4E50
			// (set) Token: 0x060189D9 RID: 100825 RVA: 0x000CE9DD File Offset: 0x000CCBDD
			public unsafe static Action<BinaryWriter, int> __9__36_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E04 RID: 32260
			// (get) Token: 0x060189DA RID: 100826 RVA: 0x005C6C78 File Offset: 0x005C4E78
			// (set) Token: 0x060189DB RID: 100827 RVA: 0x000CE9EF File Offset: 0x000CCBEF
			public unsafe static Action<BinaryWriter, float> __9__36_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E05 RID: 32261
			// (get) Token: 0x060189DC RID: 100828 RVA: 0x005C6CA0 File Offset: 0x005C4EA0
			// (set) Token: 0x060189DD RID: 100829 RVA: 0x000CEA01 File Offset: 0x000CCC01
			public unsafe static Action<BinaryWriter, int> __9__36_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E06 RID: 32262
			// (get) Token: 0x060189DE RID: 100830 RVA: 0x005C6CC8 File Offset: 0x005C4EC8
			// (set) Token: 0x060189DF RID: 100831 RVA: 0x000CEA13 File Offset: 0x000CCC13
			public unsafe static Action<BinaryWriter, float> __9__36_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E07 RID: 32263
			// (get) Token: 0x060189E0 RID: 100832 RVA: 0x005C6CF0 File Offset: 0x005C4EF0
			// (set) Token: 0x060189E1 RID: 100833 RVA: 0x000CEA25 File Offset: 0x000CCC25
			public unsafe static Action<BinaryWriter, Vector3V01> __9__36_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E08 RID: 32264
			// (get) Token: 0x060189E2 RID: 100834 RVA: 0x005C6D18 File Offset: 0x005C4F18
			// (set) Token: 0x060189E3 RID: 100835 RVA: 0x000CEA37 File Offset: 0x000CCC37
			public unsafe static Action<BinaryWriter, double> __9__36_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E09 RID: 32265
			// (get) Token: 0x060189E4 RID: 100836 RVA: 0x005C6D40 File Offset: 0x005C4F40
			// (set) Token: 0x060189E5 RID: 100837 RVA: 0x000CEA49 File Offset: 0x000CCC49
			public unsafe static Action<BinaryWriter, Vector3V01> __9__36_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E0A RID: 32266
			// (get) Token: 0x060189E6 RID: 100838 RVA: 0x005C6D68 File Offset: 0x005C4F68
			// (set) Token: 0x060189E7 RID: 100839 RVA: 0x000CEA5B File Offset: 0x000CCC5B
			public unsafe static Action<BinaryWriter, double> __9__36_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E0B RID: 32267
			// (get) Token: 0x060189E8 RID: 100840 RVA: 0x005C6D90 File Offset: 0x005C4F90
			// (set) Token: 0x060189E9 RID: 100841 RVA: 0x000CEA6D File Offset: 0x000CCC6D
			public unsafe static Action<BinaryWriter, string> __9__36_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E0C RID: 32268
			// (get) Token: 0x060189EA RID: 100842 RVA: 0x005C6DB8 File Offset: 0x005C4FB8
			// (set) Token: 0x060189EB RID: 100843 RVA: 0x000CEA7F File Offset: 0x000CCC7F
			public unsafe static Action<BinaryWriter, GordoV01> __9__36_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E0D RID: 32269
			// (get) Token: 0x060189EC RID: 100844 RVA: 0x005C6DE0 File Offset: 0x005C4FE0
			// (set) Token: 0x060189ED RID: 100845 RVA: 0x000CEA91 File Offset: 0x000CCC91
			public unsafe static Action<BinaryWriter, Vector3V01> __9__36_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E0E RID: 32270
			// (get) Token: 0x060189EE RID: 100846 RVA: 0x005C6E08 File Offset: 0x005C5008
			// (set) Token: 0x060189EF RID: 100847 RVA: 0x000CEAA3 File Offset: 0x000CCCA3
			public unsafe static Action<BinaryWriter, ResourceWaterV01> __9__36_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E0F RID: 32271
			// (get) Token: 0x060189F0 RID: 100848 RVA: 0x005C6E30 File Offset: 0x005C5030
			// (set) Token: 0x060189F1 RID: 100849 RVA: 0x000CEAB5 File Offset: 0x000CCCB5
			public unsafe static Action<BinaryWriter, string> __9__36_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E10 RID: 32272
			// (get) Token: 0x060189F2 RID: 100850 RVA: 0x005C6E58 File Offset: 0x005C5058
			// (set) Token: 0x060189F3 RID: 100851 RVA: 0x000CEAC7 File Offset: 0x000CCCC7
			public unsafe static Action<BinaryWriter, TreasurePodV01> __9__36_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E11 RID: 32273
			// (get) Token: 0x060189F4 RID: 100852 RVA: 0x005C6E80 File Offset: 0x005C5080
			// (set) Token: 0x060189F5 RID: 100853 RVA: 0x000CEAD9 File Offset: 0x000CCCD9
			public unsafe static Action<BinaryWriter, string> __9__36_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E12 RID: 32274
			// (get) Token: 0x060189F6 RID: 100854 RVA: 0x005C6EA8 File Offset: 0x005C50A8
			// (set) Token: 0x060189F7 RID: 100855 RVA: 0x000CEAEB File Offset: 0x000CCCEB
			public unsafe static Action<BinaryWriter, SwitchHandler.State> __9__36_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E13 RID: 32275
			// (get) Token: 0x060189F8 RID: 100856 RVA: 0x005C6ED0 File Offset: 0x005C50D0
			// (set) Token: 0x060189F9 RID: 100857 RVA: 0x000CEAFD File Offset: 0x000CCCFD
			public unsafe static Action<BinaryWriter, string> __9__36_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E14 RID: 32276
			// (get) Token: 0x060189FA RID: 100858 RVA: 0x005C6EF8 File Offset: 0x005C50F8
			// (set) Token: 0x060189FB RID: 100859 RVA: 0x000CEB0F File Offset: 0x000CCD0F
			public unsafe static Action<BinaryWriter, bool> __9__36_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E15 RID: 32277
			// (get) Token: 0x060189FC RID: 100860 RVA: 0x005C6F20 File Offset: 0x005C5120
			// (set) Token: 0x060189FD RID: 100861 RVA: 0x000CEB21 File Offset: 0x000CCD21
			public unsafe static Action<BinaryWriter, string> __9__36_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E16 RID: 32278
			// (get) Token: 0x060189FE RID: 100862 RVA: 0x005C6F48 File Offset: 0x005C5148
			// (set) Token: 0x060189FF RID: 100863 RVA: 0x000CEB33 File Offset: 0x000CCD33
			public unsafe static Action<BinaryWriter, int> __9__36_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E17 RID: 32279
			// (get) Token: 0x06018A00 RID: 100864 RVA: 0x005C6F70 File Offset: 0x005C5170
			// (set) Token: 0x06018A01 RID: 100865 RVA: 0x000CEB45 File Offset: 0x000CCD45
			public unsafe static Action<BinaryWriter, string> __9__36_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E18 RID: 32280
			// (get) Token: 0x06018A02 RID: 100866 RVA: 0x005C6F98 File Offset: 0x005C5198
			// (set) Token: 0x06018A03 RID: 100867 RVA: 0x000CEB57 File Offset: 0x000CCD57
			public unsafe static Action<BinaryWriter, bool> __9__36_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E19 RID: 32281
			// (get) Token: 0x06018A04 RID: 100868 RVA: 0x005C6FC0 File Offset: 0x005C51C0
			// (set) Token: 0x06018A05 RID: 100869 RVA: 0x000CEB69 File Offset: 0x000CCD69
			public unsafe static Action<BinaryWriter, string> __9__36_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E1A RID: 32282
			// (get) Token: 0x06018A06 RID: 100870 RVA: 0x005C6FE8 File Offset: 0x005C51E8
			// (set) Token: 0x06018A07 RID: 100871 RVA: 0x000CEB7B File Offset: 0x000CCD7B
			public unsafe static Action<BinaryWriter, bool> __9__36_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E1B RID: 32283
			// (get) Token: 0x06018A08 RID: 100872 RVA: 0x005C7010 File Offset: 0x005C5210
			// (set) Token: 0x06018A09 RID: 100873 RVA: 0x000CEB8D File Offset: 0x000CCD8D
			public unsafe static Action<BinaryWriter, string> __9__36_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E1C RID: 32284
			// (get) Token: 0x06018A0A RID: 100874 RVA: 0x005C7038 File Offset: 0x005C5238
			// (set) Token: 0x06018A0B RID: 100875 RVA: 0x000CEB9F File Offset: 0x000CCD9F
			public unsafe static Action<BinaryWriter, ResearchDroneV01> __9__36_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E1D RID: 32285
			// (get) Token: 0x06018A0C RID: 100876 RVA: 0x005C7060 File Offset: 0x005C5260
			// (set) Token: 0x06018A0D RID: 100877 RVA: 0x000CEBB1 File Offset: 0x000CCDB1
			public unsafe static Func<string, string> __9__36_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E1E RID: 32286
			// (get) Token: 0x06018A0E RID: 100878 RVA: 0x005C7088 File Offset: 0x005C5288
			// (set) Token: 0x06018A0F RID: 100879 RVA: 0x000CEBC3 File Offset: 0x000CCDC3
			public unsafe static Action<BinaryWriter, string> __9__36_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E1F RID: 32287
			// (get) Token: 0x06018A10 RID: 100880 RVA: 0x005C70B0 File Offset: 0x005C52B0
			// (set) Token: 0x06018A11 RID: 100881 RVA: 0x000CEBD5 File Offset: 0x000CCDD5
			public unsafe static Action<BinaryWriter, ResourceNodeV01> __9__36_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E20 RID: 32288
			// (get) Token: 0x06018A12 RID: 100882 RVA: 0x005C70D8 File Offset: 0x005C52D8
			// (set) Token: 0x06018A13 RID: 100883 RVA: 0x000CEBE7 File Offset: 0x000CCDE7
			public unsafe static Action<BinaryWriter, string> __9__36_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E21 RID: 32289
			// (get) Token: 0x06018A14 RID: 100884 RVA: 0x005C7100 File Offset: 0x005C5300
			// (set) Token: 0x06018A15 RID: 100885 RVA: 0x000CEBF9 File Offset: 0x000CCDF9
			public unsafe static Action<BinaryWriter, StabilizingFieldSpawnerV01> __9__36_34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, StabilizingFieldSpawnerV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E22 RID: 32290
			// (get) Token: 0x06018A16 RID: 100886 RVA: 0x005C7128 File Offset: 0x005C5328
			// (set) Token: 0x06018A17 RID: 100887 RVA: 0x000CEC0B File Offset: 0x000CCE0B
			public unsafe static Action<BinaryWriter, string> __9__36_35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E23 RID: 32291
			// (get) Token: 0x06018A18 RID: 100888 RVA: 0x005C7150 File Offset: 0x005C5350
			// (set) Token: 0x06018A19 RID: 100889 RVA: 0x000CEC1D File Offset: 0x000CCE1D
			public unsafe static Action<BinaryWriter, PrismaBarrierV01> __9__36_36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__36_36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, PrismaBarrierV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__36_36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E24 RID: 32292
			// (get) Token: 0x06018A1A RID: 100890 RVA: 0x005C7178 File Offset: 0x005C5378
			// (set) Token: 0x06018A1B RID: 100891 RVA: 0x000CEC2F File Offset: 0x000CCE2F
			public unsafe static Action<float, float> __9__38_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E25 RID: 32293
			// (get) Token: 0x06018A1C RID: 100892 RVA: 0x005C71A0 File Offset: 0x005C53A0
			// (set) Token: 0x06018A1D RID: 100893 RVA: 0x000CEC41 File Offset: 0x000CCE41
			public unsafe static Action<float, float> __9__38_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E26 RID: 32294
			// (get) Token: 0x06018A1E RID: 100894 RVA: 0x005C71C8 File Offset: 0x005C53C8
			// (set) Token: 0x06018A1F RID: 100895 RVA: 0x000CEC53 File Offset: 0x000CCE53
			public unsafe static Action<float, float> __9__38_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E27 RID: 32295
			// (get) Token: 0x06018A20 RID: 100896 RVA: 0x005C71F0 File Offset: 0x005C53F0
			// (set) Token: 0x06018A21 RID: 100897 RVA: 0x000CEC65 File Offset: 0x000CCE65
			public unsafe static Action<double, double> __9__38_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E28 RID: 32296
			// (get) Token: 0x06018A22 RID: 100898 RVA: 0x005C7218 File Offset: 0x005C5418
			// (set) Token: 0x06018A23 RID: 100899 RVA: 0x000CEC77 File Offset: 0x000CCE77
			public unsafe static Action<double, double> __9__38_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E29 RID: 32297
			// (get) Token: 0x06018A24 RID: 100900 RVA: 0x005C7240 File Offset: 0x005C5440
			// (set) Token: 0x06018A25 RID: 100901 RVA: 0x000CEC89 File Offset: 0x000CCE89
			public unsafe static Action<GordoV01, GordoV01> __9__38_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GordoV01, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E2A RID: 32298
			// (get) Token: 0x06018A26 RID: 100902 RVA: 0x005C7268 File Offset: 0x005C5468
			// (set) Token: 0x06018A27 RID: 100903 RVA: 0x000CEC9B File Offset: 0x000CCE9B
			public unsafe static Action<ResourceWaterV01, ResourceWaterV01> __9__38_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResourceWaterV01, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E2B RID: 32299
			// (get) Token: 0x06018A28 RID: 100904 RVA: 0x005C7290 File Offset: 0x005C5490
			// (set) Token: 0x06018A29 RID: 100905 RVA: 0x000CECAD File Offset: 0x000CCEAD
			public unsafe static Action<TreasurePodV01, TreasurePodV01> __9__38_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TreasurePodV01, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E2C RID: 32300
			// (get) Token: 0x06018A2A RID: 100906 RVA: 0x005C72B8 File Offset: 0x005C54B8
			// (set) Token: 0x06018A2B RID: 100907 RVA: 0x000CECBF File Offset: 0x000CCEBF
			public unsafe static Action<SwitchHandler.State, SwitchHandler.State> __9__38_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<SwitchHandler.State, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E2D RID: 32301
			// (get) Token: 0x06018A2C RID: 100908 RVA: 0x005C72E0 File Offset: 0x005C54E0
			// (set) Token: 0x06018A2D RID: 100909 RVA: 0x000CECD1 File Offset: 0x000CCED1
			public unsafe static Action<bool, bool> __9__38_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E2E RID: 32302
			// (get) Token: 0x06018A2E RID: 100910 RVA: 0x005C7308 File Offset: 0x005C5508
			// (set) Token: 0x06018A2F RID: 100911 RVA: 0x000CECE3 File Offset: 0x000CCEE3
			public unsafe static Action<int, int> __9__38_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E2F RID: 32303
			// (get) Token: 0x06018A30 RID: 100912 RVA: 0x005C7330 File Offset: 0x005C5530
			// (set) Token: 0x06018A31 RID: 100913 RVA: 0x000CECF5 File Offset: 0x000CCEF5
			public unsafe static Action<bool, bool> __9__38_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E30 RID: 32304
			// (get) Token: 0x06018A32 RID: 100914 RVA: 0x005C7358 File Offset: 0x005C5558
			// (set) Token: 0x06018A33 RID: 100915 RVA: 0x000CED07 File Offset: 0x000CCF07
			public unsafe static Action<bool, bool> __9__38_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E31 RID: 32305
			// (get) Token: 0x06018A34 RID: 100916 RVA: 0x005C7380 File Offset: 0x005C5580
			// (set) Token: 0x06018A35 RID: 100917 RVA: 0x000CED19 File Offset: 0x000CCF19
			public unsafe static Action<ResearchDroneV01, ResearchDroneV01> __9__38_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__38_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneV01, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__38_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007E32 RID: 32306
			// (get) Token: 0x06018A36 RID: 100918 RVA: 0x005C73A8 File Offset: 0x005C55A8
			// (set) Token: 0x06018A37 RID: 100919 RVA: 0x000CED2B File Offset: 0x000CCF2B
			public unsafe static Func<PlacedGadgetV02, PlacedGadgetV06> __9__39_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV05.__c.NativeFieldInfoPtr___9__39_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<PlacedGadgetV02, PlacedGadgetV06>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV05.__c.NativeFieldInfoPtr___9__39_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FE39 RID: 65081
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FE3A RID: 65082
			private static readonly IntPtr NativeFieldInfoPtr___9__35_0;

			// Token: 0x0400FE3B RID: 65083
			private static readonly IntPtr NativeFieldInfoPtr___9__35_1;

			// Token: 0x0400FE3C RID: 65084
			private static readonly IntPtr NativeFieldInfoPtr___9__35_2;

			// Token: 0x0400FE3D RID: 65085
			private static readonly IntPtr NativeFieldInfoPtr___9__35_3;

			// Token: 0x0400FE3E RID: 65086
			private static readonly IntPtr NativeFieldInfoPtr___9__35_4;

			// Token: 0x0400FE3F RID: 65087
			private static readonly IntPtr NativeFieldInfoPtr___9__35_5;

			// Token: 0x0400FE40 RID: 65088
			private static readonly IntPtr NativeFieldInfoPtr___9__35_6;

			// Token: 0x0400FE41 RID: 65089
			private static readonly IntPtr NativeFieldInfoPtr___9__35_7;

			// Token: 0x0400FE42 RID: 65090
			private static readonly IntPtr NativeFieldInfoPtr___9__35_8;

			// Token: 0x0400FE43 RID: 65091
			private static readonly IntPtr NativeFieldInfoPtr___9__35_9;

			// Token: 0x0400FE44 RID: 65092
			private static readonly IntPtr NativeFieldInfoPtr___9__35_10;

			// Token: 0x0400FE45 RID: 65093
			private static readonly IntPtr NativeFieldInfoPtr___9__35_11;

			// Token: 0x0400FE46 RID: 65094
			private static readonly IntPtr NativeFieldInfoPtr___9__35_12;

			// Token: 0x0400FE47 RID: 65095
			private static readonly IntPtr NativeFieldInfoPtr___9__35_13;

			// Token: 0x0400FE48 RID: 65096
			private static readonly IntPtr NativeFieldInfoPtr___9__35_14;

			// Token: 0x0400FE49 RID: 65097
			private static readonly IntPtr NativeFieldInfoPtr___9__35_15;

			// Token: 0x0400FE4A RID: 65098
			private static readonly IntPtr NativeFieldInfoPtr___9__35_16;

			// Token: 0x0400FE4B RID: 65099
			private static readonly IntPtr NativeFieldInfoPtr___9__35_17;

			// Token: 0x0400FE4C RID: 65100
			private static readonly IntPtr NativeFieldInfoPtr___9__35_18;

			// Token: 0x0400FE4D RID: 65101
			private static readonly IntPtr NativeFieldInfoPtr___9__35_19;

			// Token: 0x0400FE4E RID: 65102
			private static readonly IntPtr NativeFieldInfoPtr___9__35_20;

			// Token: 0x0400FE4F RID: 65103
			private static readonly IntPtr NativeFieldInfoPtr___9__35_21;

			// Token: 0x0400FE50 RID: 65104
			private static readonly IntPtr NativeFieldInfoPtr___9__35_22;

			// Token: 0x0400FE51 RID: 65105
			private static readonly IntPtr NativeFieldInfoPtr___9__35_23;

			// Token: 0x0400FE52 RID: 65106
			private static readonly IntPtr NativeFieldInfoPtr___9__35_24;

			// Token: 0x0400FE53 RID: 65107
			private static readonly IntPtr NativeFieldInfoPtr___9__35_25;

			// Token: 0x0400FE54 RID: 65108
			private static readonly IntPtr NativeFieldInfoPtr___9__35_26;

			// Token: 0x0400FE55 RID: 65109
			private static readonly IntPtr NativeFieldInfoPtr___9__35_27;

			// Token: 0x0400FE56 RID: 65110
			private static readonly IntPtr NativeFieldInfoPtr___9__35_28;

			// Token: 0x0400FE57 RID: 65111
			private static readonly IntPtr NativeFieldInfoPtr___9__35_29;

			// Token: 0x0400FE58 RID: 65112
			private static readonly IntPtr NativeFieldInfoPtr___9__35_30;

			// Token: 0x0400FE59 RID: 65113
			private static readonly IntPtr NativeFieldInfoPtr___9__35_31;

			// Token: 0x0400FE5A RID: 65114
			private static readonly IntPtr NativeFieldInfoPtr___9__35_32;

			// Token: 0x0400FE5B RID: 65115
			private static readonly IntPtr NativeFieldInfoPtr___9__35_33;

			// Token: 0x0400FE5C RID: 65116
			private static readonly IntPtr NativeFieldInfoPtr___9__35_34;

			// Token: 0x0400FE5D RID: 65117
			private static readonly IntPtr NativeFieldInfoPtr___9__35_35;

			// Token: 0x0400FE5E RID: 65118
			private static readonly IntPtr NativeFieldInfoPtr___9__35_36;

			// Token: 0x0400FE5F RID: 65119
			private static readonly IntPtr NativeFieldInfoPtr___9__35_37;

			// Token: 0x0400FE60 RID: 65120
			private static readonly IntPtr NativeFieldInfoPtr___9__36_0;

			// Token: 0x0400FE61 RID: 65121
			private static readonly IntPtr NativeFieldInfoPtr___9__36_1;

			// Token: 0x0400FE62 RID: 65122
			private static readonly IntPtr NativeFieldInfoPtr___9__36_2;

			// Token: 0x0400FE63 RID: 65123
			private static readonly IntPtr NativeFieldInfoPtr___9__36_3;

			// Token: 0x0400FE64 RID: 65124
			private static readonly IntPtr NativeFieldInfoPtr___9__36_4;

			// Token: 0x0400FE65 RID: 65125
			private static readonly IntPtr NativeFieldInfoPtr___9__36_5;

			// Token: 0x0400FE66 RID: 65126
			private static readonly IntPtr NativeFieldInfoPtr___9__36_6;

			// Token: 0x0400FE67 RID: 65127
			private static readonly IntPtr NativeFieldInfoPtr___9__36_7;

			// Token: 0x0400FE68 RID: 65128
			private static readonly IntPtr NativeFieldInfoPtr___9__36_8;

			// Token: 0x0400FE69 RID: 65129
			private static readonly IntPtr NativeFieldInfoPtr___9__36_9;

			// Token: 0x0400FE6A RID: 65130
			private static readonly IntPtr NativeFieldInfoPtr___9__36_10;

			// Token: 0x0400FE6B RID: 65131
			private static readonly IntPtr NativeFieldInfoPtr___9__36_11;

			// Token: 0x0400FE6C RID: 65132
			private static readonly IntPtr NativeFieldInfoPtr___9__36_12;

			// Token: 0x0400FE6D RID: 65133
			private static readonly IntPtr NativeFieldInfoPtr___9__36_13;

			// Token: 0x0400FE6E RID: 65134
			private static readonly IntPtr NativeFieldInfoPtr___9__36_14;

			// Token: 0x0400FE6F RID: 65135
			private static readonly IntPtr NativeFieldInfoPtr___9__36_15;

			// Token: 0x0400FE70 RID: 65136
			private static readonly IntPtr NativeFieldInfoPtr___9__36_16;

			// Token: 0x0400FE71 RID: 65137
			private static readonly IntPtr NativeFieldInfoPtr___9__36_17;

			// Token: 0x0400FE72 RID: 65138
			private static readonly IntPtr NativeFieldInfoPtr___9__36_18;

			// Token: 0x0400FE73 RID: 65139
			private static readonly IntPtr NativeFieldInfoPtr___9__36_19;

			// Token: 0x0400FE74 RID: 65140
			private static readonly IntPtr NativeFieldInfoPtr___9__36_20;

			// Token: 0x0400FE75 RID: 65141
			private static readonly IntPtr NativeFieldInfoPtr___9__36_21;

			// Token: 0x0400FE76 RID: 65142
			private static readonly IntPtr NativeFieldInfoPtr___9__36_22;

			// Token: 0x0400FE77 RID: 65143
			private static readonly IntPtr NativeFieldInfoPtr___9__36_23;

			// Token: 0x0400FE78 RID: 65144
			private static readonly IntPtr NativeFieldInfoPtr___9__36_24;

			// Token: 0x0400FE79 RID: 65145
			private static readonly IntPtr NativeFieldInfoPtr___9__36_25;

			// Token: 0x0400FE7A RID: 65146
			private static readonly IntPtr NativeFieldInfoPtr___9__36_26;

			// Token: 0x0400FE7B RID: 65147
			private static readonly IntPtr NativeFieldInfoPtr___9__36_27;

			// Token: 0x0400FE7C RID: 65148
			private static readonly IntPtr NativeFieldInfoPtr___9__36_28;

			// Token: 0x0400FE7D RID: 65149
			private static readonly IntPtr NativeFieldInfoPtr___9__36_29;

			// Token: 0x0400FE7E RID: 65150
			private static readonly IntPtr NativeFieldInfoPtr___9__36_30;

			// Token: 0x0400FE7F RID: 65151
			private static readonly IntPtr NativeFieldInfoPtr___9__36_31;

			// Token: 0x0400FE80 RID: 65152
			private static readonly IntPtr NativeFieldInfoPtr___9__36_32;

			// Token: 0x0400FE81 RID: 65153
			private static readonly IntPtr NativeFieldInfoPtr___9__36_33;

			// Token: 0x0400FE82 RID: 65154
			private static readonly IntPtr NativeFieldInfoPtr___9__36_34;

			// Token: 0x0400FE83 RID: 65155
			private static readonly IntPtr NativeFieldInfoPtr___9__36_35;

			// Token: 0x0400FE84 RID: 65156
			private static readonly IntPtr NativeFieldInfoPtr___9__36_36;

			// Token: 0x0400FE85 RID: 65157
			private static readonly IntPtr NativeFieldInfoPtr___9__38_0;

			// Token: 0x0400FE86 RID: 65158
			private static readonly IntPtr NativeFieldInfoPtr___9__38_1;

			// Token: 0x0400FE87 RID: 65159
			private static readonly IntPtr NativeFieldInfoPtr___9__38_2;

			// Token: 0x0400FE88 RID: 65160
			private static readonly IntPtr NativeFieldInfoPtr___9__38_3;

			// Token: 0x0400FE89 RID: 65161
			private static readonly IntPtr NativeFieldInfoPtr___9__38_4;

			// Token: 0x0400FE8A RID: 65162
			private static readonly IntPtr NativeFieldInfoPtr___9__38_5;

			// Token: 0x0400FE8B RID: 65163
			private static readonly IntPtr NativeFieldInfoPtr___9__38_6;

			// Token: 0x0400FE8C RID: 65164
			private static readonly IntPtr NativeFieldInfoPtr___9__38_7;

			// Token: 0x0400FE8D RID: 65165
			private static readonly IntPtr NativeFieldInfoPtr___9__38_8;

			// Token: 0x0400FE8E RID: 65166
			private static readonly IntPtr NativeFieldInfoPtr___9__38_9;

			// Token: 0x0400FE8F RID: 65167
			private static readonly IntPtr NativeFieldInfoPtr___9__38_10;

			// Token: 0x0400FE90 RID: 65168
			private static readonly IntPtr NativeFieldInfoPtr___9__38_11;

			// Token: 0x0400FE91 RID: 65169
			private static readonly IntPtr NativeFieldInfoPtr___9__38_12;

			// Token: 0x0400FE92 RID: 65170
			private static readonly IntPtr NativeFieldInfoPtr___9__38_13;

			// Token: 0x0400FE93 RID: 65171
			private static readonly IntPtr NativeFieldInfoPtr___9__39_0;

			// Token: 0x0400FE94 RID: 65172
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FE95 RID: 65173
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_0_Internal_String_String_0;

			// Token: 0x0400FE96 RID: 65174
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_1_Internal_String_String_0;

			// Token: 0x0400FE97 RID: 65175
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FE98 RID: 65176
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_3_Internal_Single_BinaryReader_0;

			// Token: 0x0400FE99 RID: 65177
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FE9A RID: 65178
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_5_Internal_Single_BinaryReader_0;

			// Token: 0x0400FE9B RID: 65179
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_6_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FE9C RID: 65180
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_7_Internal_Single_BinaryReader_0;

			// Token: 0x0400FE9D RID: 65181
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_8_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FE9E RID: 65182
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_9_Internal_Double_BinaryReader_0;

			// Token: 0x0400FE9F RID: 65183
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_10_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FEA0 RID: 65184
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_11_Internal_Double_BinaryReader_0;

			// Token: 0x0400FEA1 RID: 65185
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_12_Internal_String_BinaryReader_0;

			// Token: 0x0400FEA2 RID: 65186
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_13_Internal_GordoV01_BinaryReader_0;

			// Token: 0x0400FEA3 RID: 65187
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_14_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FEA4 RID: 65188
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_15_Internal_ResourceWaterV01_BinaryReader_0;

			// Token: 0x0400FEA5 RID: 65189
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_16_Internal_PlacedGadgetV06_BinaryReader_0;

			// Token: 0x0400FEA6 RID: 65190
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_17_Internal_String_BinaryReader_0;

			// Token: 0x0400FEA7 RID: 65191
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_18_Internal_TreasurePodV01_BinaryReader_0;

			// Token: 0x0400FEA8 RID: 65192
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_19_Internal_String_BinaryReader_0;

			// Token: 0x0400FEA9 RID: 65193
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_20_Internal_State_BinaryReader_0;

			// Token: 0x0400FEAA RID: 65194
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_21_Internal_String_BinaryReader_0;

			// Token: 0x0400FEAB RID: 65195
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_22_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FEAC RID: 65196
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_23_Internal_String_BinaryReader_0;

			// Token: 0x0400FEAD RID: 65197
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_24_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FEAE RID: 65198
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_25_Internal_String_BinaryReader_0;

			// Token: 0x0400FEAF RID: 65199
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_26_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FEB0 RID: 65200
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_27_Internal_String_BinaryReader_0;

			// Token: 0x0400FEB1 RID: 65201
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_28_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FEB2 RID: 65202
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_29_Internal_String_BinaryReader_0;

			// Token: 0x0400FEB3 RID: 65203
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_30_Internal_ResearchDroneV01_BinaryReader_0;

			// Token: 0x0400FEB4 RID: 65204
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_31_Internal_String_String_0;

			// Token: 0x0400FEB5 RID: 65205
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_32_Internal_String_BinaryReader_0;

			// Token: 0x0400FEB6 RID: 65206
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_33_Internal_ResourceNodeV01_BinaryReader_0;

			// Token: 0x0400FEB7 RID: 65207
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_34_Internal_String_BinaryReader_0;

			// Token: 0x0400FEB8 RID: 65208
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0;

			// Token: 0x0400FEB9 RID: 65209
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_36_Internal_String_BinaryReader_0;

			// Token: 0x0400FEBA RID: 65210
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__35_37_Internal_PrismaBarrierV01_BinaryReader_0;

			// Token: 0x0400FEBB RID: 65211
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_0_Internal_String_String_0;

			// Token: 0x0400FEBC RID: 65212
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_1_Internal_String_String_0;

			// Token: 0x0400FEBD RID: 65213
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FEBE RID: 65214
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_3_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FEBF RID: 65215
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FEC0 RID: 65216
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_5_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FEC1 RID: 65217
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_6_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FEC2 RID: 65218
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_7_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FEC3 RID: 65219
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_8_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FEC4 RID: 65220
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_9_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FEC5 RID: 65221
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_10_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FEC6 RID: 65222
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_11_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FEC7 RID: 65223
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_12_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FEC8 RID: 65224
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_13_Internal_Void_BinaryWriter_GordoV01_0;

			// Token: 0x0400FEC9 RID: 65225
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_14_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FECA RID: 65226
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_15_Internal_Void_BinaryWriter_ResourceWaterV01_0;

			// Token: 0x0400FECB RID: 65227
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_16_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FECC RID: 65228
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_17_Internal_Void_BinaryWriter_TreasurePodV01_0;

			// Token: 0x0400FECD RID: 65229
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_18_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FECE RID: 65230
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_19_Internal_Void_BinaryWriter_State_0;

			// Token: 0x0400FECF RID: 65231
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_20_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FED0 RID: 65232
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_21_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FED1 RID: 65233
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_22_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FED2 RID: 65234
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_23_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FED3 RID: 65235
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_24_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FED4 RID: 65236
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_25_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FED5 RID: 65237
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_26_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FED6 RID: 65238
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_27_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FED7 RID: 65239
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_28_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FED8 RID: 65240
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_29_Internal_Void_BinaryWriter_ResearchDroneV01_0;

			// Token: 0x0400FED9 RID: 65241
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_30_Internal_String_String_0;

			// Token: 0x0400FEDA RID: 65242
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_31_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FEDB RID: 65243
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_32_Internal_Void_BinaryWriter_ResourceNodeV01_0;

			// Token: 0x0400FEDC RID: 65244
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_33_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FEDD RID: 65245
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0;

			// Token: 0x0400FEDE RID: 65246
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_35_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FEDF RID: 65247
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__36_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0;

			// Token: 0x0400FEE0 RID: 65248
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_0_Internal_Void_Single_Single_0;

			// Token: 0x0400FEE1 RID: 65249
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_1_Internal_Void_Single_Single_0;

			// Token: 0x0400FEE2 RID: 65250
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_2_Internal_Void_Single_Single_0;

			// Token: 0x0400FEE3 RID: 65251
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_3_Internal_Void_Double_Double_0;

			// Token: 0x0400FEE4 RID: 65252
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_4_Internal_Void_Double_Double_0;

			// Token: 0x0400FEE5 RID: 65253
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_5_Internal_Void_GordoV01_GordoV01_0;

			// Token: 0x0400FEE6 RID: 65254
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0;

			// Token: 0x0400FEE7 RID: 65255
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_7_Internal_Void_TreasurePodV01_TreasurePodV01_0;

			// Token: 0x0400FEE8 RID: 65256
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_8_Internal_Void_State_State_0;

			// Token: 0x0400FEE9 RID: 65257
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_9_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FEEA RID: 65258
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_10_Internal_Void_Int32_Int32_0;

			// Token: 0x0400FEEB RID: 65259
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_11_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FEEC RID: 65260
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_12_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FEED RID: 65261
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__38_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0;

			// Token: 0x0400FEEE RID: 65262
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeFrom_b__39_0_Internal_PlacedGadgetV06_PlacedGadgetV02_0;
		}
	}
}
