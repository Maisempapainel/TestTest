using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D28 RID: 3368
	public class PersistedDataModel<T, TD> : BaseDataModel<T> where T : PersistedDataModel<T, TD> where TD : PersistedDataSet
	{
		// Token: 0x06011666 RID: 71270 RVA: 0x00465730 File Offset: 0x00463930
		// Note: this type is marked as 'beforefieldinit'.
		static PersistedDataModel()
		{
			Il2CppClassPointerStore<PersistedDataModel<T, TD>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "PersistedDataModel`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TD>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PersistedDataModel<T, TD>>.NativeClassPtr);
			PersistedDataModel<T, TD>.NativeMethodInfoPtr_Push_Public_Abstract_Virtual_New_Void_TD_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataModel<T, TD>>.NativeClassPtr, 100697514);
			PersistedDataModel<T, TD>.NativeMethodInfoPtr_Pull_Public_Abstract_Virtual_New_Void_TD_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataModel<T, TD>>.NativeClassPtr, 100697515);
			PersistedDataModel<T, TD>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PersistedDataModel<T, TD>>.NativeClassPtr, 100697516);
		}

		// Token: 0x06011667 RID: 71271 RVA: 0x004657EC File Offset: 0x004639EC
		[CallerCount(0)]
		public unsafe virtual void Push(TD persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TD ptr4;
			if (!typeof(TD).IsValueType)
			{
				TD td = persistence;
				if (!(td is string))
				{
					ref TD ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(td as Il2CppObjectBase);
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
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(td as string);
				}
			}
			else
			{
				ptr4 = ref persistence;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistedDataModel<T, TD>.NativeMethodInfoPtr_Push_Public_Abstract_Virtual_New_Void_TD_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011668 RID: 71272 RVA: 0x00465884 File Offset: 0x00463A84
		[CallerCount(0)]
		public unsafe virtual void Pull(TD persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TD ptr4;
			if (!typeof(TD).IsValueType)
			{
				TD td = persistence;
				if (!(td is string))
				{
					ref TD ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(td as Il2CppObjectBase);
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
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(td as string);
				}
			}
			else
			{
				ptr4 = ref persistence;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PersistedDataModel<T, TD>.NativeMethodInfoPtr_Pull_Public_Abstract_Virtual_New_Void_TD_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011669 RID: 71273 RVA: 0x0046591C File Offset: 0x00463B1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 348813, RefRangeEnd = 348817, XrefRangeStart = 348812, XrefRangeEnd = 348813, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PersistedDataModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PersistedDataModel<T, TD>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PersistedDataModel<T, TD>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601166A RID: 71274 RVA: 0x00095175 File Offset: 0x00093375
		public PersistedDataModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400B4D2 RID: 46290
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Abstract_Virtual_New_Void_TD_0;

		// Token: 0x0400B4D3 RID: 46291
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Abstract_Virtual_New_Void_TD_0;

		// Token: 0x0400B4D4 RID: 46292
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
