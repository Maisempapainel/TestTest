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
	// Token: 0x02000B02 RID: 2818
	public class WorldV04 : VersionedPersistedDataSet<WorldV03>
	{
		// Token: 0x0600E7B6 RID: 59318 RVA: 0x003CA66C File Offset: 0x003C886C
		// Note: this type is marked as 'beforefieldinit'.
		static WorldV04()
		{
			Il2CppClassPointerStore<WorldV04>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WorldV04");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV04>.NativeClassPtr);
			WorldV04.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "WorldTime");
			WorldV04.NativeFieldInfoPtr_WorldTimeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "WorldTimeStart");
			WorldV04.NativeFieldInfoPtr_WorldTimeFastForwarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "WorldTimeFastForwarded");
			WorldV04.NativeFieldInfoPtr_EconSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "EconSeed");
			WorldV04.NativeFieldInfoPtr_DailyOfferCreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "DailyOfferCreateTime");
			WorldV04.NativeFieldInfoPtr_LastOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "LastOfferRancherIds");
			WorldV04.NativeFieldInfoPtr_PendingOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "PendingOfferRancherIds");
			WorldV04.NativeFieldInfoPtr_WeatherUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "WeatherUntil");
			WorldV04.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "Weather");
			WorldV04.NativeFieldInfoPtr_EconSaturations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "EconSaturations");
			WorldV04.NativeFieldInfoPtr_PrevDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "PrevDayPlortValues");
			WorldV04.NativeFieldInfoPtr_CurrDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "CurrDayPlortValues");
			WorldV04.NativeFieldInfoPtr_AnimalSpawnerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "AnimalSpawnerTimes");
			WorldV04.NativeFieldInfoPtr_LiquidSourceUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "LiquidSourceUnits");
			WorldV04.NativeFieldInfoPtr_SpawnerTriggerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "SpawnerTriggerTimes");
			WorldV04.NativeFieldInfoPtr_Gordos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "Gordos");
			WorldV04.NativeFieldInfoPtr_ResourceSpawnerWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "ResourceSpawnerWater");
			WorldV04.NativeFieldInfoPtr_PlacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "PlacedGadgets");
			WorldV04.NativeFieldInfoPtr_TreasurePods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "TreasurePods");
			WorldV04.NativeFieldInfoPtr_Switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "Switches");
			WorldV04.NativeFieldInfoPtr_PuzzleSlotsFilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "PuzzleSlotsFilled");
			WorldV04.NativeFieldInfoPtr_OccupiedPhaseSites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "OccupiedPhaseSites");
			WorldV04.NativeFieldInfoPtr_InitialDynamicObjectSpawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "InitialDynamicObjectSpawned");
			WorldV04.NativeFieldInfoPtr_ActiveGingerPatches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "ActiveGingerPatches");
			WorldV04.NativeFieldInfoPtr_ResearchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "ResearchDrones");
			WorldV04.NativeFieldInfoPtr_ResourceNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "ResourceNodes");
			WorldV04.NativeFieldInfoPtr__legacyInitialObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "_legacyInitialObjects");
			WorldV04.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, 100691367);
			WorldV04.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, 100691368);
			WorldV04.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, 100691369);
			WorldV04.NativeMethodInfoPtr__ctor_Public_Void_WorldV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, 100691370);
			WorldV04.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, 100691371);
			WorldV04.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, 100691372);
			WorldV04.NativeMethodInfoPtr_Load_Public_Static_WorldV04_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, 100691373);
			WorldV04.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV04_WorldV04_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, 100691374);
			WorldV04.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, 100691375);
			WorldV04.NativeMethodInfoPtr_get_LegacyInitialObjects_Public_get_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, 100691376);
		}

		// Token: 0x17004A55 RID: 19029
		// (get) Token: 0x0600E7B7 RID: 59319 RVA: 0x003CA980 File Offset: 0x003C8B80
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293303, XrefRangeEnd = 293305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV04.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004A56 RID: 19030
		// (get) Token: 0x0600E7B8 RID: 59320 RVA: 0x003CA9C4 File Offset: 0x003C8BC4
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV04.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E7B9 RID: 59321 RVA: 0x003CAA0C File Offset: 0x003C8C0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 293456, RefRangeEnd = 293458, XrefRangeStart = 293305, XrefRangeEnd = 293456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV04() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV04>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E7BA RID: 59322 RVA: 0x003CAA48 File Offset: 0x003C8C48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 293609, RefRangeEnd = 293610, XrefRangeStart = 293458, XrefRangeEnd = 293609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV04(WorldV03 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV04>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.NativeMethodInfoPtr__ctor_Public_Void_WorldV03_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E7BB RID: 59323 RVA: 0x003CAA94 File Offset: 0x003C8C94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293610, XrefRangeEnd = 294136, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV04.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E7BC RID: 59324 RVA: 0x003CAAE4 File Offset: 0x003C8CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294136, XrefRangeEnd = 294630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV04.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E7BD RID: 59325 RVA: 0x003CAB34 File Offset: 0x003C8D34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 294635, RefRangeEnd = 294636, XrefRangeStart = 294630, XrefRangeEnd = 294635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WorldV04 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.NativeMethodInfoPtr_Load_Public_Static_WorldV04_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldV04>(intPtr3) : null;
		}

		// Token: 0x0600E7BE RID: 59326 RVA: 0x003CAB78 File Offset: 0x003C8D78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 294913, RefRangeEnd = 294914, XrefRangeStart = 294636, XrefRangeEnd = 294913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WorldV04 expected, WorldV04 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV04_WorldV04_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E7BF RID: 59327 RVA: 0x003CABC0 File Offset: 0x003C8DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 294914, XrefRangeEnd = 294985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(WorldV03 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV04.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV03_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17004A57 RID: 19031
		// (get) Token: 0x0600E7C0 RID: 59328 RVA: 0x003CAC10 File Offset: 0x003C8E10
		public unsafe List<string> LegacyInitialObjects
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.NativeMethodInfoPtr_get_LegacyInitialObjects_Public_get_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
			}
		}

		// Token: 0x0600E7C1 RID: 59329 RVA: 0x0007C8A9 File Offset: 0x0007AAA9
		public WorldV04(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004A3A RID: 19002
		// (get) Token: 0x0600E7C2 RID: 59330 RVA: 0x003CAC50 File Offset: 0x003C8E50
		// (set) Token: 0x0600E7C3 RID: 59331 RVA: 0x0007C8B2 File Offset: 0x0007AAB2
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17004A3B RID: 19003
		// (get) Token: 0x0600E7C4 RID: 59332 RVA: 0x003CAC78 File Offset: 0x003C8E78
		// (set) Token: 0x0600E7C5 RID: 59333 RVA: 0x0007C8CD File Offset: 0x0007AACD
		public unsafe double WorldTimeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_WorldTimeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_WorldTimeStart)) = value;
			}
		}

		// Token: 0x17004A3C RID: 19004
		// (get) Token: 0x0600E7C6 RID: 59334 RVA: 0x003CACA0 File Offset: 0x003C8EA0
		// (set) Token: 0x0600E7C7 RID: 59335 RVA: 0x0007C8E8 File Offset: 0x0007AAE8
		public unsafe double WorldTimeFastForwarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_WorldTimeFastForwarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_WorldTimeFastForwarded)) = value;
			}
		}

		// Token: 0x17004A3D RID: 19005
		// (get) Token: 0x0600E7C8 RID: 59336 RVA: 0x003CACC8 File Offset: 0x003C8EC8
		// (set) Token: 0x0600E7C9 RID: 59337 RVA: 0x0007C903 File Offset: 0x0007AB03
		public unsafe float EconSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_EconSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_EconSeed)) = value;
			}
		}

		// Token: 0x17004A3E RID: 19006
		// (get) Token: 0x0600E7CA RID: 59338 RVA: 0x003CACF0 File Offset: 0x003C8EF0
		// (set) Token: 0x0600E7CB RID: 59339 RVA: 0x0007C91E File Offset: 0x0007AB1E
		public unsafe double DailyOfferCreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_DailyOfferCreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_DailyOfferCreateTime)) = value;
			}
		}

		// Token: 0x17004A3F RID: 19007
		// (get) Token: 0x0600E7CC RID: 59340 RVA: 0x003CAD18 File Offset: 0x003C8F18
		// (set) Token: 0x0600E7CD RID: 59341 RVA: 0x0007C939 File Offset: 0x0007AB39
		public unsafe List<string> LastOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_LastOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_LastOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A40 RID: 19008
		// (get) Token: 0x0600E7CE RID: 59342 RVA: 0x003CAD48 File Offset: 0x003C8F48
		// (set) Token: 0x0600E7CF RID: 59343 RVA: 0x0007C958 File Offset: 0x0007AB58
		public unsafe List<string> PendingOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_PendingOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_PendingOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A41 RID: 19009
		// (get) Token: 0x0600E7D0 RID: 59344 RVA: 0x003CAD78 File Offset: 0x003C8F78
		// (set) Token: 0x0600E7D1 RID: 59345 RVA: 0x0007C977 File Offset: 0x0007AB77
		public unsafe double WeatherUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_WeatherUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_WeatherUntil)) = value;
			}
		}

		// Token: 0x17004A42 RID: 19010
		// (get) Token: 0x0600E7D2 RID: 59346 RVA: 0x003CADA0 File Offset: 0x003C8FA0
		// (set) Token: 0x0600E7D3 RID: 59347 RVA: 0x0007C992 File Offset: 0x0007AB92
		public unsafe AmbianceDirector.Weather Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_Weather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_Weather)) = value;
			}
		}

		// Token: 0x17004A43 RID: 19011
		// (get) Token: 0x0600E7D4 RID: 59348 RVA: 0x003CADC8 File Offset: 0x003C8FC8
		// (set) Token: 0x0600E7D5 RID: 59349 RVA: 0x0007C9AD File Offset: 0x0007ABAD
		public unsafe Dictionary<int, float> EconSaturations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_EconSaturations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_EconSaturations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A44 RID: 19012
		// (get) Token: 0x0600E7D6 RID: 59350 RVA: 0x003CADF8 File Offset: 0x003C8FF8
		// (set) Token: 0x0600E7D7 RID: 59351 RVA: 0x0007C9CC File Offset: 0x0007ABCC
		public unsafe Dictionary<int, float> PrevDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_PrevDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_PrevDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A45 RID: 19013
		// (get) Token: 0x0600E7D8 RID: 59352 RVA: 0x003CAE28 File Offset: 0x003C9028
		// (set) Token: 0x0600E7D9 RID: 59353 RVA: 0x0007C9EB File Offset: 0x0007ABEB
		public unsafe Dictionary<int, float> CurrDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_CurrDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_CurrDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A46 RID: 19014
		// (get) Token: 0x0600E7DA RID: 59354 RVA: 0x003CAE58 File Offset: 0x003C9058
		// (set) Token: 0x0600E7DB RID: 59355 RVA: 0x0007CA0A File Offset: 0x0007AC0A
		public unsafe Dictionary<Vector3V01, double> AnimalSpawnerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_AnimalSpawnerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_AnimalSpawnerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A47 RID: 19015
		// (get) Token: 0x0600E7DC RID: 59356 RVA: 0x003CAE88 File Offset: 0x003C9088
		// (set) Token: 0x0600E7DD RID: 59357 RVA: 0x0007CA29 File Offset: 0x0007AC29
		public unsafe Dictionary<string, float> LiquidSourceUnits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_LiquidSourceUnits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_LiquidSourceUnits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A48 RID: 19016
		// (get) Token: 0x0600E7DE RID: 59358 RVA: 0x003CAEB8 File Offset: 0x003C90B8
		// (set) Token: 0x0600E7DF RID: 59359 RVA: 0x0007CA48 File Offset: 0x0007AC48
		public unsafe Dictionary<Vector3V01, double> SpawnerTriggerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_SpawnerTriggerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_SpawnerTriggerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A49 RID: 19017
		// (get) Token: 0x0600E7E0 RID: 59360 RVA: 0x003CAEE8 File Offset: 0x003C90E8
		// (set) Token: 0x0600E7E1 RID: 59361 RVA: 0x0007CA67 File Offset: 0x0007AC67
		public unsafe Dictionary<string, GordoV01> Gordos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_Gordos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_Gordos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A4A RID: 19018
		// (get) Token: 0x0600E7E2 RID: 59362 RVA: 0x003CAF18 File Offset: 0x003C9118
		// (set) Token: 0x0600E7E3 RID: 59363 RVA: 0x0007CA86 File Offset: 0x0007AC86
		public unsafe Dictionary<Vector3V01, ResourceWaterV01> ResourceSpawnerWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_ResourceSpawnerWater);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, ResourceWaterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_ResourceSpawnerWater), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A4B RID: 19019
		// (get) Token: 0x0600E7E4 RID: 59364 RVA: 0x003CAF48 File Offset: 0x003C9148
		// (set) Token: 0x0600E7E5 RID: 59365 RVA: 0x0007CAA5 File Offset: 0x0007ACA5
		public unsafe List<PlacedGadgetV02> PlacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_PlacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PlacedGadgetV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_PlacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A4C RID: 19020
		// (get) Token: 0x0600E7E6 RID: 59366 RVA: 0x003CAF78 File Offset: 0x003C9178
		// (set) Token: 0x0600E7E7 RID: 59367 RVA: 0x0007CAC4 File Offset: 0x0007ACC4
		public unsafe Dictionary<string, TreasurePodV01> TreasurePods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_TreasurePods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_TreasurePods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A4D RID: 19021
		// (get) Token: 0x0600E7E8 RID: 59368 RVA: 0x003CAFA8 File Offset: 0x003C91A8
		// (set) Token: 0x0600E7E9 RID: 59369 RVA: 0x0007CAE3 File Offset: 0x0007ACE3
		public unsafe Dictionary<string, SwitchHandler.State> Switches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_Switches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SwitchHandler.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_Switches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A4E RID: 19022
		// (get) Token: 0x0600E7EA RID: 59370 RVA: 0x003CAFD8 File Offset: 0x003C91D8
		// (set) Token: 0x0600E7EB RID: 59371 RVA: 0x0007CB02 File Offset: 0x0007AD02
		public unsafe Dictionary<string, bool> PuzzleSlotsFilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_PuzzleSlotsFilled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_PuzzleSlotsFilled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A4F RID: 19023
		// (get) Token: 0x0600E7EC RID: 59372 RVA: 0x003CB008 File Offset: 0x003C9208
		// (set) Token: 0x0600E7ED RID: 59373 RVA: 0x0007CB21 File Offset: 0x0007AD21
		public unsafe Dictionary<string, bool> OccupiedPhaseSites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_OccupiedPhaseSites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_OccupiedPhaseSites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A50 RID: 19024
		// (get) Token: 0x0600E7EE RID: 59374 RVA: 0x003CB038 File Offset: 0x003C9238
		// (set) Token: 0x0600E7EF RID: 59375 RVA: 0x0007CB40 File Offset: 0x0007AD40
		public unsafe Dictionary<string, bool> InitialDynamicObjectSpawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_InitialDynamicObjectSpawned);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_InitialDynamicObjectSpawned), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A51 RID: 19025
		// (get) Token: 0x0600E7F0 RID: 59376 RVA: 0x003CB068 File Offset: 0x003C9268
		// (set) Token: 0x0600E7F1 RID: 59377 RVA: 0x0007CB5F File Offset: 0x0007AD5F
		public unsafe List<string> ActiveGingerPatches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_ActiveGingerPatches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_ActiveGingerPatches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A52 RID: 19026
		// (get) Token: 0x0600E7F2 RID: 59378 RVA: 0x003CB098 File Offset: 0x003C9298
		// (set) Token: 0x0600E7F3 RID: 59379 RVA: 0x0007CB7E File Offset: 0x0007AD7E
		public unsafe Dictionary<string, ResearchDroneV01> ResearchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_ResearchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_ResearchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A53 RID: 19027
		// (get) Token: 0x0600E7F4 RID: 59380 RVA: 0x003CB0C8 File Offset: 0x003C92C8
		// (set) Token: 0x0600E7F5 RID: 59381 RVA: 0x0007CB9D File Offset: 0x0007AD9D
		public unsafe Dictionary<string, ResourceNodeV01> ResourceNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_ResourceNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceNodeV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr_ResourceNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A54 RID: 19028
		// (get) Token: 0x0600E7F6 RID: 59382 RVA: 0x003CB0F8 File Offset: 0x003C92F8
		// (set) Token: 0x0600E7F7 RID: 59383 RVA: 0x0007CBBC File Offset: 0x0007ADBC
		public unsafe List<string> _legacyInitialObjects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr__legacyInitialObjects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV04.NativeFieldInfoPtr__legacyInitialObjects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009685 RID: 38533
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x04009686 RID: 38534
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeStart;

		// Token: 0x04009687 RID: 38535
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeFastForwarded;

		// Token: 0x04009688 RID: 38536
		private static readonly IntPtr NativeFieldInfoPtr_EconSeed;

		// Token: 0x04009689 RID: 38537
		private static readonly IntPtr NativeFieldInfoPtr_DailyOfferCreateTime;

		// Token: 0x0400968A RID: 38538
		private static readonly IntPtr NativeFieldInfoPtr_LastOfferRancherIds;

		// Token: 0x0400968B RID: 38539
		private static readonly IntPtr NativeFieldInfoPtr_PendingOfferRancherIds;

		// Token: 0x0400968C RID: 38540
		private static readonly IntPtr NativeFieldInfoPtr_WeatherUntil;

		// Token: 0x0400968D RID: 38541
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x0400968E RID: 38542
		private static readonly IntPtr NativeFieldInfoPtr_EconSaturations;

		// Token: 0x0400968F RID: 38543
		private static readonly IntPtr NativeFieldInfoPtr_PrevDayPlortValues;

		// Token: 0x04009690 RID: 38544
		private static readonly IntPtr NativeFieldInfoPtr_CurrDayPlortValues;

		// Token: 0x04009691 RID: 38545
		private static readonly IntPtr NativeFieldInfoPtr_AnimalSpawnerTimes;

		// Token: 0x04009692 RID: 38546
		private static readonly IntPtr NativeFieldInfoPtr_LiquidSourceUnits;

		// Token: 0x04009693 RID: 38547
		private static readonly IntPtr NativeFieldInfoPtr_SpawnerTriggerTimes;

		// Token: 0x04009694 RID: 38548
		private static readonly IntPtr NativeFieldInfoPtr_Gordos;

		// Token: 0x04009695 RID: 38549
		private static readonly IntPtr NativeFieldInfoPtr_ResourceSpawnerWater;

		// Token: 0x04009696 RID: 38550
		private static readonly IntPtr NativeFieldInfoPtr_PlacedGadgets;

		// Token: 0x04009697 RID: 38551
		private static readonly IntPtr NativeFieldInfoPtr_TreasurePods;

		// Token: 0x04009698 RID: 38552
		private static readonly IntPtr NativeFieldInfoPtr_Switches;

		// Token: 0x04009699 RID: 38553
		private static readonly IntPtr NativeFieldInfoPtr_PuzzleSlotsFilled;

		// Token: 0x0400969A RID: 38554
		private static readonly IntPtr NativeFieldInfoPtr_OccupiedPhaseSites;

		// Token: 0x0400969B RID: 38555
		private static readonly IntPtr NativeFieldInfoPtr_InitialDynamicObjectSpawned;

		// Token: 0x0400969C RID: 38556
		private static readonly IntPtr NativeFieldInfoPtr_ActiveGingerPatches;

		// Token: 0x0400969D RID: 38557
		private static readonly IntPtr NativeFieldInfoPtr_ResearchDrones;

		// Token: 0x0400969E RID: 38558
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodes;

		// Token: 0x0400969F RID: 38559
		private static readonly IntPtr NativeFieldInfoPtr__legacyInitialObjects;

		// Token: 0x040096A0 RID: 38560
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040096A1 RID: 38561
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040096A2 RID: 38562
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040096A3 RID: 38563
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WorldV03_0;

		// Token: 0x040096A4 RID: 38564
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040096A5 RID: 38565
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040096A6 RID: 38566
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WorldV04_BinaryReader_0;

		// Token: 0x040096A7 RID: 38567
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV04_WorldV04_0;

		// Token: 0x040096A8 RID: 38568
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV03_0;

		// Token: 0x040096A9 RID: 38569
		private static readonly IntPtr NativeMethodInfoPtr_get_LegacyInitialObjects_Public_get_List_1_String_0;

		// Token: 0x02001707 RID: 5895
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.WorldV04+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601882D RID: 100397 RVA: 0x005C0818 File Offset: 0x005BEA18
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldV04>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr);
				WorldV04.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9");
				WorldV04.__c.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_0");
				WorldV04.__c.NativeFieldInfoPtr___9__32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_1");
				WorldV04.__c.NativeFieldInfoPtr___9__32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_2");
				WorldV04.__c.NativeFieldInfoPtr___9__32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_3");
				WorldV04.__c.NativeFieldInfoPtr___9__32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_4");
				WorldV04.__c.NativeFieldInfoPtr___9__32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_5");
				WorldV04.__c.NativeFieldInfoPtr___9__32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_6");
				WorldV04.__c.NativeFieldInfoPtr___9__32_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_7");
				WorldV04.__c.NativeFieldInfoPtr___9__32_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_8");
				WorldV04.__c.NativeFieldInfoPtr___9__32_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_9");
				WorldV04.__c.NativeFieldInfoPtr___9__32_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_10");
				WorldV04.__c.NativeFieldInfoPtr___9__32_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_11");
				WorldV04.__c.NativeFieldInfoPtr___9__32_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_12");
				WorldV04.__c.NativeFieldInfoPtr___9__32_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_13");
				WorldV04.__c.NativeFieldInfoPtr___9__32_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_14");
				WorldV04.__c.NativeFieldInfoPtr___9__32_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_15");
				WorldV04.__c.NativeFieldInfoPtr___9__32_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_16");
				WorldV04.__c.NativeFieldInfoPtr___9__32_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_17");
				WorldV04.__c.NativeFieldInfoPtr___9__32_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_18");
				WorldV04.__c.NativeFieldInfoPtr___9__32_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_19");
				WorldV04.__c.NativeFieldInfoPtr___9__32_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_20");
				WorldV04.__c.NativeFieldInfoPtr___9__32_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_21");
				WorldV04.__c.NativeFieldInfoPtr___9__32_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_22");
				WorldV04.__c.NativeFieldInfoPtr___9__32_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_23");
				WorldV04.__c.NativeFieldInfoPtr___9__32_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_24");
				WorldV04.__c.NativeFieldInfoPtr___9__32_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_25");
				WorldV04.__c.NativeFieldInfoPtr___9__32_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_26");
				WorldV04.__c.NativeFieldInfoPtr___9__32_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_27");
				WorldV04.__c.NativeFieldInfoPtr___9__32_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_28");
				WorldV04.__c.NativeFieldInfoPtr___9__32_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_29");
				WorldV04.__c.NativeFieldInfoPtr___9__32_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_30");
				WorldV04.__c.NativeFieldInfoPtr___9__32_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_31");
				WorldV04.__c.NativeFieldInfoPtr___9__32_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_32");
				WorldV04.__c.NativeFieldInfoPtr___9__32_33 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__32_33");
				WorldV04.__c.NativeFieldInfoPtr___9__33_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_0");
				WorldV04.__c.NativeFieldInfoPtr___9__33_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_1");
				WorldV04.__c.NativeFieldInfoPtr___9__33_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_2");
				WorldV04.__c.NativeFieldInfoPtr___9__33_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_3");
				WorldV04.__c.NativeFieldInfoPtr___9__33_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_4");
				WorldV04.__c.NativeFieldInfoPtr___9__33_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_5");
				WorldV04.__c.NativeFieldInfoPtr___9__33_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_6");
				WorldV04.__c.NativeFieldInfoPtr___9__33_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_7");
				WorldV04.__c.NativeFieldInfoPtr___9__33_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_8");
				WorldV04.__c.NativeFieldInfoPtr___9__33_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_9");
				WorldV04.__c.NativeFieldInfoPtr___9__33_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_10");
				WorldV04.__c.NativeFieldInfoPtr___9__33_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_11");
				WorldV04.__c.NativeFieldInfoPtr___9__33_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_12");
				WorldV04.__c.NativeFieldInfoPtr___9__33_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_13");
				WorldV04.__c.NativeFieldInfoPtr___9__33_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_14");
				WorldV04.__c.NativeFieldInfoPtr___9__33_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_15");
				WorldV04.__c.NativeFieldInfoPtr___9__33_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_16");
				WorldV04.__c.NativeFieldInfoPtr___9__33_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_17");
				WorldV04.__c.NativeFieldInfoPtr___9__33_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_18");
				WorldV04.__c.NativeFieldInfoPtr___9__33_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_19");
				WorldV04.__c.NativeFieldInfoPtr___9__33_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_20");
				WorldV04.__c.NativeFieldInfoPtr___9__33_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_21");
				WorldV04.__c.NativeFieldInfoPtr___9__33_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_22");
				WorldV04.__c.NativeFieldInfoPtr___9__33_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_23");
				WorldV04.__c.NativeFieldInfoPtr___9__33_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_24");
				WorldV04.__c.NativeFieldInfoPtr___9__33_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_25");
				WorldV04.__c.NativeFieldInfoPtr___9__33_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_26");
				WorldV04.__c.NativeFieldInfoPtr___9__33_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_27");
				WorldV04.__c.NativeFieldInfoPtr___9__33_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_28");
				WorldV04.__c.NativeFieldInfoPtr___9__33_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_29");
				WorldV04.__c.NativeFieldInfoPtr___9__33_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_30");
				WorldV04.__c.NativeFieldInfoPtr___9__33_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_31");
				WorldV04.__c.NativeFieldInfoPtr___9__33_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__33_32");
				WorldV04.__c.NativeFieldInfoPtr___9__35_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_0");
				WorldV04.__c.NativeFieldInfoPtr___9__35_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_1");
				WorldV04.__c.NativeFieldInfoPtr___9__35_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_2");
				WorldV04.__c.NativeFieldInfoPtr___9__35_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_3");
				WorldV04.__c.NativeFieldInfoPtr___9__35_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_4");
				WorldV04.__c.NativeFieldInfoPtr___9__35_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_5");
				WorldV04.__c.NativeFieldInfoPtr___9__35_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_6");
				WorldV04.__c.NativeFieldInfoPtr___9__35_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_7");
				WorldV04.__c.NativeFieldInfoPtr___9__35_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_8");
				WorldV04.__c.NativeFieldInfoPtr___9__35_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_9");
				WorldV04.__c.NativeFieldInfoPtr___9__35_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_10");
				WorldV04.__c.NativeFieldInfoPtr___9__35_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_11");
				WorldV04.__c.NativeFieldInfoPtr___9__35_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_12");
				WorldV04.__c.NativeFieldInfoPtr___9__35_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, "<>9__35_13");
				WorldV04.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691378);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691379);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691380);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691381);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_3_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691382);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691383);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_5_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691384);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_6_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691385);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_7_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691386);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_8_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691387);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_9_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691388);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_10_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691389);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_11_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691390);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_12_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691391);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_13_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691392);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_14_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691393);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_15_Internal_GordoV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691394);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_16_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691395);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_17_Internal_ResourceWaterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691396);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_18_Internal_PlacedGadgetV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691397);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_19_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691398);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_20_Internal_TreasurePodV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691399);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_21_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691400);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_22_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691401);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_23_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691402);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_24_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691403);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_25_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691404);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_26_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691405);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_27_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691406);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_28_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691407);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_29_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691408);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_30_Internal_ResearchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691409);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_31_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691410);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_32_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691411);
				WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_33_Internal_ResourceNodeV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691412);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691413);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691414);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691415);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_3_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691416);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691417);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_5_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691418);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_6_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691419);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_7_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691420);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_8_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691421);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_9_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691422);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_10_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691423);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_11_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691424);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_12_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691425);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_13_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691426);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_14_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691427);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_15_Internal_Void_BinaryWriter_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691428);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_16_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691429);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_17_Internal_Void_BinaryWriter_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691430);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_18_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691431);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_19_Internal_Void_BinaryWriter_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691432);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_20_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691433);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_21_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691434);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_22_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691435);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_23_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691436);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_24_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691437);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_25_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691438);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_26_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691439);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_27_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691440);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_28_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691441);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_29_Internal_Void_BinaryWriter_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691442);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_30_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691443);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_31_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691444);
				WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_32_Internal_Void_BinaryWriter_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691445);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_0_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691446);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_1_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691447);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_2_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691448);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691449);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_4_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691450);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_5_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691451);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_6_Internal_Void_GordoV01_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691452);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_7_Internal_Void_ResourceWaterV01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691453);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_8_Internal_Void_TreasurePodV01_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691454);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_9_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691455);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_10_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691456);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_11_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691457);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_12_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691458);
				WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr, 100691459);
			}

			// Token: 0x0601882E RID: 100398 RVA: 0x005C1514 File Offset: 0x005BF714
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV04.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601882F RID: 100399 RVA: 0x005C1550 File Offset: 0x005BF750
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018830 RID: 100400 RVA: 0x005C1598 File Offset: 0x005BF798
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018831 RID: 100401 RVA: 0x005C15E0 File Offset: 0x005BF7E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__32_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018832 RID: 100402 RVA: 0x005C1630 File Offset: 0x005BF830
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__32_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_3_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018833 RID: 100403 RVA: 0x005C1680 File Offset: 0x005BF880
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__32_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018834 RID: 100404 RVA: 0x005C16D0 File Offset: 0x005BF8D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__32_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_5_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018835 RID: 100405 RVA: 0x005C1720 File Offset: 0x005BF920
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__32_6(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_6_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018836 RID: 100406 RVA: 0x005C1770 File Offset: 0x005BF970
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__32_7(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_7_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018837 RID: 100407 RVA: 0x005C17C0 File Offset: 0x005BF9C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__32_8(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_8_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018838 RID: 100408 RVA: 0x005C1810 File Offset: 0x005BFA10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__32_9(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_9_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018839 RID: 100409 RVA: 0x005C1860 File Offset: 0x005BFA60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_10(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_10_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601883A RID: 100410 RVA: 0x005C18A8 File Offset: 0x005BFAA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__32_11(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_11_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601883B RID: 100411 RVA: 0x005C18F8 File Offset: 0x005BFAF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__32_12(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_12_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x0601883C RID: 100412 RVA: 0x005C1948 File Offset: 0x005BFB48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__32_13(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_13_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601883D RID: 100413 RVA: 0x005C1998 File Offset: 0x005BFB98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_14(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_14_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601883E RID: 100414 RVA: 0x005C19E0 File Offset: 0x005BFBE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GordoV01 _LoadData_b__32_15(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_15_Internal_GordoV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoV01>(intPtr3) : null;
			}

			// Token: 0x0601883F RID: 100415 RVA: 0x005C1A30 File Offset: 0x005BFC30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__32_16(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_16_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018840 RID: 100416 RVA: 0x005C1A80 File Offset: 0x005BFC80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceWaterV01 _LoadData_b__32_17(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_17_Internal_ResourceWaterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceWaterV01>(intPtr3) : null;
			}

			// Token: 0x06018841 RID: 100417 RVA: 0x005C1AD0 File Offset: 0x005BFCD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293302, XrefRangeEnd = 293303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV02 _LoadData_b__32_18(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_18_Internal_PlacedGadgetV02_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV02>(intPtr3) : null;
			}

			// Token: 0x06018842 RID: 100418 RVA: 0x005C1B20 File Offset: 0x005BFD20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_19(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_19_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018843 RID: 100419 RVA: 0x005C1B68 File Offset: 0x005BFD68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreasurePodV01 _LoadData_b__32_20(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_20_Internal_TreasurePodV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodV01>(intPtr3) : null;
			}

			// Token: 0x06018844 RID: 100420 RVA: 0x005C1BB8 File Offset: 0x005BFDB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_21(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_21_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018845 RID: 100421 RVA: 0x005C1C00 File Offset: 0x005BFE00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SwitchHandler.State _LoadData_b__32_22(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_22_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018846 RID: 100422 RVA: 0x005C1C50 File Offset: 0x005BFE50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_23(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_23_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018847 RID: 100423 RVA: 0x005C1C98 File Offset: 0x005BFE98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__32_24(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_24_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018848 RID: 100424 RVA: 0x005C1CE8 File Offset: 0x005BFEE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_25(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_25_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018849 RID: 100425 RVA: 0x005C1D30 File Offset: 0x005BFF30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__32_26(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_26_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601884A RID: 100426 RVA: 0x005C1D80 File Offset: 0x005BFF80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_27(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_27_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601884B RID: 100427 RVA: 0x005C1DC8 File Offset: 0x005BFFC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__32_28(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_28_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601884C RID: 100428 RVA: 0x005C1E18 File Offset: 0x005C0018
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_29(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_29_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601884D RID: 100429 RVA: 0x005C1E60 File Offset: 0x005C0060
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResearchDroneV01 _LoadData_b__32_30(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_30_Internal_ResearchDroneV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneV01>(intPtr3) : null;
			}

			// Token: 0x0601884E RID: 100430 RVA: 0x005C1EB0 File Offset: 0x005C00B0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_31(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_31_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601884F RID: 100431 RVA: 0x005C1EF8 File Offset: 0x005C00F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__32_32(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_32_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018850 RID: 100432 RVA: 0x005C1F40 File Offset: 0x005C0140
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceNodeV01 _LoadData_b__32_33(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__LoadData_b__32_33_Internal_ResourceNodeV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr3) : null;
			}

			// Token: 0x06018851 RID: 100433 RVA: 0x005C1F90 File Offset: 0x005C0190
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__33_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018852 RID: 100434 RVA: 0x005C1FD8 File Offset: 0x005C01D8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__33_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018853 RID: 100435 RVA: 0x005C2020 File Offset: 0x005C0220
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018854 RID: 100436 RVA: 0x005C2070 File Offset: 0x005C0270
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_3(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_3_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018855 RID: 100437 RVA: 0x005C20C0 File Offset: 0x005C02C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_4(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018856 RID: 100438 RVA: 0x005C2110 File Offset: 0x005C0310
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_5(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_5_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018857 RID: 100439 RVA: 0x005C2160 File Offset: 0x005C0360
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_6(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_6_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018858 RID: 100440 RVA: 0x005C21B0 File Offset: 0x005C03B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_7(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_7_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018859 RID: 100441 RVA: 0x005C2200 File Offset: 0x005C0400
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_8(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_8_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601885A RID: 100442 RVA: 0x005C2254 File Offset: 0x005C0454
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_9(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_9_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601885B RID: 100443 RVA: 0x005C22A4 File Offset: 0x005C04A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_10(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_10_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601885C RID: 100444 RVA: 0x005C22F8 File Offset: 0x005C04F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_11(BinaryWriter w, float val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_11_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601885D RID: 100445 RVA: 0x005C2348 File Offset: 0x005C0548
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_12(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_12_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601885E RID: 100446 RVA: 0x005C239C File Offset: 0x005C059C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_13(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_13_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601885F RID: 100447 RVA: 0x005C23EC File Offset: 0x005C05EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_14(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_14_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018860 RID: 100448 RVA: 0x005C2440 File Offset: 0x005C0640
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_15(BinaryWriter w, GordoV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_15_Internal_Void_BinaryWriter_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018861 RID: 100449 RVA: 0x005C2494 File Offset: 0x005C0694
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_16(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_16_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018862 RID: 100450 RVA: 0x005C24E8 File Offset: 0x005C06E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_17(BinaryWriter w, ResourceWaterV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_17_Internal_Void_BinaryWriter_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018863 RID: 100451 RVA: 0x005C253C File Offset: 0x005C073C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_18(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_18_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018864 RID: 100452 RVA: 0x005C2590 File Offset: 0x005C0790
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_19(BinaryWriter w, TreasurePodV01 tp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_19_Internal_Void_BinaryWriter_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018865 RID: 100453 RVA: 0x005C25E4 File Offset: 0x005C07E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_20(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_20_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018866 RID: 100454 RVA: 0x005C2638 File Offset: 0x005C0838
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_21(BinaryWriter w, SwitchHandler.State val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_21_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018867 RID: 100455 RVA: 0x005C2688 File Offset: 0x005C0888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_22(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_22_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018868 RID: 100456 RVA: 0x005C26DC File Offset: 0x005C08DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_23(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_23_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018869 RID: 100457 RVA: 0x005C272C File Offset: 0x005C092C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_24(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_24_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601886A RID: 100458 RVA: 0x005C2780 File Offset: 0x005C0980
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_25(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_25_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601886B RID: 100459 RVA: 0x005C27D0 File Offset: 0x005C09D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_26(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_26_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601886C RID: 100460 RVA: 0x005C2824 File Offset: 0x005C0A24
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_27(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_27_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601886D RID: 100461 RVA: 0x005C2874 File Offset: 0x005C0A74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_28(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_28_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601886E RID: 100462 RVA: 0x005C28C8 File Offset: 0x005C0AC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_29(BinaryWriter w, ResearchDroneV01 drone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drone);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_29_Internal_Void_BinaryWriter_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601886F RID: 100463 RVA: 0x005C291C File Offset: 0x005C0B1C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__33_30(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_30_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018870 RID: 100464 RVA: 0x005C2964 File Offset: 0x005C0B64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_31(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_31_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018871 RID: 100465 RVA: 0x005C29B8 File Offset: 0x005C0BB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__33_32(BinaryWriter w, ResourceNodeV01 node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__WriteData_b__33_32_Internal_Void_BinaryWriter_ResourceNodeV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018872 RID: 100466 RVA: 0x005C2A0C File Offset: 0x005C0C0C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_0(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_0_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018873 RID: 100467 RVA: 0x005C2A58 File Offset: 0x005C0C58
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_1(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_1_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018874 RID: 100468 RVA: 0x005C2AA4 File Offset: 0x005C0CA4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_2(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_2_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018875 RID: 100469 RVA: 0x005C2AF0 File Offset: 0x005C0CF0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018876 RID: 100470 RVA: 0x005C2B3C File Offset: 0x005C0D3C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_4(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_4_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018877 RID: 100471 RVA: 0x005C2B88 File Offset: 0x005C0D88
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_5(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_5_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018878 RID: 100472 RVA: 0x005C2BD4 File Offset: 0x005C0DD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_6(GordoV01 e, GordoV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_6_Internal_Void_GordoV01_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018879 RID: 100473 RVA: 0x005C2C28 File Offset: 0x005C0E28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_7(ResourceWaterV01 e, ResourceWaterV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_7_Internal_Void_ResourceWaterV01_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601887A RID: 100474 RVA: 0x005C2C7C File Offset: 0x005C0E7C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_8(TreasurePodV01 e, TreasurePodV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_8_Internal_Void_TreasurePodV01_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601887B RID: 100475 RVA: 0x005C2CD0 File Offset: 0x005C0ED0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_9(SwitchHandler.State e, SwitchHandler.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_9_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601887C RID: 100476 RVA: 0x005C2D1C File Offset: 0x005C0F1C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_10(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_10_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601887D RID: 100477 RVA: 0x005C2D68 File Offset: 0x005C0F68
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_11(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_11_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601887E RID: 100478 RVA: 0x005C2DB4 File Offset: 0x005C0FB4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_12(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_12_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601887F RID: 100479 RVA: 0x005C2E00 File Offset: 0x005C1000
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__35_13(ResearchDroneV01 droneExpected, ResearchDroneV01 droneActual)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneExpected);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneActual);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV04.__c.NativeMethodInfoPtr__AssertAreEqual_b__35_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018880 RID: 100480 RVA: 0x000CE101 File Offset: 0x000CC301
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007D86 RID: 32134
			// (get) Token: 0x06018881 RID: 100481 RVA: 0x005C2E54 File Offset: 0x005C1054
			// (set) Token: 0x06018882 RID: 100482 RVA: 0x000CE10A File Offset: 0x000CC30A
			public unsafe static WorldV04.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV04.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D87 RID: 32135
			// (get) Token: 0x06018883 RID: 100483 RVA: 0x005C2E7C File Offset: 0x005C107C
			// (set) Token: 0x06018884 RID: 100484 RVA: 0x000CE11C File Offset: 0x000CC31C
			public unsafe static Func<string, string> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D88 RID: 32136
			// (get) Token: 0x06018885 RID: 100485 RVA: 0x005C2EA4 File Offset: 0x005C10A4
			// (set) Token: 0x06018886 RID: 100486 RVA: 0x000CE12E File Offset: 0x000CC32E
			public unsafe static Func<string, string> __9__32_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D89 RID: 32137
			// (get) Token: 0x06018887 RID: 100487 RVA: 0x005C2ECC File Offset: 0x005C10CC
			// (set) Token: 0x06018888 RID: 100488 RVA: 0x000CE140 File Offset: 0x000CC340
			public unsafe static Func<BinaryReader, int> __9__32_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D8A RID: 32138
			// (get) Token: 0x06018889 RID: 100489 RVA: 0x005C2EF4 File Offset: 0x005C10F4
			// (set) Token: 0x0601888A RID: 100490 RVA: 0x000CE152 File Offset: 0x000CC352
			public unsafe static Func<BinaryReader, float> __9__32_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D8B RID: 32139
			// (get) Token: 0x0601888B RID: 100491 RVA: 0x005C2F1C File Offset: 0x005C111C
			// (set) Token: 0x0601888C RID: 100492 RVA: 0x000CE164 File Offset: 0x000CC364
			public unsafe static Func<BinaryReader, int> __9__32_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D8C RID: 32140
			// (get) Token: 0x0601888D RID: 100493 RVA: 0x005C2F44 File Offset: 0x005C1144
			// (set) Token: 0x0601888E RID: 100494 RVA: 0x000CE176 File Offset: 0x000CC376
			public unsafe static Func<BinaryReader, float> __9__32_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D8D RID: 32141
			// (get) Token: 0x0601888F RID: 100495 RVA: 0x005C2F6C File Offset: 0x005C116C
			// (set) Token: 0x06018890 RID: 100496 RVA: 0x000CE188 File Offset: 0x000CC388
			public unsafe static Func<BinaryReader, int> __9__32_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D8E RID: 32142
			// (get) Token: 0x06018891 RID: 100497 RVA: 0x005C2F94 File Offset: 0x005C1194
			// (set) Token: 0x06018892 RID: 100498 RVA: 0x000CE19A File Offset: 0x000CC39A
			public unsafe static Func<BinaryReader, float> __9__32_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D8F RID: 32143
			// (get) Token: 0x06018893 RID: 100499 RVA: 0x005C2FBC File Offset: 0x005C11BC
			// (set) Token: 0x06018894 RID: 100500 RVA: 0x000CE1AC File Offset: 0x000CC3AC
			public unsafe static Func<BinaryReader, Vector3V01> __9__32_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D90 RID: 32144
			// (get) Token: 0x06018895 RID: 100501 RVA: 0x005C2FE4 File Offset: 0x005C11E4
			// (set) Token: 0x06018896 RID: 100502 RVA: 0x000CE1BE File Offset: 0x000CC3BE
			public unsafe static Func<BinaryReader, double> __9__32_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D91 RID: 32145
			// (get) Token: 0x06018897 RID: 100503 RVA: 0x005C300C File Offset: 0x005C120C
			// (set) Token: 0x06018898 RID: 100504 RVA: 0x000CE1D0 File Offset: 0x000CC3D0
			public unsafe static Func<BinaryReader, string> __9__32_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D92 RID: 32146
			// (get) Token: 0x06018899 RID: 100505 RVA: 0x005C3034 File Offset: 0x005C1234
			// (set) Token: 0x0601889A RID: 100506 RVA: 0x000CE1E2 File Offset: 0x000CC3E2
			public unsafe static Func<BinaryReader, float> __9__32_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D93 RID: 32147
			// (get) Token: 0x0601889B RID: 100507 RVA: 0x005C305C File Offset: 0x005C125C
			// (set) Token: 0x0601889C RID: 100508 RVA: 0x000CE1F4 File Offset: 0x000CC3F4
			public unsafe static Func<BinaryReader, Vector3V01> __9__32_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D94 RID: 32148
			// (get) Token: 0x0601889D RID: 100509 RVA: 0x005C3084 File Offset: 0x005C1284
			// (set) Token: 0x0601889E RID: 100510 RVA: 0x000CE206 File Offset: 0x000CC406
			public unsafe static Func<BinaryReader, double> __9__32_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D95 RID: 32149
			// (get) Token: 0x0601889F RID: 100511 RVA: 0x005C30AC File Offset: 0x005C12AC
			// (set) Token: 0x060188A0 RID: 100512 RVA: 0x000CE218 File Offset: 0x000CC418
			public unsafe static Func<BinaryReader, string> __9__32_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D96 RID: 32150
			// (get) Token: 0x060188A1 RID: 100513 RVA: 0x005C30D4 File Offset: 0x005C12D4
			// (set) Token: 0x060188A2 RID: 100514 RVA: 0x000CE22A File Offset: 0x000CC42A
			public unsafe static Func<BinaryReader, GordoV01> __9__32_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D97 RID: 32151
			// (get) Token: 0x060188A3 RID: 100515 RVA: 0x005C30FC File Offset: 0x005C12FC
			// (set) Token: 0x060188A4 RID: 100516 RVA: 0x000CE23C File Offset: 0x000CC43C
			public unsafe static Func<BinaryReader, Vector3V01> __9__32_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D98 RID: 32152
			// (get) Token: 0x060188A5 RID: 100517 RVA: 0x005C3124 File Offset: 0x005C1324
			// (set) Token: 0x060188A6 RID: 100518 RVA: 0x000CE24E File Offset: 0x000CC44E
			public unsafe static Func<BinaryReader, ResourceWaterV01> __9__32_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D99 RID: 32153
			// (get) Token: 0x060188A7 RID: 100519 RVA: 0x005C314C File Offset: 0x005C134C
			// (set) Token: 0x060188A8 RID: 100520 RVA: 0x000CE260 File Offset: 0x000CC460
			public unsafe static Func<BinaryReader, PlacedGadgetV02> __9__32_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PlacedGadgetV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D9A RID: 32154
			// (get) Token: 0x060188A9 RID: 100521 RVA: 0x005C3174 File Offset: 0x005C1374
			// (set) Token: 0x060188AA RID: 100522 RVA: 0x000CE272 File Offset: 0x000CC472
			public unsafe static Func<BinaryReader, string> __9__32_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D9B RID: 32155
			// (get) Token: 0x060188AB RID: 100523 RVA: 0x005C319C File Offset: 0x005C139C
			// (set) Token: 0x060188AC RID: 100524 RVA: 0x000CE284 File Offset: 0x000CC484
			public unsafe static Func<BinaryReader, TreasurePodV01> __9__32_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D9C RID: 32156
			// (get) Token: 0x060188AD RID: 100525 RVA: 0x005C31C4 File Offset: 0x005C13C4
			// (set) Token: 0x060188AE RID: 100526 RVA: 0x000CE296 File Offset: 0x000CC496
			public unsafe static Func<BinaryReader, string> __9__32_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D9D RID: 32157
			// (get) Token: 0x060188AF RID: 100527 RVA: 0x005C31EC File Offset: 0x005C13EC
			// (set) Token: 0x060188B0 RID: 100528 RVA: 0x000CE2A8 File Offset: 0x000CC4A8
			public unsafe static Func<BinaryReader, SwitchHandler.State> __9__32_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D9E RID: 32158
			// (get) Token: 0x060188B1 RID: 100529 RVA: 0x005C3214 File Offset: 0x005C1414
			// (set) Token: 0x060188B2 RID: 100530 RVA: 0x000CE2BA File Offset: 0x000CC4BA
			public unsafe static Func<BinaryReader, string> __9__32_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D9F RID: 32159
			// (get) Token: 0x060188B3 RID: 100531 RVA: 0x005C323C File Offset: 0x005C143C
			// (set) Token: 0x060188B4 RID: 100532 RVA: 0x000CE2CC File Offset: 0x000CC4CC
			public unsafe static Func<BinaryReader, bool> __9__32_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DA0 RID: 32160
			// (get) Token: 0x060188B5 RID: 100533 RVA: 0x005C3264 File Offset: 0x005C1464
			// (set) Token: 0x060188B6 RID: 100534 RVA: 0x000CE2DE File Offset: 0x000CC4DE
			public unsafe static Func<BinaryReader, string> __9__32_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DA1 RID: 32161
			// (get) Token: 0x060188B7 RID: 100535 RVA: 0x005C328C File Offset: 0x005C148C
			// (set) Token: 0x060188B8 RID: 100536 RVA: 0x000CE2F0 File Offset: 0x000CC4F0
			public unsafe static Func<BinaryReader, bool> __9__32_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DA2 RID: 32162
			// (get) Token: 0x060188B9 RID: 100537 RVA: 0x005C32B4 File Offset: 0x005C14B4
			// (set) Token: 0x060188BA RID: 100538 RVA: 0x000CE302 File Offset: 0x000CC502
			public unsafe static Func<BinaryReader, string> __9__32_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DA3 RID: 32163
			// (get) Token: 0x060188BB RID: 100539 RVA: 0x005C32DC File Offset: 0x005C14DC
			// (set) Token: 0x060188BC RID: 100540 RVA: 0x000CE314 File Offset: 0x000CC514
			public unsafe static Func<BinaryReader, bool> __9__32_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DA4 RID: 32164
			// (get) Token: 0x060188BD RID: 100541 RVA: 0x005C3304 File Offset: 0x005C1504
			// (set) Token: 0x060188BE RID: 100542 RVA: 0x000CE326 File Offset: 0x000CC526
			public unsafe static Func<BinaryReader, string> __9__32_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DA5 RID: 32165
			// (get) Token: 0x060188BF RID: 100543 RVA: 0x005C332C File Offset: 0x005C152C
			// (set) Token: 0x060188C0 RID: 100544 RVA: 0x000CE338 File Offset: 0x000CC538
			public unsafe static Func<BinaryReader, ResearchDroneV01> __9__32_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DA6 RID: 32166
			// (get) Token: 0x060188C1 RID: 100545 RVA: 0x005C3354 File Offset: 0x005C1554
			// (set) Token: 0x060188C2 RID: 100546 RVA: 0x000CE34A File Offset: 0x000CC54A
			public unsafe static Func<string, string> __9__32_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DA7 RID: 32167
			// (get) Token: 0x060188C3 RID: 100547 RVA: 0x005C337C File Offset: 0x005C157C
			// (set) Token: 0x060188C4 RID: 100548 RVA: 0x000CE35C File Offset: 0x000CC55C
			public unsafe static Func<BinaryReader, string> __9__32_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DA8 RID: 32168
			// (get) Token: 0x060188C5 RID: 100549 RVA: 0x005C33A4 File Offset: 0x005C15A4
			// (set) Token: 0x060188C6 RID: 100550 RVA: 0x000CE36E File Offset: 0x000CC56E
			public unsafe static Func<BinaryReader, ResourceNodeV01> __9__32_33
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__32_33, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__32_33, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DA9 RID: 32169
			// (get) Token: 0x060188C7 RID: 100551 RVA: 0x005C33CC File Offset: 0x005C15CC
			// (set) Token: 0x060188C8 RID: 100552 RVA: 0x000CE380 File Offset: 0x000CC580
			public unsafe static Func<string, string> __9__33_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DAA RID: 32170
			// (get) Token: 0x060188C9 RID: 100553 RVA: 0x005C33F4 File Offset: 0x005C15F4
			// (set) Token: 0x060188CA RID: 100554 RVA: 0x000CE392 File Offset: 0x000CC592
			public unsafe static Func<string, string> __9__33_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DAB RID: 32171
			// (get) Token: 0x060188CB RID: 100555 RVA: 0x005C341C File Offset: 0x005C161C
			// (set) Token: 0x060188CC RID: 100556 RVA: 0x000CE3A4 File Offset: 0x000CC5A4
			public unsafe static Action<BinaryWriter, int> __9__33_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DAC RID: 32172
			// (get) Token: 0x060188CD RID: 100557 RVA: 0x005C3444 File Offset: 0x005C1644
			// (set) Token: 0x060188CE RID: 100558 RVA: 0x000CE3B6 File Offset: 0x000CC5B6
			public unsafe static Action<BinaryWriter, float> __9__33_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DAD RID: 32173
			// (get) Token: 0x060188CF RID: 100559 RVA: 0x005C346C File Offset: 0x005C166C
			// (set) Token: 0x060188D0 RID: 100560 RVA: 0x000CE3C8 File Offset: 0x000CC5C8
			public unsafe static Action<BinaryWriter, int> __9__33_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DAE RID: 32174
			// (get) Token: 0x060188D1 RID: 100561 RVA: 0x005C3494 File Offset: 0x005C1694
			// (set) Token: 0x060188D2 RID: 100562 RVA: 0x000CE3DA File Offset: 0x000CC5DA
			public unsafe static Action<BinaryWriter, float> __9__33_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DAF RID: 32175
			// (get) Token: 0x060188D3 RID: 100563 RVA: 0x005C34BC File Offset: 0x005C16BC
			// (set) Token: 0x060188D4 RID: 100564 RVA: 0x000CE3EC File Offset: 0x000CC5EC
			public unsafe static Action<BinaryWriter, int> __9__33_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DB0 RID: 32176
			// (get) Token: 0x060188D5 RID: 100565 RVA: 0x005C34E4 File Offset: 0x005C16E4
			// (set) Token: 0x060188D6 RID: 100566 RVA: 0x000CE3FE File Offset: 0x000CC5FE
			public unsafe static Action<BinaryWriter, float> __9__33_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DB1 RID: 32177
			// (get) Token: 0x060188D7 RID: 100567 RVA: 0x005C350C File Offset: 0x005C170C
			// (set) Token: 0x060188D8 RID: 100568 RVA: 0x000CE410 File Offset: 0x000CC610
			public unsafe static Action<BinaryWriter, Vector3V01> __9__33_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DB2 RID: 32178
			// (get) Token: 0x060188D9 RID: 100569 RVA: 0x005C3534 File Offset: 0x005C1734
			// (set) Token: 0x060188DA RID: 100570 RVA: 0x000CE422 File Offset: 0x000CC622
			public unsafe static Action<BinaryWriter, double> __9__33_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DB3 RID: 32179
			// (get) Token: 0x060188DB RID: 100571 RVA: 0x005C355C File Offset: 0x005C175C
			// (set) Token: 0x060188DC RID: 100572 RVA: 0x000CE434 File Offset: 0x000CC634
			public unsafe static Action<BinaryWriter, string> __9__33_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DB4 RID: 32180
			// (get) Token: 0x060188DD RID: 100573 RVA: 0x005C3584 File Offset: 0x005C1784
			// (set) Token: 0x060188DE RID: 100574 RVA: 0x000CE446 File Offset: 0x000CC646
			public unsafe static Action<BinaryWriter, float> __9__33_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DB5 RID: 32181
			// (get) Token: 0x060188DF RID: 100575 RVA: 0x005C35AC File Offset: 0x005C17AC
			// (set) Token: 0x060188E0 RID: 100576 RVA: 0x000CE458 File Offset: 0x000CC658
			public unsafe static Action<BinaryWriter, Vector3V01> __9__33_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DB6 RID: 32182
			// (get) Token: 0x060188E1 RID: 100577 RVA: 0x005C35D4 File Offset: 0x005C17D4
			// (set) Token: 0x060188E2 RID: 100578 RVA: 0x000CE46A File Offset: 0x000CC66A
			public unsafe static Action<BinaryWriter, double> __9__33_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DB7 RID: 32183
			// (get) Token: 0x060188E3 RID: 100579 RVA: 0x005C35FC File Offset: 0x005C17FC
			// (set) Token: 0x060188E4 RID: 100580 RVA: 0x000CE47C File Offset: 0x000CC67C
			public unsafe static Action<BinaryWriter, string> __9__33_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DB8 RID: 32184
			// (get) Token: 0x060188E5 RID: 100581 RVA: 0x005C3624 File Offset: 0x005C1824
			// (set) Token: 0x060188E6 RID: 100582 RVA: 0x000CE48E File Offset: 0x000CC68E
			public unsafe static Action<BinaryWriter, GordoV01> __9__33_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DB9 RID: 32185
			// (get) Token: 0x060188E7 RID: 100583 RVA: 0x005C364C File Offset: 0x005C184C
			// (set) Token: 0x060188E8 RID: 100584 RVA: 0x000CE4A0 File Offset: 0x000CC6A0
			public unsafe static Action<BinaryWriter, Vector3V01> __9__33_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DBA RID: 32186
			// (get) Token: 0x060188E9 RID: 100585 RVA: 0x005C3674 File Offset: 0x005C1874
			// (set) Token: 0x060188EA RID: 100586 RVA: 0x000CE4B2 File Offset: 0x000CC6B2
			public unsafe static Action<BinaryWriter, ResourceWaterV01> __9__33_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DBB RID: 32187
			// (get) Token: 0x060188EB RID: 100587 RVA: 0x005C369C File Offset: 0x005C189C
			// (set) Token: 0x060188EC RID: 100588 RVA: 0x000CE4C4 File Offset: 0x000CC6C4
			public unsafe static Action<BinaryWriter, string> __9__33_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DBC RID: 32188
			// (get) Token: 0x060188ED RID: 100589 RVA: 0x005C36C4 File Offset: 0x005C18C4
			// (set) Token: 0x060188EE RID: 100590 RVA: 0x000CE4D6 File Offset: 0x000CC6D6
			public unsafe static Action<BinaryWriter, TreasurePodV01> __9__33_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DBD RID: 32189
			// (get) Token: 0x060188EF RID: 100591 RVA: 0x005C36EC File Offset: 0x005C18EC
			// (set) Token: 0x060188F0 RID: 100592 RVA: 0x000CE4E8 File Offset: 0x000CC6E8
			public unsafe static Action<BinaryWriter, string> __9__33_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DBE RID: 32190
			// (get) Token: 0x060188F1 RID: 100593 RVA: 0x005C3714 File Offset: 0x005C1914
			// (set) Token: 0x060188F2 RID: 100594 RVA: 0x000CE4FA File Offset: 0x000CC6FA
			public unsafe static Action<BinaryWriter, SwitchHandler.State> __9__33_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DBF RID: 32191
			// (get) Token: 0x060188F3 RID: 100595 RVA: 0x005C373C File Offset: 0x005C193C
			// (set) Token: 0x060188F4 RID: 100596 RVA: 0x000CE50C File Offset: 0x000CC70C
			public unsafe static Action<BinaryWriter, string> __9__33_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DC0 RID: 32192
			// (get) Token: 0x060188F5 RID: 100597 RVA: 0x005C3764 File Offset: 0x005C1964
			// (set) Token: 0x060188F6 RID: 100598 RVA: 0x000CE51E File Offset: 0x000CC71E
			public unsafe static Action<BinaryWriter, bool> __9__33_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DC1 RID: 32193
			// (get) Token: 0x060188F7 RID: 100599 RVA: 0x005C378C File Offset: 0x005C198C
			// (set) Token: 0x060188F8 RID: 100600 RVA: 0x000CE530 File Offset: 0x000CC730
			public unsafe static Action<BinaryWriter, string> __9__33_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DC2 RID: 32194
			// (get) Token: 0x060188F9 RID: 100601 RVA: 0x005C37B4 File Offset: 0x005C19B4
			// (set) Token: 0x060188FA RID: 100602 RVA: 0x000CE542 File Offset: 0x000CC742
			public unsafe static Action<BinaryWriter, bool> __9__33_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DC3 RID: 32195
			// (get) Token: 0x060188FB RID: 100603 RVA: 0x005C37DC File Offset: 0x005C19DC
			// (set) Token: 0x060188FC RID: 100604 RVA: 0x000CE554 File Offset: 0x000CC754
			public unsafe static Action<BinaryWriter, string> __9__33_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DC4 RID: 32196
			// (get) Token: 0x060188FD RID: 100605 RVA: 0x005C3804 File Offset: 0x005C1A04
			// (set) Token: 0x060188FE RID: 100606 RVA: 0x000CE566 File Offset: 0x000CC766
			public unsafe static Action<BinaryWriter, bool> __9__33_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DC5 RID: 32197
			// (get) Token: 0x060188FF RID: 100607 RVA: 0x005C382C File Offset: 0x005C1A2C
			// (set) Token: 0x06018900 RID: 100608 RVA: 0x000CE578 File Offset: 0x000CC778
			public unsafe static Action<BinaryWriter, string> __9__33_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DC6 RID: 32198
			// (get) Token: 0x06018901 RID: 100609 RVA: 0x005C3854 File Offset: 0x005C1A54
			// (set) Token: 0x06018902 RID: 100610 RVA: 0x000CE58A File Offset: 0x000CC78A
			public unsafe static Action<BinaryWriter, ResearchDroneV01> __9__33_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DC7 RID: 32199
			// (get) Token: 0x06018903 RID: 100611 RVA: 0x005C387C File Offset: 0x005C1A7C
			// (set) Token: 0x06018904 RID: 100612 RVA: 0x000CE59C File Offset: 0x000CC79C
			public unsafe static Func<string, string> __9__33_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DC8 RID: 32200
			// (get) Token: 0x06018905 RID: 100613 RVA: 0x005C38A4 File Offset: 0x005C1AA4
			// (set) Token: 0x06018906 RID: 100614 RVA: 0x000CE5AE File Offset: 0x000CC7AE
			public unsafe static Action<BinaryWriter, string> __9__33_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DC9 RID: 32201
			// (get) Token: 0x06018907 RID: 100615 RVA: 0x005C38CC File Offset: 0x005C1ACC
			// (set) Token: 0x06018908 RID: 100616 RVA: 0x000CE5C0 File Offset: 0x000CC7C0
			public unsafe static Action<BinaryWriter, ResourceNodeV01> __9__33_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__33_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__33_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DCA RID: 32202
			// (get) Token: 0x06018909 RID: 100617 RVA: 0x005C38F4 File Offset: 0x005C1AF4
			// (set) Token: 0x0601890A RID: 100618 RVA: 0x000CE5D2 File Offset: 0x000CC7D2
			public unsafe static Action<float, float> __9__35_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DCB RID: 32203
			// (get) Token: 0x0601890B RID: 100619 RVA: 0x005C391C File Offset: 0x005C1B1C
			// (set) Token: 0x0601890C RID: 100620 RVA: 0x000CE5E4 File Offset: 0x000CC7E4
			public unsafe static Action<float, float> __9__35_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DCC RID: 32204
			// (get) Token: 0x0601890D RID: 100621 RVA: 0x005C3944 File Offset: 0x005C1B44
			// (set) Token: 0x0601890E RID: 100622 RVA: 0x000CE5F6 File Offset: 0x000CC7F6
			public unsafe static Action<float, float> __9__35_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DCD RID: 32205
			// (get) Token: 0x0601890F RID: 100623 RVA: 0x005C396C File Offset: 0x005C1B6C
			// (set) Token: 0x06018910 RID: 100624 RVA: 0x000CE608 File Offset: 0x000CC808
			public unsafe static Action<double, double> __9__35_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DCE RID: 32206
			// (get) Token: 0x06018911 RID: 100625 RVA: 0x005C3994 File Offset: 0x005C1B94
			// (set) Token: 0x06018912 RID: 100626 RVA: 0x000CE61A File Offset: 0x000CC81A
			public unsafe static Action<float, float> __9__35_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DCF RID: 32207
			// (get) Token: 0x06018913 RID: 100627 RVA: 0x005C39BC File Offset: 0x005C1BBC
			// (set) Token: 0x06018914 RID: 100628 RVA: 0x000CE62C File Offset: 0x000CC82C
			public unsafe static Action<double, double> __9__35_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DD0 RID: 32208
			// (get) Token: 0x06018915 RID: 100629 RVA: 0x005C39E4 File Offset: 0x005C1BE4
			// (set) Token: 0x06018916 RID: 100630 RVA: 0x000CE63E File Offset: 0x000CC83E
			public unsafe static Action<GordoV01, GordoV01> __9__35_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GordoV01, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DD1 RID: 32209
			// (get) Token: 0x06018917 RID: 100631 RVA: 0x005C3A0C File Offset: 0x005C1C0C
			// (set) Token: 0x06018918 RID: 100632 RVA: 0x000CE650 File Offset: 0x000CC850
			public unsafe static Action<ResourceWaterV01, ResourceWaterV01> __9__35_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResourceWaterV01, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DD2 RID: 32210
			// (get) Token: 0x06018919 RID: 100633 RVA: 0x005C3A34 File Offset: 0x005C1C34
			// (set) Token: 0x0601891A RID: 100634 RVA: 0x000CE662 File Offset: 0x000CC862
			public unsafe static Action<TreasurePodV01, TreasurePodV01> __9__35_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TreasurePodV01, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DD3 RID: 32211
			// (get) Token: 0x0601891B RID: 100635 RVA: 0x005C3A5C File Offset: 0x005C1C5C
			// (set) Token: 0x0601891C RID: 100636 RVA: 0x000CE674 File Offset: 0x000CC874
			public unsafe static Action<SwitchHandler.State, SwitchHandler.State> __9__35_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<SwitchHandler.State, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DD4 RID: 32212
			// (get) Token: 0x0601891D RID: 100637 RVA: 0x005C3A84 File Offset: 0x005C1C84
			// (set) Token: 0x0601891E RID: 100638 RVA: 0x000CE686 File Offset: 0x000CC886
			public unsafe static Action<bool, bool> __9__35_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DD5 RID: 32213
			// (get) Token: 0x0601891F RID: 100639 RVA: 0x005C3AAC File Offset: 0x005C1CAC
			// (set) Token: 0x06018920 RID: 100640 RVA: 0x000CE698 File Offset: 0x000CC898
			public unsafe static Action<bool, bool> __9__35_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DD6 RID: 32214
			// (get) Token: 0x06018921 RID: 100641 RVA: 0x005C3AD4 File Offset: 0x005C1CD4
			// (set) Token: 0x06018922 RID: 100642 RVA: 0x000CE6AA File Offset: 0x000CC8AA
			public unsafe static Action<bool, bool> __9__35_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007DD7 RID: 32215
			// (get) Token: 0x06018923 RID: 100643 RVA: 0x005C3AFC File Offset: 0x005C1CFC
			// (set) Token: 0x06018924 RID: 100644 RVA: 0x000CE6BC File Offset: 0x000CC8BC
			public unsafe static Action<ResearchDroneV01, ResearchDroneV01> __9__35_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV04.__c.NativeFieldInfoPtr___9__35_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneV01, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV04.__c.NativeFieldInfoPtr___9__35_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FD95 RID: 64917
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FD96 RID: 64918
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x0400FD97 RID: 64919
			private static readonly IntPtr NativeFieldInfoPtr___9__32_1;

			// Token: 0x0400FD98 RID: 64920
			private static readonly IntPtr NativeFieldInfoPtr___9__32_2;

			// Token: 0x0400FD99 RID: 64921
			private static readonly IntPtr NativeFieldInfoPtr___9__32_3;

			// Token: 0x0400FD9A RID: 64922
			private static readonly IntPtr NativeFieldInfoPtr___9__32_4;

			// Token: 0x0400FD9B RID: 64923
			private static readonly IntPtr NativeFieldInfoPtr___9__32_5;

			// Token: 0x0400FD9C RID: 64924
			private static readonly IntPtr NativeFieldInfoPtr___9__32_6;

			// Token: 0x0400FD9D RID: 64925
			private static readonly IntPtr NativeFieldInfoPtr___9__32_7;

			// Token: 0x0400FD9E RID: 64926
			private static readonly IntPtr NativeFieldInfoPtr___9__32_8;

			// Token: 0x0400FD9F RID: 64927
			private static readonly IntPtr NativeFieldInfoPtr___9__32_9;

			// Token: 0x0400FDA0 RID: 64928
			private static readonly IntPtr NativeFieldInfoPtr___9__32_10;

			// Token: 0x0400FDA1 RID: 64929
			private static readonly IntPtr NativeFieldInfoPtr___9__32_11;

			// Token: 0x0400FDA2 RID: 64930
			private static readonly IntPtr NativeFieldInfoPtr___9__32_12;

			// Token: 0x0400FDA3 RID: 64931
			private static readonly IntPtr NativeFieldInfoPtr___9__32_13;

			// Token: 0x0400FDA4 RID: 64932
			private static readonly IntPtr NativeFieldInfoPtr___9__32_14;

			// Token: 0x0400FDA5 RID: 64933
			private static readonly IntPtr NativeFieldInfoPtr___9__32_15;

			// Token: 0x0400FDA6 RID: 64934
			private static readonly IntPtr NativeFieldInfoPtr___9__32_16;

			// Token: 0x0400FDA7 RID: 64935
			private static readonly IntPtr NativeFieldInfoPtr___9__32_17;

			// Token: 0x0400FDA8 RID: 64936
			private static readonly IntPtr NativeFieldInfoPtr___9__32_18;

			// Token: 0x0400FDA9 RID: 64937
			private static readonly IntPtr NativeFieldInfoPtr___9__32_19;

			// Token: 0x0400FDAA RID: 64938
			private static readonly IntPtr NativeFieldInfoPtr___9__32_20;

			// Token: 0x0400FDAB RID: 64939
			private static readonly IntPtr NativeFieldInfoPtr___9__32_21;

			// Token: 0x0400FDAC RID: 64940
			private static readonly IntPtr NativeFieldInfoPtr___9__32_22;

			// Token: 0x0400FDAD RID: 64941
			private static readonly IntPtr NativeFieldInfoPtr___9__32_23;

			// Token: 0x0400FDAE RID: 64942
			private static readonly IntPtr NativeFieldInfoPtr___9__32_24;

			// Token: 0x0400FDAF RID: 64943
			private static readonly IntPtr NativeFieldInfoPtr___9__32_25;

			// Token: 0x0400FDB0 RID: 64944
			private static readonly IntPtr NativeFieldInfoPtr___9__32_26;

			// Token: 0x0400FDB1 RID: 64945
			private static readonly IntPtr NativeFieldInfoPtr___9__32_27;

			// Token: 0x0400FDB2 RID: 64946
			private static readonly IntPtr NativeFieldInfoPtr___9__32_28;

			// Token: 0x0400FDB3 RID: 64947
			private static readonly IntPtr NativeFieldInfoPtr___9__32_29;

			// Token: 0x0400FDB4 RID: 64948
			private static readonly IntPtr NativeFieldInfoPtr___9__32_30;

			// Token: 0x0400FDB5 RID: 64949
			private static readonly IntPtr NativeFieldInfoPtr___9__32_31;

			// Token: 0x0400FDB6 RID: 64950
			private static readonly IntPtr NativeFieldInfoPtr___9__32_32;

			// Token: 0x0400FDB7 RID: 64951
			private static readonly IntPtr NativeFieldInfoPtr___9__32_33;

			// Token: 0x0400FDB8 RID: 64952
			private static readonly IntPtr NativeFieldInfoPtr___9__33_0;

			// Token: 0x0400FDB9 RID: 64953
			private static readonly IntPtr NativeFieldInfoPtr___9__33_1;

			// Token: 0x0400FDBA RID: 64954
			private static readonly IntPtr NativeFieldInfoPtr___9__33_2;

			// Token: 0x0400FDBB RID: 64955
			private static readonly IntPtr NativeFieldInfoPtr___9__33_3;

			// Token: 0x0400FDBC RID: 64956
			private static readonly IntPtr NativeFieldInfoPtr___9__33_4;

			// Token: 0x0400FDBD RID: 64957
			private static readonly IntPtr NativeFieldInfoPtr___9__33_5;

			// Token: 0x0400FDBE RID: 64958
			private static readonly IntPtr NativeFieldInfoPtr___9__33_6;

			// Token: 0x0400FDBF RID: 64959
			private static readonly IntPtr NativeFieldInfoPtr___9__33_7;

			// Token: 0x0400FDC0 RID: 64960
			private static readonly IntPtr NativeFieldInfoPtr___9__33_8;

			// Token: 0x0400FDC1 RID: 64961
			private static readonly IntPtr NativeFieldInfoPtr___9__33_9;

			// Token: 0x0400FDC2 RID: 64962
			private static readonly IntPtr NativeFieldInfoPtr___9__33_10;

			// Token: 0x0400FDC3 RID: 64963
			private static readonly IntPtr NativeFieldInfoPtr___9__33_11;

			// Token: 0x0400FDC4 RID: 64964
			private static readonly IntPtr NativeFieldInfoPtr___9__33_12;

			// Token: 0x0400FDC5 RID: 64965
			private static readonly IntPtr NativeFieldInfoPtr___9__33_13;

			// Token: 0x0400FDC6 RID: 64966
			private static readonly IntPtr NativeFieldInfoPtr___9__33_14;

			// Token: 0x0400FDC7 RID: 64967
			private static readonly IntPtr NativeFieldInfoPtr___9__33_15;

			// Token: 0x0400FDC8 RID: 64968
			private static readonly IntPtr NativeFieldInfoPtr___9__33_16;

			// Token: 0x0400FDC9 RID: 64969
			private static readonly IntPtr NativeFieldInfoPtr___9__33_17;

			// Token: 0x0400FDCA RID: 64970
			private static readonly IntPtr NativeFieldInfoPtr___9__33_18;

			// Token: 0x0400FDCB RID: 64971
			private static readonly IntPtr NativeFieldInfoPtr___9__33_19;

			// Token: 0x0400FDCC RID: 64972
			private static readonly IntPtr NativeFieldInfoPtr___9__33_20;

			// Token: 0x0400FDCD RID: 64973
			private static readonly IntPtr NativeFieldInfoPtr___9__33_21;

			// Token: 0x0400FDCE RID: 64974
			private static readonly IntPtr NativeFieldInfoPtr___9__33_22;

			// Token: 0x0400FDCF RID: 64975
			private static readonly IntPtr NativeFieldInfoPtr___9__33_23;

			// Token: 0x0400FDD0 RID: 64976
			private static readonly IntPtr NativeFieldInfoPtr___9__33_24;

			// Token: 0x0400FDD1 RID: 64977
			private static readonly IntPtr NativeFieldInfoPtr___9__33_25;

			// Token: 0x0400FDD2 RID: 64978
			private static readonly IntPtr NativeFieldInfoPtr___9__33_26;

			// Token: 0x0400FDD3 RID: 64979
			private static readonly IntPtr NativeFieldInfoPtr___9__33_27;

			// Token: 0x0400FDD4 RID: 64980
			private static readonly IntPtr NativeFieldInfoPtr___9__33_28;

			// Token: 0x0400FDD5 RID: 64981
			private static readonly IntPtr NativeFieldInfoPtr___9__33_29;

			// Token: 0x0400FDD6 RID: 64982
			private static readonly IntPtr NativeFieldInfoPtr___9__33_30;

			// Token: 0x0400FDD7 RID: 64983
			private static readonly IntPtr NativeFieldInfoPtr___9__33_31;

			// Token: 0x0400FDD8 RID: 64984
			private static readonly IntPtr NativeFieldInfoPtr___9__33_32;

			// Token: 0x0400FDD9 RID: 64985
			private static readonly IntPtr NativeFieldInfoPtr___9__35_0;

			// Token: 0x0400FDDA RID: 64986
			private static readonly IntPtr NativeFieldInfoPtr___9__35_1;

			// Token: 0x0400FDDB RID: 64987
			private static readonly IntPtr NativeFieldInfoPtr___9__35_2;

			// Token: 0x0400FDDC RID: 64988
			private static readonly IntPtr NativeFieldInfoPtr___9__35_3;

			// Token: 0x0400FDDD RID: 64989
			private static readonly IntPtr NativeFieldInfoPtr___9__35_4;

			// Token: 0x0400FDDE RID: 64990
			private static readonly IntPtr NativeFieldInfoPtr___9__35_5;

			// Token: 0x0400FDDF RID: 64991
			private static readonly IntPtr NativeFieldInfoPtr___9__35_6;

			// Token: 0x0400FDE0 RID: 64992
			private static readonly IntPtr NativeFieldInfoPtr___9__35_7;

			// Token: 0x0400FDE1 RID: 64993
			private static readonly IntPtr NativeFieldInfoPtr___9__35_8;

			// Token: 0x0400FDE2 RID: 64994
			private static readonly IntPtr NativeFieldInfoPtr___9__35_9;

			// Token: 0x0400FDE3 RID: 64995
			private static readonly IntPtr NativeFieldInfoPtr___9__35_10;

			// Token: 0x0400FDE4 RID: 64996
			private static readonly IntPtr NativeFieldInfoPtr___9__35_11;

			// Token: 0x0400FDE5 RID: 64997
			private static readonly IntPtr NativeFieldInfoPtr___9__35_12;

			// Token: 0x0400FDE6 RID: 64998
			private static readonly IntPtr NativeFieldInfoPtr___9__35_13;

			// Token: 0x0400FDE7 RID: 64999
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FDE8 RID: 65000
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_0_Internal_String_String_0;

			// Token: 0x0400FDE9 RID: 65001
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_1_Internal_String_String_0;

			// Token: 0x0400FDEA RID: 65002
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FDEB RID: 65003
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_3_Internal_Single_BinaryReader_0;

			// Token: 0x0400FDEC RID: 65004
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FDED RID: 65005
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_5_Internal_Single_BinaryReader_0;

			// Token: 0x0400FDEE RID: 65006
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_6_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FDEF RID: 65007
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_7_Internal_Single_BinaryReader_0;

			// Token: 0x0400FDF0 RID: 65008
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_8_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FDF1 RID: 65009
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_9_Internal_Double_BinaryReader_0;

			// Token: 0x0400FDF2 RID: 65010
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_10_Internal_String_BinaryReader_0;

			// Token: 0x0400FDF3 RID: 65011
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_11_Internal_Single_BinaryReader_0;

			// Token: 0x0400FDF4 RID: 65012
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_12_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FDF5 RID: 65013
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_13_Internal_Double_BinaryReader_0;

			// Token: 0x0400FDF6 RID: 65014
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_14_Internal_String_BinaryReader_0;

			// Token: 0x0400FDF7 RID: 65015
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_15_Internal_GordoV01_BinaryReader_0;

			// Token: 0x0400FDF8 RID: 65016
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_16_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FDF9 RID: 65017
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_17_Internal_ResourceWaterV01_BinaryReader_0;

			// Token: 0x0400FDFA RID: 65018
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_18_Internal_PlacedGadgetV02_BinaryReader_0;

			// Token: 0x0400FDFB RID: 65019
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_19_Internal_String_BinaryReader_0;

			// Token: 0x0400FDFC RID: 65020
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_20_Internal_TreasurePodV01_BinaryReader_0;

			// Token: 0x0400FDFD RID: 65021
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_21_Internal_String_BinaryReader_0;

			// Token: 0x0400FDFE RID: 65022
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_22_Internal_State_BinaryReader_0;

			// Token: 0x0400FDFF RID: 65023
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_23_Internal_String_BinaryReader_0;

			// Token: 0x0400FE00 RID: 65024
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_24_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FE01 RID: 65025
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_25_Internal_String_BinaryReader_0;

			// Token: 0x0400FE02 RID: 65026
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_26_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FE03 RID: 65027
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_27_Internal_String_BinaryReader_0;

			// Token: 0x0400FE04 RID: 65028
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_28_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FE05 RID: 65029
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_29_Internal_String_BinaryReader_0;

			// Token: 0x0400FE06 RID: 65030
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_30_Internal_ResearchDroneV01_BinaryReader_0;

			// Token: 0x0400FE07 RID: 65031
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_31_Internal_String_String_0;

			// Token: 0x0400FE08 RID: 65032
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_32_Internal_String_BinaryReader_0;

			// Token: 0x0400FE09 RID: 65033
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__32_33_Internal_ResourceNodeV01_BinaryReader_0;

			// Token: 0x0400FE0A RID: 65034
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_0_Internal_String_String_0;

			// Token: 0x0400FE0B RID: 65035
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_1_Internal_String_String_0;

			// Token: 0x0400FE0C RID: 65036
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FE0D RID: 65037
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_3_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FE0E RID: 65038
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FE0F RID: 65039
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_5_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FE10 RID: 65040
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_6_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FE11 RID: 65041
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_7_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FE12 RID: 65042
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_8_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FE13 RID: 65043
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_9_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FE14 RID: 65044
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_10_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FE15 RID: 65045
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_11_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FE16 RID: 65046
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_12_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FE17 RID: 65047
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_13_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FE18 RID: 65048
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_14_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FE19 RID: 65049
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_15_Internal_Void_BinaryWriter_GordoV01_0;

			// Token: 0x0400FE1A RID: 65050
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_16_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FE1B RID: 65051
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_17_Internal_Void_BinaryWriter_ResourceWaterV01_0;

			// Token: 0x0400FE1C RID: 65052
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_18_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FE1D RID: 65053
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_19_Internal_Void_BinaryWriter_TreasurePodV01_0;

			// Token: 0x0400FE1E RID: 65054
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_20_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FE1F RID: 65055
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_21_Internal_Void_BinaryWriter_State_0;

			// Token: 0x0400FE20 RID: 65056
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_22_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FE21 RID: 65057
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_23_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FE22 RID: 65058
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_24_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FE23 RID: 65059
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_25_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FE24 RID: 65060
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_26_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FE25 RID: 65061
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_27_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FE26 RID: 65062
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_28_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FE27 RID: 65063
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_29_Internal_Void_BinaryWriter_ResearchDroneV01_0;

			// Token: 0x0400FE28 RID: 65064
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_30_Internal_String_String_0;

			// Token: 0x0400FE29 RID: 65065
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_31_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FE2A RID: 65066
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__33_32_Internal_Void_BinaryWriter_ResourceNodeV01_0;

			// Token: 0x0400FE2B RID: 65067
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_0_Internal_Void_Single_Single_0;

			// Token: 0x0400FE2C RID: 65068
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_1_Internal_Void_Single_Single_0;

			// Token: 0x0400FE2D RID: 65069
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_2_Internal_Void_Single_Single_0;

			// Token: 0x0400FE2E RID: 65070
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_3_Internal_Void_Double_Double_0;

			// Token: 0x0400FE2F RID: 65071
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_4_Internal_Void_Single_Single_0;

			// Token: 0x0400FE30 RID: 65072
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_5_Internal_Void_Double_Double_0;

			// Token: 0x0400FE31 RID: 65073
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_6_Internal_Void_GordoV01_GordoV01_0;

			// Token: 0x0400FE32 RID: 65074
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_7_Internal_Void_ResourceWaterV01_ResourceWaterV01_0;

			// Token: 0x0400FE33 RID: 65075
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_8_Internal_Void_TreasurePodV01_TreasurePodV01_0;

			// Token: 0x0400FE34 RID: 65076
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_9_Internal_Void_State_State_0;

			// Token: 0x0400FE35 RID: 65077
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_10_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FE36 RID: 65078
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_11_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FE37 RID: 65079
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_12_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FE38 RID: 65080
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__35_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0;
		}
	}
}
