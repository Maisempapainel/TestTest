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
	// Token: 0x02000AEF RID: 2799
	public class TreasurePodV01 : PersistedDataSet
	{
		// Token: 0x0600E62E RID: 58926 RVA: 0x003C5404 File Offset: 0x003C3604
		// Note: this type is marked as 'beforefieldinit'.
		static TreasurePodV01()
		{
			Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "TreasurePodV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr);
			TreasurePodV01.NativeFieldInfoPtr_State = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr, "State");
			TreasurePodV01.NativeFieldInfoPtr_SpawnQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr, "SpawnQueue");
			TreasurePodV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr, 100690967);
			TreasurePodV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr, 100690968);
			TreasurePodV01.NativeMethodInfoPtr_Load_Public_Static_TreasurePodV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr, 100690969);
			TreasurePodV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr, 100690970);
			TreasurePodV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr, 100690971);
			TreasurePodV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_TreasurePodV01_TreasurePodV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr, 100690972);
			TreasurePodV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr, 100690973);
		}

		// Token: 0x170049B0 RID: 18864
		// (get) Token: 0x0600E62F RID: 58927 RVA: 0x003C54E8 File Offset: 0x003C36E8
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288256, XrefRangeEnd = 288258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreasurePodV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049B1 RID: 18865
		// (get) Token: 0x0600E630 RID: 58928 RVA: 0x003C552C File Offset: 0x003C372C
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreasurePodV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E631 RID: 58929 RVA: 0x003C5574 File Offset: 0x003C3774
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 288270, RefRangeEnd = 288279, XrefRangeStart = 288258, XrefRangeEnd = 288270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TreasurePodV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodV01.NativeMethodInfoPtr_Load_Public_Static_TreasurePodV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TreasurePodV01>(intPtr3) : null;
		}

		// Token: 0x0600E632 RID: 58930 RVA: 0x003C55B8 File Offset: 0x003C37B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288279, XrefRangeEnd = 288298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreasurePodV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E633 RID: 58931 RVA: 0x003C5608 File Offset: 0x003C3808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288298, XrefRangeEnd = 288318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TreasurePodV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E634 RID: 58932 RVA: 0x003C5658 File Offset: 0x003C3858
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 288324, RefRangeEnd = 288329, XrefRangeStart = 288318, XrefRangeEnd = 288324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(TreasurePodV01 expected, TreasurePodV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_TreasurePodV01_TreasurePodV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E635 RID: 58933 RVA: 0x003C56A0 File Offset: 0x003C38A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 288337, RefRangeEnd = 288338, XrefRangeStart = 288329, XrefRangeEnd = 288337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TreasurePodV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E636 RID: 58934 RVA: 0x0007BB2B File Offset: 0x00079D2B
		public TreasurePodV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049AE RID: 18862
		// (get) Token: 0x0600E637 RID: 58935 RVA: 0x003C56DC File Offset: 0x003C38DC
		// (set) Token: 0x0600E638 RID: 58936 RVA: 0x0007BB34 File Offset: 0x00079D34
		public unsafe TreasurePod.State State
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodV01.NativeFieldInfoPtr_State);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodV01.NativeFieldInfoPtr_State)) = value;
			}
		}

		// Token: 0x170049AF RID: 18863
		// (get) Token: 0x0600E639 RID: 58937 RVA: 0x003C5704 File Offset: 0x003C3904
		// (set) Token: 0x0600E63A RID: 58938 RVA: 0x0007BB4F File Offset: 0x00079D4F
		public unsafe List<int> SpawnQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodV01.NativeFieldInfoPtr_SpawnQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodV01.NativeFieldInfoPtr_SpawnQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009591 RID: 38289
		private static readonly IntPtr NativeFieldInfoPtr_State;

		// Token: 0x04009592 RID: 38290
		private static readonly IntPtr NativeFieldInfoPtr_SpawnQueue;

		// Token: 0x04009593 RID: 38291
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009594 RID: 38292
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009595 RID: 38293
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_TreasurePodV01_BinaryReader_0;

		// Token: 0x04009596 RID: 38294
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009597 RID: 38295
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009598 RID: 38296
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_TreasurePodV01_TreasurePodV01_0;

		// Token: 0x04009599 RID: 38297
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016FC RID: 5884
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.TreasurePodV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018510 RID: 99600 RVA: 0x005B6718 File Offset: 0x005B4918
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<TreasurePodV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreasurePodV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreasurePodV01.__c>.NativeClassPtr);
				TreasurePodV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodV01.__c>.NativeClassPtr, "<>9");
				TreasurePodV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodV01.__c>.NativeClassPtr, "<>9__7_0");
				TreasurePodV01.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodV01.__c>.NativeClassPtr, "<>9__8_0");
				TreasurePodV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodV01.__c>.NativeClassPtr, 100690975);
				TreasurePodV01.__c.NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodV01.__c>.NativeClassPtr, 100690976);
				TreasurePodV01.__c.NativeMethodInfoPtr__LoadData_b__8_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodV01.__c>.NativeClassPtr, 100690977);
			}

			// Token: 0x06018511 RID: 99601 RVA: 0x005B67BC File Offset: 0x005B49BC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreasurePodV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018512 RID: 99602 RVA: 0x005B67F8 File Offset: 0x005B49F8
			[CallerCount(0)]
			public unsafe int _WriteData_b__7_0(int id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodV01.__c.NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018513 RID: 99603 RVA: 0x005B6844 File Offset: 0x005B4A44
			[CallerCount(0)]
			public unsafe int _LoadData_b__8_0(int id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodV01.__c.NativeMethodInfoPtr__LoadData_b__8_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018514 RID: 99604 RVA: 0x000CCE19 File Offset: 0x000CB019
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C83 RID: 31875
			// (get) Token: 0x06018515 RID: 99605 RVA: 0x005B6890 File Offset: 0x005B4A90
			// (set) Token: 0x06018516 RID: 99606 RVA: 0x000CCE22 File Offset: 0x000CB022
			public unsafe static TreasurePodV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TreasurePodV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TreasurePodV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TreasurePodV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C84 RID: 31876
			// (get) Token: 0x06018517 RID: 99607 RVA: 0x005B68B8 File Offset: 0x005B4AB8
			// (set) Token: 0x06018518 RID: 99608 RVA: 0x000CCE34 File Offset: 0x000CB034
			public unsafe static Func<int, int> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TreasurePodV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TreasurePodV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C85 RID: 31877
			// (get) Token: 0x06018519 RID: 99609 RVA: 0x005B68E0 File Offset: 0x005B4AE0
			// (set) Token: 0x0601851A RID: 99610 RVA: 0x000CCE46 File Offset: 0x000CB046
			public unsafe static Func<int, int> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(TreasurePodV01.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(TreasurePodV01.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB92 RID: 64402
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB93 RID: 64403
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400FB94 RID: 64404
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x0400FB95 RID: 64405
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB96 RID: 64406
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0;

			// Token: 0x0400FB97 RID: 64407
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__8_0_Internal_Int32_Int32_0;
		}
	}
}
