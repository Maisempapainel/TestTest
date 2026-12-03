using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AF2 RID: 2802
	public class UpgradeComponentsV01 : PersistedDataSet
	{
		// Token: 0x0600E65E RID: 58974 RVA: 0x003C5E54 File Offset: 0x003C4054
		// Note: this type is marked as 'beforefieldinit'.
		static UpgradeComponentsV01()
		{
			Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "UpgradeComponentsV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr);
			UpgradeComponentsV01.NativeFieldInfoPtr_Components = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr, "Components");
			UpgradeComponentsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr, 100690998);
			UpgradeComponentsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr, 100690999);
			UpgradeComponentsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr, 100691000);
			UpgradeComponentsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr, 100691001);
			UpgradeComponentsV01.NativeMethodInfoPtr_Load_Public_Static_UpgradeComponentsV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr, 100691002);
			UpgradeComponentsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_UpgradeComponentsV01_UpgradeComponentsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr, 100691003);
			UpgradeComponentsV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr, 100691004);
		}

		// Token: 0x170049C0 RID: 18880
		// (get) Token: 0x0600E65F RID: 58975 RVA: 0x003C5F24 File Offset: 0x003C4124
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288508, XrefRangeEnd = 288510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049C1 RID: 18881
		// (get) Token: 0x0600E660 RID: 58976 RVA: 0x003C5F68 File Offset: 0x003C4168
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E661 RID: 58977 RVA: 0x003C5FB0 File Offset: 0x003C41B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288510, XrefRangeEnd = 288530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E662 RID: 58978 RVA: 0x003C6000 File Offset: 0x003C4200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288530, XrefRangeEnd = 288548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E663 RID: 58979 RVA: 0x003C6050 File Offset: 0x003C4250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288548, XrefRangeEnd = 288560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UpgradeComponentsV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV01.NativeMethodInfoPtr_Load_Public_Static_UpgradeComponentsV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV01>(intPtr3) : null;
		}

		// Token: 0x0600E664 RID: 58980 RVA: 0x003C6094 File Offset: 0x003C4294
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288560, XrefRangeEnd = 288566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(UpgradeComponentsV01 expected, UpgradeComponentsV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_UpgradeComponentsV01_UpgradeComponentsV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E665 RID: 58981 RVA: 0x003C60DC File Offset: 0x003C42DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288566, XrefRangeEnd = 288574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UpgradeComponentsV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E666 RID: 58982 RVA: 0x0007BC72 File Offset: 0x00079E72
		public UpgradeComponentsV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049BF RID: 18879
		// (get) Token: 0x0600E667 RID: 58983 RVA: 0x003C6118 File Offset: 0x003C4318
		// (set) Token: 0x0600E668 RID: 58984 RVA: 0x0007BC7B File Offset: 0x00079E7B
		public unsafe List<int> Components
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV01.NativeFieldInfoPtr_Components);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentsV01.NativeFieldInfoPtr_Components), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040095B0 RID: 38320
		private static readonly IntPtr NativeFieldInfoPtr_Components;

		// Token: 0x040095B1 RID: 38321
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040095B2 RID: 38322
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040095B3 RID: 38323
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040095B4 RID: 38324
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040095B5 RID: 38325
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_UpgradeComponentsV01_BinaryReader_0;

		// Token: 0x040095B6 RID: 38326
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_UpgradeComponentsV01_UpgradeComponentsV01_0;

		// Token: 0x040095B7 RID: 38327
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016FF RID: 5887
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.UpgradeComponentsV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601852C RID: 99628 RVA: 0x005B6C18 File Offset: 0x005B4E18
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<UpgradeComponentsV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UpgradeComponentsV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpgradeComponentsV01.__c>.NativeClassPtr);
				UpgradeComponentsV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV01.__c>.NativeClassPtr, "<>9");
				UpgradeComponentsV01.__c.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV01.__c>.NativeClassPtr, "<>9__5_0");
				UpgradeComponentsV01.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentsV01.__c>.NativeClassPtr, "<>9__6_0");
				UpgradeComponentsV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV01.__c>.NativeClassPtr, 100691006);
				UpgradeComponentsV01.__c.NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV01.__c>.NativeClassPtr, 100691007);
				UpgradeComponentsV01.__c.NativeMethodInfoPtr__WriteData_b__6_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentsV01.__c>.NativeClassPtr, 100691008);
			}

			// Token: 0x0601852D RID: 99629 RVA: 0x005B6CBC File Offset: 0x005B4EBC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradeComponentsV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601852E RID: 99630 RVA: 0x005B6CF8 File Offset: 0x005B4EF8
			[CallerCount(0)]
			public unsafe int _LoadData_b__5_0(int id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV01.__c.NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601852F RID: 99631 RVA: 0x005B6D44 File Offset: 0x005B4F44
			[CallerCount(0)]
			public unsafe int _WriteData_b__6_0(int id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentsV01.__c.NativeMethodInfoPtr__WriteData_b__6_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018530 RID: 99632 RVA: 0x000CCEBF File Offset: 0x000CB0BF
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C8A RID: 31882
			// (get) Token: 0x06018531 RID: 99633 RVA: 0x005B6D90 File Offset: 0x005B4F90
			// (set) Token: 0x06018532 RID: 99634 RVA: 0x000CCEC8 File Offset: 0x000CB0C8
			public unsafe static UpgradeComponentsV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponentsV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C8B RID: 31883
			// (get) Token: 0x06018533 RID: 99635 RVA: 0x005B6DB8 File Offset: 0x005B4FB8
			// (set) Token: 0x06018534 RID: 99636 RVA: 0x000CCEDA File Offset: 0x000CB0DA
			public unsafe static Func<int, int> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV01.__c.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV01.__c.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C8C RID: 31884
			// (get) Token: 0x06018535 RID: 99637 RVA: 0x005B6DE0 File Offset: 0x005B4FE0
			// (set) Token: 0x06018536 RID: 99638 RVA: 0x000CCEEC File Offset: 0x000CB0EC
			public unsafe static Func<int, int> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UpgradeComponentsV01.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UpgradeComponentsV01.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FBA1 RID: 64417
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FBA2 RID: 64418
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x0400FBA3 RID: 64419
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x0400FBA4 RID: 64420
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FBA5 RID: 64421
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__5_0_Internal_Int32_Int32_0;

			// Token: 0x0400FBA6 RID: 64422
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__6_0_Internal_Int32_Int32_0;
		}
	}
}
