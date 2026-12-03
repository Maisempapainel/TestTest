using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AFD RID: 2813
	public class WeatherV01 : PersistedDataSet
	{
		// Token: 0x0600E6EB RID: 59115 RVA: 0x003C83A0 File Offset: 0x003C65A0
		// Note: this type is marked as 'beforefieldinit'.
		static WeatherV01()
		{
			Il2CppClassPointerStore<WeatherV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WeatherV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherV01>.NativeClassPtr);
			WeatherV01.NativeFieldInfoPtr_Entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherV01>.NativeClassPtr, "Entries");
			WeatherV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherV01>.NativeClassPtr, 100691092);
			WeatherV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherV01>.NativeClassPtr, 100691093);
			WeatherV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherV01>.NativeClassPtr, 100691094);
			WeatherV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherV01>.NativeClassPtr, 100691095);
			WeatherV01.NativeMethodInfoPtr_Load_Public_Static_WeatherV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherV01>.NativeClassPtr, 100691096);
			WeatherV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WeatherV01_WeatherV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherV01>.NativeClassPtr, 100691097);
			WeatherV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherV01>.NativeClassPtr, 100691098);
		}

		// Token: 0x170049E4 RID: 18916
		// (get) Token: 0x0600E6EC RID: 59116 RVA: 0x003C8470 File Offset: 0x003C6670
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289354, XrefRangeEnd = 289356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049E5 RID: 18917
		// (get) Token: 0x0600E6ED RID: 59117 RVA: 0x003C84B4 File Offset: 0x003C66B4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E6EE RID: 59118 RVA: 0x003C84FC File Offset: 0x003C66FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289356, XrefRangeEnd = 289360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6EF RID: 59119 RVA: 0x003C854C File Offset: 0x003C674C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289360, XrefRangeEnd = 289363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6F0 RID: 59120 RVA: 0x003C859C File Offset: 0x003C679C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 289375, RefRangeEnd = 289383, XrefRangeStart = 289363, XrefRangeEnd = 289375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WeatherV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherV01.NativeMethodInfoPtr_Load_Public_Static_WeatherV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherV01>(intPtr3) : null;
		}

		// Token: 0x0600E6F1 RID: 59121 RVA: 0x003C85E0 File Offset: 0x003C67E0
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 289399, RefRangeEnd = 289407, XrefRangeStart = 289383, XrefRangeEnd = 289399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(WeatherV01 expected, WeatherV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WeatherV01_WeatherV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6F2 RID: 59122 RVA: 0x003C8628 File Offset: 0x003C6828
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 289415, RefRangeEnd = 289423, XrefRangeStart = 289407, XrefRangeEnd = 289415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WeatherV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6F3 RID: 59123 RVA: 0x0007BF79 File Offset: 0x0007A179
		public WeatherV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049E3 RID: 18915
		// (get) Token: 0x0600E6F4 RID: 59124 RVA: 0x003C8664 File Offset: 0x003C6864
		// (set) Token: 0x0600E6F5 RID: 59125 RVA: 0x0007BF82 File Offset: 0x0007A182
		public unsafe List<WeatherZoneEntryV01> Entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherV01.NativeFieldInfoPtr_Entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<WeatherZoneEntryV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherV01.NativeFieldInfoPtr_Entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009611 RID: 38417
		private static readonly IntPtr NativeFieldInfoPtr_Entries;

		// Token: 0x04009612 RID: 38418
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009613 RID: 38419
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009614 RID: 38420
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009615 RID: 38421
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009616 RID: 38422
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WeatherV01_BinaryReader_0;

		// Token: 0x04009617 RID: 38423
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_WeatherV01_WeatherV01_0;

		// Token: 0x04009618 RID: 38424
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
