using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AC4 RID: 2756
	public class PrismaActorDataV01 : PersistedDataSet
	{
		// Token: 0x0600E3A6 RID: 58278 RVA: 0x003BC2F0 File Offset: 0x003BA4F0
		// Note: this type is marked as 'beforefieldinit'.
		static PrismaActorDataV01()
		{
			Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PrismaActorDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr);
			PrismaActorDataV01.NativeFieldInfoPtr_UnstableBurstTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr, "UnstableBurstTime");
			PrismaActorDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr, 100690531);
			PrismaActorDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr, 100690532);
			PrismaActorDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr, 100690533);
			PrismaActorDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr, 100690534);
			PrismaActorDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaActorDataV01_PrismaActorDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr, 100690535);
			PrismaActorDataV01.NativeMethodInfoPtr_GetSample_Public_Static_PrismaActorDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr, 100690536);
			PrismaActorDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr, 100690537);
		}

		// Token: 0x170048D7 RID: 18647
		// (get) Token: 0x0600E3A7 RID: 58279 RVA: 0x003BC3C0 File Offset: 0x003BA5C0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284421, XrefRangeEnd = 284423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaActorDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170048D8 RID: 18648
		// (get) Token: 0x0600E3A8 RID: 58280 RVA: 0x003BC404 File Offset: 0x003BA604
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaActorDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E3A9 RID: 58281 RVA: 0x003BC44C File Offset: 0x003BA64C
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaActorDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3AA RID: 58282 RVA: 0x003BC49C File Offset: 0x003BA69C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284423, XrefRangeEnd = 284424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PrismaActorDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3AB RID: 58283 RVA: 0x003BC4EC File Offset: 0x003BA6EC
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PrismaActorDataV01 expected, PrismaActorDataV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaActorDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaActorDataV01_PrismaActorDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3AC RID: 58284 RVA: 0x003BC534 File Offset: 0x003BA734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284424, XrefRangeEnd = 284428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PrismaActorDataV01 GetSample()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaActorDataV01.NativeMethodInfoPtr_GetSample_Public_Static_PrismaActorDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PrismaActorDataV01>(intPtr3) : null;
		}

		// Token: 0x0600E3AD RID: 58285 RVA: 0x003BC568 File Offset: 0x003BA768
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 284429, RefRangeEnd = 284439, XrefRangeStart = 284428, XrefRangeEnd = 284429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PrismaActorDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PrismaActorDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PrismaActorDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E3AE RID: 58286 RVA: 0x0007A9D5 File Offset: 0x00078BD5
		public PrismaActorDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170048D6 RID: 18646
		// (get) Token: 0x0600E3AF RID: 58287 RVA: 0x003BC5A4 File Offset: 0x003BA7A4
		// (set) Token: 0x0600E3B0 RID: 58288 RVA: 0x0007A9DE File Offset: 0x00078BDE
		public unsafe double UnstableBurstTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaActorDataV01.NativeFieldInfoPtr_UnstableBurstTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PrismaActorDataV01.NativeFieldInfoPtr_UnstableBurstTime)) = value;
			}
		}

		// Token: 0x040093E5 RID: 37861
		private static readonly IntPtr NativeFieldInfoPtr_UnstableBurstTime;

		// Token: 0x040093E6 RID: 37862
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040093E7 RID: 37863
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040093E8 RID: 37864
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040093E9 RID: 37865
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040093EA RID: 37866
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PrismaActorDataV01_PrismaActorDataV01_0;

		// Token: 0x040093EB RID: 37867
		private static readonly IntPtr NativeMethodInfoPtr_GetSample_Public_Static_PrismaActorDataV01_0;

		// Token: 0x040093EC RID: 37868
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
