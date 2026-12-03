using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AAF RID: 2735
	public class PersistenceIdReverseLookupTable<T> : Object
	{
		// Token: 0x0600DF68 RID: 57192 RVA: 0x003B0ACC File Offset: 0x003AECCC
		// Note: this type is marked as 'beforefieldinit'.
		static PersistenceIdReverseLookupTable()
		{
			Il2CppClassPointerStore<PersistenceIdReverseLookupTable<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PersistenceIdReverseLookupTable`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistenceIdReverseLookupTable<T>>.NativeClassPtr);
			PersistenceIdReverseLookupTable<T>.NativeFieldInfoPtr__indexTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistenceIdReverseLookupTable<T>>.NativeClassPtr, "_indexTable");
			PersistenceIdReverseLookupTable<T>.NativeFieldInfoPtr__referenceIdProviderLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistenceIdReverseLookupTable<T>>.NativeClassPtr, "_referenceIdProviderLookup");
			PersistenceIdReverseLookupTable<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_IReadOnlyDictionary_2_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceIdReverseLookupTable<T>>.NativeClassPtr, 100690112);
			PersistenceIdReverseLookupTable<T>.NativeMethodInfoPtr_GetPersistenceId_Public_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceIdReverseLookupTable<T>>.NativeClassPtr, 100690113);
			PersistenceIdReverseLookupTable<T>.NativeMethodInfoPtr_GetReferenceId_Public_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceIdReverseLookupTable<T>>.NativeClassPtr, 100690114);
			PersistenceIdReverseLookupTable<T>.NativeMethodInfoPtr_Get_Public_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceIdReverseLookupTable<T>>.NativeClassPtr, 100690115);
		}

		// Token: 0x0600DF69 RID: 57193 RVA: 0x003B0BB0 File Offset: 0x003AEDB0
		[CallerCount(121)]
		[CachedScanResults(RefRangeStart = 83, RefRangeEnd = 204, XrefRangeStart = 83, XrefRangeEnd = 204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistenceIdReverseLookupTable(Il2CppStringArray sourceTable, IReadOnlyDictionary<string, T> referenceIdProviderLookup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistenceIdReverseLookupTable<T>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceTable);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(referenceIdProviderLookup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceIdReverseLookupTable<T>.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_IReadOnlyDictionary_2_String_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF6A RID: 57194 RVA: 0x003B0C10 File Offset: 0x003AEE10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 271731, RefRangeEnd = 271732, XrefRangeStart = 271717, XrefRangeEnd = 271731, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPersistenceId(T value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				if (!(t is string))
				{
					ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
				}
			}
			else
			{
				ptr4 = ref value;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceIdReverseLookupTable<T>.NativeMethodInfoPtr_GetPersistenceId_Public_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600DF6B RID: 57195 RVA: 0x003B0CA8 File Offset: 0x003AEEA8
		[CallerCount(122)]
		[CachedScanResults(RefRangeStart = 128881, RefRangeEnd = 129003, XrefRangeStart = 128881, XrefRangeEnd = 129003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetReferenceId(int persistenceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref persistenceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceIdReverseLookupTable<T>.NativeMethodInfoPtr_GetReferenceId_Public_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600DF6C RID: 57196 RVA: 0x003B0CEC File Offset: 0x003AEEEC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 271732, RefRangeEnd = 271745, XrefRangeStart = 271732, XrefRangeEnd = 271732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T Get(int persistenceId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref persistenceId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceIdReverseLookupTable<T>.NativeMethodInfoPtr_Get_Public_T_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600DF6D RID: 57197 RVA: 0x00077783 File Offset: 0x00075983
		public PersistenceIdReverseLookupTable(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700470B RID: 18187
		// (get) Token: 0x0600DF6E RID: 57198 RVA: 0x003B0D34 File Offset: 0x003AEF34
		// (set) Token: 0x0600DF6F RID: 57199 RVA: 0x0007778C File Offset: 0x0007598C
		public unsafe Il2CppStringArray _indexTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistenceIdReverseLookupTable<T>.NativeFieldInfoPtr__indexTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistenceIdReverseLookupTable<T>.NativeFieldInfoPtr__indexTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700470C RID: 18188
		// (get) Token: 0x0600DF70 RID: 57200 RVA: 0x003B0D64 File Offset: 0x003AEF64
		// (set) Token: 0x0600DF71 RID: 57201 RVA: 0x000777AB File Offset: 0x000759AB
		public unsafe IReadOnlyDictionary<string, T> _referenceIdProviderLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistenceIdReverseLookupTable<T>.NativeFieldInfoPtr__referenceIdProviderLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyDictionary<string, T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistenceIdReverseLookupTable<T>.NativeFieldInfoPtr__referenceIdProviderLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400917A RID: 37242
		private static readonly IntPtr NativeFieldInfoPtr__indexTable;

		// Token: 0x0400917B RID: 37243
		private static readonly IntPtr NativeFieldInfoPtr__referenceIdProviderLookup;

		// Token: 0x0400917C RID: 37244
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStringArray_IReadOnlyDictionary_2_String_T_0;

		// Token: 0x0400917D RID: 37245
		private static readonly IntPtr NativeMethodInfoPtr_GetPersistenceId_Public_Int32_T_0;

		// Token: 0x0400917E RID: 37246
		private static readonly IntPtr NativeMethodInfoPtr_GetReferenceId_Public_String_Int32_0;

		// Token: 0x0400917F RID: 37247
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_T_Int32_0;
	}
}
