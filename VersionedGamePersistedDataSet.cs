using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AF7 RID: 2807
	public class VersionedGamePersistedDataSet<T> : VersionedPersistedDataSet<T> where T : new()
	{
		// Token: 0x0600E695 RID: 59029 RVA: 0x003C6D28 File Offset: 0x003C4F28
		// Note: this type is marked as 'beforefieldinit'.
		static VersionedGamePersistedDataSet()
		{
			Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "VersionedGamePersistedDataSet`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr);
			VersionedGamePersistedDataSet<T>.NativeFieldInfoPtr__isLoadSummary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, "_isLoadSummary");
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_LoadSummary_Public_Virtual_Final_New_Void_Stream_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691052);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_LoadData_Protected_Virtual_Final_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691053);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_WriteData_Protected_Virtual_Final_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691054);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_LoadLegacy_Protected_Virtual_T_T_Stream_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691055);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_LoadSummaryData_Protected_Abstract_Virtual_New_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691056);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_LoadGameData_Protected_Abstract_Virtual_New_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691057);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_WriteSummaryData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691058);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_WriteGameData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691059);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Abstract_Virtual_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691060);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Abstract_Virtual_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691061);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691062);
			VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr, 100691063);
		}

		// Token: 0x0600E696 RID: 59030 RVA: 0x003C6E98 File Offset: 0x003C5098
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 263565, RefRangeEnd = 263566, XrefRangeStart = 263565, XrefRangeEnd = 263566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void LoadSummary(Stream stream)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(stream);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_LoadSummary_Public_Virtual_Final_New_Void_Stream_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E697 RID: 59031 RVA: 0x003C6EDC File Offset: 0x003C50DC
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_LoadData_Protected_Virtual_Final_Void_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E698 RID: 59032 RVA: 0x003C6F20 File Offset: 0x003C5120
		[CallerCount(0)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_WriteData_Protected_Virtual_Final_Void_BinaryWriter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E699 RID: 59033 RVA: 0x003C6F64 File Offset: 0x003C5164
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289134, XrefRangeEnd = 289147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override T LoadLegacy(T instance, Stream stream, bool skipPayloadEnd)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = instance;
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
				ptr4 = ref instance;
			}
			*ptr2 = ref ptr4;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stream);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipPayloadEnd;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_LoadLegacy_Protected_Virtual_T_T_Stream_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600E69A RID: 59034 RVA: 0x003C7024 File Offset: 0x003C5224
		[CallerCount(0)]
		public unsafe virtual void LoadSummaryData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_LoadSummaryData_Protected_Abstract_Virtual_New_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E69B RID: 59035 RVA: 0x003C7074 File Offset: 0x003C5274
		[CallerCount(0)]
		public unsafe virtual void LoadGameData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_LoadGameData_Protected_Abstract_Virtual_New_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E69C RID: 59036 RVA: 0x003C70C4 File Offset: 0x003C52C4
		[CallerCount(0)]
		public unsafe virtual void WriteSummaryData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_WriteSummaryData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E69D RID: 59037 RVA: 0x003C7114 File Offset: 0x003C5314
		[CallerCount(0)]
		public unsafe virtual void WriteGameData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_WriteGameData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E69E RID: 59038 RVA: 0x003C7164 File Offset: 0x003C5364
		[CallerCount(0)]
		public unsafe virtual void UpgradeSummaryFrom(T legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = legacyData;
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
				ptr4 = ref legacyData;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Abstract_Virtual_New_Void_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E69F RID: 59039 RVA: 0x003C71FC File Offset: 0x003C53FC
		[CallerCount(0)]
		public unsafe virtual void UpgradeMainDataFrom(T legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = legacyData;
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
				ptr4 = ref legacyData;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Abstract_Virtual_New_Void_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6A0 RID: 59040 RVA: 0x003C7294 File Offset: 0x003C5494
		[CallerCount(0)]
		public unsafe override void UpgradeFrom(T legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			T ptr4;
			if (!typeof(T).IsValueType)
			{
				T t = legacyData;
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
				ptr4 = ref legacyData;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6A1 RID: 59041 RVA: 0x003C7324 File Offset: 0x003C5524
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VersionedGamePersistedDataSet() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VersionedGamePersistedDataSet<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VersionedGamePersistedDataSet<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6A2 RID: 59042 RVA: 0x0007BD54 File Offset: 0x00079F54
		public VersionedGamePersistedDataSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049CC RID: 18892
		// (get) Token: 0x0600E6A3 RID: 59043 RVA: 0x003C7360 File Offset: 0x003C5560
		// (set) Token: 0x0600E6A4 RID: 59044 RVA: 0x0007BD5D File Offset: 0x00079F5D
		public unsafe bool _isLoadSummary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VersionedGamePersistedDataSet<T>.NativeFieldInfoPtr__isLoadSummary);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VersionedGamePersistedDataSet<T>.NativeFieldInfoPtr__isLoadSummary)) = value;
			}
		}

		// Token: 0x040095D8 RID: 38360
		private static readonly IntPtr NativeFieldInfoPtr__isLoadSummary;

		// Token: 0x040095D9 RID: 38361
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummary_Public_Virtual_Final_New_Void_Stream_0;

		// Token: 0x040095DA RID: 38362
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Final_Void_BinaryReader_0;

		// Token: 0x040095DB RID: 38363
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Final_Void_BinaryWriter_0;

		// Token: 0x040095DC RID: 38364
		private static readonly IntPtr NativeMethodInfoPtr_LoadLegacy_Protected_Virtual_T_T_Stream_Boolean_0;

		// Token: 0x040095DD RID: 38365
		private static readonly IntPtr NativeMethodInfoPtr_LoadSummaryData_Protected_Abstract_Virtual_New_Void_BinaryReader_0;

		// Token: 0x040095DE RID: 38366
		private static readonly IntPtr NativeMethodInfoPtr_LoadGameData_Protected_Abstract_Virtual_New_Void_BinaryReader_0;

		// Token: 0x040095DF RID: 38367
		private static readonly IntPtr NativeMethodInfoPtr_WriteSummaryData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0;

		// Token: 0x040095E0 RID: 38368
		private static readonly IntPtr NativeMethodInfoPtr_WriteGameData_Protected_Abstract_Virtual_New_Void_BinaryWriter_0;

		// Token: 0x040095E1 RID: 38369
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeSummaryFrom_Protected_Abstract_Virtual_New_Void_T_0;

		// Token: 0x040095E2 RID: 38370
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeMainDataFrom_Protected_Abstract_Virtual_New_Void_T_0;

		// Token: 0x040095E3 RID: 38371
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Final_Void_T_0;

		// Token: 0x040095E4 RID: 38372
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
