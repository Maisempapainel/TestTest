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
	// Token: 0x02000B07 RID: 2823
	public class WorldV09 : VersionedPersistedDataSet<WorldV08>
	{
		// Token: 0x0600E91E RID: 59678 RVA: 0x003CDF4C File Offset: 0x003CC14C
		// Note: this type is marked as 'beforefieldinit'.
		static WorldV09()
		{
			Il2CppClassPointerStore<WorldV09>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WorldV09");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV09>.NativeClassPtr);
			WorldV09.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "WorldTime");
			WorldV09.NativeFieldInfoPtr_WorldTimeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "WorldTimeStart");
			WorldV09.NativeFieldInfoPtr_WorldTimeFastForwarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "WorldTimeFastForwarded");
			WorldV09.NativeFieldInfoPtr_EconSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "EconSeed");
			WorldV09.NativeFieldInfoPtr_DailyOfferCreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "DailyOfferCreateTime");
			WorldV09.NativeFieldInfoPtr_LastOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "LastOfferRancherIds");
			WorldV09.NativeFieldInfoPtr_PendingOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "PendingOfferRancherIds");
			WorldV09.NativeFieldInfoPtr_WeatherUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "WeatherUntil");
			WorldV09.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "Weather");
			WorldV09.NativeFieldInfoPtr_EconSaturations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "EconSaturations");
			WorldV09.NativeFieldInfoPtr_PrevDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "PrevDayPlortValues");
			WorldV09.NativeFieldInfoPtr_CurrDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "CurrDayPlortValues");
			WorldV09.NativeFieldInfoPtr_AnimalSpawnerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "AnimalSpawnerTimes");
			WorldV09.NativeFieldInfoPtr_SpawnerTriggerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "SpawnerTriggerTimes");
			WorldV09.NativeFieldInfoPtr_Gordos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "Gordos");
			WorldV09.NativeFieldInfoPtr_ResourceSpawnerWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "ResourceSpawnerWater");
			WorldV09.NativeFieldInfoPtr_PlacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "PlacedGadgets");
			WorldV09.NativeFieldInfoPtr_TreasurePods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "TreasurePods");
			WorldV09.NativeFieldInfoPtr_Switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "Switches");
			WorldV09.NativeFieldInfoPtr_PuzzleSlotsFilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "PuzzleSlotsFilled");
			WorldV09.NativeFieldInfoPtr_PlortDepositorAmounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "PlortDepositorAmounts");
			WorldV09.NativeFieldInfoPtr_OccupiedPhaseSites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "OccupiedPhaseSites");
			WorldV09.NativeFieldInfoPtr_InitialDynamicObjectSpawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "InitialDynamicObjectSpawned");
			WorldV09.NativeFieldInfoPtr_ActiveGingerPatches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "ActiveGingerPatches");
			WorldV09.NativeFieldInfoPtr_ResearchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "ResearchDrones");
			WorldV09.NativeFieldInfoPtr_ResourceNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "ResourceNodes");
			WorldV09.NativeFieldInfoPtr_StabilizingFieldSpawners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "StabilizingFieldSpawners");
			WorldV09.NativeFieldInfoPtr_PrismaDisruptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "PrismaDisruptions");
			WorldV09.NativeFieldInfoPtr_PrismaBarriers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "PrismaBarriers");
			WorldV09.NativeFieldInfoPtr_SanctuaryRooms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "SanctuaryRooms");
			WorldV09.NativeFieldInfoPtr_SprinkleCanisters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "SprinkleCanisters");
			WorldV09.NativeFieldInfoPtr_DecoSpawner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "DecoSpawner");
			WorldV09.NativeFieldInfoPtr_Caretaker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "Caretaker");
			WorldV09.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, 100691886);
			WorldV09.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, 100691887);
			WorldV09.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, 100691888);
			WorldV09.NativeMethodInfoPtr__ctor_Public_Void_WorldV08_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, 100691889);
			WorldV09.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, 100691890);
			WorldV09.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, 100691891);
			WorldV09.NativeMethodInfoPtr_Load_Public_Static_WorldV09_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, 100691892);
			WorldV09.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV09_WorldV09_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, 100691893);
			WorldV09.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV08_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, 100691894);
		}

		// Token: 0x17004AFE RID: 19198
		// (get) Token: 0x0600E91F RID: 59679 RVA: 0x003CE2C4 File Offset: 0x003CC4C4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 301818, XrefRangeEnd = 301820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV09.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004AFF RID: 19199
		// (get) Token: 0x0600E920 RID: 59680 RVA: 0x003CE308 File Offset: 0x003CC508
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV09.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E921 RID: 59681 RVA: 0x003CE350 File Offset: 0x003CC550
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 301845, RefRangeEnd = 301847, XrefRangeStart = 301820, XrefRangeEnd = 301845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV09() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV09>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E922 RID: 59682 RVA: 0x003CE38C File Offset: 0x003CC58C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 301872, RefRangeEnd = 301873, XrefRangeStart = 301847, XrefRangeEnd = 301872, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV09(WorldV08 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV09>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.NativeMethodInfoPtr__ctor_Public_Void_WorldV08_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E923 RID: 59683 RVA: 0x003CE3D8 File Offset: 0x003CC5D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 301873, XrefRangeEnd = 302530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV09.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E924 RID: 59684 RVA: 0x003CE428 File Offset: 0x003CC628
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 302530, XrefRangeEnd = 303148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV09.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E925 RID: 59685 RVA: 0x003CE478 File Offset: 0x003CC678
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 303177, RefRangeEnd = 303179, XrefRangeStart = 303148, XrefRangeEnd = 303177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WorldV09 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.NativeMethodInfoPtr_Load_Public_Static_WorldV09_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldV09>(intPtr3) : null;
		}

		// Token: 0x0600E926 RID: 59686 RVA: 0x003CE4BC File Offset: 0x003CC6BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 303544, RefRangeEnd = 303546, XrefRangeStart = 303179, XrefRangeEnd = 303544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WorldV09 expected, WorldV09 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV09_WorldV09_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E927 RID: 59687 RVA: 0x003CE504 File Offset: 0x003CC704
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 303546, XrefRangeEnd = 303577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(WorldV08 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV09.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV08_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E928 RID: 59688 RVA: 0x0007DAB2 File Offset: 0x0007BCB2
		public WorldV09(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004ADD RID: 19165
		// (get) Token: 0x0600E929 RID: 59689 RVA: 0x003CE554 File Offset: 0x003CC754
		// (set) Token: 0x0600E92A RID: 59690 RVA: 0x0007DABB File Offset: 0x0007BCBB
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17004ADE RID: 19166
		// (get) Token: 0x0600E92B RID: 59691 RVA: 0x003CE57C File Offset: 0x003CC77C
		// (set) Token: 0x0600E92C RID: 59692 RVA: 0x0007DAD6 File Offset: 0x0007BCD6
		public unsafe double WorldTimeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_WorldTimeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_WorldTimeStart)) = value;
			}
		}

		// Token: 0x17004ADF RID: 19167
		// (get) Token: 0x0600E92D RID: 59693 RVA: 0x003CE5A4 File Offset: 0x003CC7A4
		// (set) Token: 0x0600E92E RID: 59694 RVA: 0x0007DAF1 File Offset: 0x0007BCF1
		public unsafe double WorldTimeFastForwarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_WorldTimeFastForwarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_WorldTimeFastForwarded)) = value;
			}
		}

		// Token: 0x17004AE0 RID: 19168
		// (get) Token: 0x0600E92F RID: 59695 RVA: 0x003CE5CC File Offset: 0x003CC7CC
		// (set) Token: 0x0600E930 RID: 59696 RVA: 0x0007DB0C File Offset: 0x0007BD0C
		public unsafe float EconSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_EconSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_EconSeed)) = value;
			}
		}

		// Token: 0x17004AE1 RID: 19169
		// (get) Token: 0x0600E931 RID: 59697 RVA: 0x003CE5F4 File Offset: 0x003CC7F4
		// (set) Token: 0x0600E932 RID: 59698 RVA: 0x0007DB27 File Offset: 0x0007BD27
		public unsafe double DailyOfferCreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_DailyOfferCreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_DailyOfferCreateTime)) = value;
			}
		}

		// Token: 0x17004AE2 RID: 19170
		// (get) Token: 0x0600E933 RID: 59699 RVA: 0x003CE61C File Offset: 0x003CC81C
		// (set) Token: 0x0600E934 RID: 59700 RVA: 0x0007DB42 File Offset: 0x0007BD42
		public unsafe List<string> LastOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_LastOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_LastOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AE3 RID: 19171
		// (get) Token: 0x0600E935 RID: 59701 RVA: 0x003CE64C File Offset: 0x003CC84C
		// (set) Token: 0x0600E936 RID: 59702 RVA: 0x0007DB61 File Offset: 0x0007BD61
		public unsafe List<string> PendingOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PendingOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PendingOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AE4 RID: 19172
		// (get) Token: 0x0600E937 RID: 59703 RVA: 0x003CE67C File Offset: 0x003CC87C
		// (set) Token: 0x0600E938 RID: 59704 RVA: 0x0007DB80 File Offset: 0x0007BD80
		public unsafe double WeatherUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_WeatherUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_WeatherUntil)) = value;
			}
		}

		// Token: 0x17004AE5 RID: 19173
		// (get) Token: 0x0600E939 RID: 59705 RVA: 0x003CE6A4 File Offset: 0x003CC8A4
		// (set) Token: 0x0600E93A RID: 59706 RVA: 0x0007DB9B File Offset: 0x0007BD9B
		public unsafe AmbianceDirector.Weather Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_Weather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_Weather)) = value;
			}
		}

		// Token: 0x17004AE6 RID: 19174
		// (get) Token: 0x0600E93B RID: 59707 RVA: 0x003CE6CC File Offset: 0x003CC8CC
		// (set) Token: 0x0600E93C RID: 59708 RVA: 0x0007DBB6 File Offset: 0x0007BDB6
		public unsafe Dictionary<int, float> EconSaturations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_EconSaturations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_EconSaturations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AE7 RID: 19175
		// (get) Token: 0x0600E93D RID: 59709 RVA: 0x003CE6FC File Offset: 0x003CC8FC
		// (set) Token: 0x0600E93E RID: 59710 RVA: 0x0007DBD5 File Offset: 0x0007BDD5
		public unsafe Dictionary<int, float> PrevDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PrevDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PrevDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AE8 RID: 19176
		// (get) Token: 0x0600E93F RID: 59711 RVA: 0x003CE72C File Offset: 0x003CC92C
		// (set) Token: 0x0600E940 RID: 59712 RVA: 0x0007DBF4 File Offset: 0x0007BDF4
		public unsafe Dictionary<int, float> CurrDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_CurrDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_CurrDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AE9 RID: 19177
		// (get) Token: 0x0600E941 RID: 59713 RVA: 0x003CE75C File Offset: 0x003CC95C
		// (set) Token: 0x0600E942 RID: 59714 RVA: 0x0007DC13 File Offset: 0x0007BE13
		public unsafe Dictionary<Vector3V01, double> AnimalSpawnerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_AnimalSpawnerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_AnimalSpawnerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AEA RID: 19178
		// (get) Token: 0x0600E943 RID: 59715 RVA: 0x003CE78C File Offset: 0x003CC98C
		// (set) Token: 0x0600E944 RID: 59716 RVA: 0x0007DC32 File Offset: 0x0007BE32
		public unsafe Dictionary<Vector3V01, double> SpawnerTriggerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_SpawnerTriggerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_SpawnerTriggerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AEB RID: 19179
		// (get) Token: 0x0600E945 RID: 59717 RVA: 0x003CE7BC File Offset: 0x003CC9BC
		// (set) Token: 0x0600E946 RID: 59718 RVA: 0x0007DC51 File Offset: 0x0007BE51
		public unsafe Dictionary<string, GordoV01> Gordos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_Gordos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_Gordos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AEC RID: 19180
		// (get) Token: 0x0600E947 RID: 59719 RVA: 0x003CE7EC File Offset: 0x003CC9EC
		// (set) Token: 0x0600E948 RID: 59720 RVA: 0x0007DC70 File Offset: 0x0007BE70
		public unsafe Dictionary<Vector3V01, ResourceWaterV01> ResourceSpawnerWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_ResourceSpawnerWater);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, ResourceWaterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_ResourceSpawnerWater), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AED RID: 19181
		// (get) Token: 0x0600E949 RID: 59721 RVA: 0x003CE81C File Offset: 0x003CCA1C
		// (set) Token: 0x0600E94A RID: 59722 RVA: 0x0007DC8F File Offset: 0x0007BE8F
		public unsafe List<PlacedGadgetV07> PlacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PlacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PlacedGadgetV07>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PlacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AEE RID: 19182
		// (get) Token: 0x0600E94B RID: 59723 RVA: 0x003CE84C File Offset: 0x003CCA4C
		// (set) Token: 0x0600E94C RID: 59724 RVA: 0x0007DCAE File Offset: 0x0007BEAE
		public unsafe Dictionary<string, TreasurePodV01> TreasurePods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_TreasurePods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_TreasurePods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AEF RID: 19183
		// (get) Token: 0x0600E94D RID: 59725 RVA: 0x003CE87C File Offset: 0x003CCA7C
		// (set) Token: 0x0600E94E RID: 59726 RVA: 0x0007DCCD File Offset: 0x0007BECD
		public unsafe Dictionary<string, SwitchHandler.State> Switches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_Switches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SwitchHandler.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_Switches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AF0 RID: 19184
		// (get) Token: 0x0600E94F RID: 59727 RVA: 0x003CE8AC File Offset: 0x003CCAAC
		// (set) Token: 0x0600E950 RID: 59728 RVA: 0x0007DCEC File Offset: 0x0007BEEC
		public unsafe Dictionary<string, bool> PuzzleSlotsFilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PuzzleSlotsFilled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PuzzleSlotsFilled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AF1 RID: 19185
		// (get) Token: 0x0600E951 RID: 59729 RVA: 0x003CE8DC File Offset: 0x003CCADC
		// (set) Token: 0x0600E952 RID: 59730 RVA: 0x0007DD0B File Offset: 0x0007BF0B
		public unsafe Dictionary<string, int> PlortDepositorAmounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PlortDepositorAmounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PlortDepositorAmounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AF2 RID: 19186
		// (get) Token: 0x0600E953 RID: 59731 RVA: 0x003CE90C File Offset: 0x003CCB0C
		// (set) Token: 0x0600E954 RID: 59732 RVA: 0x0007DD2A File Offset: 0x0007BF2A
		public unsafe Dictionary<string, bool> OccupiedPhaseSites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_OccupiedPhaseSites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_OccupiedPhaseSites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AF3 RID: 19187
		// (get) Token: 0x0600E955 RID: 59733 RVA: 0x003CE93C File Offset: 0x003CCB3C
		// (set) Token: 0x0600E956 RID: 59734 RVA: 0x0007DD49 File Offset: 0x0007BF49
		public unsafe Dictionary<string, bool> InitialDynamicObjectSpawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_InitialDynamicObjectSpawned);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_InitialDynamicObjectSpawned), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AF4 RID: 19188
		// (get) Token: 0x0600E957 RID: 59735 RVA: 0x003CE96C File Offset: 0x003CCB6C
		// (set) Token: 0x0600E958 RID: 59736 RVA: 0x0007DD68 File Offset: 0x0007BF68
		public unsafe List<string> ActiveGingerPatches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_ActiveGingerPatches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_ActiveGingerPatches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AF5 RID: 19189
		// (get) Token: 0x0600E959 RID: 59737 RVA: 0x003CE99C File Offset: 0x003CCB9C
		// (set) Token: 0x0600E95A RID: 59738 RVA: 0x0007DD87 File Offset: 0x0007BF87
		public unsafe Dictionary<string, ResearchDroneV01> ResearchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_ResearchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_ResearchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AF6 RID: 19190
		// (get) Token: 0x0600E95B RID: 59739 RVA: 0x003CE9CC File Offset: 0x003CCBCC
		// (set) Token: 0x0600E95C RID: 59740 RVA: 0x0007DDA6 File Offset: 0x0007BFA6
		public unsafe Dictionary<string, ResourceNodeV01> ResourceNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_ResourceNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceNodeV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_ResourceNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AF7 RID: 19191
		// (get) Token: 0x0600E95D RID: 59741 RVA: 0x003CE9FC File Offset: 0x003CCBFC
		// (set) Token: 0x0600E95E RID: 59742 RVA: 0x0007DDC5 File Offset: 0x0007BFC5
		public unsafe Dictionary<string, StabilizingFieldSpawnerV01> StabilizingFieldSpawners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_StabilizingFieldSpawners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, StabilizingFieldSpawnerV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_StabilizingFieldSpawners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AF8 RID: 19192
		// (get) Token: 0x0600E95F RID: 59743 RVA: 0x003CEA2C File Offset: 0x003CCC2C
		// (set) Token: 0x0600E960 RID: 59744 RVA: 0x0007DDE4 File Offset: 0x0007BFE4
		public unsafe PrismaDisruptionsV01 PrismaDisruptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PrismaDisruptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PrismaDisruptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AF9 RID: 19193
		// (get) Token: 0x0600E961 RID: 59745 RVA: 0x003CEA5C File Offset: 0x003CCC5C
		// (set) Token: 0x0600E962 RID: 59746 RVA: 0x0007DE03 File Offset: 0x0007C003
		public unsafe Dictionary<string, PrismaBarrierV01> PrismaBarriers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PrismaBarriers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PrismaBarrierV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_PrismaBarriers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AFA RID: 19194
		// (get) Token: 0x0600E963 RID: 59747 RVA: 0x003CEA8C File Offset: 0x003CCC8C
		// (set) Token: 0x0600E964 RID: 59748 RVA: 0x0007DE22 File Offset: 0x0007C022
		public unsafe Dictionary<string, SanctuaryRoomV02> SanctuaryRooms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_SanctuaryRooms);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SanctuaryRoomV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_SanctuaryRooms), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AFB RID: 19195
		// (get) Token: 0x0600E965 RID: 59749 RVA: 0x003CEABC File Offset: 0x003CCCBC
		// (set) Token: 0x0600E966 RID: 59750 RVA: 0x0007DE41 File Offset: 0x0007C041
		public unsafe Dictionary<string, SprinkleCanisterV01> SprinkleCanisters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_SprinkleCanisters);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SprinkleCanisterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_SprinkleCanisters), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AFC RID: 19196
		// (get) Token: 0x0600E967 RID: 59751 RVA: 0x003CEAEC File Offset: 0x003CCCEC
		// (set) Token: 0x0600E968 RID: 59752 RVA: 0x0007DE60 File Offset: 0x0007C060
		public unsafe DecoSpawnerV01 DecoSpawner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_DecoSpawner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoSpawnerV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_DecoSpawner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004AFD RID: 19197
		// (get) Token: 0x0600E969 RID: 59753 RVA: 0x003CEB1C File Offset: 0x003CCD1C
		// (set) Token: 0x0600E96A RID: 59754 RVA: 0x0007DE7F File Offset: 0x0007C07F
		public unsafe CaretakerV02 Caretaker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_Caretaker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaretakerV02>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV09.NativeFieldInfoPtr_Caretaker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400974B RID: 38731
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x0400974C RID: 38732
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeStart;

		// Token: 0x0400974D RID: 38733
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeFastForwarded;

		// Token: 0x0400974E RID: 38734
		private static readonly IntPtr NativeFieldInfoPtr_EconSeed;

		// Token: 0x0400974F RID: 38735
		private static readonly IntPtr NativeFieldInfoPtr_DailyOfferCreateTime;

		// Token: 0x04009750 RID: 38736
		private static readonly IntPtr NativeFieldInfoPtr_LastOfferRancherIds;

		// Token: 0x04009751 RID: 38737
		private static readonly IntPtr NativeFieldInfoPtr_PendingOfferRancherIds;

		// Token: 0x04009752 RID: 38738
		private static readonly IntPtr NativeFieldInfoPtr_WeatherUntil;

		// Token: 0x04009753 RID: 38739
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x04009754 RID: 38740
		private static readonly IntPtr NativeFieldInfoPtr_EconSaturations;

		// Token: 0x04009755 RID: 38741
		private static readonly IntPtr NativeFieldInfoPtr_PrevDayPlortValues;

		// Token: 0x04009756 RID: 38742
		private static readonly IntPtr NativeFieldInfoPtr_CurrDayPlortValues;

		// Token: 0x04009757 RID: 38743
		private static readonly IntPtr NativeFieldInfoPtr_AnimalSpawnerTimes;

		// Token: 0x04009758 RID: 38744
		private static readonly IntPtr NativeFieldInfoPtr_SpawnerTriggerTimes;

		// Token: 0x04009759 RID: 38745
		private static readonly IntPtr NativeFieldInfoPtr_Gordos;

		// Token: 0x0400975A RID: 38746
		private static readonly IntPtr NativeFieldInfoPtr_ResourceSpawnerWater;

		// Token: 0x0400975B RID: 38747
		private static readonly IntPtr NativeFieldInfoPtr_PlacedGadgets;

		// Token: 0x0400975C RID: 38748
		private static readonly IntPtr NativeFieldInfoPtr_TreasurePods;

		// Token: 0x0400975D RID: 38749
		private static readonly IntPtr NativeFieldInfoPtr_Switches;

		// Token: 0x0400975E RID: 38750
		private static readonly IntPtr NativeFieldInfoPtr_PuzzleSlotsFilled;

		// Token: 0x0400975F RID: 38751
		private static readonly IntPtr NativeFieldInfoPtr_PlortDepositorAmounts;

		// Token: 0x04009760 RID: 38752
		private static readonly IntPtr NativeFieldInfoPtr_OccupiedPhaseSites;

		// Token: 0x04009761 RID: 38753
		private static readonly IntPtr NativeFieldInfoPtr_InitialDynamicObjectSpawned;

		// Token: 0x04009762 RID: 38754
		private static readonly IntPtr NativeFieldInfoPtr_ActiveGingerPatches;

		// Token: 0x04009763 RID: 38755
		private static readonly IntPtr NativeFieldInfoPtr_ResearchDrones;

		// Token: 0x04009764 RID: 38756
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodes;

		// Token: 0x04009765 RID: 38757
		private static readonly IntPtr NativeFieldInfoPtr_StabilizingFieldSpawners;

		// Token: 0x04009766 RID: 38758
		private static readonly IntPtr NativeFieldInfoPtr_PrismaDisruptions;

		// Token: 0x04009767 RID: 38759
		private static readonly IntPtr NativeFieldInfoPtr_PrismaBarriers;

		// Token: 0x04009768 RID: 38760
		private static readonly IntPtr NativeFieldInfoPtr_SanctuaryRooms;

		// Token: 0x04009769 RID: 38761
		private static readonly IntPtr NativeFieldInfoPtr_SprinkleCanisters;

		// Token: 0x0400976A RID: 38762
		private static readonly IntPtr NativeFieldInfoPtr_DecoSpawner;

		// Token: 0x0400976B RID: 38763
		private static readonly IntPtr NativeFieldInfoPtr_Caretaker;

		// Token: 0x0400976C RID: 38764
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400976D RID: 38765
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400976E RID: 38766
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400976F RID: 38767
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WorldV08_0;

		// Token: 0x04009770 RID: 38768
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009771 RID: 38769
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009772 RID: 38770
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WorldV09_BinaryReader_0;

		// Token: 0x04009773 RID: 38771
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV09_WorldV09_0;

		// Token: 0x04009774 RID: 38772
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV08_0;

		// Token: 0x0200170C RID: 5900
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.WorldV09+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018DB3 RID: 101811 RVA: 0x005D2B94 File Offset: 0x005D0D94
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldV09>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr);
				WorldV09.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9");
				WorldV09.__c.NativeFieldInfoPtr___9__39_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_0");
				WorldV09.__c.NativeFieldInfoPtr___9__39_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_1");
				WorldV09.__c.NativeFieldInfoPtr___9__39_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_2");
				WorldV09.__c.NativeFieldInfoPtr___9__39_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_3");
				WorldV09.__c.NativeFieldInfoPtr___9__39_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_4");
				WorldV09.__c.NativeFieldInfoPtr___9__39_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_5");
				WorldV09.__c.NativeFieldInfoPtr___9__39_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_6");
				WorldV09.__c.NativeFieldInfoPtr___9__39_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_7");
				WorldV09.__c.NativeFieldInfoPtr___9__39_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_8");
				WorldV09.__c.NativeFieldInfoPtr___9__39_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_9");
				WorldV09.__c.NativeFieldInfoPtr___9__39_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_10");
				WorldV09.__c.NativeFieldInfoPtr___9__39_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_11");
				WorldV09.__c.NativeFieldInfoPtr___9__39_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_12");
				WorldV09.__c.NativeFieldInfoPtr___9__39_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_13");
				WorldV09.__c.NativeFieldInfoPtr___9__39_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_14");
				WorldV09.__c.NativeFieldInfoPtr___9__39_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_15");
				WorldV09.__c.NativeFieldInfoPtr___9__39_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_16");
				WorldV09.__c.NativeFieldInfoPtr___9__39_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_17");
				WorldV09.__c.NativeFieldInfoPtr___9__39_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_18");
				WorldV09.__c.NativeFieldInfoPtr___9__39_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_19");
				WorldV09.__c.NativeFieldInfoPtr___9__39_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_20");
				WorldV09.__c.NativeFieldInfoPtr___9__39_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_21");
				WorldV09.__c.NativeFieldInfoPtr___9__39_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_22");
				WorldV09.__c.NativeFieldInfoPtr___9__39_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_23");
				WorldV09.__c.NativeFieldInfoPtr___9__39_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_24");
				WorldV09.__c.NativeFieldInfoPtr___9__39_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_25");
				WorldV09.__c.NativeFieldInfoPtr___9__39_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_26");
				WorldV09.__c.NativeFieldInfoPtr___9__39_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_27");
				WorldV09.__c.NativeFieldInfoPtr___9__39_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_28");
				WorldV09.__c.NativeFieldInfoPtr___9__39_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_29");
				WorldV09.__c.NativeFieldInfoPtr___9__39_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_30");
				WorldV09.__c.NativeFieldInfoPtr___9__39_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_31");
				WorldV09.__c.NativeFieldInfoPtr___9__39_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_32");
				WorldV09.__c.NativeFieldInfoPtr___9__39_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_33");
				WorldV09.__c.NativeFieldInfoPtr___9__39_34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_34");
				WorldV09.__c.NativeFieldInfoPtr___9__39_35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_35");
				WorldV09.__c.NativeFieldInfoPtr___9__39_36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_36");
				WorldV09.__c.NativeFieldInfoPtr___9__39_37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_37");
				WorldV09.__c.NativeFieldInfoPtr___9__39_38 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_38");
				WorldV09.__c.NativeFieldInfoPtr___9__39_39 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_39");
				WorldV09.__c.NativeFieldInfoPtr___9__39_40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_40");
				WorldV09.__c.NativeFieldInfoPtr___9__39_41 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__39_41");
				WorldV09.__c.NativeFieldInfoPtr___9__40_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_0");
				WorldV09.__c.NativeFieldInfoPtr___9__40_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_1");
				WorldV09.__c.NativeFieldInfoPtr___9__40_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_2");
				WorldV09.__c.NativeFieldInfoPtr___9__40_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_3");
				WorldV09.__c.NativeFieldInfoPtr___9__40_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_4");
				WorldV09.__c.NativeFieldInfoPtr___9__40_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_5");
				WorldV09.__c.NativeFieldInfoPtr___9__40_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_6");
				WorldV09.__c.NativeFieldInfoPtr___9__40_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_7");
				WorldV09.__c.NativeFieldInfoPtr___9__40_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_8");
				WorldV09.__c.NativeFieldInfoPtr___9__40_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_9");
				WorldV09.__c.NativeFieldInfoPtr___9__40_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_10");
				WorldV09.__c.NativeFieldInfoPtr___9__40_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_11");
				WorldV09.__c.NativeFieldInfoPtr___9__40_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_12");
				WorldV09.__c.NativeFieldInfoPtr___9__40_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_13");
				WorldV09.__c.NativeFieldInfoPtr___9__40_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_14");
				WorldV09.__c.NativeFieldInfoPtr___9__40_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_15");
				WorldV09.__c.NativeFieldInfoPtr___9__40_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_16");
				WorldV09.__c.NativeFieldInfoPtr___9__40_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_17");
				WorldV09.__c.NativeFieldInfoPtr___9__40_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_18");
				WorldV09.__c.NativeFieldInfoPtr___9__40_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_19");
				WorldV09.__c.NativeFieldInfoPtr___9__40_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_20");
				WorldV09.__c.NativeFieldInfoPtr___9__40_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_21");
				WorldV09.__c.NativeFieldInfoPtr___9__40_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_22");
				WorldV09.__c.NativeFieldInfoPtr___9__40_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_23");
				WorldV09.__c.NativeFieldInfoPtr___9__40_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_24");
				WorldV09.__c.NativeFieldInfoPtr___9__40_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_25");
				WorldV09.__c.NativeFieldInfoPtr___9__40_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_26");
				WorldV09.__c.NativeFieldInfoPtr___9__40_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_27");
				WorldV09.__c.NativeFieldInfoPtr___9__40_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_28");
				WorldV09.__c.NativeFieldInfoPtr___9__40_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_29");
				WorldV09.__c.NativeFieldInfoPtr___9__40_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_30");
				WorldV09.__c.NativeFieldInfoPtr___9__40_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_31");
				WorldV09.__c.NativeFieldInfoPtr___9__40_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_32");
				WorldV09.__c.NativeFieldInfoPtr___9__40_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_33");
				WorldV09.__c.NativeFieldInfoPtr___9__40_34 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_34");
				WorldV09.__c.NativeFieldInfoPtr___9__40_35 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_35");
				WorldV09.__c.NativeFieldInfoPtr___9__40_36 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_36");
				WorldV09.__c.NativeFieldInfoPtr___9__40_37 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_37");
				WorldV09.__c.NativeFieldInfoPtr___9__40_38 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_38");
				WorldV09.__c.NativeFieldInfoPtr___9__40_39 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_39");
				WorldV09.__c.NativeFieldInfoPtr___9__40_40 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__40_40");
				WorldV09.__c.NativeFieldInfoPtr___9__42_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_0");
				WorldV09.__c.NativeFieldInfoPtr___9__42_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_1");
				WorldV09.__c.NativeFieldInfoPtr___9__42_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_2");
				WorldV09.__c.NativeFieldInfoPtr___9__42_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_3");
				WorldV09.__c.NativeFieldInfoPtr___9__42_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_4");
				WorldV09.__c.NativeFieldInfoPtr___9__42_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_5");
				WorldV09.__c.NativeFieldInfoPtr___9__42_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_6");
				WorldV09.__c.NativeFieldInfoPtr___9__42_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_7");
				WorldV09.__c.NativeFieldInfoPtr___9__42_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_8");
				WorldV09.__c.NativeFieldInfoPtr___9__42_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_9");
				WorldV09.__c.NativeFieldInfoPtr___9__42_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_10");
				WorldV09.__c.NativeFieldInfoPtr___9__42_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_11");
				WorldV09.__c.NativeFieldInfoPtr___9__42_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_12");
				WorldV09.__c.NativeFieldInfoPtr___9__42_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, "<>9__42_13");
				WorldV09.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691896);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691897);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691898);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691899);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_3_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691900);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691901);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_5_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691902);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_6_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691903);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_7_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691904);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_8_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691905);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_9_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691906);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_10_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691907);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_11_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691908);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_12_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691909);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_13_Internal_GordoV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691910);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_14_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691911);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_15_Internal_ResourceWaterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691912);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_16_Internal_PlacedGadgetV07_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691913);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_17_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691914);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_18_Internal_TreasurePodV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691915);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_19_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691916);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_20_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691917);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_21_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691918);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_22_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691919);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_23_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691920);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_24_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691921);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_25_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691922);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_26_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691923);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_27_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691924);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_28_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691925);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_29_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691926);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_30_Internal_ResearchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691927);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_31_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691928);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_32_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691929);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_33_Internal_ResourceNodeV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691930);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_34_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691931);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691932);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_36_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691933);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_37_Internal_PrismaBarrierV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691934);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_38_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691935);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_39_Internal_SanctuaryRoomV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691936);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_40_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691937);
				WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_41_Internal_SprinkleCanisterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691938);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691939);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691940);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691941);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_3_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691942);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691943);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_5_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691944);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_6_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691945);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_7_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691946);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_8_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691947);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_9_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691948);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_10_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691949);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_11_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691950);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_12_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691951);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_13_Internal_Void_BinaryWriter_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691952);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_14_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691953);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_15_Internal_Void_BinaryWriter_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691954);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_16_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691955);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_17_Internal_Void_BinaryWriter_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691956);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_18_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691957);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_19_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691958);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_20_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691959);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_21_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691960);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_22_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691961);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_23_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691962);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_24_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691963);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_25_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691964);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_26_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691965);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_27_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691966);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_28_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691967);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_29_Internal_Void_BinaryWriter_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691968);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_30_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691969);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_31_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691970);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_32_Internal_Void_BinaryWriter_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691971);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_33_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691972);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691973);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_35_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691974);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691975);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_37_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691976);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_38_Internal_Void_BinaryWriter_SanctuaryRoomV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691977);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_39_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691978);
				WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691979);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_0_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691980);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_1_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691981);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_2_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691982);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691983);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_4_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691984);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_5_Internal_Void_GordoV01_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691985);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691986);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_7_Internal_Void_TreasurePodV01_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691987);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_8_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691988);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_9_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691989);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_10_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691990);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_11_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691991);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_12_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691992);
				WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr, 100691993);
			}

			// Token: 0x06018DB4 RID: 101812 RVA: 0x005D3B10 File Offset: 0x005D1D10
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV09.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DB5 RID: 101813 RVA: 0x005D3B4C File Offset: 0x005D1D4C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DB6 RID: 101814 RVA: 0x005D3B94 File Offset: 0x005D1D94
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DB7 RID: 101815 RVA: 0x005D3BDC File Offset: 0x005D1DDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__39_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DB8 RID: 101816 RVA: 0x005D3C2C File Offset: 0x005D1E2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__39_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_3_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DB9 RID: 101817 RVA: 0x005D3C7C File Offset: 0x005D1E7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__39_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DBA RID: 101818 RVA: 0x005D3CCC File Offset: 0x005D1ECC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__39_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_5_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DBB RID: 101819 RVA: 0x005D3D1C File Offset: 0x005D1F1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__39_6(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_6_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DBC RID: 101820 RVA: 0x005D3D6C File Offset: 0x005D1F6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__39_7(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_7_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DBD RID: 101821 RVA: 0x005D3DBC File Offset: 0x005D1FBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__39_8(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_8_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018DBE RID: 101822 RVA: 0x005D3E0C File Offset: 0x005D200C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__39_9(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_9_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DBF RID: 101823 RVA: 0x005D3E5C File Offset: 0x005D205C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__39_10(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_10_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018DC0 RID: 101824 RVA: 0x005D3EAC File Offset: 0x005D20AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__39_11(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_11_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DC1 RID: 101825 RVA: 0x005D3EFC File Offset: 0x005D20FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_12(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_12_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DC2 RID: 101826 RVA: 0x005D3F44 File Offset: 0x005D2144
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GordoV01 _LoadData_b__39_13(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_13_Internal_GordoV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoV01>(intPtr3) : null;
			}

			// Token: 0x06018DC3 RID: 101827 RVA: 0x005D3F94 File Offset: 0x005D2194
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__39_14(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_14_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018DC4 RID: 101828 RVA: 0x005D3FE4 File Offset: 0x005D21E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceWaterV01 _LoadData_b__39_15(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_15_Internal_ResourceWaterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceWaterV01>(intPtr3) : null;
			}

			// Token: 0x06018DC5 RID: 101829 RVA: 0x005D4034 File Offset: 0x005D2234
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV07 _LoadData_b__39_16(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_16_Internal_PlacedGadgetV07_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV07>(intPtr3) : null;
			}

			// Token: 0x06018DC6 RID: 101830 RVA: 0x005D4084 File Offset: 0x005D2284
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_17(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_17_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DC7 RID: 101831 RVA: 0x005D40CC File Offset: 0x005D22CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreasurePodV01 _LoadData_b__39_18(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_18_Internal_TreasurePodV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodV01>(intPtr3) : null;
			}

			// Token: 0x06018DC8 RID: 101832 RVA: 0x005D411C File Offset: 0x005D231C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_19(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_19_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DC9 RID: 101833 RVA: 0x005D4164 File Offset: 0x005D2364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SwitchHandler.State _LoadData_b__39_20(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_20_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DCA RID: 101834 RVA: 0x005D41B4 File Offset: 0x005D23B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_21(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_21_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DCB RID: 101835 RVA: 0x005D41FC File Offset: 0x005D23FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__39_22(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_22_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DCC RID: 101836 RVA: 0x005D424C File Offset: 0x005D244C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_23(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_23_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DCD RID: 101837 RVA: 0x005D4294 File Offset: 0x005D2494
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__39_24(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_24_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DCE RID: 101838 RVA: 0x005D42E4 File Offset: 0x005D24E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_25(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_25_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DCF RID: 101839 RVA: 0x005D432C File Offset: 0x005D252C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__39_26(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_26_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DD0 RID: 101840 RVA: 0x005D437C File Offset: 0x005D257C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_27(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_27_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DD1 RID: 101841 RVA: 0x005D43C4 File Offset: 0x005D25C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__39_28(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_28_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018DD2 RID: 101842 RVA: 0x005D4414 File Offset: 0x005D2614
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_29(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_29_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DD3 RID: 101843 RVA: 0x005D445C File Offset: 0x005D265C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResearchDroneV01 _LoadData_b__39_30(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_30_Internal_ResearchDroneV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneV01>(intPtr3) : null;
			}

			// Token: 0x06018DD4 RID: 101844 RVA: 0x005D44AC File Offset: 0x005D26AC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_31(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_31_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DD5 RID: 101845 RVA: 0x005D44F4 File Offset: 0x005D26F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_32(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_32_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DD6 RID: 101846 RVA: 0x005D453C File Offset: 0x005D273C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceNodeV01 _LoadData_b__39_33(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_33_Internal_ResourceNodeV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr3) : null;
			}

			// Token: 0x06018DD7 RID: 101847 RVA: 0x005D458C File Offset: 0x005D278C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_34(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_34_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DD8 RID: 101848 RVA: 0x005D45D4 File Offset: 0x005D27D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe StabilizingFieldSpawnerV01 _LoadData_b__39_35(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<StabilizingFieldSpawnerV01>(intPtr3) : null;
			}

			// Token: 0x06018DD9 RID: 101849 RVA: 0x005D4624 File Offset: 0x005D2824
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_36(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_36_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DDA RID: 101850 RVA: 0x005D466C File Offset: 0x005D286C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PrismaBarrierV01 _LoadData_b__39_37(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_37_Internal_PrismaBarrierV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaBarrierV01>(intPtr3) : null;
			}

			// Token: 0x06018DDB RID: 101851 RVA: 0x005D46BC File Offset: 0x005D28BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_38(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_38_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DDC RID: 101852 RVA: 0x005D4704 File Offset: 0x005D2904
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SanctuaryRoomV02 _LoadData_b__39_39(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_39_Internal_SanctuaryRoomV02_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SanctuaryRoomV02>(intPtr3) : null;
			}

			// Token: 0x06018DDD RID: 101853 RVA: 0x005D4754 File Offset: 0x005D2954
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__39_40(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_40_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DDE RID: 101854 RVA: 0x005D479C File Offset: 0x005D299C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SprinkleCanisterV01 _LoadData_b__39_41(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__LoadData_b__39_41_Internal_SprinkleCanisterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SprinkleCanisterV01>(intPtr3) : null;
			}

			// Token: 0x06018DDF RID: 101855 RVA: 0x005D47EC File Offset: 0x005D29EC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__40_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DE0 RID: 101856 RVA: 0x005D4834 File Offset: 0x005D2A34
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__40_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DE1 RID: 101857 RVA: 0x005D487C File Offset: 0x005D2A7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DE2 RID: 101858 RVA: 0x005D48CC File Offset: 0x005D2ACC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_3(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_3_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DE3 RID: 101859 RVA: 0x005D491C File Offset: 0x005D2B1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_4(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DE4 RID: 101860 RVA: 0x005D496C File Offset: 0x005D2B6C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_5(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_5_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DE5 RID: 101861 RVA: 0x005D49BC File Offset: 0x005D2BBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_6(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_6_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DE6 RID: 101862 RVA: 0x005D4A0C File Offset: 0x005D2C0C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_7(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_7_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DE7 RID: 101863 RVA: 0x005D4A5C File Offset: 0x005D2C5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_8(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_8_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DE8 RID: 101864 RVA: 0x005D4AB0 File Offset: 0x005D2CB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_9(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_9_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DE9 RID: 101865 RVA: 0x005D4B00 File Offset: 0x005D2D00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_10(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_10_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DEA RID: 101866 RVA: 0x005D4B54 File Offset: 0x005D2D54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_11(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_11_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DEB RID: 101867 RVA: 0x005D4BA4 File Offset: 0x005D2DA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_12(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_12_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DEC RID: 101868 RVA: 0x005D4BF8 File Offset: 0x005D2DF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_13(BinaryWriter w, GordoV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_13_Internal_Void_BinaryWriter_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DED RID: 101869 RVA: 0x005D4C4C File Offset: 0x005D2E4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_14(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_14_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DEE RID: 101870 RVA: 0x005D4CA0 File Offset: 0x005D2EA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_15(BinaryWriter w, ResourceWaterV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_15_Internal_Void_BinaryWriter_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DEF RID: 101871 RVA: 0x005D4CF4 File Offset: 0x005D2EF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_16(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_16_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DF0 RID: 101872 RVA: 0x005D4D48 File Offset: 0x005D2F48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_17(BinaryWriter w, TreasurePodV01 tp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_17_Internal_Void_BinaryWriter_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DF1 RID: 101873 RVA: 0x005D4D9C File Offset: 0x005D2F9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_18(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_18_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DF2 RID: 101874 RVA: 0x005D4DF0 File Offset: 0x005D2FF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_19(BinaryWriter w, SwitchHandler.State val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_19_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DF3 RID: 101875 RVA: 0x005D4E40 File Offset: 0x005D3040
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_20(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_20_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DF4 RID: 101876 RVA: 0x005D4E94 File Offset: 0x005D3094
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_21(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_21_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DF5 RID: 101877 RVA: 0x005D4EE4 File Offset: 0x005D30E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_22(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_22_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DF6 RID: 101878 RVA: 0x005D4F38 File Offset: 0x005D3138
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_23(BinaryWriter w, int val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_23_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DF7 RID: 101879 RVA: 0x005D4F88 File Offset: 0x005D3188
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_24(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_24_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DF8 RID: 101880 RVA: 0x005D4FDC File Offset: 0x005D31DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_25(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_25_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DF9 RID: 101881 RVA: 0x005D502C File Offset: 0x005D322C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_26(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_26_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DFA RID: 101882 RVA: 0x005D5080 File Offset: 0x005D3280
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_27(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_27_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DFB RID: 101883 RVA: 0x005D50D0 File Offset: 0x005D32D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_28(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_28_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DFC RID: 101884 RVA: 0x005D5124 File Offset: 0x005D3324
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_29(BinaryWriter w, ResearchDroneV01 drone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drone);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_29_Internal_Void_BinaryWriter_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DFD RID: 101885 RVA: 0x005D5178 File Offset: 0x005D3378
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__40_30(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_30_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018DFE RID: 101886 RVA: 0x005D51C0 File Offset: 0x005D33C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_31(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_31_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018DFF RID: 101887 RVA: 0x005D5214 File Offset: 0x005D3414
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_32(BinaryWriter w, ResourceNodeV01 node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_32_Internal_Void_BinaryWriter_ResourceNodeV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E00 RID: 101888 RVA: 0x005D5268 File Offset: 0x005D3468
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_33(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_33_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E01 RID: 101889 RVA: 0x005D52BC File Offset: 0x005D34BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_34(BinaryWriter w, StabilizingFieldSpawnerV01 spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E02 RID: 101890 RVA: 0x005D5310 File Offset: 0x005D3510
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_35(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_35_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E03 RID: 101891 RVA: 0x005D5364 File Offset: 0x005D3564
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_36(BinaryWriter w, PrismaBarrierV01 spawner)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E04 RID: 101892 RVA: 0x005D53B8 File Offset: 0x005D35B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_37(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_37_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E05 RID: 101893 RVA: 0x005D540C File Offset: 0x005D360C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_38(BinaryWriter w, SanctuaryRoomV02 room)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(room);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_38_Internal_Void_BinaryWriter_SanctuaryRoomV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E06 RID: 101894 RVA: 0x005D5460 File Offset: 0x005D3660
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_39(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_39_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E07 RID: 101895 RVA: 0x005D54B4 File Offset: 0x005D36B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__40_40(BinaryWriter w, SprinkleCanisterV01 room)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(room);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__WriteData_b__40_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E08 RID: 101896 RVA: 0x005D5508 File Offset: 0x005D3708
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_0(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_0_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E09 RID: 101897 RVA: 0x005D5554 File Offset: 0x005D3754
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_1(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_1_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E0A RID: 101898 RVA: 0x005D55A0 File Offset: 0x005D37A0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_2(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_2_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E0B RID: 101899 RVA: 0x005D55EC File Offset: 0x005D37EC
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E0C RID: 101900 RVA: 0x005D5638 File Offset: 0x005D3838
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_4(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_4_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E0D RID: 101901 RVA: 0x005D5684 File Offset: 0x005D3884
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_5(GordoV01 e, GordoV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_5_Internal_Void_GordoV01_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E0E RID: 101902 RVA: 0x005D56D8 File Offset: 0x005D38D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_6(ResourceWaterV01 e, ResourceWaterV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E0F RID: 101903 RVA: 0x005D572C File Offset: 0x005D392C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_7(TreasurePodV01 e, TreasurePodV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_7_Internal_Void_TreasurePodV01_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E10 RID: 101904 RVA: 0x005D5780 File Offset: 0x005D3980
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_8(SwitchHandler.State e, SwitchHandler.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_8_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E11 RID: 101905 RVA: 0x005D57CC File Offset: 0x005D39CC
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_9(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_9_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E12 RID: 101906 RVA: 0x005D5818 File Offset: 0x005D3A18
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_10(int e, int a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_10_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E13 RID: 101907 RVA: 0x005D5864 File Offset: 0x005D3A64
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_11(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_11_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E14 RID: 101908 RVA: 0x005D58B0 File Offset: 0x005D3AB0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_12(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_12_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E15 RID: 101909 RVA: 0x005D58FC File Offset: 0x005D3AFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__42_13(ResearchDroneV01 droneExpected, ResearchDroneV01 droneActual)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneExpected);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneActual);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV09.__c.NativeMethodInfoPtr__AssertAreEqual_b__42_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018E16 RID: 101910 RVA: 0x000D0216 File Offset: 0x000CE416
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007F5A RID: 32602
			// (get) Token: 0x06018E17 RID: 101911 RVA: 0x005D5950 File Offset: 0x005D3B50
			// (set) Token: 0x06018E18 RID: 101912 RVA: 0x000D021F File Offset: 0x000CE41F
			public unsafe static WorldV09.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV09.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F5B RID: 32603
			// (get) Token: 0x06018E19 RID: 101913 RVA: 0x005D5978 File Offset: 0x005D3B78
			// (set) Token: 0x06018E1A RID: 101914 RVA: 0x000D0231 File Offset: 0x000CE431
			public unsafe static Func<string, string> __9__39_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F5C RID: 32604
			// (get) Token: 0x06018E1B RID: 101915 RVA: 0x005D59A0 File Offset: 0x005D3BA0
			// (set) Token: 0x06018E1C RID: 101916 RVA: 0x000D0243 File Offset: 0x000CE443
			public unsafe static Func<string, string> __9__39_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F5D RID: 32605
			// (get) Token: 0x06018E1D RID: 101917 RVA: 0x005D59C8 File Offset: 0x005D3BC8
			// (set) Token: 0x06018E1E RID: 101918 RVA: 0x000D0255 File Offset: 0x000CE455
			public unsafe static Func<BinaryReader, int> __9__39_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F5E RID: 32606
			// (get) Token: 0x06018E1F RID: 101919 RVA: 0x005D59F0 File Offset: 0x005D3BF0
			// (set) Token: 0x06018E20 RID: 101920 RVA: 0x000D0267 File Offset: 0x000CE467
			public unsafe static Func<BinaryReader, float> __9__39_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F5F RID: 32607
			// (get) Token: 0x06018E21 RID: 101921 RVA: 0x005D5A18 File Offset: 0x005D3C18
			// (set) Token: 0x06018E22 RID: 101922 RVA: 0x000D0279 File Offset: 0x000CE479
			public unsafe static Func<BinaryReader, int> __9__39_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F60 RID: 32608
			// (get) Token: 0x06018E23 RID: 101923 RVA: 0x005D5A40 File Offset: 0x005D3C40
			// (set) Token: 0x06018E24 RID: 101924 RVA: 0x000D028B File Offset: 0x000CE48B
			public unsafe static Func<BinaryReader, float> __9__39_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F61 RID: 32609
			// (get) Token: 0x06018E25 RID: 101925 RVA: 0x005D5A68 File Offset: 0x005D3C68
			// (set) Token: 0x06018E26 RID: 101926 RVA: 0x000D029D File Offset: 0x000CE49D
			public unsafe static Func<BinaryReader, int> __9__39_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F62 RID: 32610
			// (get) Token: 0x06018E27 RID: 101927 RVA: 0x005D5A90 File Offset: 0x005D3C90
			// (set) Token: 0x06018E28 RID: 101928 RVA: 0x000D02AF File Offset: 0x000CE4AF
			public unsafe static Func<BinaryReader, float> __9__39_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F63 RID: 32611
			// (get) Token: 0x06018E29 RID: 101929 RVA: 0x005D5AB8 File Offset: 0x005D3CB8
			// (set) Token: 0x06018E2A RID: 101930 RVA: 0x000D02C1 File Offset: 0x000CE4C1
			public unsafe static Func<BinaryReader, Vector3V01> __9__39_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F64 RID: 32612
			// (get) Token: 0x06018E2B RID: 101931 RVA: 0x005D5AE0 File Offset: 0x005D3CE0
			// (set) Token: 0x06018E2C RID: 101932 RVA: 0x000D02D3 File Offset: 0x000CE4D3
			public unsafe static Func<BinaryReader, double> __9__39_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F65 RID: 32613
			// (get) Token: 0x06018E2D RID: 101933 RVA: 0x005D5B08 File Offset: 0x005D3D08
			// (set) Token: 0x06018E2E RID: 101934 RVA: 0x000D02E5 File Offset: 0x000CE4E5
			public unsafe static Func<BinaryReader, Vector3V01> __9__39_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F66 RID: 32614
			// (get) Token: 0x06018E2F RID: 101935 RVA: 0x005D5B30 File Offset: 0x005D3D30
			// (set) Token: 0x06018E30 RID: 101936 RVA: 0x000D02F7 File Offset: 0x000CE4F7
			public unsafe static Func<BinaryReader, double> __9__39_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F67 RID: 32615
			// (get) Token: 0x06018E31 RID: 101937 RVA: 0x005D5B58 File Offset: 0x005D3D58
			// (set) Token: 0x06018E32 RID: 101938 RVA: 0x000D0309 File Offset: 0x000CE509
			public unsafe static Func<BinaryReader, string> __9__39_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F68 RID: 32616
			// (get) Token: 0x06018E33 RID: 101939 RVA: 0x005D5B80 File Offset: 0x005D3D80
			// (set) Token: 0x06018E34 RID: 101940 RVA: 0x000D031B File Offset: 0x000CE51B
			public unsafe static Func<BinaryReader, GordoV01> __9__39_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F69 RID: 32617
			// (get) Token: 0x06018E35 RID: 101941 RVA: 0x005D5BA8 File Offset: 0x005D3DA8
			// (set) Token: 0x06018E36 RID: 101942 RVA: 0x000D032D File Offset: 0x000CE52D
			public unsafe static Func<BinaryReader, Vector3V01> __9__39_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F6A RID: 32618
			// (get) Token: 0x06018E37 RID: 101943 RVA: 0x005D5BD0 File Offset: 0x005D3DD0
			// (set) Token: 0x06018E38 RID: 101944 RVA: 0x000D033F File Offset: 0x000CE53F
			public unsafe static Func<BinaryReader, ResourceWaterV01> __9__39_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F6B RID: 32619
			// (get) Token: 0x06018E39 RID: 101945 RVA: 0x005D5BF8 File Offset: 0x005D3DF8
			// (set) Token: 0x06018E3A RID: 101946 RVA: 0x000D0351 File Offset: 0x000CE551
			public unsafe static Func<BinaryReader, PlacedGadgetV07> __9__39_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PlacedGadgetV07>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F6C RID: 32620
			// (get) Token: 0x06018E3B RID: 101947 RVA: 0x005D5C20 File Offset: 0x005D3E20
			// (set) Token: 0x06018E3C RID: 101948 RVA: 0x000D0363 File Offset: 0x000CE563
			public unsafe static Func<BinaryReader, string> __9__39_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F6D RID: 32621
			// (get) Token: 0x06018E3D RID: 101949 RVA: 0x005D5C48 File Offset: 0x005D3E48
			// (set) Token: 0x06018E3E RID: 101950 RVA: 0x000D0375 File Offset: 0x000CE575
			public unsafe static Func<BinaryReader, TreasurePodV01> __9__39_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F6E RID: 32622
			// (get) Token: 0x06018E3F RID: 101951 RVA: 0x005D5C70 File Offset: 0x005D3E70
			// (set) Token: 0x06018E40 RID: 101952 RVA: 0x000D0387 File Offset: 0x000CE587
			public unsafe static Func<BinaryReader, string> __9__39_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F6F RID: 32623
			// (get) Token: 0x06018E41 RID: 101953 RVA: 0x005D5C98 File Offset: 0x005D3E98
			// (set) Token: 0x06018E42 RID: 101954 RVA: 0x000D0399 File Offset: 0x000CE599
			public unsafe static Func<BinaryReader, SwitchHandler.State> __9__39_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F70 RID: 32624
			// (get) Token: 0x06018E43 RID: 101955 RVA: 0x005D5CC0 File Offset: 0x005D3EC0
			// (set) Token: 0x06018E44 RID: 101956 RVA: 0x000D03AB File Offset: 0x000CE5AB
			public unsafe static Func<BinaryReader, string> __9__39_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F71 RID: 32625
			// (get) Token: 0x06018E45 RID: 101957 RVA: 0x005D5CE8 File Offset: 0x005D3EE8
			// (set) Token: 0x06018E46 RID: 101958 RVA: 0x000D03BD File Offset: 0x000CE5BD
			public unsafe static Func<BinaryReader, bool> __9__39_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F72 RID: 32626
			// (get) Token: 0x06018E47 RID: 101959 RVA: 0x005D5D10 File Offset: 0x005D3F10
			// (set) Token: 0x06018E48 RID: 101960 RVA: 0x000D03CF File Offset: 0x000CE5CF
			public unsafe static Func<BinaryReader, string> __9__39_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F73 RID: 32627
			// (get) Token: 0x06018E49 RID: 101961 RVA: 0x005D5D38 File Offset: 0x005D3F38
			// (set) Token: 0x06018E4A RID: 101962 RVA: 0x000D03E1 File Offset: 0x000CE5E1
			public unsafe static Func<BinaryReader, int> __9__39_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F74 RID: 32628
			// (get) Token: 0x06018E4B RID: 101963 RVA: 0x005D5D60 File Offset: 0x005D3F60
			// (set) Token: 0x06018E4C RID: 101964 RVA: 0x000D03F3 File Offset: 0x000CE5F3
			public unsafe static Func<BinaryReader, string> __9__39_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F75 RID: 32629
			// (get) Token: 0x06018E4D RID: 101965 RVA: 0x005D5D88 File Offset: 0x005D3F88
			// (set) Token: 0x06018E4E RID: 101966 RVA: 0x000D0405 File Offset: 0x000CE605
			public unsafe static Func<BinaryReader, bool> __9__39_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F76 RID: 32630
			// (get) Token: 0x06018E4F RID: 101967 RVA: 0x005D5DB0 File Offset: 0x005D3FB0
			// (set) Token: 0x06018E50 RID: 101968 RVA: 0x000D0417 File Offset: 0x000CE617
			public unsafe static Func<BinaryReader, string> __9__39_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F77 RID: 32631
			// (get) Token: 0x06018E51 RID: 101969 RVA: 0x005D5DD8 File Offset: 0x005D3FD8
			// (set) Token: 0x06018E52 RID: 101970 RVA: 0x000D0429 File Offset: 0x000CE629
			public unsafe static Func<BinaryReader, bool> __9__39_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F78 RID: 32632
			// (get) Token: 0x06018E53 RID: 101971 RVA: 0x005D5E00 File Offset: 0x005D4000
			// (set) Token: 0x06018E54 RID: 101972 RVA: 0x000D043B File Offset: 0x000CE63B
			public unsafe static Func<BinaryReader, string> __9__39_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F79 RID: 32633
			// (get) Token: 0x06018E55 RID: 101973 RVA: 0x005D5E28 File Offset: 0x005D4028
			// (set) Token: 0x06018E56 RID: 101974 RVA: 0x000D044D File Offset: 0x000CE64D
			public unsafe static Func<BinaryReader, ResearchDroneV01> __9__39_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F7A RID: 32634
			// (get) Token: 0x06018E57 RID: 101975 RVA: 0x005D5E50 File Offset: 0x005D4050
			// (set) Token: 0x06018E58 RID: 101976 RVA: 0x000D045F File Offset: 0x000CE65F
			public unsafe static Func<string, string> __9__39_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F7B RID: 32635
			// (get) Token: 0x06018E59 RID: 101977 RVA: 0x005D5E78 File Offset: 0x005D4078
			// (set) Token: 0x06018E5A RID: 101978 RVA: 0x000D0471 File Offset: 0x000CE671
			public unsafe static Func<BinaryReader, string> __9__39_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F7C RID: 32636
			// (get) Token: 0x06018E5B RID: 101979 RVA: 0x005D5EA0 File Offset: 0x005D40A0
			// (set) Token: 0x06018E5C RID: 101980 RVA: 0x000D0483 File Offset: 0x000CE683
			public unsafe static Func<BinaryReader, ResourceNodeV01> __9__39_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F7D RID: 32637
			// (get) Token: 0x06018E5D RID: 101981 RVA: 0x005D5EC8 File Offset: 0x005D40C8
			// (set) Token: 0x06018E5E RID: 101982 RVA: 0x000D0495 File Offset: 0x000CE695
			public unsafe static Func<BinaryReader, string> __9__39_34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F7E RID: 32638
			// (get) Token: 0x06018E5F RID: 101983 RVA: 0x005D5EF0 File Offset: 0x005D40F0
			// (set) Token: 0x06018E60 RID: 101984 RVA: 0x000D04A7 File Offset: 0x000CE6A7
			public unsafe static Func<BinaryReader, StabilizingFieldSpawnerV01> __9__39_35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, StabilizingFieldSpawnerV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F7F RID: 32639
			// (get) Token: 0x06018E61 RID: 101985 RVA: 0x005D5F18 File Offset: 0x005D4118
			// (set) Token: 0x06018E62 RID: 101986 RVA: 0x000D04B9 File Offset: 0x000CE6B9
			public unsafe static Func<BinaryReader, string> __9__39_36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F80 RID: 32640
			// (get) Token: 0x06018E63 RID: 101987 RVA: 0x005D5F40 File Offset: 0x005D4140
			// (set) Token: 0x06018E64 RID: 101988 RVA: 0x000D04CB File Offset: 0x000CE6CB
			public unsafe static Func<BinaryReader, PrismaBarrierV01> __9__39_37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PrismaBarrierV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F81 RID: 32641
			// (get) Token: 0x06018E65 RID: 101989 RVA: 0x005D5F68 File Offset: 0x005D4168
			// (set) Token: 0x06018E66 RID: 101990 RVA: 0x000D04DD File Offset: 0x000CE6DD
			public unsafe static Func<BinaryReader, string> __9__39_38
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_38, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_38, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F82 RID: 32642
			// (get) Token: 0x06018E67 RID: 101991 RVA: 0x005D5F90 File Offset: 0x005D4190
			// (set) Token: 0x06018E68 RID: 101992 RVA: 0x000D04EF File Offset: 0x000CE6EF
			public unsafe static Func<BinaryReader, SanctuaryRoomV02> __9__39_39
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_39, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SanctuaryRoomV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_39, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F83 RID: 32643
			// (get) Token: 0x06018E69 RID: 101993 RVA: 0x005D5FB8 File Offset: 0x005D41B8
			// (set) Token: 0x06018E6A RID: 101994 RVA: 0x000D0501 File Offset: 0x000CE701
			public unsafe static Func<BinaryReader, string> __9__39_40
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_40, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_40, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F84 RID: 32644
			// (get) Token: 0x06018E6B RID: 101995 RVA: 0x005D5FE0 File Offset: 0x005D41E0
			// (set) Token: 0x06018E6C RID: 101996 RVA: 0x000D0513 File Offset: 0x000CE713
			public unsafe static Func<BinaryReader, SprinkleCanisterV01> __9__39_41
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__39_41, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SprinkleCanisterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__39_41, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F85 RID: 32645
			// (get) Token: 0x06018E6D RID: 101997 RVA: 0x005D6008 File Offset: 0x005D4208
			// (set) Token: 0x06018E6E RID: 101998 RVA: 0x000D0525 File Offset: 0x000CE725
			public unsafe static Func<string, string> __9__40_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F86 RID: 32646
			// (get) Token: 0x06018E6F RID: 101999 RVA: 0x005D6030 File Offset: 0x005D4230
			// (set) Token: 0x06018E70 RID: 102000 RVA: 0x000D0537 File Offset: 0x000CE737
			public unsafe static Func<string, string> __9__40_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F87 RID: 32647
			// (get) Token: 0x06018E71 RID: 102001 RVA: 0x005D6058 File Offset: 0x005D4258
			// (set) Token: 0x06018E72 RID: 102002 RVA: 0x000D0549 File Offset: 0x000CE749
			public unsafe static Action<BinaryWriter, int> __9__40_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F88 RID: 32648
			// (get) Token: 0x06018E73 RID: 102003 RVA: 0x005D6080 File Offset: 0x005D4280
			// (set) Token: 0x06018E74 RID: 102004 RVA: 0x000D055B File Offset: 0x000CE75B
			public unsafe static Action<BinaryWriter, float> __9__40_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F89 RID: 32649
			// (get) Token: 0x06018E75 RID: 102005 RVA: 0x005D60A8 File Offset: 0x005D42A8
			// (set) Token: 0x06018E76 RID: 102006 RVA: 0x000D056D File Offset: 0x000CE76D
			public unsafe static Action<BinaryWriter, int> __9__40_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F8A RID: 32650
			// (get) Token: 0x06018E77 RID: 102007 RVA: 0x005D60D0 File Offset: 0x005D42D0
			// (set) Token: 0x06018E78 RID: 102008 RVA: 0x000D057F File Offset: 0x000CE77F
			public unsafe static Action<BinaryWriter, float> __9__40_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F8B RID: 32651
			// (get) Token: 0x06018E79 RID: 102009 RVA: 0x005D60F8 File Offset: 0x005D42F8
			// (set) Token: 0x06018E7A RID: 102010 RVA: 0x000D0591 File Offset: 0x000CE791
			public unsafe static Action<BinaryWriter, int> __9__40_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F8C RID: 32652
			// (get) Token: 0x06018E7B RID: 102011 RVA: 0x005D6120 File Offset: 0x005D4320
			// (set) Token: 0x06018E7C RID: 102012 RVA: 0x000D05A3 File Offset: 0x000CE7A3
			public unsafe static Action<BinaryWriter, float> __9__40_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F8D RID: 32653
			// (get) Token: 0x06018E7D RID: 102013 RVA: 0x005D6148 File Offset: 0x005D4348
			// (set) Token: 0x06018E7E RID: 102014 RVA: 0x000D05B5 File Offset: 0x000CE7B5
			public unsafe static Action<BinaryWriter, Vector3V01> __9__40_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F8E RID: 32654
			// (get) Token: 0x06018E7F RID: 102015 RVA: 0x005D6170 File Offset: 0x005D4370
			// (set) Token: 0x06018E80 RID: 102016 RVA: 0x000D05C7 File Offset: 0x000CE7C7
			public unsafe static Action<BinaryWriter, double> __9__40_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F8F RID: 32655
			// (get) Token: 0x06018E81 RID: 102017 RVA: 0x005D6198 File Offset: 0x005D4398
			// (set) Token: 0x06018E82 RID: 102018 RVA: 0x000D05D9 File Offset: 0x000CE7D9
			public unsafe static Action<BinaryWriter, Vector3V01> __9__40_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F90 RID: 32656
			// (get) Token: 0x06018E83 RID: 102019 RVA: 0x005D61C0 File Offset: 0x005D43C0
			// (set) Token: 0x06018E84 RID: 102020 RVA: 0x000D05EB File Offset: 0x000CE7EB
			public unsafe static Action<BinaryWriter, double> __9__40_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F91 RID: 32657
			// (get) Token: 0x06018E85 RID: 102021 RVA: 0x005D61E8 File Offset: 0x005D43E8
			// (set) Token: 0x06018E86 RID: 102022 RVA: 0x000D05FD File Offset: 0x000CE7FD
			public unsafe static Action<BinaryWriter, string> __9__40_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F92 RID: 32658
			// (get) Token: 0x06018E87 RID: 102023 RVA: 0x005D6210 File Offset: 0x005D4410
			// (set) Token: 0x06018E88 RID: 102024 RVA: 0x000D060F File Offset: 0x000CE80F
			public unsafe static Action<BinaryWriter, GordoV01> __9__40_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F93 RID: 32659
			// (get) Token: 0x06018E89 RID: 102025 RVA: 0x005D6238 File Offset: 0x005D4438
			// (set) Token: 0x06018E8A RID: 102026 RVA: 0x000D0621 File Offset: 0x000CE821
			public unsafe static Action<BinaryWriter, Vector3V01> __9__40_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F94 RID: 32660
			// (get) Token: 0x06018E8B RID: 102027 RVA: 0x005D6260 File Offset: 0x005D4460
			// (set) Token: 0x06018E8C RID: 102028 RVA: 0x000D0633 File Offset: 0x000CE833
			public unsafe static Action<BinaryWriter, ResourceWaterV01> __9__40_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F95 RID: 32661
			// (get) Token: 0x06018E8D RID: 102029 RVA: 0x005D6288 File Offset: 0x005D4488
			// (set) Token: 0x06018E8E RID: 102030 RVA: 0x000D0645 File Offset: 0x000CE845
			public unsafe static Action<BinaryWriter, string> __9__40_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F96 RID: 32662
			// (get) Token: 0x06018E8F RID: 102031 RVA: 0x005D62B0 File Offset: 0x005D44B0
			// (set) Token: 0x06018E90 RID: 102032 RVA: 0x000D0657 File Offset: 0x000CE857
			public unsafe static Action<BinaryWriter, TreasurePodV01> __9__40_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F97 RID: 32663
			// (get) Token: 0x06018E91 RID: 102033 RVA: 0x005D62D8 File Offset: 0x005D44D8
			// (set) Token: 0x06018E92 RID: 102034 RVA: 0x000D0669 File Offset: 0x000CE869
			public unsafe static Action<BinaryWriter, string> __9__40_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F98 RID: 32664
			// (get) Token: 0x06018E93 RID: 102035 RVA: 0x005D6300 File Offset: 0x005D4500
			// (set) Token: 0x06018E94 RID: 102036 RVA: 0x000D067B File Offset: 0x000CE87B
			public unsafe static Action<BinaryWriter, SwitchHandler.State> __9__40_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F99 RID: 32665
			// (get) Token: 0x06018E95 RID: 102037 RVA: 0x005D6328 File Offset: 0x005D4528
			// (set) Token: 0x06018E96 RID: 102038 RVA: 0x000D068D File Offset: 0x000CE88D
			public unsafe static Action<BinaryWriter, string> __9__40_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F9A RID: 32666
			// (get) Token: 0x06018E97 RID: 102039 RVA: 0x005D6350 File Offset: 0x005D4550
			// (set) Token: 0x06018E98 RID: 102040 RVA: 0x000D069F File Offset: 0x000CE89F
			public unsafe static Action<BinaryWriter, bool> __9__40_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F9B RID: 32667
			// (get) Token: 0x06018E99 RID: 102041 RVA: 0x005D6378 File Offset: 0x005D4578
			// (set) Token: 0x06018E9A RID: 102042 RVA: 0x000D06B1 File Offset: 0x000CE8B1
			public unsafe static Action<BinaryWriter, string> __9__40_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F9C RID: 32668
			// (get) Token: 0x06018E9B RID: 102043 RVA: 0x005D63A0 File Offset: 0x005D45A0
			// (set) Token: 0x06018E9C RID: 102044 RVA: 0x000D06C3 File Offset: 0x000CE8C3
			public unsafe static Action<BinaryWriter, int> __9__40_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F9D RID: 32669
			// (get) Token: 0x06018E9D RID: 102045 RVA: 0x005D63C8 File Offset: 0x005D45C8
			// (set) Token: 0x06018E9E RID: 102046 RVA: 0x000D06D5 File Offset: 0x000CE8D5
			public unsafe static Action<BinaryWriter, string> __9__40_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F9E RID: 32670
			// (get) Token: 0x06018E9F RID: 102047 RVA: 0x005D63F0 File Offset: 0x005D45F0
			// (set) Token: 0x06018EA0 RID: 102048 RVA: 0x000D06E7 File Offset: 0x000CE8E7
			public unsafe static Action<BinaryWriter, bool> __9__40_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007F9F RID: 32671
			// (get) Token: 0x06018EA1 RID: 102049 RVA: 0x005D6418 File Offset: 0x005D4618
			// (set) Token: 0x06018EA2 RID: 102050 RVA: 0x000D06F9 File Offset: 0x000CE8F9
			public unsafe static Action<BinaryWriter, string> __9__40_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FA0 RID: 32672
			// (get) Token: 0x06018EA3 RID: 102051 RVA: 0x005D6440 File Offset: 0x005D4640
			// (set) Token: 0x06018EA4 RID: 102052 RVA: 0x000D070B File Offset: 0x000CE90B
			public unsafe static Action<BinaryWriter, bool> __9__40_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FA1 RID: 32673
			// (get) Token: 0x06018EA5 RID: 102053 RVA: 0x005D6468 File Offset: 0x005D4668
			// (set) Token: 0x06018EA6 RID: 102054 RVA: 0x000D071D File Offset: 0x000CE91D
			public unsafe static Action<BinaryWriter, string> __9__40_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FA2 RID: 32674
			// (get) Token: 0x06018EA7 RID: 102055 RVA: 0x005D6490 File Offset: 0x005D4690
			// (set) Token: 0x06018EA8 RID: 102056 RVA: 0x000D072F File Offset: 0x000CE92F
			public unsafe static Action<BinaryWriter, ResearchDroneV01> __9__40_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FA3 RID: 32675
			// (get) Token: 0x06018EA9 RID: 102057 RVA: 0x005D64B8 File Offset: 0x005D46B8
			// (set) Token: 0x06018EAA RID: 102058 RVA: 0x000D0741 File Offset: 0x000CE941
			public unsafe static Func<string, string> __9__40_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FA4 RID: 32676
			// (get) Token: 0x06018EAB RID: 102059 RVA: 0x005D64E0 File Offset: 0x005D46E0
			// (set) Token: 0x06018EAC RID: 102060 RVA: 0x000D0753 File Offset: 0x000CE953
			public unsafe static Action<BinaryWriter, string> __9__40_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FA5 RID: 32677
			// (get) Token: 0x06018EAD RID: 102061 RVA: 0x005D6508 File Offset: 0x005D4708
			// (set) Token: 0x06018EAE RID: 102062 RVA: 0x000D0765 File Offset: 0x000CE965
			public unsafe static Action<BinaryWriter, ResourceNodeV01> __9__40_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FA6 RID: 32678
			// (get) Token: 0x06018EAF RID: 102063 RVA: 0x005D6530 File Offset: 0x005D4730
			// (set) Token: 0x06018EB0 RID: 102064 RVA: 0x000D0777 File Offset: 0x000CE977
			public unsafe static Action<BinaryWriter, string> __9__40_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FA7 RID: 32679
			// (get) Token: 0x06018EB1 RID: 102065 RVA: 0x005D6558 File Offset: 0x005D4758
			// (set) Token: 0x06018EB2 RID: 102066 RVA: 0x000D0789 File Offset: 0x000CE989
			public unsafe static Action<BinaryWriter, StabilizingFieldSpawnerV01> __9__40_34
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_34, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, StabilizingFieldSpawnerV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_34, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FA8 RID: 32680
			// (get) Token: 0x06018EB3 RID: 102067 RVA: 0x005D6580 File Offset: 0x005D4780
			// (set) Token: 0x06018EB4 RID: 102068 RVA: 0x000D079B File Offset: 0x000CE99B
			public unsafe static Action<BinaryWriter, string> __9__40_35
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_35, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_35, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FA9 RID: 32681
			// (get) Token: 0x06018EB5 RID: 102069 RVA: 0x005D65A8 File Offset: 0x005D47A8
			// (set) Token: 0x06018EB6 RID: 102070 RVA: 0x000D07AD File Offset: 0x000CE9AD
			public unsafe static Action<BinaryWriter, PrismaBarrierV01> __9__40_36
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_36, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, PrismaBarrierV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_36, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FAA RID: 32682
			// (get) Token: 0x06018EB7 RID: 102071 RVA: 0x005D65D0 File Offset: 0x005D47D0
			// (set) Token: 0x06018EB8 RID: 102072 RVA: 0x000D07BF File Offset: 0x000CE9BF
			public unsafe static Action<BinaryWriter, string> __9__40_37
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_37, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_37, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FAB RID: 32683
			// (get) Token: 0x06018EB9 RID: 102073 RVA: 0x005D65F8 File Offset: 0x005D47F8
			// (set) Token: 0x06018EBA RID: 102074 RVA: 0x000D07D1 File Offset: 0x000CE9D1
			public unsafe static Action<BinaryWriter, SanctuaryRoomV02> __9__40_38
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_38, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SanctuaryRoomV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_38, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FAC RID: 32684
			// (get) Token: 0x06018EBB RID: 102075 RVA: 0x005D6620 File Offset: 0x005D4820
			// (set) Token: 0x06018EBC RID: 102076 RVA: 0x000D07E3 File Offset: 0x000CE9E3
			public unsafe static Action<BinaryWriter, string> __9__40_39
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_39, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_39, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FAD RID: 32685
			// (get) Token: 0x06018EBD RID: 102077 RVA: 0x005D6648 File Offset: 0x005D4848
			// (set) Token: 0x06018EBE RID: 102078 RVA: 0x000D07F5 File Offset: 0x000CE9F5
			public unsafe static Action<BinaryWriter, SprinkleCanisterV01> __9__40_40
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__40_40, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SprinkleCanisterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__40_40, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FAE RID: 32686
			// (get) Token: 0x06018EBF RID: 102079 RVA: 0x005D6670 File Offset: 0x005D4870
			// (set) Token: 0x06018EC0 RID: 102080 RVA: 0x000D0807 File Offset: 0x000CEA07
			public unsafe static Action<float, float> __9__42_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FAF RID: 32687
			// (get) Token: 0x06018EC1 RID: 102081 RVA: 0x005D6698 File Offset: 0x005D4898
			// (set) Token: 0x06018EC2 RID: 102082 RVA: 0x000D0819 File Offset: 0x000CEA19
			public unsafe static Action<float, float> __9__42_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FB0 RID: 32688
			// (get) Token: 0x06018EC3 RID: 102083 RVA: 0x005D66C0 File Offset: 0x005D48C0
			// (set) Token: 0x06018EC4 RID: 102084 RVA: 0x000D082B File Offset: 0x000CEA2B
			public unsafe static Action<float, float> __9__42_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FB1 RID: 32689
			// (get) Token: 0x06018EC5 RID: 102085 RVA: 0x005D66E8 File Offset: 0x005D48E8
			// (set) Token: 0x06018EC6 RID: 102086 RVA: 0x000D083D File Offset: 0x000CEA3D
			public unsafe static Action<double, double> __9__42_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FB2 RID: 32690
			// (get) Token: 0x06018EC7 RID: 102087 RVA: 0x005D6710 File Offset: 0x005D4910
			// (set) Token: 0x06018EC8 RID: 102088 RVA: 0x000D084F File Offset: 0x000CEA4F
			public unsafe static Action<double, double> __9__42_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FB3 RID: 32691
			// (get) Token: 0x06018EC9 RID: 102089 RVA: 0x005D6738 File Offset: 0x005D4938
			// (set) Token: 0x06018ECA RID: 102090 RVA: 0x000D0861 File Offset: 0x000CEA61
			public unsafe static Action<GordoV01, GordoV01> __9__42_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GordoV01, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FB4 RID: 32692
			// (get) Token: 0x06018ECB RID: 102091 RVA: 0x005D6760 File Offset: 0x005D4960
			// (set) Token: 0x06018ECC RID: 102092 RVA: 0x000D0873 File Offset: 0x000CEA73
			public unsafe static Action<ResourceWaterV01, ResourceWaterV01> __9__42_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResourceWaterV01, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FB5 RID: 32693
			// (get) Token: 0x06018ECD RID: 102093 RVA: 0x005D6788 File Offset: 0x005D4988
			// (set) Token: 0x06018ECE RID: 102094 RVA: 0x000D0885 File Offset: 0x000CEA85
			public unsafe static Action<TreasurePodV01, TreasurePodV01> __9__42_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TreasurePodV01, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FB6 RID: 32694
			// (get) Token: 0x06018ECF RID: 102095 RVA: 0x005D67B0 File Offset: 0x005D49B0
			// (set) Token: 0x06018ED0 RID: 102096 RVA: 0x000D0897 File Offset: 0x000CEA97
			public unsafe static Action<SwitchHandler.State, SwitchHandler.State> __9__42_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<SwitchHandler.State, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FB7 RID: 32695
			// (get) Token: 0x06018ED1 RID: 102097 RVA: 0x005D67D8 File Offset: 0x005D49D8
			// (set) Token: 0x06018ED2 RID: 102098 RVA: 0x000D08A9 File Offset: 0x000CEAA9
			public unsafe static Action<bool, bool> __9__42_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FB8 RID: 32696
			// (get) Token: 0x06018ED3 RID: 102099 RVA: 0x005D6800 File Offset: 0x005D4A00
			// (set) Token: 0x06018ED4 RID: 102100 RVA: 0x000D08BB File Offset: 0x000CEABB
			public unsafe static Action<int, int> __9__42_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FB9 RID: 32697
			// (get) Token: 0x06018ED5 RID: 102101 RVA: 0x005D6828 File Offset: 0x005D4A28
			// (set) Token: 0x06018ED6 RID: 102102 RVA: 0x000D08CD File Offset: 0x000CEACD
			public unsafe static Action<bool, bool> __9__42_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FBA RID: 32698
			// (get) Token: 0x06018ED7 RID: 102103 RVA: 0x005D6850 File Offset: 0x005D4A50
			// (set) Token: 0x06018ED8 RID: 102104 RVA: 0x000D08DF File Offset: 0x000CEADF
			public unsafe static Action<bool, bool> __9__42_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FBB RID: 32699
			// (get) Token: 0x06018ED9 RID: 102105 RVA: 0x005D6878 File Offset: 0x005D4A78
			// (set) Token: 0x06018EDA RID: 102106 RVA: 0x000D08F1 File Offset: 0x000CEAF1
			public unsafe static Action<ResearchDroneV01, ResearchDroneV01> __9__42_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV09.__c.NativeFieldInfoPtr___9__42_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneV01, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV09.__c.NativeFieldInfoPtr___9__42_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401013D RID: 65853
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401013E RID: 65854
			private static readonly IntPtr NativeFieldInfoPtr___9__39_0;

			// Token: 0x0401013F RID: 65855
			private static readonly IntPtr NativeFieldInfoPtr___9__39_1;

			// Token: 0x04010140 RID: 65856
			private static readonly IntPtr NativeFieldInfoPtr___9__39_2;

			// Token: 0x04010141 RID: 65857
			private static readonly IntPtr NativeFieldInfoPtr___9__39_3;

			// Token: 0x04010142 RID: 65858
			private static readonly IntPtr NativeFieldInfoPtr___9__39_4;

			// Token: 0x04010143 RID: 65859
			private static readonly IntPtr NativeFieldInfoPtr___9__39_5;

			// Token: 0x04010144 RID: 65860
			private static readonly IntPtr NativeFieldInfoPtr___9__39_6;

			// Token: 0x04010145 RID: 65861
			private static readonly IntPtr NativeFieldInfoPtr___9__39_7;

			// Token: 0x04010146 RID: 65862
			private static readonly IntPtr NativeFieldInfoPtr___9__39_8;

			// Token: 0x04010147 RID: 65863
			private static readonly IntPtr NativeFieldInfoPtr___9__39_9;

			// Token: 0x04010148 RID: 65864
			private static readonly IntPtr NativeFieldInfoPtr___9__39_10;

			// Token: 0x04010149 RID: 65865
			private static readonly IntPtr NativeFieldInfoPtr___9__39_11;

			// Token: 0x0401014A RID: 65866
			private static readonly IntPtr NativeFieldInfoPtr___9__39_12;

			// Token: 0x0401014B RID: 65867
			private static readonly IntPtr NativeFieldInfoPtr___9__39_13;

			// Token: 0x0401014C RID: 65868
			private static readonly IntPtr NativeFieldInfoPtr___9__39_14;

			// Token: 0x0401014D RID: 65869
			private static readonly IntPtr NativeFieldInfoPtr___9__39_15;

			// Token: 0x0401014E RID: 65870
			private static readonly IntPtr NativeFieldInfoPtr___9__39_16;

			// Token: 0x0401014F RID: 65871
			private static readonly IntPtr NativeFieldInfoPtr___9__39_17;

			// Token: 0x04010150 RID: 65872
			private static readonly IntPtr NativeFieldInfoPtr___9__39_18;

			// Token: 0x04010151 RID: 65873
			private static readonly IntPtr NativeFieldInfoPtr___9__39_19;

			// Token: 0x04010152 RID: 65874
			private static readonly IntPtr NativeFieldInfoPtr___9__39_20;

			// Token: 0x04010153 RID: 65875
			private static readonly IntPtr NativeFieldInfoPtr___9__39_21;

			// Token: 0x04010154 RID: 65876
			private static readonly IntPtr NativeFieldInfoPtr___9__39_22;

			// Token: 0x04010155 RID: 65877
			private static readonly IntPtr NativeFieldInfoPtr___9__39_23;

			// Token: 0x04010156 RID: 65878
			private static readonly IntPtr NativeFieldInfoPtr___9__39_24;

			// Token: 0x04010157 RID: 65879
			private static readonly IntPtr NativeFieldInfoPtr___9__39_25;

			// Token: 0x04010158 RID: 65880
			private static readonly IntPtr NativeFieldInfoPtr___9__39_26;

			// Token: 0x04010159 RID: 65881
			private static readonly IntPtr NativeFieldInfoPtr___9__39_27;

			// Token: 0x0401015A RID: 65882
			private static readonly IntPtr NativeFieldInfoPtr___9__39_28;

			// Token: 0x0401015B RID: 65883
			private static readonly IntPtr NativeFieldInfoPtr___9__39_29;

			// Token: 0x0401015C RID: 65884
			private static readonly IntPtr NativeFieldInfoPtr___9__39_30;

			// Token: 0x0401015D RID: 65885
			private static readonly IntPtr NativeFieldInfoPtr___9__39_31;

			// Token: 0x0401015E RID: 65886
			private static readonly IntPtr NativeFieldInfoPtr___9__39_32;

			// Token: 0x0401015F RID: 65887
			private static readonly IntPtr NativeFieldInfoPtr___9__39_33;

			// Token: 0x04010160 RID: 65888
			private static readonly IntPtr NativeFieldInfoPtr___9__39_34;

			// Token: 0x04010161 RID: 65889
			private static readonly IntPtr NativeFieldInfoPtr___9__39_35;

			// Token: 0x04010162 RID: 65890
			private static readonly IntPtr NativeFieldInfoPtr___9__39_36;

			// Token: 0x04010163 RID: 65891
			private static readonly IntPtr NativeFieldInfoPtr___9__39_37;

			// Token: 0x04010164 RID: 65892
			private static readonly IntPtr NativeFieldInfoPtr___9__39_38;

			// Token: 0x04010165 RID: 65893
			private static readonly IntPtr NativeFieldInfoPtr___9__39_39;

			// Token: 0x04010166 RID: 65894
			private static readonly IntPtr NativeFieldInfoPtr___9__39_40;

			// Token: 0x04010167 RID: 65895
			private static readonly IntPtr NativeFieldInfoPtr___9__39_41;

			// Token: 0x04010168 RID: 65896
			private static readonly IntPtr NativeFieldInfoPtr___9__40_0;

			// Token: 0x04010169 RID: 65897
			private static readonly IntPtr NativeFieldInfoPtr___9__40_1;

			// Token: 0x0401016A RID: 65898
			private static readonly IntPtr NativeFieldInfoPtr___9__40_2;

			// Token: 0x0401016B RID: 65899
			private static readonly IntPtr NativeFieldInfoPtr___9__40_3;

			// Token: 0x0401016C RID: 65900
			private static readonly IntPtr NativeFieldInfoPtr___9__40_4;

			// Token: 0x0401016D RID: 65901
			private static readonly IntPtr NativeFieldInfoPtr___9__40_5;

			// Token: 0x0401016E RID: 65902
			private static readonly IntPtr NativeFieldInfoPtr___9__40_6;

			// Token: 0x0401016F RID: 65903
			private static readonly IntPtr NativeFieldInfoPtr___9__40_7;

			// Token: 0x04010170 RID: 65904
			private static readonly IntPtr NativeFieldInfoPtr___9__40_8;

			// Token: 0x04010171 RID: 65905
			private static readonly IntPtr NativeFieldInfoPtr___9__40_9;

			// Token: 0x04010172 RID: 65906
			private static readonly IntPtr NativeFieldInfoPtr___9__40_10;

			// Token: 0x04010173 RID: 65907
			private static readonly IntPtr NativeFieldInfoPtr___9__40_11;

			// Token: 0x04010174 RID: 65908
			private static readonly IntPtr NativeFieldInfoPtr___9__40_12;

			// Token: 0x04010175 RID: 65909
			private static readonly IntPtr NativeFieldInfoPtr___9__40_13;

			// Token: 0x04010176 RID: 65910
			private static readonly IntPtr NativeFieldInfoPtr___9__40_14;

			// Token: 0x04010177 RID: 65911
			private static readonly IntPtr NativeFieldInfoPtr___9__40_15;

			// Token: 0x04010178 RID: 65912
			private static readonly IntPtr NativeFieldInfoPtr___9__40_16;

			// Token: 0x04010179 RID: 65913
			private static readonly IntPtr NativeFieldInfoPtr___9__40_17;

			// Token: 0x0401017A RID: 65914
			private static readonly IntPtr NativeFieldInfoPtr___9__40_18;

			// Token: 0x0401017B RID: 65915
			private static readonly IntPtr NativeFieldInfoPtr___9__40_19;

			// Token: 0x0401017C RID: 65916
			private static readonly IntPtr NativeFieldInfoPtr___9__40_20;

			// Token: 0x0401017D RID: 65917
			private static readonly IntPtr NativeFieldInfoPtr___9__40_21;

			// Token: 0x0401017E RID: 65918
			private static readonly IntPtr NativeFieldInfoPtr___9__40_22;

			// Token: 0x0401017F RID: 65919
			private static readonly IntPtr NativeFieldInfoPtr___9__40_23;

			// Token: 0x04010180 RID: 65920
			private static readonly IntPtr NativeFieldInfoPtr___9__40_24;

			// Token: 0x04010181 RID: 65921
			private static readonly IntPtr NativeFieldInfoPtr___9__40_25;

			// Token: 0x04010182 RID: 65922
			private static readonly IntPtr NativeFieldInfoPtr___9__40_26;

			// Token: 0x04010183 RID: 65923
			private static readonly IntPtr NativeFieldInfoPtr___9__40_27;

			// Token: 0x04010184 RID: 65924
			private static readonly IntPtr NativeFieldInfoPtr___9__40_28;

			// Token: 0x04010185 RID: 65925
			private static readonly IntPtr NativeFieldInfoPtr___9__40_29;

			// Token: 0x04010186 RID: 65926
			private static readonly IntPtr NativeFieldInfoPtr___9__40_30;

			// Token: 0x04010187 RID: 65927
			private static readonly IntPtr NativeFieldInfoPtr___9__40_31;

			// Token: 0x04010188 RID: 65928
			private static readonly IntPtr NativeFieldInfoPtr___9__40_32;

			// Token: 0x04010189 RID: 65929
			private static readonly IntPtr NativeFieldInfoPtr___9__40_33;

			// Token: 0x0401018A RID: 65930
			private static readonly IntPtr NativeFieldInfoPtr___9__40_34;

			// Token: 0x0401018B RID: 65931
			private static readonly IntPtr NativeFieldInfoPtr___9__40_35;

			// Token: 0x0401018C RID: 65932
			private static readonly IntPtr NativeFieldInfoPtr___9__40_36;

			// Token: 0x0401018D RID: 65933
			private static readonly IntPtr NativeFieldInfoPtr___9__40_37;

			// Token: 0x0401018E RID: 65934
			private static readonly IntPtr NativeFieldInfoPtr___9__40_38;

			// Token: 0x0401018F RID: 65935
			private static readonly IntPtr NativeFieldInfoPtr___9__40_39;

			// Token: 0x04010190 RID: 65936
			private static readonly IntPtr NativeFieldInfoPtr___9__40_40;

			// Token: 0x04010191 RID: 65937
			private static readonly IntPtr NativeFieldInfoPtr___9__42_0;

			// Token: 0x04010192 RID: 65938
			private static readonly IntPtr NativeFieldInfoPtr___9__42_1;

			// Token: 0x04010193 RID: 65939
			private static readonly IntPtr NativeFieldInfoPtr___9__42_2;

			// Token: 0x04010194 RID: 65940
			private static readonly IntPtr NativeFieldInfoPtr___9__42_3;

			// Token: 0x04010195 RID: 65941
			private static readonly IntPtr NativeFieldInfoPtr___9__42_4;

			// Token: 0x04010196 RID: 65942
			private static readonly IntPtr NativeFieldInfoPtr___9__42_5;

			// Token: 0x04010197 RID: 65943
			private static readonly IntPtr NativeFieldInfoPtr___9__42_6;

			// Token: 0x04010198 RID: 65944
			private static readonly IntPtr NativeFieldInfoPtr___9__42_7;

			// Token: 0x04010199 RID: 65945
			private static readonly IntPtr NativeFieldInfoPtr___9__42_8;

			// Token: 0x0401019A RID: 65946
			private static readonly IntPtr NativeFieldInfoPtr___9__42_9;

			// Token: 0x0401019B RID: 65947
			private static readonly IntPtr NativeFieldInfoPtr___9__42_10;

			// Token: 0x0401019C RID: 65948
			private static readonly IntPtr NativeFieldInfoPtr___9__42_11;

			// Token: 0x0401019D RID: 65949
			private static readonly IntPtr NativeFieldInfoPtr___9__42_12;

			// Token: 0x0401019E RID: 65950
			private static readonly IntPtr NativeFieldInfoPtr___9__42_13;

			// Token: 0x0401019F RID: 65951
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040101A0 RID: 65952
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_0_Internal_String_String_0;

			// Token: 0x040101A1 RID: 65953
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_1_Internal_String_String_0;

			// Token: 0x040101A2 RID: 65954
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_2_Internal_Int32_BinaryReader_0;

			// Token: 0x040101A3 RID: 65955
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_3_Internal_Single_BinaryReader_0;

			// Token: 0x040101A4 RID: 65956
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_4_Internal_Int32_BinaryReader_0;

			// Token: 0x040101A5 RID: 65957
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_5_Internal_Single_BinaryReader_0;

			// Token: 0x040101A6 RID: 65958
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_6_Internal_Int32_BinaryReader_0;

			// Token: 0x040101A7 RID: 65959
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_7_Internal_Single_BinaryReader_0;

			// Token: 0x040101A8 RID: 65960
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_8_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x040101A9 RID: 65961
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_9_Internal_Double_BinaryReader_0;

			// Token: 0x040101AA RID: 65962
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_10_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x040101AB RID: 65963
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_11_Internal_Double_BinaryReader_0;

			// Token: 0x040101AC RID: 65964
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_12_Internal_String_BinaryReader_0;

			// Token: 0x040101AD RID: 65965
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_13_Internal_GordoV01_BinaryReader_0;

			// Token: 0x040101AE RID: 65966
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_14_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x040101AF RID: 65967
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_15_Internal_ResourceWaterV01_BinaryReader_0;

			// Token: 0x040101B0 RID: 65968
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_16_Internal_PlacedGadgetV07_BinaryReader_0;

			// Token: 0x040101B1 RID: 65969
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_17_Internal_String_BinaryReader_0;

			// Token: 0x040101B2 RID: 65970
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_18_Internal_TreasurePodV01_BinaryReader_0;

			// Token: 0x040101B3 RID: 65971
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_19_Internal_String_BinaryReader_0;

			// Token: 0x040101B4 RID: 65972
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_20_Internal_State_BinaryReader_0;

			// Token: 0x040101B5 RID: 65973
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_21_Internal_String_BinaryReader_0;

			// Token: 0x040101B6 RID: 65974
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_22_Internal_Boolean_BinaryReader_0;

			// Token: 0x040101B7 RID: 65975
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_23_Internal_String_BinaryReader_0;

			// Token: 0x040101B8 RID: 65976
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_24_Internal_Int32_BinaryReader_0;

			// Token: 0x040101B9 RID: 65977
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_25_Internal_String_BinaryReader_0;

			// Token: 0x040101BA RID: 65978
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_26_Internal_Boolean_BinaryReader_0;

			// Token: 0x040101BB RID: 65979
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_27_Internal_String_BinaryReader_0;

			// Token: 0x040101BC RID: 65980
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_28_Internal_Boolean_BinaryReader_0;

			// Token: 0x040101BD RID: 65981
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_29_Internal_String_BinaryReader_0;

			// Token: 0x040101BE RID: 65982
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_30_Internal_ResearchDroneV01_BinaryReader_0;

			// Token: 0x040101BF RID: 65983
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_31_Internal_String_String_0;

			// Token: 0x040101C0 RID: 65984
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_32_Internal_String_BinaryReader_0;

			// Token: 0x040101C1 RID: 65985
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_33_Internal_ResourceNodeV01_BinaryReader_0;

			// Token: 0x040101C2 RID: 65986
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_34_Internal_String_BinaryReader_0;

			// Token: 0x040101C3 RID: 65987
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_35_Internal_StabilizingFieldSpawnerV01_BinaryReader_0;

			// Token: 0x040101C4 RID: 65988
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_36_Internal_String_BinaryReader_0;

			// Token: 0x040101C5 RID: 65989
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_37_Internal_PrismaBarrierV01_BinaryReader_0;

			// Token: 0x040101C6 RID: 65990
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_38_Internal_String_BinaryReader_0;

			// Token: 0x040101C7 RID: 65991
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_39_Internal_SanctuaryRoomV02_BinaryReader_0;

			// Token: 0x040101C8 RID: 65992
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_40_Internal_String_BinaryReader_0;

			// Token: 0x040101C9 RID: 65993
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__39_41_Internal_SprinkleCanisterV01_BinaryReader_0;

			// Token: 0x040101CA RID: 65994
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_0_Internal_String_String_0;

			// Token: 0x040101CB RID: 65995
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_1_Internal_String_String_0;

			// Token: 0x040101CC RID: 65996
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x040101CD RID: 65997
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_3_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x040101CE RID: 65998
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x040101CF RID: 65999
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_5_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x040101D0 RID: 66000
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_6_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x040101D1 RID: 66001
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_7_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x040101D2 RID: 66002
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_8_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x040101D3 RID: 66003
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_9_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x040101D4 RID: 66004
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_10_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x040101D5 RID: 66005
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_11_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x040101D6 RID: 66006
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_12_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101D7 RID: 66007
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_13_Internal_Void_BinaryWriter_GordoV01_0;

			// Token: 0x040101D8 RID: 66008
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_14_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x040101D9 RID: 66009
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_15_Internal_Void_BinaryWriter_ResourceWaterV01_0;

			// Token: 0x040101DA RID: 66010
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_16_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101DB RID: 66011
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_17_Internal_Void_BinaryWriter_TreasurePodV01_0;

			// Token: 0x040101DC RID: 66012
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_18_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101DD RID: 66013
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_19_Internal_Void_BinaryWriter_State_0;

			// Token: 0x040101DE RID: 66014
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_20_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101DF RID: 66015
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_21_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x040101E0 RID: 66016
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_22_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101E1 RID: 66017
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_23_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x040101E2 RID: 66018
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_24_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101E3 RID: 66019
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_25_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x040101E4 RID: 66020
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_26_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101E5 RID: 66021
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_27_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x040101E6 RID: 66022
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_28_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101E7 RID: 66023
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_29_Internal_Void_BinaryWriter_ResearchDroneV01_0;

			// Token: 0x040101E8 RID: 66024
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_30_Internal_String_String_0;

			// Token: 0x040101E9 RID: 66025
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_31_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101EA RID: 66026
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_32_Internal_Void_BinaryWriter_ResourceNodeV01_0;

			// Token: 0x040101EB RID: 66027
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_33_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101EC RID: 66028
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_34_Internal_Void_BinaryWriter_StabilizingFieldSpawnerV01_0;

			// Token: 0x040101ED RID: 66029
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_35_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101EE RID: 66030
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_36_Internal_Void_BinaryWriter_PrismaBarrierV01_0;

			// Token: 0x040101EF RID: 66031
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_37_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101F0 RID: 66032
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_38_Internal_Void_BinaryWriter_SanctuaryRoomV02_0;

			// Token: 0x040101F1 RID: 66033
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_39_Internal_Void_BinaryWriter_String_0;

			// Token: 0x040101F2 RID: 66034
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__40_40_Internal_Void_BinaryWriter_SprinkleCanisterV01_0;

			// Token: 0x040101F3 RID: 66035
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_0_Internal_Void_Single_Single_0;

			// Token: 0x040101F4 RID: 66036
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_1_Internal_Void_Single_Single_0;

			// Token: 0x040101F5 RID: 66037
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_2_Internal_Void_Single_Single_0;

			// Token: 0x040101F6 RID: 66038
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_3_Internal_Void_Double_Double_0;

			// Token: 0x040101F7 RID: 66039
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_4_Internal_Void_Double_Double_0;

			// Token: 0x040101F8 RID: 66040
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_5_Internal_Void_GordoV01_GordoV01_0;

			// Token: 0x040101F9 RID: 66041
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_6_Internal_Void_ResourceWaterV01_ResourceWaterV01_0;

			// Token: 0x040101FA RID: 66042
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_7_Internal_Void_TreasurePodV01_TreasurePodV01_0;

			// Token: 0x040101FB RID: 66043
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_8_Internal_Void_State_State_0;

			// Token: 0x040101FC RID: 66044
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_9_Internal_Void_Boolean_Boolean_0;

			// Token: 0x040101FD RID: 66045
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_10_Internal_Void_Int32_Int32_0;

			// Token: 0x040101FE RID: 66046
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_11_Internal_Void_Boolean_Boolean_0;

			// Token: 0x040101FF RID: 66047
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_12_Internal_Void_Boolean_Boolean_0;

			// Token: 0x04010200 RID: 66048
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__42_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0;
		}
	}
}
