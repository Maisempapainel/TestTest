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
	// Token: 0x02000B06 RID: 2822
	public class WorldV08 : VersionedPersistedDataSet<WorldV07>
	{
		// Token: 0x0600E8D1 RID: 59601 RVA: 0x003CD34C File Offset: 0x003CB54C
		// Note: this type is marked as 'beforefieldinit'.
		static WorldV08()
		{
			Il2CppClassPointerStore<WorldV08>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WorldV08");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV08>.NativeClassPtr);
			WorldV08.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "WorldTime");
			WorldV08.NativeFieldInfoPtr_WorldTimeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "WorldTimeStart");
			WorldV08.NativeFieldInfoPtr_WorldTimeFastForwarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "WorldTimeFastForwarded");
			WorldV08.NativeFieldInfoPtr_EconSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "EconSeed");
			WorldV08.NativeFieldInfoPtr_DailyOfferCreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "DailyOfferCreateTime");
			WorldV08.NativeFieldInfoPtr_LastOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "LastOfferRancherIds");
			WorldV08.NativeFieldInfoPtr_PendingOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "PendingOfferRancherIds");
			WorldV08.NativeFieldInfoPtr_WeatherUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "WeatherUntil");
			WorldV08.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "Weather");
			WorldV08.NativeFieldInfoPtr_EconSaturations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "EconSaturations");
			WorldV08.NativeFieldInfoPtr_PrevDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "PrevDayPlortValues");
			WorldV08.NativeFieldInfoPtr_CurrDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "CurrDayPlortValues");
			WorldV08.NativeFieldInfoPtr_AnimalSpawnerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "AnimalSpawnerTimes");
			WorldV08.NativeFieldInfoPtr_SpawnerTriggerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "SpawnerTriggerTimes");
			WorldV08.NativeFieldInfoPtr_Gordos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "Gordos");
			WorldV08.NativeFieldInfoPtr_ResourceSpawnerWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "ResourceSpawnerWater");
			WorldV08.NativeFieldInfoPtr_PlacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "PlacedGadgets");
			WorldV08.NativeFieldInfoPtr_TreasurePods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "TreasurePods");
			WorldV08.NativeFieldInfoPtr_Switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "Switches");
			WorldV08.NativeFieldInfoPtr_PuzzleSlotsFilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "PuzzleSlotsFilled");
			WorldV08.NativeFieldInfoPtr_PlortDepositorAmounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "PlortDepositorAmounts");
			WorldV08.NativeFieldInfoPtr_OccupiedPhaseSites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "OccupiedPhaseSites");
			WorldV08.NativeFieldInfoPtr_InitialDynamicObjectSpawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "InitialDynamicObjectSpawned");
			WorldV08.NativeFieldInfoPtr_ActiveGingerPatches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "ActiveGingerPatches");
			WorldV08.NativeFieldInfoPtr_ResearchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "ResearchDrones");
			WorldV08.NativeFieldInfoPtr_ResourceNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "ResourceNodes");
			WorldV08.NativeFieldInfoPtr_StabilizingFieldSpawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "StabilizingFieldSpawners");
			WorldV08.NativeFieldInfoPtr_PrismaDisruptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "PrismaDisruptions");
			WorldV08.NativeFieldInfoPtr_PrismaBarriers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "PrismaBarriers");
			WorldV08.NativeFieldInfoPtr_SanctuaryRooms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "SanctuaryRooms");
			WorldV08.NativeFieldInfoPtr_SprinkleCanisters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "SprinkleCanisters");
			WorldV08.NativeFieldInfoPtr_DecoSpawner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "DecoSpawner");
			WorldV08.NativeFieldInfoPtr_Caretaker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "Caretaker");
			WorldV08.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, 100691778);
			WorldV08.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, 100691779);
			WorldV08.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, 100691780);
			WorldV08.NativeMethodInfoPtr__ctor_Public_Void_WorldV07_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, 100691781);
			WorldV08.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, 100691782);
			WorldV08.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, 100691783);
			WorldV08.NativeMethodInfoPtr_Load_Public_Static_WorldV08_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, 100691784);
			WorldV08.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV08_WorldV08_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, 100691785);
			WorldV08.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV07_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, 100691786);
		}

		// Token: 0x17004ADB RID: 19163
		// (get) Token: 0x0600E8D2 RID: 59602 RVA: 0x003CD6C4 File Offset: 0x003CB8C4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 300065, XrefRangeEnd = 300067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV08.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004ADC RID: 19164
		// (get) Token: 0x0600E8D3 RID: 59603 RVA: 0x003CD708 File Offset: 0x003CB908
		public unsafe override uint Version
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 247037, RefRangeEnd = 247059, XrefRangeStart = 247037, XrefRangeEnd = 247059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV08.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E8D4 RID: 59604 RVA: 0x003CD750 File Offset: 0x003CB950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 300067, XrefRangeEnd = 300092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV08() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV08>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E8D5 RID: 59605 RVA: 0x003CD78C File Offset: 0x003CB98C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 300117, RefRangeEnd = 300118, XrefRangeStart = 300092, XrefRangeEnd = 300117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV08(WorldV07 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV08>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.NativeMethodInfoPtr__ctor_Public_Void_WorldV07_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E8D6 RID: 59606 RVA: 0x003CD7D8 File Offset: 0x003CB9D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 300118, XrefRangeEnd = 300775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV08.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E8D7 RID: 59607 RVA: 0x003CD828 File Offset: 0x003CBA28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 300775, XrefRangeEnd = 301393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV08.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E8D8 RID: 59608 RVA: 0x003CD878 File Offset: 0x003CBA78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 301393, XrefRangeEnd = 301422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WorldV08 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.NativeMethodInfoPtr_Load_Public_Static_WorldV08_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldV08>(intPtr3) : null;
		}

		// Token: 0x0600E8D9 RID: 59609 RVA: 0x003CD8BC File Offset: 0x003CBABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 301422, XrefRangeEnd = 301787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WorldV08 expected, WorldV08 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV08_WorldV08_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E8DA RID: 59610 RVA: 0x003CD904 File Offset: 0x003CBB04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 301787, XrefRangeEnd = 301818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(WorldV07 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV08.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV07_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E8DB RID: 59611 RVA: 0x0007D6C6 File Offset: 0x0007B8C6
		public WorldV08(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004ABA RID: 19130
		// (get) Token: 0x0600E8DC RID: 59612 RVA: 0x003CD954 File Offset: 0x003CBB54
		// (set) Token: 0x0600E8DD RID: 59613 RVA: 0x0007D6CF File Offset: 0x0007B8CF
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17004ABB RID: 19131
		// (get) Token: 0x0600E8DE RID: 59614 RVA: 0x003CD97C File Offset: 0x003CBB7C
		// (set) Token: 0x0600E8DF RID: 59615 RVA: 0x0007D6EA File Offset: 0x0007B8EA
		public unsafe double WorldTimeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_WorldTimeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_WorldTimeStart)) = value;
			}
		}

		// Token: 0x17004ABC RID: 19132
		// (get) Token: 0x0600E8E0 RID: 59616 RVA: 0x003CD9A4 File Offset: 0x003CBBA4
		// (set) Token: 0x0600E8E1 RID: 59617 RVA: 0x0007D705 File Offset: 0x0007B905
		public unsafe double WorldTimeFastForwarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_WorldTimeFastForwarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_WorldTimeFastForwarded)) = value;
			}
		}

		// Token: 0x17004ABD RID: 19133
		// (get) Token: 0x0600E8E2 RID: 59618 RVA: 0x003CD9CC File Offset: 0x003CBBCC
		// (set) Token: 0x0600E8E3 RID: 59619 RVA: 0x0007D720 File Offset: 0x0007B920
		public unsafe float EconSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_EconSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_EconSeed)) = value;
			}
		}

		// Token: 0x17004ABE RID: 19134
		// (get) Token: 0x0600E8E4 RID: 59620 RVA: 0x003CD9F4 File Offset: 0x003CBBF4
		// (set) Token: 0x0600E8E5 RID: 59621 RVA: 0x0007D73B File Offset: 0x0007B93B
		public unsafe double DailyOfferCreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_DailyOfferCreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_DailyOfferCreateTime)) = value;
			}
		}

		// Token: 0x17004ABF RID: 19135
		// (get) Token: 0x0600E8E6 RID: 59622 RVA: 0x003CDA1C File Offset: 0x003CBC1C
		// (set) Token: 0x0600E8E7 RID: 59623 RVA: 0x0007D756 File Offset: 0x0007B956
		public unsafe List<string> LastOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_LastOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_LastOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AC0 RID: 19136
		// (get) Token: 0x0600E8E8 RID: 59624 RVA: 0x003CDA4C File Offset: 0x003CBC4C
		// (set) Token: 0x0600E8E9 RID: 59625 RVA: 0x0007D775 File Offset: 0x0007B975
		public unsafe List<string> PendingOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PendingOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PendingOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AC1 RID: 19137
		// (get) Token: 0x0600E8EA RID: 59626 RVA: 0x003CDA7C File Offset: 0x003CBC7C
		// (set) Token: 0x0600E8EB RID: 59627 RVA: 0x0007D794 File Offset: 0x0007B994
		public unsafe double WeatherUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_WeatherUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_WeatherUntil)) = value;
			}
		}

		// Token: 0x17004AC2 RID: 19138
		// (get) Token: 0x0600E8EC RID: 59628 RVA: 0x003CDAA4 File Offset: 0x003CBCA4
		// (set) Token: 0x0600E8ED RID: 59629 RVA: 0x0007D7AF File Offset: 0x0007B9AF
		public unsafe AmbianceDirector.Weather Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_Weather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_Weather)) = value;
			}
		}

		// Token: 0x17004AC3 RID: 19139
		// (get) Token: 0x0600E8EE RID: 59630 RVA: 0x003CDACC File Offset: 0x003CBCCC
		// (set) Token: 0x0600E8EF RID: 59631 RVA: 0x0007D7CA File Offset: 0x0007B9CA
		public unsafe Dictionary<int, float> EconSaturations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_EconSaturations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_EconSaturations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AC4 RID: 19140
		// (get) Token: 0x0600E8F0 RID: 59632 RVA: 0x003CDAFC File Offset: 0x003CBCFC
		// (set) Token: 0x0600E8F1 RID: 59633 RVA: 0x0007D7E9 File Offset: 0x0007B9E9
		public unsafe Dictionary<int, float> PrevDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PrevDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PrevDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AC5 RID: 19141
		// (get) Token: 0x0600E8F2 RID: 59634 RVA: 0x003CDB2C File Offset: 0x003CBD2C
		// (set) Token: 0x0600E8F3 RID: 59635 RVA: 0x0007D808 File Offset: 0x0007BA08
		public unsafe Dictionary<int, float> CurrDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_CurrDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_CurrDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AC6 RID: 19142
		// (get) Token: 0x0600E8F4 RID: 59636 RVA: 0x003CDB5C File Offset: 0x003CBD5C
		// (set) Token: 0x0600E8F5 RID: 59637 RVA: 0x0007D827 File Offset: 0x0007BA27
		public unsafe Dictionary<Vector3V01, double> AnimalSpawnerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_AnimalSpawnerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_AnimalSpawnerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AC7 RID: 19143
		// (get) Token: 0x0600E8F6 RID: 59638 RVA: 0x003CDB8C File Offset: 0x003CBD8C
		// (set) Token: 0x0600E8F7 RID: 59639 RVA: 0x0007D846 File Offset: 0x0007BA46
		public unsafe Dictionary<Vector3V01, double> SpawnerTriggerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_SpawnerTriggerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_SpawnerTriggerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AC8 RID: 19144
		// (get) Token: 0x0600E8F8 RID: 59640 RVA: 0x003CDBBC File Offset: 0x003CBDBC
		// (set) Token: 0x0600E8F9 RID: 59641 RVA: 0x0007D865 File Offset: 0x0007BA65
		public unsafe Dictionary<string, GordoV01> Gordos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_Gordos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_Gordos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AC9 RID: 19145
		// (get) Token: 0x0600E8FA RID: 59642 RVA: 0x003CDBEC File Offset: 0x003CBDEC
		// (set) Token: 0x0600E8FB RID: 59643 RVA: 0x0007D884 File Offset: 0x0007BA84
		public unsafe Dictionary<Vector3V01, ResourceWaterV01> ResourceSpawnerWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_ResourceSpawnerWater);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, ResourceWaterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_ResourceSpawnerWater), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004ACA RID: 19146
		// (get) Token: 0x0600E8FC RID: 59644 RVA: 0x003CDC1C File Offset: 0x003CBE1C
		// (set) Token: 0x0600E8FD RID: 59645 RVA: 0x0007D8A3 File Offset: 0x0007BAA3
		public unsafe List<PlacedGadgetV07> PlacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PlacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PlacedGadgetV07>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PlacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004ACB RID: 19147
		// (get) Token: 0x0600E8FE RID: 59646 RVA: 0x003CDC4C File Offset: 0x003CBE4C
		// (set) Token: 0x0600E8FF RID: 59647 RVA: 0x0007D8C2 File Offset: 0x0007BAC2
		public unsafe Dictionary<string, TreasurePodV01> TreasurePods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_TreasurePods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_TreasurePods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004ACC RID: 19148
		// (get) Token: 0x0600E900 RID: 59648 RVA: 0x003CDC7C File Offset: 0x003CBE7C
		// (set) Token: 0x0600E901 RID: 59649 RVA: 0x0007D8E1 File Offset: 0x0007BAE1
		public unsafe Dictionary<string, SwitchHandler.State> Switches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_Switches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SwitchHandler.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_Switches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004ACD RID: 19149
		// (get) Token: 0x0600E902 RID: 59650 RVA: 0x003CDCAC File Offset: 0x003CBEAC
		// (set) Token: 0x0600E903 RID: 59651 RVA: 0x0007D900 File Offset: 0x0007BB00
		public unsafe Dictionary<string, bool> PuzzleSlotsFilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PuzzleSlotsFilled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PuzzleSlotsFilled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004ACE RID: 19150
		// (get) Token: 0x0600E904 RID: 59652 RVA: 0x003CDCDC File Offset: 0x003CBEDC
		// (set) Token: 0x0600E905 RID: 59653 RVA: 0x0007D91F File Offset: 0x0007BB1F
		public unsafe Dictionary<string, int> PlortDepositorAmounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PlortDepositorAmounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PlortDepositorAmounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004ACF RID: 19151
		// (get) Token: 0x0600E906 RID: 59654 RVA: 0x003CDD0C File Offset: 0x003CBF0C
		// (set) Token: 0x0600E907 RID: 59655 RVA: 0x0007D93E File Offset: 0x0007BB3E
		public unsafe Dictionary<string, bool> OccupiedPhaseSites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_OccupiedPhaseSites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_OccupiedPhaseSites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AD0 RID: 19152
		// (get) Token: 0x0600E908 RID: 59656 RVA: 0x003CDD3C File Offset: 0x003CBF3C
		// (set) Token: 0x0600E909 RID: 59657 RVA: 0x0007D95D File Offset: 0x0007BB5D
		public unsafe Dictionary<string, bool> InitialDynamicObjectSpawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_InitialDynamicObjectSpawned);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_InitialDynamicObjectSpawned), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AD1 RID: 19153
		// (get) Token: 0x0600E90A RID: 59658 RVA: 0x003CDD6C File Offset: 0x003CBF6C
		// (set) Token: 0x0600E90B RID: 59659 RVA: 0x0007D97C File Offset: 0x0007BB7C
		public unsafe List<string> ActiveGingerPatches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_ActiveGingerPatches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_ActiveGingerPatches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AD2 RID: 19154
		// (get) Token: 0x0600E90C RID: 59660 RVA: 0x003CDD9C File Offset: 0x003CBF9C
		// (set) Token: 0x0600E90D RID: 59661 RVA: 0x0007D99B File Offset: 0x0007BB9B
		public unsafe Dictionary<string, ResearchDroneV01> ResearchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_ResearchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_ResearchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AD3 RID: 19155
		// (get) Token: 0x0600E90E RID: 59662 RVA: 0x003CDDCC File Offset: 0x003CBFCC
		// (set) Token: 0x0600E90F RID: 59663 RVA: 0x0007D9BA File Offset: 0x0007BBBA
		public unsafe Dictionary<string, ResourceNodeV01> ResourceNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_ResourceNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceNodeV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_ResourceNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AD4 RID: 19156
		// (get) Token: 0x0600E910 RID: 59664 RVA: 0x003CDDFC File Offset: 0x003CBFFC
		// (set) Token: 0x0600E911 RID: 59665 RVA: 0x0007D9D9 File Offset: 0x0007BBD9
		public unsafe Dictionary<string, StabilizingFieldSpawnerV01> StabilizingFieldSpawners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_StabilizingFieldSpawners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StabilizingFieldSpawnerV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_StabilizingFieldSpawners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AD5 RID: 19157
		// (get) Token: 0x0600E912 RID: 59666 RVA: 0x003CDE2C File Offset: 0x003CC02C
		// (set) Token: 0x0600E913 RID: 59667 RVA: 0x0007D9F8 File Offset: 0x0007BBF8
		public unsafe PrismaDisruptionsV01 PrismaDisruptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PrismaDisruptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PrismaDisruptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AD6 RID: 19158
		// (get) Token: 0x0600E914 RID: 59668 RVA: 0x003CDE5C File Offset: 0x003CC05C
		// (set) Token: 0x0600E915 RID: 59669 RVA: 0x0007DA17 File Offset: 0x0007BC17
		public unsafe Dictionary<string, PrismaBarrierV01> PrismaBarriers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PrismaBarriers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PrismaBarrierV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_PrismaBarriers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AD7 RID: 19159
		// (get) Token: 0x0600E916 RID: 59670 RVA: 0x003CDE8C File Offset: 0x003CC08C
		// (set) Token: 0x0600E917 RID: 59671 RVA: 0x0007DA36 File Offset: 0x0007BC36
		public unsafe Dictionary<string, SanctuaryRoomV02> SanctuaryRooms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_SanctuaryRooms);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SanctuaryRoomV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_SanctuaryRooms), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AD8 RID: 19160
		// (get) Token: 0x0600E918 RID: 59672 RVA: 0x003CDEBC File Offset: 0x003CC0BC
		// (set) Token: 0x0600E919 RID: 59673 RVA: 0x0007DA55 File Offset: 0x0007BC55
		public unsafe Dictionary<string, SprinkleCanisterV01> SprinkleCanisters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_SprinkleCanisters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SprinkleCanisterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_SprinkleCanisters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AD9 RID: 19161
		// (get) Token: 0x0600E91A RID: 59674 RVA: 0x003CDEEC File Offset: 0x003CC0EC
		// (set) Token: 0x0600E91B RID: 59675 RVA: 0x0007DA74 File Offset: 0x0007BC74
		public unsafe DecoSpawnerV01 DecoSpawner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_DecoSpawner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoSpawnerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_DecoSpawner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004ADA RID: 19162
		// (get) Token: 0x0600E91C RID: 59676 RVA: 0x003CDF1C File Offset: 0x003CC11C
		// (set) Token: 0x0600E91D RID: 59677 RVA: 0x0007DA93 File Offset: 0x0007BC93
		public unsafe CaretakerV01 Caretaker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_Caretaker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaretakerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV08.NativeFieldInfoPtr_Caretaker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009721 RID: 38689
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x04009722 RID: 38690
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeStart;

		// Token: 0x04009723 RID: 38691
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeFastForwarded;

		// Token: 0x04009724 RID: 38692
		private static readonly IntPtr NativeFieldInfoPtr_EconSeed;

		// Token: 0x04009725 RID: 38693
		private static readonly IntPtr NativeFieldInfoPtr_DailyOfferCreateTime;

		// Token: 0x04009726 RID: 38694
		private static readonly IntPtr NativeFieldInfoPtr_LastOfferRancherIds;

		// Token: 0x04009727 RID: 38695
		private static readonly IntPtr NativeFieldInfoPtr_PendingOfferRancherIds;

		// Token: 0x04009728 RID: 38696
		private static readonly IntPtr NativeFieldInfoPtr_WeatherUntil;

		// Token: 0x04009729 RID: 38697
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x0400972A RID: 38698
		private static readonly IntPtr NativeFieldInfoPtr_EconSaturations;

		// Token: 0x0400972B RID: 38699
		private static readonly IntPtr NativeFieldInfoPtr_PrevDayPlortValues;

		// Token: 0x0400972C RID: 38700
		private static readonly IntPtr NativeFieldInfoPtr_CurrDayPlortValues;

		// Token: 0x0400972D RID: 38701
		private static readonly IntPtr NativeFieldInfoPtr_AnimalSpawnerTimes;

		// Token: 0x0400972E RID: 38702
		private static readonly IntPtr NativeFieldInfoPtr_SpawnerTriggerTimes;

		// Token: 0x0400972F RID: 38703
		private static readonly IntPtr NativeFieldInfoPtr_Gordos;

		// Token: 0x04009730 RID: 38704
		private static readonly IntPtr NativeFieldInfoPtr_ResourceSpawnerWater;

		// Token: 0x04009731 RID: 38705
		private static readonly IntPtr NativeFieldInfoPtr_PlacedGadgets;

		// Token: 0x04009732 RID: 38706
		private static readonly IntPtr NativeFieldInfoPtr_TreasurePods;

		// Token: 0x04009733 RID: 38707
		private static readonly IntPtr NativeFieldInfoPtr_Switches;

		// Token: 0x04009734 RID: 38708
		private static readonly IntPtr NativeFieldInfoPtr_PuzzleSlotsFilled;

		// Token: 0x04009735 RID: 38709
		private static readonly IntPtr NativeFieldInfoPtr_PlortDepositorAmounts;

		// Token: 0x04009736 RID: 38710
		private static readonly IntPtr NativeFieldInfoPtr_OccupiedPhaseSites;

		// Token: 0x04009737 RID: 38711
		private static readonly IntPtr NativeFieldInfoPtr_InitialDynamicObjectSpawned;

		// Token: 0x04009738 RID: 38712
		private static readonly IntPtr NativeFieldInfoPtr_ActiveGingerPatches;

		// Token: 0x04009739 RID: 38713
		private static readonly IntPtr NativeFieldInfoPtr_ResearchDrones;

		// Token: 0x0400973A RID: 38714
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodes;

		// Token: 0x0400973B RID: 38715
		private static readonly IntPtr NativeFieldInfoPtr_StabilizingFieldSpawners;

		// Token: 0x0400973C RID: 38716
		private static readonly IntPtr NativeFieldInfoPtr_PrismaDisruptions;

		// Token: 0x0400973D RID: 38717
		private static readonly IntPtr NativeFieldInfoPtr_PrismaBarriers;

		// Token: 0x0400973E RID: 38718
		private static readonly IntPtr NativeFieldInfoPtr_SanctuaryRooms;

		// Token: 0x0400973F RID: 38719
		private static readonly IntPtr NativeFieldInfoPtr_SprinkleCanisters;

		// Token: 0x04009740 RID: 38720
		private static readonly IntPtr NativeFieldInfoPtr_DecoSpawner;

		// Token: 0x04009741 RID: 38721
		private static readonly IntPtr NativeFieldInfoPtr_Caretaker;

		// Token: 0x04009742 RID: 38722
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009743 RID: 38723
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009744 RID: 38724
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009745 RID: 38725
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WorldV07_0;

		// Token: 0x04009746 RID: 38726
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009747 RID: 38727
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009748 RID: 38728
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WorldV08_BinaryReader_0;

		// Token: 0x04009749 RID: 38729
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV08_WorldV08_0;

		// Token: 0x0400974A RID: 38730
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV07_0;

		// Token: 0x0200170B RID: 5899
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.WorldV08+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018C8B RID: 101515 RVA: 0x005CEE88 File Offset: 0x005CD088
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldV08>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr);
				WorldV08.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9");
				WorldV08.__c.NativeFieldInfoPtr___9__39_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_0");
				WorldV08.__c.NativeFieldInfoPtr___9__39_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_1");
				WorldV08.__c.NativeFieldInfoPtr___9__39_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_2");
				WorldV08.__c.NativeFieldInfoPtr___9__39_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_3");
				WorldV08.__c.NativeFieldInfoPtr___9__39_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_4");
				WorldV08.__c.NativeFieldInfoPtr___9__39_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_5");
				WorldV08.__c.NativeFieldInfoPtr___9__39_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_6");
				WorldV08.__c.NativeFieldInfoPtr___9__39_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_7");
				WorldV08.__c.NativeFieldInfoPtr___9__39_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_8");
				WorldV08.__c.NativeFieldInfoPtr___9__39_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_9");
				WorldV08.__c.NativeFieldInfoPtr___9__39_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_10");
				WorldV08.__c.NativeFieldInfoPtr___9__39_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_11");
				WorldV08.__c.NativeFieldInfoPtr___9__39_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_12");
				WorldV08.__c.NativeFieldInfoPtr___9__39_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_13");
				WorldV08.__c.NativeFieldInfoPtr___9__39_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_14");
				WorldV08.__c.NativeFieldInfoPtr___9__39_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_15");
				WorldV08.__c.NativeFieldInfoPtr___9__39_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_16");
				WorldV08.__c.NativeFieldInfoPtr___9__39_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_17");
				WorldV08.__c.NativeFieldInfoPtr___9__39_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_18");
				WorldV08.__c.NativeFieldInfoPtr___9__39_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_19");
				WorldV08.__c.NativeFieldInfoPtr___9__39_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_20");
				WorldV08.__c.NativeFieldInfoPtr___9__39_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_21");
				WorldV08.__c.NativeFieldInfoPtr___9__39_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_22");
				WorldV08.__c.NativeFieldInfoPtr___9__39_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_23");
				WorldV08.__c.NativeFieldInfoPtr___9__39_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_24");
				WorldV08.__c.NativeFieldInfoPtr___9__39_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_25");
				WorldV08.__c.NativeFieldInfoPtr___9__39_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_26");
				WorldV08.__c.NativeFieldInfoPtr___9__39_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_27");
				WorldV08.__c.NativeFieldInfoPtr___9__39_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_28");
				WorldV08.__c.NativeFieldInfoPtr___9__39_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_29");
				WorldV08.__c.NativeFieldInfoPtr___9__39_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_30");
				WorldV08.__c.NativeFieldInfoPtr___9__39_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_31");
				WorldV08.__c.NativeFieldInfoPtr___9__39_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_32");
				WorldV08.__c.NativeFieldInfoPtr___9__39_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_33");
				WorldV08.__c.NativeFieldInfoPtr___9__39_34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_34");
				WorldV08.__c.NativeFieldInfoPtr___9__39_35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_35");
				WorldV08.__c.NativeFieldInfoPtr___9__39_36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_36");
				WorldV08.__c.NativeFieldInfoPtr___9__39_37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_37");
				WorldV08.__c.NativeFieldInfoPtr___9__39_38 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_38");
				WorldV08.__c.NativeFieldInfoPtr___9__39_39 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_39");
				WorldV08.__c.NativeFieldInfoPtr___9__39_40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_40");
				WorldV08.__c.NativeFieldInfoPtr___9__39_41 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__39_41");
				WorldV08.__c.NativeFieldInfoPtr___9__40_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_0");
				WorldV08.__c.NativeFieldInfoPtr___9__40_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_1");
				WorldV08.__c.NativeFieldInfoPtr___9__40_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_2");
				WorldV08.__c.NativeFieldInfoPtr___9__40_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_3");
				WorldV08.__c.NativeFieldInfoPtr___9__40_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_4");
				WorldV08.__c.NativeFieldInfoPtr___9__40_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_5");
				WorldV08.__c.NativeFieldInfoPtr___9__40_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_6");
				WorldV08.__c.NativeFieldInfoPtr___9__40_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_7");
				WorldV08.__c.NativeFieldInfoPtr___9__40_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_8");
				WorldV08.__c.NativeFieldInfoPtr___9__40_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_9");
				WorldV08.__c.NativeFieldInfoPtr___9__40_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_10");
				WorldV08.__c.NativeFieldInfoPtr___9__40_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_11");
				WorldV08.__c.NativeFieldInfoPtr___9__40_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_12");
				WorldV08.__c.NativeFieldInfoPtr___9__40_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_13");
				WorldV08.__c.NativeFieldInfoPtr___9__40_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_14");
				WorldV08.__c.NativeFieldInfoPtr___9__40_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_15");
				WorldV08.__c.NativeFieldInfoPtr___9__40_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_16");
				WorldV08.__c.NativeFieldInfoPtr___9__40_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_17");
				WorldV08.__c.NativeFieldInfoPtr___9__40_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_18");
				WorldV08.__c.NativeFieldInfoPtr___9__40_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_19");
				WorldV08.__c.NativeFieldInfoPtr___9__40_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_20");
				WorldV08.__c.NativeFieldInfoPtr___9__40_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_21");
				WorldV08.__c.NativeFieldInfoPtr___9__40_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_22");
				WorldV08.__c.NativeFieldInfoPtr___9__40_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_23");
				WorldV08.__c.NativeFieldInfoPtr___9__40_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_24");
				WorldV08.__c.NativeFieldInfoPtr___9__40_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_25");
				WorldV08.__c.NativeFieldInfoPtr___9__40_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_26");
				WorldV08.__c.NativeFieldInfoPtr___9__40_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_27");
				WorldV08.__c.NativeFieldInfoPtr___9__40_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_28");
				WorldV08.__c.NativeFieldInfoPtr___9__40_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_29");
				WorldV08.__c.NativeFieldInfoPtr___9__40_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_30");
				WorldV08.__c.NativeFieldInfoPtr___9__40_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_31");
				WorldV08.__c.NativeFieldInfoPtr___9__40_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_32");
				WorldV08.__c.NativeFieldInfoPtr___9__40_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_33");
				WorldV08.__c.NativeFieldInfoPtr___9__40_34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_34");
				WorldV08.__c.NativeFieldInfoPtr___9__40_35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_35");
				WorldV08.__c.NativeFieldInfoPtr___9__40_36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_36");
				WorldV08.__c.NativeFieldInfoPtr___9__40_37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_37");
				WorldV08.__c.NativeFieldInfoPtr___9__40_38 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_38");
				WorldV08.__c.NativeFieldInfoPtr___9__40_39 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_39");
				WorldV08.__c.NativeFieldInfoPtr___9__40_40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__40_40");
				WorldV08.__c.NativeFieldInfoPtr___9__42_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_0");
				WorldV08.__c.NativeFieldInfoPtr___9__42_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_1");
				WorldV08.__c.NativeFieldInfoPtr___9__42_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_2");
				WorldV08.__c.NativeFieldInfoPtr___9__42_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_3");
				WorldV08.__c.NativeFieldInfoPtr___9__42_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_4");
				WorldV08.__c.NativeFieldInfoPtr___9__42_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_5");
				WorldV08.__c.NativeFieldInfoPtr___9__42_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_6");
				WorldV08.__c.NativeFieldInfoPtr___9__42_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_7");
				WorldV08.__c.NativeFieldInfoPtr___9__42_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_8");
				WorldV08.__c.NativeFieldInfoPtr___9__42_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_9");
				WorldV08.__c.NativeFieldInfoPtr___9__42_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_10");
				WorldV08.__c.NativeFieldInfoPtr___9__42_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_11");
				WorldV08.__c.NativeFieldInfoPtr___9__42_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_12");
				WorldV08.__c.NativeFieldInfoPtr___9__42_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, "<>9__42_13");
				WorldV08.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691788);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691789);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691790);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691791);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_3_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691792);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691793);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_5_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691794);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_6_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691795);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_7_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691796);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_8_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691797);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_9_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691798);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_10_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691799);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_11_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691800);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_12_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691801);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_13_Internal_GordoV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691802);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_14_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691803);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_15_Internal_ResourceWaterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691804);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_16_Internal_PlacedGadgetV07_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691805);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_17_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691806);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_18_Internal_TreasurePodV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691807);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_19_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691808);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_20_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691809);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_21_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691810);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_22_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691811);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_23_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691812);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_24_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691813);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_25_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691814);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_26_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691815);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_27_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691816);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_28_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691817);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_29_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691818);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_30_Internal_ResearchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691819);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_31_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691820);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_32_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691821);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_33_Internal_ResourceNodeV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691822);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_34_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691823);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691824);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_36_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691825);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_37_Internal_PrismaBarrierV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691826);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_38_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691827);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_39_Internal_SanctuaryRoomV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691828);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_40_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691829);
				WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_41_Internal_SprinkleCanisterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691830);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691831);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691832);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691833);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_3_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691834);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691835);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_5_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691836);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_6_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691837);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_7_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691838);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_8_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691839);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_9_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691840);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_10_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691841);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_11_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691842);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_12_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691843);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_13_Internal_Void_BinaryWriter_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691844);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_14_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691845);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_15_Internal_Void_BinaryWriter_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691846);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_16_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691847);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_17_Internal_Void_BinaryWriter_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691848);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_18_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691849);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_19_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691850);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_20_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691851);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_21_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691852);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_22_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691853);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_23_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691854);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_24_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691855);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_25_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691856);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_26_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691857);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_27_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691858);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_28_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691859);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_29_Internal_Void_BinaryWriter_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691860);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_30_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691861);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_31_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691862);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_32_Internal_Void_BinaryWriter_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691863);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_33_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691864);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691865);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_35_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691866);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691867);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_37_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691868);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_38_Internal_Void_BinaryWriter_SanctuaryRoomV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691869);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_39_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691870);
				WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691871);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_0_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691872);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_1_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691873);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_2_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691874);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691875);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_4_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691876);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_5_Internal_Void_GordoV01_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691877);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691878);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_7_Internal_Void_TreasurePodV01_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691879);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_8_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691880);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_9_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691881);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_10_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691882);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_11_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691883);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_12_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691884);
				WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr, 100691885);
			}

			// Token: 0x06018C8C RID: 101516 RVA: 0x005CFE04 File Offset: 0x005CE004
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV08.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018C8D RID: 101517 RVA: 0x005CFE40 File Offset: 0x005CE040
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018C8E RID: 101518 RVA: 0x005CFE88 File Offset: 0x005CE088
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018C8F RID: 101519 RVA: 0x005CFED0 File Offset: 0x005CE0D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__39_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018C90 RID: 101520 RVA: 0x005CFF20 File Offset: 0x005CE120
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__39_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_3_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018C91 RID: 101521 RVA: 0x005CFF70 File Offset: 0x005CE170
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__39_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018C92 RID: 101522 RVA: 0x005CFFC0 File Offset: 0x005CE1C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__39_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_5_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018C93 RID: 101523 RVA: 0x005D0010 File Offset: 0x005CE210
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__39_6(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_6_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018C94 RID: 101524 RVA: 0x005D0060 File Offset: 0x005CE260
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__39_7(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_7_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018C95 RID: 101525 RVA: 0x005D00B0 File Offset: 0x005CE2B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__39_8(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_8_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018C96 RID: 101526 RVA: 0x005D0100 File Offset: 0x005CE300
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__39_9(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_9_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018C97 RID: 101527 RVA: 0x005D0150 File Offset: 0x005CE350
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__39_10(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_10_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018C98 RID: 101528 RVA: 0x005D01A0 File Offset: 0x005CE3A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__39_11(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_11_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018C99 RID: 101529 RVA: 0x005D01F0 File Offset: 0x005CE3F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_12(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_12_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018C9A RID: 101530 RVA: 0x005D0238 File Offset: 0x005CE438
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GordoV01 _LoadData_b__39_13(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_13_Internal_GordoV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoV01>(intPtr3) : null;
			}

			// Token: 0x06018C9B RID: 101531 RVA: 0x005D0288 File Offset: 0x005CE488
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__39_14(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_14_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018C9C RID: 101532 RVA: 0x005D02D8 File Offset: 0x005CE4D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceWaterV01 _LoadData_b__39_15(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_15_Internal_ResourceWaterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceWaterV01>(intPtr3) : null;
			}

			// Token: 0x06018C9D RID: 101533 RVA: 0x005D0328 File Offset: 0x005CE528
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV07 _LoadData_b__39_16(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_16_Internal_PlacedGadgetV07_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV07>(intPtr3) : null;
			}

			// Token: 0x06018C9E RID: 101534 RVA: 0x005D0378 File Offset: 0x005CE578
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_17(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_17_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018C9F RID: 101535 RVA: 0x005D03C0 File Offset: 0x005CE5C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreasurePodV01 _LoadData_b__39_18(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_18_Internal_TreasurePodV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodV01>(intPtr3) : null;
			}

			// Token: 0x06018CA0 RID: 101536 RVA: 0x005D0410 File Offset: 0x005CE610
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_19(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_19_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CA1 RID: 101537 RVA: 0x005D0458 File Offset: 0x005CE658
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SwitchHandler.State _LoadData_b__39_20(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_20_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018CA2 RID: 101538 RVA: 0x005D04A8 File Offset: 0x005CE6A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_21(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_21_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CA3 RID: 101539 RVA: 0x005D04F0 File Offset: 0x005CE6F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__39_22(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_22_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018CA4 RID: 101540 RVA: 0x005D0540 File Offset: 0x005CE740
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_23(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_23_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CA5 RID: 101541 RVA: 0x005D0588 File Offset: 0x005CE788
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__39_24(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_24_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018CA6 RID: 101542 RVA: 0x005D05D8 File Offset: 0x005CE7D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_25(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_25_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CA7 RID: 101543 RVA: 0x005D0620 File Offset: 0x005CE820
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__39_26(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_26_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018CA8 RID: 101544 RVA: 0x005D0670 File Offset: 0x005CE870
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_27(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_27_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CA9 RID: 101545 RVA: 0x005D06B8 File Offset: 0x005CE8B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__39_28(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_28_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018CAA RID: 101546 RVA: 0x005D0708 File Offset: 0x005CE908
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_29(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_29_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CAB RID: 101547 RVA: 0x005D0750 File Offset: 0x005CE950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResearchDroneV01 _LoadData_b__39_30(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_30_Internal_ResearchDroneV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneV01>(intPtr3) : null;
			}

			// Token: 0x06018CAC RID: 101548 RVA: 0x005D07A0 File Offset: 0x005CE9A0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_31(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_31_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CAD RID: 101549 RVA: 0x005D07E8 File Offset: 0x005CE9E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_32(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_32_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CAE RID: 101550 RVA: 0x005D0830 File Offset: 0x005CEA30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceNodeV01 _LoadData_b__39_33(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_33_Internal_ResourceNodeV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr3) : null;
			}

			// Token: 0x06018CAF RID: 101551 RVA: 0x005D0880 File Offset: 0x005CEA80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_34(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_34_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CB0 RID: 101552 RVA: 0x005D08C8 File Offset: 0x005CEAC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StabilizingFieldSpawnerV01 _LoadData_b__39_35(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StabilizingFieldSpawnerV01>(intPtr3) : null;
			}

			// Token: 0x06018CB1 RID: 101553 RVA: 0x005D0918 File Offset: 0x005CEB18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_36(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_36_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CB2 RID: 101554 RVA: 0x005D0960 File Offset: 0x005CEB60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PrismaBarrierV01 _LoadData_b__39_37(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_37_Internal_PrismaBarrierV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaBarrierV01>(intPtr3) : null;
			}

			// Token: 0x06018CB3 RID: 101555 RVA: 0x005D09B0 File Offset: 0x005CEBB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_38(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_38_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CB4 RID: 101556 RVA: 0x005D09F8 File Offset: 0x005CEBF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SanctuaryRoomV02 _LoadData_b__39_39(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_39_Internal_SanctuaryRoomV02_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomV02>(intPtr3) : null;
			}

			// Token: 0x06018CB5 RID: 101557 RVA: 0x005D0A48 File Offset: 0x005CEC48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_40(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_40_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CB6 RID: 101558 RVA: 0x005D0A90 File Offset: 0x005CEC90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SprinkleCanisterV01 _LoadData_b__39_41(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__LoadData_b__39_41_Internal_SprinkleCanisterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SprinkleCanisterV01>(intPtr3) : null;
			}

			// Token: 0x06018CB7 RID: 101559 RVA: 0x005D0AE0 File Offset: 0x005CECE0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__40_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CB8 RID: 101560 RVA: 0x005D0B28 File Offset: 0x005CED28
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__40_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CB9 RID: 101561 RVA: 0x005D0B70 File Offset: 0x005CED70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CBA RID: 101562 RVA: 0x005D0BC0 File Offset: 0x005CEDC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_3(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_3_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CBB RID: 101563 RVA: 0x005D0C10 File Offset: 0x005CEE10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_4(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CBC RID: 101564 RVA: 0x005D0C60 File Offset: 0x005CEE60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_5(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_5_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CBD RID: 101565 RVA: 0x005D0CB0 File Offset: 0x005CEEB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_6(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_6_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CBE RID: 101566 RVA: 0x005D0D00 File Offset: 0x005CEF00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_7(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_7_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CBF RID: 101567 RVA: 0x005D0D50 File Offset: 0x005CEF50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_8(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_8_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CC0 RID: 101568 RVA: 0x005D0DA4 File Offset: 0x005CEFA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_9(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_9_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CC1 RID: 101569 RVA: 0x005D0DF4 File Offset: 0x005CEFF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_10(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_10_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CC2 RID: 101570 RVA: 0x005D0E48 File Offset: 0x005CF048
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_11(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_11_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CC3 RID: 101571 RVA: 0x005D0E98 File Offset: 0x005CF098
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_12(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_12_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CC4 RID: 101572 RVA: 0x005D0EEC File Offset: 0x005CF0EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_13(BinaryWriter w, GordoV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_13_Internal_Void_BinaryWriter_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CC5 RID: 101573 RVA: 0x005D0F40 File Offset: 0x005CF140
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_14(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_14_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CC6 RID: 101574 RVA: 0x005D0F94 File Offset: 0x005CF194
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_15(BinaryWriter w, ResourceWaterV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_15_Internal_Void_BinaryWriter_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CC7 RID: 101575 RVA: 0x005D0FE8 File Offset: 0x005CF1E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_16(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_16_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CC8 RID: 101576 RVA: 0x005D103C File Offset: 0x005CF23C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_17(BinaryWriter w, TreasurePodV01 tp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_17_Internal_Void_BinaryWriter_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CC9 RID: 101577 RVA: 0x005D1090 File Offset: 0x005CF290
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_18(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_18_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CCA RID: 101578 RVA: 0x005D10E4 File Offset: 0x005CF2E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_19(BinaryWriter w, SwitchHandler.State val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_19_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CCB RID: 101579 RVA: 0x005D1134 File Offset: 0x005CF334
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_20(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_20_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CCC RID: 101580 RVA: 0x005D1188 File Offset: 0x005CF388
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_21(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_21_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CCD RID: 101581 RVA: 0x005D11D8 File Offset: 0x005CF3D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_22(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_22_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CCE RID: 101582 RVA: 0x005D122C File Offset: 0x005CF42C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_23(BinaryWriter w, int val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_23_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CCF RID: 101583 RVA: 0x005D127C File Offset: 0x005CF47C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_24(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_24_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CD0 RID: 101584 RVA: 0x005D12D0 File Offset: 0x005CF4D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_25(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_25_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CD1 RID: 101585 RVA: 0x005D1320 File Offset: 0x005CF520
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_26(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_26_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CD2 RID: 101586 RVA: 0x005D1374 File Offset: 0x005CF574
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_27(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_27_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CD3 RID: 101587 RVA: 0x005D13C4 File Offset: 0x005CF5C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_28(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_28_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CD4 RID: 101588 RVA: 0x005D1418 File Offset: 0x005CF618
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_29(BinaryWriter w, ResearchDroneV01 drone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drone);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_29_Internal_Void_BinaryWriter_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CD5 RID: 101589 RVA: 0x005D146C File Offset: 0x005CF66C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__40_30(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_30_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018CD6 RID: 101590 RVA: 0x005D14B4 File Offset: 0x005CF6B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_31(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_31_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CD7 RID: 101591 RVA: 0x005D1508 File Offset: 0x005CF708
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_32(BinaryWriter w, ResourceNodeV01 node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_32_Internal_Void_BinaryWriter_ResourceNodeV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CD8 RID: 101592 RVA: 0x005D155C File Offset: 0x005CF75C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_33(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_33_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CD9 RID: 101593 RVA: 0x005D15B0 File Offset: 0x005CF7B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_34(BinaryWriter w, StabilizingFieldSpawnerV01 spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CDA RID: 101594 RVA: 0x005D1604 File Offset: 0x005CF804
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_35(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_35_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CDB RID: 101595 RVA: 0x005D1658 File Offset: 0x005CF858
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_36(BinaryWriter w, PrismaBarrierV01 spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CDC RID: 101596 RVA: 0x005D16AC File Offset: 0x005CF8AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_37(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_37_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CDD RID: 101597 RVA: 0x005D1700 File Offset: 0x005CF900
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_38(BinaryWriter w, SanctuaryRoomV02 room)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(room);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_38_Internal_Void_BinaryWriter_SanctuaryRoomV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CDE RID: 101598 RVA: 0x005D1754 File Offset: 0x005CF954
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_39(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_39_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CDF RID: 101599 RVA: 0x005D17A8 File Offset: 0x005CF9A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_40(BinaryWriter w, SprinkleCanisterV01 room)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(room);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__WriteData_b__40_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CE0 RID: 101600 RVA: 0x005D17FC File Offset: 0x005CF9FC
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_0(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_0_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CE1 RID: 101601 RVA: 0x005D1848 File Offset: 0x005CFA48
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_1(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_1_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CE2 RID: 101602 RVA: 0x005D1894 File Offset: 0x005CFA94
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_2(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_2_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CE3 RID: 101603 RVA: 0x005D18E0 File Offset: 0x005CFAE0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CE4 RID: 101604 RVA: 0x005D192C File Offset: 0x005CFB2C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_4(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_4_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CE5 RID: 101605 RVA: 0x005D1978 File Offset: 0x005CFB78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_5(GordoV01 e, GordoV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_5_Internal_Void_GordoV01_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CE6 RID: 101606 RVA: 0x005D19CC File Offset: 0x005CFBCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_6(ResourceWaterV01 e, ResourceWaterV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CE7 RID: 101607 RVA: 0x005D1A20 File Offset: 0x005CFC20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_7(TreasurePodV01 e, TreasurePodV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_7_Internal_Void_TreasurePodV01_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CE8 RID: 101608 RVA: 0x005D1A74 File Offset: 0x005CFC74
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_8(SwitchHandler.State e, SwitchHandler.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_8_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CE9 RID: 101609 RVA: 0x005D1AC0 File Offset: 0x005CFCC0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_9(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_9_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CEA RID: 101610 RVA: 0x005D1B0C File Offset: 0x005CFD0C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_10(int e, int a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_10_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CEB RID: 101611 RVA: 0x005D1B58 File Offset: 0x005CFD58
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_11(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_11_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CEC RID: 101612 RVA: 0x005D1BA4 File Offset: 0x005CFDA4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_12(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_12_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CED RID: 101613 RVA: 0x005D1BF0 File Offset: 0x005CFDF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_13(ResearchDroneV01 droneExpected, ResearchDroneV01 droneActual)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneExpected);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneActual);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV08.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018CEE RID: 101614 RVA: 0x000CFB29 File Offset: 0x000CDD29
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007EF8 RID: 32504
			// (get) Token: 0x06018CEF RID: 101615 RVA: 0x005D1C44 File Offset: 0x005CFE44
			// (set) Token: 0x06018CF0 RID: 101616 RVA: 0x000CFB32 File Offset: 0x000CDD32
			public unsafe static WorldV08.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV08.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EF9 RID: 32505
			// (get) Token: 0x06018CF1 RID: 101617 RVA: 0x005D1C6C File Offset: 0x005CFE6C
			// (set) Token: 0x06018CF2 RID: 101618 RVA: 0x000CFB44 File Offset: 0x000CDD44
			public unsafe static Func<string, string> __9__39_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EFA RID: 32506
			// (get) Token: 0x06018CF3 RID: 101619 RVA: 0x005D1C94 File Offset: 0x005CFE94
			// (set) Token: 0x06018CF4 RID: 101620 RVA: 0x000CFB56 File Offset: 0x000CDD56
			public unsafe static Func<string, string> __9__39_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EFB RID: 32507
			// (get) Token: 0x06018CF5 RID: 101621 RVA: 0x005D1CBC File Offset: 0x005CFEBC
			// (set) Token: 0x06018CF6 RID: 101622 RVA: 0x000CFB68 File Offset: 0x000CDD68
			public unsafe static Func<BinaryReader, int> __9__39_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EFC RID: 32508
			// (get) Token: 0x06018CF7 RID: 101623 RVA: 0x005D1CE4 File Offset: 0x005CFEE4
			// (set) Token: 0x06018CF8 RID: 101624 RVA: 0x000CFB7A File Offset: 0x000CDD7A
			public unsafe static Func<BinaryReader, float> __9__39_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EFD RID: 32509
			// (get) Token: 0x06018CF9 RID: 101625 RVA: 0x005D1D0C File Offset: 0x005CFF0C
			// (set) Token: 0x06018CFA RID: 101626 RVA: 0x000CFB8C File Offset: 0x000CDD8C
			public unsafe static Func<BinaryReader, int> __9__39_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EFE RID: 32510
			// (get) Token: 0x06018CFB RID: 101627 RVA: 0x005D1D34 File Offset: 0x005CFF34
			// (set) Token: 0x06018CFC RID: 101628 RVA: 0x000CFB9E File Offset: 0x000CDD9E
			public unsafe static Func<BinaryReader, float> __9__39_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007EFF RID: 32511
			// (get) Token: 0x06018CFD RID: 101629 RVA: 0x005D1D5C File Offset: 0x005CFF5C
			// (set) Token: 0x06018CFE RID: 101630 RVA: 0x000CFBB0 File Offset: 0x000CDDB0
			public unsafe static Func<BinaryReader, int> __9__39_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F00 RID: 32512
			// (get) Token: 0x06018CFF RID: 101631 RVA: 0x005D1D84 File Offset: 0x005CFF84
			// (set) Token: 0x06018D00 RID: 101632 RVA: 0x000CFBC2 File Offset: 0x000CDDC2
			public unsafe static Func<BinaryReader, float> __9__39_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F01 RID: 32513
			// (get) Token: 0x06018D01 RID: 101633 RVA: 0x005D1DAC File Offset: 0x005CFFAC
			// (set) Token: 0x06018D02 RID: 101634 RVA: 0x000CFBD4 File Offset: 0x000CDDD4
			public unsafe static Func<BinaryReader, Vector3V01> __9__39_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F02 RID: 32514
			// (get) Token: 0x06018D03 RID: 101635 RVA: 0x005D1DD4 File Offset: 0x005CFFD4
			// (set) Token: 0x06018D04 RID: 101636 RVA: 0x000CFBE6 File Offset: 0x000CDDE6
			public unsafe static Func<BinaryReader, double> __9__39_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F03 RID: 32515
			// (get) Token: 0x06018D05 RID: 101637 RVA: 0x005D1DFC File Offset: 0x005CFFFC
			// (set) Token: 0x06018D06 RID: 101638 RVA: 0x000CFBF8 File Offset: 0x000CDDF8
			public unsafe static Func<BinaryReader, Vector3V01> __9__39_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F04 RID: 32516
			// (get) Token: 0x06018D07 RID: 101639 RVA: 0x005D1E24 File Offset: 0x005D0024
			// (set) Token: 0x06018D08 RID: 101640 RVA: 0x000CFC0A File Offset: 0x000CDE0A
			public unsafe static Func<BinaryReader, double> __9__39_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F05 RID: 32517
			// (get) Token: 0x06018D09 RID: 101641 RVA: 0x005D1E4C File Offset: 0x005D004C
			// (set) Token: 0x06018D0A RID: 101642 RVA: 0x000CFC1C File Offset: 0x000CDE1C
			public unsafe static Func<BinaryReader, string> __9__39_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F06 RID: 32518
			// (get) Token: 0x06018D0B RID: 101643 RVA: 0x005D1E74 File Offset: 0x005D0074
			// (set) Token: 0x06018D0C RID: 101644 RVA: 0x000CFC2E File Offset: 0x000CDE2E
			public unsafe static Func<BinaryReader, GordoV01> __9__39_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F07 RID: 32519
			// (get) Token: 0x06018D0D RID: 101645 RVA: 0x005D1E9C File Offset: 0x005D009C
			// (set) Token: 0x06018D0E RID: 101646 RVA: 0x000CFC40 File Offset: 0x000CDE40
			public unsafe static Func<BinaryReader, Vector3V01> __9__39_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F08 RID: 32520
			// (get) Token: 0x06018D0F RID: 101647 RVA: 0x005D1EC4 File Offset: 0x005D00C4
			// (set) Token: 0x06018D10 RID: 101648 RVA: 0x000CFC52 File Offset: 0x000CDE52
			public unsafe static Func<BinaryReader, ResourceWaterV01> __9__39_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F09 RID: 32521
			// (get) Token: 0x06018D11 RID: 101649 RVA: 0x005D1EEC File Offset: 0x005D00EC
			// (set) Token: 0x06018D12 RID: 101650 RVA: 0x000CFC64 File Offset: 0x000CDE64
			public unsafe static Func<BinaryReader, PlacedGadgetV07> __9__39_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PlacedGadgetV07>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F0A RID: 32522
			// (get) Token: 0x06018D13 RID: 101651 RVA: 0x005D1F14 File Offset: 0x005D0114
			// (set) Token: 0x06018D14 RID: 101652 RVA: 0x000CFC76 File Offset: 0x000CDE76
			public unsafe static Func<BinaryReader, string> __9__39_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F0B RID: 32523
			// (get) Token: 0x06018D15 RID: 101653 RVA: 0x005D1F3C File Offset: 0x005D013C
			// (set) Token: 0x06018D16 RID: 101654 RVA: 0x000CFC88 File Offset: 0x000CDE88
			public unsafe static Func<BinaryReader, TreasurePodV01> __9__39_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F0C RID: 32524
			// (get) Token: 0x06018D17 RID: 101655 RVA: 0x005D1F64 File Offset: 0x005D0164
			// (set) Token: 0x06018D18 RID: 101656 RVA: 0x000CFC9A File Offset: 0x000CDE9A
			public unsafe static Func<BinaryReader, string> __9__39_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F0D RID: 32525
			// (get) Token: 0x06018D19 RID: 101657 RVA: 0x005D1F8C File Offset: 0x005D018C
			// (set) Token: 0x06018D1A RID: 101658 RVA: 0x000CFCAC File Offset: 0x000CDEAC
			public unsafe static Func<BinaryReader, SwitchHandler.State> __9__39_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F0E RID: 32526
			// (get) Token: 0x06018D1B RID: 101659 RVA: 0x005D1FB4 File Offset: 0x005D01B4
			// (set) Token: 0x06018D1C RID: 101660 RVA: 0x000CFCBE File Offset: 0x000CDEBE
			public unsafe static Func<BinaryReader, string> __9__39_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F0F RID: 32527
			// (get) Token: 0x06018D1D RID: 101661 RVA: 0x005D1FDC File Offset: 0x005D01DC
			// (set) Token: 0x06018D1E RID: 101662 RVA: 0x000CFCD0 File Offset: 0x000CDED0
			public unsafe static Func<BinaryReader, bool> __9__39_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F10 RID: 32528
			// (get) Token: 0x06018D1F RID: 101663 RVA: 0x005D2004 File Offset: 0x005D0204
			// (set) Token: 0x06018D20 RID: 101664 RVA: 0x000CFCE2 File Offset: 0x000CDEE2
			public unsafe static Func<BinaryReader, string> __9__39_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F11 RID: 32529
			// (get) Token: 0x06018D21 RID: 101665 RVA: 0x005D202C File Offset: 0x005D022C
			// (set) Token: 0x06018D22 RID: 101666 RVA: 0x000CFCF4 File Offset: 0x000CDEF4
			public unsafe static Func<BinaryReader, int> __9__39_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F12 RID: 32530
			// (get) Token: 0x06018D23 RID: 101667 RVA: 0x005D2054 File Offset: 0x005D0254
			// (set) Token: 0x06018D24 RID: 101668 RVA: 0x000CFD06 File Offset: 0x000CDF06
			public unsafe static Func<BinaryReader, string> __9__39_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F13 RID: 32531
			// (get) Token: 0x06018D25 RID: 101669 RVA: 0x005D207C File Offset: 0x005D027C
			// (set) Token: 0x06018D26 RID: 101670 RVA: 0x000CFD18 File Offset: 0x000CDF18
			public unsafe static Func<BinaryReader, bool> __9__39_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F14 RID: 32532
			// (get) Token: 0x06018D27 RID: 101671 RVA: 0x005D20A4 File Offset: 0x005D02A4
			// (set) Token: 0x06018D28 RID: 101672 RVA: 0x000CFD2A File Offset: 0x000CDF2A
			public unsafe static Func<BinaryReader, string> __9__39_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F15 RID: 32533
			// (get) Token: 0x06018D29 RID: 101673 RVA: 0x005D20CC File Offset: 0x005D02CC
			// (set) Token: 0x06018D2A RID: 101674 RVA: 0x000CFD3C File Offset: 0x000CDF3C
			public unsafe static Func<BinaryReader, bool> __9__39_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F16 RID: 32534
			// (get) Token: 0x06018D2B RID: 101675 RVA: 0x005D20F4 File Offset: 0x005D02F4
			// (set) Token: 0x06018D2C RID: 101676 RVA: 0x000CFD4E File Offset: 0x000CDF4E
			public unsafe static Func<BinaryReader, string> __9__39_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F17 RID: 32535
			// (get) Token: 0x06018D2D RID: 101677 RVA: 0x005D211C File Offset: 0x005D031C
			// (set) Token: 0x06018D2E RID: 101678 RVA: 0x000CFD60 File Offset: 0x000CDF60
			public unsafe static Func<BinaryReader, ResearchDroneV01> __9__39_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F18 RID: 32536
			// (get) Token: 0x06018D2F RID: 101679 RVA: 0x005D2144 File Offset: 0x005D0344
			// (set) Token: 0x06018D30 RID: 101680 RVA: 0x000CFD72 File Offset: 0x000CDF72
			public unsafe static Func<string, string> __9__39_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F19 RID: 32537
			// (get) Token: 0x06018D31 RID: 101681 RVA: 0x005D216C File Offset: 0x005D036C
			// (set) Token: 0x06018D32 RID: 101682 RVA: 0x000CFD84 File Offset: 0x000CDF84
			public unsafe static Func<BinaryReader, string> __9__39_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F1A RID: 32538
			// (get) Token: 0x06018D33 RID: 101683 RVA: 0x005D2194 File Offset: 0x005D0394
			// (set) Token: 0x06018D34 RID: 101684 RVA: 0x000CFD96 File Offset: 0x000CDF96
			public unsafe static Func<BinaryReader, ResourceNodeV01> __9__39_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F1B RID: 32539
			// (get) Token: 0x06018D35 RID: 101685 RVA: 0x005D21BC File Offset: 0x005D03BC
			// (set) Token: 0x06018D36 RID: 101686 RVA: 0x000CFDA8 File Offset: 0x000CDFA8
			public unsafe static Func<BinaryReader, string> __9__39_34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F1C RID: 32540
			// (get) Token: 0x06018D37 RID: 101687 RVA: 0x005D21E4 File Offset: 0x005D03E4
			// (set) Token: 0x06018D38 RID: 101688 RVA: 0x000CFDBA File Offset: 0x000CDFBA
			public unsafe static Func<BinaryReader, StabilizingFieldSpawnerV01> __9__39_35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, StabilizingFieldSpawnerV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F1D RID: 32541
			// (get) Token: 0x06018D39 RID: 101689 RVA: 0x005D220C File Offset: 0x005D040C
			// (set) Token: 0x06018D3A RID: 101690 RVA: 0x000CFDCC File Offset: 0x000CDFCC
			public unsafe static Func<BinaryReader, string> __9__39_36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F1E RID: 32542
			// (get) Token: 0x06018D3B RID: 101691 RVA: 0x005D2234 File Offset: 0x005D0434
			// (set) Token: 0x06018D3C RID: 101692 RVA: 0x000CFDDE File Offset: 0x000CDFDE
			public unsafe static Func<BinaryReader, PrismaBarrierV01> __9__39_37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PrismaBarrierV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F1F RID: 32543
			// (get) Token: 0x06018D3D RID: 101693 RVA: 0x005D225C File Offset: 0x005D045C
			// (set) Token: 0x06018D3E RID: 101694 RVA: 0x000CFDF0 File Offset: 0x000CDFF0
			public unsafe static Func<BinaryReader, string> __9__39_38
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_38, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_38, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F20 RID: 32544
			// (get) Token: 0x06018D3F RID: 101695 RVA: 0x005D2284 File Offset: 0x005D0484
			// (set) Token: 0x06018D40 RID: 101696 RVA: 0x000CFE02 File Offset: 0x000CE002
			public unsafe static Func<BinaryReader, SanctuaryRoomV02> __9__39_39
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_39, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SanctuaryRoomV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_39, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F21 RID: 32545
			// (get) Token: 0x06018D41 RID: 101697 RVA: 0x005D22AC File Offset: 0x005D04AC
			// (set) Token: 0x06018D42 RID: 101698 RVA: 0x000CFE14 File Offset: 0x000CE014
			public unsafe static Func<BinaryReader, string> __9__39_40
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_40, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_40, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F22 RID: 32546
			// (get) Token: 0x06018D43 RID: 101699 RVA: 0x005D22D4 File Offset: 0x005D04D4
			// (set) Token: 0x06018D44 RID: 101700 RVA: 0x000CFE26 File Offset: 0x000CE026
			public unsafe static Func<BinaryReader, SprinkleCanisterV01> __9__39_41
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__39_41, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SprinkleCanisterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__39_41, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F23 RID: 32547
			// (get) Token: 0x06018D45 RID: 101701 RVA: 0x005D22FC File Offset: 0x005D04FC
			// (set) Token: 0x06018D46 RID: 101702 RVA: 0x000CFE38 File Offset: 0x000CE038
			public unsafe static Func<string, string> __9__40_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F24 RID: 32548
			// (get) Token: 0x06018D47 RID: 101703 RVA: 0x005D2324 File Offset: 0x005D0524
			// (set) Token: 0x06018D48 RID: 101704 RVA: 0x000CFE4A File Offset: 0x000CE04A
			public unsafe static Func<string, string> __9__40_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F25 RID: 32549
			// (get) Token: 0x06018D49 RID: 101705 RVA: 0x005D234C File Offset: 0x005D054C
			// (set) Token: 0x06018D4A RID: 101706 RVA: 0x000CFE5C File Offset: 0x000CE05C
			public unsafe static Action<BinaryWriter, int> __9__40_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F26 RID: 32550
			// (get) Token: 0x06018D4B RID: 101707 RVA: 0x005D2374 File Offset: 0x005D0574
			// (set) Token: 0x06018D4C RID: 101708 RVA: 0x000CFE6E File Offset: 0x000CE06E
			public unsafe static Action<BinaryWriter, float> __9__40_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F27 RID: 32551
			// (get) Token: 0x06018D4D RID: 101709 RVA: 0x005D239C File Offset: 0x005D059C
			// (set) Token: 0x06018D4E RID: 101710 RVA: 0x000CFE80 File Offset: 0x000CE080
			public unsafe static Action<BinaryWriter, int> __9__40_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F28 RID: 32552
			// (get) Token: 0x06018D4F RID: 101711 RVA: 0x005D23C4 File Offset: 0x005D05C4
			// (set) Token: 0x06018D50 RID: 101712 RVA: 0x000CFE92 File Offset: 0x000CE092
			public unsafe static Action<BinaryWriter, float> __9__40_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F29 RID: 32553
			// (get) Token: 0x06018D51 RID: 101713 RVA: 0x005D23EC File Offset: 0x005D05EC
			// (set) Token: 0x06018D52 RID: 101714 RVA: 0x000CFEA4 File Offset: 0x000CE0A4
			public unsafe static Action<BinaryWriter, int> __9__40_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F2A RID: 32554
			// (get) Token: 0x06018D53 RID: 101715 RVA: 0x005D2414 File Offset: 0x005D0614
			// (set) Token: 0x06018D54 RID: 101716 RVA: 0x000CFEB6 File Offset: 0x000CE0B6
			public unsafe static Action<BinaryWriter, float> __9__40_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F2B RID: 32555
			// (get) Token: 0x06018D55 RID: 101717 RVA: 0x005D243C File Offset: 0x005D063C
			// (set) Token: 0x06018D56 RID: 101718 RVA: 0x000CFEC8 File Offset: 0x000CE0C8
			public unsafe static Action<BinaryWriter, Vector3V01> __9__40_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F2C RID: 32556
			// (get) Token: 0x06018D57 RID: 101719 RVA: 0x005D2464 File Offset: 0x005D0664
			// (set) Token: 0x06018D58 RID: 101720 RVA: 0x000CFEDA File Offset: 0x000CE0DA
			public unsafe static Action<BinaryWriter, double> __9__40_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F2D RID: 32557
			// (get) Token: 0x06018D59 RID: 101721 RVA: 0x005D248C File Offset: 0x005D068C
			// (set) Token: 0x06018D5A RID: 101722 RVA: 0x000CFEEC File Offset: 0x000CE0EC
			public unsafe static Action<BinaryWriter, Vector3V01> __9__40_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F2E RID: 32558
			// (get) Token: 0x06018D5B RID: 101723 RVA: 0x005D24B4 File Offset: 0x005D06B4
			// (set) Token: 0x06018D5C RID: 101724 RVA: 0x000CFEFE File Offset: 0x000CE0FE
			public unsafe static Action<BinaryWriter, double> __9__40_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F2F RID: 32559
			// (get) Token: 0x06018D5D RID: 101725 RVA: 0x005D24DC File Offset: 0x005D06DC
			// (set) Token: 0x06018D5E RID: 101726 RVA: 0x000CFF10 File Offset: 0x000CE110
			public unsafe static Action<BinaryWriter, string> __9__40_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F30 RID: 32560
			// (get) Token: 0x06018D5F RID: 101727 RVA: 0x005D2504 File Offset: 0x005D0704
			// (set) Token: 0x06018D60 RID: 101728 RVA: 0x000CFF22 File Offset: 0x000CE122
			public unsafe static Action<BinaryWriter, GordoV01> __9__40_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F31 RID: 32561
			// (get) Token: 0x06018D61 RID: 101729 RVA: 0x005D252C File Offset: 0x005D072C
			// (set) Token: 0x06018D62 RID: 101730 RVA: 0x000CFF34 File Offset: 0x000CE134
			public unsafe static Action<BinaryWriter, Vector3V01> __9__40_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F32 RID: 32562
			// (get) Token: 0x06018D63 RID: 101731 RVA: 0x005D2554 File Offset: 0x005D0754
			// (set) Token: 0x06018D64 RID: 101732 RVA: 0x000CFF46 File Offset: 0x000CE146
			public unsafe static Action<BinaryWriter, ResourceWaterV01> __9__40_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F33 RID: 32563
			// (get) Token: 0x06018D65 RID: 101733 RVA: 0x005D257C File Offset: 0x005D077C
			// (set) Token: 0x06018D66 RID: 101734 RVA: 0x000CFF58 File Offset: 0x000CE158
			public unsafe static Action<BinaryWriter, string> __9__40_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F34 RID: 32564
			// (get) Token: 0x06018D67 RID: 101735 RVA: 0x005D25A4 File Offset: 0x005D07A4
			// (set) Token: 0x06018D68 RID: 101736 RVA: 0x000CFF6A File Offset: 0x000CE16A
			public unsafe static Action<BinaryWriter, TreasurePodV01> __9__40_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F35 RID: 32565
			// (get) Token: 0x06018D69 RID: 101737 RVA: 0x005D25CC File Offset: 0x005D07CC
			// (set) Token: 0x06018D6A RID: 101738 RVA: 0x000CFF7C File Offset: 0x000CE17C
			public unsafe static Action<BinaryWriter, string> __9__40_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F36 RID: 32566
			// (get) Token: 0x06018D6B RID: 101739 RVA: 0x005D25F4 File Offset: 0x005D07F4
			// (set) Token: 0x06018D6C RID: 101740 RVA: 0x000CFF8E File Offset: 0x000CE18E
			public unsafe static Action<BinaryWriter, SwitchHandler.State> __9__40_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F37 RID: 32567
			// (get) Token: 0x06018D6D RID: 101741 RVA: 0x005D261C File Offset: 0x005D081C
			// (set) Token: 0x06018D6E RID: 101742 RVA: 0x000CFFA0 File Offset: 0x000CE1A0
			public unsafe static Action<BinaryWriter, string> __9__40_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F38 RID: 32568
			// (get) Token: 0x06018D6F RID: 101743 RVA: 0x005D2644 File Offset: 0x005D0844
			// (set) Token: 0x06018D70 RID: 101744 RVA: 0x000CFFB2 File Offset: 0x000CE1B2
			public unsafe static Action<BinaryWriter, bool> __9__40_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F39 RID: 32569
			// (get) Token: 0x06018D71 RID: 101745 RVA: 0x005D266C File Offset: 0x005D086C
			// (set) Token: 0x06018D72 RID: 101746 RVA: 0x000CFFC4 File Offset: 0x000CE1C4
			public unsafe static Action<BinaryWriter, string> __9__40_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F3A RID: 32570
			// (get) Token: 0x06018D73 RID: 101747 RVA: 0x005D2694 File Offset: 0x005D0894
			// (set) Token: 0x06018D74 RID: 101748 RVA: 0x000CFFD6 File Offset: 0x000CE1D6
			public unsafe static Action<BinaryWriter, int> __9__40_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F3B RID: 32571
			// (get) Token: 0x06018D75 RID: 101749 RVA: 0x005D26BC File Offset: 0x005D08BC
			// (set) Token: 0x06018D76 RID: 101750 RVA: 0x000CFFE8 File Offset: 0x000CE1E8
			public unsafe static Action<BinaryWriter, string> __9__40_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F3C RID: 32572
			// (get) Token: 0x06018D77 RID: 101751 RVA: 0x005D26E4 File Offset: 0x005D08E4
			// (set) Token: 0x06018D78 RID: 101752 RVA: 0x000CFFFA File Offset: 0x000CE1FA
			public unsafe static Action<BinaryWriter, bool> __9__40_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F3D RID: 32573
			// (get) Token: 0x06018D79 RID: 101753 RVA: 0x005D270C File Offset: 0x005D090C
			// (set) Token: 0x06018D7A RID: 101754 RVA: 0x000D000C File Offset: 0x000CE20C
			public unsafe static Action<BinaryWriter, string> __9__40_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F3E RID: 32574
			// (get) Token: 0x06018D7B RID: 101755 RVA: 0x005D2734 File Offset: 0x005D0934
			// (set) Token: 0x06018D7C RID: 101756 RVA: 0x000D001E File Offset: 0x000CE21E
			public unsafe static Action<BinaryWriter, bool> __9__40_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F3F RID: 32575
			// (get) Token: 0x06018D7D RID: 101757 RVA: 0x005D275C File Offset: 0x005D095C
			// (set) Token: 0x06018D7E RID: 101758 RVA: 0x000D0030 File Offset: 0x000CE230
			public unsafe static Action<BinaryWriter, string> __9__40_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F40 RID: 32576
			// (get) Token: 0x06018D7F RID: 101759 RVA: 0x005D2784 File Offset: 0x005D0984
			// (set) Token: 0x06018D80 RID: 101760 RVA: 0x000D0042 File Offset: 0x000CE242
			public unsafe static Action<BinaryWriter, ResearchDroneV01> __9__40_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F41 RID: 32577
			// (get) Token: 0x06018D81 RID: 101761 RVA: 0x005D27AC File Offset: 0x005D09AC
			// (set) Token: 0x06018D82 RID: 101762 RVA: 0x000D0054 File Offset: 0x000CE254
			public unsafe static Func<string, string> __9__40_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F42 RID: 32578
			// (get) Token: 0x06018D83 RID: 101763 RVA: 0x005D27D4 File Offset: 0x005D09D4
			// (set) Token: 0x06018D84 RID: 101764 RVA: 0x000D0066 File Offset: 0x000CE266
			public unsafe static Action<BinaryWriter, string> __9__40_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F43 RID: 32579
			// (get) Token: 0x06018D85 RID: 101765 RVA: 0x005D27FC File Offset: 0x005D09FC
			// (set) Token: 0x06018D86 RID: 101766 RVA: 0x000D0078 File Offset: 0x000CE278
			public unsafe static Action<BinaryWriter, ResourceNodeV01> __9__40_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F44 RID: 32580
			// (get) Token: 0x06018D87 RID: 101767 RVA: 0x005D2824 File Offset: 0x005D0A24
			// (set) Token: 0x06018D88 RID: 101768 RVA: 0x000D008A File Offset: 0x000CE28A
			public unsafe static Action<BinaryWriter, string> __9__40_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F45 RID: 32581
			// (get) Token: 0x06018D89 RID: 101769 RVA: 0x005D284C File Offset: 0x005D0A4C
			// (set) Token: 0x06018D8A RID: 101770 RVA: 0x000D009C File Offset: 0x000CE29C
			public unsafe static Action<BinaryWriter, StabilizingFieldSpawnerV01> __9__40_34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, StabilizingFieldSpawnerV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F46 RID: 32582
			// (get) Token: 0x06018D8B RID: 101771 RVA: 0x005D2874 File Offset: 0x005D0A74
			// (set) Token: 0x06018D8C RID: 101772 RVA: 0x000D00AE File Offset: 0x000CE2AE
			public unsafe static Action<BinaryWriter, string> __9__40_35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F47 RID: 32583
			// (get) Token: 0x06018D8D RID: 101773 RVA: 0x005D289C File Offset: 0x005D0A9C
			// (set) Token: 0x06018D8E RID: 101774 RVA: 0x000D00C0 File Offset: 0x000CE2C0
			public unsafe static Action<BinaryWriter, PrismaBarrierV01> __9__40_36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, PrismaBarrierV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F48 RID: 32584
			// (get) Token: 0x06018D8F RID: 101775 RVA: 0x005D28C4 File Offset: 0x005D0AC4
			// (set) Token: 0x06018D90 RID: 101776 RVA: 0x000D00D2 File Offset: 0x000CE2D2
			public unsafe static Action<BinaryWriter, string> __9__40_37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F49 RID: 32585
			// (get) Token: 0x06018D91 RID: 101777 RVA: 0x005D28EC File Offset: 0x005D0AEC
			// (set) Token: 0x06018D92 RID: 101778 RVA: 0x000D00E4 File Offset: 0x000CE2E4
			public unsafe static Action<BinaryWriter, SanctuaryRoomV02> __9__40_38
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_38, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SanctuaryRoomV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_38, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F4A RID: 32586
			// (get) Token: 0x06018D93 RID: 101779 RVA: 0x005D2914 File Offset: 0x005D0B14
			// (set) Token: 0x06018D94 RID: 101780 RVA: 0x000D00F6 File Offset: 0x000CE2F6
			public unsafe static Action<BinaryWriter, string> __9__40_39
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_39, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_39, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F4B RID: 32587
			// (get) Token: 0x06018D95 RID: 101781 RVA: 0x005D293C File Offset: 0x005D0B3C
			// (set) Token: 0x06018D96 RID: 101782 RVA: 0x000D0108 File Offset: 0x000CE308
			public unsafe static Action<BinaryWriter, SprinkleCanisterV01> __9__40_40
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__40_40, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SprinkleCanisterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__40_40, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F4C RID: 32588
			// (get) Token: 0x06018D97 RID: 101783 RVA: 0x005D2964 File Offset: 0x005D0B64
			// (set) Token: 0x06018D98 RID: 101784 RVA: 0x000D011A File Offset: 0x000CE31A
			public unsafe static Action<float, float> __9__42_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F4D RID: 32589
			// (get) Token: 0x06018D99 RID: 101785 RVA: 0x005D298C File Offset: 0x005D0B8C
			// (set) Token: 0x06018D9A RID: 101786 RVA: 0x000D012C File Offset: 0x000CE32C
			public unsafe static Action<float, float> __9__42_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F4E RID: 32590
			// (get) Token: 0x06018D9B RID: 101787 RVA: 0x005D29B4 File Offset: 0x005D0BB4
			// (set) Token: 0x06018D9C RID: 101788 RVA: 0x000D013E File Offset: 0x000CE33E
			public unsafe static Action<float, float> __9__42_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F4F RID: 32591
			// (get) Token: 0x06018D9D RID: 101789 RVA: 0x005D29DC File Offset: 0x005D0BDC
			// (set) Token: 0x06018D9E RID: 101790 RVA: 0x000D0150 File Offset: 0x000CE350
			public unsafe static Action<double, double> __9__42_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F50 RID: 32592
			// (get) Token: 0x06018D9F RID: 101791 RVA: 0x005D2A04 File Offset: 0x005D0C04
			// (set) Token: 0x06018DA0 RID: 101792 RVA: 0x000D0162 File Offset: 0x000CE362
			public unsafe static Action<double, double> __9__42_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F51 RID: 32593
			// (get) Token: 0x06018DA1 RID: 101793 RVA: 0x005D2A2C File Offset: 0x005D0C2C
			// (set) Token: 0x06018DA2 RID: 101794 RVA: 0x000D0174 File Offset: 0x000CE374
			public unsafe static Action<GordoV01, GordoV01> __9__42_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GordoV01, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F52 RID: 32594
			// (get) Token: 0x06018DA3 RID: 101795 RVA: 0x005D2A54 File Offset: 0x005D0C54
			// (set) Token: 0x06018DA4 RID: 101796 RVA: 0x000D0186 File Offset: 0x000CE386
			public unsafe static Action<ResourceWaterV01, ResourceWaterV01> __9__42_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResourceWaterV01, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F53 RID: 32595
			// (get) Token: 0x06018DA5 RID: 101797 RVA: 0x005D2A7C File Offset: 0x005D0C7C
			// (set) Token: 0x06018DA6 RID: 101798 RVA: 0x000D0198 File Offset: 0x000CE398
			public unsafe static Action<TreasurePodV01, TreasurePodV01> __9__42_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TreasurePodV01, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F54 RID: 32596
			// (get) Token: 0x06018DA7 RID: 101799 RVA: 0x005D2AA4 File Offset: 0x005D0CA4
			// (set) Token: 0x06018DA8 RID: 101800 RVA: 0x000D01AA File Offset: 0x000CE3AA
			public unsafe static Action<SwitchHandler.State, SwitchHandler.State> __9__42_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<SwitchHandler.State, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F55 RID: 32597
			// (get) Token: 0x06018DA9 RID: 101801 RVA: 0x005D2ACC File Offset: 0x005D0CCC
			// (set) Token: 0x06018DAA RID: 101802 RVA: 0x000D01BC File Offset: 0x000CE3BC
			public unsafe static Action<bool, bool> __9__42_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F56 RID: 32598
			// (get) Token: 0x06018DAB RID: 101803 RVA: 0x005D2AF4 File Offset: 0x005D0CF4
			// (set) Token: 0x06018DAC RID: 101804 RVA: 0x000D01CE File Offset: 0x000CE3CE
			public unsafe static Action<int, int> __9__42_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F57 RID: 32599
			// (get) Token: 0x06018DAD RID: 101805 RVA: 0x005D2B1C File Offset: 0x005D0D1C
			// (set) Token: 0x06018DAE RID: 101806 RVA: 0x000D01E0 File Offset: 0x000CE3E0
			public unsafe static Action<bool, bool> __9__42_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F58 RID: 32600
			// (get) Token: 0x06018DAF RID: 101807 RVA: 0x005D2B44 File Offset: 0x005D0D44
			// (set) Token: 0x06018DB0 RID: 101808 RVA: 0x000D01F2 File Offset: 0x000CE3F2
			public unsafe static Action<bool, bool> __9__42_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F59 RID: 32601
			// (get) Token: 0x06018DB1 RID: 101809 RVA: 0x005D2B6C File Offset: 0x005D0D6C
			// (set) Token: 0x06018DB2 RID: 101810 RVA: 0x000D0204 File Offset: 0x000CE404
			public unsafe static Action<ResearchDroneV01, ResearchDroneV01> __9__42_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV08.__c.NativeFieldInfoPtr___9__42_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneV01, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV08.__c.NativeFieldInfoPtr___9__42_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010079 RID: 65657
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401007A RID: 65658
			private static readonly IntPtr NativeFieldInfoPtr___9__39_0;

			// Token: 0x0401007B RID: 65659
			private static readonly IntPtr NativeFieldInfoPtr___9__39_1;

			// Token: 0x0401007C RID: 65660
			private static readonly IntPtr NativeFieldInfoPtr___9__39_2;

			// Token: 0x0401007D RID: 65661
			private static readonly IntPtr NativeFieldInfoPtr___9__39_3;

			// Token: 0x0401007E RID: 65662
			private static readonly IntPtr NativeFieldInfoPtr___9__39_4;

			// Token: 0x0401007F RID: 65663
			private static readonly IntPtr NativeFieldInfoPtr___9__39_5;

			// Token: 0x04010080 RID: 65664
			private static readonly IntPtr NativeFieldInfoPtr___9__39_6;

			// Token: 0x04010081 RID: 65665
			private static readonly IntPtr NativeFieldInfoPtr___9__39_7;

			// Token: 0x04010082 RID: 65666
			private static readonly IntPtr NativeFieldInfoPtr___9__39_8;

			// Token: 0x04010083 RID: 65667
			private static readonly IntPtr NativeFieldInfoPtr___9__39_9;

			// Token: 0x04010084 RID: 65668
			private static readonly IntPtr NativeFieldInfoPtr___9__39_10;

			// Token: 0x04010085 RID: 65669
			private static readonly IntPtr NativeFieldInfoPtr___9__39_11;

			// Token: 0x04010086 RID: 65670
			private static readonly IntPtr NativeFieldInfoPtr___9__39_12;

			// Token: 0x04010087 RID: 65671
			private static readonly IntPtr NativeFieldInfoPtr___9__39_13;

			// Token: 0x04010088 RID: 65672
			private static readonly IntPtr NativeFieldInfoPtr___9__39_14;

			// Token: 0x04010089 RID: 65673
			private static readonly IntPtr NativeFieldInfoPtr___9__39_15;

			// Token: 0x0401008A RID: 65674
			private static readonly IntPtr NativeFieldInfoPtr___9__39_16;

			// Token: 0x0401008B RID: 65675
			private static readonly IntPtr NativeFieldInfoPtr___9__39_17;

			// Token: 0x0401008C RID: 65676
			private static readonly IntPtr NativeFieldInfoPtr___9__39_18;

			// Token: 0x0401008D RID: 65677
			private static readonly IntPtr NativeFieldInfoPtr___9__39_19;

			// Token: 0x0401008E RID: 65678
			private static readonly IntPtr NativeFieldInfoPtr___9__39_20;

			// Token: 0x0401008F RID: 65679
			private static readonly IntPtr NativeFieldInfoPtr___9__39_21;

			// Token: 0x04010090 RID: 65680
			private static readonly IntPtr NativeFieldInfoPtr___9__39_22;

			// Token: 0x04010091 RID: 65681
			private static readonly IntPtr NativeFieldInfoPtr___9__39_23;

			// Token: 0x04010092 RID: 65682
			private static readonly IntPtr NativeFieldInfoPtr___9__39_24;

			// Token: 0x04010093 RID: 65683
			private static readonly IntPtr NativeFieldInfoPtr___9__39_25;

			// Token: 0x04010094 RID: 65684
			private static readonly IntPtr NativeFieldInfoPtr___9__39_26;

			// Token: 0x04010095 RID: 65685
			private static readonly IntPtr NativeFieldInfoPtr___9__39_27;

			// Token: 0x04010096 RID: 65686
			private static readonly IntPtr NativeFieldInfoPtr___9__39_28;

			// Token: 0x04010097 RID: 65687
			private static readonly IntPtr NativeFieldInfoPtr___9__39_29;

			// Token: 0x04010098 RID: 65688
			private static readonly IntPtr NativeFieldInfoPtr___9__39_30;

			// Token: 0x04010099 RID: 65689
			private static readonly IntPtr NativeFieldInfoPtr___9__39_31;

			// Token: 0x0401009A RID: 65690
			private static readonly IntPtr NativeFieldInfoPtr___9__39_32;

			// Token: 0x0401009B RID: 65691
			private static readonly IntPtr NativeFieldInfoPtr___9__39_33;

			// Token: 0x0401009C RID: 65692
			private static readonly IntPtr NativeFieldInfoPtr___9__39_34;

			// Token: 0x0401009D RID: 65693
			private static readonly IntPtr NativeFieldInfoPtr___9__39_35;

			// Token: 0x0401009E RID: 65694
			private static readonly IntPtr NativeFieldInfoPtr___9__39_36;

			// Token: 0x0401009F RID: 65695
			private static readonly IntPtr NativeFieldInfoPtr___9__39_37;

			// Token: 0x040100A0 RID: 65696
			private static readonly IntPtr NativeFieldInfoPtr___9__39_38;

			// Token: 0x040100A1 RID: 65697
			private static readonly IntPtr NativeFieldInfoPtr___9__39_39;

			// Token: 0x040100A2 RID: 65698
			private static readonly IntPtr NativeFieldInfoPtr___9__39_40;

			// Token: 0x040100A3 RID: 65699
			private static readonly IntPtr NativeFieldInfoPtr___9__39_41;

			// Token: 0x040100A4 RID: 65700
			private static readonly IntPtr NativeFieldInfoPtr___9__40_0;

			// Token: 0x040100A5 RID: 65701
			private static readonly IntPtr NativeFieldInfoPtr___9__40_1;

			// Token: 0x040100A6 RID: 65702
			private static readonly IntPtr NativeFieldInfoPtr___9__40_2;

			// Token: 0x040100A7 RID: 65703
			private static readonly IntPtr NativeFieldInfoPtr___9__40_3;

			// Token: 0x040100A8 RID: 65704
			private static readonly IntPtr NativeFieldInfoPtr___9__40_4;

			// Token: 0x040100A9 RID: 65705
			private static readonly IntPtr NativeFieldInfoPtr___9__40_5;

			// Token: 0x040100AA RID: 65706
			private static readonly IntPtr NativeFieldInfoPtr___9__40_6;

			// Token: 0x040100AB RID: 65707
			private static readonly IntPtr NativeFieldInfoPtr___9__40_7;

			// Token: 0x040100AC RID: 65708
			private static readonly IntPtr NativeFieldInfoPtr___9__40_8;

			// Token: 0x040100AD RID: 65709
			private static readonly IntPtr NativeFieldInfoPtr___9__40_9;

			// Token: 0x040100AE RID: 65710
			private static readonly IntPtr NativeFieldInfoPtr___9__40_10;

			// Token: 0x040100AF RID: 65711
			private static readonly IntPtr NativeFieldInfoPtr___9__40_11;

			// Token: 0x040100B0 RID: 65712
			private static readonly IntPtr NativeFieldInfoPtr___9__40_12;

			// Token: 0x040100B1 RID: 65713
			private static readonly IntPtr NativeFieldInfoPtr___9__40_13;

			// Token: 0x040100B2 RID: 65714
			private static readonly IntPtr NativeFieldInfoPtr___9__40_14;

			// Token: 0x040100B3 RID: 65715
			private static readonly IntPtr NativeFieldInfoPtr___9__40_15;

			// Token: 0x040100B4 RID: 65716
			private static readonly IntPtr NativeFieldInfoPtr___9__40_16;

			// Token: 0x040100B5 RID: 65717
			private static readonly IntPtr NativeFieldInfoPtr___9__40_17;

			// Token: 0x040100B6 RID: 65718
			private static readonly IntPtr NativeFieldInfoPtr___9__40_18;

			// Token: 0x040100B7 RID: 65719
			private static readonly IntPtr NativeFieldInfoPtr___9__40_19;

			// Token: 0x040100B8 RID: 65720
			private static readonly IntPtr NativeFieldInfoPtr___9__40_20;

			// Token: 0x040100B9 RID: 65721
			private static readonly IntPtr NativeFieldInfoPtr___9__40_21;

			// Token: 0x040100BA RID: 65722
			private static readonly IntPtr NativeFieldInfoPtr___9__40_22;

			// Token: 0x040100BB RID: 65723
			private static readonly IntPtr NativeFieldInfoPtr___9__40_23;

			// Token: 0x040100BC RID: 65724
			private static readonly IntPtr NativeFieldInfoPtr___9__40_24;

			// Token: 0x040100BD RID: 65725
			private static readonly IntPtr NativeFieldInfoPtr___9__40_25;

			// Token: 0x040100BE RID: 65726
			private static readonly IntPtr NativeFieldInfoPtr___9__40_26;

			// Token: 0x040100BF RID: 65727
			private static readonly IntPtr NativeFieldInfoPtr___9__40_27;

			// Token: 0x040100C0 RID: 65728
			private static readonly IntPtr NativeFieldInfoPtr___9__40_28;

			// Token: 0x040100C1 RID: 65729
			private static readonly IntPtr NativeFieldInfoPtr___9__40_29;

			// Token: 0x040100C2 RID: 65730
			private static readonly IntPtr NativeFieldInfoPtr___9__40_30;

			// Token: 0x040100C3 RID: 65731
			private static readonly IntPtr NativeFieldInfoPtr___9__40_31;

			// Token: 0x040100C4 RID: 65732
			private static readonly IntPtr NativeFieldInfoPtr___9__40_32;

			// Token: 0x040100C5 RID: 65733
			private static readonly IntPtr NativeFieldInfoPtr___9__40_33;

			// Token: 0x040100C6 RID: 65734
			private static readonly IntPtr NativeFieldInfoPtr___9__40_34;

			// Token: 0x040100C7 RID: 65735
			private static readonly IntPtr NativeFieldInfoPtr___9__40_35;

			// Token: 0x040100C8 RID: 65736
			private static readonly IntPtr NativeFieldInfoPtr___9__40_36;

			// Token: 0x040100C9 RID: 65737
			private static readonly IntPtr NativeFieldInfoPtr___9__40_37;

			// Token: 0x040100CA RID: 65738
			private static readonly IntPtr NativeFieldInfoPtr___9__40_38;

			// Token: 0x040100CB RID: 65739
			private static readonly IntPtr NativeFieldInfoPtr___9__40_39;

			// Token: 0x040100CC RID: 65740
			private static readonly IntPtr NativeFieldInfoPtr___9__40_40;

			// Token: 0x040100CD RID: 65741
			private static readonly IntPtr NativeFieldInfoPtr___9__42_0;

			// Token: 0x040100CE RID: 65742
			private static readonly IntPtr NativeFieldInfoPtr___9__42_1;

			// Token: 0x040100CF RID: 65743
			private static readonly IntPtr NativeFieldInfoPtr___9__42_2;

			// Token: 0x040100D0 RID: 65744
			private static readonly IntPtr NativeFieldInfoPtr___9__42_3;

			// Token: 0x040100D1 RID: 65745
			private static readonly IntPtr NativeFieldInfoPtr___9__42_4;

			// Token: 0x040100D2 RID: 65746
			private static readonly IntPtr NativeFieldInfoPtr___9__42_5;

			// Token: 0x040100D3 RID: 65747
			private static readonly IntPtr NativeFieldInfoPtr___9__42_6;

			// Token: 0x040100D4 RID: 65748
			private static readonly IntPtr NativeFieldInfoPtr___9__42_7;

			// Token: 0x040100D5 RID: 65749
			private static readonly IntPtr NativeFieldInfoPtr___9__42_8;

			// Token: 0x040100D6 RID: 65750
			private static readonly IntPtr NativeFieldInfoPtr___9__42_9;

			// Token: 0x040100D7 RID: 65751
			private static readonly IntPtr NativeFieldInfoPtr___9__42_10;

			// Token: 0x040100D8 RID: 65752
			private static readonly IntPtr NativeFieldInfoPtr___9__42_11;

			// Token: 0x040100D9 RID: 65753
			private static readonly IntPtr NativeFieldInfoPtr___9__42_12;

			// Token: 0x040100DA RID: 65754
			private static readonly IntPtr NativeFieldInfoPtr___9__42_13;

			// Token: 0x040100DB RID: 65755
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040100DC RID: 65756
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_0_Internal_String_String_0;

			// Token: 0x040100DD RID: 65757
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_1_Internal_String_String_0;

			// Token: 0x040100DE RID: 65758
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_2_Internal_Int32_BinaryReader_0;

			// Token: 0x040100DF RID: 65759
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_3_Internal_Single_BinaryReader_0;

			// Token: 0x040100E0 RID: 65760
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_4_Internal_Int32_BinaryReader_0;

			// Token: 0x040100E1 RID: 65761
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_5_Internal_Single_BinaryReader_0;

			// Token: 0x040100E2 RID: 65762
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_6_Internal_Int32_BinaryReader_0;

			// Token: 0x040100E3 RID: 65763
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_7_Internal_Single_BinaryReader_0;

			// Token: 0x040100E4 RID: 65764
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_8_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x040100E5 RID: 65765
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_9_Internal_Double_BinaryReader_0;

			// Token: 0x040100E6 RID: 65766
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_10_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x040100E7 RID: 65767
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_11_Internal_Double_BinaryReader_0;

			// Token: 0x040100E8 RID: 65768
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_12_Internal_String_BinaryReader_0;

			// Token: 0x040100E9 RID: 65769
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_13_Internal_GordoV01_BinaryReader_0;

			// Token: 0x040100EA RID: 65770
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_14_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x040100EB RID: 65771
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_15_Internal_ResourceWaterV01_BinaryReader_0;

			// Token: 0x040100EC RID: 65772
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_16_Internal_PlacedGadgetV07_BinaryReader_0;

			// Token: 0x040100ED RID: 65773
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_17_Internal_String_BinaryReader_0;

			// Token: 0x040100EE RID: 65774
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_18_Internal_TreasurePodV01_BinaryReader_0;

			// Token: 0x040100EF RID: 65775
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_19_Internal_String_BinaryReader_0;

			// Token: 0x040100F0 RID: 65776
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_20_Internal_State_BinaryReader_0;

			// Token: 0x040100F1 RID: 65777
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_21_Internal_String_BinaryReader_0;

			// Token: 0x040100F2 RID: 65778
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_22_Internal_Boolean_BinaryReader_0;

			// Token: 0x040100F3 RID: 65779
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_23_Internal_String_BinaryReader_0;

			// Token: 0x040100F4 RID: 65780
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_24_Internal_Int32_BinaryReader_0;

			// Token: 0x040100F5 RID: 65781
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_25_Internal_String_BinaryReader_0;

			// Token: 0x040100F6 RID: 65782
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_26_Internal_Boolean_BinaryReader_0;

			// Token: 0x040100F7 RID: 65783
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_27_Internal_String_BinaryReader_0;

			// Token: 0x040100F8 RID: 65784
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_28_Internal_Boolean_BinaryReader_0;

			// Token: 0x040100F9 RID: 65785
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_29_Internal_String_BinaryReader_0;

			// Token: 0x040100FA RID: 65786
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_30_Internal_ResearchDroneV01_BinaryReader_0;

			// Token: 0x040100FB RID: 65787
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_31_Internal_String_String_0;

			// Token: 0x040100FC RID: 65788
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_32_Internal_String_BinaryReader_0;

			// Token: 0x040100FD RID: 65789
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_33_Internal_ResourceNodeV01_BinaryReader_0;

			// Token: 0x040100FE RID: 65790
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_34_Internal_String_BinaryReader_0;

			// Token: 0x040100FF RID: 65791
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0;

			// Token: 0x04010100 RID: 65792
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_36_Internal_String_BinaryReader_0;

			// Token: 0x04010101 RID: 65793
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_37_Internal_PrismaBarrierV01_BinaryReader_0;

			// Token: 0x04010102 RID: 65794
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_38_Internal_String_BinaryReader_0;

			// Token: 0x04010103 RID: 65795
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_39_Internal_SanctuaryRoomV02_BinaryReader_0;

			// Token: 0x04010104 RID: 65796
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_40_Internal_String_BinaryReader_0;

			// Token: 0x04010105 RID: 65797
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_41_Internal_SprinkleCanisterV01_BinaryReader_0;

			// Token: 0x04010106 RID: 65798
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_0_Internal_String_String_0;

			// Token: 0x04010107 RID: 65799
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_1_Internal_String_String_0;

			// Token: 0x04010108 RID: 65800
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x04010109 RID: 65801
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_3_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0401010A RID: 65802
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0401010B RID: 65803
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_5_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0401010C RID: 65804
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_6_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0401010D RID: 65805
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_7_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0401010E RID: 65806
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_8_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0401010F RID: 65807
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_9_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x04010110 RID: 65808
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_10_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x04010111 RID: 65809
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_11_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x04010112 RID: 65810
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_12_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010113 RID: 65811
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_13_Internal_Void_BinaryWriter_GordoV01_0;

			// Token: 0x04010114 RID: 65812
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_14_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x04010115 RID: 65813
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_15_Internal_Void_BinaryWriter_ResourceWaterV01_0;

			// Token: 0x04010116 RID: 65814
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_16_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010117 RID: 65815
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_17_Internal_Void_BinaryWriter_TreasurePodV01_0;

			// Token: 0x04010118 RID: 65816
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_18_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010119 RID: 65817
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_19_Internal_Void_BinaryWriter_State_0;

			// Token: 0x0401011A RID: 65818
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_20_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401011B RID: 65819
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_21_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0401011C RID: 65820
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_22_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401011D RID: 65821
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_23_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0401011E RID: 65822
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_24_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401011F RID: 65823
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_25_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x04010120 RID: 65824
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_26_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010121 RID: 65825
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_27_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x04010122 RID: 65826
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_28_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010123 RID: 65827
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_29_Internal_Void_BinaryWriter_ResearchDroneV01_0;

			// Token: 0x04010124 RID: 65828
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_30_Internal_String_String_0;

			// Token: 0x04010125 RID: 65829
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_31_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010126 RID: 65830
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_32_Internal_Void_BinaryWriter_ResourceNodeV01_0;

			// Token: 0x04010127 RID: 65831
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_33_Internal_Void_BinaryWriter_String_0;

			// Token: 0x04010128 RID: 65832
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0;

			// Token: 0x04010129 RID: 65833
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_35_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401012A RID: 65834
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0;

			// Token: 0x0401012B RID: 65835
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_37_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401012C RID: 65836
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_38_Internal_Void_BinaryWriter_SanctuaryRoomV02_0;

			// Token: 0x0401012D RID: 65837
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_39_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0401012E RID: 65838
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0;

			// Token: 0x0401012F RID: 65839
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_0_Internal_Void_Single_Single_0;

			// Token: 0x04010130 RID: 65840
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_1_Internal_Void_Single_Single_0;

			// Token: 0x04010131 RID: 65841
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_2_Internal_Void_Single_Single_0;

			// Token: 0x04010132 RID: 65842
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_3_Internal_Void_Double_Double_0;

			// Token: 0x04010133 RID: 65843
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_4_Internal_Void_Double_Double_0;

			// Token: 0x04010134 RID: 65844
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_5_Internal_Void_GordoV01_GordoV01_0;

			// Token: 0x04010135 RID: 65845
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0;

			// Token: 0x04010136 RID: 65846
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_7_Internal_Void_TreasurePodV01_TreasurePodV01_0;

			// Token: 0x04010137 RID: 65847
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_8_Internal_Void_State_State_0;

			// Token: 0x04010138 RID: 65848
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_9_Internal_Void_Boolean_Boolean_0;

			// Token: 0x04010139 RID: 65849
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_10_Internal_Void_Int32_Int32_0;

			// Token: 0x0401013A RID: 65850
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_11_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0401013B RID: 65851
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_12_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0401013C RID: 65852
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0;
		}
	}
}
