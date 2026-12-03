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
	// Token: 0x02000AAE RID: 2734
	public class PersistenceIdLookupTable<T> : Object
	{
		// Token: 0x0600DF5F RID: 57183 RVA: 0x003B0878 File Offset: 0x003AEA78
		// Note: this type is marked as 'beforefieldinit'.
		static PersistenceIdLookupTable()
		{
			Il2CppClassPointerStore<PersistenceIdLookupTable<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PersistenceIdLookupTable`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistenceIdLookupTable<T>>.NativeClassPtr);
			PersistenceIdLookupTable<T>.NativeFieldInfoPtr__primaryIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistenceIdLookupTable<T>>.NativeClassPtr, "_primaryIndex");
			PersistenceIdLookupTable<T>.NativeFieldInfoPtr__reverseIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistenceIdLookupTable<T>>.NativeClassPtr, "_reverseIndex");
			PersistenceIdLookupTable<T>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceIdLookupTable<T>>.NativeClassPtr, 100690106);
			PersistenceIdLookupTable<T>.NativeMethodInfoPtr_GetPersistenceId_Public_Int32_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceIdLookupTable<T>>.NativeClassPtr, 100690107);
			PersistenceIdLookupTable<T>.NativeMethodInfoPtr_GetTable_Public_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceIdLookupTable<T>>.NativeClassPtr, 100690108);
		}

		// Token: 0x0600DF60 RID: 57184 RVA: 0x003B0948 File Offset: 0x003AEB48
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 271695, RefRangeEnd = 271697, XrefRangeStart = 271653, XrefRangeEnd = 271695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistenceIdLookupTable(IEnumerable<T> referenceIdProviders) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistenceIdLookupTable<T>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(referenceIdProviders);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceIdLookupTable<T>.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF61 RID: 57185 RVA: 0x003B0994 File Offset: 0x003AEB94
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 271704, RefRangeEnd = 271717, XrefRangeStart = 271697, XrefRangeEnd = 271704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetPersistenceId(T referenceIdProvider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = referenceIdProvider;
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
				ptr4 = ref referenceIdProvider;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceIdLookupTable<T>.NativeMethodInfoPtr_GetPersistenceId_Public_Int32_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600DF62 RID: 57186 RVA: 0x003B0A2C File Offset: 0x003AEC2C
		[CallerCount(60)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStringArray GetTable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceIdLookupTable<T>.NativeMethodInfoPtr_GetTable_Public_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
		}

		// Token: 0x0600DF63 RID: 57187 RVA: 0x0007773C File Offset: 0x0007593C
		public PersistenceIdLookupTable(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004709 RID: 18185
		// (get) Token: 0x0600DF64 RID: 57188 RVA: 0x003B0A6C File Offset: 0x003AEC6C
		// (set) Token: 0x0600DF65 RID: 57189 RVA: 0x00077745 File Offset: 0x00075945
		public unsafe Il2CppStringArray _primaryIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistenceIdLookupTable<T>.NativeFieldInfoPtr__primaryIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistenceIdLookupTable<T>.NativeFieldInfoPtr__primaryIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700470A RID: 18186
		// (get) Token: 0x0600DF66 RID: 57190 RVA: 0x003B0A9C File Offset: 0x003AEC9C
		// (set) Token: 0x0600DF67 RID: 57191 RVA: 0x00077764 File Offset: 0x00075964
		public unsafe Dictionary<string, int> _reverseIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistenceIdLookupTable<T>.NativeFieldInfoPtr__reverseIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PersistenceIdLookupTable<T>.NativeFieldInfoPtr__reverseIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009175 RID: 37237
		private static readonly IntPtr NativeFieldInfoPtr__primaryIndex;

		// Token: 0x04009176 RID: 37238
		private static readonly IntPtr NativeFieldInfoPtr__reverseIndex;

		// Token: 0x04009177 RID: 37239
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_T_0;

		// Token: 0x04009178 RID: 37240
		private static readonly IntPtr NativeMethodInfoPtr_GetPersistenceId_Public_Int32_T_0;

		// Token: 0x04009179 RID: 37241
		private static readonly IntPtr NativeMethodInfoPtr_GetTable_Public_Il2CppStringArray_0;

		// Token: 0x020016CA RID: 5834
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PersistenceIdLookupTable`1+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060180BE RID: 98494 RVA: 0x005A8E0C File Offset: 0x005A700C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PersistenceIdLookupTable<T>.__c>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PersistenceIdLookupTable<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistenceIdLookupTable<T>.__c>.NativeClassPtr);
				PersistenceIdLookupTable<T>.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistenceIdLookupTable<T>.__c>.NativeClassPtr, "<>9");
				PersistenceIdLookupTable<T>.__c.NativeFieldInfoPtr___9__2_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PersistenceIdLookupTable<T>.__c>.NativeClassPtr, "<>9__2_0");
				PersistenceIdLookupTable<T>.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceIdLookupTable<T>.__c>.NativeClassPtr, 100690110);
				PersistenceIdLookupTable<T>.__c.NativeMethodInfoPtr___ctor_b__2_0_Internal_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistenceIdLookupTable<T>.__c>.NativeClassPtr, 100690111);
			}

			// Token: 0x060180BF RID: 98495 RVA: 0x005A8EC4 File Offset: 0x005A70C4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistenceIdLookupTable<T>.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceIdLookupTable<T>.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060180C0 RID: 98496 RVA: 0x005A8F00 File Offset: 0x005A7100
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271646, XrefRangeEnd = 271653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __ctor_b__2_0(T referenceIdProvider)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = referenceIdProvider;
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
					ptr4 = ref referenceIdProvider;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistenceIdLookupTable<T>.__c.NativeMethodInfoPtr___ctor_b__2_0_Internal_String_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x060180C1 RID: 98497 RVA: 0x000CB43C File Offset: 0x000C963C
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B34 RID: 31540
			// (get) Token: 0x060180C2 RID: 98498 RVA: 0x005A8F94 File Offset: 0x005A7194
			// (set) Token: 0x060180C3 RID: 98499 RVA: 0x000CB445 File Offset: 0x000C9645
			public unsafe static PersistenceIdLookupTable<T>.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PersistenceIdLookupTable<T>.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PersistenceIdLookupTable<T>.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PersistenceIdLookupTable<T>.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B35 RID: 31541
			// (get) Token: 0x060180C4 RID: 98500 RVA: 0x005A8FBC File Offset: 0x005A71BC
			// (set) Token: 0x060180C5 RID: 98501 RVA: 0x000CB457 File Offset: 0x000C9657
			public unsafe static Func<T, string> __9__2_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PersistenceIdLookupTable<T>.__c.NativeFieldInfoPtr___9__2_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<T, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PersistenceIdLookupTable<T>.__c.NativeFieldInfoPtr___9__2_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8E6 RID: 63718
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F8E7 RID: 63719
			private static readonly IntPtr NativeFieldInfoPtr___9__2_0;

			// Token: 0x0400F8E8 RID: 63720
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8E9 RID: 63721
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__2_0_Internal_String_T_0;
		}
	}
}
