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
	// Token: 0x02000B01 RID: 2817
	public class WorldV03 : VersionedPersistedDataSet<WorldV02>
	{
		// Token: 0x0600E779 RID: 59257 RVA: 0x003C9C8C File Offset: 0x003C7E8C
		// Note: this type is marked as 'beforefieldinit'.
		static WorldV03()
		{
			Il2CppClassPointerStore<WorldV03>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WorldV03");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV03>.NativeClassPtr);
			WorldV03.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "WorldTime");
			WorldV03.NativeFieldInfoPtr_WorldTimeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "WorldTimeStart");
			WorldV03.NativeFieldInfoPtr_WorldTimeFastForwarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "WorldTimeFastForwarded");
			WorldV03.NativeFieldInfoPtr_EconSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "EconSeed");
			WorldV03.NativeFieldInfoPtr_DailyOfferCreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "DailyOfferCreateTime");
			WorldV03.NativeFieldInfoPtr_LastOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "LastOfferRancherIds");
			WorldV03.NativeFieldInfoPtr_PendingOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "PendingOfferRancherIds");
			WorldV03.NativeFieldInfoPtr_WeatherUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "WeatherUntil");
			WorldV03.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "Weather");
			WorldV03.NativeFieldInfoPtr_EconSaturations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "EconSaturations");
			WorldV03.NativeFieldInfoPtr_PrevDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "PrevDayPlortValues");
			WorldV03.NativeFieldInfoPtr_CurrDayPlortValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "CurrDayPlortValues");
			WorldV03.NativeFieldInfoPtr_AnimalSpawnerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "AnimalSpawnerTimes");
			WorldV03.NativeFieldInfoPtr_LiquidSourceUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "LiquidSourceUnits");
			WorldV03.NativeFieldInfoPtr_SpawnerTriggerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "SpawnerTriggerTimes");
			WorldV03.NativeFieldInfoPtr_Gordos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "Gordos");
			WorldV03.NativeFieldInfoPtr_ResourceSpawnerWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "ResourceSpawnerWater");
			WorldV03.NativeFieldInfoPtr_PlacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "PlacedGadgets");
			WorldV03.NativeFieldInfoPtr_TreasurePods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "TreasurePods");
			WorldV03.NativeFieldInfoPtr_Switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "Switches");
			WorldV03.NativeFieldInfoPtr_PuzzleSlotsFilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "PuzzleSlotsFilled");
			WorldV03.NativeFieldInfoPtr_OccupiedPhaseSites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "OccupiedPhaseSites");
			WorldV03.NativeFieldInfoPtr_ActiveGingerPatches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "ActiveGingerPatches");
			WorldV03.NativeFieldInfoPtr_ResearchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "ResearchDrones");
			WorldV03.NativeFieldInfoPtr_ResourceNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "ResourceNodes");
			WorldV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, 100691276);
			WorldV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, 100691277);
			WorldV03.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, 100691278);
			WorldV03.NativeMethodInfoPtr__ctor_Public_Void_WorldV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, 100691279);
			WorldV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, 100691280);
			WorldV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, 100691281);
			WorldV03.NativeMethodInfoPtr_Load_Public_Static_WorldV03_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, 100691282);
			WorldV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV03_WorldV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, 100691283);
			WorldV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, 100691284);
		}

		// Token: 0x17004A38 RID: 19000
		// (get) Token: 0x0600E77A RID: 59258 RVA: 0x003C9F64 File Offset: 0x003C8164
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291980, XrefRangeEnd = 291982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004A39 RID: 19001
		// (get) Token: 0x0600E77B RID: 59259 RVA: 0x003C9FA8 File Offset: 0x003C81A8
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E77C RID: 59260 RVA: 0x003C9FF0 File Offset: 0x003C81F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 291985, RefRangeEnd = 291986, XrefRangeStart = 291982, XrefRangeEnd = 291985, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV03() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV03>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E77D RID: 59261 RVA: 0x003CA02C File Offset: 0x003C822C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 291989, RefRangeEnd = 291990, XrefRangeStart = 291986, XrefRangeEnd = 291989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV03(WorldV02 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV03>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.NativeMethodInfoPtr__ctor_Public_Void_WorldV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E77E RID: 59262 RVA: 0x003CA078 File Offset: 0x003C8278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291990, XrefRangeEnd = 292500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E77F RID: 59263 RVA: 0x003CA0C8 File Offset: 0x003C82C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 292500, XrefRangeEnd = 292993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E780 RID: 59264 RVA: 0x003CA118 File Offset: 0x003C8318
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 293000, RefRangeEnd = 293001, XrefRangeStart = 292993, XrefRangeEnd = 293000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WorldV03 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.NativeMethodInfoPtr_Load_Public_Static_WorldV03_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldV03>(intPtr3) : null;
		}

		// Token: 0x0600E781 RID: 59265 RVA: 0x003CA15C File Offset: 0x003C835C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 293272, RefRangeEnd = 293273, XrefRangeStart = 293001, XrefRangeEnd = 293272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WorldV03 expected, WorldV03 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV03_WorldV03_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E782 RID: 59266 RVA: 0x003CA1A4 File Offset: 0x003C83A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 293273, XrefRangeEnd = 293302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(WorldV02 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E783 RID: 59267 RVA: 0x0007C5B5 File Offset: 0x0007A7B5
		public WorldV03(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004A1F RID: 18975
		// (get) Token: 0x0600E784 RID: 59268 RVA: 0x003CA1F4 File Offset: 0x003C83F4
		// (set) Token: 0x0600E785 RID: 59269 RVA: 0x0007C5BE File Offset: 0x0007A7BE
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17004A20 RID: 18976
		// (get) Token: 0x0600E786 RID: 59270 RVA: 0x003CA21C File Offset: 0x003C841C
		// (set) Token: 0x0600E787 RID: 59271 RVA: 0x0007C5D9 File Offset: 0x0007A7D9
		public unsafe double WorldTimeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_WorldTimeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_WorldTimeStart)) = value;
			}
		}

		// Token: 0x17004A21 RID: 18977
		// (get) Token: 0x0600E788 RID: 59272 RVA: 0x003CA244 File Offset: 0x003C8444
		// (set) Token: 0x0600E789 RID: 59273 RVA: 0x0007C5F4 File Offset: 0x0007A7F4
		public unsafe double WorldTimeFastForwarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_WorldTimeFastForwarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_WorldTimeFastForwarded)) = value;
			}
		}

		// Token: 0x17004A22 RID: 18978
		// (get) Token: 0x0600E78A RID: 59274 RVA: 0x003CA26C File Offset: 0x003C846C
		// (set) Token: 0x0600E78B RID: 59275 RVA: 0x0007C60F File Offset: 0x0007A80F
		public unsafe float EconSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_EconSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_EconSeed)) = value;
			}
		}

		// Token: 0x17004A23 RID: 18979
		// (get) Token: 0x0600E78C RID: 59276 RVA: 0x003CA294 File Offset: 0x003C8494
		// (set) Token: 0x0600E78D RID: 59277 RVA: 0x0007C62A File Offset: 0x0007A82A
		public unsafe double DailyOfferCreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_DailyOfferCreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_DailyOfferCreateTime)) = value;
			}
		}

		// Token: 0x17004A24 RID: 18980
		// (get) Token: 0x0600E78E RID: 59278 RVA: 0x003CA2BC File Offset: 0x003C84BC
		// (set) Token: 0x0600E78F RID: 59279 RVA: 0x0007C645 File Offset: 0x0007A845
		public unsafe List<string> LastOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_LastOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_LastOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A25 RID: 18981
		// (get) Token: 0x0600E790 RID: 59280 RVA: 0x003CA2EC File Offset: 0x003C84EC
		// (set) Token: 0x0600E791 RID: 59281 RVA: 0x0007C664 File Offset: 0x0007A864
		public unsafe List<string> PendingOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_PendingOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_PendingOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A26 RID: 18982
		// (get) Token: 0x0600E792 RID: 59282 RVA: 0x003CA31C File Offset: 0x003C851C
		// (set) Token: 0x0600E793 RID: 59283 RVA: 0x0007C683 File Offset: 0x0007A883
		public unsafe double WeatherUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_WeatherUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_WeatherUntil)) = value;
			}
		}

		// Token: 0x17004A27 RID: 18983
		// (get) Token: 0x0600E794 RID: 59284 RVA: 0x003CA344 File Offset: 0x003C8544
		// (set) Token: 0x0600E795 RID: 59285 RVA: 0x0007C69E File Offset: 0x0007A89E
		public unsafe AmbianceDirector.Weather Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_Weather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_Weather)) = value;
			}
		}

		// Token: 0x17004A28 RID: 18984
		// (get) Token: 0x0600E796 RID: 59286 RVA: 0x003CA36C File Offset: 0x003C856C
		// (set) Token: 0x0600E797 RID: 59287 RVA: 0x0007C6B9 File Offset: 0x0007A8B9
		public unsafe Dictionary<int, float> EconSaturations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_EconSaturations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_EconSaturations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A29 RID: 18985
		// (get) Token: 0x0600E798 RID: 59288 RVA: 0x003CA39C File Offset: 0x003C859C
		// (set) Token: 0x0600E799 RID: 59289 RVA: 0x0007C6D8 File Offset: 0x0007A8D8
		public unsafe Dictionary<int, float> PrevDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_PrevDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_PrevDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A2A RID: 18986
		// (get) Token: 0x0600E79A RID: 59290 RVA: 0x003CA3CC File Offset: 0x003C85CC
		// (set) Token: 0x0600E79B RID: 59291 RVA: 0x0007C6F7 File Offset: 0x0007A8F7
		public unsafe Dictionary<int, float> CurrDayPlortValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_CurrDayPlortValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_CurrDayPlortValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A2B RID: 18987
		// (get) Token: 0x0600E79C RID: 59292 RVA: 0x003CA3FC File Offset: 0x003C85FC
		// (set) Token: 0x0600E79D RID: 59293 RVA: 0x0007C716 File Offset: 0x0007A916
		public unsafe Dictionary<Vector3V01, double> AnimalSpawnerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_AnimalSpawnerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_AnimalSpawnerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A2C RID: 18988
		// (get) Token: 0x0600E79E RID: 59294 RVA: 0x003CA42C File Offset: 0x003C862C
		// (set) Token: 0x0600E79F RID: 59295 RVA: 0x0007C735 File Offset: 0x0007A935
		public unsafe Dictionary<string, float> LiquidSourceUnits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_LiquidSourceUnits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_LiquidSourceUnits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A2D RID: 18989
		// (get) Token: 0x0600E7A0 RID: 59296 RVA: 0x003CA45C File Offset: 0x003C865C
		// (set) Token: 0x0600E7A1 RID: 59297 RVA: 0x0007C754 File Offset: 0x0007A954
		public unsafe Dictionary<Vector3V01, double> SpawnerTriggerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_SpawnerTriggerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_SpawnerTriggerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A2E RID: 18990
		// (get) Token: 0x0600E7A2 RID: 59298 RVA: 0x003CA48C File Offset: 0x003C868C
		// (set) Token: 0x0600E7A3 RID: 59299 RVA: 0x0007C773 File Offset: 0x0007A973
		public unsafe Dictionary<string, GordoV01> Gordos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_Gordos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_Gordos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A2F RID: 18991
		// (get) Token: 0x0600E7A4 RID: 59300 RVA: 0x003CA4BC File Offset: 0x003C86BC
		// (set) Token: 0x0600E7A5 RID: 59301 RVA: 0x0007C792 File Offset: 0x0007A992
		public unsafe Dictionary<Vector3V01, ResourceWaterV01> ResourceSpawnerWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_ResourceSpawnerWater);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, ResourceWaterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_ResourceSpawnerWater), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A30 RID: 18992
		// (get) Token: 0x0600E7A6 RID: 59302 RVA: 0x003CA4EC File Offset: 0x003C86EC
		// (set) Token: 0x0600E7A7 RID: 59303 RVA: 0x0007C7B1 File Offset: 0x0007A9B1
		public unsafe Dictionary<string, PlacedGadgetV01> PlacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_PlacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PlacedGadgetV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_PlacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A31 RID: 18993
		// (get) Token: 0x0600E7A8 RID: 59304 RVA: 0x003CA51C File Offset: 0x003C871C
		// (set) Token: 0x0600E7A9 RID: 59305 RVA: 0x0007C7D0 File Offset: 0x0007A9D0
		public unsafe Dictionary<string, TreasurePodV01> TreasurePods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_TreasurePods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_TreasurePods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A32 RID: 18994
		// (get) Token: 0x0600E7AA RID: 59306 RVA: 0x003CA54C File Offset: 0x003C874C
		// (set) Token: 0x0600E7AB RID: 59307 RVA: 0x0007C7EF File Offset: 0x0007A9EF
		public unsafe Dictionary<string, SwitchHandler.State> Switches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_Switches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SwitchHandler.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_Switches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A33 RID: 18995
		// (get) Token: 0x0600E7AC RID: 59308 RVA: 0x003CA57C File Offset: 0x003C877C
		// (set) Token: 0x0600E7AD RID: 59309 RVA: 0x0007C80E File Offset: 0x0007AA0E
		public unsafe Dictionary<string, bool> PuzzleSlotsFilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_PuzzleSlotsFilled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_PuzzleSlotsFilled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A34 RID: 18996
		// (get) Token: 0x0600E7AE RID: 59310 RVA: 0x003CA5AC File Offset: 0x003C87AC
		// (set) Token: 0x0600E7AF RID: 59311 RVA: 0x0007C82D File Offset: 0x0007AA2D
		public unsafe Dictionary<string, bool> OccupiedPhaseSites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_OccupiedPhaseSites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_OccupiedPhaseSites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A35 RID: 18997
		// (get) Token: 0x0600E7B0 RID: 59312 RVA: 0x003CA5DC File Offset: 0x003C87DC
		// (set) Token: 0x0600E7B1 RID: 59313 RVA: 0x0007C84C File Offset: 0x0007AA4C
		public unsafe List<string> ActiveGingerPatches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_ActiveGingerPatches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_ActiveGingerPatches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A36 RID: 18998
		// (get) Token: 0x0600E7B2 RID: 59314 RVA: 0x003CA60C File Offset: 0x003C880C
		// (set) Token: 0x0600E7B3 RID: 59315 RVA: 0x0007C86B File Offset: 0x0007AA6B
		public unsafe Dictionary<string, ResearchDroneV01> ResearchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_ResearchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_ResearchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A37 RID: 18999
		// (get) Token: 0x0600E7B4 RID: 59316 RVA: 0x003CA63C File Offset: 0x003C883C
		// (set) Token: 0x0600E7B5 RID: 59317 RVA: 0x0007C88A File Offset: 0x0007AA8A
		public unsafe Dictionary<string, ResourceNodeV01> ResourceNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_ResourceNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceNodeV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV03.NativeFieldInfoPtr_ResourceNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009663 RID: 38499
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x04009664 RID: 38500
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeStart;

		// Token: 0x04009665 RID: 38501
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeFastForwarded;

		// Token: 0x04009666 RID: 38502
		private static readonly IntPtr NativeFieldInfoPtr_EconSeed;

		// Token: 0x04009667 RID: 38503
		private static readonly IntPtr NativeFieldInfoPtr_DailyOfferCreateTime;

		// Token: 0x04009668 RID: 38504
		private static readonly IntPtr NativeFieldInfoPtr_LastOfferRancherIds;

		// Token: 0x04009669 RID: 38505
		private static readonly IntPtr NativeFieldInfoPtr_PendingOfferRancherIds;

		// Token: 0x0400966A RID: 38506
		private static readonly IntPtr NativeFieldInfoPtr_WeatherUntil;

		// Token: 0x0400966B RID: 38507
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x0400966C RID: 38508
		private static readonly IntPtr NativeFieldInfoPtr_EconSaturations;

		// Token: 0x0400966D RID: 38509
		private static readonly IntPtr NativeFieldInfoPtr_PrevDayPlortValues;

		// Token: 0x0400966E RID: 38510
		private static readonly IntPtr NativeFieldInfoPtr_CurrDayPlortValues;

		// Token: 0x0400966F RID: 38511
		private static readonly IntPtr NativeFieldInfoPtr_AnimalSpawnerTimes;

		// Token: 0x04009670 RID: 38512
		private static readonly IntPtr NativeFieldInfoPtr_LiquidSourceUnits;

		// Token: 0x04009671 RID: 38513
		private static readonly IntPtr NativeFieldInfoPtr_SpawnerTriggerTimes;

		// Token: 0x04009672 RID: 38514
		private static readonly IntPtr NativeFieldInfoPtr_Gordos;

		// Token: 0x04009673 RID: 38515
		private static readonly IntPtr NativeFieldInfoPtr_ResourceSpawnerWater;

		// Token: 0x04009674 RID: 38516
		private static readonly IntPtr NativeFieldInfoPtr_PlacedGadgets;

		// Token: 0x04009675 RID: 38517
		private static readonly IntPtr NativeFieldInfoPtr_TreasurePods;

		// Token: 0x04009676 RID: 38518
		private static readonly IntPtr NativeFieldInfoPtr_Switches;

		// Token: 0x04009677 RID: 38519
		private static readonly IntPtr NativeFieldInfoPtr_PuzzleSlotsFilled;

		// Token: 0x04009678 RID: 38520
		private static readonly IntPtr NativeFieldInfoPtr_OccupiedPhaseSites;

		// Token: 0x04009679 RID: 38521
		private static readonly IntPtr NativeFieldInfoPtr_ActiveGingerPatches;

		// Token: 0x0400967A RID: 38522
		private static readonly IntPtr NativeFieldInfoPtr_ResearchDrones;

		// Token: 0x0400967B RID: 38523
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodes;

		// Token: 0x0400967C RID: 38524
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400967D RID: 38525
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400967E RID: 38526
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400967F RID: 38527
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WorldV02_0;

		// Token: 0x04009680 RID: 38528
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009681 RID: 38529
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009682 RID: 38530
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WorldV03_BinaryReader_0;

		// Token: 0x04009683 RID: 38531
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV03_WorldV03_0;

		// Token: 0x04009684 RID: 38532
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV02_0;

		// Token: 0x02001706 RID: 5894
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.WorldV03+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018738 RID: 100152 RVA: 0x005BD5A0 File Offset: 0x005BB7A0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldV03>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr);
				WorldV03.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9");
				WorldV03.__c.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_0");
				WorldV03.__c.NativeFieldInfoPtr___9__31_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_1");
				WorldV03.__c.NativeFieldInfoPtr___9__31_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_2");
				WorldV03.__c.NativeFieldInfoPtr___9__31_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_3");
				WorldV03.__c.NativeFieldInfoPtr___9__31_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_4");
				WorldV03.__c.NativeFieldInfoPtr___9__31_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_5");
				WorldV03.__c.NativeFieldInfoPtr___9__31_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_6");
				WorldV03.__c.NativeFieldInfoPtr___9__31_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_7");
				WorldV03.__c.NativeFieldInfoPtr___9__31_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_8");
				WorldV03.__c.NativeFieldInfoPtr___9__31_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_9");
				WorldV03.__c.NativeFieldInfoPtr___9__31_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_10");
				WorldV03.__c.NativeFieldInfoPtr___9__31_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_11");
				WorldV03.__c.NativeFieldInfoPtr___9__31_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_12");
				WorldV03.__c.NativeFieldInfoPtr___9__31_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_13");
				WorldV03.__c.NativeFieldInfoPtr___9__31_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_14");
				WorldV03.__c.NativeFieldInfoPtr___9__31_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_15");
				WorldV03.__c.NativeFieldInfoPtr___9__31_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_16");
				WorldV03.__c.NativeFieldInfoPtr___9__31_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_17");
				WorldV03.__c.NativeFieldInfoPtr___9__31_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_18");
				WorldV03.__c.NativeFieldInfoPtr___9__31_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_19");
				WorldV03.__c.NativeFieldInfoPtr___9__31_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_20");
				WorldV03.__c.NativeFieldInfoPtr___9__31_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_21");
				WorldV03.__c.NativeFieldInfoPtr___9__31_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_22");
				WorldV03.__c.NativeFieldInfoPtr___9__31_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_23");
				WorldV03.__c.NativeFieldInfoPtr___9__31_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_24");
				WorldV03.__c.NativeFieldInfoPtr___9__31_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_25");
				WorldV03.__c.NativeFieldInfoPtr___9__31_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_26");
				WorldV03.__c.NativeFieldInfoPtr___9__31_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_27");
				WorldV03.__c.NativeFieldInfoPtr___9__31_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_28");
				WorldV03.__c.NativeFieldInfoPtr___9__31_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_29");
				WorldV03.__c.NativeFieldInfoPtr___9__31_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_30");
				WorldV03.__c.NativeFieldInfoPtr___9__31_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_31");
				WorldV03.__c.NativeFieldInfoPtr___9__31_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__31_32");
				WorldV03.__c.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_0");
				WorldV03.__c.NativeFieldInfoPtr___9__32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_1");
				WorldV03.__c.NativeFieldInfoPtr___9__32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_2");
				WorldV03.__c.NativeFieldInfoPtr___9__32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_3");
				WorldV03.__c.NativeFieldInfoPtr___9__32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_4");
				WorldV03.__c.NativeFieldInfoPtr___9__32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_5");
				WorldV03.__c.NativeFieldInfoPtr___9__32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_6");
				WorldV03.__c.NativeFieldInfoPtr___9__32_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_7");
				WorldV03.__c.NativeFieldInfoPtr___9__32_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_8");
				WorldV03.__c.NativeFieldInfoPtr___9__32_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_9");
				WorldV03.__c.NativeFieldInfoPtr___9__32_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_10");
				WorldV03.__c.NativeFieldInfoPtr___9__32_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_11");
				WorldV03.__c.NativeFieldInfoPtr___9__32_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_12");
				WorldV03.__c.NativeFieldInfoPtr___9__32_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_13");
				WorldV03.__c.NativeFieldInfoPtr___9__32_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_14");
				WorldV03.__c.NativeFieldInfoPtr___9__32_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_15");
				WorldV03.__c.NativeFieldInfoPtr___9__32_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_16");
				WorldV03.__c.NativeFieldInfoPtr___9__32_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_17");
				WorldV03.__c.NativeFieldInfoPtr___9__32_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_18");
				WorldV03.__c.NativeFieldInfoPtr___9__32_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_19");
				WorldV03.__c.NativeFieldInfoPtr___9__32_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_20");
				WorldV03.__c.NativeFieldInfoPtr___9__32_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_21");
				WorldV03.__c.NativeFieldInfoPtr___9__32_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_22");
				WorldV03.__c.NativeFieldInfoPtr___9__32_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_23");
				WorldV03.__c.NativeFieldInfoPtr___9__32_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_24");
				WorldV03.__c.NativeFieldInfoPtr___9__32_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_25");
				WorldV03.__c.NativeFieldInfoPtr___9__32_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_26");
				WorldV03.__c.NativeFieldInfoPtr___9__32_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_27");
				WorldV03.__c.NativeFieldInfoPtr___9__32_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_28");
				WorldV03.__c.NativeFieldInfoPtr___9__32_29 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_29");
				WorldV03.__c.NativeFieldInfoPtr___9__32_30 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_30");
				WorldV03.__c.NativeFieldInfoPtr___9__32_31 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_31");
				WorldV03.__c.NativeFieldInfoPtr___9__32_32 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__32_32");
				WorldV03.__c.NativeFieldInfoPtr___9__34_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_0");
				WorldV03.__c.NativeFieldInfoPtr___9__34_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_1");
				WorldV03.__c.NativeFieldInfoPtr___9__34_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_2");
				WorldV03.__c.NativeFieldInfoPtr___9__34_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_3");
				WorldV03.__c.NativeFieldInfoPtr___9__34_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_4");
				WorldV03.__c.NativeFieldInfoPtr___9__34_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_5");
				WorldV03.__c.NativeFieldInfoPtr___9__34_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_6");
				WorldV03.__c.NativeFieldInfoPtr___9__34_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_7");
				WorldV03.__c.NativeFieldInfoPtr___9__34_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_8");
				WorldV03.__c.NativeFieldInfoPtr___9__34_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_9");
				WorldV03.__c.NativeFieldInfoPtr___9__34_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_10");
				WorldV03.__c.NativeFieldInfoPtr___9__34_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_11");
				WorldV03.__c.NativeFieldInfoPtr___9__34_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_12");
				WorldV03.__c.NativeFieldInfoPtr___9__34_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, "<>9__34_13");
				WorldV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691286);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691287);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691288);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691289);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_3_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691290);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691291);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_5_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691292);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_6_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691293);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_7_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691294);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_8_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691295);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_9_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691296);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_10_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691297);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_11_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691298);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_12_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691299);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_13_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691300);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_14_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691301);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_15_Internal_GordoV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691302);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_16_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691303);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_17_Internal_ResourceWaterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691304);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_18_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691305);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_19_Internal_PlacedGadgetV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691306);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_20_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691307);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_21_Internal_TreasurePodV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691308);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_22_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691309);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_23_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691310);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_24_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691311);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_25_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691312);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_26_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691313);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_27_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691314);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_28_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691315);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_29_Internal_ResearchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691316);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_30_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691317);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_31_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691318);
				WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_32_Internal_ResourceNodeV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691319);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691320);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691321);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691322);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_3_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691323);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691324);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_5_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691325);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_6_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691326);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_7_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691327);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_8_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691328);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_9_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691329);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_10_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691330);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_11_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691331);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_12_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691332);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_13_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691333);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_14_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691334);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_15_Internal_Void_BinaryWriter_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691335);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_16_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691336);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_17_Internal_Void_BinaryWriter_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691337);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_18_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691338);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_19_Internal_Void_BinaryWriter_PlacedGadgetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691339);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_20_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691340);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_21_Internal_Void_BinaryWriter_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691341);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_22_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691342);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_23_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691343);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_24_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691344);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_25_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691345);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_26_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691346);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_27_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691347);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_28_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691348);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_29_Internal_Void_BinaryWriter_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691349);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_30_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691350);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_31_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691351);
				WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_32_Internal_Void_BinaryWriter_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691352);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_0_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691353);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_1_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691354);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_2_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691355);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691356);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_4_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691357);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_5_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691358);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_6_Internal_Void_GordoV01_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691359);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_7_Internal_Void_ResourceWaterV01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691360);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_8_Internal_Void_PlacedGadgetV01_PlacedGadgetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691361);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_9_Internal_Void_TreasurePodV01_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691362);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_10_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691363);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_11_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691364);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_12_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691365);
				WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr, 100691366);
			}

			// Token: 0x06018739 RID: 100153 RVA: 0x005BE274 File Offset: 0x005BC474
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV03.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601873A RID: 100154 RVA: 0x005BE2B0 File Offset: 0x005BC4B0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601873B RID: 100155 RVA: 0x005BE2F8 File Offset: 0x005BC4F8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601873C RID: 100156 RVA: 0x005BE340 File Offset: 0x005BC540
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__31_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601873D RID: 100157 RVA: 0x005BE390 File Offset: 0x005BC590
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__31_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_3_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601873E RID: 100158 RVA: 0x005BE3E0 File Offset: 0x005BC5E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__31_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601873F RID: 100159 RVA: 0x005BE430 File Offset: 0x005BC630
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__31_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_5_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018740 RID: 100160 RVA: 0x005BE480 File Offset: 0x005BC680
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__31_6(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_6_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018741 RID: 100161 RVA: 0x005BE4D0 File Offset: 0x005BC6D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__31_7(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_7_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018742 RID: 100162 RVA: 0x005BE520 File Offset: 0x005BC720
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__31_8(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_8_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018743 RID: 100163 RVA: 0x005BE570 File Offset: 0x005BC770
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__31_9(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_9_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018744 RID: 100164 RVA: 0x005BE5C0 File Offset: 0x005BC7C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_10(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_10_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018745 RID: 100165 RVA: 0x005BE608 File Offset: 0x005BC808
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__31_11(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_11_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018746 RID: 100166 RVA: 0x005BE658 File Offset: 0x005BC858
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__31_12(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_12_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018747 RID: 100167 RVA: 0x005BE6A8 File Offset: 0x005BC8A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__31_13(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_13_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018748 RID: 100168 RVA: 0x005BE6F8 File Offset: 0x005BC8F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_14(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_14_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018749 RID: 100169 RVA: 0x005BE740 File Offset: 0x005BC940
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GordoV01 _LoadData_b__31_15(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_15_Internal_GordoV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoV01>(intPtr3) : null;
			}

			// Token: 0x0601874A RID: 100170 RVA: 0x005BE790 File Offset: 0x005BC990
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__31_16(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_16_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x0601874B RID: 100171 RVA: 0x005BE7E0 File Offset: 0x005BC9E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceWaterV01 _LoadData_b__31_17(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_17_Internal_ResourceWaterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceWaterV01>(intPtr3) : null;
			}

			// Token: 0x0601874C RID: 100172 RVA: 0x005BE830 File Offset: 0x005BCA30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_18(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_18_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601874D RID: 100173 RVA: 0x005BE878 File Offset: 0x005BCA78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV01 _LoadData_b__31_19(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_19_Internal_PlacedGadgetV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV01>(intPtr3) : null;
			}

			// Token: 0x0601874E RID: 100174 RVA: 0x005BE8C8 File Offset: 0x005BCAC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_20(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_20_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601874F RID: 100175 RVA: 0x005BE910 File Offset: 0x005BCB10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreasurePodV01 _LoadData_b__31_21(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_21_Internal_TreasurePodV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodV01>(intPtr3) : null;
			}

			// Token: 0x06018750 RID: 100176 RVA: 0x005BE960 File Offset: 0x005BCB60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_22(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_22_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018751 RID: 100177 RVA: 0x005BE9A8 File Offset: 0x005BCBA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SwitchHandler.State _LoadData_b__31_23(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_23_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018752 RID: 100178 RVA: 0x005BE9F8 File Offset: 0x005BCBF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_24(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_24_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018753 RID: 100179 RVA: 0x005BEA40 File Offset: 0x005BCC40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__31_25(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_25_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018754 RID: 100180 RVA: 0x005BEA90 File Offset: 0x005BCC90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_26(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_26_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018755 RID: 100181 RVA: 0x005BEAD8 File Offset: 0x005BCCD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__31_27(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_27_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018756 RID: 100182 RVA: 0x005BEB28 File Offset: 0x005BCD28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_28(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_28_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018757 RID: 100183 RVA: 0x005BEB70 File Offset: 0x005BCD70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResearchDroneV01 _LoadData_b__31_29(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_29_Internal_ResearchDroneV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneV01>(intPtr3) : null;
			}

			// Token: 0x06018758 RID: 100184 RVA: 0x005BEBC0 File Offset: 0x005BCDC0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_30(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_30_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018759 RID: 100185 RVA: 0x005BEC08 File Offset: 0x005BCE08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__31_31(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_31_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601875A RID: 100186 RVA: 0x005BEC50 File Offset: 0x005BCE50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceNodeV01 _LoadData_b__31_32(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__LoadData_b__31_32_Internal_ResourceNodeV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr3) : null;
			}

			// Token: 0x0601875B RID: 100187 RVA: 0x005BECA0 File Offset: 0x005BCEA0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__32_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601875C RID: 100188 RVA: 0x005BECE8 File Offset: 0x005BCEE8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__32_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601875D RID: 100189 RVA: 0x005BED30 File Offset: 0x005BCF30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601875E RID: 100190 RVA: 0x005BED80 File Offset: 0x005BCF80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_3(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_3_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601875F RID: 100191 RVA: 0x005BEDD0 File Offset: 0x005BCFD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_4(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018760 RID: 100192 RVA: 0x005BEE20 File Offset: 0x005BD020
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_5(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_5_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018761 RID: 100193 RVA: 0x005BEE70 File Offset: 0x005BD070
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_6(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_6_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018762 RID: 100194 RVA: 0x005BEEC0 File Offset: 0x005BD0C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_7(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_7_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018763 RID: 100195 RVA: 0x005BEF10 File Offset: 0x005BD110
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_8(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_8_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018764 RID: 100196 RVA: 0x005BEF64 File Offset: 0x005BD164
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_9(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_9_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018765 RID: 100197 RVA: 0x005BEFB4 File Offset: 0x005BD1B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_10(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_10_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018766 RID: 100198 RVA: 0x005BF008 File Offset: 0x005BD208
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_11(BinaryWriter w, float val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_11_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018767 RID: 100199 RVA: 0x005BF058 File Offset: 0x005BD258
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_12(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_12_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018768 RID: 100200 RVA: 0x005BF0AC File Offset: 0x005BD2AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_13(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_13_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018769 RID: 100201 RVA: 0x005BF0FC File Offset: 0x005BD2FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_14(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_14_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601876A RID: 100202 RVA: 0x005BF150 File Offset: 0x005BD350
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_15(BinaryWriter w, GordoV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_15_Internal_Void_BinaryWriter_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601876B RID: 100203 RVA: 0x005BF1A4 File Offset: 0x005BD3A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_16(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_16_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601876C RID: 100204 RVA: 0x005BF1F8 File Offset: 0x005BD3F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_17(BinaryWriter w, ResourceWaterV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_17_Internal_Void_BinaryWriter_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601876D RID: 100205 RVA: 0x005BF24C File Offset: 0x005BD44C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_18(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_18_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601876E RID: 100206 RVA: 0x005BF2A0 File Offset: 0x005BD4A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_19(BinaryWriter w, PlacedGadgetV01 pg)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_19_Internal_Void_BinaryWriter_PlacedGadgetV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601876F RID: 100207 RVA: 0x005BF2F4 File Offset: 0x005BD4F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_20(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_20_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018770 RID: 100208 RVA: 0x005BF348 File Offset: 0x005BD548
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_21(BinaryWriter w, TreasurePodV01 tp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_21_Internal_Void_BinaryWriter_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018771 RID: 100209 RVA: 0x005BF39C File Offset: 0x005BD59C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_22(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_22_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018772 RID: 100210 RVA: 0x005BF3F0 File Offset: 0x005BD5F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_23(BinaryWriter w, SwitchHandler.State val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_23_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018773 RID: 100211 RVA: 0x005BF440 File Offset: 0x005BD640
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_24(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_24_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018774 RID: 100212 RVA: 0x005BF494 File Offset: 0x005BD694
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_25(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_25_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018775 RID: 100213 RVA: 0x005BF4E4 File Offset: 0x005BD6E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_26(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_26_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018776 RID: 100214 RVA: 0x005BF538 File Offset: 0x005BD738
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_27(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_27_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018777 RID: 100215 RVA: 0x005BF588 File Offset: 0x005BD788
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_28(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_28_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018778 RID: 100216 RVA: 0x005BF5DC File Offset: 0x005BD7DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_29(BinaryWriter w, ResearchDroneV01 drone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drone);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_29_Internal_Void_BinaryWriter_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018779 RID: 100217 RVA: 0x005BF630 File Offset: 0x005BD830
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__32_30(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_30_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601877A RID: 100218 RVA: 0x005BF678 File Offset: 0x005BD878
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_31(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_31_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601877B RID: 100219 RVA: 0x005BF6CC File Offset: 0x005BD8CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__32_32(BinaryWriter w, ResourceNodeV01 node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__WriteData_b__32_32_Internal_Void_BinaryWriter_ResourceNodeV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601877C RID: 100220 RVA: 0x005BF720 File Offset: 0x005BD920
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_0(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_0_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601877D RID: 100221 RVA: 0x005BF76C File Offset: 0x005BD96C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_1(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_1_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601877E RID: 100222 RVA: 0x005BF7B8 File Offset: 0x005BD9B8
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_2(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_2_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601877F RID: 100223 RVA: 0x005BF804 File Offset: 0x005BDA04
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018780 RID: 100224 RVA: 0x005BF850 File Offset: 0x005BDA50
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_4(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_4_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018781 RID: 100225 RVA: 0x005BF89C File Offset: 0x005BDA9C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_5(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_5_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018782 RID: 100226 RVA: 0x005BF8E8 File Offset: 0x005BDAE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_6(GordoV01 e, GordoV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_6_Internal_Void_GordoV01_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018783 RID: 100227 RVA: 0x005BF93C File Offset: 0x005BDB3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_7(ResourceWaterV01 e, ResourceWaterV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_7_Internal_Void_ResourceWaterV01_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018784 RID: 100228 RVA: 0x005BF990 File Offset: 0x005BDB90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_8(PlacedGadgetV01 e, PlacedGadgetV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_8_Internal_Void_PlacedGadgetV01_PlacedGadgetV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018785 RID: 100229 RVA: 0x005BF9E4 File Offset: 0x005BDBE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_9(TreasurePodV01 e, TreasurePodV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_9_Internal_Void_TreasurePodV01_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018786 RID: 100230 RVA: 0x005BFA38 File Offset: 0x005BDC38
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_10(SwitchHandler.State e, SwitchHandler.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_10_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018787 RID: 100231 RVA: 0x005BFA84 File Offset: 0x005BDC84
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_11(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_11_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018788 RID: 100232 RVA: 0x005BFAD0 File Offset: 0x005BDCD0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_12(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_12_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018789 RID: 100233 RVA: 0x005BFB1C File Offset: 0x005BDD1C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__34_13(ResearchDroneV01 droneExpected, ResearchDroneV01 droneActual)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneExpected);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneActual);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__34_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601878A RID: 100234 RVA: 0x000CDB46 File Offset: 0x000CBD46
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007D35 RID: 32053
			// (get) Token: 0x0601878B RID: 100235 RVA: 0x005BFB70 File Offset: 0x005BDD70
			// (set) Token: 0x0601878C RID: 100236 RVA: 0x000CDB4F File Offset: 0x000CBD4F
			public unsafe static WorldV03.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV03.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D36 RID: 32054
			// (get) Token: 0x0601878D RID: 100237 RVA: 0x005BFB98 File Offset: 0x005BDD98
			// (set) Token: 0x0601878E RID: 100238 RVA: 0x000CDB61 File Offset: 0x000CBD61
			public unsafe static Func<string, string> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D37 RID: 32055
			// (get) Token: 0x0601878F RID: 100239 RVA: 0x005BFBC0 File Offset: 0x005BDDC0
			// (set) Token: 0x06018790 RID: 100240 RVA: 0x000CDB73 File Offset: 0x000CBD73
			public unsafe static Func<string, string> __9__31_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D38 RID: 32056
			// (get) Token: 0x06018791 RID: 100241 RVA: 0x005BFBE8 File Offset: 0x005BDDE8
			// (set) Token: 0x06018792 RID: 100242 RVA: 0x000CDB85 File Offset: 0x000CBD85
			public unsafe static Func<BinaryReader, int> __9__31_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D39 RID: 32057
			// (get) Token: 0x06018793 RID: 100243 RVA: 0x005BFC10 File Offset: 0x005BDE10
			// (set) Token: 0x06018794 RID: 100244 RVA: 0x000CDB97 File Offset: 0x000CBD97
			public unsafe static Func<BinaryReader, float> __9__31_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D3A RID: 32058
			// (get) Token: 0x06018795 RID: 100245 RVA: 0x005BFC38 File Offset: 0x005BDE38
			// (set) Token: 0x06018796 RID: 100246 RVA: 0x000CDBA9 File Offset: 0x000CBDA9
			public unsafe static Func<BinaryReader, int> __9__31_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D3B RID: 32059
			// (get) Token: 0x06018797 RID: 100247 RVA: 0x005BFC60 File Offset: 0x005BDE60
			// (set) Token: 0x06018798 RID: 100248 RVA: 0x000CDBBB File Offset: 0x000CBDBB
			public unsafe static Func<BinaryReader, float> __9__31_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D3C RID: 32060
			// (get) Token: 0x06018799 RID: 100249 RVA: 0x005BFC88 File Offset: 0x005BDE88
			// (set) Token: 0x0601879A RID: 100250 RVA: 0x000CDBCD File Offset: 0x000CBDCD
			public unsafe static Func<BinaryReader, int> __9__31_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D3D RID: 32061
			// (get) Token: 0x0601879B RID: 100251 RVA: 0x005BFCB0 File Offset: 0x005BDEB0
			// (set) Token: 0x0601879C RID: 100252 RVA: 0x000CDBDF File Offset: 0x000CBDDF
			public unsafe static Func<BinaryReader, float> __9__31_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D3E RID: 32062
			// (get) Token: 0x0601879D RID: 100253 RVA: 0x005BFCD8 File Offset: 0x005BDED8
			// (set) Token: 0x0601879E RID: 100254 RVA: 0x000CDBF1 File Offset: 0x000CBDF1
			public unsafe static Func<BinaryReader, Vector3V01> __9__31_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D3F RID: 32063
			// (get) Token: 0x0601879F RID: 100255 RVA: 0x005BFD00 File Offset: 0x005BDF00
			// (set) Token: 0x060187A0 RID: 100256 RVA: 0x000CDC03 File Offset: 0x000CBE03
			public unsafe static Func<BinaryReader, double> __9__31_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D40 RID: 32064
			// (get) Token: 0x060187A1 RID: 100257 RVA: 0x005BFD28 File Offset: 0x005BDF28
			// (set) Token: 0x060187A2 RID: 100258 RVA: 0x000CDC15 File Offset: 0x000CBE15
			public unsafe static Func<BinaryReader, string> __9__31_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D41 RID: 32065
			// (get) Token: 0x060187A3 RID: 100259 RVA: 0x005BFD50 File Offset: 0x005BDF50
			// (set) Token: 0x060187A4 RID: 100260 RVA: 0x000CDC27 File Offset: 0x000CBE27
			public unsafe static Func<BinaryReader, float> __9__31_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D42 RID: 32066
			// (get) Token: 0x060187A5 RID: 100261 RVA: 0x005BFD78 File Offset: 0x005BDF78
			// (set) Token: 0x060187A6 RID: 100262 RVA: 0x000CDC39 File Offset: 0x000CBE39
			public unsafe static Func<BinaryReader, Vector3V01> __9__31_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D43 RID: 32067
			// (get) Token: 0x060187A7 RID: 100263 RVA: 0x005BFDA0 File Offset: 0x005BDFA0
			// (set) Token: 0x060187A8 RID: 100264 RVA: 0x000CDC4B File Offset: 0x000CBE4B
			public unsafe static Func<BinaryReader, double> __9__31_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D44 RID: 32068
			// (get) Token: 0x060187A9 RID: 100265 RVA: 0x005BFDC8 File Offset: 0x005BDFC8
			// (set) Token: 0x060187AA RID: 100266 RVA: 0x000CDC5D File Offset: 0x000CBE5D
			public unsafe static Func<BinaryReader, string> __9__31_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D45 RID: 32069
			// (get) Token: 0x060187AB RID: 100267 RVA: 0x005BFDF0 File Offset: 0x005BDFF0
			// (set) Token: 0x060187AC RID: 100268 RVA: 0x000CDC6F File Offset: 0x000CBE6F
			public unsafe static Func<BinaryReader, GordoV01> __9__31_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D46 RID: 32070
			// (get) Token: 0x060187AD RID: 100269 RVA: 0x005BFE18 File Offset: 0x005BE018
			// (set) Token: 0x060187AE RID: 100270 RVA: 0x000CDC81 File Offset: 0x000CBE81
			public unsafe static Func<BinaryReader, Vector3V01> __9__31_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D47 RID: 32071
			// (get) Token: 0x060187AF RID: 100271 RVA: 0x005BFE40 File Offset: 0x005BE040
			// (set) Token: 0x060187B0 RID: 100272 RVA: 0x000CDC93 File Offset: 0x000CBE93
			public unsafe static Func<BinaryReader, ResourceWaterV01> __9__31_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D48 RID: 32072
			// (get) Token: 0x060187B1 RID: 100273 RVA: 0x005BFE68 File Offset: 0x005BE068
			// (set) Token: 0x060187B2 RID: 100274 RVA: 0x000CDCA5 File Offset: 0x000CBEA5
			public unsafe static Func<BinaryReader, string> __9__31_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D49 RID: 32073
			// (get) Token: 0x060187B3 RID: 100275 RVA: 0x005BFE90 File Offset: 0x005BE090
			// (set) Token: 0x060187B4 RID: 100276 RVA: 0x000CDCB7 File Offset: 0x000CBEB7
			public unsafe static Func<BinaryReader, PlacedGadgetV01> __9__31_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PlacedGadgetV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D4A RID: 32074
			// (get) Token: 0x060187B5 RID: 100277 RVA: 0x005BFEB8 File Offset: 0x005BE0B8
			// (set) Token: 0x060187B6 RID: 100278 RVA: 0x000CDCC9 File Offset: 0x000CBEC9
			public unsafe static Func<BinaryReader, string> __9__31_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D4B RID: 32075
			// (get) Token: 0x060187B7 RID: 100279 RVA: 0x005BFEE0 File Offset: 0x005BE0E0
			// (set) Token: 0x060187B8 RID: 100280 RVA: 0x000CDCDB File Offset: 0x000CBEDB
			public unsafe static Func<BinaryReader, TreasurePodV01> __9__31_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D4C RID: 32076
			// (get) Token: 0x060187B9 RID: 100281 RVA: 0x005BFF08 File Offset: 0x005BE108
			// (set) Token: 0x060187BA RID: 100282 RVA: 0x000CDCED File Offset: 0x000CBEED
			public unsafe static Func<BinaryReader, string> __9__31_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D4D RID: 32077
			// (get) Token: 0x060187BB RID: 100283 RVA: 0x005BFF30 File Offset: 0x005BE130
			// (set) Token: 0x060187BC RID: 100284 RVA: 0x000CDCFF File Offset: 0x000CBEFF
			public unsafe static Func<BinaryReader, SwitchHandler.State> __9__31_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D4E RID: 32078
			// (get) Token: 0x060187BD RID: 100285 RVA: 0x005BFF58 File Offset: 0x005BE158
			// (set) Token: 0x060187BE RID: 100286 RVA: 0x000CDD11 File Offset: 0x000CBF11
			public unsafe static Func<BinaryReader, string> __9__31_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D4F RID: 32079
			// (get) Token: 0x060187BF RID: 100287 RVA: 0x005BFF80 File Offset: 0x005BE180
			// (set) Token: 0x060187C0 RID: 100288 RVA: 0x000CDD23 File Offset: 0x000CBF23
			public unsafe static Func<BinaryReader, bool> __9__31_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D50 RID: 32080
			// (get) Token: 0x060187C1 RID: 100289 RVA: 0x005BFFA8 File Offset: 0x005BE1A8
			// (set) Token: 0x060187C2 RID: 100290 RVA: 0x000CDD35 File Offset: 0x000CBF35
			public unsafe static Func<BinaryReader, string> __9__31_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D51 RID: 32081
			// (get) Token: 0x060187C3 RID: 100291 RVA: 0x005BFFD0 File Offset: 0x005BE1D0
			// (set) Token: 0x060187C4 RID: 100292 RVA: 0x000CDD47 File Offset: 0x000CBF47
			public unsafe static Func<BinaryReader, bool> __9__31_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D52 RID: 32082
			// (get) Token: 0x060187C5 RID: 100293 RVA: 0x005BFFF8 File Offset: 0x005BE1F8
			// (set) Token: 0x060187C6 RID: 100294 RVA: 0x000CDD59 File Offset: 0x000CBF59
			public unsafe static Func<BinaryReader, string> __9__31_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D53 RID: 32083
			// (get) Token: 0x060187C7 RID: 100295 RVA: 0x005C0020 File Offset: 0x005BE220
			// (set) Token: 0x060187C8 RID: 100296 RVA: 0x000CDD6B File Offset: 0x000CBF6B
			public unsafe static Func<BinaryReader, ResearchDroneV01> __9__31_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D54 RID: 32084
			// (get) Token: 0x060187C9 RID: 100297 RVA: 0x005C0048 File Offset: 0x005BE248
			// (set) Token: 0x060187CA RID: 100298 RVA: 0x000CDD7D File Offset: 0x000CBF7D
			public unsafe static Func<string, string> __9__31_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D55 RID: 32085
			// (get) Token: 0x060187CB RID: 100299 RVA: 0x005C0070 File Offset: 0x005BE270
			// (set) Token: 0x060187CC RID: 100300 RVA: 0x000CDD8F File Offset: 0x000CBF8F
			public unsafe static Func<BinaryReader, string> __9__31_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D56 RID: 32086
			// (get) Token: 0x060187CD RID: 100301 RVA: 0x005C0098 File Offset: 0x005BE298
			// (set) Token: 0x060187CE RID: 100302 RVA: 0x000CDDA1 File Offset: 0x000CBFA1
			public unsafe static Func<BinaryReader, ResourceNodeV01> __9__31_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__31_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__31_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D57 RID: 32087
			// (get) Token: 0x060187CF RID: 100303 RVA: 0x005C00C0 File Offset: 0x005BE2C0
			// (set) Token: 0x060187D0 RID: 100304 RVA: 0x000CDDB3 File Offset: 0x000CBFB3
			public unsafe static Func<string, string> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D58 RID: 32088
			// (get) Token: 0x060187D1 RID: 100305 RVA: 0x005C00E8 File Offset: 0x005BE2E8
			// (set) Token: 0x060187D2 RID: 100306 RVA: 0x000CDDC5 File Offset: 0x000CBFC5
			public unsafe static Func<string, string> __9__32_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D59 RID: 32089
			// (get) Token: 0x060187D3 RID: 100307 RVA: 0x005C0110 File Offset: 0x005BE310
			// (set) Token: 0x060187D4 RID: 100308 RVA: 0x000CDDD7 File Offset: 0x000CBFD7
			public unsafe static Action<BinaryWriter, int> __9__32_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D5A RID: 32090
			// (get) Token: 0x060187D5 RID: 100309 RVA: 0x005C0138 File Offset: 0x005BE338
			// (set) Token: 0x060187D6 RID: 100310 RVA: 0x000CDDE9 File Offset: 0x000CBFE9
			public unsafe static Action<BinaryWriter, float> __9__32_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D5B RID: 32091
			// (get) Token: 0x060187D7 RID: 100311 RVA: 0x005C0160 File Offset: 0x005BE360
			// (set) Token: 0x060187D8 RID: 100312 RVA: 0x000CDDFB File Offset: 0x000CBFFB
			public unsafe static Action<BinaryWriter, int> __9__32_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D5C RID: 32092
			// (get) Token: 0x060187D9 RID: 100313 RVA: 0x005C0188 File Offset: 0x005BE388
			// (set) Token: 0x060187DA RID: 100314 RVA: 0x000CDE0D File Offset: 0x000CC00D
			public unsafe static Action<BinaryWriter, float> __9__32_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D5D RID: 32093
			// (get) Token: 0x060187DB RID: 100315 RVA: 0x005C01B0 File Offset: 0x005BE3B0
			// (set) Token: 0x060187DC RID: 100316 RVA: 0x000CDE1F File Offset: 0x000CC01F
			public unsafe static Action<BinaryWriter, int> __9__32_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D5E RID: 32094
			// (get) Token: 0x060187DD RID: 100317 RVA: 0x005C01D8 File Offset: 0x005BE3D8
			// (set) Token: 0x060187DE RID: 100318 RVA: 0x000CDE31 File Offset: 0x000CC031
			public unsafe static Action<BinaryWriter, float> __9__32_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D5F RID: 32095
			// (get) Token: 0x060187DF RID: 100319 RVA: 0x005C0200 File Offset: 0x005BE400
			// (set) Token: 0x060187E0 RID: 100320 RVA: 0x000CDE43 File Offset: 0x000CC043
			public unsafe static Action<BinaryWriter, Vector3V01> __9__32_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D60 RID: 32096
			// (get) Token: 0x060187E1 RID: 100321 RVA: 0x005C0228 File Offset: 0x005BE428
			// (set) Token: 0x060187E2 RID: 100322 RVA: 0x000CDE55 File Offset: 0x000CC055
			public unsafe static Action<BinaryWriter, double> __9__32_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D61 RID: 32097
			// (get) Token: 0x060187E3 RID: 100323 RVA: 0x005C0250 File Offset: 0x005BE450
			// (set) Token: 0x060187E4 RID: 100324 RVA: 0x000CDE67 File Offset: 0x000CC067
			public unsafe static Action<BinaryWriter, string> __9__32_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D62 RID: 32098
			// (get) Token: 0x060187E5 RID: 100325 RVA: 0x005C0278 File Offset: 0x005BE478
			// (set) Token: 0x060187E6 RID: 100326 RVA: 0x000CDE79 File Offset: 0x000CC079
			public unsafe static Action<BinaryWriter, float> __9__32_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D63 RID: 32099
			// (get) Token: 0x060187E7 RID: 100327 RVA: 0x005C02A0 File Offset: 0x005BE4A0
			// (set) Token: 0x060187E8 RID: 100328 RVA: 0x000CDE8B File Offset: 0x000CC08B
			public unsafe static Action<BinaryWriter, Vector3V01> __9__32_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D64 RID: 32100
			// (get) Token: 0x060187E9 RID: 100329 RVA: 0x005C02C8 File Offset: 0x005BE4C8
			// (set) Token: 0x060187EA RID: 100330 RVA: 0x000CDE9D File Offset: 0x000CC09D
			public unsafe static Action<BinaryWriter, double> __9__32_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D65 RID: 32101
			// (get) Token: 0x060187EB RID: 100331 RVA: 0x005C02F0 File Offset: 0x005BE4F0
			// (set) Token: 0x060187EC RID: 100332 RVA: 0x000CDEAF File Offset: 0x000CC0AF
			public unsafe static Action<BinaryWriter, string> __9__32_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D66 RID: 32102
			// (get) Token: 0x060187ED RID: 100333 RVA: 0x005C0318 File Offset: 0x005BE518
			// (set) Token: 0x060187EE RID: 100334 RVA: 0x000CDEC1 File Offset: 0x000CC0C1
			public unsafe static Action<BinaryWriter, GordoV01> __9__32_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D67 RID: 32103
			// (get) Token: 0x060187EF RID: 100335 RVA: 0x005C0340 File Offset: 0x005BE540
			// (set) Token: 0x060187F0 RID: 100336 RVA: 0x000CDED3 File Offset: 0x000CC0D3
			public unsafe static Action<BinaryWriter, Vector3V01> __9__32_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D68 RID: 32104
			// (get) Token: 0x060187F1 RID: 100337 RVA: 0x005C0368 File Offset: 0x005BE568
			// (set) Token: 0x060187F2 RID: 100338 RVA: 0x000CDEE5 File Offset: 0x000CC0E5
			public unsafe static Action<BinaryWriter, ResourceWaterV01> __9__32_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D69 RID: 32105
			// (get) Token: 0x060187F3 RID: 100339 RVA: 0x005C0390 File Offset: 0x005BE590
			// (set) Token: 0x060187F4 RID: 100340 RVA: 0x000CDEF7 File Offset: 0x000CC0F7
			public unsafe static Action<BinaryWriter, string> __9__32_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D6A RID: 32106
			// (get) Token: 0x060187F5 RID: 100341 RVA: 0x005C03B8 File Offset: 0x005BE5B8
			// (set) Token: 0x060187F6 RID: 100342 RVA: 0x000CDF09 File Offset: 0x000CC109
			public unsafe static Action<BinaryWriter, PlacedGadgetV01> __9__32_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, PlacedGadgetV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D6B RID: 32107
			// (get) Token: 0x060187F7 RID: 100343 RVA: 0x005C03E0 File Offset: 0x005BE5E0
			// (set) Token: 0x060187F8 RID: 100344 RVA: 0x000CDF1B File Offset: 0x000CC11B
			public unsafe static Action<BinaryWriter, string> __9__32_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D6C RID: 32108
			// (get) Token: 0x060187F9 RID: 100345 RVA: 0x005C0408 File Offset: 0x005BE608
			// (set) Token: 0x060187FA RID: 100346 RVA: 0x000CDF2D File Offset: 0x000CC12D
			public unsafe static Action<BinaryWriter, TreasurePodV01> __9__32_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D6D RID: 32109
			// (get) Token: 0x060187FB RID: 100347 RVA: 0x005C0430 File Offset: 0x005BE630
			// (set) Token: 0x060187FC RID: 100348 RVA: 0x000CDF3F File Offset: 0x000CC13F
			public unsafe static Action<BinaryWriter, string> __9__32_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D6E RID: 32110
			// (get) Token: 0x060187FD RID: 100349 RVA: 0x005C0458 File Offset: 0x005BE658
			// (set) Token: 0x060187FE RID: 100350 RVA: 0x000CDF51 File Offset: 0x000CC151
			public unsafe static Action<BinaryWriter, SwitchHandler.State> __9__32_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D6F RID: 32111
			// (get) Token: 0x060187FF RID: 100351 RVA: 0x005C0480 File Offset: 0x005BE680
			// (set) Token: 0x06018800 RID: 100352 RVA: 0x000CDF63 File Offset: 0x000CC163
			public unsafe static Action<BinaryWriter, string> __9__32_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D70 RID: 32112
			// (get) Token: 0x06018801 RID: 100353 RVA: 0x005C04A8 File Offset: 0x005BE6A8
			// (set) Token: 0x06018802 RID: 100354 RVA: 0x000CDF75 File Offset: 0x000CC175
			public unsafe static Action<BinaryWriter, bool> __9__32_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D71 RID: 32113
			// (get) Token: 0x06018803 RID: 100355 RVA: 0x005C04D0 File Offset: 0x005BE6D0
			// (set) Token: 0x06018804 RID: 100356 RVA: 0x000CDF87 File Offset: 0x000CC187
			public unsafe static Action<BinaryWriter, string> __9__32_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D72 RID: 32114
			// (get) Token: 0x06018805 RID: 100357 RVA: 0x005C04F8 File Offset: 0x005BE6F8
			// (set) Token: 0x06018806 RID: 100358 RVA: 0x000CDF99 File Offset: 0x000CC199
			public unsafe static Action<BinaryWriter, bool> __9__32_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D73 RID: 32115
			// (get) Token: 0x06018807 RID: 100359 RVA: 0x005C0520 File Offset: 0x005BE720
			// (set) Token: 0x06018808 RID: 100360 RVA: 0x000CDFAB File Offset: 0x000CC1AB
			public unsafe static Action<BinaryWriter, string> __9__32_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D74 RID: 32116
			// (get) Token: 0x06018809 RID: 100361 RVA: 0x005C0548 File Offset: 0x005BE748
			// (set) Token: 0x0601880A RID: 100362 RVA: 0x000CDFBD File Offset: 0x000CC1BD
			public unsafe static Action<BinaryWriter, ResearchDroneV01> __9__32_29
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_29, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_29, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D75 RID: 32117
			// (get) Token: 0x0601880B RID: 100363 RVA: 0x005C0570 File Offset: 0x005BE770
			// (set) Token: 0x0601880C RID: 100364 RVA: 0x000CDFCF File Offset: 0x000CC1CF
			public unsafe static Func<string, string> __9__32_30
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_30, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_30, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D76 RID: 32118
			// (get) Token: 0x0601880D RID: 100365 RVA: 0x005C0598 File Offset: 0x005BE798
			// (set) Token: 0x0601880E RID: 100366 RVA: 0x000CDFE1 File Offset: 0x000CC1E1
			public unsafe static Action<BinaryWriter, string> __9__32_31
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_31, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_31, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D77 RID: 32119
			// (get) Token: 0x0601880F RID: 100367 RVA: 0x005C05C0 File Offset: 0x005BE7C0
			// (set) Token: 0x06018810 RID: 100368 RVA: 0x000CDFF3 File Offset: 0x000CC1F3
			public unsafe static Action<BinaryWriter, ResourceNodeV01> __9__32_32
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__32_32, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__32_32, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D78 RID: 32120
			// (get) Token: 0x06018811 RID: 100369 RVA: 0x005C05E8 File Offset: 0x005BE7E8
			// (set) Token: 0x06018812 RID: 100370 RVA: 0x000CE005 File Offset: 0x000CC205
			public unsafe static Action<float, float> __9__34_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D79 RID: 32121
			// (get) Token: 0x06018813 RID: 100371 RVA: 0x005C0610 File Offset: 0x005BE810
			// (set) Token: 0x06018814 RID: 100372 RVA: 0x000CE017 File Offset: 0x000CC217
			public unsafe static Action<float, float> __9__34_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D7A RID: 32122
			// (get) Token: 0x06018815 RID: 100373 RVA: 0x005C0638 File Offset: 0x005BE838
			// (set) Token: 0x06018816 RID: 100374 RVA: 0x000CE029 File Offset: 0x000CC229
			public unsafe static Action<float, float> __9__34_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D7B RID: 32123
			// (get) Token: 0x06018817 RID: 100375 RVA: 0x005C0660 File Offset: 0x005BE860
			// (set) Token: 0x06018818 RID: 100376 RVA: 0x000CE03B File Offset: 0x000CC23B
			public unsafe static Action<double, double> __9__34_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D7C RID: 32124
			// (get) Token: 0x06018819 RID: 100377 RVA: 0x005C0688 File Offset: 0x005BE888
			// (set) Token: 0x0601881A RID: 100378 RVA: 0x000CE04D File Offset: 0x000CC24D
			public unsafe static Action<float, float> __9__34_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D7D RID: 32125
			// (get) Token: 0x0601881B RID: 100379 RVA: 0x005C06B0 File Offset: 0x005BE8B0
			// (set) Token: 0x0601881C RID: 100380 RVA: 0x000CE05F File Offset: 0x000CC25F
			public unsafe static Action<double, double> __9__34_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D7E RID: 32126
			// (get) Token: 0x0601881D RID: 100381 RVA: 0x005C06D8 File Offset: 0x005BE8D8
			// (set) Token: 0x0601881E RID: 100382 RVA: 0x000CE071 File Offset: 0x000CC271
			public unsafe static Action<GordoV01, GordoV01> __9__34_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GordoV01, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D7F RID: 32127
			// (get) Token: 0x0601881F RID: 100383 RVA: 0x005C0700 File Offset: 0x005BE900
			// (set) Token: 0x06018820 RID: 100384 RVA: 0x000CE083 File Offset: 0x000CC283
			public unsafe static Action<ResourceWaterV01, ResourceWaterV01> __9__34_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResourceWaterV01, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D80 RID: 32128
			// (get) Token: 0x06018821 RID: 100385 RVA: 0x005C0728 File Offset: 0x005BE928
			// (set) Token: 0x06018822 RID: 100386 RVA: 0x000CE095 File Offset: 0x000CC295
			public unsafe static Action<PlacedGadgetV01, PlacedGadgetV01> __9__34_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<PlacedGadgetV01, PlacedGadgetV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D81 RID: 32129
			// (get) Token: 0x06018823 RID: 100387 RVA: 0x005C0750 File Offset: 0x005BE950
			// (set) Token: 0x06018824 RID: 100388 RVA: 0x000CE0A7 File Offset: 0x000CC2A7
			public unsafe static Action<TreasurePodV01, TreasurePodV01> __9__34_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TreasurePodV01, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D82 RID: 32130
			// (get) Token: 0x06018825 RID: 100389 RVA: 0x005C0778 File Offset: 0x005BE978
			// (set) Token: 0x06018826 RID: 100390 RVA: 0x000CE0B9 File Offset: 0x000CC2B9
			public unsafe static Action<SwitchHandler.State, SwitchHandler.State> __9__34_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<SwitchHandler.State, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D83 RID: 32131
			// (get) Token: 0x06018827 RID: 100391 RVA: 0x005C07A0 File Offset: 0x005BE9A0
			// (set) Token: 0x06018828 RID: 100392 RVA: 0x000CE0CB File Offset: 0x000CC2CB
			public unsafe static Action<bool, bool> __9__34_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D84 RID: 32132
			// (get) Token: 0x06018829 RID: 100393 RVA: 0x005C07C8 File Offset: 0x005BE9C8
			// (set) Token: 0x0601882A RID: 100394 RVA: 0x000CE0DD File Offset: 0x000CC2DD
			public unsafe static Action<bool, bool> __9__34_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D85 RID: 32133
			// (get) Token: 0x0601882B RID: 100395 RVA: 0x005C07F0 File Offset: 0x005BE9F0
			// (set) Token: 0x0601882C RID: 100396 RVA: 0x000CE0EF File Offset: 0x000CC2EF
			public unsafe static Action<ResearchDroneV01, ResearchDroneV01> __9__34_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV03.__c.NativeFieldInfoPtr___9__34_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneV01, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV03.__c.NativeFieldInfoPtr___9__34_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FCF3 RID: 64755
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FCF4 RID: 64756
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x0400FCF5 RID: 64757
			private static readonly IntPtr NativeFieldInfoPtr___9__31_1;

			// Token: 0x0400FCF6 RID: 64758
			private static readonly IntPtr NativeFieldInfoPtr___9__31_2;

			// Token: 0x0400FCF7 RID: 64759
			private static readonly IntPtr NativeFieldInfoPtr___9__31_3;

			// Token: 0x0400FCF8 RID: 64760
			private static readonly IntPtr NativeFieldInfoPtr___9__31_4;

			// Token: 0x0400FCF9 RID: 64761
			private static readonly IntPtr NativeFieldInfoPtr___9__31_5;

			// Token: 0x0400FCFA RID: 64762
			private static readonly IntPtr NativeFieldInfoPtr___9__31_6;

			// Token: 0x0400FCFB RID: 64763
			private static readonly IntPtr NativeFieldInfoPtr___9__31_7;

			// Token: 0x0400FCFC RID: 64764
			private static readonly IntPtr NativeFieldInfoPtr___9__31_8;

			// Token: 0x0400FCFD RID: 64765
			private static readonly IntPtr NativeFieldInfoPtr___9__31_9;

			// Token: 0x0400FCFE RID: 64766
			private static readonly IntPtr NativeFieldInfoPtr___9__31_10;

			// Token: 0x0400FCFF RID: 64767
			private static readonly IntPtr NativeFieldInfoPtr___9__31_11;

			// Token: 0x0400FD00 RID: 64768
			private static readonly IntPtr NativeFieldInfoPtr___9__31_12;

			// Token: 0x0400FD01 RID: 64769
			private static readonly IntPtr NativeFieldInfoPtr___9__31_13;

			// Token: 0x0400FD02 RID: 64770
			private static readonly IntPtr NativeFieldInfoPtr___9__31_14;

			// Token: 0x0400FD03 RID: 64771
			private static readonly IntPtr NativeFieldInfoPtr___9__31_15;

			// Token: 0x0400FD04 RID: 64772
			private static readonly IntPtr NativeFieldInfoPtr___9__31_16;

			// Token: 0x0400FD05 RID: 64773
			private static readonly IntPtr NativeFieldInfoPtr___9__31_17;

			// Token: 0x0400FD06 RID: 64774
			private static readonly IntPtr NativeFieldInfoPtr___9__31_18;

			// Token: 0x0400FD07 RID: 64775
			private static readonly IntPtr NativeFieldInfoPtr___9__31_19;

			// Token: 0x0400FD08 RID: 64776
			private static readonly IntPtr NativeFieldInfoPtr___9__31_20;

			// Token: 0x0400FD09 RID: 64777
			private static readonly IntPtr NativeFieldInfoPtr___9__31_21;

			// Token: 0x0400FD0A RID: 64778
			private static readonly IntPtr NativeFieldInfoPtr___9__31_22;

			// Token: 0x0400FD0B RID: 64779
			private static readonly IntPtr NativeFieldInfoPtr___9__31_23;

			// Token: 0x0400FD0C RID: 64780
			private static readonly IntPtr NativeFieldInfoPtr___9__31_24;

			// Token: 0x0400FD0D RID: 64781
			private static readonly IntPtr NativeFieldInfoPtr___9__31_25;

			// Token: 0x0400FD0E RID: 64782
			private static readonly IntPtr NativeFieldInfoPtr___9__31_26;

			// Token: 0x0400FD0F RID: 64783
			private static readonly IntPtr NativeFieldInfoPtr___9__31_27;

			// Token: 0x0400FD10 RID: 64784
			private static readonly IntPtr NativeFieldInfoPtr___9__31_28;

			// Token: 0x0400FD11 RID: 64785
			private static readonly IntPtr NativeFieldInfoPtr___9__31_29;

			// Token: 0x0400FD12 RID: 64786
			private static readonly IntPtr NativeFieldInfoPtr___9__31_30;

			// Token: 0x0400FD13 RID: 64787
			private static readonly IntPtr NativeFieldInfoPtr___9__31_31;

			// Token: 0x0400FD14 RID: 64788
			private static readonly IntPtr NativeFieldInfoPtr___9__31_32;

			// Token: 0x0400FD15 RID: 64789
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x0400FD16 RID: 64790
			private static readonly IntPtr NativeFieldInfoPtr___9__32_1;

			// Token: 0x0400FD17 RID: 64791
			private static readonly IntPtr NativeFieldInfoPtr___9__32_2;

			// Token: 0x0400FD18 RID: 64792
			private static readonly IntPtr NativeFieldInfoPtr___9__32_3;

			// Token: 0x0400FD19 RID: 64793
			private static readonly IntPtr NativeFieldInfoPtr___9__32_4;

			// Token: 0x0400FD1A RID: 64794
			private static readonly IntPtr NativeFieldInfoPtr___9__32_5;

			// Token: 0x0400FD1B RID: 64795
			private static readonly IntPtr NativeFieldInfoPtr___9__32_6;

			// Token: 0x0400FD1C RID: 64796
			private static readonly IntPtr NativeFieldInfoPtr___9__32_7;

			// Token: 0x0400FD1D RID: 64797
			private static readonly IntPtr NativeFieldInfoPtr___9__32_8;

			// Token: 0x0400FD1E RID: 64798
			private static readonly IntPtr NativeFieldInfoPtr___9__32_9;

			// Token: 0x0400FD1F RID: 64799
			private static readonly IntPtr NativeFieldInfoPtr___9__32_10;

			// Token: 0x0400FD20 RID: 64800
			private static readonly IntPtr NativeFieldInfoPtr___9__32_11;

			// Token: 0x0400FD21 RID: 64801
			private static readonly IntPtr NativeFieldInfoPtr___9__32_12;

			// Token: 0x0400FD22 RID: 64802
			private static readonly IntPtr NativeFieldInfoPtr___9__32_13;

			// Token: 0x0400FD23 RID: 64803
			private static readonly IntPtr NativeFieldInfoPtr___9__32_14;

			// Token: 0x0400FD24 RID: 64804
			private static readonly IntPtr NativeFieldInfoPtr___9__32_15;

			// Token: 0x0400FD25 RID: 64805
			private static readonly IntPtr NativeFieldInfoPtr___9__32_16;

			// Token: 0x0400FD26 RID: 64806
			private static readonly IntPtr NativeFieldInfoPtr___9__32_17;

			// Token: 0x0400FD27 RID: 64807
			private static readonly IntPtr NativeFieldInfoPtr___9__32_18;

			// Token: 0x0400FD28 RID: 64808
			private static readonly IntPtr NativeFieldInfoPtr___9__32_19;

			// Token: 0x0400FD29 RID: 64809
			private static readonly IntPtr NativeFieldInfoPtr___9__32_20;

			// Token: 0x0400FD2A RID: 64810
			private static readonly IntPtr NativeFieldInfoPtr___9__32_21;

			// Token: 0x0400FD2B RID: 64811
			private static readonly IntPtr NativeFieldInfoPtr___9__32_22;

			// Token: 0x0400FD2C RID: 64812
			private static readonly IntPtr NativeFieldInfoPtr___9__32_23;

			// Token: 0x0400FD2D RID: 64813
			private static readonly IntPtr NativeFieldInfoPtr___9__32_24;

			// Token: 0x0400FD2E RID: 64814
			private static readonly IntPtr NativeFieldInfoPtr___9__32_25;

			// Token: 0x0400FD2F RID: 64815
			private static readonly IntPtr NativeFieldInfoPtr___9__32_26;

			// Token: 0x0400FD30 RID: 64816
			private static readonly IntPtr NativeFieldInfoPtr___9__32_27;

			// Token: 0x0400FD31 RID: 64817
			private static readonly IntPtr NativeFieldInfoPtr___9__32_28;

			// Token: 0x0400FD32 RID: 64818
			private static readonly IntPtr NativeFieldInfoPtr___9__32_29;

			// Token: 0x0400FD33 RID: 64819
			private static readonly IntPtr NativeFieldInfoPtr___9__32_30;

			// Token: 0x0400FD34 RID: 64820
			private static readonly IntPtr NativeFieldInfoPtr___9__32_31;

			// Token: 0x0400FD35 RID: 64821
			private static readonly IntPtr NativeFieldInfoPtr___9__32_32;

			// Token: 0x0400FD36 RID: 64822
			private static readonly IntPtr NativeFieldInfoPtr___9__34_0;

			// Token: 0x0400FD37 RID: 64823
			private static readonly IntPtr NativeFieldInfoPtr___9__34_1;

			// Token: 0x0400FD38 RID: 64824
			private static readonly IntPtr NativeFieldInfoPtr___9__34_2;

			// Token: 0x0400FD39 RID: 64825
			private static readonly IntPtr NativeFieldInfoPtr___9__34_3;

			// Token: 0x0400FD3A RID: 64826
			private static readonly IntPtr NativeFieldInfoPtr___9__34_4;

			// Token: 0x0400FD3B RID: 64827
			private static readonly IntPtr NativeFieldInfoPtr___9__34_5;

			// Token: 0x0400FD3C RID: 64828
			private static readonly IntPtr NativeFieldInfoPtr___9__34_6;

			// Token: 0x0400FD3D RID: 64829
			private static readonly IntPtr NativeFieldInfoPtr___9__34_7;

			// Token: 0x0400FD3E RID: 64830
			private static readonly IntPtr NativeFieldInfoPtr___9__34_8;

			// Token: 0x0400FD3F RID: 64831
			private static readonly IntPtr NativeFieldInfoPtr___9__34_9;

			// Token: 0x0400FD40 RID: 64832
			private static readonly IntPtr NativeFieldInfoPtr___9__34_10;

			// Token: 0x0400FD41 RID: 64833
			private static readonly IntPtr NativeFieldInfoPtr___9__34_11;

			// Token: 0x0400FD42 RID: 64834
			private static readonly IntPtr NativeFieldInfoPtr___9__34_12;

			// Token: 0x0400FD43 RID: 64835
			private static readonly IntPtr NativeFieldInfoPtr___9__34_13;

			// Token: 0x0400FD44 RID: 64836
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FD45 RID: 64837
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_0_Internal_String_String_0;

			// Token: 0x0400FD46 RID: 64838
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_1_Internal_String_String_0;

			// Token: 0x0400FD47 RID: 64839
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FD48 RID: 64840
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_3_Internal_Single_BinaryReader_0;

			// Token: 0x0400FD49 RID: 64841
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FD4A RID: 64842
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_5_Internal_Single_BinaryReader_0;

			// Token: 0x0400FD4B RID: 64843
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_6_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FD4C RID: 64844
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_7_Internal_Single_BinaryReader_0;

			// Token: 0x0400FD4D RID: 64845
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_8_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FD4E RID: 64846
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_9_Internal_Double_BinaryReader_0;

			// Token: 0x0400FD4F RID: 64847
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_10_Internal_String_BinaryReader_0;

			// Token: 0x0400FD50 RID: 64848
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_11_Internal_Single_BinaryReader_0;

			// Token: 0x0400FD51 RID: 64849
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_12_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FD52 RID: 64850
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_13_Internal_Double_BinaryReader_0;

			// Token: 0x0400FD53 RID: 64851
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_14_Internal_String_BinaryReader_0;

			// Token: 0x0400FD54 RID: 64852
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_15_Internal_GordoV01_BinaryReader_0;

			// Token: 0x0400FD55 RID: 64853
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_16_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FD56 RID: 64854
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_17_Internal_ResourceWaterV01_BinaryReader_0;

			// Token: 0x0400FD57 RID: 64855
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_18_Internal_String_BinaryReader_0;

			// Token: 0x0400FD58 RID: 64856
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_19_Internal_PlacedGadgetV01_BinaryReader_0;

			// Token: 0x0400FD59 RID: 64857
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_20_Internal_String_BinaryReader_0;

			// Token: 0x0400FD5A RID: 64858
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_21_Internal_TreasurePodV01_BinaryReader_0;

			// Token: 0x0400FD5B RID: 64859
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_22_Internal_String_BinaryReader_0;

			// Token: 0x0400FD5C RID: 64860
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_23_Internal_State_BinaryReader_0;

			// Token: 0x0400FD5D RID: 64861
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_24_Internal_String_BinaryReader_0;

			// Token: 0x0400FD5E RID: 64862
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_25_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FD5F RID: 64863
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_26_Internal_String_BinaryReader_0;

			// Token: 0x0400FD60 RID: 64864
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_27_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FD61 RID: 64865
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_28_Internal_String_BinaryReader_0;

			// Token: 0x0400FD62 RID: 64866
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_29_Internal_ResearchDroneV01_BinaryReader_0;

			// Token: 0x0400FD63 RID: 64867
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_30_Internal_String_String_0;

			// Token: 0x0400FD64 RID: 64868
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_31_Internal_String_BinaryReader_0;

			// Token: 0x0400FD65 RID: 64869
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__31_32_Internal_ResourceNodeV01_BinaryReader_0;

			// Token: 0x0400FD66 RID: 64870
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_0_Internal_String_String_0;

			// Token: 0x0400FD67 RID: 64871
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_1_Internal_String_String_0;

			// Token: 0x0400FD68 RID: 64872
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FD69 RID: 64873
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_3_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FD6A RID: 64874
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FD6B RID: 64875
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_5_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FD6C RID: 64876
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_6_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FD6D RID: 64877
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_7_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FD6E RID: 64878
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_8_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FD6F RID: 64879
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_9_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FD70 RID: 64880
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_10_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FD71 RID: 64881
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_11_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FD72 RID: 64882
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_12_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FD73 RID: 64883
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_13_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FD74 RID: 64884
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_14_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FD75 RID: 64885
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_15_Internal_Void_BinaryWriter_GordoV01_0;

			// Token: 0x0400FD76 RID: 64886
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_16_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FD77 RID: 64887
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_17_Internal_Void_BinaryWriter_ResourceWaterV01_0;

			// Token: 0x0400FD78 RID: 64888
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_18_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FD79 RID: 64889
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_19_Internal_Void_BinaryWriter_PlacedGadgetV01_0;

			// Token: 0x0400FD7A RID: 64890
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_20_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FD7B RID: 64891
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_21_Internal_Void_BinaryWriter_TreasurePodV01_0;

			// Token: 0x0400FD7C RID: 64892
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_22_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FD7D RID: 64893
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_23_Internal_Void_BinaryWriter_State_0;

			// Token: 0x0400FD7E RID: 64894
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_24_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FD7F RID: 64895
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_25_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FD80 RID: 64896
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_26_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FD81 RID: 64897
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_27_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FD82 RID: 64898
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_28_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FD83 RID: 64899
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_29_Internal_Void_BinaryWriter_ResearchDroneV01_0;

			// Token: 0x0400FD84 RID: 64900
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_30_Internal_String_String_0;

			// Token: 0x0400FD85 RID: 64901
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_31_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FD86 RID: 64902
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__32_32_Internal_Void_BinaryWriter_ResourceNodeV01_0;

			// Token: 0x0400FD87 RID: 64903
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_0_Internal_Void_Single_Single_0;

			// Token: 0x0400FD88 RID: 64904
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_1_Internal_Void_Single_Single_0;

			// Token: 0x0400FD89 RID: 64905
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_2_Internal_Void_Single_Single_0;

			// Token: 0x0400FD8A RID: 64906
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_3_Internal_Void_Double_Double_0;

			// Token: 0x0400FD8B RID: 64907
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_4_Internal_Void_Single_Single_0;

			// Token: 0x0400FD8C RID: 64908
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_5_Internal_Void_Double_Double_0;

			// Token: 0x0400FD8D RID: 64909
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_6_Internal_Void_GordoV01_GordoV01_0;

			// Token: 0x0400FD8E RID: 64910
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_7_Internal_Void_ResourceWaterV01_ResourceWaterV01_0;

			// Token: 0x0400FD8F RID: 64911
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_8_Internal_Void_PlacedGadgetV01_PlacedGadgetV01_0;

			// Token: 0x0400FD90 RID: 64912
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_9_Internal_Void_TreasurePodV01_TreasurePodV01_0;

			// Token: 0x0400FD91 RID: 64913
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_10_Internal_Void_State_State_0;

			// Token: 0x0400FD92 RID: 64914
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_11_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FD93 RID: 64915
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_12_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FD94 RID: 64916
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__34_13_Internal_Void_ResearchDroneV01_ResearchDroneV01_0;
		}
	}
}
