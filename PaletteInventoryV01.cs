using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AA7 RID: 2727
	public class PaletteInventoryV01 : PersistedDataSet
	{
		// Token: 0x0600DEF1 RID: 57073 RVA: 0x003AE71C File Offset: 0x003AC91C
		// Note: this type is marked as 'beforefieldinit'.
		static PaletteInventoryV01()
		{
			Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PaletteInventoryV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr);
			PaletteInventoryV01.NativeFieldInfoPtr__ownedPalettePersistentIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr, "_ownedPalettePersistentIds");
			PaletteInventoryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr, 100689983);
			PaletteInventoryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr, 100689984);
			PaletteInventoryV01.NativeMethodInfoPtr_get_OwnedPalettesPersistentIds_Public_get_IReadOnlyList_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr, 100689985);
			PaletteInventoryV01.NativeMethodInfoPtr_SetOwnedPaletteIds_Public_Void_IEnumerable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr, 100689986);
			PaletteInventoryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr, 100689987);
			PaletteInventoryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr, 100689988);
			PaletteInventoryV01.NativeMethodInfoPtr_MakeSample_Public_Static_PaletteInventoryV01_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr, 100689989);
			PaletteInventoryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PaletteInventoryV01_PaletteInventoryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr, 100689990);
			PaletteInventoryV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr, 100689991);
		}

		// Token: 0x170046F8 RID: 18168
		// (get) Token: 0x0600DEF2 RID: 57074 RVA: 0x003AE814 File Offset: 0x003ACA14
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269668, XrefRangeEnd = 269670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PaletteInventoryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170046F9 RID: 18169
		// (get) Token: 0x0600DEF3 RID: 57075 RVA: 0x003AE858 File Offset: 0x003ACA58
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PaletteInventoryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170046FA RID: 18170
		// (get) Token: 0x0600DEF4 RID: 57076 RVA: 0x003AE8A0 File Offset: 0x003ACAA0
		public unsafe IReadOnlyList<int> OwnedPalettesPersistentIds
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryV01.NativeMethodInfoPtr_get_OwnedPalettesPersistentIds_Public_get_IReadOnlyList_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<int>>(intPtr3) : null;
			}
		}

		// Token: 0x0600DEF5 RID: 57077 RVA: 0x003AE8E0 File Offset: 0x003ACAE0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 269675, RefRangeEnd = 269677, XrefRangeStart = 269670, XrefRangeEnd = 269675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOwnedPaletteIds(IEnumerable<int> persistIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistIds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryV01.NativeMethodInfoPtr_SetOwnedPaletteIds_Public_Void_IEnumerable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEF6 RID: 57078 RVA: 0x003AE924 File Offset: 0x003ACB24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269677, XrefRangeEnd = 269682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PaletteInventoryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEF7 RID: 57079 RVA: 0x003AE974 File Offset: 0x003ACB74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269682, XrefRangeEnd = 269697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PaletteInventoryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEF8 RID: 57080 RVA: 0x003AE9C4 File Offset: 0x003ACBC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269697, XrefRangeEnd = 269711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PaletteInventoryV01 MakeSample([Optional] Il2CppStructArray<int> persistIds)
		{
			if (persistIds == null)
			{
				persistIds = new Il2CppStructArray<int>(0L);
			}
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistIds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryV01.NativeMethodInfoPtr_MakeSample_Public_Static_PaletteInventoryV01_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PaletteInventoryV01>(intPtr3) : null;
		}

		// Token: 0x0600DEF9 RID: 57081 RVA: 0x003AEA18 File Offset: 0x003ACC18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 269728, RefRangeEnd = 269729, XrefRangeStart = 269711, XrefRangeEnd = 269728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PaletteInventoryV01 a, PaletteInventoryV01 b)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PaletteInventoryV01_PaletteInventoryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEFA RID: 57082 RVA: 0x003AEA60 File Offset: 0x003ACC60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 269737, RefRangeEnd = 269740, XrefRangeStart = 269729, XrefRangeEnd = 269737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PaletteInventoryV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaletteInventoryV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteInventoryV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEFB RID: 57083 RVA: 0x00077611 File Offset: 0x00075811
		public static PaletteInventoryV01 MakeSample(params int[] persistIds)
		{
			return PaletteInventoryV01.MakeSample(new Il2CppStructArray<int>(persistIds));
		}

		// Token: 0x0600DEFC RID: 57084 RVA: 0x0007761E File Offset: 0x0007581E
		public PaletteInventoryV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046F7 RID: 18167
		// (get) Token: 0x0600DEFD RID: 57085 RVA: 0x003AEA9C File Offset: 0x003ACC9C
		// (set) Token: 0x0600DEFE RID: 57086 RVA: 0x00077627 File Offset: 0x00075827
		public unsafe List<int> _ownedPalettePersistentIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteInventoryV01.NativeFieldInfoPtr__ownedPalettePersistentIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PaletteInventoryV01.NativeFieldInfoPtr__ownedPalettePersistentIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400911E RID: 37150
		private static readonly IntPtr NativeFieldInfoPtr__ownedPalettePersistentIds;

		// Token: 0x0400911F RID: 37151
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009120 RID: 37152
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009121 RID: 37153
		private static readonly IntPtr NativeMethodInfoPtr_get_OwnedPalettesPersistentIds_Public_get_IReadOnlyList_1_Int32_0;

		// Token: 0x04009122 RID: 37154
		private static readonly IntPtr NativeMethodInfoPtr_SetOwnedPaletteIds_Public_Void_IEnumerable_1_Int32_0;

		// Token: 0x04009123 RID: 37155
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009124 RID: 37156
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009125 RID: 37157
		private static readonly IntPtr NativeMethodInfoPtr_MakeSample_Public_Static_PaletteInventoryV01_Il2CppStructArray_1_Int32_0;

		// Token: 0x04009126 RID: 37158
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PaletteInventoryV01_PaletteInventoryV01_0;

		// Token: 0x04009127 RID: 37159
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
