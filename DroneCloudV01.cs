using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A7D RID: 2685
	public class DroneCloudV01 : PersistedDataSet
	{
		// Token: 0x0600DA5C RID: 55900 RVA: 0x003A00AC File Offset: 0x0039E2AC
		// Note: this type is marked as 'beforefieldinit'.
		static DroneCloudV01()
		{
			Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "DroneCloudV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr);
			DroneCloudV01.NativeFieldInfoPtr_IDs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr, "IDs");
			DroneCloudV01.NativeFieldInfoPtr_Amounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr, "Amounts");
			DroneCloudV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr, 100689564);
			DroneCloudV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr, 100689565);
			DroneCloudV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr, 100689566);
			DroneCloudV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr, 100689567);
			DroneCloudV01.NativeMethodInfoPtr_Load_Public_Static_DroneCloudV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr, 100689568);
			DroneCloudV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneCloudV01_DroneCloudV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr, 100689569);
			DroneCloudV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr, 100689570);
		}

		// Token: 0x17004535 RID: 17717
		// (get) Token: 0x0600DA5D RID: 55901 RVA: 0x003A0190 File Offset: 0x0039E390
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262842, XrefRangeEnd = 262844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneCloudV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004536 RID: 17718
		// (get) Token: 0x0600DA5E RID: 55902 RVA: 0x003A01D4 File Offset: 0x0039E3D4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneCloudV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DA5F RID: 55903 RVA: 0x003A021C File Offset: 0x0039E41C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262844, XrefRangeEnd = 262880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneCloudV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA60 RID: 55904 RVA: 0x003A026C File Offset: 0x0039E46C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262880, XrefRangeEnd = 262913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneCloudV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA61 RID: 55905 RVA: 0x003A02BC File Offset: 0x0039E4BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262913, XrefRangeEnd = 262918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DroneCloudV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudV01.NativeMethodInfoPtr_Load_Public_Static_DroneCloudV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneCloudV01>(intPtr3) : null;
		}

		// Token: 0x0600DA62 RID: 55906 RVA: 0x003A0300 File Offset: 0x0039E500
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262918, XrefRangeEnd = 262933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(DroneCloudV01 expected, DroneCloudV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneCloudV01_DroneCloudV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA63 RID: 55907 RVA: 0x003A0348 File Offset: 0x0039E548
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 262946, RefRangeEnd = 262950, XrefRangeStart = 262933, XrefRangeEnd = 262946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCloudV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA64 RID: 55908 RVA: 0x00074914 File Offset: 0x00072B14
		public DroneCloudV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004533 RID: 17715
		// (get) Token: 0x0600DA65 RID: 55909 RVA: 0x003A0384 File Offset: 0x0039E584
		// (set) Token: 0x0600DA66 RID: 55910 RVA: 0x0007491D File Offset: 0x00072B1D
		public unsafe List<int> IDs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudV01.NativeFieldInfoPtr_IDs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudV01.NativeFieldInfoPtr_IDs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004534 RID: 17716
		// (get) Token: 0x0600DA67 RID: 55911 RVA: 0x003A03B4 File Offset: 0x0039E5B4
		// (set) Token: 0x0600DA68 RID: 55912 RVA: 0x0007493C File Offset: 0x00072B3C
		public unsafe List<int> Amounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudV01.NativeFieldInfoPtr_Amounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudV01.NativeFieldInfoPtr_Amounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008E4F RID: 36431
		private static readonly IntPtr NativeFieldInfoPtr_IDs;

		// Token: 0x04008E50 RID: 36432
		private static readonly IntPtr NativeFieldInfoPtr_Amounts;

		// Token: 0x04008E51 RID: 36433
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E52 RID: 36434
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E53 RID: 36435
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E54 RID: 36436
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E55 RID: 36437
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_DroneCloudV01_BinaryReader_0;

		// Token: 0x04008E56 RID: 36438
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DroneCloudV01_DroneCloudV01_0;

		// Token: 0x04008E57 RID: 36439
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001689 RID: 5769
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.DroneCloudV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017F32 RID: 98098 RVA: 0x005A4084 File Offset: 0x005A2284
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneCloudV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr);
				DroneCloudV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr, "<>9");
				DroneCloudV01.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr, "<>9__6_0");
				DroneCloudV01.__c.NativeFieldInfoPtr___9__6_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr, "<>9__6_1");
				DroneCloudV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr, "<>9__7_0");
				DroneCloudV01.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr, "<>9__7_1");
				DroneCloudV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr, 100689572);
				DroneCloudV01.__c.NativeMethodInfoPtr__LoadData_b__6_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr, 100689573);
				DroneCloudV01.__c.NativeMethodInfoPtr__LoadData_b__6_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr, 100689574);
				DroneCloudV01.__c.NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr, 100689575);
				DroneCloudV01.__c.NativeMethodInfoPtr__WriteData_b__7_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr, 100689576);
			}

			// Token: 0x06017F33 RID: 98099 RVA: 0x005A4178 File Offset: 0x005A2378
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F34 RID: 98100 RVA: 0x005A41B4 File Offset: 0x005A23B4
			[CallerCount(0)]
			public unsafe int _LoadData_b__6_0(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudV01.__c.NativeMethodInfoPtr__LoadData_b__6_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017F35 RID: 98101 RVA: 0x005A4200 File Offset: 0x005A2400
			[CallerCount(0)]
			public unsafe int _LoadData_b__6_1(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudV01.__c.NativeMethodInfoPtr__LoadData_b__6_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017F36 RID: 98102 RVA: 0x005A424C File Offset: 0x005A244C
			[CallerCount(0)]
			public unsafe int _WriteData_b__7_0(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudV01.__c.NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017F37 RID: 98103 RVA: 0x005A4298 File Offset: 0x005A2498
			[CallerCount(0)]
			public unsafe int _WriteData_b__7_1(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudV01.__c.NativeMethodInfoPtr__WriteData_b__7_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017F38 RID: 98104 RVA: 0x000CA96C File Offset: 0x000C8B6C
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AD7 RID: 31447
			// (get) Token: 0x06017F39 RID: 98105 RVA: 0x005A42E4 File Offset: 0x005A24E4
			// (set) Token: 0x06017F3A RID: 98106 RVA: 0x000CA975 File Offset: 0x000C8B75
			public unsafe static DroneCloudV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneCloudV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneCloudV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AD8 RID: 31448
			// (get) Token: 0x06017F3B RID: 98107 RVA: 0x005A430C File Offset: 0x005A250C
			// (set) Token: 0x06017F3C RID: 98108 RVA: 0x000CA987 File Offset: 0x000C8B87
			public unsafe static Func<int, int> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneCloudV01.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneCloudV01.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AD9 RID: 31449
			// (get) Token: 0x06017F3D RID: 98109 RVA: 0x005A4334 File Offset: 0x005A2534
			// (set) Token: 0x06017F3E RID: 98110 RVA: 0x000CA999 File Offset: 0x000C8B99
			public unsafe static Func<int, int> __9__6_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneCloudV01.__c.NativeFieldInfoPtr___9__6_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneCloudV01.__c.NativeFieldInfoPtr___9__6_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ADA RID: 31450
			// (get) Token: 0x06017F3F RID: 98111 RVA: 0x005A435C File Offset: 0x005A255C
			// (set) Token: 0x06017F40 RID: 98112 RVA: 0x000CA9AB File Offset: 0x000C8BAB
			public unsafe static Func<int, int> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneCloudV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneCloudV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ADB RID: 31451
			// (get) Token: 0x06017F41 RID: 98113 RVA: 0x005A4384 File Offset: 0x005A2584
			// (set) Token: 0x06017F42 RID: 98114 RVA: 0x000CA9BD File Offset: 0x000C8BBD
			public unsafe static Func<int, int> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneCloudV01.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneCloudV01.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F7F5 RID: 63477
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F7F6 RID: 63478
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x0400F7F7 RID: 63479
			private static readonly IntPtr NativeFieldInfoPtr___9__6_1;

			// Token: 0x0400F7F8 RID: 63480
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400F7F9 RID: 63481
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x0400F7FA RID: 63482
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F7FB RID: 63483
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__6_0_Internal_Int32_Int32_0;

			// Token: 0x0400F7FC RID: 63484
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__6_1_Internal_Int32_Int32_0;

			// Token: 0x0400F7FD RID: 63485
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0;

			// Token: 0x0400F7FE RID: 63486
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__7_1_Internal_Int32_Int32_0;
		}
	}
}
