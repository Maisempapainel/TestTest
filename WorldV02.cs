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
	// Token: 0x02000B00 RID: 2816
	public class WorldV02 : VersionedPersistedDataSet<WorldV01>
	{
		// Token: 0x0600E740 RID: 59200 RVA: 0x003C9334 File Offset: 0x003C7534
		// Note: this type is marked as 'beforefieldinit'.
		static WorldV02()
		{
			Il2CppClassPointerStore<WorldV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WorldV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV02>.NativeClassPtr);
			WorldV02.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "WorldTime");
			WorldV02.NativeFieldInfoPtr_WorldTimeStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "WorldTimeStart");
			WorldV02.NativeFieldInfoPtr_WorldTimeFastForwarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "WorldTimeFastForwarded");
			WorldV02.NativeFieldInfoPtr_EconSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "EconSeed");
			WorldV02.NativeFieldInfoPtr_DailyOfferCreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "DailyOfferCreateTime");
			WorldV02.NativeFieldInfoPtr_LastOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "LastOfferRancherIds");
			WorldV02.NativeFieldInfoPtr_PendingOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "PendingOfferRancherIds");
			WorldV02.NativeFieldInfoPtr_WeatherUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "WeatherUntil");
			WorldV02.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "Weather");
			WorldV02.NativeFieldInfoPtr_EconSaturations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "EconSaturations");
			WorldV02.NativeFieldInfoPtr_AnimalSpawnerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "AnimalSpawnerTimes");
			WorldV02.NativeFieldInfoPtr_LiquidSourceUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "LiquidSourceUnits");
			WorldV02.NativeFieldInfoPtr_SpawnerTriggerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "SpawnerTriggerTimes");
			WorldV02.NativeFieldInfoPtr_Gordos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "Gordos");
			WorldV02.NativeFieldInfoPtr_ResourceSpawnerWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "ResourceSpawnerWater");
			WorldV02.NativeFieldInfoPtr_PlacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "PlacedGadgets");
			WorldV02.NativeFieldInfoPtr_TreasurePods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "TreasurePods");
			WorldV02.NativeFieldInfoPtr_Switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "Switches");
			WorldV02.NativeFieldInfoPtr_PuzzleSlotsFilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "PuzzleSlotsFilled");
			WorldV02.NativeFieldInfoPtr_OccupiedPhaseSites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "OccupiedPhaseSites");
			WorldV02.NativeFieldInfoPtr_ActiveGingerPatches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "ActiveGingerPatches");
			WorldV02.NativeFieldInfoPtr_ResearchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "ResearchDrones");
			WorldV02.NativeFieldInfoPtr_ResourceNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "ResourceNodes");
			WorldV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, 100691195);
			WorldV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, 100691196);
			WorldV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, 100691197);
			WorldV02.NativeMethodInfoPtr__ctor_Public_Void_WorldV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, 100691198);
			WorldV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, 100691199);
			WorldV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, 100691200);
			WorldV02.NativeMethodInfoPtr_Load_Public_Static_WorldV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, 100691201);
			WorldV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV02_WorldV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, 100691202);
			WorldV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, 100691203);
		}

		// Token: 0x17004A1D RID: 18973
		// (get) Token: 0x0600E741 RID: 59201 RVA: 0x003C95E4 File Offset: 0x003C77E4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 290822, XrefRangeEnd = 290824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004A1E RID: 18974
		// (get) Token: 0x0600E742 RID: 59202 RVA: 0x003C9628 File Offset: 0x003C7828
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E743 RID: 59203 RVA: 0x003C9670 File Offset: 0x003C7870
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 290824, XrefRangeEnd = 290827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E744 RID: 59204 RVA: 0x003C96AC File Offset: 0x003C78AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 290830, RefRangeEnd = 290831, XrefRangeStart = 290827, XrefRangeEnd = 290830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV02(WorldV01 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.NativeMethodInfoPtr__ctor_Public_Void_WorldV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E745 RID: 59205 RVA: 0x003C96F8 File Offset: 0x003C78F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 290831, XrefRangeEnd = 291283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E746 RID: 59206 RVA: 0x003C9748 File Offset: 0x003C7948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291283, XrefRangeEnd = 291720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E747 RID: 59207 RVA: 0x003C9798 File Offset: 0x003C7998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291720, XrefRangeEnd = 291727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WorldV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.NativeMethodInfoPtr_Load_Public_Static_WorldV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldV02>(intPtr3) : null;
		}

		// Token: 0x0600E748 RID: 59208 RVA: 0x003C97DC File Offset: 0x003C79DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291727, XrefRangeEnd = 291964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WorldV02 expected, WorldV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV02_WorldV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E749 RID: 59209 RVA: 0x003C9824 File Offset: 0x003C7A24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 291964, XrefRangeEnd = 291980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(WorldV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E74A RID: 59210 RVA: 0x0007C2FF File Offset: 0x0007A4FF
		public WorldV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004A06 RID: 18950
		// (get) Token: 0x0600E74B RID: 59211 RVA: 0x003C9874 File Offset: 0x003C7A74
		// (set) Token: 0x0600E74C RID: 59212 RVA: 0x0007C308 File Offset: 0x0007A508
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x17004A07 RID: 18951
		// (get) Token: 0x0600E74D RID: 59213 RVA: 0x003C989C File Offset: 0x003C7A9C
		// (set) Token: 0x0600E74E RID: 59214 RVA: 0x0007C323 File Offset: 0x0007A523
		public unsafe double WorldTimeStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_WorldTimeStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_WorldTimeStart)) = value;
			}
		}

		// Token: 0x17004A08 RID: 18952
		// (get) Token: 0x0600E74F RID: 59215 RVA: 0x003C98C4 File Offset: 0x003C7AC4
		// (set) Token: 0x0600E750 RID: 59216 RVA: 0x0007C33E File Offset: 0x0007A53E
		public unsafe double WorldTimeFastForwarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_WorldTimeFastForwarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_WorldTimeFastForwarded)) = value;
			}
		}

		// Token: 0x17004A09 RID: 18953
		// (get) Token: 0x0600E751 RID: 59217 RVA: 0x003C98EC File Offset: 0x003C7AEC
		// (set) Token: 0x0600E752 RID: 59218 RVA: 0x0007C359 File Offset: 0x0007A559
		public unsafe float EconSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_EconSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_EconSeed)) = value;
			}
		}

		// Token: 0x17004A0A RID: 18954
		// (get) Token: 0x0600E753 RID: 59219 RVA: 0x003C9914 File Offset: 0x003C7B14
		// (set) Token: 0x0600E754 RID: 59220 RVA: 0x0007C374 File Offset: 0x0007A574
		public unsafe double DailyOfferCreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_DailyOfferCreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_DailyOfferCreateTime)) = value;
			}
		}

		// Token: 0x17004A0B RID: 18955
		// (get) Token: 0x0600E755 RID: 59221 RVA: 0x003C993C File Offset: 0x003C7B3C
		// (set) Token: 0x0600E756 RID: 59222 RVA: 0x0007C38F File Offset: 0x0007A58F
		public unsafe List<string> LastOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_LastOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_LastOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A0C RID: 18956
		// (get) Token: 0x0600E757 RID: 59223 RVA: 0x003C996C File Offset: 0x003C7B6C
		// (set) Token: 0x0600E758 RID: 59224 RVA: 0x0007C3AE File Offset: 0x0007A5AE
		public unsafe List<string> PendingOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_PendingOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_PendingOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A0D RID: 18957
		// (get) Token: 0x0600E759 RID: 59225 RVA: 0x003C999C File Offset: 0x003C7B9C
		// (set) Token: 0x0600E75A RID: 59226 RVA: 0x0007C3CD File Offset: 0x0007A5CD
		public unsafe double WeatherUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_WeatherUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_WeatherUntil)) = value;
			}
		}

		// Token: 0x17004A0E RID: 18958
		// (get) Token: 0x0600E75B RID: 59227 RVA: 0x003C99C4 File Offset: 0x003C7BC4
		// (set) Token: 0x0600E75C RID: 59228 RVA: 0x0007C3E8 File Offset: 0x0007A5E8
		public unsafe AmbianceDirector.Weather Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_Weather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_Weather)) = value;
			}
		}

		// Token: 0x17004A0F RID: 18959
		// (get) Token: 0x0600E75D RID: 59229 RVA: 0x003C99EC File Offset: 0x003C7BEC
		// (set) Token: 0x0600E75E RID: 59230 RVA: 0x0007C403 File Offset: 0x0007A603
		public unsafe Dictionary<int, float> EconSaturations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_EconSaturations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_EconSaturations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A10 RID: 18960
		// (get) Token: 0x0600E75F RID: 59231 RVA: 0x003C9A1C File Offset: 0x003C7C1C
		// (set) Token: 0x0600E760 RID: 59232 RVA: 0x0007C422 File Offset: 0x0007A622
		public unsafe Dictionary<Vector3V01, double> AnimalSpawnerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_AnimalSpawnerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_AnimalSpawnerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A11 RID: 18961
		// (get) Token: 0x0600E761 RID: 59233 RVA: 0x003C9A4C File Offset: 0x003C7C4C
		// (set) Token: 0x0600E762 RID: 59234 RVA: 0x0007C441 File Offset: 0x0007A641
		public unsafe Dictionary<string, float> LiquidSourceUnits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_LiquidSourceUnits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_LiquidSourceUnits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A12 RID: 18962
		// (get) Token: 0x0600E763 RID: 59235 RVA: 0x003C9A7C File Offset: 0x003C7C7C
		// (set) Token: 0x0600E764 RID: 59236 RVA: 0x0007C460 File Offset: 0x0007A660
		public unsafe Dictionary<Vector3V01, double> SpawnerTriggerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_SpawnerTriggerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_SpawnerTriggerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A13 RID: 18963
		// (get) Token: 0x0600E765 RID: 59237 RVA: 0x003C9AAC File Offset: 0x003C7CAC
		// (set) Token: 0x0600E766 RID: 59238 RVA: 0x0007C47F File Offset: 0x0007A67F
		public unsafe Dictionary<string, GordoV01> Gordos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_Gordos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_Gordos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A14 RID: 18964
		// (get) Token: 0x0600E767 RID: 59239 RVA: 0x003C9ADC File Offset: 0x003C7CDC
		// (set) Token: 0x0600E768 RID: 59240 RVA: 0x0007C49E File Offset: 0x0007A69E
		public unsafe Dictionary<Vector3V01, ResourceWaterV01> ResourceSpawnerWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_ResourceSpawnerWater);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, ResourceWaterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_ResourceSpawnerWater), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A15 RID: 18965
		// (get) Token: 0x0600E769 RID: 59241 RVA: 0x003C9B0C File Offset: 0x003C7D0C
		// (set) Token: 0x0600E76A RID: 59242 RVA: 0x0007C4BD File Offset: 0x0007A6BD
		public unsafe Dictionary<string, PlacedGadgetV01> PlacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_PlacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PlacedGadgetV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_PlacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A16 RID: 18966
		// (get) Token: 0x0600E76B RID: 59243 RVA: 0x003C9B3C File Offset: 0x003C7D3C
		// (set) Token: 0x0600E76C RID: 59244 RVA: 0x0007C4DC File Offset: 0x0007A6DC
		public unsafe Dictionary<string, TreasurePodV01> TreasurePods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_TreasurePods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_TreasurePods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A17 RID: 18967
		// (get) Token: 0x0600E76D RID: 59245 RVA: 0x003C9B6C File Offset: 0x003C7D6C
		// (set) Token: 0x0600E76E RID: 59246 RVA: 0x0007C4FB File Offset: 0x0007A6FB
		public unsafe Dictionary<string, SwitchHandler.State> Switches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_Switches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SwitchHandler.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_Switches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A18 RID: 18968
		// (get) Token: 0x0600E76F RID: 59247 RVA: 0x003C9B9C File Offset: 0x003C7D9C
		// (set) Token: 0x0600E770 RID: 59248 RVA: 0x0007C51A File Offset: 0x0007A71A
		public unsafe Dictionary<string, bool> PuzzleSlotsFilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_PuzzleSlotsFilled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_PuzzleSlotsFilled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A19 RID: 18969
		// (get) Token: 0x0600E771 RID: 59249 RVA: 0x003C9BCC File Offset: 0x003C7DCC
		// (set) Token: 0x0600E772 RID: 59250 RVA: 0x0007C539 File Offset: 0x0007A739
		public unsafe Dictionary<string, bool> OccupiedPhaseSites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_OccupiedPhaseSites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_OccupiedPhaseSites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A1A RID: 18970
		// (get) Token: 0x0600E773 RID: 59251 RVA: 0x003C9BFC File Offset: 0x003C7DFC
		// (set) Token: 0x0600E774 RID: 59252 RVA: 0x0007C558 File Offset: 0x0007A758
		public unsafe List<string> ActiveGingerPatches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_ActiveGingerPatches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_ActiveGingerPatches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A1B RID: 18971
		// (get) Token: 0x0600E775 RID: 59253 RVA: 0x003C9C2C File Offset: 0x003C7E2C
		// (set) Token: 0x0600E776 RID: 59254 RVA: 0x0007C577 File Offset: 0x0007A777
		public unsafe Dictionary<string, ResearchDroneV01> ResearchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_ResearchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_ResearchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A1C RID: 18972
		// (get) Token: 0x0600E777 RID: 59255 RVA: 0x003C9C5C File Offset: 0x003C7E5C
		// (set) Token: 0x0600E778 RID: 59256 RVA: 0x0007C596 File Offset: 0x0007A796
		public unsafe Dictionary<string, ResourceNodeV01> ResourceNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_ResourceNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceNodeV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV02.NativeFieldInfoPtr_ResourceNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009643 RID: 38467
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x04009644 RID: 38468
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeStart;

		// Token: 0x04009645 RID: 38469
		private static readonly IntPtr NativeFieldInfoPtr_WorldTimeFastForwarded;

		// Token: 0x04009646 RID: 38470
		private static readonly IntPtr NativeFieldInfoPtr_EconSeed;

		// Token: 0x04009647 RID: 38471
		private static readonly IntPtr NativeFieldInfoPtr_DailyOfferCreateTime;

		// Token: 0x04009648 RID: 38472
		private static readonly IntPtr NativeFieldInfoPtr_LastOfferRancherIds;

		// Token: 0x04009649 RID: 38473
		private static readonly IntPtr NativeFieldInfoPtr_PendingOfferRancherIds;

		// Token: 0x0400964A RID: 38474
		private static readonly IntPtr NativeFieldInfoPtr_WeatherUntil;

		// Token: 0x0400964B RID: 38475
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x0400964C RID: 38476
		private static readonly IntPtr NativeFieldInfoPtr_EconSaturations;

		// Token: 0x0400964D RID: 38477
		private static readonly IntPtr NativeFieldInfoPtr_AnimalSpawnerTimes;

		// Token: 0x0400964E RID: 38478
		private static readonly IntPtr NativeFieldInfoPtr_LiquidSourceUnits;

		// Token: 0x0400964F RID: 38479
		private static readonly IntPtr NativeFieldInfoPtr_SpawnerTriggerTimes;

		// Token: 0x04009650 RID: 38480
		private static readonly IntPtr NativeFieldInfoPtr_Gordos;

		// Token: 0x04009651 RID: 38481
		private static readonly IntPtr NativeFieldInfoPtr_ResourceSpawnerWater;

		// Token: 0x04009652 RID: 38482
		private static readonly IntPtr NativeFieldInfoPtr_PlacedGadgets;

		// Token: 0x04009653 RID: 38483
		private static readonly IntPtr NativeFieldInfoPtr_TreasurePods;

		// Token: 0x04009654 RID: 38484
		private static readonly IntPtr NativeFieldInfoPtr_Switches;

		// Token: 0x04009655 RID: 38485
		private static readonly IntPtr NativeFieldInfoPtr_PuzzleSlotsFilled;

		// Token: 0x04009656 RID: 38486
		private static readonly IntPtr NativeFieldInfoPtr_OccupiedPhaseSites;

		// Token: 0x04009657 RID: 38487
		private static readonly IntPtr NativeFieldInfoPtr_ActiveGingerPatches;

		// Token: 0x04009658 RID: 38488
		private static readonly IntPtr NativeFieldInfoPtr_ResearchDrones;

		// Token: 0x04009659 RID: 38489
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodes;

		// Token: 0x0400965A RID: 38490
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400965B RID: 38491
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400965C RID: 38492
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400965D RID: 38493
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_WorldV01_0;

		// Token: 0x0400965E RID: 38494
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400965F RID: 38495
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009660 RID: 38496
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WorldV02_BinaryReader_0;

		// Token: 0x04009661 RID: 38497
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV02_WorldV02_0;

		// Token: 0x04009662 RID: 38498
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_WorldV01_0;

		// Token: 0x02001705 RID: 5893
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.WorldV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018661 RID: 99937 RVA: 0x005BA960 File Offset: 0x005B8B60
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr);
				WorldV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9");
				WorldV02.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_0");
				WorldV02.__c.NativeFieldInfoPtr___9__29_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_1");
				WorldV02.__c.NativeFieldInfoPtr___9__29_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_2");
				WorldV02.__c.NativeFieldInfoPtr___9__29_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_3");
				WorldV02.__c.NativeFieldInfoPtr___9__29_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_4");
				WorldV02.__c.NativeFieldInfoPtr___9__29_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_5");
				WorldV02.__c.NativeFieldInfoPtr___9__29_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_6");
				WorldV02.__c.NativeFieldInfoPtr___9__29_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_7");
				WorldV02.__c.NativeFieldInfoPtr___9__29_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_8");
				WorldV02.__c.NativeFieldInfoPtr___9__29_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_9");
				WorldV02.__c.NativeFieldInfoPtr___9__29_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_10");
				WorldV02.__c.NativeFieldInfoPtr___9__29_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_11");
				WorldV02.__c.NativeFieldInfoPtr___9__29_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_12");
				WorldV02.__c.NativeFieldInfoPtr___9__29_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_13");
				WorldV02.__c.NativeFieldInfoPtr___9__29_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_14");
				WorldV02.__c.NativeFieldInfoPtr___9__29_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_15");
				WorldV02.__c.NativeFieldInfoPtr___9__29_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_16");
				WorldV02.__c.NativeFieldInfoPtr___9__29_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_17");
				WorldV02.__c.NativeFieldInfoPtr___9__29_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_18");
				WorldV02.__c.NativeFieldInfoPtr___9__29_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_19");
				WorldV02.__c.NativeFieldInfoPtr___9__29_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_20");
				WorldV02.__c.NativeFieldInfoPtr___9__29_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_21");
				WorldV02.__c.NativeFieldInfoPtr___9__29_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_22");
				WorldV02.__c.NativeFieldInfoPtr___9__29_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_23");
				WorldV02.__c.NativeFieldInfoPtr___9__29_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_24");
				WorldV02.__c.NativeFieldInfoPtr___9__29_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_25");
				WorldV02.__c.NativeFieldInfoPtr___9__29_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_26");
				WorldV02.__c.NativeFieldInfoPtr___9__29_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_27");
				WorldV02.__c.NativeFieldInfoPtr___9__29_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__29_28");
				WorldV02.__c.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_0");
				WorldV02.__c.NativeFieldInfoPtr___9__30_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_1");
				WorldV02.__c.NativeFieldInfoPtr___9__30_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_2");
				WorldV02.__c.NativeFieldInfoPtr___9__30_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_3");
				WorldV02.__c.NativeFieldInfoPtr___9__30_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_4");
				WorldV02.__c.NativeFieldInfoPtr___9__30_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_5");
				WorldV02.__c.NativeFieldInfoPtr___9__30_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_6");
				WorldV02.__c.NativeFieldInfoPtr___9__30_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_7");
				WorldV02.__c.NativeFieldInfoPtr___9__30_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_8");
				WorldV02.__c.NativeFieldInfoPtr___9__30_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_9");
				WorldV02.__c.NativeFieldInfoPtr___9__30_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_10");
				WorldV02.__c.NativeFieldInfoPtr___9__30_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_11");
				WorldV02.__c.NativeFieldInfoPtr___9__30_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_12");
				WorldV02.__c.NativeFieldInfoPtr___9__30_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_13");
				WorldV02.__c.NativeFieldInfoPtr___9__30_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_14");
				WorldV02.__c.NativeFieldInfoPtr___9__30_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_15");
				WorldV02.__c.NativeFieldInfoPtr___9__30_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_16");
				WorldV02.__c.NativeFieldInfoPtr___9__30_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_17");
				WorldV02.__c.NativeFieldInfoPtr___9__30_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_18");
				WorldV02.__c.NativeFieldInfoPtr___9__30_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_19");
				WorldV02.__c.NativeFieldInfoPtr___9__30_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_20");
				WorldV02.__c.NativeFieldInfoPtr___9__30_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_21");
				WorldV02.__c.NativeFieldInfoPtr___9__30_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_22");
				WorldV02.__c.NativeFieldInfoPtr___9__30_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_23");
				WorldV02.__c.NativeFieldInfoPtr___9__30_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_24");
				WorldV02.__c.NativeFieldInfoPtr___9__30_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_25");
				WorldV02.__c.NativeFieldInfoPtr___9__30_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_26");
				WorldV02.__c.NativeFieldInfoPtr___9__30_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_27");
				WorldV02.__c.NativeFieldInfoPtr___9__30_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__30_28");
				WorldV02.__c.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_0");
				WorldV02.__c.NativeFieldInfoPtr___9__32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_1");
				WorldV02.__c.NativeFieldInfoPtr___9__32_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_2");
				WorldV02.__c.NativeFieldInfoPtr___9__32_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_3");
				WorldV02.__c.NativeFieldInfoPtr___9__32_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_4");
				WorldV02.__c.NativeFieldInfoPtr___9__32_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_5");
				WorldV02.__c.NativeFieldInfoPtr___9__32_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_6");
				WorldV02.__c.NativeFieldInfoPtr___9__32_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_7");
				WorldV02.__c.NativeFieldInfoPtr___9__32_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_8");
				WorldV02.__c.NativeFieldInfoPtr___9__32_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_9");
				WorldV02.__c.NativeFieldInfoPtr___9__32_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_10");
				WorldV02.__c.NativeFieldInfoPtr___9__32_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, "<>9__32_11");
				WorldV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691205);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691206);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691207);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691208);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_3_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691209);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_4_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691210);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_5_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691211);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_6_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691212);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_7_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691213);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_8_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691214);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_9_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691215);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_10_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691216);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_11_Internal_GordoV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691217);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_12_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691218);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_13_Internal_ResourceWaterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691219);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_14_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691220);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_15_Internal_PlacedGadgetV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691221);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_16_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691222);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_17_Internal_TreasurePodV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691223);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_18_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691224);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_19_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691225);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_20_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691226);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_21_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691227);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_22_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691228);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_23_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691229);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_24_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691230);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_25_Internal_ResearchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691231);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_26_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691232);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_27_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691233);
				WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_28_Internal_ResourceNodeV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691234);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691235);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691236);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691237);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691238);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691239);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_5_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691240);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_6_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691241);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_7_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691242);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_8_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691243);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_9_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691244);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_10_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691245);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_11_Internal_Void_BinaryWriter_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691246);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_12_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691247);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_13_Internal_Void_BinaryWriter_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691248);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_14_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691249);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_15_Internal_Void_BinaryWriter_PlacedGadgetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691250);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_16_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691251);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_17_Internal_Void_BinaryWriter_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691252);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_18_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691253);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_19_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691254);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_20_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691255);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_21_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691256);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_22_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691257);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_23_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691258);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_24_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691259);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_25_Internal_Void_BinaryWriter_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691260);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_26_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691261);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_27_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691262);
				WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_28_Internal_Void_BinaryWriter_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691263);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_0_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691264);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_1_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691265);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_2_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691266);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691267);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_4_Internal_Void_GordoV01_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691268);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_5_Internal_Void_ResourceWaterV01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691269);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_6_Internal_Void_PlacedGadgetV01_PlacedGadgetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691270);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_7_Internal_Void_TreasurePodV01_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691271);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_8_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691272);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_9_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691273);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_10_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691274);
				WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_11_Internal_Void_ResearchDroneV01_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr, 100691275);
			}

			// Token: 0x06018662 RID: 99938 RVA: 0x005BB4A4 File Offset: 0x005B96A4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018663 RID: 99939 RVA: 0x005BB4E0 File Offset: 0x005B96E0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018664 RID: 99940 RVA: 0x005BB528 File Offset: 0x005B9728
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018665 RID: 99941 RVA: 0x005BB570 File Offset: 0x005B9770
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__29_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018666 RID: 99942 RVA: 0x005BB5C0 File Offset: 0x005B97C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__29_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_3_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018667 RID: 99943 RVA: 0x005BB610 File Offset: 0x005B9810
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__29_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_4_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018668 RID: 99944 RVA: 0x005BB660 File Offset: 0x005B9860
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__29_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_5_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018669 RID: 99945 RVA: 0x005BB6B0 File Offset: 0x005B98B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_6(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_6_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601866A RID: 99946 RVA: 0x005BB6F8 File Offset: 0x005B98F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__29_7(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_7_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601866B RID: 99947 RVA: 0x005BB748 File Offset: 0x005B9948
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__29_8(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_8_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x0601866C RID: 99948 RVA: 0x005BB798 File Offset: 0x005B9998
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__29_9(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_9_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601866D RID: 99949 RVA: 0x005BB7E8 File Offset: 0x005B99E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_10(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_10_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601866E RID: 99950 RVA: 0x005BB830 File Offset: 0x005B9A30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GordoV01 _LoadData_b__29_11(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_11_Internal_GordoV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoV01>(intPtr3) : null;
			}

			// Token: 0x0601866F RID: 99951 RVA: 0x005BB880 File Offset: 0x005B9A80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__29_12(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_12_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018670 RID: 99952 RVA: 0x005BB8D0 File Offset: 0x005B9AD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceWaterV01 _LoadData_b__29_13(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_13_Internal_ResourceWaterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceWaterV01>(intPtr3) : null;
			}

			// Token: 0x06018671 RID: 99953 RVA: 0x005BB920 File Offset: 0x005B9B20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_14(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_14_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018672 RID: 99954 RVA: 0x005BB968 File Offset: 0x005B9B68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV01 _LoadData_b__29_15(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_15_Internal_PlacedGadgetV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV01>(intPtr3) : null;
			}

			// Token: 0x06018673 RID: 99955 RVA: 0x005BB9B8 File Offset: 0x005B9BB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_16(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_16_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018674 RID: 99956 RVA: 0x005BBA00 File Offset: 0x005B9C00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreasurePodV01 _LoadData_b__29_17(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_17_Internal_TreasurePodV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodV01>(intPtr3) : null;
			}

			// Token: 0x06018675 RID: 99957 RVA: 0x005BBA50 File Offset: 0x005B9C50
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_18(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_18_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018676 RID: 99958 RVA: 0x005BBA98 File Offset: 0x005B9C98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SwitchHandler.State _LoadData_b__29_19(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_19_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018677 RID: 99959 RVA: 0x005BBAE8 File Offset: 0x005B9CE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_20(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_20_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018678 RID: 99960 RVA: 0x005BBB30 File Offset: 0x005B9D30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__29_21(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_21_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018679 RID: 99961 RVA: 0x005BBB80 File Offset: 0x005B9D80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_22(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_22_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601867A RID: 99962 RVA: 0x005BBBC8 File Offset: 0x005B9DC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__29_23(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_23_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601867B RID: 99963 RVA: 0x005BBC18 File Offset: 0x005B9E18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_24(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_24_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601867C RID: 99964 RVA: 0x005BBC60 File Offset: 0x005B9E60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResearchDroneV01 _LoadData_b__29_25(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_25_Internal_ResearchDroneV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneV01>(intPtr3) : null;
			}

			// Token: 0x0601867D RID: 99965 RVA: 0x005BBCB0 File Offset: 0x005B9EB0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_26(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_26_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601867E RID: 99966 RVA: 0x005BBCF8 File Offset: 0x005B9EF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__29_27(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_27_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601867F RID: 99967 RVA: 0x005BBD40 File Offset: 0x005B9F40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceNodeV01 _LoadData_b__29_28(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__LoadData_b__29_28_Internal_ResourceNodeV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr3) : null;
			}

			// Token: 0x06018680 RID: 99968 RVA: 0x005BBD90 File Offset: 0x005B9F90
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__30_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018681 RID: 99969 RVA: 0x005BBDD8 File Offset: 0x005B9FD8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__30_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018682 RID: 99970 RVA: 0x005BBE20 File Offset: 0x005BA020
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018683 RID: 99971 RVA: 0x005BBE70 File Offset: 0x005BA070
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_3(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018684 RID: 99972 RVA: 0x005BBEC0 File Offset: 0x005BA0C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_4(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018685 RID: 99973 RVA: 0x005BBF14 File Offset: 0x005BA114
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_5(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_5_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018686 RID: 99974 RVA: 0x005BBF64 File Offset: 0x005BA164
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_6(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_6_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018687 RID: 99975 RVA: 0x005BBFB8 File Offset: 0x005BA1B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_7(BinaryWriter w, float val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_7_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018688 RID: 99976 RVA: 0x005BC008 File Offset: 0x005BA208
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_8(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_8_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018689 RID: 99977 RVA: 0x005BC05C File Offset: 0x005BA25C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_9(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_9_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601868A RID: 99978 RVA: 0x005BC0AC File Offset: 0x005BA2AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_10(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_10_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601868B RID: 99979 RVA: 0x005BC100 File Offset: 0x005BA300
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_11(BinaryWriter w, GordoV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_11_Internal_Void_BinaryWriter_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601868C RID: 99980 RVA: 0x005BC154 File Offset: 0x005BA354
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_12(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_12_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601868D RID: 99981 RVA: 0x005BC1A8 File Offset: 0x005BA3A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_13(BinaryWriter w, ResourceWaterV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_13_Internal_Void_BinaryWriter_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601868E RID: 99982 RVA: 0x005BC1FC File Offset: 0x005BA3FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_14(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_14_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601868F RID: 99983 RVA: 0x005BC250 File Offset: 0x005BA450
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_15(BinaryWriter w, PlacedGadgetV01 pg)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_15_Internal_Void_BinaryWriter_PlacedGadgetV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018690 RID: 99984 RVA: 0x005BC2A4 File Offset: 0x005BA4A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_16(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_16_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018691 RID: 99985 RVA: 0x005BC2F8 File Offset: 0x005BA4F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_17(BinaryWriter w, TreasurePodV01 tp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_17_Internal_Void_BinaryWriter_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018692 RID: 99986 RVA: 0x005BC34C File Offset: 0x005BA54C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_18(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_18_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018693 RID: 99987 RVA: 0x005BC3A0 File Offset: 0x005BA5A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_19(BinaryWriter w, SwitchHandler.State val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_19_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018694 RID: 99988 RVA: 0x005BC3F0 File Offset: 0x005BA5F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_20(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_20_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018695 RID: 99989 RVA: 0x005BC444 File Offset: 0x005BA644
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_21(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_21_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018696 RID: 99990 RVA: 0x005BC494 File Offset: 0x005BA694
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_22(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_22_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018697 RID: 99991 RVA: 0x005BC4E8 File Offset: 0x005BA6E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_23(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_23_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018698 RID: 99992 RVA: 0x005BC538 File Offset: 0x005BA738
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_24(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_24_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018699 RID: 99993 RVA: 0x005BC58C File Offset: 0x005BA78C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_25(BinaryWriter w, ResearchDroneV01 drone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drone);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_25_Internal_Void_BinaryWriter_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601869A RID: 99994 RVA: 0x005BC5E0 File Offset: 0x005BA7E0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__30_26(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_26_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601869B RID: 99995 RVA: 0x005BC628 File Offset: 0x005BA828
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_27(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_27_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601869C RID: 99996 RVA: 0x005BC67C File Offset: 0x005BA87C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__30_28(BinaryWriter w, ResourceNodeV01 node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__WriteData_b__30_28_Internal_Void_BinaryWriter_ResourceNodeV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601869D RID: 99997 RVA: 0x005BC6D0 File Offset: 0x005BA8D0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_0(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_0_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601869E RID: 99998 RVA: 0x005BC71C File Offset: 0x005BA91C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_1(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_1_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601869F RID: 99999 RVA: 0x005BC768 File Offset: 0x005BA968
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_2(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_2_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060186A0 RID: 100000 RVA: 0x005BC7B4 File Offset: 0x005BA9B4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060186A1 RID: 100001 RVA: 0x005BC800 File Offset: 0x005BAA00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_4(GordoV01 e, GordoV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_4_Internal_Void_GordoV01_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060186A2 RID: 100002 RVA: 0x005BC854 File Offset: 0x005BAA54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_5(ResourceWaterV01 e, ResourceWaterV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_5_Internal_Void_ResourceWaterV01_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060186A3 RID: 100003 RVA: 0x005BC8A8 File Offset: 0x005BAAA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_6(PlacedGadgetV01 e, PlacedGadgetV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_6_Internal_Void_PlacedGadgetV01_PlacedGadgetV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060186A4 RID: 100004 RVA: 0x005BC8FC File Offset: 0x005BAAFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_7(TreasurePodV01 e, TreasurePodV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_7_Internal_Void_TreasurePodV01_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060186A5 RID: 100005 RVA: 0x005BC950 File Offset: 0x005BAB50
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_8(SwitchHandler.State e, SwitchHandler.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_8_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060186A6 RID: 100006 RVA: 0x005BC99C File Offset: 0x005BAB9C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_9(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_9_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060186A7 RID: 100007 RVA: 0x005BC9E8 File Offset: 0x005BABE8
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_10(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_10_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060186A8 RID: 100008 RVA: 0x005BCA34 File Offset: 0x005BAC34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__32_11(ResearchDroneV01 droneExpected, ResearchDroneV01 droneActual)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneExpected);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneActual);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__32_11_Internal_Void_ResearchDroneV01_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060186A9 RID: 100009 RVA: 0x000CD63F File Offset: 0x000CB83F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007CEE RID: 31982
			// (get) Token: 0x060186AA RID: 100010 RVA: 0x005BCA88 File Offset: 0x005BAC88
			// (set) Token: 0x060186AB RID: 100011 RVA: 0x000CD648 File Offset: 0x000CB848
			public unsafe static WorldV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CEF RID: 31983
			// (get) Token: 0x060186AC RID: 100012 RVA: 0x005BCAB0 File Offset: 0x005BACB0
			// (set) Token: 0x060186AD RID: 100013 RVA: 0x000CD65A File Offset: 0x000CB85A
			public unsafe static Func<string, string> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CF0 RID: 31984
			// (get) Token: 0x060186AE RID: 100014 RVA: 0x005BCAD8 File Offset: 0x005BACD8
			// (set) Token: 0x060186AF RID: 100015 RVA: 0x000CD66C File Offset: 0x000CB86C
			public unsafe static Func<string, string> __9__29_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CF1 RID: 31985
			// (get) Token: 0x060186B0 RID: 100016 RVA: 0x005BCB00 File Offset: 0x005BAD00
			// (set) Token: 0x060186B1 RID: 100017 RVA: 0x000CD67E File Offset: 0x000CB87E
			public unsafe static Func<BinaryReader, int> __9__29_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CF2 RID: 31986
			// (get) Token: 0x060186B2 RID: 100018 RVA: 0x005BCB28 File Offset: 0x005BAD28
			// (set) Token: 0x060186B3 RID: 100019 RVA: 0x000CD690 File Offset: 0x000CB890
			public unsafe static Func<BinaryReader, float> __9__29_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CF3 RID: 31987
			// (get) Token: 0x060186B4 RID: 100020 RVA: 0x005BCB50 File Offset: 0x005BAD50
			// (set) Token: 0x060186B5 RID: 100021 RVA: 0x000CD6A2 File Offset: 0x000CB8A2
			public unsafe static Func<BinaryReader, Vector3V01> __9__29_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CF4 RID: 31988
			// (get) Token: 0x060186B6 RID: 100022 RVA: 0x005BCB78 File Offset: 0x005BAD78
			// (set) Token: 0x060186B7 RID: 100023 RVA: 0x000CD6B4 File Offset: 0x000CB8B4
			public unsafe static Func<BinaryReader, double> __9__29_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CF5 RID: 31989
			// (get) Token: 0x060186B8 RID: 100024 RVA: 0x005BCBA0 File Offset: 0x005BADA0
			// (set) Token: 0x060186B9 RID: 100025 RVA: 0x000CD6C6 File Offset: 0x000CB8C6
			public unsafe static Func<BinaryReader, string> __9__29_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CF6 RID: 31990
			// (get) Token: 0x060186BA RID: 100026 RVA: 0x005BCBC8 File Offset: 0x005BADC8
			// (set) Token: 0x060186BB RID: 100027 RVA: 0x000CD6D8 File Offset: 0x000CB8D8
			public unsafe static Func<BinaryReader, float> __9__29_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CF7 RID: 31991
			// (get) Token: 0x060186BC RID: 100028 RVA: 0x005BCBF0 File Offset: 0x005BADF0
			// (set) Token: 0x060186BD RID: 100029 RVA: 0x000CD6EA File Offset: 0x000CB8EA
			public unsafe static Func<BinaryReader, Vector3V01> __9__29_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CF8 RID: 31992
			// (get) Token: 0x060186BE RID: 100030 RVA: 0x005BCC18 File Offset: 0x005BAE18
			// (set) Token: 0x060186BF RID: 100031 RVA: 0x000CD6FC File Offset: 0x000CB8FC
			public unsafe static Func<BinaryReader, double> __9__29_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CF9 RID: 31993
			// (get) Token: 0x060186C0 RID: 100032 RVA: 0x005BCC40 File Offset: 0x005BAE40
			// (set) Token: 0x060186C1 RID: 100033 RVA: 0x000CD70E File Offset: 0x000CB90E
			public unsafe static Func<BinaryReader, string> __9__29_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CFA RID: 31994
			// (get) Token: 0x060186C2 RID: 100034 RVA: 0x005BCC68 File Offset: 0x005BAE68
			// (set) Token: 0x060186C3 RID: 100035 RVA: 0x000CD720 File Offset: 0x000CB920
			public unsafe static Func<BinaryReader, GordoV01> __9__29_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CFB RID: 31995
			// (get) Token: 0x060186C4 RID: 100036 RVA: 0x005BCC90 File Offset: 0x005BAE90
			// (set) Token: 0x060186C5 RID: 100037 RVA: 0x000CD732 File Offset: 0x000CB932
			public unsafe static Func<BinaryReader, Vector3V01> __9__29_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CFC RID: 31996
			// (get) Token: 0x060186C6 RID: 100038 RVA: 0x005BCCB8 File Offset: 0x005BAEB8
			// (set) Token: 0x060186C7 RID: 100039 RVA: 0x000CD744 File Offset: 0x000CB944
			public unsafe static Func<BinaryReader, ResourceWaterV01> __9__29_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CFD RID: 31997
			// (get) Token: 0x060186C8 RID: 100040 RVA: 0x005BCCE0 File Offset: 0x005BAEE0
			// (set) Token: 0x060186C9 RID: 100041 RVA: 0x000CD756 File Offset: 0x000CB956
			public unsafe static Func<BinaryReader, string> __9__29_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CFE RID: 31998
			// (get) Token: 0x060186CA RID: 100042 RVA: 0x005BCD08 File Offset: 0x005BAF08
			// (set) Token: 0x060186CB RID: 100043 RVA: 0x000CD768 File Offset: 0x000CB968
			public unsafe static Func<BinaryReader, PlacedGadgetV01> __9__29_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PlacedGadgetV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CFF RID: 31999
			// (get) Token: 0x060186CC RID: 100044 RVA: 0x005BCD30 File Offset: 0x005BAF30
			// (set) Token: 0x060186CD RID: 100045 RVA: 0x000CD77A File Offset: 0x000CB97A
			public unsafe static Func<BinaryReader, string> __9__29_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D00 RID: 32000
			// (get) Token: 0x060186CE RID: 100046 RVA: 0x005BCD58 File Offset: 0x005BAF58
			// (set) Token: 0x060186CF RID: 100047 RVA: 0x000CD78C File Offset: 0x000CB98C
			public unsafe static Func<BinaryReader, TreasurePodV01> __9__29_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D01 RID: 32001
			// (get) Token: 0x060186D0 RID: 100048 RVA: 0x005BCD80 File Offset: 0x005BAF80
			// (set) Token: 0x060186D1 RID: 100049 RVA: 0x000CD79E File Offset: 0x000CB99E
			public unsafe static Func<BinaryReader, string> __9__29_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D02 RID: 32002
			// (get) Token: 0x060186D2 RID: 100050 RVA: 0x005BCDA8 File Offset: 0x005BAFA8
			// (set) Token: 0x060186D3 RID: 100051 RVA: 0x000CD7B0 File Offset: 0x000CB9B0
			public unsafe static Func<BinaryReader, SwitchHandler.State> __9__29_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D03 RID: 32003
			// (get) Token: 0x060186D4 RID: 100052 RVA: 0x005BCDD0 File Offset: 0x005BAFD0
			// (set) Token: 0x060186D5 RID: 100053 RVA: 0x000CD7C2 File Offset: 0x000CB9C2
			public unsafe static Func<BinaryReader, string> __9__29_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D04 RID: 32004
			// (get) Token: 0x060186D6 RID: 100054 RVA: 0x005BCDF8 File Offset: 0x005BAFF8
			// (set) Token: 0x060186D7 RID: 100055 RVA: 0x000CD7D4 File Offset: 0x000CB9D4
			public unsafe static Func<BinaryReader, bool> __9__29_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D05 RID: 32005
			// (get) Token: 0x060186D8 RID: 100056 RVA: 0x005BCE20 File Offset: 0x005BB020
			// (set) Token: 0x060186D9 RID: 100057 RVA: 0x000CD7E6 File Offset: 0x000CB9E6
			public unsafe static Func<BinaryReader, string> __9__29_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D06 RID: 32006
			// (get) Token: 0x060186DA RID: 100058 RVA: 0x005BCE48 File Offset: 0x005BB048
			// (set) Token: 0x060186DB RID: 100059 RVA: 0x000CD7F8 File Offset: 0x000CB9F8
			public unsafe static Func<BinaryReader, bool> __9__29_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D07 RID: 32007
			// (get) Token: 0x060186DC RID: 100060 RVA: 0x005BCE70 File Offset: 0x005BB070
			// (set) Token: 0x060186DD RID: 100061 RVA: 0x000CD80A File Offset: 0x000CBA0A
			public unsafe static Func<BinaryReader, string> __9__29_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D08 RID: 32008
			// (get) Token: 0x060186DE RID: 100062 RVA: 0x005BCE98 File Offset: 0x005BB098
			// (set) Token: 0x060186DF RID: 100063 RVA: 0x000CD81C File Offset: 0x000CBA1C
			public unsafe static Func<BinaryReader, ResearchDroneV01> __9__29_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D09 RID: 32009
			// (get) Token: 0x060186E0 RID: 100064 RVA: 0x005BCEC0 File Offset: 0x005BB0C0
			// (set) Token: 0x060186E1 RID: 100065 RVA: 0x000CD82E File Offset: 0x000CBA2E
			public unsafe static Func<string, string> __9__29_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D0A RID: 32010
			// (get) Token: 0x060186E2 RID: 100066 RVA: 0x005BCEE8 File Offset: 0x005BB0E8
			// (set) Token: 0x060186E3 RID: 100067 RVA: 0x000CD840 File Offset: 0x000CBA40
			public unsafe static Func<BinaryReader, string> __9__29_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D0B RID: 32011
			// (get) Token: 0x060186E4 RID: 100068 RVA: 0x005BCF10 File Offset: 0x005BB110
			// (set) Token: 0x060186E5 RID: 100069 RVA: 0x000CD852 File Offset: 0x000CBA52
			public unsafe static Func<BinaryReader, ResourceNodeV01> __9__29_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__29_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__29_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D0C RID: 32012
			// (get) Token: 0x060186E6 RID: 100070 RVA: 0x005BCF38 File Offset: 0x005BB138
			// (set) Token: 0x060186E7 RID: 100071 RVA: 0x000CD864 File Offset: 0x000CBA64
			public unsafe static Func<string, string> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D0D RID: 32013
			// (get) Token: 0x060186E8 RID: 100072 RVA: 0x005BCF60 File Offset: 0x005BB160
			// (set) Token: 0x060186E9 RID: 100073 RVA: 0x000CD876 File Offset: 0x000CBA76
			public unsafe static Func<string, string> __9__30_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D0E RID: 32014
			// (get) Token: 0x060186EA RID: 100074 RVA: 0x005BCF88 File Offset: 0x005BB188
			// (set) Token: 0x060186EB RID: 100075 RVA: 0x000CD888 File Offset: 0x000CBA88
			public unsafe static Action<BinaryWriter, int> __9__30_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D0F RID: 32015
			// (get) Token: 0x060186EC RID: 100076 RVA: 0x005BCFB0 File Offset: 0x005BB1B0
			// (set) Token: 0x060186ED RID: 100077 RVA: 0x000CD89A File Offset: 0x000CBA9A
			public unsafe static Action<BinaryWriter, float> __9__30_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D10 RID: 32016
			// (get) Token: 0x060186EE RID: 100078 RVA: 0x005BCFD8 File Offset: 0x005BB1D8
			// (set) Token: 0x060186EF RID: 100079 RVA: 0x000CD8AC File Offset: 0x000CBAAC
			public unsafe static Action<BinaryWriter, Vector3V01> __9__30_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D11 RID: 32017
			// (get) Token: 0x060186F0 RID: 100080 RVA: 0x005BD000 File Offset: 0x005BB200
			// (set) Token: 0x060186F1 RID: 100081 RVA: 0x000CD8BE File Offset: 0x000CBABE
			public unsafe static Action<BinaryWriter, double> __9__30_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D12 RID: 32018
			// (get) Token: 0x060186F2 RID: 100082 RVA: 0x005BD028 File Offset: 0x005BB228
			// (set) Token: 0x060186F3 RID: 100083 RVA: 0x000CD8D0 File Offset: 0x000CBAD0
			public unsafe static Action<BinaryWriter, string> __9__30_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D13 RID: 32019
			// (get) Token: 0x060186F4 RID: 100084 RVA: 0x005BD050 File Offset: 0x005BB250
			// (set) Token: 0x060186F5 RID: 100085 RVA: 0x000CD8E2 File Offset: 0x000CBAE2
			public unsafe static Action<BinaryWriter, float> __9__30_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D14 RID: 32020
			// (get) Token: 0x060186F6 RID: 100086 RVA: 0x005BD078 File Offset: 0x005BB278
			// (set) Token: 0x060186F7 RID: 100087 RVA: 0x000CD8F4 File Offset: 0x000CBAF4
			public unsafe static Action<BinaryWriter, Vector3V01> __9__30_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D15 RID: 32021
			// (get) Token: 0x060186F8 RID: 100088 RVA: 0x005BD0A0 File Offset: 0x005BB2A0
			// (set) Token: 0x060186F9 RID: 100089 RVA: 0x000CD906 File Offset: 0x000CBB06
			public unsafe static Action<BinaryWriter, double> __9__30_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D16 RID: 32022
			// (get) Token: 0x060186FA RID: 100090 RVA: 0x005BD0C8 File Offset: 0x005BB2C8
			// (set) Token: 0x060186FB RID: 100091 RVA: 0x000CD918 File Offset: 0x000CBB18
			public unsafe static Action<BinaryWriter, string> __9__30_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D17 RID: 32023
			// (get) Token: 0x060186FC RID: 100092 RVA: 0x005BD0F0 File Offset: 0x005BB2F0
			// (set) Token: 0x060186FD RID: 100093 RVA: 0x000CD92A File Offset: 0x000CBB2A
			public unsafe static Action<BinaryWriter, GordoV01> __9__30_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D18 RID: 32024
			// (get) Token: 0x060186FE RID: 100094 RVA: 0x005BD118 File Offset: 0x005BB318
			// (set) Token: 0x060186FF RID: 100095 RVA: 0x000CD93C File Offset: 0x000CBB3C
			public unsafe static Action<BinaryWriter, Vector3V01> __9__30_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D19 RID: 32025
			// (get) Token: 0x06018700 RID: 100096 RVA: 0x005BD140 File Offset: 0x005BB340
			// (set) Token: 0x06018701 RID: 100097 RVA: 0x000CD94E File Offset: 0x000CBB4E
			public unsafe static Action<BinaryWriter, ResourceWaterV01> __9__30_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D1A RID: 32026
			// (get) Token: 0x06018702 RID: 100098 RVA: 0x005BD168 File Offset: 0x005BB368
			// (set) Token: 0x06018703 RID: 100099 RVA: 0x000CD960 File Offset: 0x000CBB60
			public unsafe static Action<BinaryWriter, string> __9__30_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D1B RID: 32027
			// (get) Token: 0x06018704 RID: 100100 RVA: 0x005BD190 File Offset: 0x005BB390
			// (set) Token: 0x06018705 RID: 100101 RVA: 0x000CD972 File Offset: 0x000CBB72
			public unsafe static Action<BinaryWriter, PlacedGadgetV01> __9__30_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, PlacedGadgetV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D1C RID: 32028
			// (get) Token: 0x06018706 RID: 100102 RVA: 0x005BD1B8 File Offset: 0x005BB3B8
			// (set) Token: 0x06018707 RID: 100103 RVA: 0x000CD984 File Offset: 0x000CBB84
			public unsafe static Action<BinaryWriter, string> __9__30_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D1D RID: 32029
			// (get) Token: 0x06018708 RID: 100104 RVA: 0x005BD1E0 File Offset: 0x005BB3E0
			// (set) Token: 0x06018709 RID: 100105 RVA: 0x000CD996 File Offset: 0x000CBB96
			public unsafe static Action<BinaryWriter, TreasurePodV01> __9__30_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D1E RID: 32030
			// (get) Token: 0x0601870A RID: 100106 RVA: 0x005BD208 File Offset: 0x005BB408
			// (set) Token: 0x0601870B RID: 100107 RVA: 0x000CD9A8 File Offset: 0x000CBBA8
			public unsafe static Action<BinaryWriter, string> __9__30_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D1F RID: 32031
			// (get) Token: 0x0601870C RID: 100108 RVA: 0x005BD230 File Offset: 0x005BB430
			// (set) Token: 0x0601870D RID: 100109 RVA: 0x000CD9BA File Offset: 0x000CBBBA
			public unsafe static Action<BinaryWriter, SwitchHandler.State> __9__30_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D20 RID: 32032
			// (get) Token: 0x0601870E RID: 100110 RVA: 0x005BD258 File Offset: 0x005BB458
			// (set) Token: 0x0601870F RID: 100111 RVA: 0x000CD9CC File Offset: 0x000CBBCC
			public unsafe static Action<BinaryWriter, string> __9__30_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D21 RID: 32033
			// (get) Token: 0x06018710 RID: 100112 RVA: 0x005BD280 File Offset: 0x005BB480
			// (set) Token: 0x06018711 RID: 100113 RVA: 0x000CD9DE File Offset: 0x000CBBDE
			public unsafe static Action<BinaryWriter, bool> __9__30_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D22 RID: 32034
			// (get) Token: 0x06018712 RID: 100114 RVA: 0x005BD2A8 File Offset: 0x005BB4A8
			// (set) Token: 0x06018713 RID: 100115 RVA: 0x000CD9F0 File Offset: 0x000CBBF0
			public unsafe static Action<BinaryWriter, string> __9__30_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D23 RID: 32035
			// (get) Token: 0x06018714 RID: 100116 RVA: 0x005BD2D0 File Offset: 0x005BB4D0
			// (set) Token: 0x06018715 RID: 100117 RVA: 0x000CDA02 File Offset: 0x000CBC02
			public unsafe static Action<BinaryWriter, bool> __9__30_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D24 RID: 32036
			// (get) Token: 0x06018716 RID: 100118 RVA: 0x005BD2F8 File Offset: 0x005BB4F8
			// (set) Token: 0x06018717 RID: 100119 RVA: 0x000CDA14 File Offset: 0x000CBC14
			public unsafe static Action<BinaryWriter, string> __9__30_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D25 RID: 32037
			// (get) Token: 0x06018718 RID: 100120 RVA: 0x005BD320 File Offset: 0x005BB520
			// (set) Token: 0x06018719 RID: 100121 RVA: 0x000CDA26 File Offset: 0x000CBC26
			public unsafe static Action<BinaryWriter, ResearchDroneV01> __9__30_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D26 RID: 32038
			// (get) Token: 0x0601871A RID: 100122 RVA: 0x005BD348 File Offset: 0x005BB548
			// (set) Token: 0x0601871B RID: 100123 RVA: 0x000CDA38 File Offset: 0x000CBC38
			public unsafe static Func<string, string> __9__30_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D27 RID: 32039
			// (get) Token: 0x0601871C RID: 100124 RVA: 0x005BD370 File Offset: 0x005BB570
			// (set) Token: 0x0601871D RID: 100125 RVA: 0x000CDA4A File Offset: 0x000CBC4A
			public unsafe static Action<BinaryWriter, string> __9__30_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D28 RID: 32040
			// (get) Token: 0x0601871E RID: 100126 RVA: 0x005BD398 File Offset: 0x005BB598
			// (set) Token: 0x0601871F RID: 100127 RVA: 0x000CDA5C File Offset: 0x000CBC5C
			public unsafe static Action<BinaryWriter, ResourceNodeV01> __9__30_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__30_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__30_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D29 RID: 32041
			// (get) Token: 0x06018720 RID: 100128 RVA: 0x005BD3C0 File Offset: 0x005BB5C0
			// (set) Token: 0x06018721 RID: 100129 RVA: 0x000CDA6E File Offset: 0x000CBC6E
			public unsafe static Action<float, float> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D2A RID: 32042
			// (get) Token: 0x06018722 RID: 100130 RVA: 0x005BD3E8 File Offset: 0x005BB5E8
			// (set) Token: 0x06018723 RID: 100131 RVA: 0x000CDA80 File Offset: 0x000CBC80
			public unsafe static Action<double, double> __9__32_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D2B RID: 32043
			// (get) Token: 0x06018724 RID: 100132 RVA: 0x005BD410 File Offset: 0x005BB610
			// (set) Token: 0x06018725 RID: 100133 RVA: 0x000CDA92 File Offset: 0x000CBC92
			public unsafe static Action<float, float> __9__32_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D2C RID: 32044
			// (get) Token: 0x06018726 RID: 100134 RVA: 0x005BD438 File Offset: 0x005BB638
			// (set) Token: 0x06018727 RID: 100135 RVA: 0x000CDAA4 File Offset: 0x000CBCA4
			public unsafe static Action<double, double> __9__32_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D2D RID: 32045
			// (get) Token: 0x06018728 RID: 100136 RVA: 0x005BD460 File Offset: 0x005BB660
			// (set) Token: 0x06018729 RID: 100137 RVA: 0x000CDAB6 File Offset: 0x000CBCB6
			public unsafe static Action<GordoV01, GordoV01> __9__32_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GordoV01, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D2E RID: 32046
			// (get) Token: 0x0601872A RID: 100138 RVA: 0x005BD488 File Offset: 0x005BB688
			// (set) Token: 0x0601872B RID: 100139 RVA: 0x000CDAC8 File Offset: 0x000CBCC8
			public unsafe static Action<ResourceWaterV01, ResourceWaterV01> __9__32_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResourceWaterV01, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D2F RID: 32047
			// (get) Token: 0x0601872C RID: 100140 RVA: 0x005BD4B0 File Offset: 0x005BB6B0
			// (set) Token: 0x0601872D RID: 100141 RVA: 0x000CDADA File Offset: 0x000CBCDA
			public unsafe static Action<PlacedGadgetV01, PlacedGadgetV01> __9__32_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<PlacedGadgetV01, PlacedGadgetV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D30 RID: 32048
			// (get) Token: 0x0601872E RID: 100142 RVA: 0x005BD4D8 File Offset: 0x005BB6D8
			// (set) Token: 0x0601872F RID: 100143 RVA: 0x000CDAEC File Offset: 0x000CBCEC
			public unsafe static Action<TreasurePodV01, TreasurePodV01> __9__32_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TreasurePodV01, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D31 RID: 32049
			// (get) Token: 0x06018730 RID: 100144 RVA: 0x005BD500 File Offset: 0x005BB700
			// (set) Token: 0x06018731 RID: 100145 RVA: 0x000CDAFE File Offset: 0x000CBCFE
			public unsafe static Action<SwitchHandler.State, SwitchHandler.State> __9__32_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<SwitchHandler.State, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D32 RID: 32050
			// (get) Token: 0x06018732 RID: 100146 RVA: 0x005BD528 File Offset: 0x005BB728
			// (set) Token: 0x06018733 RID: 100147 RVA: 0x000CDB10 File Offset: 0x000CBD10
			public unsafe static Action<bool, bool> __9__32_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D33 RID: 32051
			// (get) Token: 0x06018734 RID: 100148 RVA: 0x005BD550 File Offset: 0x005BB750
			// (set) Token: 0x06018735 RID: 100149 RVA: 0x000CDB22 File Offset: 0x000CBD22
			public unsafe static Action<bool, bool> __9__32_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007D34 RID: 32052
			// (get) Token: 0x06018736 RID: 100150 RVA: 0x005BD578 File Offset: 0x005BB778
			// (set) Token: 0x06018737 RID: 100151 RVA: 0x000CDB34 File Offset: 0x000CBD34
			public unsafe static Action<ResearchDroneV01, ResearchDroneV01> __9__32_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV02.__c.NativeFieldInfoPtr___9__32_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneV01, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV02.__c.NativeFieldInfoPtr___9__32_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FC65 RID: 64613
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FC66 RID: 64614
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x0400FC67 RID: 64615
			private static readonly IntPtr NativeFieldInfoPtr___9__29_1;

			// Token: 0x0400FC68 RID: 64616
			private static readonly IntPtr NativeFieldInfoPtr___9__29_2;

			// Token: 0x0400FC69 RID: 64617
			private static readonly IntPtr NativeFieldInfoPtr___9__29_3;

			// Token: 0x0400FC6A RID: 64618
			private static readonly IntPtr NativeFieldInfoPtr___9__29_4;

			// Token: 0x0400FC6B RID: 64619
			private static readonly IntPtr NativeFieldInfoPtr___9__29_5;

			// Token: 0x0400FC6C RID: 64620
			private static readonly IntPtr NativeFieldInfoPtr___9__29_6;

			// Token: 0x0400FC6D RID: 64621
			private static readonly IntPtr NativeFieldInfoPtr___9__29_7;

			// Token: 0x0400FC6E RID: 64622
			private static readonly IntPtr NativeFieldInfoPtr___9__29_8;

			// Token: 0x0400FC6F RID: 64623
			private static readonly IntPtr NativeFieldInfoPtr___9__29_9;

			// Token: 0x0400FC70 RID: 64624
			private static readonly IntPtr NativeFieldInfoPtr___9__29_10;

			// Token: 0x0400FC71 RID: 64625
			private static readonly IntPtr NativeFieldInfoPtr___9__29_11;

			// Token: 0x0400FC72 RID: 64626
			private static readonly IntPtr NativeFieldInfoPtr___9__29_12;

			// Token: 0x0400FC73 RID: 64627
			private static readonly IntPtr NativeFieldInfoPtr___9__29_13;

			// Token: 0x0400FC74 RID: 64628
			private static readonly IntPtr NativeFieldInfoPtr___9__29_14;

			// Token: 0x0400FC75 RID: 64629
			private static readonly IntPtr NativeFieldInfoPtr___9__29_15;

			// Token: 0x0400FC76 RID: 64630
			private static readonly IntPtr NativeFieldInfoPtr___9__29_16;

			// Token: 0x0400FC77 RID: 64631
			private static readonly IntPtr NativeFieldInfoPtr___9__29_17;

			// Token: 0x0400FC78 RID: 64632
			private static readonly IntPtr NativeFieldInfoPtr___9__29_18;

			// Token: 0x0400FC79 RID: 64633
			private static readonly IntPtr NativeFieldInfoPtr___9__29_19;

			// Token: 0x0400FC7A RID: 64634
			private static readonly IntPtr NativeFieldInfoPtr___9__29_20;

			// Token: 0x0400FC7B RID: 64635
			private static readonly IntPtr NativeFieldInfoPtr___9__29_21;

			// Token: 0x0400FC7C RID: 64636
			private static readonly IntPtr NativeFieldInfoPtr___9__29_22;

			// Token: 0x0400FC7D RID: 64637
			private static readonly IntPtr NativeFieldInfoPtr___9__29_23;

			// Token: 0x0400FC7E RID: 64638
			private static readonly IntPtr NativeFieldInfoPtr___9__29_24;

			// Token: 0x0400FC7F RID: 64639
			private static readonly IntPtr NativeFieldInfoPtr___9__29_25;

			// Token: 0x0400FC80 RID: 64640
			private static readonly IntPtr NativeFieldInfoPtr___9__29_26;

			// Token: 0x0400FC81 RID: 64641
			private static readonly IntPtr NativeFieldInfoPtr___9__29_27;

			// Token: 0x0400FC82 RID: 64642
			private static readonly IntPtr NativeFieldInfoPtr___9__29_28;

			// Token: 0x0400FC83 RID: 64643
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x0400FC84 RID: 64644
			private static readonly IntPtr NativeFieldInfoPtr___9__30_1;

			// Token: 0x0400FC85 RID: 64645
			private static readonly IntPtr NativeFieldInfoPtr___9__30_2;

			// Token: 0x0400FC86 RID: 64646
			private static readonly IntPtr NativeFieldInfoPtr___9__30_3;

			// Token: 0x0400FC87 RID: 64647
			private static readonly IntPtr NativeFieldInfoPtr___9__30_4;

			// Token: 0x0400FC88 RID: 64648
			private static readonly IntPtr NativeFieldInfoPtr___9__30_5;

			// Token: 0x0400FC89 RID: 64649
			private static readonly IntPtr NativeFieldInfoPtr___9__30_6;

			// Token: 0x0400FC8A RID: 64650
			private static readonly IntPtr NativeFieldInfoPtr___9__30_7;

			// Token: 0x0400FC8B RID: 64651
			private static readonly IntPtr NativeFieldInfoPtr___9__30_8;

			// Token: 0x0400FC8C RID: 64652
			private static readonly IntPtr NativeFieldInfoPtr___9__30_9;

			// Token: 0x0400FC8D RID: 64653
			private static readonly IntPtr NativeFieldInfoPtr___9__30_10;

			// Token: 0x0400FC8E RID: 64654
			private static readonly IntPtr NativeFieldInfoPtr___9__30_11;

			// Token: 0x0400FC8F RID: 64655
			private static readonly IntPtr NativeFieldInfoPtr___9__30_12;

			// Token: 0x0400FC90 RID: 64656
			private static readonly IntPtr NativeFieldInfoPtr___9__30_13;

			// Token: 0x0400FC91 RID: 64657
			private static readonly IntPtr NativeFieldInfoPtr___9__30_14;

			// Token: 0x0400FC92 RID: 64658
			private static readonly IntPtr NativeFieldInfoPtr___9__30_15;

			// Token: 0x0400FC93 RID: 64659
			private static readonly IntPtr NativeFieldInfoPtr___9__30_16;

			// Token: 0x0400FC94 RID: 64660
			private static readonly IntPtr NativeFieldInfoPtr___9__30_17;

			// Token: 0x0400FC95 RID: 64661
			private static readonly IntPtr NativeFieldInfoPtr___9__30_18;

			// Token: 0x0400FC96 RID: 64662
			private static readonly IntPtr NativeFieldInfoPtr___9__30_19;

			// Token: 0x0400FC97 RID: 64663
			private static readonly IntPtr NativeFieldInfoPtr___9__30_20;

			// Token: 0x0400FC98 RID: 64664
			private static readonly IntPtr NativeFieldInfoPtr___9__30_21;

			// Token: 0x0400FC99 RID: 64665
			private static readonly IntPtr NativeFieldInfoPtr___9__30_22;

			// Token: 0x0400FC9A RID: 64666
			private static readonly IntPtr NativeFieldInfoPtr___9__30_23;

			// Token: 0x0400FC9B RID: 64667
			private static readonly IntPtr NativeFieldInfoPtr___9__30_24;

			// Token: 0x0400FC9C RID: 64668
			private static readonly IntPtr NativeFieldInfoPtr___9__30_25;

			// Token: 0x0400FC9D RID: 64669
			private static readonly IntPtr NativeFieldInfoPtr___9__30_26;

			// Token: 0x0400FC9E RID: 64670
			private static readonly IntPtr NativeFieldInfoPtr___9__30_27;

			// Token: 0x0400FC9F RID: 64671
			private static readonly IntPtr NativeFieldInfoPtr___9__30_28;

			// Token: 0x0400FCA0 RID: 64672
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x0400FCA1 RID: 64673
			private static readonly IntPtr NativeFieldInfoPtr___9__32_1;

			// Token: 0x0400FCA2 RID: 64674
			private static readonly IntPtr NativeFieldInfoPtr___9__32_2;

			// Token: 0x0400FCA3 RID: 64675
			private static readonly IntPtr NativeFieldInfoPtr___9__32_3;

			// Token: 0x0400FCA4 RID: 64676
			private static readonly IntPtr NativeFieldInfoPtr___9__32_4;

			// Token: 0x0400FCA5 RID: 64677
			private static readonly IntPtr NativeFieldInfoPtr___9__32_5;

			// Token: 0x0400FCA6 RID: 64678
			private static readonly IntPtr NativeFieldInfoPtr___9__32_6;

			// Token: 0x0400FCA7 RID: 64679
			private static readonly IntPtr NativeFieldInfoPtr___9__32_7;

			// Token: 0x0400FCA8 RID: 64680
			private static readonly IntPtr NativeFieldInfoPtr___9__32_8;

			// Token: 0x0400FCA9 RID: 64681
			private static readonly IntPtr NativeFieldInfoPtr___9__32_9;

			// Token: 0x0400FCAA RID: 64682
			private static readonly IntPtr NativeFieldInfoPtr___9__32_10;

			// Token: 0x0400FCAB RID: 64683
			private static readonly IntPtr NativeFieldInfoPtr___9__32_11;

			// Token: 0x0400FCAC RID: 64684
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FCAD RID: 64685
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_0_Internal_String_String_0;

			// Token: 0x0400FCAE RID: 64686
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_1_Internal_String_String_0;

			// Token: 0x0400FCAF RID: 64687
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FCB0 RID: 64688
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_3_Internal_Single_BinaryReader_0;

			// Token: 0x0400FCB1 RID: 64689
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_4_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FCB2 RID: 64690
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_5_Internal_Double_BinaryReader_0;

			// Token: 0x0400FCB3 RID: 64691
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_6_Internal_String_BinaryReader_0;

			// Token: 0x0400FCB4 RID: 64692
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_7_Internal_Single_BinaryReader_0;

			// Token: 0x0400FCB5 RID: 64693
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_8_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FCB6 RID: 64694
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_9_Internal_Double_BinaryReader_0;

			// Token: 0x0400FCB7 RID: 64695
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_10_Internal_String_BinaryReader_0;

			// Token: 0x0400FCB8 RID: 64696
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_11_Internal_GordoV01_BinaryReader_0;

			// Token: 0x0400FCB9 RID: 64697
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_12_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FCBA RID: 64698
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_13_Internal_ResourceWaterV01_BinaryReader_0;

			// Token: 0x0400FCBB RID: 64699
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_14_Internal_String_BinaryReader_0;

			// Token: 0x0400FCBC RID: 64700
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_15_Internal_PlacedGadgetV01_BinaryReader_0;

			// Token: 0x0400FCBD RID: 64701
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_16_Internal_String_BinaryReader_0;

			// Token: 0x0400FCBE RID: 64702
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_17_Internal_TreasurePodV01_BinaryReader_0;

			// Token: 0x0400FCBF RID: 64703
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_18_Internal_String_BinaryReader_0;

			// Token: 0x0400FCC0 RID: 64704
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_19_Internal_State_BinaryReader_0;

			// Token: 0x0400FCC1 RID: 64705
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_20_Internal_String_BinaryReader_0;

			// Token: 0x0400FCC2 RID: 64706
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_21_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FCC3 RID: 64707
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_22_Internal_String_BinaryReader_0;

			// Token: 0x0400FCC4 RID: 64708
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_23_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FCC5 RID: 64709
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_24_Internal_String_BinaryReader_0;

			// Token: 0x0400FCC6 RID: 64710
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_25_Internal_ResearchDroneV01_BinaryReader_0;

			// Token: 0x0400FCC7 RID: 64711
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_26_Internal_String_String_0;

			// Token: 0x0400FCC8 RID: 64712
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_27_Internal_String_BinaryReader_0;

			// Token: 0x0400FCC9 RID: 64713
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__29_28_Internal_ResourceNodeV01_BinaryReader_0;

			// Token: 0x0400FCCA RID: 64714
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_0_Internal_String_String_0;

			// Token: 0x0400FCCB RID: 64715
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_1_Internal_String_String_0;

			// Token: 0x0400FCCC RID: 64716
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FCCD RID: 64717
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_3_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FCCE RID: 64718
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_4_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FCCF RID: 64719
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_5_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FCD0 RID: 64720
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_6_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FCD1 RID: 64721
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_7_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FCD2 RID: 64722
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_8_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FCD3 RID: 64723
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_9_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FCD4 RID: 64724
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_10_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FCD5 RID: 64725
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_11_Internal_Void_BinaryWriter_GordoV01_0;

			// Token: 0x0400FCD6 RID: 64726
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_12_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FCD7 RID: 64727
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_13_Internal_Void_BinaryWriter_ResourceWaterV01_0;

			// Token: 0x0400FCD8 RID: 64728
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_14_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FCD9 RID: 64729
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_15_Internal_Void_BinaryWriter_PlacedGadgetV01_0;

			// Token: 0x0400FCDA RID: 64730
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_16_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FCDB RID: 64731
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_17_Internal_Void_BinaryWriter_TreasurePodV01_0;

			// Token: 0x0400FCDC RID: 64732
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_18_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FCDD RID: 64733
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_19_Internal_Void_BinaryWriter_State_0;

			// Token: 0x0400FCDE RID: 64734
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_20_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FCDF RID: 64735
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_21_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FCE0 RID: 64736
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_22_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FCE1 RID: 64737
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_23_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FCE2 RID: 64738
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_24_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FCE3 RID: 64739
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_25_Internal_Void_BinaryWriter_ResearchDroneV01_0;

			// Token: 0x0400FCE4 RID: 64740
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_26_Internal_String_String_0;

			// Token: 0x0400FCE5 RID: 64741
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_27_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FCE6 RID: 64742
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__30_28_Internal_Void_BinaryWriter_ResourceNodeV01_0;

			// Token: 0x0400FCE7 RID: 64743
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_0_Internal_Void_Single_Single_0;

			// Token: 0x0400FCE8 RID: 64744
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_1_Internal_Void_Double_Double_0;

			// Token: 0x0400FCE9 RID: 64745
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_2_Internal_Void_Single_Single_0;

			// Token: 0x0400FCEA RID: 64746
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_3_Internal_Void_Double_Double_0;

			// Token: 0x0400FCEB RID: 64747
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_4_Internal_Void_GordoV01_GordoV01_0;

			// Token: 0x0400FCEC RID: 64748
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_5_Internal_Void_ResourceWaterV01_ResourceWaterV01_0;

			// Token: 0x0400FCED RID: 64749
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_6_Internal_Void_PlacedGadgetV01_PlacedGadgetV01_0;

			// Token: 0x0400FCEE RID: 64750
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_7_Internal_Void_TreasurePodV01_TreasurePodV01_0;

			// Token: 0x0400FCEF RID: 64751
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_8_Internal_Void_State_State_0;

			// Token: 0x0400FCF0 RID: 64752
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_9_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FCF1 RID: 64753
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_10_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FCF2 RID: 64754
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__32_11_Internal_Void_ResearchDroneV01_ResearchDroneV01_0;
		}
	}
}
