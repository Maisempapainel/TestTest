using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AFC RID: 2812
	public class WeatherIndexTableV01 : PersistedDataSet
	{
		// Token: 0x0600E6DF RID: 59103 RVA: 0x003C80C4 File Offset: 0x003C62C4
		// Note: this type is marked as 'beforefieldinit'.
		static WeatherIndexTableV01()
		{
			Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "WeatherIndexTableV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr);
			WeatherIndexTableV01.NativeFieldInfoPtr_PatternIndexTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr, "PatternIndexTable");
			WeatherIndexTableV01.NativeFieldInfoPtr_StateIndexTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr, "StateIndexTable");
			WeatherIndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr, 100691086);
			WeatherIndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr, 100691087);
			WeatherIndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr, 100691088);
			WeatherIndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr, 100691089);
			WeatherIndexTableV01.NativeMethodInfoPtr_Load_Public_Static_WeatherIndexTableV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr, 100691090);
			WeatherIndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr, 100691091);
		}

		// Token: 0x170049E1 RID: 18913
		// (get) Token: 0x0600E6E0 RID: 59104 RVA: 0x003C8194 File Offset: 0x003C6394
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289329, XrefRangeEnd = 289331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherIndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049E2 RID: 18914
		// (get) Token: 0x0600E6E1 RID: 59105 RVA: 0x003C81D8 File Offset: 0x003C63D8
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherIndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E6E2 RID: 59106 RVA: 0x003C8220 File Offset: 0x003C6420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289331, XrefRangeEnd = 289340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherIndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6E3 RID: 59107 RVA: 0x003C8270 File Offset: 0x003C6470
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289340, XrefRangeEnd = 289342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), WeatherIndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6E4 RID: 59108 RVA: 0x003C82C0 File Offset: 0x003C64C0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 289347, RefRangeEnd = 289354, XrefRangeStart = 289342, XrefRangeEnd = 289347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static WeatherIndexTableV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherIndexTableV01.NativeMethodInfoPtr_Load_Public_Static_WeatherIndexTableV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<WeatherIndexTableV01>(intPtr3) : null;
		}

		// Token: 0x0600E6E5 RID: 59109 RVA: 0x003C8304 File Offset: 0x003C6504
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe WeatherIndexTableV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<WeatherIndexTableV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(WeatherIndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6E6 RID: 59110 RVA: 0x0007BF32 File Offset: 0x0007A132
		public WeatherIndexTableV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049DF RID: 18911
		// (get) Token: 0x0600E6E7 RID: 59111 RVA: 0x003C8340 File Offset: 0x003C6540
		// (set) Token: 0x0600E6E8 RID: 59112 RVA: 0x0007BF3B File Offset: 0x0007A13B
		public unsafe Il2CppStringArray PatternIndexTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherIndexTableV01.NativeFieldInfoPtr_PatternIndexTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherIndexTableV01.NativeFieldInfoPtr_PatternIndexTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049E0 RID: 18912
		// (get) Token: 0x0600E6E9 RID: 59113 RVA: 0x003C8370 File Offset: 0x003C6570
		// (set) Token: 0x0600E6EA RID: 59114 RVA: 0x0007BF5A File Offset: 0x0007A15A
		public unsafe Il2CppStringArray StateIndexTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherIndexTableV01.NativeFieldInfoPtr_StateIndexTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(WeatherIndexTableV01.NativeFieldInfoPtr_StateIndexTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009609 RID: 38409
		private static readonly IntPtr NativeFieldInfoPtr_PatternIndexTable;

		// Token: 0x0400960A RID: 38410
		private static readonly IntPtr NativeFieldInfoPtr_StateIndexTable;

		// Token: 0x0400960B RID: 38411
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400960C RID: 38412
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400960D RID: 38413
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400960E RID: 38414
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400960F RID: 38415
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_WeatherIndexTableV01_BinaryReader_0;

		// Token: 0x04009610 RID: 38416
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
