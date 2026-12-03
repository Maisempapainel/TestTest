using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A99 RID: 2713
	public class GordoV01 : PersistedDataSet
	{
		// Token: 0x0600DE16 RID: 56854 RVA: 0x003AB6EC File Offset: 0x003A98EC
		// Note: this type is marked as 'beforefieldinit'.
		static GordoV01()
		{
			Il2CppClassPointerStore<GordoV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GordoV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GordoV01>.NativeClassPtr);
			GordoV01.NativeFieldInfoPtr_EatenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, "EatenCount");
			GordoV01.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, "Fashions");
			GordoV01.NativeFieldInfoPtr_Seen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, "Seen");
			GordoV01.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, "Pos");
			GordoV01.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, "Rot");
			GordoV01.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, "TypeId");
			GordoV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, 100689850);
			GordoV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, 100689851);
			GordoV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, 100689852);
			GordoV01.NativeMethodInfoPtr_Load_Public_Static_GordoV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, 100689853);
			GordoV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, 100689854);
			GordoV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GordoV01_GordoV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, 100689855);
			GordoV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, 100689856);
		}

		// Token: 0x170046B6 RID: 18102
		// (get) Token: 0x0600DE17 RID: 56855 RVA: 0x003AB820 File Offset: 0x003A9A20
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268404, XrefRangeEnd = 268406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GordoV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170046B7 RID: 18103
		// (get) Token: 0x0600DE18 RID: 56856 RVA: 0x003AB864 File Offset: 0x003A9A64
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GordoV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DE19 RID: 56857 RVA: 0x003AB8AC File Offset: 0x003A9AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268406, XrefRangeEnd = 268434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GordoV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE1A RID: 56858 RVA: 0x003AB8FC File Offset: 0x003A9AFC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 268445, RefRangeEnd = 268454, XrefRangeStart = 268434, XrefRangeEnd = 268445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static GordoV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoV01.NativeMethodInfoPtr_Load_Public_Static_GordoV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GordoV01>(intPtr3) : null;
		}

		// Token: 0x0600DE1B RID: 56859 RVA: 0x003AB940 File Offset: 0x003A9B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 268454, XrefRangeEnd = 268475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GordoV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE1C RID: 56860 RVA: 0x003AB990 File Offset: 0x003A9B90
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 268481, RefRangeEnd = 268490, XrefRangeStart = 268475, XrefRangeEnd = 268481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GordoV01 expected, GordoV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GordoV01_GordoV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE1D RID: 56861 RVA: 0x003AB9D8 File Offset: 0x003A9BD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 268498, RefRangeEnd = 268499, XrefRangeStart = 268490, XrefRangeEnd = 268498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GordoV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GordoV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE1E RID: 56862 RVA: 0x00076FEC File Offset: 0x000751EC
		public GordoV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046B0 RID: 18096
		// (get) Token: 0x0600DE1F RID: 56863 RVA: 0x003ABA14 File Offset: 0x003A9C14
		// (set) Token: 0x0600DE20 RID: 56864 RVA: 0x00076FF5 File Offset: 0x000751F5
		public unsafe int EatenCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_EatenCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_EatenCount)) = value;
			}
		}

		// Token: 0x170046B1 RID: 18097
		// (get) Token: 0x0600DE21 RID: 56865 RVA: 0x003ABA3C File Offset: 0x003A9C3C
		// (set) Token: 0x0600DE22 RID: 56866 RVA: 0x00077010 File Offset: 0x00075210
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046B2 RID: 18098
		// (get) Token: 0x0600DE23 RID: 56867 RVA: 0x003ABA6C File Offset: 0x003A9C6C
		// (set) Token: 0x0600DE24 RID: 56868 RVA: 0x0007702F File Offset: 0x0007522F
		public unsafe bool Seen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_Seen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_Seen)) = value;
			}
		}

		// Token: 0x170046B3 RID: 18099
		// (get) Token: 0x0600DE25 RID: 56869 RVA: 0x003ABA94 File Offset: 0x003A9C94
		// (set) Token: 0x0600DE26 RID: 56870 RVA: 0x0007704A File Offset: 0x0007524A
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046B4 RID: 18100
		// (get) Token: 0x0600DE27 RID: 56871 RVA: 0x003ABAC4 File Offset: 0x003A9CC4
		// (set) Token: 0x0600DE28 RID: 56872 RVA: 0x00077069 File Offset: 0x00075269
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046B5 RID: 18101
		// (get) Token: 0x0600DE29 RID: 56873 RVA: 0x003ABAF4 File Offset: 0x003A9CF4
		// (set) Token: 0x0600DE2A RID: 56874 RVA: 0x00077088 File Offset: 0x00075288
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GordoV01.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x04009091 RID: 37009
		private static readonly IntPtr NativeFieldInfoPtr_EatenCount;

		// Token: 0x04009092 RID: 37010
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x04009093 RID: 37011
		private static readonly IntPtr NativeFieldInfoPtr_Seen;

		// Token: 0x04009094 RID: 37012
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x04009095 RID: 37013
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x04009096 RID: 37014
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04009097 RID: 37015
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009098 RID: 37016
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009099 RID: 37017
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400909A RID: 37018
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_GordoV01_BinaryReader_0;

		// Token: 0x0400909B RID: 37019
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400909C RID: 37020
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GordoV01_GordoV01_0;

		// Token: 0x0400909D RID: 37021
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200169A RID: 5786
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.GordoV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017FB3 RID: 98227 RVA: 0x005A5420 File Offset: 0x005A3620
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GordoV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GordoV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GordoV01.__c>.NativeClassPtr);
				GordoV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoV01.__c>.NativeClassPtr, "<>9");
				GordoV01.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoV01.__c>.NativeClassPtr, "<>9__10_0");
				GordoV01.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GordoV01.__c>.NativeClassPtr, "<>9__12_0");
				GordoV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoV01.__c>.NativeClassPtr, 100689858);
				GordoV01.__c.NativeMethodInfoPtr__LoadData_b__10_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoV01.__c>.NativeClassPtr, 100689859);
				GordoV01.__c.NativeMethodInfoPtr__WriteData_b__12_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GordoV01.__c>.NativeClassPtr, 100689860);
			}

			// Token: 0x06017FB4 RID: 98228 RVA: 0x005A54C4 File Offset: 0x005A36C4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GordoV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FB5 RID: 98229 RVA: 0x005A5500 File Offset: 0x005A3700
			[CallerCount(0)]
			public unsafe int _LoadData_b__10_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoV01.__c.NativeMethodInfoPtr__LoadData_b__10_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017FB6 RID: 98230 RVA: 0x005A554C File Offset: 0x005A374C
			[CallerCount(0)]
			public unsafe int _WriteData_b__12_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GordoV01.__c.NativeMethodInfoPtr__WriteData_b__12_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017FB7 RID: 98231 RVA: 0x000CADE0 File Offset: 0x000C8FE0
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AF9 RID: 31481
			// (get) Token: 0x06017FB8 RID: 98232 RVA: 0x005A5598 File Offset: 0x005A3798
			// (set) Token: 0x06017FB9 RID: 98233 RVA: 0x000CADE9 File Offset: 0x000C8FE9
			public unsafe static GordoV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GordoV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GordoV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GordoV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AFA RID: 31482
			// (get) Token: 0x06017FBA RID: 98234 RVA: 0x005A55C0 File Offset: 0x005A37C0
			// (set) Token: 0x06017FBB RID: 98235 RVA: 0x000CADFB File Offset: 0x000C8FFB
			public unsafe static Func<int, int> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GordoV01.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GordoV01.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AFB RID: 31483
			// (get) Token: 0x06017FBC RID: 98236 RVA: 0x005A55E8 File Offset: 0x005A37E8
			// (set) Token: 0x06017FBD RID: 98237 RVA: 0x000CAE0D File Offset: 0x000C900D
			public unsafe static Func<int, int> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GordoV01.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GordoV01.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F849 RID: 63561
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F84A RID: 63562
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400F84B RID: 63563
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400F84C RID: 63564
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F84D RID: 63565
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__10_0_Internal_Int32_Int32_0;

			// Token: 0x0400F84E RID: 63566
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_0_Internal_Int32_Int32_0;
		}
	}
}
