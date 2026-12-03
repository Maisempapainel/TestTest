using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ADF RID: 2783
	public class SanctuaryThemeInventoryV01 : PersistedDataSet
	{
		// Token: 0x0600E541 RID: 58689 RVA: 0x003C1CC4 File Offset: 0x003BFEC4
		// Note: this type is marked as 'beforefieldinit'.
		static SanctuaryThemeInventoryV01()
		{
			Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "SanctuaryThemeInventoryV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr);
			SanctuaryThemeInventoryV01.NativeFieldInfoPtr_OwnedThemePersistIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr, "OwnedThemePersistIds");
			SanctuaryThemeInventoryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr, 100690832);
			SanctuaryThemeInventoryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr, 100690833);
			SanctuaryThemeInventoryV01.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr, 100690834);
			SanctuaryThemeInventoryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr, 100690835);
			SanctuaryThemeInventoryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr, 100690836);
			SanctuaryThemeInventoryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SanctuaryThemeInventoryV01_SanctuaryThemeInventoryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr, 100690837);
			SanctuaryThemeInventoryV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr, 100690838);
		}

		// Token: 0x17004961 RID: 18785
		// (get) Token: 0x0600E542 RID: 58690 RVA: 0x003C1D94 File Offset: 0x003BFF94
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287220, XrefRangeEnd = 287222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryThemeInventoryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004962 RID: 18786
		// (get) Token: 0x0600E543 RID: 58691 RVA: 0x003C1DD8 File Offset: 0x003BFFD8
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryThemeInventoryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E544 RID: 58692 RVA: 0x003C1E20 File Offset: 0x003C0020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287222, XrefRangeEnd = 287223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryThemeInventoryV01.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E545 RID: 58693 RVA: 0x003C1E54 File Offset: 0x003C0054
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287223, XrefRangeEnd = 287231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryThemeInventoryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E546 RID: 58694 RVA: 0x003C1EA4 File Offset: 0x003C00A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287231, XrefRangeEnd = 287236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SanctuaryThemeInventoryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E547 RID: 58695 RVA: 0x003C1EF4 File Offset: 0x003C00F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 287252, RefRangeEnd = 287255, XrefRangeStart = 287236, XrefRangeEnd = 287252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(SanctuaryThemeInventoryV01 expected, SanctuaryThemeInventoryV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryThemeInventoryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SanctuaryThemeInventoryV01_SanctuaryThemeInventoryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E548 RID: 58696 RVA: 0x003C1F3C File Offset: 0x003C013C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 287263, RefRangeEnd = 287269, XrefRangeStart = 287255, XrefRangeEnd = 287263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SanctuaryThemeInventoryV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SanctuaryThemeInventoryV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryThemeInventoryV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E549 RID: 58697 RVA: 0x0007B54A File Offset: 0x0007974A
		public SanctuaryThemeInventoryV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004960 RID: 18784
		// (get) Token: 0x0600E54A RID: 58698 RVA: 0x003C1F78 File Offset: 0x003C0178
		// (set) Token: 0x0600E54B RID: 58699 RVA: 0x0007B553 File Offset: 0x00079753
		public unsafe List<int> OwnedThemePersistIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryThemeInventoryV01.NativeFieldInfoPtr_OwnedThemePersistIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryThemeInventoryV01.NativeFieldInfoPtr_OwnedThemePersistIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040094F2 RID: 38130
		private static readonly IntPtr NativeFieldInfoPtr_OwnedThemePersistIds;

		// Token: 0x040094F3 RID: 38131
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040094F4 RID: 38132
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040094F5 RID: 38133
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x040094F6 RID: 38134
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040094F7 RID: 38135
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040094F8 RID: 38136
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SanctuaryThemeInventoryV01_SanctuaryThemeInventoryV01_0;

		// Token: 0x040094F9 RID: 38137
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
