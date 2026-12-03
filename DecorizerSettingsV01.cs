using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A7A RID: 2682
	public class DecorizerSettingsV01 : PersistedDataSet
	{
		// Token: 0x0600DA3B RID: 55867 RVA: 0x0039F858 File Offset: 0x0039DA58
		// Note: this type is marked as 'beforefieldinit'.
		static DecorizerSettingsV01()
		{
			Il2CppClassPointerStore<DecorizerSettingsV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "DecorizerSettingsV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecorizerSettingsV01>.NativeClassPtr);
			DecorizerSettingsV01.NativeFieldInfoPtr_Selected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerSettingsV01>.NativeClassPtr, "Selected");
			DecorizerSettingsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerSettingsV01>.NativeClassPtr, 100689535);
			DecorizerSettingsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerSettingsV01>.NativeClassPtr, 100689536);
			DecorizerSettingsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerSettingsV01>.NativeClassPtr, 100689537);
			DecorizerSettingsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerSettingsV01>.NativeClassPtr, 100689538);
			DecorizerSettingsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DecorizerSettingsV01_DecorizerSettingsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerSettingsV01>.NativeClassPtr, 100689539);
			DecorizerSettingsV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerSettingsV01>.NativeClassPtr, 100689540);
		}

		// Token: 0x1700452A RID: 17706
		// (get) Token: 0x0600DA3C RID: 55868 RVA: 0x0039F914 File Offset: 0x0039DB14
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262601, XrefRangeEnd = 262603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerSettingsV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700452B RID: 17707
		// (get) Token: 0x0600DA3D RID: 55869 RVA: 0x0039F958 File Offset: 0x0039DB58
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerSettingsV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DA3E RID: 55870 RVA: 0x0039F9A0 File Offset: 0x0039DBA0
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerSettingsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA3F RID: 55871 RVA: 0x0039F9F0 File Offset: 0x0039DBF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerSettingsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA40 RID: 55872 RVA: 0x0039FA40 File Offset: 0x0039DC40
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(DecorizerSettingsV01 expected, DecorizerSettingsV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerSettingsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DecorizerSettingsV01_DecorizerSettingsV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA41 RID: 55873 RVA: 0x0039FA88 File Offset: 0x0039DC88
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecorizerSettingsV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecorizerSettingsV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerSettingsV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA42 RID: 55874 RVA: 0x00074881 File Offset: 0x00072A81
		public DecorizerSettingsV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004529 RID: 17705
		// (get) Token: 0x0600DA43 RID: 55875 RVA: 0x0039FAC4 File Offset: 0x0039DCC4
		// (set) Token: 0x0600DA44 RID: 55876 RVA: 0x0007488A File Offset: 0x00072A8A
		public unsafe int Selected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerSettingsV01.NativeFieldInfoPtr_Selected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerSettingsV01.NativeFieldInfoPtr_Selected)) = value;
			}
		}

		// Token: 0x04008E38 RID: 36408
		private static readonly IntPtr NativeFieldInfoPtr_Selected;

		// Token: 0x04008E39 RID: 36409
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E3A RID: 36410
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E3B RID: 36411
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E3C RID: 36412
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E3D RID: 36413
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DecorizerSettingsV01_DecorizerSettingsV01_0;

		// Token: 0x04008E3E RID: 36414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
