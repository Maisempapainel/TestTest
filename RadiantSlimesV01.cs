using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AD0 RID: 2768
	public class RadiantSlimesV01 : PersistedDataSet
	{
		// Token: 0x0600E446 RID: 58438 RVA: 0x003BE4D0 File Offset: 0x003BC6D0
		// Note: this type is marked as 'beforefieldinit'.
		static RadiantSlimesV01()
		{
			Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "RadiantSlimesV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr);
			RadiantSlimesV01.NativeFieldInfoPtr_LastTimeRadiantCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, "LastTimeRadiantCollected");
			RadiantSlimesV01.NativeFieldInfoPtr_RadiantsCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, "RadiantsCollected");
			RadiantSlimesV01.NativeFieldInfoPtr_LostRadiantIdQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, "LostRadiantIdQueue");
			RadiantSlimesV01.NativeFieldInfoPtr_LostRadiantTimeQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, "LostRadiantTimeQueue");
			RadiantSlimesV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, 100690615);
			RadiantSlimesV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, 100690616);
			RadiantSlimesV01.NativeMethodInfoPtr_Load_Public_Static_RadiantSlimesV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, 100690617);
			RadiantSlimesV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, 100690618);
			RadiantSlimesV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, 100690619);
			RadiantSlimesV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantSlimesV01_RadiantSlimesV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, 100690620);
			RadiantSlimesV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, 100690621);
		}

		// Token: 0x1700490E RID: 18702
		// (get) Token: 0x0600E447 RID: 58439 RVA: 0x003BE5DC File Offset: 0x003BC7DC
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285059, XrefRangeEnd = 285061, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700490F RID: 18703
		// (get) Token: 0x0600E448 RID: 58440 RVA: 0x003BE620 File Offset: 0x003BC820
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E449 RID: 58441 RVA: 0x003BE668 File Offset: 0x003BC868
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285061, XrefRangeEnd = 285087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RadiantSlimesV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.NativeMethodInfoPtr_Load_Public_Static_RadiantSlimesV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadiantSlimesV01>(intPtr3) : null;
		}

		// Token: 0x0600E44A RID: 58442 RVA: 0x003BE6AC File Offset: 0x003BC8AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285087, XrefRangeEnd = 285155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E44B RID: 58443 RVA: 0x003BE6FC File Offset: 0x003BC8FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285155, XrefRangeEnd = 285221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E44C RID: 58444 RVA: 0x003BE74C File Offset: 0x003BC94C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285221, XrefRangeEnd = 285252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(RadiantSlimesV01 expected, RadiantSlimesV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantSlimesV01_RadiantSlimesV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E44D RID: 58445 RVA: 0x003BE794 File Offset: 0x003BC994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285252, XrefRangeEnd = 285274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantSlimesV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E44E RID: 58446 RVA: 0x0007AE5B File Offset: 0x0007905B
		public RadiantSlimesV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700490A RID: 18698
		// (get) Token: 0x0600E44F RID: 58447 RVA: 0x003BE7D0 File Offset: 0x003BC9D0
		// (set) Token: 0x0600E450 RID: 58448 RVA: 0x0007AE64 File Offset: 0x00079064
		public unsafe double LastTimeRadiantCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV01.NativeFieldInfoPtr_LastTimeRadiantCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV01.NativeFieldInfoPtr_LastTimeRadiantCollected)) = value;
			}
		}

		// Token: 0x1700490B RID: 18699
		// (get) Token: 0x0600E451 RID: 58449 RVA: 0x003BE7F8 File Offset: 0x003BC9F8
		// (set) Token: 0x0600E452 RID: 58450 RVA: 0x0007AE7F File Offset: 0x0007907F
		public unsafe Dictionary<int, int> RadiantsCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV01.NativeFieldInfoPtr_RadiantsCollected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV01.NativeFieldInfoPtr_RadiantsCollected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700490C RID: 18700
		// (get) Token: 0x0600E453 RID: 58451 RVA: 0x003BE828 File Offset: 0x003BCA28
		// (set) Token: 0x0600E454 RID: 58452 RVA: 0x0007AE9E File Offset: 0x0007909E
		public unsafe List<int> LostRadiantIdQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV01.NativeFieldInfoPtr_LostRadiantIdQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV01.NativeFieldInfoPtr_LostRadiantIdQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700490D RID: 18701
		// (get) Token: 0x0600E455 RID: 58453 RVA: 0x003BE858 File Offset: 0x003BCA58
		// (set) Token: 0x0600E456 RID: 58454 RVA: 0x0007AEBD File Offset: 0x000790BD
		public unsafe List<double> LostRadiantTimeQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV01.NativeFieldInfoPtr_LostRadiantTimeQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV01.NativeFieldInfoPtr_LostRadiantTimeQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400944D RID: 37965
		private static readonly IntPtr NativeFieldInfoPtr_LastTimeRadiantCollected;

		// Token: 0x0400944E RID: 37966
		private static readonly IntPtr NativeFieldInfoPtr_RadiantsCollected;

		// Token: 0x0400944F RID: 37967
		private static readonly IntPtr NativeFieldInfoPtr_LostRadiantIdQueue;

		// Token: 0x04009450 RID: 37968
		private static readonly IntPtr NativeFieldInfoPtr_LostRadiantTimeQueue;

		// Token: 0x04009451 RID: 37969
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009452 RID: 37970
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009453 RID: 37971
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_RadiantSlimesV01_BinaryReader_0;

		// Token: 0x04009454 RID: 37972
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009455 RID: 37973
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009456 RID: 37974
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantSlimesV01_RadiantSlimesV01_0;

		// Token: 0x04009457 RID: 37975
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016EA RID: 5866
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RadiantSlimesV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601838E RID: 99214 RVA: 0x005B1C38 File Offset: 0x005AFE38
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadiantSlimesV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr);
				RadiantSlimesV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, "<>9");
				RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, "<>9__9_0");
				RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, "<>9__9_1");
				RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, "<>9__9_2");
				RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, "<>9__9_3");
				RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, "<>9__10_0");
				RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, "<>9__10_1");
				RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, "<>9__10_2");
				RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, "<>9__10_3");
				RadiantSlimesV01.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, "<>9__11_0");
				RadiantSlimesV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, 100690623);
				RadiantSlimesV01.__c.NativeMethodInfoPtr__LoadData_b__9_0_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, 100690624);
				RadiantSlimesV01.__c.NativeMethodInfoPtr__LoadData_b__9_1_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, 100690625);
				RadiantSlimesV01.__c.NativeMethodInfoPtr__LoadData_b__9_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, 100690626);
				RadiantSlimesV01.__c.NativeMethodInfoPtr__LoadData_b__9_3_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, 100690627);
				RadiantSlimesV01.__c.NativeMethodInfoPtr__WriteData_b__10_0_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, 100690628);
				RadiantSlimesV01.__c.NativeMethodInfoPtr__WriteData_b__10_1_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, 100690629);
				RadiantSlimesV01.__c.NativeMethodInfoPtr__WriteData_b__10_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, 100690630);
				RadiantSlimesV01.__c.NativeMethodInfoPtr__WriteData_b__10_3_Internal_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, 100690631);
				RadiantSlimesV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__11_0_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr, 100690632);
			}

			// Token: 0x0601838F RID: 99215 RVA: 0x005B1DF4 File Offset: 0x005AFFF4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018390 RID: 99216 RVA: 0x005B1E30 File Offset: 0x005B0030
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__9_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.__c.NativeMethodInfoPtr__LoadData_b__9_0_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018391 RID: 99217 RVA: 0x005B1E80 File Offset: 0x005B0080
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__9_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.__c.NativeMethodInfoPtr__LoadData_b__9_1_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018392 RID: 99218 RVA: 0x005B1ED0 File Offset: 0x005B00D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__9_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.__c.NativeMethodInfoPtr__LoadData_b__9_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018393 RID: 99219 RVA: 0x005B1F20 File Offset: 0x005B0120
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285058, XrefRangeEnd = 285059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__9_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.__c.NativeMethodInfoPtr__LoadData_b__9_3_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018394 RID: 99220 RVA: 0x005B1F70 File Offset: 0x005B0170
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_0(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.__c.NativeMethodInfoPtr__WriteData_b__10_0_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018395 RID: 99221 RVA: 0x005B1FC0 File Offset: 0x005B01C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_1(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.__c.NativeMethodInfoPtr__WriteData_b__10_1_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018396 RID: 99222 RVA: 0x005B2010 File Offset: 0x005B0210
			[CallerCount(0)]
			public unsafe int _WriteData_b__10_2(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.__c.NativeMethodInfoPtr__WriteData_b__10_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018397 RID: 99223 RVA: 0x005B205C File Offset: 0x005B025C
			[CallerCount(0)]
			public unsafe double _WriteData_b__10_3(double i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.__c.NativeMethodInfoPtr__WriteData_b__10_3_Internal_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018398 RID: 99224 RVA: 0x005B20A8 File Offset: 0x005B02A8
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__11_0(int a, int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref a;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__11_0_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018399 RID: 99225 RVA: 0x000CC4DB File Offset: 0x000CA6DB
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C0F RID: 31759
			// (get) Token: 0x0601839A RID: 99226 RVA: 0x005B20F4 File Offset: 0x005B02F4
			// (set) Token: 0x0601839B RID: 99227 RVA: 0x000CC4E4 File Offset: 0x000CA6E4
			public unsafe static RadiantSlimesV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RadiantSlimesV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C10 RID: 31760
			// (get) Token: 0x0601839C RID: 99228 RVA: 0x005B211C File Offset: 0x005B031C
			// (set) Token: 0x0601839D RID: 99229 RVA: 0x000CC4F6 File Offset: 0x000CA6F6
			public unsafe static Func<BinaryReader, int> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C11 RID: 31761
			// (get) Token: 0x0601839E RID: 99230 RVA: 0x005B2144 File Offset: 0x005B0344
			// (set) Token: 0x0601839F RID: 99231 RVA: 0x000CC508 File Offset: 0x000CA708
			public unsafe static Func<BinaryReader, int> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C12 RID: 31762
			// (get) Token: 0x060183A0 RID: 99232 RVA: 0x005B216C File Offset: 0x005B036C
			// (set) Token: 0x060183A1 RID: 99233 RVA: 0x000CC51A File Offset: 0x000CA71A
			public unsafe static Func<BinaryReader, int> __9__9_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C13 RID: 31763
			// (get) Token: 0x060183A2 RID: 99234 RVA: 0x005B2194 File Offset: 0x005B0394
			// (set) Token: 0x060183A3 RID: 99235 RVA: 0x000CC52C File Offset: 0x000CA72C
			public unsafe static Func<BinaryReader, double> __9__9_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__9_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C14 RID: 31764
			// (get) Token: 0x060183A4 RID: 99236 RVA: 0x005B21BC File Offset: 0x005B03BC
			// (set) Token: 0x060183A5 RID: 99237 RVA: 0x000CC53E File Offset: 0x000CA73E
			public unsafe static Action<BinaryWriter, int> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C15 RID: 31765
			// (get) Token: 0x060183A6 RID: 99238 RVA: 0x005B21E4 File Offset: 0x005B03E4
			// (set) Token: 0x060183A7 RID: 99239 RVA: 0x000CC550 File Offset: 0x000CA750
			public unsafe static Action<BinaryWriter, int> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C16 RID: 31766
			// (get) Token: 0x060183A8 RID: 99240 RVA: 0x005B220C File Offset: 0x005B040C
			// (set) Token: 0x060183A9 RID: 99241 RVA: 0x000CC562 File Offset: 0x000CA762
			public unsafe static Func<int, int> __9__10_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C17 RID: 31767
			// (get) Token: 0x060183AA RID: 99242 RVA: 0x005B2234 File Offset: 0x005B0434
			// (set) Token: 0x060183AB RID: 99243 RVA: 0x000CC574 File Offset: 0x000CA774
			public unsafe static Func<double, double> __9__10_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__10_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C18 RID: 31768
			// (get) Token: 0x060183AC RID: 99244 RVA: 0x005B225C File Offset: 0x005B045C
			// (set) Token: 0x060183AD RID: 99245 RVA: 0x000CC586 File Offset: 0x000CA786
			public unsafe static Action<int, int> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV01.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FAA9 RID: 64169
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FAAA RID: 64170
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x0400FAAB RID: 64171
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x0400FAAC RID: 64172
			private static readonly IntPtr NativeFieldInfoPtr___9__9_2;

			// Token: 0x0400FAAD RID: 64173
			private static readonly IntPtr NativeFieldInfoPtr___9__9_3;

			// Token: 0x0400FAAE RID: 64174
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400FAAF RID: 64175
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x0400FAB0 RID: 64176
			private static readonly IntPtr NativeFieldInfoPtr___9__10_2;

			// Token: 0x0400FAB1 RID: 64177
			private static readonly IntPtr NativeFieldInfoPtr___9__10_3;

			// Token: 0x0400FAB2 RID: 64178
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x0400FAB3 RID: 64179
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FAB4 RID: 64180
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_0_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FAB5 RID: 64181
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_1_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FAB6 RID: 64182
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FAB7 RID: 64183
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_3_Internal_Double_BinaryReader_0;

			// Token: 0x0400FAB8 RID: 64184
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_0_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FAB9 RID: 64185
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_1_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FABA RID: 64186
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_2_Internal_Int32_Int32_0;

			// Token: 0x0400FABB RID: 64187
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_3_Internal_Double_Double_0;

			// Token: 0x0400FABC RID: 64188
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__11_0_Internal_Void_Int32_Int32_0;
		}
	}
}
