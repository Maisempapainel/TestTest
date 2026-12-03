using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AC8 RID: 2760
	public class PrismaDisruptionsV01 : PersistedDataSet
	{
		// Token: 0x0600E3DB RID: 58331 RVA: 0x003BCF7C File Offset: 0x003BB17C
		// Note: this type is marked as 'beforefieldinit'.
		static PrismaDisruptionsV01()
		{
			Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PrismaDisruptionsV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr);
			PrismaDisruptionsV01.NativeFieldInfoPtr_Entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr, "Entries");
			PrismaDisruptionsV01.NativeFieldInfoPtr_ForecastedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr, "ForecastedTime");
			PrismaDisruptionsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr, 100690564);
			PrismaDisruptionsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr, 100690565);
			PrismaDisruptionsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr, 100690566);
			PrismaDisruptionsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr, 100690567);
			PrismaDisruptionsV01.NativeMethodInfoPtr_Load_Public_Static_PrismaDisruptionsV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr, 100690568);
			PrismaDisruptionsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaDisruptionsV01_PrismaDisruptionsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr, 100690569);
			PrismaDisruptionsV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr, 100690570);
		}

		// Token: 0x170048E9 RID: 18665
		// (get) Token: 0x0600E3DC RID: 58332 RVA: 0x003BD060 File Offset: 0x003BB260
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284572, XrefRangeEnd = 284574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170048EA RID: 18666
		// (get) Token: 0x0600E3DD RID: 58333 RVA: 0x003BD0A4 File Offset: 0x003BB2A4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E3DE RID: 58334 RVA: 0x003BD0EC File Offset: 0x003BB2EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284574, XrefRangeEnd = 284578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3DF RID: 58335 RVA: 0x003BD13C File Offset: 0x003BB33C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284578, XrefRangeEnd = 284582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaDisruptionsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3E0 RID: 58336 RVA: 0x003BD18C File Offset: 0x003BB38C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 284594, RefRangeEnd = 284599, XrefRangeStart = 284582, XrefRangeEnd = 284594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PrismaDisruptionsV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionsV01.NativeMethodInfoPtr_Load_Public_Static_PrismaDisruptionsV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaDisruptionsV01>(intPtr3) : null;
		}

		// Token: 0x0600E3E1 RID: 58337 RVA: 0x003BD1D0 File Offset: 0x003BB3D0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 284617, RefRangeEnd = 284622, XrefRangeStart = 284599, XrefRangeEnd = 284617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PrismaDisruptionsV01 expected, PrismaDisruptionsV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaDisruptionsV01_PrismaDisruptionsV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3E2 RID: 58338 RVA: 0x003BD218 File Offset: 0x003BB418
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 284630, RefRangeEnd = 284646, XrefRangeStart = 284622, XrefRangeEnd = 284630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrismaDisruptionsV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaDisruptionsV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaDisruptionsV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3E3 RID: 58339 RVA: 0x0007AAFC File Offset: 0x00078CFC
		public PrismaDisruptionsV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170048E7 RID: 18663
		// (get) Token: 0x0600E3E4 RID: 58340 RVA: 0x003BD254 File Offset: 0x003BB454
		// (set) Token: 0x0600E3E5 RID: 58341 RVA: 0x0007AB05 File Offset: 0x00078D05
		public unsafe List<PrismaDisruptionAreaV01> Entries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionsV01.NativeFieldInfoPtr_Entries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PrismaDisruptionAreaV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionsV01.NativeFieldInfoPtr_Entries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170048E8 RID: 18664
		// (get) Token: 0x0600E3E6 RID: 58342 RVA: 0x003BD284 File Offset: 0x003BB484
		// (set) Token: 0x0600E3E7 RID: 58343 RVA: 0x0007AB24 File Offset: 0x00078D24
		public unsafe double ForecastedTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionsV01.NativeFieldInfoPtr_ForecastedTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaDisruptionsV01.NativeFieldInfoPtr_ForecastedTime)) = value;
			}
		}

		// Token: 0x04009409 RID: 37897
		private static readonly IntPtr NativeFieldInfoPtr_Entries;

		// Token: 0x0400940A RID: 37898
		private static readonly IntPtr NativeFieldInfoPtr_ForecastedTime;

		// Token: 0x0400940B RID: 37899
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400940C RID: 37900
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400940D RID: 37901
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400940E RID: 37902
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400940F RID: 37903
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PrismaDisruptionsV01_BinaryReader_0;

		// Token: 0x04009410 RID: 37904
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaDisruptionsV01_PrismaDisruptionsV01_0;

		// Token: 0x04009411 RID: 37905
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
