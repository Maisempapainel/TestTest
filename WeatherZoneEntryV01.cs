using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AFE RID: 2814
	public class WeatherZoneEntryV01 : PersistedDataSet
	{
		// Token: 0x0600E6F6 RID: 59126 RVA: 0x003C8694 File Offset: 0x003C6894
		// Note: this type is marked as 'beforefieldinit'.
		static WeatherZoneEntryV01()
		{
			Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WeatherZoneEntryV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr);
			WeatherZoneEntryV01.NativeFieldInfoPtr_ZoneID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, "ZoneID");
			WeatherZoneEntryV01.NativeFieldInfoPtr_Forecast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, "Forecast");
			WeatherZoneEntryV01.NativeFieldInfoPtr_StateCompletionTimeIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, "StateCompletionTimeIDs");
			WeatherZoneEntryV01.NativeFieldInfoPtr_StateCompletionTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, "StateCompletionTimes");
			WeatherZoneEntryV01.NativeFieldInfoPtr_PatternCompletionTimeIDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, "PatternCompletionTimeIDs");
			WeatherZoneEntryV01.NativeFieldInfoPtr_PatternCompletionTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, "PatternCompletionTimes");
			WeatherZoneEntryV01.NativeFieldInfoPtr_WindDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, "WindDirection");
			WeatherZoneEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, 100691099);
			WeatherZoneEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, 100691100);
			WeatherZoneEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, 100691101);
			WeatherZoneEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, 100691102);
			WeatherZoneEntryV01.NativeMethodInfoPtr_Load_Public_Static_WeatherZoneEntryV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, 100691103);
			WeatherZoneEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WeatherZoneEntryV01_WeatherZoneEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, 100691104);
			WeatherZoneEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, 100691105);
		}

		// Token: 0x170049ED RID: 18925
		// (get) Token: 0x0600E6F7 RID: 59127 RVA: 0x003C87DC File Offset: 0x003C69DC
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289423, XrefRangeEnd = 289425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherZoneEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049EE RID: 18926
		// (get) Token: 0x0600E6F8 RID: 59128 RVA: 0x003C8820 File Offset: 0x003C6A20
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherZoneEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E6F9 RID: 59129 RVA: 0x003C8868 File Offset: 0x003C6A68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289425, XrefRangeEnd = 289505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherZoneEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6FA RID: 59130 RVA: 0x003C88B8 File Offset: 0x003C6AB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289505, XrefRangeEnd = 289575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherZoneEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6FB RID: 59131 RVA: 0x003C8908 File Offset: 0x003C6B08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289575, XrefRangeEnd = 289616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WeatherZoneEntryV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.NativeMethodInfoPtr_Load_Public_Static_WeatherZoneEntryV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherZoneEntryV01>(intPtr3) : null;
		}

		// Token: 0x0600E6FC RID: 59132 RVA: 0x003C894C File Offset: 0x003C6B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289616, XrefRangeEnd = 289625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WeatherZoneEntryV01 expected, WeatherZoneEntryV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WeatherZoneEntryV01_WeatherZoneEntryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6FD RID: 59133 RVA: 0x003C8994 File Offset: 0x003C6B94
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 289662, RefRangeEnd = 289663, XrefRangeStart = 289625, XrefRangeEnd = 289662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WeatherZoneEntryV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6FE RID: 59134 RVA: 0x0007BFA1 File Offset: 0x0007A1A1
		public WeatherZoneEntryV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049E6 RID: 18918
		// (get) Token: 0x0600E6FF RID: 59135 RVA: 0x003C89D0 File Offset: 0x003C6BD0
		// (set) Token: 0x0600E700 RID: 59136 RVA: 0x0007BFAA File Offset: 0x0007A1AA
		public unsafe int ZoneID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_ZoneID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_ZoneID)) = value;
			}
		}

		// Token: 0x170049E7 RID: 18919
		// (get) Token: 0x0600E701 RID: 59137 RVA: 0x003C89F8 File Offset: 0x003C6BF8
		// (set) Token: 0x0600E702 RID: 59138 RVA: 0x0007BFC5 File Offset: 0x0007A1C5
		public unsafe List<WeatherForecastEntryV01> Forecast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_Forecast);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<WeatherForecastEntryV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_Forecast), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049E8 RID: 18920
		// (get) Token: 0x0600E703 RID: 59139 RVA: 0x003C8A28 File Offset: 0x003C6C28
		// (set) Token: 0x0600E704 RID: 59140 RVA: 0x0007BFE4 File Offset: 0x0007A1E4
		public unsafe List<int> StateCompletionTimeIDs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_StateCompletionTimeIDs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_StateCompletionTimeIDs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049E9 RID: 18921
		// (get) Token: 0x0600E705 RID: 59141 RVA: 0x003C8A58 File Offset: 0x003C6C58
		// (set) Token: 0x0600E706 RID: 59142 RVA: 0x0007C003 File Offset: 0x0007A203
		public unsafe List<double> StateCompletionTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_StateCompletionTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_StateCompletionTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049EA RID: 18922
		// (get) Token: 0x0600E707 RID: 59143 RVA: 0x003C8A88 File Offset: 0x003C6C88
		// (set) Token: 0x0600E708 RID: 59144 RVA: 0x0007C022 File Offset: 0x0007A222
		public unsafe List<int> PatternCompletionTimeIDs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_PatternCompletionTimeIDs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_PatternCompletionTimeIDs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049EB RID: 18923
		// (get) Token: 0x0600E709 RID: 59145 RVA: 0x003C8AB8 File Offset: 0x003C6CB8
		// (set) Token: 0x0600E70A RID: 59146 RVA: 0x0007C041 File Offset: 0x0007A241
		public unsafe List<double> PatternCompletionTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_PatternCompletionTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_PatternCompletionTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049EC RID: 18924
		// (get) Token: 0x0600E70B RID: 59147 RVA: 0x003C8AE8 File Offset: 0x003C6CE8
		// (set) Token: 0x0600E70C RID: 59148 RVA: 0x0007C060 File Offset: 0x0007A260
		public unsafe Vector3V01 WindDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_WindDirection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherZoneEntryV01.NativeFieldInfoPtr_WindDirection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009619 RID: 38425
		private static readonly IntPtr NativeFieldInfoPtr_ZoneID;

		// Token: 0x0400961A RID: 38426
		private static readonly IntPtr NativeFieldInfoPtr_Forecast;

		// Token: 0x0400961B RID: 38427
		private static readonly IntPtr NativeFieldInfoPtr_StateCompletionTimeIDs;

		// Token: 0x0400961C RID: 38428
		private static readonly IntPtr NativeFieldInfoPtr_StateCompletionTimes;

		// Token: 0x0400961D RID: 38429
		private static readonly IntPtr NativeFieldInfoPtr_PatternCompletionTimeIDs;

		// Token: 0x0400961E RID: 38430
		private static readonly IntPtr NativeFieldInfoPtr_PatternCompletionTimes;

		// Token: 0x0400961F RID: 38431
		private static readonly IntPtr NativeFieldInfoPtr_WindDirection;

		// Token: 0x04009620 RID: 38432
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009621 RID: 38433
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009622 RID: 38434
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009623 RID: 38435
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009624 RID: 38436
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WeatherZoneEntryV01_BinaryReader_0;

		// Token: 0x04009625 RID: 38437
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WeatherZoneEntryV01_WeatherZoneEntryV01_0;

		// Token: 0x04009626 RID: 38438
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001703 RID: 5891
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.WeatherZoneEntryV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601856D RID: 99693 RVA: 0x005B7778 File Offset: 0x005B5978
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<WeatherZoneEntryV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr);
				WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, "<>9");
				WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, "<>9__11_0");
				WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, "<>9__11_1");
				WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, "<>9__11_2");
				WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, "<>9__11_3");
				WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, "<>9__12_0");
				WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, "<>9__12_1");
				WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, "<>9__12_2");
				WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, "<>9__12_3");
				WeatherZoneEntryV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, 100691107);
				WeatherZoneEntryV01.__c.NativeMethodInfoPtr__LoadData_b__11_0_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, 100691108);
				WeatherZoneEntryV01.__c.NativeMethodInfoPtr__LoadData_b__11_1_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, 100691109);
				WeatherZoneEntryV01.__c.NativeMethodInfoPtr__LoadData_b__11_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, 100691110);
				WeatherZoneEntryV01.__c.NativeMethodInfoPtr__LoadData_b__11_3_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, 100691111);
				WeatherZoneEntryV01.__c.NativeMethodInfoPtr__WriteData_b__12_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, 100691112);
				WeatherZoneEntryV01.__c.NativeMethodInfoPtr__WriteData_b__12_1_Internal_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, 100691113);
				WeatherZoneEntryV01.__c.NativeMethodInfoPtr__WriteData_b__12_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, 100691114);
				WeatherZoneEntryV01.__c.NativeMethodInfoPtr__WriteData_b__12_3_Internal_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr, 100691115);
			}

			// Token: 0x0601856E RID: 99694 RVA: 0x005B790C File Offset: 0x005B5B0C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherZoneEntryV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601856F RID: 99695 RVA: 0x005B7948 File Offset: 0x005B5B48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__11_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.__c.NativeMethodInfoPtr__LoadData_b__11_0_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018570 RID: 99696 RVA: 0x005B7998 File Offset: 0x005B5B98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__11_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.__c.NativeMethodInfoPtr__LoadData_b__11_1_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018571 RID: 99697 RVA: 0x005B79E8 File Offset: 0x005B5BE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__11_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.__c.NativeMethodInfoPtr__LoadData_b__11_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018572 RID: 99698 RVA: 0x005B7A38 File Offset: 0x005B5C38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__11_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.__c.NativeMethodInfoPtr__LoadData_b__11_3_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018573 RID: 99699 RVA: 0x005B7A88 File Offset: 0x005B5C88
			[CallerCount(0)]
			public unsafe int _WriteData_b__12_0(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.__c.NativeMethodInfoPtr__WriteData_b__12_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018574 RID: 99700 RVA: 0x005B7AD4 File Offset: 0x005B5CD4
			[CallerCount(0)]
			public unsafe double _WriteData_b__12_1(double d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.__c.NativeMethodInfoPtr__WriteData_b__12_1_Internal_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018575 RID: 99701 RVA: 0x005B7B20 File Offset: 0x005B5D20
			[CallerCount(0)]
			public unsafe int _WriteData_b__12_2(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.__c.NativeMethodInfoPtr__WriteData_b__12_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018576 RID: 99702 RVA: 0x005B7B6C File Offset: 0x005B5D6C
			[CallerCount(0)]
			public unsafe double _WriteData_b__12_3(double d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref d;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherZoneEntryV01.__c.NativeMethodInfoPtr__WriteData_b__12_3_Internal_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018577 RID: 99703 RVA: 0x000CD08D File Offset: 0x000CB28D
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C9E RID: 31902
			// (get) Token: 0x06018578 RID: 99704 RVA: 0x005B7BB8 File Offset: 0x005B5DB8
			// (set) Token: 0x06018579 RID: 99705 RVA: 0x000CD096 File Offset: 0x000CB296
			public unsafe static WeatherZoneEntryV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeatherZoneEntryV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C9F RID: 31903
			// (get) Token: 0x0601857A RID: 99706 RVA: 0x005B7BE0 File Offset: 0x005B5DE0
			// (set) Token: 0x0601857B RID: 99707 RVA: 0x000CD0A8 File Offset: 0x000CB2A8
			public unsafe static Func<BinaryReader, int> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CA0 RID: 31904
			// (get) Token: 0x0601857C RID: 99708 RVA: 0x005B7C08 File Offset: 0x005B5E08
			// (set) Token: 0x0601857D RID: 99709 RVA: 0x000CD0BA File Offset: 0x000CB2BA
			public unsafe static Func<BinaryReader, double> __9__11_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CA1 RID: 31905
			// (get) Token: 0x0601857E RID: 99710 RVA: 0x005B7C30 File Offset: 0x005B5E30
			// (set) Token: 0x0601857F RID: 99711 RVA: 0x000CD0CC File Offset: 0x000CB2CC
			public unsafe static Func<BinaryReader, int> __9__11_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CA2 RID: 31906
			// (get) Token: 0x06018580 RID: 99712 RVA: 0x005B7C58 File Offset: 0x005B5E58
			// (set) Token: 0x06018581 RID: 99713 RVA: 0x000CD0DE File Offset: 0x000CB2DE
			public unsafe static Func<BinaryReader, double> __9__11_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__11_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CA3 RID: 31907
			// (get) Token: 0x06018582 RID: 99714 RVA: 0x005B7C80 File Offset: 0x005B5E80
			// (set) Token: 0x06018583 RID: 99715 RVA: 0x000CD0F0 File Offset: 0x000CB2F0
			public unsafe static Func<int, int> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CA4 RID: 31908
			// (get) Token: 0x06018584 RID: 99716 RVA: 0x005B7CA8 File Offset: 0x005B5EA8
			// (set) Token: 0x06018585 RID: 99717 RVA: 0x000CD102 File Offset: 0x000CB302
			public unsafe static Func<double, double> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CA5 RID: 31909
			// (get) Token: 0x06018586 RID: 99718 RVA: 0x005B7CD0 File Offset: 0x005B5ED0
			// (set) Token: 0x06018587 RID: 99719 RVA: 0x000CD114 File Offset: 0x000CB314
			public unsafe static Func<int, int> __9__12_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007CA6 RID: 31910
			// (get) Token: 0x06018588 RID: 99720 RVA: 0x005B7CF8 File Offset: 0x005B5EF8
			// (set) Token: 0x06018589 RID: 99721 RVA: 0x000CD126 File Offset: 0x000CB326
			public unsafe static Func<double, double> __9__12_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(WeatherZoneEntryV01.__c.NativeFieldInfoPtr___9__12_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FBC5 RID: 64453
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FBC6 RID: 64454
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x0400FBC7 RID: 64455
			private static readonly IntPtr NativeFieldInfoPtr___9__11_1;

			// Token: 0x0400FBC8 RID: 64456
			private static readonly IntPtr NativeFieldInfoPtr___9__11_2;

			// Token: 0x0400FBC9 RID: 64457
			private static readonly IntPtr NativeFieldInfoPtr___9__11_3;

			// Token: 0x0400FBCA RID: 64458
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400FBCB RID: 64459
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x0400FBCC RID: 64460
			private static readonly IntPtr NativeFieldInfoPtr___9__12_2;

			// Token: 0x0400FBCD RID: 64461
			private static readonly IntPtr NativeFieldInfoPtr___9__12_3;

			// Token: 0x0400FBCE RID: 64462
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FBCF RID: 64463
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__11_0_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FBD0 RID: 64464
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__11_1_Internal_Double_BinaryReader_0;

			// Token: 0x0400FBD1 RID: 64465
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__11_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FBD2 RID: 64466
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__11_3_Internal_Double_BinaryReader_0;

			// Token: 0x0400FBD3 RID: 64467
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_0_Internal_Int32_Int32_0;

			// Token: 0x0400FBD4 RID: 64468
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_1_Internal_Double_Double_0;

			// Token: 0x0400FBD5 RID: 64469
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_2_Internal_Int32_Int32_0;

			// Token: 0x0400FBD6 RID: 64470
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_3_Internal_Double_Double_0;
		}
	}
}
