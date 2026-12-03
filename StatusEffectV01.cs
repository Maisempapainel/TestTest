using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AEB RID: 2795
	public class StatusEffectV01 : PersistedDataSet
	{
		// Token: 0x0600E5DD RID: 58845 RVA: 0x003C42AC File Offset: 0x003C24AC
		// Note: this type is marked as 'beforefieldinit'.
		static StatusEffectV01()
		{
			Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "StatusEffectV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr);
			StatusEffectV01.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr, "ID");
			StatusEffectV01.NativeFieldInfoPtr_ExpirationTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr, "ExpirationTime");
			StatusEffectV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr, 100690932);
			StatusEffectV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr, 100690933);
			StatusEffectV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr, 100690934);
			StatusEffectV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr, 100690935);
			StatusEffectV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_StatusEffectV01_StatusEffectV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr, 100690936);
			StatusEffectV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr, 100690937);
		}

		// Token: 0x17004993 RID: 18835
		// (get) Token: 0x0600E5DE RID: 58846 RVA: 0x003C437C File Offset: 0x003C257C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287984, XrefRangeEnd = 287986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StatusEffectV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004994 RID: 18836
		// (get) Token: 0x0600E5DF RID: 58847 RVA: 0x003C43C0 File Offset: 0x003C25C0
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StatusEffectV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E5E0 RID: 58848 RVA: 0x003C4408 File Offset: 0x003C2608
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StatusEffectV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5E1 RID: 58849 RVA: 0x003C4458 File Offset: 0x003C2658
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), StatusEffectV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5E2 RID: 58850 RVA: 0x003C44A8 File Offset: 0x003C26A8
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(StatusEffectV01 expected, StatusEffectV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffectV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_StatusEffectV01_StatusEffectV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5E3 RID: 58851 RVA: 0x003C44F0 File Offset: 0x003C26F0
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StatusEffectV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StatusEffectV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StatusEffectV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5E4 RID: 58852 RVA: 0x0007B8A8 File Offset: 0x00079AA8
		public StatusEffectV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004991 RID: 18833
		// (get) Token: 0x0600E5E5 RID: 58853 RVA: 0x003C452C File Offset: 0x003C272C
		// (set) Token: 0x0600E5E6 RID: 58854 RVA: 0x0007B8B1 File Offset: 0x00079AB1
		public unsafe int ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectV01.NativeFieldInfoPtr_ID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectV01.NativeFieldInfoPtr_ID)) = value;
			}
		}

		// Token: 0x17004992 RID: 18834
		// (get) Token: 0x0600E5E7 RID: 58855 RVA: 0x003C4554 File Offset: 0x003C2754
		// (set) Token: 0x0600E5E8 RID: 58856 RVA: 0x0007B8CC File Offset: 0x00079ACC
		public unsafe double ExpirationTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectV01.NativeFieldInfoPtr_ExpirationTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StatusEffectV01.NativeFieldInfoPtr_ExpirationTime)) = value;
			}
		}

		// Token: 0x0400955D RID: 38237
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x0400955E RID: 38238
		private static readonly IntPtr NativeFieldInfoPtr_ExpirationTime;

		// Token: 0x0400955F RID: 38239
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009560 RID: 38240
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009561 RID: 38241
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009562 RID: 38242
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009563 RID: 38243
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_StatusEffectV01_StatusEffectV01_0;

		// Token: 0x04009564 RID: 38244
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
