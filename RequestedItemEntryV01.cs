using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AD7 RID: 2775
	public class RequestedItemEntryV01 : PersistedDataSet
	{
		// Token: 0x0600E4D3 RID: 58579 RVA: 0x003C0328 File Offset: 0x003BE528
		// Note: this type is marked as 'beforefieldinit'.
		static RequestedItemEntryV01()
		{
			Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "RequestedItemEntryV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr);
			RequestedItemEntryV01.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr, "ID");
			RequestedItemEntryV01.NativeFieldInfoPtr_NonIdentReward = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr, "NonIdentReward");
			RequestedItemEntryV01.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr, "Count");
			RequestedItemEntryV01.NativeFieldInfoPtr_Progress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr, "Progress");
			RequestedItemEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr, 100690769);
			RequestedItemEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr, 100690770);
			RequestedItemEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr, 100690771);
			RequestedItemEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr, 100690772);
			RequestedItemEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr, 100690773);
			RequestedItemEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RequestedItemEntryV01_RequestedItemEntryV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr, 100690774);
		}

		// Token: 0x17004940 RID: 18752
		// (get) Token: 0x0600E4D4 RID: 58580 RVA: 0x003C0420 File Offset: 0x003BE620
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286964, XrefRangeEnd = 286966, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RequestedItemEntryV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004941 RID: 18753
		// (get) Token: 0x0600E4D5 RID: 58581 RVA: 0x003C0464 File Offset: 0x003BE664
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RequestedItemEntryV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E4D6 RID: 58582 RVA: 0x003C04AC File Offset: 0x003BE6AC
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RequestedItemEntryV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RequestedItemEntryV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestedItemEntryV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4D7 RID: 58583 RVA: 0x003C04E8 File Offset: 0x003BE6E8
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RequestedItemEntryV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4D8 RID: 58584 RVA: 0x003C0538 File Offset: 0x003BE738
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RequestedItemEntryV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4D9 RID: 58585 RVA: 0x003C0588 File Offset: 0x003BE788
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(RequestedItemEntryV01 expected, RequestedItemEntryV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RequestedItemEntryV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RequestedItemEntryV01_RequestedItemEntryV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4DA RID: 58586 RVA: 0x0007B2CE File Offset: 0x000794CE
		public RequestedItemEntryV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700493C RID: 18748
		// (get) Token: 0x0600E4DB RID: 58587 RVA: 0x003C05D0 File Offset: 0x003BE7D0
		// (set) Token: 0x0600E4DC RID: 58588 RVA: 0x0007B2D7 File Offset: 0x000794D7
		public unsafe int ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestedItemEntryV01.NativeFieldInfoPtr_ID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestedItemEntryV01.NativeFieldInfoPtr_ID)) = value;
			}
		}

		// Token: 0x1700493D RID: 18749
		// (get) Token: 0x0600E4DD RID: 58589 RVA: 0x003C05F8 File Offset: 0x003BE7F8
		// (set) Token: 0x0600E4DE RID: 58590 RVA: 0x0007B2F2 File Offset: 0x000794F2
		public unsafe int NonIdentReward
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestedItemEntryV01.NativeFieldInfoPtr_NonIdentReward);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestedItemEntryV01.NativeFieldInfoPtr_NonIdentReward)) = value;
			}
		}

		// Token: 0x1700493E RID: 18750
		// (get) Token: 0x0600E4DF RID: 58591 RVA: 0x003C0620 File Offset: 0x003BE820
		// (set) Token: 0x0600E4E0 RID: 58592 RVA: 0x0007B30D File Offset: 0x0007950D
		public unsafe int Count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestedItemEntryV01.NativeFieldInfoPtr_Count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestedItemEntryV01.NativeFieldInfoPtr_Count)) = value;
			}
		}

		// Token: 0x1700493F RID: 18751
		// (get) Token: 0x0600E4E1 RID: 58593 RVA: 0x003C0648 File Offset: 0x003BE848
		// (set) Token: 0x0600E4E2 RID: 58594 RVA: 0x0007B328 File Offset: 0x00079528
		public unsafe int Progress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestedItemEntryV01.NativeFieldInfoPtr_Progress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RequestedItemEntryV01.NativeFieldInfoPtr_Progress)) = value;
			}
		}

		// Token: 0x040094A8 RID: 38056
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x040094A9 RID: 38057
		private static readonly IntPtr NativeFieldInfoPtr_NonIdentReward;

		// Token: 0x040094AA RID: 38058
		private static readonly IntPtr NativeFieldInfoPtr_Count;

		// Token: 0x040094AB RID: 38059
		private static readonly IntPtr NativeFieldInfoPtr_Progress;

		// Token: 0x040094AC RID: 38060
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040094AD RID: 38061
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040094AE RID: 38062
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040094AF RID: 38063
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040094B0 RID: 38064
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040094B1 RID: 38065
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RequestedItemEntryV01_RequestedItemEntryV01_0;
	}
}
