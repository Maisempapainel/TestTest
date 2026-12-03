using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A87 RID: 2695
	public class GadgetPortableSlimeBaitV01 : PersistedDataSet
	{
		// Token: 0x0600DAEF RID: 56047 RVA: 0x003A2194 File Offset: 0x003A0394
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetPortableSlimeBaitV01()
		{
			Il2CppClassPointerStore<GadgetPortableSlimeBaitV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "GadgetPortableSlimeBaitV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetPortableSlimeBaitV01>.NativeClassPtr);
			GadgetPortableSlimeBaitV01.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPortableSlimeBaitV01>.NativeClassPtr, "ID");
			GadgetPortableSlimeBaitV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitV01>.NativeClassPtr, 100689646);
			GadgetPortableSlimeBaitV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitV01>.NativeClassPtr, 100689647);
			GadgetPortableSlimeBaitV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitV01>.NativeClassPtr, 100689648);
			GadgetPortableSlimeBaitV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitV01>.NativeClassPtr, 100689649);
			GadgetPortableSlimeBaitV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GadgetPortableSlimeBaitV01_GadgetPortableSlimeBaitV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitV01>.NativeClassPtr, 100689650);
			GadgetPortableSlimeBaitV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitV01>.NativeClassPtr, 100689651);
		}

		// Token: 0x17004565 RID: 17765
		// (get) Token: 0x0600DAF0 RID: 56048 RVA: 0x003A2250 File Offset: 0x003A0450
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263548, XrefRangeEnd = 263550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetPortableSlimeBaitV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004566 RID: 17766
		// (get) Token: 0x0600DAF1 RID: 56049 RVA: 0x003A2294 File Offset: 0x003A0494
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetPortableSlimeBaitV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DAF2 RID: 56050 RVA: 0x003A22DC File Offset: 0x003A04DC
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetPortableSlimeBaitV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAF3 RID: 56051 RVA: 0x003A232C File Offset: 0x003A052C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetPortableSlimeBaitV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAF4 RID: 56052 RVA: 0x003A237C File Offset: 0x003A057C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263550, XrefRangeEnd = 263551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(GadgetPortableSlimeBaitV01 expected, GadgetPortableSlimeBaitV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPortableSlimeBaitV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GadgetPortableSlimeBaitV01_GadgetPortableSlimeBaitV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAF5 RID: 56053 RVA: 0x003A23C4 File Offset: 0x003A05C4
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetPortableSlimeBaitV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetPortableSlimeBaitV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPortableSlimeBaitV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAF6 RID: 56054 RVA: 0x00074D12 File Offset: 0x00072F12
		public GadgetPortableSlimeBaitV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004564 RID: 17764
		// (get) Token: 0x0600DAF7 RID: 56055 RVA: 0x003A2400 File Offset: 0x003A0600
		// (set) Token: 0x0600DAF8 RID: 56056 RVA: 0x00074D1B File Offset: 0x00072F1B
		public unsafe int ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPortableSlimeBaitV01.NativeFieldInfoPtr_ID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPortableSlimeBaitV01.NativeFieldInfoPtr_ID)) = value;
			}
		}

		// Token: 0x04008EAE RID: 36526
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x04008EAF RID: 36527
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008EB0 RID: 36528
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008EB1 RID: 36529
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008EB2 RID: 36530
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008EB3 RID: 36531
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_GadgetPortableSlimeBaitV01_GadgetPortableSlimeBaitV01_0;

		// Token: 0x04008EB4 RID: 36532
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
