using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ACE RID: 2766
	public class RadiantShuffleBagV01 : PersistedDataSet
	{
		// Token: 0x0600E421 RID: 58401 RVA: 0x003BDDE0 File Offset: 0x003BBFE0
		// Note: this type is marked as 'beforefieldinit'.
		static RadiantShuffleBagV01()
		{
			Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "RadiantShuffleBagV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr);
			RadiantShuffleBagV01.NativeFieldInfoPtr_CurrentIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr, "CurrentIndex");
			RadiantShuffleBagV01.NativeFieldInfoPtr_RadiantSpawnIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr, "RadiantSpawnIndex");
			RadiantShuffleBagV01.NativeFieldInfoPtr_Size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr, "Size");
			RadiantShuffleBagV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr, 100690590);
			RadiantShuffleBagV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr, 100690591);
			RadiantShuffleBagV01.NativeMethodInfoPtr_Load_Public_Static_RadiantShuffleBagV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr, 100690592);
			RadiantShuffleBagV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantShuffleBagV01_RadiantShuffleBagV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr, 100690593);
			RadiantShuffleBagV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr, 100690594);
		}

		// Token: 0x0600E422 RID: 58402 RVA: 0x003BDEB0 File Offset: 0x003BC0B0
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantShuffleBagV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E423 RID: 58403 RVA: 0x003BDF00 File Offset: 0x003BC100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantShuffleBagV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E424 RID: 58404 RVA: 0x003BDF50 File Offset: 0x003BC150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284685, XrefRangeEnd = 284690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RadiantShuffleBagV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantShuffleBagV01.NativeMethodInfoPtr_Load_Public_Static_RadiantShuffleBagV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadiantShuffleBagV01>(intPtr3) : null;
		}

		// Token: 0x0600E425 RID: 58405 RVA: 0x003BDF94 File Offset: 0x003BC194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 284690, XrefRangeEnd = 284694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(RadiantShuffleBagV01 expected, RadiantShuffleBagV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantShuffleBagV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantShuffleBagV01_RadiantShuffleBagV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E426 RID: 58406 RVA: 0x003BDFDC File Offset: 0x003BC1DC
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantShuffleBagV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantShuffleBagV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantShuffleBagV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E427 RID: 58407 RVA: 0x0007AD0C File Offset: 0x00078F0C
		public RadiantShuffleBagV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170048FF RID: 18687
		// (get) Token: 0x0600E428 RID: 58408 RVA: 0x003BE018 File Offset: 0x003BC218
		// (set) Token: 0x0600E429 RID: 58409 RVA: 0x0007AD15 File Offset: 0x00078F15
		public unsafe int CurrentIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantShuffleBagV01.NativeFieldInfoPtr_CurrentIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantShuffleBagV01.NativeFieldInfoPtr_CurrentIndex)) = value;
			}
		}

		// Token: 0x17004900 RID: 18688
		// (get) Token: 0x0600E42A RID: 58410 RVA: 0x003BE040 File Offset: 0x003BC240
		// (set) Token: 0x0600E42B RID: 58411 RVA: 0x0007AD30 File Offset: 0x00078F30
		public unsafe int RadiantSpawnIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantShuffleBagV01.NativeFieldInfoPtr_RadiantSpawnIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantShuffleBagV01.NativeFieldInfoPtr_RadiantSpawnIndex)) = value;
			}
		}

		// Token: 0x17004901 RID: 18689
		// (get) Token: 0x0600E42C RID: 58412 RVA: 0x003BE068 File Offset: 0x003BC268
		// (set) Token: 0x0600E42D RID: 58413 RVA: 0x0007AD4B File Offset: 0x00078F4B
		public unsafe int Size
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantShuffleBagV01.NativeFieldInfoPtr_Size);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantShuffleBagV01.NativeFieldInfoPtr_Size)) = value;
			}
		}

		// Token: 0x04009437 RID: 37943
		private static readonly IntPtr NativeFieldInfoPtr_CurrentIndex;

		// Token: 0x04009438 RID: 37944
		private static readonly IntPtr NativeFieldInfoPtr_RadiantSpawnIndex;

		// Token: 0x04009439 RID: 37945
		private static readonly IntPtr NativeFieldInfoPtr_Size;

		// Token: 0x0400943A RID: 37946
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400943B RID: 37947
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400943C RID: 37948
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_RadiantShuffleBagV01_BinaryReader_0;

		// Token: 0x0400943D RID: 37949
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantShuffleBagV01_RadiantShuffleBagV01_0;

		// Token: 0x0400943E RID: 37950
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
