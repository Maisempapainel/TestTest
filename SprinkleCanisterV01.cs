using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AE8 RID: 2792
	public class SprinkleCanisterV01 : PersistedDataSet
	{
		// Token: 0x0600E5AF RID: 58799 RVA: 0x003C3890 File Offset: 0x003C1A90
		// Note: this type is marked as 'beforefieldinit'.
		static SprinkleCanisterV01()
		{
			Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "SprinkleCanisterV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr);
			SprinkleCanisterV01.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, "Id");
			SprinkleCanisterV01.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, "Ammo");
			SprinkleCanisterV01.NativeFieldInfoPtr_LastUpdatedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, "LastUpdatedTime");
			SprinkleCanisterV01.NativeFieldInfoPtr_CurrentRate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, "CurrentRate");
			SprinkleCanisterV01.NativeFieldInfoPtr_AccumulatedSprinkles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, "AccumulatedSprinkles");
			SprinkleCanisterV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, 100690912);
			SprinkleCanisterV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, 100690913);
			SprinkleCanisterV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, 100690914);
			SprinkleCanisterV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, 100690915);
			SprinkleCanisterV01.NativeMethodInfoPtr_Load_Public_Static_SprinkleCanisterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, 100690916);
			SprinkleCanisterV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SprinkleCanisterV01_SprinkleCanisterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, 100690917);
			SprinkleCanisterV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr, 100690918);
		}

		// Token: 0x17004986 RID: 18822
		// (get) Token: 0x0600E5B0 RID: 58800 RVA: 0x003C39B0 File Offset: 0x003C1BB0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287912, XrefRangeEnd = 287914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SprinkleCanisterV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004987 RID: 18823
		// (get) Token: 0x0600E5B1 RID: 58801 RVA: 0x003C39F4 File Offset: 0x003C1BF4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SprinkleCanisterV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E5B2 RID: 58802 RVA: 0x003C3A3C File Offset: 0x003C1C3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287914, XrefRangeEnd = 287919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SprinkleCanisterV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5B3 RID: 58803 RVA: 0x003C3A8C File Offset: 0x003C1C8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287919, XrefRangeEnd = 287923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SprinkleCanisterV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5B4 RID: 58804 RVA: 0x003C3ADC File Offset: 0x003C1CDC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 287935, RefRangeEnd = 287939, XrefRangeStart = 287923, XrefRangeEnd = 287935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SprinkleCanisterV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterV01.NativeMethodInfoPtr_Load_Public_Static_SprinkleCanisterV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SprinkleCanisterV01>(intPtr3) : null;
		}

		// Token: 0x0600E5B5 RID: 58805 RVA: 0x003C3B20 File Offset: 0x003C1D20
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(SprinkleCanisterV01 expectedData, SprinkleCanisterV01 actualSprinkleCanister)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expectedData);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actualSprinkleCanister);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SprinkleCanisterV01_SprinkleCanisterV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5B6 RID: 58806 RVA: 0x003C3B68 File Offset: 0x003C1D68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 287947, RefRangeEnd = 287948, XrefRangeStart = 287939, XrefRangeEnd = 287947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SprinkleCanisterV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SprinkleCanisterV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SprinkleCanisterV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5B7 RID: 58807 RVA: 0x0007B76F File Offset: 0x0007996F
		public SprinkleCanisterV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004981 RID: 18817
		// (get) Token: 0x0600E5B8 RID: 58808 RVA: 0x003C3BA4 File Offset: 0x003C1DA4
		// (set) Token: 0x0600E5B9 RID: 58809 RVA: 0x0007B778 File Offset: 0x00079978
		public unsafe string Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterV01.NativeFieldInfoPtr_Id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterV01.NativeFieldInfoPtr_Id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004982 RID: 18818
		// (get) Token: 0x0600E5BA RID: 58810 RVA: 0x003C3BCC File Offset: 0x003C1DCC
		// (set) Token: 0x0600E5BB RID: 58811 RVA: 0x0007B797 File Offset: 0x00079997
		public unsafe List<AmmoDataV02> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterV01.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterV01.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004983 RID: 18819
		// (get) Token: 0x0600E5BC RID: 58812 RVA: 0x003C3BFC File Offset: 0x003C1DFC
		// (set) Token: 0x0600E5BD RID: 58813 RVA: 0x0007B7B6 File Offset: 0x000799B6
		public unsafe double LastUpdatedTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterV01.NativeFieldInfoPtr_LastUpdatedTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterV01.NativeFieldInfoPtr_LastUpdatedTime)) = value;
			}
		}

		// Token: 0x17004984 RID: 18820
		// (get) Token: 0x0600E5BE RID: 58814 RVA: 0x003C3C24 File Offset: 0x003C1E24
		// (set) Token: 0x0600E5BF RID: 58815 RVA: 0x0007B7D1 File Offset: 0x000799D1
		public unsafe double CurrentRate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterV01.NativeFieldInfoPtr_CurrentRate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterV01.NativeFieldInfoPtr_CurrentRate)) = value;
			}
		}

		// Token: 0x17004985 RID: 18821
		// (get) Token: 0x0600E5C0 RID: 58816 RVA: 0x003C3C4C File Offset: 0x003C1E4C
		// (set) Token: 0x0600E5C1 RID: 58817 RVA: 0x0007B7EC File Offset: 0x000799EC
		public unsafe double AccumulatedSprinkles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterV01.NativeFieldInfoPtr_AccumulatedSprinkles);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SprinkleCanisterV01.NativeFieldInfoPtr_AccumulatedSprinkles)) = value;
			}
		}

		// Token: 0x0400953F RID: 38207
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x04009540 RID: 38208
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x04009541 RID: 38209
		private static readonly IntPtr NativeFieldInfoPtr_LastUpdatedTime;

		// Token: 0x04009542 RID: 38210
		private static readonly IntPtr NativeFieldInfoPtr_CurrentRate;

		// Token: 0x04009543 RID: 38211
		private static readonly IntPtr NativeFieldInfoPtr_AccumulatedSprinkles;

		// Token: 0x04009544 RID: 38212
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009545 RID: 38213
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009546 RID: 38214
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009547 RID: 38215
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009548 RID: 38216
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_SprinkleCanisterV01_BinaryReader_0;

		// Token: 0x04009549 RID: 38217
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SprinkleCanisterV01_SprinkleCanisterV01_0;

		// Token: 0x0400954A RID: 38218
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
