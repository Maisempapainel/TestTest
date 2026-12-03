using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AF1 RID: 2801
	public class UpgradeComponentIndexTableV01 : PersistedDataSet
	{
		// Token: 0x0600E654 RID: 58964 RVA: 0x003C5BBC File Offset: 0x003C3DBC
		// Note: this type is marked as 'beforefieldinit'.
		static UpgradeComponentIndexTableV01()
		{
			Il2CppClassPointerStore<UpgradeComponentIndexTableV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "UpgradeComponentIndexTableV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UpgradeComponentIndexTableV01>.NativeClassPtr);
			UpgradeComponentIndexTableV01.NativeFieldInfoPtr_IndexTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UpgradeComponentIndexTableV01>.NativeClassPtr, "IndexTable");
			UpgradeComponentIndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentIndexTableV01>.NativeClassPtr, 100690992);
			UpgradeComponentIndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentIndexTableV01>.NativeClassPtr, 100690993);
			UpgradeComponentIndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentIndexTableV01>.NativeClassPtr, 100690994);
			UpgradeComponentIndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentIndexTableV01>.NativeClassPtr, 100690995);
			UpgradeComponentIndexTableV01.NativeMethodInfoPtr_Load_Public_Static_UpgradeComponentIndexTableV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentIndexTableV01>.NativeClassPtr, 100690996);
			UpgradeComponentIndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UpgradeComponentIndexTableV01>.NativeClassPtr, 100690997);
		}

		// Token: 0x170049BD RID: 18877
		// (get) Token: 0x0600E655 RID: 58965 RVA: 0x003C5C78 File Offset: 0x003C3E78
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288486, XrefRangeEnd = 288488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentIndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049BE RID: 18878
		// (get) Token: 0x0600E656 RID: 58966 RVA: 0x003C5CBC File Offset: 0x003C3EBC
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentIndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E657 RID: 58967 RVA: 0x003C5D04 File Offset: 0x003C3F04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288488, XrefRangeEnd = 288493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentIndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E658 RID: 58968 RVA: 0x003C5D54 File Offset: 0x003C3F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UpgradeComponentIndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E659 RID: 58969 RVA: 0x003C5DA4 File Offset: 0x003C3FA4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 288498, RefRangeEnd = 288508, XrefRangeStart = 288493, XrefRangeEnd = 288498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UpgradeComponentIndexTableV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentIndexTableV01.NativeMethodInfoPtr_Load_Public_Static_UpgradeComponentIndexTableV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UpgradeComponentIndexTableV01>(intPtr3) : null;
		}

		// Token: 0x0600E65A RID: 58970 RVA: 0x003C5DE8 File Offset: 0x003C3FE8
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UpgradeComponentIndexTableV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UpgradeComponentIndexTableV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UpgradeComponentIndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E65B RID: 58971 RVA: 0x0007BC4A File Offset: 0x00079E4A
		public UpgradeComponentIndexTableV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049BC RID: 18876
		// (get) Token: 0x0600E65C RID: 58972 RVA: 0x003C5E24 File Offset: 0x003C4024
		// (set) Token: 0x0600E65D RID: 58973 RVA: 0x0007BC53 File Offset: 0x00079E53
		public unsafe Il2CppStringArray IndexTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentIndexTableV01.NativeFieldInfoPtr_IndexTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UpgradeComponentIndexTableV01.NativeFieldInfoPtr_IndexTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040095A9 RID: 38313
		private static readonly IntPtr NativeFieldInfoPtr_IndexTable;

		// Token: 0x040095AA RID: 38314
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040095AB RID: 38315
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040095AC RID: 38316
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040095AD RID: 38317
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040095AE RID: 38318
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_UpgradeComponentIndexTableV01_BinaryReader_0;

		// Token: 0x040095AF RID: 38319
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
