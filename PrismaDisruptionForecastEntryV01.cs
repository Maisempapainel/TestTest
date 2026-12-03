using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AC7 RID: 2759
	public class PrismaDisruptionForecastEntryV01 : PersistedDataSet
	{
		// Token: 0x0600E3CD RID: 58317 RVA: 0x003BCC60 File Offset: 0x003BAE60
		// Note: this type is marked as 'beforefieldinit'.
		static PrismaDisruptionForecastEntryV01()
		{
			Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PrismaDisruptionForecastEntryV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr);
			PrismaDisruptionForecastEntryV01.NativeFieldInfoPtr_EndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr, "EndTime");
			PrismaDisruptionForecastEntryV01.NativeFieldInfoPtr_DisruptionLevels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr, "DisruptionLevels");
			PrismaDisruptionForecastEntryV01.NativeFieldInfoPtr_StartTimes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr, "StartTimes");
			PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr, 100690552);
			PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr, 100690553);
			PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr, 100690554);
			PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr, 100690555);
			PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaDisruptionForecastEntryV01_PrismaDisruptionForecastEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr, 100690556);
			PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr, 100690557);
		}

		// Token: 0x170048E5 RID: 18661
		// (get) Token: 0x0600E3CE RID: 58318 RVA: 0x003BCD44 File Offset: 0x003BAF44
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284494, XrefRangeEnd = 284496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170048E6 RID: 18662
		// (get) Token: 0x0600E3CF RID: 58319 RVA: 0x003BCD88 File Offset: 0x003BAF88
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E3D0 RID: 58320 RVA: 0x003BCDD0 File Offset: 0x003BAFD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284496, XrefRangeEnd = 284534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3D1 RID: 58321 RVA: 0x003BCE20 File Offset: 0x003BB020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284534, XrefRangeEnd = 284570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3D2 RID: 58322 RVA: 0x003BCE70 File Offset: 0x003BB070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284570, XrefRangeEnd = 284572, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PrismaDisruptionForecastEntryV01 expected, PrismaDisruptionForecastEntryV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaDisruptionForecastEntryV01_PrismaDisruptionForecastEntryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3D3 RID: 58323 RVA: 0x003BCEB8 File Offset: 0x003BB0B8
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrismaDisruptionForecastEntryV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionForecastEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3D4 RID: 58324 RVA: 0x0007AA9A File Offset: 0x00078C9A
		public PrismaDisruptionForecastEntryV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170048E2 RID: 18658
		// (get) Token: 0x0600E3D5 RID: 58325 RVA: 0x003BCEF4 File Offset: 0x003BB0F4
		// (set) Token: 0x0600E3D6 RID: 58326 RVA: 0x0007AAA3 File Offset: 0x00078CA3
		public unsafe double EndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionForecastEntryV01.NativeFieldInfoPtr_EndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionForecastEntryV01.NativeFieldInfoPtr_EndTime)) = value;
			}
		}

		// Token: 0x170048E3 RID: 18659
		// (get) Token: 0x0600E3D7 RID: 58327 RVA: 0x003BCF1C File Offset: 0x003BB11C
		// (set) Token: 0x0600E3D8 RID: 58328 RVA: 0x0007AABE File Offset: 0x00078CBE
		public unsafe List<int> DisruptionLevels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionForecastEntryV01.NativeFieldInfoPtr_DisruptionLevels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionForecastEntryV01.NativeFieldInfoPtr_DisruptionLevels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048E4 RID: 18660
		// (get) Token: 0x0600E3D9 RID: 58329 RVA: 0x003BCF4C File Offset: 0x003BB14C
		// (set) Token: 0x0600E3DA RID: 58330 RVA: 0x0007AADD File Offset: 0x00078CDD
		public unsafe List<double> StartTimes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionForecastEntryV01.NativeFieldInfoPtr_StartTimes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionForecastEntryV01.NativeFieldInfoPtr_StartTimes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009400 RID: 37888
		private static readonly IntPtr NativeFieldInfoPtr_EndTime;

		// Token: 0x04009401 RID: 37889
		private static readonly IntPtr NativeFieldInfoPtr_DisruptionLevels;

		// Token: 0x04009402 RID: 37890
		private static readonly IntPtr NativeFieldInfoPtr_StartTimes;

		// Token: 0x04009403 RID: 37891
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009404 RID: 37892
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009405 RID: 37893
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009406 RID: 37894
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009407 RID: 37895
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaDisruptionForecastEntryV01_PrismaDisruptionForecastEntryV01_0;

		// Token: 0x04009408 RID: 37896
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016E5 RID: 5861
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PrismaDisruptionForecastEntryV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601835A RID: 99162 RVA: 0x005B11F8 File Offset: 0x005AF3F8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr);
				PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr, "<>9");
				PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr, "<>9__7_0");
				PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr, "<>9__7_1");
				PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr, "<>9__8_0");
				PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__8_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr, "<>9__8_1");
				PrismaDisruptionForecastEntryV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr, 100690559);
				PrismaDisruptionForecastEntryV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr, 100690560);
				PrismaDisruptionForecastEntryV01.__c.NativeMethodInfoPtr__LoadData_b__7_1_Internal_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr, 100690561);
				PrismaDisruptionForecastEntryV01.__c.NativeMethodInfoPtr__WriteData_b__8_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr, 100690562);
				PrismaDisruptionForecastEntryV01.__c.NativeMethodInfoPtr__WriteData_b__8_1_Internal_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr, 100690563);
			}

			// Token: 0x0601835B RID: 99163 RVA: 0x005B12EC File Offset: 0x005AF4EC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDisruptionForecastEntryV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionForecastEntryV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601835C RID: 99164 RVA: 0x005B1328 File Offset: 0x005AF528
			[CallerCount(0)]
			public unsafe int _LoadData_b__7_0(int level)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionForecastEntryV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601835D RID: 99165 RVA: 0x005B1374 File Offset: 0x005AF574
			[CallerCount(0)]
			public unsafe double _LoadData_b__7_1(double time)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionForecastEntryV01.__c.NativeMethodInfoPtr__LoadData_b__7_1_Internal_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601835E RID: 99166 RVA: 0x005B13C0 File Offset: 0x005AF5C0
			[CallerCount(0)]
			public unsafe int _WriteData_b__8_0(int level)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionForecastEntryV01.__c.NativeMethodInfoPtr__WriteData_b__8_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601835F RID: 99167 RVA: 0x005B140C File Offset: 0x005AF60C
			[CallerCount(0)]
			public unsafe double _WriteData_b__8_1(double time)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref time;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionForecastEntryV01.__c.NativeMethodInfoPtr__WriteData_b__8_1_Internal_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018360 RID: 99168 RVA: 0x000CC37E File Offset: 0x000CA57E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C03 RID: 31747
			// (get) Token: 0x06018361 RID: 99169 RVA: 0x005B1458 File Offset: 0x005AF658
			// (set) Token: 0x06018362 RID: 99170 RVA: 0x000CC387 File Offset: 0x000CA587
			public unsafe static PrismaDisruptionForecastEntryV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionForecastEntryV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C04 RID: 31748
			// (get) Token: 0x06018363 RID: 99171 RVA: 0x005B1480 File Offset: 0x005AF680
			// (set) Token: 0x06018364 RID: 99172 RVA: 0x000CC399 File Offset: 0x000CA599
			public unsafe static Func<int, int> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C05 RID: 31749
			// (get) Token: 0x06018365 RID: 99173 RVA: 0x005B14A8 File Offset: 0x005AF6A8
			// (set) Token: 0x06018366 RID: 99174 RVA: 0x000CC3AB File Offset: 0x000CA5AB
			public unsafe static Func<double, double> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C06 RID: 31750
			// (get) Token: 0x06018367 RID: 99175 RVA: 0x005B14D0 File Offset: 0x005AF6D0
			// (set) Token: 0x06018368 RID: 99176 RVA: 0x000CC3BD File Offset: 0x000CA5BD
			public unsafe static Func<int, int> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C07 RID: 31751
			// (get) Token: 0x06018369 RID: 99177 RVA: 0x005B14F8 File Offset: 0x005AF6F8
			// (set) Token: 0x0601836A RID: 99178 RVA: 0x000CC3CF File Offset: 0x000CA5CF
			public unsafe static Func<double, double> __9__8_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__8_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PrismaDisruptionForecastEntryV01.__c.NativeFieldInfoPtr___9__8_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FA8B RID: 64139
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FA8C RID: 64140
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400FA8D RID: 64141
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x0400FA8E RID: 64142
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0400FA8F RID: 64143
			private static readonly IntPtr NativeFieldInfoPtr___9__8_1;

			// Token: 0x0400FA90 RID: 64144
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FA91 RID: 64145
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA92 RID: 64146
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_1_Internal_Double_Double_0;

			// Token: 0x0400FA93 RID: 64147
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_0_Internal_Int32_Int32_0;

			// Token: 0x0400FA94 RID: 64148
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_1_Internal_Double_Double_0;
		}
	}
}
