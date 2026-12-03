using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A6F RID: 2671
	public class AppearancesV01 : PersistedDataSet
	{
		// Token: 0x0600D999 RID: 55705 RVA: 0x0039D688 File Offset: 0x0039B888
		// Note: this type is marked as 'beforefieldinit'.
		static AppearancesV01()
		{
			Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "AppearancesV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr);
			AppearancesV01.NativeFieldInfoPtr_Unlocks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr, "Unlocks");
			AppearancesV01.NativeFieldInfoPtr_Selections = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr, "Selections");
			AppearancesV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr, 100689446);
			AppearancesV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr, 100689447);
			AppearancesV01.NativeMethodInfoPtr_Load_Public_Static_AppearancesV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr, 100689448);
			AppearancesV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr, 100689449);
			AppearancesV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr, 100689450);
			AppearancesV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_AppearancesV01_AppearancesV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr, 100689451);
			AppearancesV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr, 100689452);
		}

		// Token: 0x170044F6 RID: 17654
		// (get) Token: 0x0600D99A RID: 55706 RVA: 0x0039D76C File Offset: 0x0039B96C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261879, XrefRangeEnd = 261881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AppearancesV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170044F7 RID: 17655
		// (get) Token: 0x0600D99B RID: 55707 RVA: 0x0039D7B0 File Offset: 0x0039B9B0
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AppearancesV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D99C RID: 55708 RVA: 0x0039D7F8 File Offset: 0x0039B9F8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 261886, RefRangeEnd = 261888, XrefRangeStart = 261881, XrefRangeEnd = 261886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AppearancesV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.NativeMethodInfoPtr_Load_Public_Static_AppearancesV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<AppearancesV01>(intPtr3) : null;
		}

		// Token: 0x0600D99D RID: 55709 RVA: 0x0039D83C File Offset: 0x0039BA3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261888, XrefRangeEnd = 261953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AppearancesV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D99E RID: 55710 RVA: 0x0039D88C File Offset: 0x0039BA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261953, XrefRangeEnd = 262015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AppearancesV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D99F RID: 55711 RVA: 0x0039D8DC File Offset: 0x0039BADC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 262054, RefRangeEnd = 262065, XrefRangeStart = 262015, XrefRangeEnd = 262054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(AppearancesV01 expected, AppearancesV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_AppearancesV01_AppearancesV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9A0 RID: 55712 RVA: 0x0039D924 File Offset: 0x0039BB24
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 262080, RefRangeEnd = 262102, XrefRangeStart = 262065, XrefRangeEnd = 262080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppearancesV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9A1 RID: 55713 RVA: 0x000743CD File Offset: 0x000725CD
		public AppearancesV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170044F4 RID: 17652
		// (get) Token: 0x0600D9A2 RID: 55714 RVA: 0x0039D960 File Offset: 0x0039BB60
		// (set) Token: 0x0600D9A3 RID: 55715 RVA: 0x000743D6 File Offset: 0x000725D6
		public unsafe Dictionary<int, List<SlimeAppearance.AppearanceSaveSet>> Unlocks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesV01.NativeFieldInfoPtr_Unlocks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, List<SlimeAppearance.AppearanceSaveSet>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesV01.NativeFieldInfoPtr_Unlocks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170044F5 RID: 17653
		// (get) Token: 0x0600D9A4 RID: 55716 RVA: 0x0039D990 File Offset: 0x0039BB90
		// (set) Token: 0x0600D9A5 RID: 55717 RVA: 0x000743F5 File Offset: 0x000725F5
		public unsafe Dictionary<int, SlimeAppearance.AppearanceSaveSet> Selections
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesV01.NativeFieldInfoPtr_Selections);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, SlimeAppearance.AppearanceSaveSet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppearancesV01.NativeFieldInfoPtr_Selections), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008DD3 RID: 36307
		private static readonly IntPtr NativeFieldInfoPtr_Unlocks;

		// Token: 0x04008DD4 RID: 36308
		private static readonly IntPtr NativeFieldInfoPtr_Selections;

		// Token: 0x04008DD5 RID: 36309
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008DD6 RID: 36310
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008DD7 RID: 36311
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_AppearancesV01_BinaryReader_0;

		// Token: 0x04008DD8 RID: 36312
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008DD9 RID: 36313
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008DDA RID: 36314
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_AppearancesV01_AppearancesV01_0;

		// Token: 0x04008DDB RID: 36315
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001684 RID: 5764
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.AppearancesV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017EC8 RID: 97992 RVA: 0x005A2C08 File Offset: 0x005A0E08
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AppearancesV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr);
				AppearancesV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9");
				AppearancesV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__7_0");
				AppearancesV01.__c.NativeFieldInfoPtr___9__7_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__7_4");
				AppearancesV01.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__7_1");
				AppearancesV01.__c.NativeFieldInfoPtr___9__7_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__7_2");
				AppearancesV01.__c.NativeFieldInfoPtr___9__7_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__7_3");
				AppearancesV01.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__8_0");
				AppearancesV01.__c.NativeFieldInfoPtr___9__8_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__8_4");
				AppearancesV01.__c.NativeFieldInfoPtr___9__8_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__8_1");
				AppearancesV01.__c.NativeFieldInfoPtr___9__8_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__8_2");
				AppearancesV01.__c.NativeFieldInfoPtr___9__8_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__8_3");
				AppearancesV01.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__9_0");
				AppearancesV01.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, "<>9__9_1");
				AppearancesV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689454);
				AppearancesV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689455);
				AppearancesV01.__c.NativeMethodInfoPtr__LoadData_b__7_1_Internal_List_1_AppearanceSaveSet_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689456);
				AppearancesV01.__c.NativeMethodInfoPtr__LoadData_b__7_4_Internal_AppearanceSaveSet_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689457);
				AppearancesV01.__c.NativeMethodInfoPtr__LoadData_b__7_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689458);
				AppearancesV01.__c.NativeMethodInfoPtr__LoadData_b__7_3_Internal_AppearanceSaveSet_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689459);
				AppearancesV01.__c.NativeMethodInfoPtr__WriteData_b__8_0_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689460);
				AppearancesV01.__c.NativeMethodInfoPtr__WriteData_b__8_1_Internal_Void_BinaryWriter_List_1_AppearanceSaveSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689461);
				AppearancesV01.__c.NativeMethodInfoPtr__WriteData_b__8_4_Internal_Int32_AppearanceSaveSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689462);
				AppearancesV01.__c.NativeMethodInfoPtr__WriteData_b__8_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689463);
				AppearancesV01.__c.NativeMethodInfoPtr__WriteData_b__8_3_Internal_Void_BinaryWriter_AppearanceSaveSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689464);
				AppearancesV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__9_0_Internal_Void_List_1_AppearanceSaveSet_List_1_AppearanceSaveSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689465);
				AppearancesV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__9_1_Internal_Void_AppearanceSaveSet_AppearanceSaveSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr, 100689466);
			}

			// Token: 0x06017EC9 RID: 97993 RVA: 0x005A2E3C File Offset: 0x005A103C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppearancesV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017ECA RID: 97994 RVA: 0x005A2E78 File Offset: 0x005A1078
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261836, XrefRangeEnd = 261837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__7_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017ECB RID: 97995 RVA: 0x005A2EC8 File Offset: 0x005A10C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261837, XrefRangeEnd = 261855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe List<SlimeAppearance.AppearanceSaveSet> _LoadData_b__7_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__LoadData_b__7_1_Internal_List_1_AppearanceSaveSet_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<SlimeAppearance.AppearanceSaveSet>>(intPtr3) : null;
			}

			// Token: 0x06017ECC RID: 97996 RVA: 0x005A2F18 File Offset: 0x005A1118
			[CallerCount(0)]
			public unsafe SlimeAppearance.AppearanceSaveSet _LoadData_b__7_4(int val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__LoadData_b__7_4_Internal_AppearanceSaveSet_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017ECD RID: 97997 RVA: 0x005A2F64 File Offset: 0x005A1164
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__7_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__LoadData_b__7_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017ECE RID: 97998 RVA: 0x005A2FB4 File Offset: 0x005A11B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SlimeAppearance.AppearanceSaveSet _LoadData_b__7_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__LoadData_b__7_3_Internal_AppearanceSaveSet_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017ECF RID: 97999 RVA: 0x005A3004 File Offset: 0x005A1204
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261855, XrefRangeEnd = 261856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__8_0(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__WriteData_b__8_0_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017ED0 RID: 98000 RVA: 0x005A3054 File Offset: 0x005A1254
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261856, XrefRangeEnd = 261874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__8_1(BinaryWriter w, List<SlimeAppearance.AppearanceSaveSet> v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__WriteData_b__8_1_Internal_Void_BinaryWriter_List_1_AppearanceSaveSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017ED1 RID: 98001 RVA: 0x005A30A8 File Offset: 0x005A12A8
			[CallerCount(0)]
			public unsafe int _WriteData_b__8_4(SlimeAppearance.AppearanceSaveSet val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref val;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__WriteData_b__8_4_Internal_Int32_AppearanceSaveSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017ED2 RID: 98002 RVA: 0x005A30F4 File Offset: 0x005A12F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__8_2(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__WriteData_b__8_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017ED3 RID: 98003 RVA: 0x005A3144 File Offset: 0x005A1344
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__8_3(BinaryWriter w, SlimeAppearance.AppearanceSaveSet v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__WriteData_b__8_3_Internal_Void_BinaryWriter_AppearanceSaveSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017ED4 RID: 98004 RVA: 0x005A3194 File Offset: 0x005A1394
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 261874, XrefRangeEnd = 261879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__9_0(List<SlimeAppearance.AppearanceSaveSet> expectedUnlockList, List<SlimeAppearance.AppearanceSaveSet> actualUnlockList)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expectedUnlockList);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actualUnlockList);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__9_0_Internal_Void_List_1_AppearanceSaveSet_List_1_AppearanceSaveSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017ED5 RID: 98005 RVA: 0x005A31E8 File Offset: 0x005A13E8
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__9_1(SlimeAppearance.AppearanceSaveSet expectedSelection, SlimeAppearance.AppearanceSaveSet actualSelection)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref expectedSelection;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actualSelection;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppearancesV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__9_1_Internal_Void_AppearanceSaveSet_AppearanceSaveSet_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017ED6 RID: 98006 RVA: 0x000CA6FF File Offset: 0x000C88FF
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AB7 RID: 31415
			// (get) Token: 0x06017ED7 RID: 98007 RVA: 0x005A3234 File Offset: 0x005A1434
			// (set) Token: 0x06017ED8 RID: 98008 RVA: 0x000CA708 File Offset: 0x000C8908
			public unsafe static AppearancesV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AppearancesV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AB8 RID: 31416
			// (get) Token: 0x06017ED9 RID: 98009 RVA: 0x005A325C File Offset: 0x005A145C
			// (set) Token: 0x06017EDA RID: 98010 RVA: 0x000CA71A File Offset: 0x000C891A
			public unsafe static Func<BinaryReader, int> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AB9 RID: 31417
			// (get) Token: 0x06017EDB RID: 98011 RVA: 0x005A3284 File Offset: 0x005A1484
			// (set) Token: 0x06017EDC RID: 98012 RVA: 0x000CA72C File Offset: 0x000C892C
			public unsafe static Func<int, SlimeAppearance.AppearanceSaveSet> __9__7_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__7_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, SlimeAppearance.AppearanceSaveSet>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__7_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ABA RID: 31418
			// (get) Token: 0x06017EDD RID: 98013 RVA: 0x005A32AC File Offset: 0x005A14AC
			// (set) Token: 0x06017EDE RID: 98014 RVA: 0x000CA73E File Offset: 0x000C893E
			public unsafe static Func<BinaryReader, List<SlimeAppearance.AppearanceSaveSet>> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, List<SlimeAppearance.AppearanceSaveSet>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ABB RID: 31419
			// (get) Token: 0x06017EDF RID: 98015 RVA: 0x005A32D4 File Offset: 0x005A14D4
			// (set) Token: 0x06017EE0 RID: 98016 RVA: 0x000CA750 File Offset: 0x000C8950
			public unsafe static Func<BinaryReader, int> __9__7_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__7_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__7_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ABC RID: 31420
			// (get) Token: 0x06017EE1 RID: 98017 RVA: 0x005A32FC File Offset: 0x005A14FC
			// (set) Token: 0x06017EE2 RID: 98018 RVA: 0x000CA762 File Offset: 0x000C8962
			public unsafe static Func<BinaryReader, SlimeAppearance.AppearanceSaveSet> __9__7_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__7_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, SlimeAppearance.AppearanceSaveSet>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__7_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ABD RID: 31421
			// (get) Token: 0x06017EE3 RID: 98019 RVA: 0x005A3324 File Offset: 0x005A1524
			// (set) Token: 0x06017EE4 RID: 98020 RVA: 0x000CA774 File Offset: 0x000C8974
			public unsafe static Action<BinaryWriter, int> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ABE RID: 31422
			// (get) Token: 0x06017EE5 RID: 98021 RVA: 0x005A334C File Offset: 0x005A154C
			// (set) Token: 0x06017EE6 RID: 98022 RVA: 0x000CA786 File Offset: 0x000C8986
			public unsafe static Func<SlimeAppearance.AppearanceSaveSet, int> __9__8_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__8_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<SlimeAppearance.AppearanceSaveSet, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__8_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ABF RID: 31423
			// (get) Token: 0x06017EE7 RID: 98023 RVA: 0x005A3374 File Offset: 0x005A1574
			// (set) Token: 0x06017EE8 RID: 98024 RVA: 0x000CA798 File Offset: 0x000C8998
			public unsafe static Action<BinaryWriter, List<SlimeAppearance.AppearanceSaveSet>> __9__8_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__8_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, List<SlimeAppearance.AppearanceSaveSet>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__8_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AC0 RID: 31424
			// (get) Token: 0x06017EE9 RID: 98025 RVA: 0x005A339C File Offset: 0x005A159C
			// (set) Token: 0x06017EEA RID: 98026 RVA: 0x000CA7AA File Offset: 0x000C89AA
			public unsafe static Action<BinaryWriter, int> __9__8_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__8_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__8_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AC1 RID: 31425
			// (get) Token: 0x06017EEB RID: 98027 RVA: 0x005A33C4 File Offset: 0x005A15C4
			// (set) Token: 0x06017EEC RID: 98028 RVA: 0x000CA7BC File Offset: 0x000C89BC
			public unsafe static Action<BinaryWriter, SlimeAppearance.AppearanceSaveSet> __9__8_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__8_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, SlimeAppearance.AppearanceSaveSet>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__8_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AC2 RID: 31426
			// (get) Token: 0x06017EED RID: 98029 RVA: 0x005A33EC File Offset: 0x005A15EC
			// (set) Token: 0x06017EEE RID: 98030 RVA: 0x000CA7CE File Offset: 0x000C89CE
			public unsafe static Action<List<SlimeAppearance.AppearanceSaveSet>, List<SlimeAppearance.AppearanceSaveSet>> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<SlimeAppearance.AppearanceSaveSet>, List<SlimeAppearance.AppearanceSaveSet>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AC3 RID: 31427
			// (get) Token: 0x06017EEF RID: 98031 RVA: 0x005A3414 File Offset: 0x005A1614
			// (set) Token: 0x06017EF0 RID: 98032 RVA: 0x000CA7E0 File Offset: 0x000C89E0
			public unsafe static Action<SlimeAppearance.AppearanceSaveSet, SlimeAppearance.AppearanceSaveSet> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(AppearancesV01.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<SlimeAppearance.AppearanceSaveSet, SlimeAppearance.AppearanceSaveSet>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(AppearancesV01.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F7B5 RID: 63413
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F7B6 RID: 63414
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400F7B7 RID: 63415
			private static readonly IntPtr NativeFieldInfoPtr___9__7_4;

			// Token: 0x0400F7B8 RID: 63416
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x0400F7B9 RID: 63417
			private static readonly IntPtr NativeFieldInfoPtr___9__7_2;

			// Token: 0x0400F7BA RID: 63418
			private static readonly IntPtr NativeFieldInfoPtr___9__7_3;

			// Token: 0x0400F7BB RID: 63419
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0400F7BC RID: 63420
			private static readonly IntPtr NativeFieldInfoPtr___9__8_4;

			// Token: 0x0400F7BD RID: 63421
			private static readonly IntPtr NativeFieldInfoPtr___9__8_1;

			// Token: 0x0400F7BE RID: 63422
			private static readonly IntPtr NativeFieldInfoPtr___9__8_2;

			// Token: 0x0400F7BF RID: 63423
			private static readonly IntPtr NativeFieldInfoPtr___9__8_3;

			// Token: 0x0400F7C0 RID: 63424
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x0400F7C1 RID: 63425
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x0400F7C2 RID: 63426
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F7C3 RID: 63427
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F7C4 RID: 63428
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_1_Internal_List_1_AppearanceSaveSet_BinaryReader_0;

			// Token: 0x0400F7C5 RID: 63429
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_4_Internal_AppearanceSaveSet_Int32_0;

			// Token: 0x0400F7C6 RID: 63430
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F7C7 RID: 63431
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_3_Internal_AppearanceSaveSet_BinaryReader_0;

			// Token: 0x0400F7C8 RID: 63432
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_0_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F7C9 RID: 63433
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_1_Internal_Void_BinaryWriter_List_1_AppearanceSaveSet_0;

			// Token: 0x0400F7CA RID: 63434
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_4_Internal_Int32_AppearanceSaveSet_0;

			// Token: 0x0400F7CB RID: 63435
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F7CC RID: 63436
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_3_Internal_Void_BinaryWriter_AppearanceSaveSet_0;

			// Token: 0x0400F7CD RID: 63437
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__9_0_Internal_Void_List_1_AppearanceSaveSet_List_1_AppearanceSaveSet_0;

			// Token: 0x0400F7CE RID: 63438
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__9_1_Internal_Void_AppearanceSaveSet_AppearanceSaveSet_0;
		}
	}
}
