using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AED RID: 2797
	public class ThemeIndexTableV01 : PersistedDataSet
	{
		// Token: 0x0600E61A RID: 58906 RVA: 0x003C4ED0 File Offset: 0x003C30D0
		// Note: this type is marked as 'beforefieldinit'.
		static ThemeIndexTableV01()
		{
			Il2CppClassPointerStore<ThemeIndexTableV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ThemeIndexTableV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ThemeIndexTableV01>.NativeClassPtr);
			ThemeIndexTableV01.NativeFieldInfoPtr_IndexTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ThemeIndexTableV01>.NativeClassPtr, "IndexTable");
			ThemeIndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThemeIndexTableV01>.NativeClassPtr, 100690951);
			ThemeIndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThemeIndexTableV01>.NativeClassPtr, 100690952);
			ThemeIndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThemeIndexTableV01>.NativeClassPtr, 100690953);
			ThemeIndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThemeIndexTableV01>.NativeClassPtr, 100690954);
			ThemeIndexTableV01.NativeMethodInfoPtr_Load_Public_Static_ThemeIndexTableV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThemeIndexTableV01>.NativeClassPtr, 100690955);
			ThemeIndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ThemeIndexTableV01>.NativeClassPtr, 100690956);
		}

		// Token: 0x170049A9 RID: 18857
		// (get) Token: 0x0600E61B RID: 58907 RVA: 0x003C4F8C File Offset: 0x003C318C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288168, XrefRangeEnd = 288170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ThemeIndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049AA RID: 18858
		// (get) Token: 0x0600E61C RID: 58908 RVA: 0x003C4FD0 File Offset: 0x003C31D0
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ThemeIndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E61D RID: 58909 RVA: 0x003C5018 File Offset: 0x003C3218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288170, XrefRangeEnd = 288175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ThemeIndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E61E RID: 58910 RVA: 0x003C5068 File Offset: 0x003C3268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ThemeIndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E61F RID: 58911 RVA: 0x003C50B8 File Offset: 0x003C32B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 288180, RefRangeEnd = 288181, XrefRangeStart = 288175, XrefRangeEnd = 288180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ThemeIndexTableV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThemeIndexTableV01.NativeMethodInfoPtr_Load_Public_Static_ThemeIndexTableV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ThemeIndexTableV01>(intPtr3) : null;
		}

		// Token: 0x0600E620 RID: 58912 RVA: 0x003C50FC File Offset: 0x003C32FC
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ThemeIndexTableV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ThemeIndexTableV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ThemeIndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E621 RID: 58913 RVA: 0x0007BADB File Offset: 0x00079CDB
		public ThemeIndexTableV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049A8 RID: 18856
		// (get) Token: 0x0600E622 RID: 58914 RVA: 0x003C5138 File Offset: 0x003C3338
		// (set) Token: 0x0600E623 RID: 58915 RVA: 0x0007BAE4 File Offset: 0x00079CE4
		public unsafe Il2CppStringArray IndexTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThemeIndexTableV01.NativeFieldInfoPtr_IndexTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ThemeIndexTableV01.NativeFieldInfoPtr_IndexTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009583 RID: 38275
		private static readonly IntPtr NativeFieldInfoPtr_IndexTable;

		// Token: 0x04009584 RID: 38276
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009585 RID: 38277
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009586 RID: 38278
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009587 RID: 38279
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009588 RID: 38280
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_ThemeIndexTableV01_BinaryReader_0;

		// Token: 0x04009589 RID: 38281
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
