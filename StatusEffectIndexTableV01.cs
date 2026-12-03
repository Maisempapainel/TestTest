using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AEA RID: 2794
	public class StatusEffectIndexTableV01 : PersistedDataSet
	{
		// Token: 0x0600E5D3 RID: 58835 RVA: 0x003C4014 File Offset: 0x003C2214
		// Note: this type is marked as 'beforefieldinit'.
		static StatusEffectIndexTableV01()
		{
			Il2CppClassPointerStore<StatusEffectIndexTableV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "StatusEffectIndexTableV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StatusEffectIndexTableV01>.NativeClassPtr);
			StatusEffectIndexTableV01.NativeFieldInfoPtr_IndexTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffectIndexTableV01>.NativeClassPtr, "IndexTable");
			StatusEffectIndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectIndexTableV01>.NativeClassPtr, 100690926);
			StatusEffectIndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectIndexTableV01>.NativeClassPtr, 100690927);
			StatusEffectIndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectIndexTableV01>.NativeClassPtr, 100690928);
			StatusEffectIndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectIndexTableV01>.NativeClassPtr, 100690929);
			StatusEffectIndexTableV01.NativeMethodInfoPtr_Load_Public_Static_StatusEffectIndexTableV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectIndexTableV01>.NativeClassPtr, 100690930);
			StatusEffectIndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectIndexTableV01>.NativeClassPtr, 100690931);
		}

		// Token: 0x1700498F RID: 18831
		// (get) Token: 0x0600E5D4 RID: 58836 RVA: 0x003C40D0 File Offset: 0x003C22D0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287962, XrefRangeEnd = 287964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StatusEffectIndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004990 RID: 18832
		// (get) Token: 0x0600E5D5 RID: 58837 RVA: 0x003C4114 File Offset: 0x003C2314
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StatusEffectIndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E5D6 RID: 58838 RVA: 0x003C415C File Offset: 0x003C235C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287964, XrefRangeEnd = 287969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StatusEffectIndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5D7 RID: 58839 RVA: 0x003C41AC File Offset: 0x003C23AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StatusEffectIndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5D8 RID: 58840 RVA: 0x003C41FC File Offset: 0x003C23FC
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 287974, RefRangeEnd = 287984, XrefRangeStart = 287969, XrefRangeEnd = 287974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static StatusEffectIndexTableV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffectIndexTableV01.NativeMethodInfoPtr_Load_Public_Static_StatusEffectIndexTableV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StatusEffectIndexTableV01>(intPtr3) : null;
		}

		// Token: 0x0600E5D9 RID: 58841 RVA: 0x003C4240 File Offset: 0x003C2440
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StatusEffectIndexTableV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StatusEffectIndexTableV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffectIndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5DA RID: 58842 RVA: 0x0007B880 File Offset: 0x00079A80
		public StatusEffectIndexTableV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700498E RID: 18830
		// (get) Token: 0x0600E5DB RID: 58843 RVA: 0x003C427C File Offset: 0x003C247C
		// (set) Token: 0x0600E5DC RID: 58844 RVA: 0x0007B889 File Offset: 0x00079A89
		public unsafe Il2CppStringArray IndexTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectIndexTableV01.NativeFieldInfoPtr_IndexTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectIndexTableV01.NativeFieldInfoPtr_IndexTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009556 RID: 38230
		private static readonly IntPtr NativeFieldInfoPtr_IndexTable;

		// Token: 0x04009557 RID: 38231
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009558 RID: 38232
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009559 RID: 38233
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400955A RID: 38234
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400955B RID: 38235
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_StatusEffectIndexTableV01_BinaryReader_0;

		// Token: 0x0400955C RID: 38236
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
