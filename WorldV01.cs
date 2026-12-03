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
	// Token: 0x02000AFF RID: 2815
	public class WorldV01 : PersistedDataSet
	{
		// Token: 0x0600E70D RID: 59149 RVA: 0x003C8B18 File Offset: 0x003C6D18
		// Note: this type is marked as 'beforefieldinit'.
		static WorldV01()
		{
			Il2CppClassPointerStore<WorldV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WorldV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV01>.NativeClassPtr);
			WorldV01.NativeFieldInfoPtr_WorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "WorldTime");
			WorldV01.NativeFieldInfoPtr_EconSeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "EconSeed");
			WorldV01.NativeFieldInfoPtr_DailyOfferCreateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "DailyOfferCreateTime");
			WorldV01.NativeFieldInfoPtr_LastOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "LastOfferRancherIds");
			WorldV01.NativeFieldInfoPtr_PendingOfferRancherIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "PendingOfferRancherIds");
			WorldV01.NativeFieldInfoPtr_WeatherUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "WeatherUntil");
			WorldV01.NativeFieldInfoPtr_Weather = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "Weather");
			WorldV01.NativeFieldInfoPtr_EconSaturations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "EconSaturations");
			WorldV01.NativeFieldInfoPtr_AnimalSpawnerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "AnimalSpawnerTimes");
			WorldV01.NativeFieldInfoPtr_LiquidSourceUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "LiquidSourceUnits");
			WorldV01.NativeFieldInfoPtr_SpawnerTriggerTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "SpawnerTriggerTimes");
			WorldV01.NativeFieldInfoPtr_Gordos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "Gordos");
			WorldV01.NativeFieldInfoPtr_ResourceSpawnerWater = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "ResourceSpawnerWater");
			WorldV01.NativeFieldInfoPtr_PlacedGadgets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "PlacedGadgets");
			WorldV01.NativeFieldInfoPtr_TreasurePods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "TreasurePods");
			WorldV01.NativeFieldInfoPtr_Switches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "Switches");
			WorldV01.NativeFieldInfoPtr_PuzzleSlotsFilled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "PuzzleSlotsFilled");
			WorldV01.NativeFieldInfoPtr_OccupiedPhaseSites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "OccupiedPhaseSites");
			WorldV01.NativeFieldInfoPtr_ActiveGingerPatches = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "ActiveGingerPatches");
			WorldV01.NativeFieldInfoPtr_ResearchDrones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "ResearchDrones");
			WorldV01.NativeFieldInfoPtr_ResourceNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "ResourceNodes");
			WorldV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, 100691116);
			WorldV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, 100691117);
			WorldV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, 100691118);
			WorldV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, 100691119);
			WorldV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, 100691120);
			WorldV01.NativeMethodInfoPtr_Load_Public_Static_WorldV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, 100691121);
			WorldV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV01_WorldV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, 100691122);
		}

		// Token: 0x17004A04 RID: 18948
		// (get) Token: 0x0600E70E RID: 59150 RVA: 0x003C8D78 File Offset: 0x003C6F78
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289685, XrefRangeEnd = 289687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004A05 RID: 18949
		// (get) Token: 0x0600E70F RID: 59151 RVA: 0x003C8DBC File Offset: 0x003C6FBC
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E710 RID: 59152 RVA: 0x003C8E04 File Offset: 0x003C7004
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WorldV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E711 RID: 59153 RVA: 0x003C8E40 File Offset: 0x003C7040
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289687, XrefRangeEnd = 290140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E712 RID: 59154 RVA: 0x003C8E90 File Offset: 0x003C7090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 290140, XrefRangeEnd = 290576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WorldV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E713 RID: 59155 RVA: 0x003C8EE0 File Offset: 0x003C70E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 290581, RefRangeEnd = 290583, XrefRangeStart = 290576, XrefRangeEnd = 290581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WorldV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.NativeMethodInfoPtr_Load_Public_Static_WorldV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WorldV01>(intPtr3) : null;
		}

		// Token: 0x0600E714 RID: 59156 RVA: 0x003C8F24 File Offset: 0x003C7124
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 290820, RefRangeEnd = 290822, XrefRangeStart = 290583, XrefRangeEnd = 290820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WorldV01 expected, WorldV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV01_WorldV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E715 RID: 59157 RVA: 0x0007C07F File Offset: 0x0007A27F
		public WorldV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049EF RID: 18927
		// (get) Token: 0x0600E716 RID: 59158 RVA: 0x003C8F6C File Offset: 0x003C716C
		// (set) Token: 0x0600E717 RID: 59159 RVA: 0x0007C088 File Offset: 0x0007A288
		public unsafe double WorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_WorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_WorldTime)) = value;
			}
		}

		// Token: 0x170049F0 RID: 18928
		// (get) Token: 0x0600E718 RID: 59160 RVA: 0x003C8F94 File Offset: 0x003C7194
		// (set) Token: 0x0600E719 RID: 59161 RVA: 0x0007C0A3 File Offset: 0x0007A2A3
		public unsafe float EconSeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_EconSeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_EconSeed)) = value;
			}
		}

		// Token: 0x170049F1 RID: 18929
		// (get) Token: 0x0600E71A RID: 59162 RVA: 0x003C8FBC File Offset: 0x003C71BC
		// (set) Token: 0x0600E71B RID: 59163 RVA: 0x0007C0BE File Offset: 0x0007A2BE
		public unsafe double DailyOfferCreateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_DailyOfferCreateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_DailyOfferCreateTime)) = value;
			}
		}

		// Token: 0x170049F2 RID: 18930
		// (get) Token: 0x0600E71C RID: 59164 RVA: 0x003C8FE4 File Offset: 0x003C71E4
		// (set) Token: 0x0600E71D RID: 59165 RVA: 0x0007C0D9 File Offset: 0x0007A2D9
		public unsafe List<string> LastOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_LastOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_LastOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049F3 RID: 18931
		// (get) Token: 0x0600E71E RID: 59166 RVA: 0x003C9014 File Offset: 0x003C7214
		// (set) Token: 0x0600E71F RID: 59167 RVA: 0x0007C0F8 File Offset: 0x0007A2F8
		public unsafe List<string> PendingOfferRancherIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_PendingOfferRancherIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_PendingOfferRancherIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049F4 RID: 18932
		// (get) Token: 0x0600E720 RID: 59168 RVA: 0x003C9044 File Offset: 0x003C7244
		// (set) Token: 0x0600E721 RID: 59169 RVA: 0x0007C117 File Offset: 0x0007A317
		public unsafe double WeatherUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_WeatherUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_WeatherUntil)) = value;
			}
		}

		// Token: 0x170049F5 RID: 18933
		// (get) Token: 0x0600E722 RID: 59170 RVA: 0x003C906C File Offset: 0x003C726C
		// (set) Token: 0x0600E723 RID: 59171 RVA: 0x0007C132 File Offset: 0x0007A332
		public unsafe AmbianceDirector.Weather Weather
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_Weather);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_Weather)) = value;
			}
		}

		// Token: 0x170049F6 RID: 18934
		// (get) Token: 0x0600E724 RID: 59172 RVA: 0x003C9094 File Offset: 0x003C7294
		// (set) Token: 0x0600E725 RID: 59173 RVA: 0x0007C14D File Offset: 0x0007A34D
		public unsafe Dictionary<int, float> EconSaturations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_EconSaturations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_EconSaturations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049F7 RID: 18935
		// (get) Token: 0x0600E726 RID: 59174 RVA: 0x003C90C4 File Offset: 0x003C72C4
		// (set) Token: 0x0600E727 RID: 59175 RVA: 0x0007C16C File Offset: 0x0007A36C
		public unsafe Dictionary<Vector3V01, double> AnimalSpawnerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_AnimalSpawnerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_AnimalSpawnerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049F8 RID: 18936
		// (get) Token: 0x0600E728 RID: 59176 RVA: 0x003C90F4 File Offset: 0x003C72F4
		// (set) Token: 0x0600E729 RID: 59177 RVA: 0x0007C18B File Offset: 0x0007A38B
		public unsafe Dictionary<string, float> LiquidSourceUnits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_LiquidSourceUnits);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_LiquidSourceUnits), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049F9 RID: 18937
		// (get) Token: 0x0600E72A RID: 59178 RVA: 0x003C9124 File Offset: 0x003C7324
		// (set) Token: 0x0600E72B RID: 59179 RVA: 0x0007C1AA File Offset: 0x0007A3AA
		public unsafe Dictionary<Vector3V01, double> SpawnerTriggerTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_SpawnerTriggerTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_SpawnerTriggerTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049FA RID: 18938
		// (get) Token: 0x0600E72C RID: 59180 RVA: 0x003C9154 File Offset: 0x003C7354
		// (set) Token: 0x0600E72D RID: 59181 RVA: 0x0007C1C9 File Offset: 0x0007A3C9
		public unsafe Dictionary<string, GordoV01> Gordos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_Gordos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, GordoV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_Gordos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049FB RID: 18939
		// (get) Token: 0x0600E72E RID: 59182 RVA: 0x003C9184 File Offset: 0x003C7384
		// (set) Token: 0x0600E72F RID: 59183 RVA: 0x0007C1E8 File Offset: 0x0007A3E8
		public unsafe Dictionary<Vector3V01, ResourceWaterV01> ResourceSpawnerWater
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_ResourceSpawnerWater);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Vector3V01, ResourceWaterV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_ResourceSpawnerWater), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049FC RID: 18940
		// (get) Token: 0x0600E730 RID: 59184 RVA: 0x003C91B4 File Offset: 0x003C73B4
		// (set) Token: 0x0600E731 RID: 59185 RVA: 0x0007C207 File Offset: 0x0007A407
		public unsafe Dictionary<string, PlacedGadgetV01> PlacedGadgets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_PlacedGadgets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, PlacedGadgetV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_PlacedGadgets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049FD RID: 18941
		// (get) Token: 0x0600E732 RID: 59186 RVA: 0x003C91E4 File Offset: 0x003C73E4
		// (set) Token: 0x0600E733 RID: 59187 RVA: 0x0007C226 File Offset: 0x0007A426
		public unsafe Dictionary<string, TreasurePodV01> TreasurePods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_TreasurePods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TreasurePodV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_TreasurePods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049FE RID: 18942
		// (get) Token: 0x0600E734 RID: 59188 RVA: 0x003C9214 File Offset: 0x003C7414
		// (set) Token: 0x0600E735 RID: 59189 RVA: 0x0007C245 File Offset: 0x0007A445
		public unsafe Dictionary<string, SwitchHandler.State> Switches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_Switches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, SwitchHandler.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_Switches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049FF RID: 18943
		// (get) Token: 0x0600E736 RID: 59190 RVA: 0x003C9244 File Offset: 0x003C7444
		// (set) Token: 0x0600E737 RID: 59191 RVA: 0x0007C264 File Offset: 0x0007A464
		public unsafe Dictionary<string, bool> PuzzleSlotsFilled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_PuzzleSlotsFilled);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_PuzzleSlotsFilled), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A00 RID: 18944
		// (get) Token: 0x0600E738 RID: 59192 RVA: 0x003C9274 File Offset: 0x003C7474
		// (set) Token: 0x0600E739 RID: 59193 RVA: 0x0007C283 File Offset: 0x0007A483
		public unsafe Dictionary<string, bool> OccupiedPhaseSites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_OccupiedPhaseSites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_OccupiedPhaseSites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A01 RID: 18945
		// (get) Token: 0x0600E73A RID: 59194 RVA: 0x003C92A4 File Offset: 0x003C74A4
		// (set) Token: 0x0600E73B RID: 59195 RVA: 0x0007C2A2 File Offset: 0x0007A4A2
		public unsafe List<string> ActiveGingerPatches
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_ActiveGingerPatches);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_ActiveGingerPatches), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A02 RID: 18946
		// (get) Token: 0x0600E73C RID: 59196 RVA: 0x003C92D4 File Offset: 0x003C74D4
		// (set) Token: 0x0600E73D RID: 59197 RVA: 0x0007C2C1 File Offset: 0x0007A4C1
		public unsafe Dictionary<string, ResearchDroneV01> ResearchDrones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_ResearchDrones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResearchDroneV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_ResearchDrones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004A03 RID: 18947
		// (get) Token: 0x0600E73E RID: 59198 RVA: 0x003C9304 File Offset: 0x003C7504
		// (set) Token: 0x0600E73F RID: 59199 RVA: 0x0007C2E0 File Offset: 0x0007A4E0
		public unsafe Dictionary<string, ResourceNodeV01> ResourceNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_ResourceNodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceNodeV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WorldV01.NativeFieldInfoPtr_ResourceNodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009627 RID: 38439
		private static readonly IntPtr NativeFieldInfoPtr_WorldTime;

		// Token: 0x04009628 RID: 38440
		private static readonly IntPtr NativeFieldInfoPtr_EconSeed;

		// Token: 0x04009629 RID: 38441
		private static readonly IntPtr NativeFieldInfoPtr_DailyOfferCreateTime;

		// Token: 0x0400962A RID: 38442
		private static readonly IntPtr NativeFieldInfoPtr_LastOfferRancherIds;

		// Token: 0x0400962B RID: 38443
		private static readonly IntPtr NativeFieldInfoPtr_PendingOfferRancherIds;

		// Token: 0x0400962C RID: 38444
		private static readonly IntPtr NativeFieldInfoPtr_WeatherUntil;

		// Token: 0x0400962D RID: 38445
		private static readonly IntPtr NativeFieldInfoPtr_Weather;

		// Token: 0x0400962E RID: 38446
		private static readonly IntPtr NativeFieldInfoPtr_EconSaturations;

		// Token: 0x0400962F RID: 38447
		private static readonly IntPtr NativeFieldInfoPtr_AnimalSpawnerTimes;

		// Token: 0x04009630 RID: 38448
		private static readonly IntPtr NativeFieldInfoPtr_LiquidSourceUnits;

		// Token: 0x04009631 RID: 38449
		private static readonly IntPtr NativeFieldInfoPtr_SpawnerTriggerTimes;

		// Token: 0x04009632 RID: 38450
		private static readonly IntPtr NativeFieldInfoPtr_Gordos;

		// Token: 0x04009633 RID: 38451
		private static readonly IntPtr NativeFieldInfoPtr_ResourceSpawnerWater;

		// Token: 0x04009634 RID: 38452
		private static readonly IntPtr NativeFieldInfoPtr_PlacedGadgets;

		// Token: 0x04009635 RID: 38453
		private static readonly IntPtr NativeFieldInfoPtr_TreasurePods;

		// Token: 0x04009636 RID: 38454
		private static readonly IntPtr NativeFieldInfoPtr_Switches;

		// Token: 0x04009637 RID: 38455
		private static readonly IntPtr NativeFieldInfoPtr_PuzzleSlotsFilled;

		// Token: 0x04009638 RID: 38456
		private static readonly IntPtr NativeFieldInfoPtr_OccupiedPhaseSites;

		// Token: 0x04009639 RID: 38457
		private static readonly IntPtr NativeFieldInfoPtr_ActiveGingerPatches;

		// Token: 0x0400963A RID: 38458
		private static readonly IntPtr NativeFieldInfoPtr_ResearchDrones;

		// Token: 0x0400963B RID: 38459
		private static readonly IntPtr NativeFieldInfoPtr_ResourceNodes;

		// Token: 0x0400963C RID: 38460
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400963D RID: 38461
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400963E RID: 38462
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400963F RID: 38463
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009640 RID: 38464
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009641 RID: 38465
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WorldV01_BinaryReader_0;

		// Token: 0x04009642 RID: 38466
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WorldV01_WorldV01_0;

		// Token: 0x02001704 RID: 5892
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.WorldV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601858A RID: 99722 RVA: 0x005B7D20 File Offset: 0x005B5F20
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WorldV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr);
				WorldV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9");
				WorldV01.__c.NativeFieldInfoPtr___9__26_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_0");
				WorldV01.__c.NativeFieldInfoPtr___9__26_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_1");
				WorldV01.__c.NativeFieldInfoPtr___9__26_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_2");
				WorldV01.__c.NativeFieldInfoPtr___9__26_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_3");
				WorldV01.__c.NativeFieldInfoPtr___9__26_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_4");
				WorldV01.__c.NativeFieldInfoPtr___9__26_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_5");
				WorldV01.__c.NativeFieldInfoPtr___9__26_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_6");
				WorldV01.__c.NativeFieldInfoPtr___9__26_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_7");
				WorldV01.__c.NativeFieldInfoPtr___9__26_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_8");
				WorldV01.__c.NativeFieldInfoPtr___9__26_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_9");
				WorldV01.__c.NativeFieldInfoPtr___9__26_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_10");
				WorldV01.__c.NativeFieldInfoPtr___9__26_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_11");
				WorldV01.__c.NativeFieldInfoPtr___9__26_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_12");
				WorldV01.__c.NativeFieldInfoPtr___9__26_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_13");
				WorldV01.__c.NativeFieldInfoPtr___9__26_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_14");
				WorldV01.__c.NativeFieldInfoPtr___9__26_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_15");
				WorldV01.__c.NativeFieldInfoPtr___9__26_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_16");
				WorldV01.__c.NativeFieldInfoPtr___9__26_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_17");
				WorldV01.__c.NativeFieldInfoPtr___9__26_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_18");
				WorldV01.__c.NativeFieldInfoPtr___9__26_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_19");
				WorldV01.__c.NativeFieldInfoPtr___9__26_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_20");
				WorldV01.__c.NativeFieldInfoPtr___9__26_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_21");
				WorldV01.__c.NativeFieldInfoPtr___9__26_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_22");
				WorldV01.__c.NativeFieldInfoPtr___9__26_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_23");
				WorldV01.__c.NativeFieldInfoPtr___9__26_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_24");
				WorldV01.__c.NativeFieldInfoPtr___9__26_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_25");
				WorldV01.__c.NativeFieldInfoPtr___9__26_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_26");
				WorldV01.__c.NativeFieldInfoPtr___9__26_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_27");
				WorldV01.__c.NativeFieldInfoPtr___9__26_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__26_28");
				WorldV01.__c.NativeFieldInfoPtr___9__27_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_0");
				WorldV01.__c.NativeFieldInfoPtr___9__27_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_1");
				WorldV01.__c.NativeFieldInfoPtr___9__27_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_2");
				WorldV01.__c.NativeFieldInfoPtr___9__27_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_3");
				WorldV01.__c.NativeFieldInfoPtr___9__27_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_4");
				WorldV01.__c.NativeFieldInfoPtr___9__27_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_5");
				WorldV01.__c.NativeFieldInfoPtr___9__27_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_6");
				WorldV01.__c.NativeFieldInfoPtr___9__27_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_7");
				WorldV01.__c.NativeFieldInfoPtr___9__27_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_8");
				WorldV01.__c.NativeFieldInfoPtr___9__27_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_9");
				WorldV01.__c.NativeFieldInfoPtr___9__27_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_10");
				WorldV01.__c.NativeFieldInfoPtr___9__27_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_11");
				WorldV01.__c.NativeFieldInfoPtr___9__27_12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_12");
				WorldV01.__c.NativeFieldInfoPtr___9__27_13 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_13");
				WorldV01.__c.NativeFieldInfoPtr___9__27_14 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_14");
				WorldV01.__c.NativeFieldInfoPtr___9__27_15 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_15");
				WorldV01.__c.NativeFieldInfoPtr___9__27_16 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_16");
				WorldV01.__c.NativeFieldInfoPtr___9__27_17 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_17");
				WorldV01.__c.NativeFieldInfoPtr___9__27_18 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_18");
				WorldV01.__c.NativeFieldInfoPtr___9__27_19 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_19");
				WorldV01.__c.NativeFieldInfoPtr___9__27_20 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_20");
				WorldV01.__c.NativeFieldInfoPtr___9__27_21 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_21");
				WorldV01.__c.NativeFieldInfoPtr___9__27_22 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_22");
				WorldV01.__c.NativeFieldInfoPtr___9__27_23 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_23");
				WorldV01.__c.NativeFieldInfoPtr___9__27_24 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_24");
				WorldV01.__c.NativeFieldInfoPtr___9__27_25 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_25");
				WorldV01.__c.NativeFieldInfoPtr___9__27_26 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_26");
				WorldV01.__c.NativeFieldInfoPtr___9__27_27 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_27");
				WorldV01.__c.NativeFieldInfoPtr___9__27_28 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__27_28");
				WorldV01.__c.NativeFieldInfoPtr___9__29_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_0");
				WorldV01.__c.NativeFieldInfoPtr___9__29_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_1");
				WorldV01.__c.NativeFieldInfoPtr___9__29_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_2");
				WorldV01.__c.NativeFieldInfoPtr___9__29_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_3");
				WorldV01.__c.NativeFieldInfoPtr___9__29_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_4");
				WorldV01.__c.NativeFieldInfoPtr___9__29_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_5");
				WorldV01.__c.NativeFieldInfoPtr___9__29_6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_6");
				WorldV01.__c.NativeFieldInfoPtr___9__29_7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_7");
				WorldV01.__c.NativeFieldInfoPtr___9__29_8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_8");
				WorldV01.__c.NativeFieldInfoPtr___9__29_9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_9");
				WorldV01.__c.NativeFieldInfoPtr___9__29_10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_10");
				WorldV01.__c.NativeFieldInfoPtr___9__29_11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, "<>9__29_11");
				WorldV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691124);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691125);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691126);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691127);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_3_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691128);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_4_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691129);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_5_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691130);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_6_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691131);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_7_Internal_Single_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691132);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_8_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691133);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_9_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691134);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_10_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691135);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_11_Internal_GordoV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691136);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_12_Internal_Vector3V01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691137);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_13_Internal_ResourceWaterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691138);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_14_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691139);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_15_Internal_PlacedGadgetV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691140);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_16_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691141);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_17_Internal_TreasurePodV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691142);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_18_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691143);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_19_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691144);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_20_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691145);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_21_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691146);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_22_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691147);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_23_Internal_Boolean_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691148);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_24_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691149);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_25_Internal_ResearchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691150);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_26_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691151);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_27_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691152);
				WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_28_Internal_ResourceNodeV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691153);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_0_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691154);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_1_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691155);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691156);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_3_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691157);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_4_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691158);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_5_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691159);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_6_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691160);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_7_Internal_Void_BinaryWriter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691161);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_8_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691162);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_9_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691163);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_10_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691164);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_11_Internal_Void_BinaryWriter_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691165);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_12_Internal_Void_BinaryWriter_Vector3V01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691166);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_13_Internal_Void_BinaryWriter_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691167);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_14_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691168);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_15_Internal_Void_BinaryWriter_PlacedGadgetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691169);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_16_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691170);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_17_Internal_Void_BinaryWriter_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691171);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_18_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691172);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_19_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691173);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_20_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691174);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_21_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691175);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_22_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691176);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_23_Internal_Void_BinaryWriter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691177);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_24_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691178);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_25_Internal_Void_BinaryWriter_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691179);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_26_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691180);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_27_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691181);
				WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_28_Internal_Void_BinaryWriter_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691182);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_0_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691183);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_1_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691184);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_2_Internal_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691185);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691186);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_4_Internal_Void_GordoV01_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691187);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_5_Internal_Void_ResourceWaterV01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691188);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_6_Internal_Void_PlacedGadgetV01_PlacedGadgetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691189);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_7_Internal_Void_TreasurePodV01_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691190);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_8_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691191);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_9_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691192);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_10_Internal_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691193);
				WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_11_Internal_Void_ResearchDroneV01_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr, 100691194);
			}

			// Token: 0x0601858B RID: 99723 RVA: 0x005B8864 File Offset: 0x005B6A64
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WorldV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601858C RID: 99724 RVA: 0x005B88A0 File Offset: 0x005B6AA0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601858D RID: 99725 RVA: 0x005B88E8 File Offset: 0x005B6AE8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601858E RID: 99726 RVA: 0x005B8930 File Offset: 0x005B6B30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__26_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601858F RID: 99727 RVA: 0x005B8980 File Offset: 0x005B6B80
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289663, XrefRangeEnd = 289664, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__26_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_3_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018590 RID: 99728 RVA: 0x005B89D0 File Offset: 0x005B6BD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289664, XrefRangeEnd = 289669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__26_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_4_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018591 RID: 99729 RVA: 0x005B8A20 File Offset: 0x005B6C20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__26_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_5_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018592 RID: 99730 RVA: 0x005B8A70 File Offset: 0x005B6C70
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_6(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_6_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018593 RID: 99731 RVA: 0x005B8AB8 File Offset: 0x005B6CB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _LoadData_b__26_7(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_7_Internal_Single_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018594 RID: 99732 RVA: 0x005B8B08 File Offset: 0x005B6D08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__26_8(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_8_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018595 RID: 99733 RVA: 0x005B8B58 File Offset: 0x005B6D58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__26_9(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_9_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018596 RID: 99734 RVA: 0x005B8BA8 File Offset: 0x005B6DA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_10(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_10_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018597 RID: 99735 RVA: 0x005B8BF0 File Offset: 0x005B6DF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289669, XrefRangeEnd = 289670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GordoV01 _LoadData_b__26_11(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_11_Internal_GordoV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoV01>(intPtr3) : null;
			}

			// Token: 0x06018598 RID: 99736 RVA: 0x005B8C40 File Offset: 0x005B6E40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3V01 _LoadData_b__26_12(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_12_Internal_Vector3V01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr3) : null;
			}

			// Token: 0x06018599 RID: 99737 RVA: 0x005B8C90 File Offset: 0x005B6E90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289670, XrefRangeEnd = 289671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceWaterV01 _LoadData_b__26_13(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_13_Internal_ResourceWaterV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceWaterV01>(intPtr3) : null;
			}

			// Token: 0x0601859A RID: 99738 RVA: 0x005B8CE0 File Offset: 0x005B6EE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_14(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_14_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601859B RID: 99739 RVA: 0x005B8D28 File Offset: 0x005B6F28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289671, XrefRangeEnd = 289672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PlacedGadgetV01 _LoadData_b__26_15(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_15_Internal_PlacedGadgetV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV01>(intPtr3) : null;
			}

			// Token: 0x0601859C RID: 99740 RVA: 0x005B8D78 File Offset: 0x005B6F78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_16(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_16_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601859D RID: 99741 RVA: 0x005B8DC0 File Offset: 0x005B6FC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289672, XrefRangeEnd = 289673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TreasurePodV01 _LoadData_b__26_17(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_17_Internal_TreasurePodV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodV01>(intPtr3) : null;
			}

			// Token: 0x0601859E RID: 99742 RVA: 0x005B8E10 File Offset: 0x005B7010
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_18(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_18_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601859F RID: 99743 RVA: 0x005B8E58 File Offset: 0x005B7058
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SwitchHandler.State _LoadData_b__26_19(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_19_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060185A0 RID: 99744 RVA: 0x005B8EA8 File Offset: 0x005B70A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_20(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_20_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060185A1 RID: 99745 RVA: 0x005B8EF0 File Offset: 0x005B70F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__26_21(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_21_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060185A2 RID: 99746 RVA: 0x005B8F40 File Offset: 0x005B7140
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_22(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_22_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060185A3 RID: 99747 RVA: 0x005B8F88 File Offset: 0x005B7188
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__26_23(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_23_Internal_Boolean_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060185A4 RID: 99748 RVA: 0x005B8FD8 File Offset: 0x005B71D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_24(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_24_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060185A5 RID: 99749 RVA: 0x005B9020 File Offset: 0x005B7220
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289673, XrefRangeEnd = 289674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResearchDroneV01 _LoadData_b__26_25(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_25_Internal_ResearchDroneV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneV01>(intPtr3) : null;
			}

			// Token: 0x060185A6 RID: 99750 RVA: 0x005B9070 File Offset: 0x005B7270
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_26(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_26_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060185A7 RID: 99751 RVA: 0x005B90B8 File Offset: 0x005B72B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__26_27(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_27_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060185A8 RID: 99752 RVA: 0x005B9100 File Offset: 0x005B7300
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289674, XrefRangeEnd = 289675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceNodeV01 _LoadData_b__26_28(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__LoadData_b__26_28_Internal_ResourceNodeV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr3) : null;
			}

			// Token: 0x060185A9 RID: 99753 RVA: 0x005B9150 File Offset: 0x005B7350
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__27_0(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_0_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060185AA RID: 99754 RVA: 0x005B9198 File Offset: 0x005B7398
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__27_1(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_1_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060185AB RID: 99755 RVA: 0x005B91E0 File Offset: 0x005B73E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185AC RID: 99756 RVA: 0x005B9230 File Offset: 0x005B7430
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289675, XrefRangeEnd = 289676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_3(BinaryWriter w, float v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_3_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185AD RID: 99757 RVA: 0x005B9280 File Offset: 0x005B7480
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_4(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_4_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185AE RID: 99758 RVA: 0x005B92D4 File Offset: 0x005B74D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_5(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_5_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185AF RID: 99759 RVA: 0x005B9324 File Offset: 0x005B7524
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_6(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_6_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185B0 RID: 99760 RVA: 0x005B9378 File Offset: 0x005B7578
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_7(BinaryWriter w, float val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_7_Internal_Void_BinaryWriter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185B1 RID: 99761 RVA: 0x005B93C8 File Offset: 0x005B75C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_8(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_8_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185B2 RID: 99762 RVA: 0x005B941C File Offset: 0x005B761C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_9(BinaryWriter w, double val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_9_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185B3 RID: 99763 RVA: 0x005B946C File Offset: 0x005B766C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_10(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_10_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185B4 RID: 99764 RVA: 0x005B94C0 File Offset: 0x005B76C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_11(BinaryWriter w, GordoV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_11_Internal_Void_BinaryWriter_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185B5 RID: 99765 RVA: 0x005B9514 File Offset: 0x005B7714
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_12(BinaryWriter w, Vector3V01 key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_12_Internal_Void_BinaryWriter_Vector3V01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185B6 RID: 99766 RVA: 0x005B9568 File Offset: 0x005B7768
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_13(BinaryWriter w, ResourceWaterV01 val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_13_Internal_Void_BinaryWriter_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185B7 RID: 99767 RVA: 0x005B95BC File Offset: 0x005B77BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_14(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_14_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185B8 RID: 99768 RVA: 0x005B9610 File Offset: 0x005B7810
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_15(BinaryWriter w, PlacedGadgetV01 pg)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pg);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_15_Internal_Void_BinaryWriter_PlacedGadgetV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185B9 RID: 99769 RVA: 0x005B9664 File Offset: 0x005B7864
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_16(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_16_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185BA RID: 99770 RVA: 0x005B96B8 File Offset: 0x005B78B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_17(BinaryWriter w, TreasurePodV01 tp)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(tp);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_17_Internal_Void_BinaryWriter_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185BB RID: 99771 RVA: 0x005B970C File Offset: 0x005B790C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_18(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_18_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185BC RID: 99772 RVA: 0x005B9760 File Offset: 0x005B7960
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_19(BinaryWriter w, SwitchHandler.State val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_19_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185BD RID: 99773 RVA: 0x005B97B0 File Offset: 0x005B79B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_20(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_20_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185BE RID: 99774 RVA: 0x005B9804 File Offset: 0x005B7A04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289676, XrefRangeEnd = 289677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_21(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_21_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185BF RID: 99775 RVA: 0x005B9854 File Offset: 0x005B7A54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_22(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_22_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185C0 RID: 99776 RVA: 0x005B98A8 File Offset: 0x005B7AA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_23(BinaryWriter w, bool val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_23_Internal_Void_BinaryWriter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185C1 RID: 99777 RVA: 0x005B98F8 File Offset: 0x005B7AF8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_24(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_24_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185C2 RID: 99778 RVA: 0x005B994C File Offset: 0x005B7B4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_25(BinaryWriter w, ResearchDroneV01 drone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drone);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_25_Internal_Void_BinaryWriter_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185C3 RID: 99779 RVA: 0x005B99A0 File Offset: 0x005B7BA0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _WriteData_b__27_26(string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_26_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060185C4 RID: 99780 RVA: 0x005B99E8 File Offset: 0x005B7BE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_27(BinaryWriter w, string s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_27_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185C5 RID: 99781 RVA: 0x005B9A3C File Offset: 0x005B7C3C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__27_28(BinaryWriter w, ResourceNodeV01 node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__WriteData_b__27_28_Internal_Void_BinaryWriter_ResourceNodeV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185C6 RID: 99782 RVA: 0x005B9A90 File Offset: 0x005B7C90
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_0(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_0_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185C7 RID: 99783 RVA: 0x005B9ADC File Offset: 0x005B7CDC
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_1(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_1_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185C8 RID: 99784 RVA: 0x005B9B28 File Offset: 0x005B7D28
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_2(float e, float a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_2_Internal_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185C9 RID: 99785 RVA: 0x005B9B74 File Offset: 0x005B7D74
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185CA RID: 99786 RVA: 0x005B9BC0 File Offset: 0x005B7DC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289677, XrefRangeEnd = 289678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_4(GordoV01 e, GordoV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_4_Internal_Void_GordoV01_GordoV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185CB RID: 99787 RVA: 0x005B9C14 File Offset: 0x005B7E14
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_5(ResourceWaterV01 e, ResourceWaterV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_5_Internal_Void_ResourceWaterV01_ResourceWaterV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185CC RID: 99788 RVA: 0x005B9C68 File Offset: 0x005B7E68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289678, XrefRangeEnd = 289679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_6(PlacedGadgetV01 e, PlacedGadgetV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_6_Internal_Void_PlacedGadgetV01_PlacedGadgetV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185CD RID: 99789 RVA: 0x005B9CBC File Offset: 0x005B7EBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289679, XrefRangeEnd = 289685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_7(TreasurePodV01 e, TreasurePodV01 a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_7_Internal_Void_TreasurePodV01_TreasurePodV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185CE RID: 99790 RVA: 0x005B9D10 File Offset: 0x005B7F10
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_8(SwitchHandler.State e, SwitchHandler.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_8_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185CF RID: 99791 RVA: 0x005B9D5C File Offset: 0x005B7F5C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_9(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_9_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185D0 RID: 99792 RVA: 0x005B9DA8 File Offset: 0x005B7FA8
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_10(bool e, bool a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_10_Internal_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185D1 RID: 99793 RVA: 0x005B9DF4 File Offset: 0x005B7FF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__29_11(ResearchDroneV01 droneExpected, ResearchDroneV01 droneActual)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneExpected);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneActual);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WorldV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__29_11_Internal_Void_ResearchDroneV01_ResearchDroneV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060185D2 RID: 99794 RVA: 0x000CD138 File Offset: 0x000CB338
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007CA7 RID: 31911
			// (get) Token: 0x060185D3 RID: 99795 RVA: 0x005B9E48 File Offset: 0x005B8048
			// (set) Token: 0x060185D4 RID: 99796 RVA: 0x000CD141 File Offset: 0x000CB341
			public unsafe static WorldV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WorldV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CA8 RID: 31912
			// (get) Token: 0x060185D5 RID: 99797 RVA: 0x005B9E70 File Offset: 0x005B8070
			// (set) Token: 0x060185D6 RID: 99798 RVA: 0x000CD153 File Offset: 0x000CB353
			public unsafe static Func<string, string> __9__26_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CA9 RID: 31913
			// (get) Token: 0x060185D7 RID: 99799 RVA: 0x005B9E98 File Offset: 0x005B8098
			// (set) Token: 0x060185D8 RID: 99800 RVA: 0x000CD165 File Offset: 0x000CB365
			public unsafe static Func<string, string> __9__26_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CAA RID: 31914
			// (get) Token: 0x060185D9 RID: 99801 RVA: 0x005B9EC0 File Offset: 0x005B80C0
			// (set) Token: 0x060185DA RID: 99802 RVA: 0x000CD177 File Offset: 0x000CB377
			public unsafe static Func<BinaryReader, int> __9__26_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CAB RID: 31915
			// (get) Token: 0x060185DB RID: 99803 RVA: 0x005B9EE8 File Offset: 0x005B80E8
			// (set) Token: 0x060185DC RID: 99804 RVA: 0x000CD189 File Offset: 0x000CB389
			public unsafe static Func<BinaryReader, float> __9__26_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CAC RID: 31916
			// (get) Token: 0x060185DD RID: 99805 RVA: 0x005B9F10 File Offset: 0x005B8110
			// (set) Token: 0x060185DE RID: 99806 RVA: 0x000CD19B File Offset: 0x000CB39B
			public unsafe static Func<BinaryReader, Vector3V01> __9__26_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CAD RID: 31917
			// (get) Token: 0x060185DF RID: 99807 RVA: 0x005B9F38 File Offset: 0x005B8138
			// (set) Token: 0x060185E0 RID: 99808 RVA: 0x000CD1AD File Offset: 0x000CB3AD
			public unsafe static Func<BinaryReader, double> __9__26_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CAE RID: 31918
			// (get) Token: 0x060185E1 RID: 99809 RVA: 0x005B9F60 File Offset: 0x005B8160
			// (set) Token: 0x060185E2 RID: 99810 RVA: 0x000CD1BF File Offset: 0x000CB3BF
			public unsafe static Func<BinaryReader, string> __9__26_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CAF RID: 31919
			// (get) Token: 0x060185E3 RID: 99811 RVA: 0x005B9F88 File Offset: 0x005B8188
			// (set) Token: 0x060185E4 RID: 99812 RVA: 0x000CD1D1 File Offset: 0x000CB3D1
			public unsafe static Func<BinaryReader, float> __9__26_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CB0 RID: 31920
			// (get) Token: 0x060185E5 RID: 99813 RVA: 0x005B9FB0 File Offset: 0x005B81B0
			// (set) Token: 0x060185E6 RID: 99814 RVA: 0x000CD1E3 File Offset: 0x000CB3E3
			public unsafe static Func<BinaryReader, Vector3V01> __9__26_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CB1 RID: 31921
			// (get) Token: 0x060185E7 RID: 99815 RVA: 0x005B9FD8 File Offset: 0x005B81D8
			// (set) Token: 0x060185E8 RID: 99816 RVA: 0x000CD1F5 File Offset: 0x000CB3F5
			public unsafe static Func<BinaryReader, double> __9__26_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CB2 RID: 31922
			// (get) Token: 0x060185E9 RID: 99817 RVA: 0x005BA000 File Offset: 0x005B8200
			// (set) Token: 0x060185EA RID: 99818 RVA: 0x000CD207 File Offset: 0x000CB407
			public unsafe static Func<BinaryReader, string> __9__26_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CB3 RID: 31923
			// (get) Token: 0x060185EB RID: 99819 RVA: 0x005BA028 File Offset: 0x005B8228
			// (set) Token: 0x060185EC RID: 99820 RVA: 0x000CD219 File Offset: 0x000CB419
			public unsafe static Func<BinaryReader, GordoV01> __9__26_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CB4 RID: 31924
			// (get) Token: 0x060185ED RID: 99821 RVA: 0x005BA050 File Offset: 0x005B8250
			// (set) Token: 0x060185EE RID: 99822 RVA: 0x000CD22B File Offset: 0x000CB42B
			public unsafe static Func<BinaryReader, Vector3V01> __9__26_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CB5 RID: 31925
			// (get) Token: 0x060185EF RID: 99823 RVA: 0x005BA078 File Offset: 0x005B8278
			// (set) Token: 0x060185F0 RID: 99824 RVA: 0x000CD23D File Offset: 0x000CB43D
			public unsafe static Func<BinaryReader, ResourceWaterV01> __9__26_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CB6 RID: 31926
			// (get) Token: 0x060185F1 RID: 99825 RVA: 0x005BA0A0 File Offset: 0x005B82A0
			// (set) Token: 0x060185F2 RID: 99826 RVA: 0x000CD24F File Offset: 0x000CB44F
			public unsafe static Func<BinaryReader, string> __9__26_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CB7 RID: 31927
			// (get) Token: 0x060185F3 RID: 99827 RVA: 0x005BA0C8 File Offset: 0x005B82C8
			// (set) Token: 0x060185F4 RID: 99828 RVA: 0x000CD261 File Offset: 0x000CB461
			public unsafe static Func<BinaryReader, PlacedGadgetV01> __9__26_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, PlacedGadgetV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CB8 RID: 31928
			// (get) Token: 0x060185F5 RID: 99829 RVA: 0x005BA0F0 File Offset: 0x005B82F0
			// (set) Token: 0x060185F6 RID: 99830 RVA: 0x000CD273 File Offset: 0x000CB473
			public unsafe static Func<BinaryReader, string> __9__26_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CB9 RID: 31929
			// (get) Token: 0x060185F7 RID: 99831 RVA: 0x005BA118 File Offset: 0x005B8318
			// (set) Token: 0x060185F8 RID: 99832 RVA: 0x000CD285 File Offset: 0x000CB485
			public unsafe static Func<BinaryReader, TreasurePodV01> __9__26_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CBA RID: 31930
			// (get) Token: 0x060185F9 RID: 99833 RVA: 0x005BA140 File Offset: 0x005B8340
			// (set) Token: 0x060185FA RID: 99834 RVA: 0x000CD297 File Offset: 0x000CB497
			public unsafe static Func<BinaryReader, string> __9__26_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CBB RID: 31931
			// (get) Token: 0x060185FB RID: 99835 RVA: 0x005BA168 File Offset: 0x005B8368
			// (set) Token: 0x060185FC RID: 99836 RVA: 0x000CD2A9 File Offset: 0x000CB4A9
			public unsafe static Func<BinaryReader, SwitchHandler.State> __9__26_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CBC RID: 31932
			// (get) Token: 0x060185FD RID: 99837 RVA: 0x005BA190 File Offset: 0x005B8390
			// (set) Token: 0x060185FE RID: 99838 RVA: 0x000CD2BB File Offset: 0x000CB4BB
			public unsafe static Func<BinaryReader, string> __9__26_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CBD RID: 31933
			// (get) Token: 0x060185FF RID: 99839 RVA: 0x005BA1B8 File Offset: 0x005B83B8
			// (set) Token: 0x06018600 RID: 99840 RVA: 0x000CD2CD File Offset: 0x000CB4CD
			public unsafe static Func<BinaryReader, bool> __9__26_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CBE RID: 31934
			// (get) Token: 0x06018601 RID: 99841 RVA: 0x005BA1E0 File Offset: 0x005B83E0
			// (set) Token: 0x06018602 RID: 99842 RVA: 0x000CD2DF File Offset: 0x000CB4DF
			public unsafe static Func<BinaryReader, string> __9__26_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CBF RID: 31935
			// (get) Token: 0x06018603 RID: 99843 RVA: 0x005BA208 File Offset: 0x005B8408
			// (set) Token: 0x06018604 RID: 99844 RVA: 0x000CD2F1 File Offset: 0x000CB4F1
			public unsafe static Func<BinaryReader, bool> __9__26_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CC0 RID: 31936
			// (get) Token: 0x06018605 RID: 99845 RVA: 0x005BA230 File Offset: 0x005B8430
			// (set) Token: 0x06018606 RID: 99846 RVA: 0x000CD303 File Offset: 0x000CB503
			public unsafe static Func<BinaryReader, string> __9__26_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CC1 RID: 31937
			// (get) Token: 0x06018607 RID: 99847 RVA: 0x005BA258 File Offset: 0x005B8458
			// (set) Token: 0x06018608 RID: 99848 RVA: 0x000CD315 File Offset: 0x000CB515
			public unsafe static Func<BinaryReader, ResearchDroneV01> __9__26_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CC2 RID: 31938
			// (get) Token: 0x06018609 RID: 99849 RVA: 0x005BA280 File Offset: 0x005B8480
			// (set) Token: 0x0601860A RID: 99850 RVA: 0x000CD327 File Offset: 0x000CB527
			public unsafe static Func<string, string> __9__26_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CC3 RID: 31939
			// (get) Token: 0x0601860B RID: 99851 RVA: 0x005BA2A8 File Offset: 0x005B84A8
			// (set) Token: 0x0601860C RID: 99852 RVA: 0x000CD339 File Offset: 0x000CB539
			public unsafe static Func<BinaryReader, string> __9__26_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CC4 RID: 31940
			// (get) Token: 0x0601860D RID: 99853 RVA: 0x005BA2D0 File Offset: 0x005B84D0
			// (set) Token: 0x0601860E RID: 99854 RVA: 0x000CD34B File Offset: 0x000CB54B
			public unsafe static Func<BinaryReader, ResourceNodeV01> __9__26_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__26_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__26_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CC5 RID: 31941
			// (get) Token: 0x0601860F RID: 99855 RVA: 0x005BA2F8 File Offset: 0x005B84F8
			// (set) Token: 0x06018610 RID: 99856 RVA: 0x000CD35D File Offset: 0x000CB55D
			public unsafe static Func<string, string> __9__27_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CC6 RID: 31942
			// (get) Token: 0x06018611 RID: 99857 RVA: 0x005BA320 File Offset: 0x005B8520
			// (set) Token: 0x06018612 RID: 99858 RVA: 0x000CD36F File Offset: 0x000CB56F
			public unsafe static Func<string, string> __9__27_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CC7 RID: 31943
			// (get) Token: 0x06018613 RID: 99859 RVA: 0x005BA348 File Offset: 0x005B8548
			// (set) Token: 0x06018614 RID: 99860 RVA: 0x000CD381 File Offset: 0x000CB581
			public unsafe static Action<BinaryWriter, int> __9__27_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CC8 RID: 31944
			// (get) Token: 0x06018615 RID: 99861 RVA: 0x005BA370 File Offset: 0x005B8570
			// (set) Token: 0x06018616 RID: 99862 RVA: 0x000CD393 File Offset: 0x000CB593
			public unsafe static Action<BinaryWriter, float> __9__27_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CC9 RID: 31945
			// (get) Token: 0x06018617 RID: 99863 RVA: 0x005BA398 File Offset: 0x005B8598
			// (set) Token: 0x06018618 RID: 99864 RVA: 0x000CD3A5 File Offset: 0x000CB5A5
			public unsafe static Action<BinaryWriter, Vector3V01> __9__27_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CCA RID: 31946
			// (get) Token: 0x06018619 RID: 99865 RVA: 0x005BA3C0 File Offset: 0x005B85C0
			// (set) Token: 0x0601861A RID: 99866 RVA: 0x000CD3B7 File Offset: 0x000CB5B7
			public unsafe static Action<BinaryWriter, double> __9__27_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CCB RID: 31947
			// (get) Token: 0x0601861B RID: 99867 RVA: 0x005BA3E8 File Offset: 0x005B85E8
			// (set) Token: 0x0601861C RID: 99868 RVA: 0x000CD3C9 File Offset: 0x000CB5C9
			public unsafe static Action<BinaryWriter, string> __9__27_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CCC RID: 31948
			// (get) Token: 0x0601861D RID: 99869 RVA: 0x005BA410 File Offset: 0x005B8610
			// (set) Token: 0x0601861E RID: 99870 RVA: 0x000CD3DB File Offset: 0x000CB5DB
			public unsafe static Action<BinaryWriter, float> __9__27_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CCD RID: 31949
			// (get) Token: 0x0601861F RID: 99871 RVA: 0x005BA438 File Offset: 0x005B8638
			// (set) Token: 0x06018620 RID: 99872 RVA: 0x000CD3ED File Offset: 0x000CB5ED
			public unsafe static Action<BinaryWriter, Vector3V01> __9__27_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CCE RID: 31950
			// (get) Token: 0x06018621 RID: 99873 RVA: 0x005BA460 File Offset: 0x005B8660
			// (set) Token: 0x06018622 RID: 99874 RVA: 0x000CD3FF File Offset: 0x000CB5FF
			public unsafe static Action<BinaryWriter, double> __9__27_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CCF RID: 31951
			// (get) Token: 0x06018623 RID: 99875 RVA: 0x005BA488 File Offset: 0x005B8688
			// (set) Token: 0x06018624 RID: 99876 RVA: 0x000CD411 File Offset: 0x000CB611
			public unsafe static Action<BinaryWriter, string> __9__27_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CD0 RID: 31952
			// (get) Token: 0x06018625 RID: 99877 RVA: 0x005BA4B0 File Offset: 0x005B86B0
			// (set) Token: 0x06018626 RID: 99878 RVA: 0x000CD423 File Offset: 0x000CB623
			public unsafe static Action<BinaryWriter, GordoV01> __9__27_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CD1 RID: 31953
			// (get) Token: 0x06018627 RID: 99879 RVA: 0x005BA4D8 File Offset: 0x005B86D8
			// (set) Token: 0x06018628 RID: 99880 RVA: 0x000CD435 File Offset: 0x000CB635
			public unsafe static Action<BinaryWriter, Vector3V01> __9__27_12
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_12, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, Vector3V01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_12, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CD2 RID: 31954
			// (get) Token: 0x06018629 RID: 99881 RVA: 0x005BA500 File Offset: 0x005B8700
			// (set) Token: 0x0601862A RID: 99882 RVA: 0x000CD447 File Offset: 0x000CB647
			public unsafe static Action<BinaryWriter, ResourceWaterV01> __9__27_13
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_13, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_13, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CD3 RID: 31955
			// (get) Token: 0x0601862B RID: 99883 RVA: 0x005BA528 File Offset: 0x005B8728
			// (set) Token: 0x0601862C RID: 99884 RVA: 0x000CD459 File Offset: 0x000CB659
			public unsafe static Action<BinaryWriter, string> __9__27_14
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_14, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_14, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CD4 RID: 31956
			// (get) Token: 0x0601862D RID: 99885 RVA: 0x005BA550 File Offset: 0x005B8750
			// (set) Token: 0x0601862E RID: 99886 RVA: 0x000CD46B File Offset: 0x000CB66B
			public unsafe static Action<BinaryWriter, PlacedGadgetV01> __9__27_15
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_15, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, PlacedGadgetV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_15, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CD5 RID: 31957
			// (get) Token: 0x0601862F RID: 99887 RVA: 0x005BA578 File Offset: 0x005B8778
			// (set) Token: 0x06018630 RID: 99888 RVA: 0x000CD47D File Offset: 0x000CB67D
			public unsafe static Action<BinaryWriter, string> __9__27_16
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_16, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_16, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CD6 RID: 31958
			// (get) Token: 0x06018631 RID: 99889 RVA: 0x005BA5A0 File Offset: 0x005B87A0
			// (set) Token: 0x06018632 RID: 99890 RVA: 0x000CD48F File Offset: 0x000CB68F
			public unsafe static Action<BinaryWriter, TreasurePodV01> __9__27_17
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_17, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_17, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CD7 RID: 31959
			// (get) Token: 0x06018633 RID: 99891 RVA: 0x005BA5C8 File Offset: 0x005B87C8
			// (set) Token: 0x06018634 RID: 99892 RVA: 0x000CD4A1 File Offset: 0x000CB6A1
			public unsafe static Action<BinaryWriter, string> __9__27_18
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_18, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_18, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CD8 RID: 31960
			// (get) Token: 0x06018635 RID: 99893 RVA: 0x005BA5F0 File Offset: 0x005B87F0
			// (set) Token: 0x06018636 RID: 99894 RVA: 0x000CD4B3 File Offset: 0x000CB6B3
			public unsafe static Action<BinaryWriter, SwitchHandler.State> __9__27_19
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_19, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_19, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CD9 RID: 31961
			// (get) Token: 0x06018637 RID: 99895 RVA: 0x005BA618 File Offset: 0x005B8818
			// (set) Token: 0x06018638 RID: 99896 RVA: 0x000CD4C5 File Offset: 0x000CB6C5
			public unsafe static Action<BinaryWriter, string> __9__27_20
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_20, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_20, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CDA RID: 31962
			// (get) Token: 0x06018639 RID: 99897 RVA: 0x005BA640 File Offset: 0x005B8840
			// (set) Token: 0x0601863A RID: 99898 RVA: 0x000CD4D7 File Offset: 0x000CB6D7
			public unsafe static Action<BinaryWriter, bool> __9__27_21
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_21, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_21, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CDB RID: 31963
			// (get) Token: 0x0601863B RID: 99899 RVA: 0x005BA668 File Offset: 0x005B8868
			// (set) Token: 0x0601863C RID: 99900 RVA: 0x000CD4E9 File Offset: 0x000CB6E9
			public unsafe static Action<BinaryWriter, string> __9__27_22
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_22, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_22, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CDC RID: 31964
			// (get) Token: 0x0601863D RID: 99901 RVA: 0x005BA690 File Offset: 0x005B8890
			// (set) Token: 0x0601863E RID: 99902 RVA: 0x000CD4FB File Offset: 0x000CB6FB
			public unsafe static Action<BinaryWriter, bool> __9__27_23
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_23, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_23, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CDD RID: 31965
			// (get) Token: 0x0601863F RID: 99903 RVA: 0x005BA6B8 File Offset: 0x005B88B8
			// (set) Token: 0x06018640 RID: 99904 RVA: 0x000CD50D File Offset: 0x000CB70D
			public unsafe static Action<BinaryWriter, string> __9__27_24
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_24, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_24, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CDE RID: 31966
			// (get) Token: 0x06018641 RID: 99905 RVA: 0x005BA6E0 File Offset: 0x005B88E0
			// (set) Token: 0x06018642 RID: 99906 RVA: 0x000CD51F File Offset: 0x000CB71F
			public unsafe static Action<BinaryWriter, ResearchDroneV01> __9__27_25
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_25, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_25, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CDF RID: 31967
			// (get) Token: 0x06018643 RID: 99907 RVA: 0x005BA708 File Offset: 0x005B8908
			// (set) Token: 0x06018644 RID: 99908 RVA: 0x000CD531 File Offset: 0x000CB731
			public unsafe static Func<string, string> __9__27_26
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_26, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_26, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CE0 RID: 31968
			// (get) Token: 0x06018645 RID: 99909 RVA: 0x005BA730 File Offset: 0x005B8930
			// (set) Token: 0x06018646 RID: 99910 RVA: 0x000CD543 File Offset: 0x000CB743
			public unsafe static Action<BinaryWriter, string> __9__27_27
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_27, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_27, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CE1 RID: 31969
			// (get) Token: 0x06018647 RID: 99911 RVA: 0x005BA758 File Offset: 0x005B8958
			// (set) Token: 0x06018648 RID: 99912 RVA: 0x000CD555 File Offset: 0x000CB755
			public unsafe static Action<BinaryWriter, ResourceNodeV01> __9__27_28
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__27_28, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, ResourceNodeV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__27_28, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CE2 RID: 31970
			// (get) Token: 0x06018649 RID: 99913 RVA: 0x005BA780 File Offset: 0x005B8980
			// (set) Token: 0x0601864A RID: 99914 RVA: 0x000CD567 File Offset: 0x000CB767
			public unsafe static Action<float, float> __9__29_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CE3 RID: 31971
			// (get) Token: 0x0601864B RID: 99915 RVA: 0x005BA7A8 File Offset: 0x005B89A8
			// (set) Token: 0x0601864C RID: 99916 RVA: 0x000CD579 File Offset: 0x000CB779
			public unsafe static Action<double, double> __9__29_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CE4 RID: 31972
			// (get) Token: 0x0601864D RID: 99917 RVA: 0x005BA7D0 File Offset: 0x005B89D0
			// (set) Token: 0x0601864E RID: 99918 RVA: 0x000CD58B File Offset: 0x000CB78B
			public unsafe static Action<float, float> __9__29_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<float, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CE5 RID: 31973
			// (get) Token: 0x0601864F RID: 99919 RVA: 0x005BA7F8 File Offset: 0x005B89F8
			// (set) Token: 0x06018650 RID: 99920 RVA: 0x000CD59D File Offset: 0x000CB79D
			public unsafe static Action<double, double> __9__29_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CE6 RID: 31974
			// (get) Token: 0x06018651 RID: 99921 RVA: 0x005BA820 File Offset: 0x005B8A20
			// (set) Token: 0x06018652 RID: 99922 RVA: 0x000CD5AF File Offset: 0x000CB7AF
			public unsafe static Action<GordoV01, GordoV01> __9__29_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<GordoV01, GordoV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CE7 RID: 31975
			// (get) Token: 0x06018653 RID: 99923 RVA: 0x005BA848 File Offset: 0x005B8A48
			// (set) Token: 0x06018654 RID: 99924 RVA: 0x000CD5C1 File Offset: 0x000CB7C1
			public unsafe static Action<ResourceWaterV01, ResourceWaterV01> __9__29_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResourceWaterV01, ResourceWaterV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CE8 RID: 31976
			// (get) Token: 0x06018655 RID: 99925 RVA: 0x005BA870 File Offset: 0x005B8A70
			// (set) Token: 0x06018656 RID: 99926 RVA: 0x000CD5D3 File Offset: 0x000CB7D3
			public unsafe static Action<PlacedGadgetV01, PlacedGadgetV01> __9__29_6
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_6, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<PlacedGadgetV01, PlacedGadgetV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_6, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CE9 RID: 31977
			// (get) Token: 0x06018657 RID: 99927 RVA: 0x005BA898 File Offset: 0x005B8A98
			// (set) Token: 0x06018658 RID: 99928 RVA: 0x000CD5E5 File Offset: 0x000CB7E5
			public unsafe static Action<TreasurePodV01, TreasurePodV01> __9__29_7
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_7, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TreasurePodV01, TreasurePodV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_7, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CEA RID: 31978
			// (get) Token: 0x06018659 RID: 99929 RVA: 0x005BA8C0 File Offset: 0x005B8AC0
			// (set) Token: 0x0601865A RID: 99930 RVA: 0x000CD5F7 File Offset: 0x000CB7F7
			public unsafe static Action<SwitchHandler.State, SwitchHandler.State> __9__29_8
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_8, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<SwitchHandler.State, SwitchHandler.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_8, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CEB RID: 31979
			// (get) Token: 0x0601865B RID: 99931 RVA: 0x005BA8E8 File Offset: 0x005B8AE8
			// (set) Token: 0x0601865C RID: 99932 RVA: 0x000CD609 File Offset: 0x000CB809
			public unsafe static Action<bool, bool> __9__29_9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CEC RID: 31980
			// (get) Token: 0x0601865D RID: 99933 RVA: 0x005BA910 File Offset: 0x005B8B10
			// (set) Token: 0x0601865E RID: 99934 RVA: 0x000CD61B File Offset: 0x000CB81B
			public unsafe static Action<bool, bool> __9__29_10
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_10, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_10, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CED RID: 31981
			// (get) Token: 0x0601865F RID: 99935 RVA: 0x005BA938 File Offset: 0x005B8B38
			// (set) Token: 0x06018660 RID: 99936 RVA: 0x000CD62D File Offset: 0x000CB82D
			public unsafe static Action<ResearchDroneV01, ResearchDroneV01> __9__29_11
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WorldV01.__c.NativeFieldInfoPtr___9__29_11, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<ResearchDroneV01, ResearchDroneV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WorldV01.__c.NativeFieldInfoPtr___9__29_11, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FBD7 RID: 64471
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FBD8 RID: 64472
			private static readonly IntPtr NativeFieldInfoPtr___9__26_0;

			// Token: 0x0400FBD9 RID: 64473
			private static readonly IntPtr NativeFieldInfoPtr___9__26_1;

			// Token: 0x0400FBDA RID: 64474
			private static readonly IntPtr NativeFieldInfoPtr___9__26_2;

			// Token: 0x0400FBDB RID: 64475
			private static readonly IntPtr NativeFieldInfoPtr___9__26_3;

			// Token: 0x0400FBDC RID: 64476
			private static readonly IntPtr NativeFieldInfoPtr___9__26_4;

			// Token: 0x0400FBDD RID: 64477
			private static readonly IntPtr NativeFieldInfoPtr___9__26_5;

			// Token: 0x0400FBDE RID: 64478
			private static readonly IntPtr NativeFieldInfoPtr___9__26_6;

			// Token: 0x0400FBDF RID: 64479
			private static readonly IntPtr NativeFieldInfoPtr___9__26_7;

			// Token: 0x0400FBE0 RID: 64480
			private static readonly IntPtr NativeFieldInfoPtr___9__26_8;

			// Token: 0x0400FBE1 RID: 64481
			private static readonly IntPtr NativeFieldInfoPtr___9__26_9;

			// Token: 0x0400FBE2 RID: 64482
			private static readonly IntPtr NativeFieldInfoPtr___9__26_10;

			// Token: 0x0400FBE3 RID: 64483
			private static readonly IntPtr NativeFieldInfoPtr___9__26_11;

			// Token: 0x0400FBE4 RID: 64484
			private static readonly IntPtr NativeFieldInfoPtr___9__26_12;

			// Token: 0x0400FBE5 RID: 64485
			private static readonly IntPtr NativeFieldInfoPtr___9__26_13;

			// Token: 0x0400FBE6 RID: 64486
			private static readonly IntPtr NativeFieldInfoPtr___9__26_14;

			// Token: 0x0400FBE7 RID: 64487
			private static readonly IntPtr NativeFieldInfoPtr___9__26_15;

			// Token: 0x0400FBE8 RID: 64488
			private static readonly IntPtr NativeFieldInfoPtr___9__26_16;

			// Token: 0x0400FBE9 RID: 64489
			private static readonly IntPtr NativeFieldInfoPtr___9__26_17;

			// Token: 0x0400FBEA RID: 64490
			private static readonly IntPtr NativeFieldInfoPtr___9__26_18;

			// Token: 0x0400FBEB RID: 64491
			private static readonly IntPtr NativeFieldInfoPtr___9__26_19;

			// Token: 0x0400FBEC RID: 64492
			private static readonly IntPtr NativeFieldInfoPtr___9__26_20;

			// Token: 0x0400FBED RID: 64493
			private static readonly IntPtr NativeFieldInfoPtr___9__26_21;

			// Token: 0x0400FBEE RID: 64494
			private static readonly IntPtr NativeFieldInfoPtr___9__26_22;

			// Token: 0x0400FBEF RID: 64495
			private static readonly IntPtr NativeFieldInfoPtr___9__26_23;

			// Token: 0x0400FBF0 RID: 64496
			private static readonly IntPtr NativeFieldInfoPtr___9__26_24;

			// Token: 0x0400FBF1 RID: 64497
			private static readonly IntPtr NativeFieldInfoPtr___9__26_25;

			// Token: 0x0400FBF2 RID: 64498
			private static readonly IntPtr NativeFieldInfoPtr___9__26_26;

			// Token: 0x0400FBF3 RID: 64499
			private static readonly IntPtr NativeFieldInfoPtr___9__26_27;

			// Token: 0x0400FBF4 RID: 64500
			private static readonly IntPtr NativeFieldInfoPtr___9__26_28;

			// Token: 0x0400FBF5 RID: 64501
			private static readonly IntPtr NativeFieldInfoPtr___9__27_0;

			// Token: 0x0400FBF6 RID: 64502
			private static readonly IntPtr NativeFieldInfoPtr___9__27_1;

			// Token: 0x0400FBF7 RID: 64503
			private static readonly IntPtr NativeFieldInfoPtr___9__27_2;

			// Token: 0x0400FBF8 RID: 64504
			private static readonly IntPtr NativeFieldInfoPtr___9__27_3;

			// Token: 0x0400FBF9 RID: 64505
			private static readonly IntPtr NativeFieldInfoPtr___9__27_4;

			// Token: 0x0400FBFA RID: 64506
			private static readonly IntPtr NativeFieldInfoPtr___9__27_5;

			// Token: 0x0400FBFB RID: 64507
			private static readonly IntPtr NativeFieldInfoPtr___9__27_6;

			// Token: 0x0400FBFC RID: 64508
			private static readonly IntPtr NativeFieldInfoPtr___9__27_7;

			// Token: 0x0400FBFD RID: 64509
			private static readonly IntPtr NativeFieldInfoPtr___9__27_8;

			// Token: 0x0400FBFE RID: 64510
			private static readonly IntPtr NativeFieldInfoPtr___9__27_9;

			// Token: 0x0400FBFF RID: 64511
			private static readonly IntPtr NativeFieldInfoPtr___9__27_10;

			// Token: 0x0400FC00 RID: 64512
			private static readonly IntPtr NativeFieldInfoPtr___9__27_11;

			// Token: 0x0400FC01 RID: 64513
			private static readonly IntPtr NativeFieldInfoPtr___9__27_12;

			// Token: 0x0400FC02 RID: 64514
			private static readonly IntPtr NativeFieldInfoPtr___9__27_13;

			// Token: 0x0400FC03 RID: 64515
			private static readonly IntPtr NativeFieldInfoPtr___9__27_14;

			// Token: 0x0400FC04 RID: 64516
			private static readonly IntPtr NativeFieldInfoPtr___9__27_15;

			// Token: 0x0400FC05 RID: 64517
			private static readonly IntPtr NativeFieldInfoPtr___9__27_16;

			// Token: 0x0400FC06 RID: 64518
			private static readonly IntPtr NativeFieldInfoPtr___9__27_17;

			// Token: 0x0400FC07 RID: 64519
			private static readonly IntPtr NativeFieldInfoPtr___9__27_18;

			// Token: 0x0400FC08 RID: 64520
			private static readonly IntPtr NativeFieldInfoPtr___9__27_19;

			// Token: 0x0400FC09 RID: 64521
			private static readonly IntPtr NativeFieldInfoPtr___9__27_20;

			// Token: 0x0400FC0A RID: 64522
			private static readonly IntPtr NativeFieldInfoPtr___9__27_21;

			// Token: 0x0400FC0B RID: 64523
			private static readonly IntPtr NativeFieldInfoPtr___9__27_22;

			// Token: 0x0400FC0C RID: 64524
			private static readonly IntPtr NativeFieldInfoPtr___9__27_23;

			// Token: 0x0400FC0D RID: 64525
			private static readonly IntPtr NativeFieldInfoPtr___9__27_24;

			// Token: 0x0400FC0E RID: 64526
			private static readonly IntPtr NativeFieldInfoPtr___9__27_25;

			// Token: 0x0400FC0F RID: 64527
			private static readonly IntPtr NativeFieldInfoPtr___9__27_26;

			// Token: 0x0400FC10 RID: 64528
			private static readonly IntPtr NativeFieldInfoPtr___9__27_27;

			// Token: 0x0400FC11 RID: 64529
			private static readonly IntPtr NativeFieldInfoPtr___9__27_28;

			// Token: 0x0400FC12 RID: 64530
			private static readonly IntPtr NativeFieldInfoPtr___9__29_0;

			// Token: 0x0400FC13 RID: 64531
			private static readonly IntPtr NativeFieldInfoPtr___9__29_1;

			// Token: 0x0400FC14 RID: 64532
			private static readonly IntPtr NativeFieldInfoPtr___9__29_2;

			// Token: 0x0400FC15 RID: 64533
			private static readonly IntPtr NativeFieldInfoPtr___9__29_3;

			// Token: 0x0400FC16 RID: 64534
			private static readonly IntPtr NativeFieldInfoPtr___9__29_4;

			// Token: 0x0400FC17 RID: 64535
			private static readonly IntPtr NativeFieldInfoPtr___9__29_5;

			// Token: 0x0400FC18 RID: 64536
			private static readonly IntPtr NativeFieldInfoPtr___9__29_6;

			// Token: 0x0400FC19 RID: 64537
			private static readonly IntPtr NativeFieldInfoPtr___9__29_7;

			// Token: 0x0400FC1A RID: 64538
			private static readonly IntPtr NativeFieldInfoPtr___9__29_8;

			// Token: 0x0400FC1B RID: 64539
			private static readonly IntPtr NativeFieldInfoPtr___9__29_9;

			// Token: 0x0400FC1C RID: 64540
			private static readonly IntPtr NativeFieldInfoPtr___9__29_10;

			// Token: 0x0400FC1D RID: 64541
			private static readonly IntPtr NativeFieldInfoPtr___9__29_11;

			// Token: 0x0400FC1E RID: 64542
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FC1F RID: 64543
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_0_Internal_String_String_0;

			// Token: 0x0400FC20 RID: 64544
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_1_Internal_String_String_0;

			// Token: 0x0400FC21 RID: 64545
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FC22 RID: 64546
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_3_Internal_Single_BinaryReader_0;

			// Token: 0x0400FC23 RID: 64547
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_4_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FC24 RID: 64548
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_5_Internal_Double_BinaryReader_0;

			// Token: 0x0400FC25 RID: 64549
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_6_Internal_String_BinaryReader_0;

			// Token: 0x0400FC26 RID: 64550
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_7_Internal_Single_BinaryReader_0;

			// Token: 0x0400FC27 RID: 64551
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_8_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FC28 RID: 64552
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_9_Internal_Double_BinaryReader_0;

			// Token: 0x0400FC29 RID: 64553
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_10_Internal_String_BinaryReader_0;

			// Token: 0x0400FC2A RID: 64554
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_11_Internal_GordoV01_BinaryReader_0;

			// Token: 0x0400FC2B RID: 64555
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_12_Internal_Vector3V01_BinaryReader_0;

			// Token: 0x0400FC2C RID: 64556
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_13_Internal_ResourceWaterV01_BinaryReader_0;

			// Token: 0x0400FC2D RID: 64557
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_14_Internal_String_BinaryReader_0;

			// Token: 0x0400FC2E RID: 64558
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_15_Internal_PlacedGadgetV01_BinaryReader_0;

			// Token: 0x0400FC2F RID: 64559
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_16_Internal_String_BinaryReader_0;

			// Token: 0x0400FC30 RID: 64560
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_17_Internal_TreasurePodV01_BinaryReader_0;

			// Token: 0x0400FC31 RID: 64561
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_18_Internal_String_BinaryReader_0;

			// Token: 0x0400FC32 RID: 64562
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_19_Internal_State_BinaryReader_0;

			// Token: 0x0400FC33 RID: 64563
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_20_Internal_String_BinaryReader_0;

			// Token: 0x0400FC34 RID: 64564
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_21_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FC35 RID: 64565
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_22_Internal_String_BinaryReader_0;

			// Token: 0x0400FC36 RID: 64566
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_23_Internal_Boolean_BinaryReader_0;

			// Token: 0x0400FC37 RID: 64567
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_24_Internal_String_BinaryReader_0;

			// Token: 0x0400FC38 RID: 64568
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_25_Internal_ResearchDroneV01_BinaryReader_0;

			// Token: 0x0400FC39 RID: 64569
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_26_Internal_String_String_0;

			// Token: 0x0400FC3A RID: 64570
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_27_Internal_String_BinaryReader_0;

			// Token: 0x0400FC3B RID: 64571
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__26_28_Internal_ResourceNodeV01_BinaryReader_0;

			// Token: 0x0400FC3C RID: 64572
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_0_Internal_String_String_0;

			// Token: 0x0400FC3D RID: 64573
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_1_Internal_String_String_0;

			// Token: 0x0400FC3E RID: 64574
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FC3F RID: 64575
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_3_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FC40 RID: 64576
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_4_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FC41 RID: 64577
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_5_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FC42 RID: 64578
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_6_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FC43 RID: 64579
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_7_Internal_Void_BinaryWriter_Single_0;

			// Token: 0x0400FC44 RID: 64580
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_8_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FC45 RID: 64581
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_9_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FC46 RID: 64582
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_10_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FC47 RID: 64583
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_11_Internal_Void_BinaryWriter_GordoV01_0;

			// Token: 0x0400FC48 RID: 64584
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_12_Internal_Void_BinaryWriter_Vector3V01_0;

			// Token: 0x0400FC49 RID: 64585
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_13_Internal_Void_BinaryWriter_ResourceWaterV01_0;

			// Token: 0x0400FC4A RID: 64586
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_14_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FC4B RID: 64587
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_15_Internal_Void_BinaryWriter_PlacedGadgetV01_0;

			// Token: 0x0400FC4C RID: 64588
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_16_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FC4D RID: 64589
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_17_Internal_Void_BinaryWriter_TreasurePodV01_0;

			// Token: 0x0400FC4E RID: 64590
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_18_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FC4F RID: 64591
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_19_Internal_Void_BinaryWriter_State_0;

			// Token: 0x0400FC50 RID: 64592
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_20_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FC51 RID: 64593
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_21_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FC52 RID: 64594
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_22_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FC53 RID: 64595
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_23_Internal_Void_BinaryWriter_Boolean_0;

			// Token: 0x0400FC54 RID: 64596
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_24_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FC55 RID: 64597
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_25_Internal_Void_BinaryWriter_ResearchDroneV01_0;

			// Token: 0x0400FC56 RID: 64598
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_26_Internal_String_String_0;

			// Token: 0x0400FC57 RID: 64599
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_27_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FC58 RID: 64600
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__27_28_Internal_Void_BinaryWriter_ResourceNodeV01_0;

			// Token: 0x0400FC59 RID: 64601
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_0_Internal_Void_Single_Single_0;

			// Token: 0x0400FC5A RID: 64602
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_1_Internal_Void_Double_Double_0;

			// Token: 0x0400FC5B RID: 64603
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_2_Internal_Void_Single_Single_0;

			// Token: 0x0400FC5C RID: 64604
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_3_Internal_Void_Double_Double_0;

			// Token: 0x0400FC5D RID: 64605
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_4_Internal_Void_GordoV01_GordoV01_0;

			// Token: 0x0400FC5E RID: 64606
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_5_Internal_Void_ResourceWaterV01_ResourceWaterV01_0;

			// Token: 0x0400FC5F RID: 64607
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_6_Internal_Void_PlacedGadgetV01_PlacedGadgetV01_0;

			// Token: 0x0400FC60 RID: 64608
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_7_Internal_Void_TreasurePodV01_TreasurePodV01_0;

			// Token: 0x0400FC61 RID: 64609
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_8_Internal_Void_State_State_0;

			// Token: 0x0400FC62 RID: 64610
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_9_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FC63 RID: 64611
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_10_Internal_Void_Boolean_Boolean_0;

			// Token: 0x0400FC64 RID: 64612
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__29_11_Internal_Void_ResearchDroneV01_ResearchDroneV01_0;
		}
	}
}
