using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Reflection;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A9C RID: 2716
	public class IndexTableLookupV01 : PersistedDataSet
	{
		// Token: 0x0600DE38 RID: 56888 RVA: 0x003ABE04 File Offset: 0x003AA004
		// Note: this type is marked as 'beforefieldinit'.
		static IndexTableLookupV01()
		{
			Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "IndexTableLookupV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr);
			IndexTableLookupV01.NativeFieldInfoPtr__typeNamespacePrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, "_typeNamespacePrefix");
			IndexTableLookupV01.NativeFieldInfoPtr__indexTables = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, "_indexTables");
			IndexTableLookupV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689868);
			IndexTableLookupV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689869);
			IndexTableLookupV01.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689870);
			IndexTableLookupV01.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689871);
			IndexTableLookupV01.NativeMethodInfoPtr_SetIndexTable_Public_Void_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689872);
			IndexTableLookupV01.NativeMethodInfoPtr_GetIndexTable_Public_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689873);
			IndexTableLookupV01.NativeMethodInfoPtr_SetIndexTable_Public_Void_Type_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689874);
			IndexTableLookupV01.NativeMethodInfoPtr_GetIndexTable_Public_Il2CppStringArray_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689875);
			IndexTableLookupV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689876);
			IndexTableLookupV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689877);
			IndexTableLookupV01.NativeMethodInfoPtr_GetTypeNameWithoutPrefix_Private_Static_String_Type_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689878);
			IndexTableLookupV01.NativeMethodInfoPtr_GetTypeNameByStringWithPrefix_Private_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689879);
			IndexTableLookupV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_IndexTableLookupV01_IndexTableLookupV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689880);
			IndexTableLookupV01.NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableLookupV01_Type_Int32_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689881);
			IndexTableLookupV01.NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableLookupV01_String_Int32_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, 100689882);
		}

		// Token: 0x170046BD RID: 18109
		// (get) Token: 0x0600DE39 RID: 56889 RVA: 0x003ABF88 File Offset: 0x003AA188
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268524, XrefRangeEnd = 268526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IndexTableLookupV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170046BE RID: 18110
		// (get) Token: 0x0600DE3A RID: 56890 RVA: 0x003ABFCC File Offset: 0x003AA1CC
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IndexTableLookupV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DE3B RID: 56891 RVA: 0x003AC014 File Offset: 0x003AA214
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 268539, RefRangeEnd = 268543, XrefRangeStart = 268526, XrefRangeEnd = 268539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IndexTableLookupV01(string typeNamespacePrefix) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(typeNamespacePrefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE3C RID: 56892 RVA: 0x003AC060 File Offset: 0x003AA260
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268543, XrefRangeEnd = 268547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE3D RID: 56893 RVA: 0x003AC094 File Offset: 0x003AA294
		[CallerCount(26)]
		[CachedScanResults(RefRangeStart = 268552, RefRangeEnd = 268578, XrefRangeStart = 268547, XrefRangeEnd = 268552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndexTable<TAssetType>(Il2CppStringArray refIdIndexTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(refIdIndexTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.MethodInfoStoreGeneric_SetIndexTable_Public_Void_Il2CppStringArray_0<TAssetType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE3E RID: 56894 RVA: 0x003AC0D8 File Offset: 0x003AA2D8
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 268583, RefRangeEnd = 268596, XrefRangeStart = 268578, XrefRangeEnd = 268583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetIndexTable<TAssetType>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.MethodInfoStoreGeneric_GetIndexTable_Public_Il2CppStringArray_0<TAssetType>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x0600DE3F RID: 56895 RVA: 0x003AC118 File Offset: 0x003AA318
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 268607, RefRangeEnd = 268610, XrefRangeStart = 268596, XrefRangeEnd = 268607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetIndexTable(Type type, Il2CppStringArray refIdIndexTable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(refIdIndexTable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.NativeMethodInfoPtr_SetIndexTable_Public_Void_Type_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE40 RID: 56896 RVA: 0x003AC16C File Offset: 0x003AA36C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 268613, RefRangeEnd = 268614, XrefRangeStart = 268610, XrefRangeEnd = 268613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetIndexTable(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.NativeMethodInfoPtr_GetIndexTable_Public_Il2CppStringArray_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x0600DE41 RID: 56897 RVA: 0x003AC1BC File Offset: 0x003AA3BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268614, XrefRangeEnd = 268645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IndexTableLookupV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE42 RID: 56898 RVA: 0x003AC20C File Offset: 0x003AA40C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268645, XrefRangeEnd = 268678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IndexTableLookupV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE43 RID: 56899 RVA: 0x003AC25C File Offset: 0x003AA45C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268678, XrefRangeEnd = 268689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTypeNameWithoutPrefix(Type type, string prefix)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.NativeMethodInfoPtr_GetTypeNameWithoutPrefix_Private_Static_String_Type_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600DE44 RID: 56900 RVA: 0x003AC2AC File Offset: 0x003AA4AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 268703, RefRangeEnd = 268704, XrefRangeStart = 268689, XrefRangeEnd = 268703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetTypeNameByStringWithPrefix(string typeStr, string prefix)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(typeStr);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(prefix);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.NativeMethodInfoPtr_GetTypeNameByStringWithPrefix_Private_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600DE45 RID: 56901 RVA: 0x003AC2FC File Offset: 0x003AA4FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268704, XrefRangeEnd = 268744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(IndexTableLookupV01 a, IndexTableLookupV01 b)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_IndexTableLookupV01_IndexTableLookupV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE46 RID: 56902 RVA: 0x003AC344 File Offset: 0x003AA544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268744, XrefRangeEnd = 268772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexTableLookupV01 MakeSample(Type typeForNamespace, int perTypeCount, [Optional] Il2CppReferenceArray<Type> types)
		{
			if (types == null)
			{
				types = new Il2CppReferenceArray<Type>(0L);
			}
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeForNamespace);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref perTypeCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(types);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableLookupV01_Type_Int32_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexTableLookupV01>(intPtr3) : null;
		}

		// Token: 0x0600DE47 RID: 56903 RVA: 0x003AC3B8 File Offset: 0x003AA5B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268772, XrefRangeEnd = 268800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IndexTableLookupV01 MakeSample(string inNamespace, int perTypeCount, [Optional] Il2CppReferenceArray<Type> types)
		{
			if (types == null)
			{
				types = new Il2CppReferenceArray<Type>(0L);
			}
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(inNamespace);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref perTypeCount;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(types);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableLookupV01_String_Int32_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IndexTableLookupV01>(intPtr3) : null;
		}

		// Token: 0x0600DE48 RID: 56904 RVA: 0x00077103 File Offset: 0x00075303
		public static IndexTableLookupV01 MakeSample(Type typeForNamespace, int perTypeCount, params Type[] types)
		{
			return IndexTableLookupV01.MakeSample(typeForNamespace, perTypeCount, new Il2CppReferenceArray<Type>(types));
		}

		// Token: 0x0600DE49 RID: 56905 RVA: 0x00077112 File Offset: 0x00075312
		public static IndexTableLookupV01 MakeSample(string inNamespace, int perTypeCount, params Type[] types)
		{
			return IndexTableLookupV01.MakeSample(inNamespace, perTypeCount, new Il2CppReferenceArray<Type>(types));
		}

		// Token: 0x0600DE4A RID: 56906 RVA: 0x00077121 File Offset: 0x00075321
		public IndexTableLookupV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046BB RID: 18107
		// (get) Token: 0x0600DE4B RID: 56907 RVA: 0x003AC42C File Offset: 0x003AA62C
		// (set) Token: 0x0600DE4C RID: 56908 RVA: 0x0007712A File Offset: 0x0007532A
		public unsafe string _typeNamespacePrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexTableLookupV01.NativeFieldInfoPtr__typeNamespacePrefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexTableLookupV01.NativeFieldInfoPtr__typeNamespacePrefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170046BC RID: 18108
		// (get) Token: 0x0600DE4D RID: 56909 RVA: 0x003AC454 File Offset: 0x003AA654
		// (set) Token: 0x0600DE4E RID: 56910 RVA: 0x00077149 File Offset: 0x00075349
		public unsafe Dictionary<Type, IndexTableV01> _indexTables
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexTableLookupV01.NativeFieldInfoPtr__indexTables);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, IndexTableV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexTableLookupV01.NativeFieldInfoPtr__indexTables), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040090A6 RID: 37030
		private static readonly IntPtr NativeFieldInfoPtr__typeNamespacePrefix;

		// Token: 0x040090A7 RID: 37031
		private static readonly IntPtr NativeFieldInfoPtr__indexTables;

		// Token: 0x040090A8 RID: 37032
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040090A9 RID: 37033
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040090AA RID: 37034
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

		// Token: 0x040090AB RID: 37035
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x040090AC RID: 37036
		private static readonly IntPtr NativeMethodInfoPtr_SetIndexTable_Public_Void_Il2CppStringArray_0;

		// Token: 0x040090AD RID: 37037
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexTable_Public_Il2CppStringArray_0;

		// Token: 0x040090AE RID: 37038
		private static readonly IntPtr NativeMethodInfoPtr_SetIndexTable_Public_Void_Type_Il2CppStringArray_0;

		// Token: 0x040090AF RID: 37039
		private static readonly IntPtr NativeMethodInfoPtr_GetIndexTable_Public_Il2CppStringArray_Type_0;

		// Token: 0x040090B0 RID: 37040
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040090B1 RID: 37041
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040090B2 RID: 37042
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeNameWithoutPrefix_Private_Static_String_Type_String_0;

		// Token: 0x040090B3 RID: 37043
		private static readonly IntPtr NativeMethodInfoPtr_GetTypeNameByStringWithPrefix_Private_Static_String_String_String_0;

		// Token: 0x040090B4 RID: 37044
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_IndexTableLookupV01_IndexTableLookupV01_0;

		// Token: 0x040090B5 RID: 37045
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableLookupV01_Type_Int32_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040090B6 RID: 37046
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_IndexTableLookupV01_String_Int32_Il2CppReferenceArray_1_Type_0;

		// Token: 0x0200169B RID: 5787
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.IndexTableLookupV01+<>c__DisplayClass18_0")]
		public sealed class __c__DisplayClass18_0 : Object
		{
			// Token: 0x06017FBE RID: 98238 RVA: 0x005A5610 File Offset: 0x005A3810
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass18_0()
			{
				Il2CppClassPointerStore<IndexTableLookupV01.__c__DisplayClass18_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr, "<>c__DisplayClass18_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IndexTableLookupV01.__c__DisplayClass18_0>.NativeClassPtr);
				IndexTableLookupV01.__c__DisplayClass18_0.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IndexTableLookupV01.__c__DisplayClass18_0>.NativeClassPtr, "type");
				IndexTableLookupV01.__c__DisplayClass18_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01.__c__DisplayClass18_0>.NativeClassPtr, 100689883);
				IndexTableLookupV01.__c__DisplayClass18_0.NativeMethodInfoPtr__MakeSample_b__0_Internal_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IndexTableLookupV01.__c__DisplayClass18_0>.NativeClassPtr, 100689884);
			}

			// Token: 0x06017FBF RID: 98239 RVA: 0x005A5678 File Offset: 0x005A3878
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass18_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IndexTableLookupV01.__c__DisplayClass18_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.__c__DisplayClass18_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FC0 RID: 98240 RVA: 0x005A56B4 File Offset: 0x005A38B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268519, XrefRangeEnd = 268524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _MakeSample_b__0(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IndexTableLookupV01.__c__DisplayClass18_0.NativeMethodInfoPtr__MakeSample_b__0_Internal_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06017FC1 RID: 98241 RVA: 0x000CAE1F File Offset: 0x000C901F
			public __c__DisplayClass18_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AFC RID: 31484
			// (get) Token: 0x06017FC2 RID: 98242 RVA: 0x005A56F8 File Offset: 0x005A38F8
			// (set) Token: 0x06017FC3 RID: 98243 RVA: 0x000CAE28 File Offset: 0x000C9028
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexTableLookupV01.__c__DisplayClass18_0.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IndexTableLookupV01.__c__DisplayClass18_0.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F84F RID: 63567
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x0400F850 RID: 63568
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F851 RID: 63569
			private static readonly IntPtr NativeMethodInfoPtr__MakeSample_b__0_Internal_String_Int32_0;
		}

		// Token: 0x0200169C RID: 5788
		private sealed class MethodInfoStoreGeneric_SetIndexTable_Public_Void_Il2CppStringArray_0<TAssetType>
		{
			// Token: 0x0400F852 RID: 63570
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IndexTableLookupV01.NativeMethodInfoPtr_SetIndexTable_Public_Void_Il2CppStringArray_0, Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAssetType>.NativeClassPtr))
			}))));
		}

		// Token: 0x0200169D RID: 5789
		private sealed class MethodInfoStoreGeneric_GetIndexTable_Public_Il2CppStringArray_0<TAssetType>
		{
			// Token: 0x0400F853 RID: 63571
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(IndexTableLookupV01.NativeMethodInfoPtr_GetIndexTable_Public_Il2CppStringArray_0, Il2CppClassPointerStore<IndexTableLookupV01>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TAssetType>.NativeClassPtr))
			}))));
		}
	}
}
