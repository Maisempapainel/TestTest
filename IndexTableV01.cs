using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A9D RID: 2717
	public class IndexTableV01 : PersistedDataSet
	{
		// Token: 0x0600DE4F RID: 56911 RVA: 0x003AC484 File Offset: 0x003AA684
		// Note: this type is marked as 'beforefieldinit'.
		static IndexTableV01()
		{
			Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "IndexTableV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr);
			IndexTableV01.NativeFieldInfoPtr_IndexTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr, "IndexTable");
			IndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr, 100689885);
			IndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr, 100689886);
			IndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr, 100689887);
			IndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr, 100689888);
			IndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr, 100689889);
			IndexTableV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_IndexTableV01_IndexTableV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr, 100689890);
			IndexTableV01.NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr, 100689891);
			IndexTableV01.NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableV01_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr, 100689892);
		}

		// Token: 0x170046C0 RID: 18112
		// (get) Token: 0x0600DE50 RID: 56912 RVA: 0x003AC568 File Offset: 0x003AA768
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268800, XrefRangeEnd = 268802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170046C1 RID: 18113
		// (get) Token: 0x0600DE51 RID: 56913 RVA: 0x003AC5AC File Offset: 0x003AA7AC
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DE52 RID: 56914 RVA: 0x003AC5F4 File Offset: 0x003AA7F4
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IndexTableV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexTableV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE53 RID: 56915 RVA: 0x003AC630 File Offset: 0x003AA830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268802, XrefRangeEnd = 268807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE54 RID: 56916 RVA: 0x003AC680 File Offset: 0x003AA880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE55 RID: 56917 RVA: 0x003AC6D0 File Offset: 0x003AA8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268807, XrefRangeEnd = 268819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(IndexTableV01 a, IndexTableV01 b)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_IndexTableV01_IndexTableV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE56 RID: 56918 RVA: 0x003AC718 File Offset: 0x003AA918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268819, XrefRangeEnd = 268827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexTableV01 MakeSample()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableV01.NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexTableV01>(intPtr3) : null;
		}

		// Token: 0x0600DE57 RID: 56919 RVA: 0x003AC74C File Offset: 0x003AA94C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268827, XrefRangeEnd = 268832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexTableV01 MakeSample([Optional] Il2CppStringArray entries)
		{
			if (entries == null)
			{
				entries = new Il2CppStringArray(0L);
			}
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entries);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableV01.NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableV01_Il2CppStringArray_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexTableV01>(intPtr3) : null;
		}

		// Token: 0x0600DE58 RID: 56920 RVA: 0x00077168 File Offset: 0x00075368
		public static IndexTableV01 MakeSample(params string[] entries)
		{
			return IndexTableV01.MakeSample(new Il2CppStringArray(entries));
		}

		// Token: 0x0600DE59 RID: 56921 RVA: 0x00077175 File Offset: 0x00075375
		public IndexTableV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046BF RID: 18111
		// (get) Token: 0x0600DE5A RID: 56922 RVA: 0x003AC7A0 File Offset: 0x003AA9A0
		// (set) Token: 0x0600DE5B RID: 56923 RVA: 0x0007717E File Offset: 0x0007537E
		public unsafe Il2CppStringArray IndexTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexTableV01.NativeFieldInfoPtr_IndexTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexTableV01.NativeFieldInfoPtr_IndexTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040090B7 RID: 37047
		private static readonly IntPtr NativeFieldInfoPtr_IndexTable;

		// Token: 0x040090B8 RID: 37048
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040090B9 RID: 37049
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040090BA RID: 37050
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040090BB RID: 37051
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040090BC RID: 37052
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040090BD RID: 37053
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_IndexTableV01_IndexTableV01_0;

		// Token: 0x040090BE RID: 37054
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableV01_0;

		// Token: 0x040090BF RID: 37055
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableV01_Il2CppStringArray_0;
	}
}
