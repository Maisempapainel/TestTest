using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AD8 RID: 2776
	public class ResearchDroneV01 : PersistedDataSet
	{
		// Token: 0x0600E4E3 RID: 58595 RVA: 0x003C0670 File Offset: 0x003BE870
		// Note: this type is marked as 'beforefieldinit'.
		static ResearchDroneV01()
		{
			Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ResearchDroneV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr);
			ResearchDroneV01.NativeFieldInfoPtr_ResearchDroneId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr, "ResearchDroneId");
			ResearchDroneV01.NativeFieldInfoPtr_Read = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr, "Read");
			ResearchDroneV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr, 100690775);
			ResearchDroneV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr, 100690776);
			ResearchDroneV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr, 100690777);
			ResearchDroneV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr, 100690778);
			ResearchDroneV01.NativeMethodInfoPtr_Load_Public_Static_ResearchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr, 100690779);
			ResearchDroneV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ResearchDroneV01_ResearchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr, 100690780);
			ResearchDroneV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr, 100690781);
		}

		// Token: 0x17004944 RID: 18756
		// (get) Token: 0x0600E4E4 RID: 58596 RVA: 0x003C0754 File Offset: 0x003BE954
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286966, XrefRangeEnd = 286968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResearchDroneV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004945 RID: 18757
		// (get) Token: 0x0600E4E5 RID: 58597 RVA: 0x003C0798 File Offset: 0x003BE998
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResearchDroneV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E4E6 RID: 58598 RVA: 0x003C07E0 File Offset: 0x003BE9E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286968, XrefRangeEnd = 286970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResearchDroneV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4E7 RID: 58599 RVA: 0x003C0830 File Offset: 0x003BEA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286970, XrefRangeEnd = 286971, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResearchDroneV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4E8 RID: 58600 RVA: 0x003C0880 File Offset: 0x003BEA80
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 286976, RefRangeEnd = 286985, XrefRangeStart = 286971, XrefRangeEnd = 286976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ResearchDroneV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneV01.NativeMethodInfoPtr_Load_Public_Static_ResearchDroneV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResearchDroneV01>(intPtr3) : null;
		}

		// Token: 0x0600E4E9 RID: 58601 RVA: 0x003C08C4 File Offset: 0x003BEAC4
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ResearchDroneV01 droneExpected, ResearchDroneV01 droneActual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneExpected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneActual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ResearchDroneV01_ResearchDroneV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4EA RID: 58602 RVA: 0x003C090C File Offset: 0x003BEB0C
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResearchDroneV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4EB RID: 58603 RVA: 0x0007B343 File Offset: 0x00079543
		public ResearchDroneV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004942 RID: 18754
		// (get) Token: 0x0600E4EC RID: 58604 RVA: 0x003C0948 File Offset: 0x003BEB48
		// (set) Token: 0x0600E4ED RID: 58605 RVA: 0x0007B34C File Offset: 0x0007954C
		public unsafe string ResearchDroneId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneV01.NativeFieldInfoPtr_ResearchDroneId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneV01.NativeFieldInfoPtr_ResearchDroneId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004943 RID: 18755
		// (get) Token: 0x0600E4EE RID: 58606 RVA: 0x003C0970 File Offset: 0x003BEB70
		// (set) Token: 0x0600E4EF RID: 58607 RVA: 0x0007B36B File Offset: 0x0007956B
		public unsafe bool Read
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneV01.NativeFieldInfoPtr_Read);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneV01.NativeFieldInfoPtr_Read)) = value;
			}
		}

		// Token: 0x040094B2 RID: 38066
		private static readonly IntPtr NativeFieldInfoPtr_ResearchDroneId;

		// Token: 0x040094B3 RID: 38067
		private static readonly IntPtr NativeFieldInfoPtr_Read;

		// Token: 0x040094B4 RID: 38068
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040094B5 RID: 38069
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040094B6 RID: 38070
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040094B7 RID: 38071
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040094B8 RID: 38072
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_ResearchDroneV01_BinaryReader_0;

		// Token: 0x040094B9 RID: 38073
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ResearchDroneV01_ResearchDroneV01_0;

		// Token: 0x040094BA RID: 38074
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
