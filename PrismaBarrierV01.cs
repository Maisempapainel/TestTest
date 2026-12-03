using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AC5 RID: 2757
	public class PrismaBarrierV01 : PersistedDataSet
	{
		// Token: 0x0600E3B1 RID: 58289 RVA: 0x003BC5CC File Offset: 0x003BA7CC
		// Note: this type is marked as 'beforefieldinit'.
		static PrismaBarrierV01()
		{
			Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PrismaBarrierV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr);
			PrismaBarrierV01.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr, "Id");
			PrismaBarrierV01.NativeFieldInfoPtr_ActivationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr, "ActivationTime");
			PrismaBarrierV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr, 100690538);
			PrismaBarrierV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr, 100690539);
			PrismaBarrierV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr, 100690540);
			PrismaBarrierV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr, 100690541);
			PrismaBarrierV01.NativeMethodInfoPtr_Load_Public_Static_PrismaBarrierV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr, 100690542);
			PrismaBarrierV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaBarrierV01_PrismaBarrierV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr, 100690543);
			PrismaBarrierV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr, 100690544);
		}

		// Token: 0x170048DB RID: 18651
		// (get) Token: 0x0600E3B2 RID: 58290 RVA: 0x003BC6B0 File Offset: 0x003BA8B0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284439, XrefRangeEnd = 284441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaBarrierV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170048DC RID: 18652
		// (get) Token: 0x0600E3B3 RID: 58291 RVA: 0x003BC6F4 File Offset: 0x003BA8F4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaBarrierV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E3B4 RID: 58292 RVA: 0x003BC73C File Offset: 0x003BA93C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284441, XrefRangeEnd = 284442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaBarrierV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3B5 RID: 58293 RVA: 0x003BC78C File Offset: 0x003BA98C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284442, XrefRangeEnd = 284443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaBarrierV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3B6 RID: 58294 RVA: 0x003BC7DC File Offset: 0x003BA9DC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 284448, RefRangeEnd = 284453, XrefRangeStart = 284443, XrefRangeEnd = 284448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PrismaBarrierV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierV01.NativeMethodInfoPtr_Load_Public_Static_PrismaBarrierV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaBarrierV01>(intPtr3) : null;
		}

		// Token: 0x0600E3B7 RID: 58295 RVA: 0x003BC820 File Offset: 0x003BAA20
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PrismaBarrierV01 expected, PrismaBarrierV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaBarrierV01_PrismaBarrierV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3B8 RID: 58296 RVA: 0x003BC868 File Offset: 0x003BAA68
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrismaBarrierV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaBarrierV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaBarrierV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3B9 RID: 58297 RVA: 0x0007A9F9 File Offset: 0x00078BF9
		public PrismaBarrierV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170048D9 RID: 18649
		// (get) Token: 0x0600E3BA RID: 58298 RVA: 0x003BC8A4 File Offset: 0x003BAAA4
		// (set) Token: 0x0600E3BB RID: 58299 RVA: 0x0007AA02 File Offset: 0x00078C02
		public unsafe string Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaBarrierV01.NativeFieldInfoPtr_Id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaBarrierV01.NativeFieldInfoPtr_Id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170048DA RID: 18650
		// (get) Token: 0x0600E3BC RID: 58300 RVA: 0x003BC8CC File Offset: 0x003BAACC
		// (set) Token: 0x0600E3BD RID: 58301 RVA: 0x0007AA21 File Offset: 0x00078C21
		public unsafe double ActivationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaBarrierV01.NativeFieldInfoPtr_ActivationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaBarrierV01.NativeFieldInfoPtr_ActivationTime)) = value;
			}
		}

		// Token: 0x040093ED RID: 37869
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x040093EE RID: 37870
		private static readonly IntPtr NativeFieldInfoPtr_ActivationTime;

		// Token: 0x040093EF RID: 37871
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040093F0 RID: 37872
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040093F1 RID: 37873
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040093F2 RID: 37874
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040093F3 RID: 37875
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PrismaBarrierV01_BinaryReader_0;

		// Token: 0x040093F4 RID: 37876
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaBarrierV01_PrismaBarrierV01_0;

		// Token: 0x040093F5 RID: 37877
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
