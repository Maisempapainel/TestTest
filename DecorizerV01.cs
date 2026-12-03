using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A7B RID: 2683
	public class DecorizerV01 : PersistedDataSet
	{
		// Token: 0x0600DA45 RID: 55877 RVA: 0x0039FAEC File Offset: 0x0039DCEC
		// Note: this type is marked as 'beforefieldinit'.
		static DecorizerV01()
		{
			Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "DecorizerV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr);
			DecorizerV01.NativeFieldInfoPtr_Contents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr, "Contents");
			DecorizerV01.NativeFieldInfoPtr_Settings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr, "Settings");
			DecorizerV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr, 100689541);
			DecorizerV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr, 100689542);
			DecorizerV01.NativeMethodInfoPtr_FromLegacy_Public_Static_DecorizerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr, 100689543);
			DecorizerV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr, 100689544);
			DecorizerV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr, 100689545);
			DecorizerV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DecorizerV01_DecorizerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr, 100689546);
			DecorizerV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr, 100689547);
		}

		// Token: 0x1700452E RID: 17710
		// (get) Token: 0x0600DA46 RID: 55878 RVA: 0x0039FBD0 File Offset: 0x0039DDD0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262606, XrefRangeEnd = 262608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700452F RID: 17711
		// (get) Token: 0x0600DA47 RID: 55879 RVA: 0x0039FC14 File Offset: 0x0039DE14
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DA48 RID: 55880 RVA: 0x0039FC5C File Offset: 0x0039DE5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262608, XrefRangeEnd = 262640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DecorizerV01 FromLegacy()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.NativeMethodInfoPtr_FromLegacy_Public_Static_DecorizerV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecorizerV01>(intPtr3) : null;
		}

		// Token: 0x0600DA49 RID: 55881 RVA: 0x0039FC90 File Offset: 0x0039DE90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262640, XrefRangeEnd = 262705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA4A RID: 55882 RVA: 0x0039FCE0 File Offset: 0x0039DEE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262705, XrefRangeEnd = 262759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecorizerV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA4B RID: 55883 RVA: 0x0039FD30 File Offset: 0x0039DF30
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 262790, RefRangeEnd = 262802, XrefRangeStart = 262759, XrefRangeEnd = 262790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(DecorizerV01 expected, DecorizerV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DecorizerV01_DecorizerV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA4C RID: 55884 RVA: 0x0039FD78 File Offset: 0x0039DF78
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 262817, RefRangeEnd = 262828, XrefRangeStart = 262802, XrefRangeEnd = 262817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecorizerV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA4D RID: 55885 RVA: 0x000748A5 File Offset: 0x00072AA5
		public DecorizerV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700452C RID: 17708
		// (get) Token: 0x0600DA4E RID: 55886 RVA: 0x0039FDB4 File Offset: 0x0039DFB4
		// (set) Token: 0x0600DA4F RID: 55887 RVA: 0x000748AE File Offset: 0x00072AAE
		public unsafe Dictionary<int, int> Contents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerV01.NativeFieldInfoPtr_Contents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerV01.NativeFieldInfoPtr_Contents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700452D RID: 17709
		// (get) Token: 0x0600DA50 RID: 55888 RVA: 0x0039FDE4 File Offset: 0x0039DFE4
		// (set) Token: 0x0600DA51 RID: 55889 RVA: 0x000748CD File Offset: 0x00072ACD
		public unsafe Dictionary<string, DecorizerSettingsV01> Settings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerV01.NativeFieldInfoPtr_Settings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, DecorizerSettingsV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecorizerV01.NativeFieldInfoPtr_Settings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008E3F RID: 36415
		private static readonly IntPtr NativeFieldInfoPtr_Contents;

		// Token: 0x04008E40 RID: 36416
		private static readonly IntPtr NativeFieldInfoPtr_Settings;

		// Token: 0x04008E41 RID: 36417
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E42 RID: 36418
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E43 RID: 36419
		private static readonly IntPtr NativeMethodInfoPtr_FromLegacy_Public_Static_DecorizerV01_0;

		// Token: 0x04008E44 RID: 36420
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E45 RID: 36421
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E46 RID: 36422
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DecorizerV01_DecorizerV01_0;

		// Token: 0x04008E47 RID: 36423
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001688 RID: 5768
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.DecorizerV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017F15 RID: 98069 RVA: 0x005A3AD4 File Offset: 0x005A1CD4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecorizerV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr);
				DecorizerV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, "<>9");
				DecorizerV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, "<>9__7_0");
				DecorizerV01.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, "<>9__7_1");
				DecorizerV01.__c.NativeFieldInfoPtr___9__7_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, "<>9__7_2");
				DecorizerV01.__c.NativeFieldInfoPtr___9__7_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, "<>9__7_3");
				DecorizerV01.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, "<>9__8_0");
				DecorizerV01.__c.NativeFieldInfoPtr___9__8_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, "<>9__8_1");
				DecorizerV01.__c.NativeFieldInfoPtr___9__8_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, "<>9__8_2");
				DecorizerV01.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, "<>9__9_0");
				DecorizerV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, 100689549);
				DecorizerV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, 100689550);
				DecorizerV01.__c.NativeMethodInfoPtr__LoadData_b__7_1_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, 100689551);
				DecorizerV01.__c.NativeMethodInfoPtr__LoadData_b__7_2_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, 100689552);
				DecorizerV01.__c.NativeMethodInfoPtr__LoadData_b__7_3_Internal_DecorizerSettingsV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, 100689553);
				DecorizerV01.__c.NativeMethodInfoPtr__WriteData_b__8_0_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, 100689554);
				DecorizerV01.__c.NativeMethodInfoPtr__WriteData_b__8_1_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, 100689555);
				DecorizerV01.__c.NativeMethodInfoPtr__WriteData_b__8_2_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, 100689556);
				DecorizerV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__9_0_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr, 100689557);
			}

			// Token: 0x06017F16 RID: 98070 RVA: 0x005A3C68 File Offset: 0x005A1E68
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecorizerV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F17 RID: 98071 RVA: 0x005A3CA4 File Offset: 0x005A1EA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__7_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017F18 RID: 98072 RVA: 0x005A3CF4 File Offset: 0x005A1EF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__7_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.__c.NativeMethodInfoPtr__LoadData_b__7_1_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017F19 RID: 98073 RVA: 0x005A3D44 File Offset: 0x005A1F44
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__7_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.__c.NativeMethodInfoPtr__LoadData_b__7_2_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06017F1A RID: 98074 RVA: 0x005A3D8C File Offset: 0x005A1F8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262603, XrefRangeEnd = 262606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DecorizerSettingsV01 _LoadData_b__7_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.__c.NativeMethodInfoPtr__LoadData_b__7_3_Internal_DecorizerSettingsV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecorizerSettingsV01>(intPtr3) : null;
			}

			// Token: 0x06017F1B RID: 98075 RVA: 0x005A3DDC File Offset: 0x005A1FDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__8_0(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.__c.NativeMethodInfoPtr__WriteData_b__8_0_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F1C RID: 98076 RVA: 0x005A3E2C File Offset: 0x005A202C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__8_1(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.__c.NativeMethodInfoPtr__WriteData_b__8_1_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F1D RID: 98077 RVA: 0x005A3E7C File Offset: 0x005A207C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__8_2(BinaryWriter w, string v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(v);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.__c.NativeMethodInfoPtr__WriteData_b__8_2_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F1E RID: 98078 RVA: 0x005A3ED0 File Offset: 0x005A20D0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__9_0(int a, int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref a;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecorizerV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__9_0_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F1F RID: 98079 RVA: 0x000CA8C1 File Offset: 0x000C8AC1
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007ACE RID: 31438
			// (get) Token: 0x06017F20 RID: 98080 RVA: 0x005A3F1C File Offset: 0x005A211C
			// (set) Token: 0x06017F21 RID: 98081 RVA: 0x000CA8CA File Offset: 0x000C8ACA
			public unsafe static DecorizerV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecorizerV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ACF RID: 31439
			// (get) Token: 0x06017F22 RID: 98082 RVA: 0x005A3F44 File Offset: 0x005A2144
			// (set) Token: 0x06017F23 RID: 98083 RVA: 0x000CA8DC File Offset: 0x000C8ADC
			public unsafe static Func<BinaryReader, int> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AD0 RID: 31440
			// (get) Token: 0x06017F24 RID: 98084 RVA: 0x005A3F6C File Offset: 0x005A216C
			// (set) Token: 0x06017F25 RID: 98085 RVA: 0x000CA8EE File Offset: 0x000C8AEE
			public unsafe static Func<BinaryReader, int> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerV01.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerV01.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AD1 RID: 31441
			// (get) Token: 0x06017F26 RID: 98086 RVA: 0x005A3F94 File Offset: 0x005A2194
			// (set) Token: 0x06017F27 RID: 98087 RVA: 0x000CA900 File Offset: 0x000C8B00
			public unsafe static Func<BinaryReader, string> __9__7_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerV01.__c.NativeFieldInfoPtr___9__7_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerV01.__c.NativeFieldInfoPtr___9__7_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AD2 RID: 31442
			// (get) Token: 0x06017F28 RID: 98088 RVA: 0x005A3FBC File Offset: 0x005A21BC
			// (set) Token: 0x06017F29 RID: 98089 RVA: 0x000CA912 File Offset: 0x000C8B12
			public unsafe static Func<BinaryReader, DecorizerSettingsV01> __9__7_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerV01.__c.NativeFieldInfoPtr___9__7_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, DecorizerSettingsV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerV01.__c.NativeFieldInfoPtr___9__7_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AD3 RID: 31443
			// (get) Token: 0x06017F2A RID: 98090 RVA: 0x005A3FE4 File Offset: 0x005A21E4
			// (set) Token: 0x06017F2B RID: 98091 RVA: 0x000CA924 File Offset: 0x000C8B24
			public unsafe static Action<BinaryWriter, int> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerV01.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerV01.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AD4 RID: 31444
			// (get) Token: 0x06017F2C RID: 98092 RVA: 0x005A400C File Offset: 0x005A220C
			// (set) Token: 0x06017F2D RID: 98093 RVA: 0x000CA936 File Offset: 0x000C8B36
			public unsafe static Action<BinaryWriter, int> __9__8_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerV01.__c.NativeFieldInfoPtr___9__8_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerV01.__c.NativeFieldInfoPtr___9__8_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AD5 RID: 31445
			// (get) Token: 0x06017F2E RID: 98094 RVA: 0x005A4034 File Offset: 0x005A2234
			// (set) Token: 0x06017F2F RID: 98095 RVA: 0x000CA948 File Offset: 0x000C8B48
			public unsafe static Action<BinaryWriter, string> __9__8_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerV01.__c.NativeFieldInfoPtr___9__8_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerV01.__c.NativeFieldInfoPtr___9__8_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AD6 RID: 31446
			// (get) Token: 0x06017F30 RID: 98096 RVA: 0x005A405C File Offset: 0x005A225C
			// (set) Token: 0x06017F31 RID: 98097 RVA: 0x000CA95A File Offset: 0x000C8B5A
			public unsafe static Action<int, int> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecorizerV01.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecorizerV01.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F7E3 RID: 63459
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F7E4 RID: 63460
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400F7E5 RID: 63461
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x0400F7E6 RID: 63462
			private static readonly IntPtr NativeFieldInfoPtr___9__7_2;

			// Token: 0x0400F7E7 RID: 63463
			private static readonly IntPtr NativeFieldInfoPtr___9__7_3;

			// Token: 0x0400F7E8 RID: 63464
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0400F7E9 RID: 63465
			private static readonly IntPtr NativeFieldInfoPtr___9__8_1;

			// Token: 0x0400F7EA RID: 63466
			private static readonly IntPtr NativeFieldInfoPtr___9__8_2;

			// Token: 0x0400F7EB RID: 63467
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x0400F7EC RID: 63468
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F7ED RID: 63469
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_0_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F7EE RID: 63470
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_1_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F7EF RID: 63471
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_2_Internal_String_BinaryReader_0;

			// Token: 0x0400F7F0 RID: 63472
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_3_Internal_DecorizerSettingsV01_BinaryReader_0;

			// Token: 0x0400F7F1 RID: 63473
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_0_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F7F2 RID: 63474
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_1_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400F7F3 RID: 63475
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__8_2_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400F7F4 RID: 63476
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__9_0_Internal_Void_Int32_Int32_0;
		}
	}
}
