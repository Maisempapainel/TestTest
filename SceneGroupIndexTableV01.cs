using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AE0 RID: 2784
	public class SceneGroupIndexTableV01 : PersistedDataSet
	{
		// Token: 0x0600E54C RID: 58700 RVA: 0x003C1FA8 File Offset: 0x003C01A8
		// Note: this type is marked as 'beforefieldinit'.
		static SceneGroupIndexTableV01()
		{
			Il2CppClassPointerStore<SceneGroupIndexTableV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "SceneGroupIndexTableV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SceneGroupIndexTableV01>.NativeClassPtr);
			SceneGroupIndexTableV01.NativeFieldInfoPtr_IndexTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SceneGroupIndexTableV01>.NativeClassPtr, "IndexTable");
			SceneGroupIndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneGroupIndexTableV01>.NativeClassPtr, 100690839);
			SceneGroupIndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneGroupIndexTableV01>.NativeClassPtr, 100690840);
			SceneGroupIndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneGroupIndexTableV01>.NativeClassPtr, 100690841);
			SceneGroupIndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneGroupIndexTableV01>.NativeClassPtr, 100690842);
			SceneGroupIndexTableV01.NativeMethodInfoPtr_Load_Public_Static_SceneGroupIndexTableV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneGroupIndexTableV01>.NativeClassPtr, 100690843);
			SceneGroupIndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SceneGroupIndexTableV01>.NativeClassPtr, 100690844);
		}

		// Token: 0x17004964 RID: 18788
		// (get) Token: 0x0600E54D RID: 58701 RVA: 0x003C2064 File Offset: 0x003C0264
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287269, XrefRangeEnd = 287271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SceneGroupIndexTableV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004965 RID: 18789
		// (get) Token: 0x0600E54E RID: 58702 RVA: 0x003C20A8 File Offset: 0x003C02A8
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SceneGroupIndexTableV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E54F RID: 58703 RVA: 0x003C20F0 File Offset: 0x003C02F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287271, XrefRangeEnd = 287276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SceneGroupIndexTableV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E550 RID: 58704 RVA: 0x003C2140 File Offset: 0x003C0340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SceneGroupIndexTableV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E551 RID: 58705 RVA: 0x003C2190 File Offset: 0x003C0390
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 287281, RefRangeEnd = 287291, XrefRangeStart = 287276, XrefRangeEnd = 287281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SceneGroupIndexTableV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneGroupIndexTableV01.NativeMethodInfoPtr_Load_Public_Static_SceneGroupIndexTableV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SceneGroupIndexTableV01>(intPtr3) : null;
		}

		// Token: 0x0600E552 RID: 58706 RVA: 0x003C21D4 File Offset: 0x003C03D4
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SceneGroupIndexTableV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SceneGroupIndexTableV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SceneGroupIndexTableV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E553 RID: 58707 RVA: 0x0007B572 File Offset: 0x00079772
		public SceneGroupIndexTableV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004963 RID: 18787
		// (get) Token: 0x0600E554 RID: 58708 RVA: 0x003C2210 File Offset: 0x003C0410
		// (set) Token: 0x0600E555 RID: 58709 RVA: 0x0007B57B File Offset: 0x0007977B
		public unsafe Il2CppStringArray IndexTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneGroupIndexTableV01.NativeFieldInfoPtr_IndexTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SceneGroupIndexTableV01.NativeFieldInfoPtr_IndexTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040094FA RID: 38138
		private static readonly IntPtr NativeFieldInfoPtr_IndexTable;

		// Token: 0x040094FB RID: 38139
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040094FC RID: 38140
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040094FD RID: 38141
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040094FE RID: 38142
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040094FF RID: 38143
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_SceneGroupIndexTableV01_BinaryReader_0;

		// Token: 0x04009500 RID: 38144
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
