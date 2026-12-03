using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Slime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AE7 RID: 2791
	public class SlimeEmotionDataV01 : PersistedDataSet
	{
		// Token: 0x0600E5A5 RID: 58789 RVA: 0x003C35F4 File Offset: 0x003C17F4
		// Note: this type is marked as 'beforefieldinit'.
		static SlimeEmotionDataV01()
		{
			Il2CppClassPointerStore<SlimeEmotionDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "SlimeEmotionDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SlimeEmotionDataV01>.NativeClassPtr);
			SlimeEmotionDataV01.NativeFieldInfoPtr_EmotionData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeEmotionDataV01>.NativeClassPtr, "EmotionData");
			SlimeEmotionDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeEmotionDataV01>.NativeClassPtr, 100690906);
			SlimeEmotionDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeEmotionDataV01>.NativeClassPtr, 100690907);
			SlimeEmotionDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeEmotionDataV01>.NativeClassPtr, 100690908);
			SlimeEmotionDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeEmotionDataV01>.NativeClassPtr, 100690909);
			SlimeEmotionDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SlimeEmotionDataV01_SlimeEmotionDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeEmotionDataV01>.NativeClassPtr, 100690910);
			SlimeEmotionDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeEmotionDataV01>.NativeClassPtr, 100690911);
		}

		// Token: 0x1700497F RID: 18815
		// (get) Token: 0x0600E5A6 RID: 58790 RVA: 0x003C36B0 File Offset: 0x003C18B0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287836, XrefRangeEnd = 287838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SlimeEmotionDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004980 RID: 18816
		// (get) Token: 0x0600E5A7 RID: 58791 RVA: 0x003C36F4 File Offset: 0x003C18F4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SlimeEmotionDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E5A8 RID: 58792 RVA: 0x003C373C File Offset: 0x003C193C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287838, XrefRangeEnd = 287848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SlimeEmotionDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5A9 RID: 58793 RVA: 0x003C378C File Offset: 0x003C198C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287848, XrefRangeEnd = 287868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SlimeEmotionDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5AA RID: 58794 RVA: 0x003C37DC File Offset: 0x003C19DC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 287881, RefRangeEnd = 287889, XrefRangeStart = 287868, XrefRangeEnd = 287881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(SlimeEmotionDataV01 expected, SlimeEmotionDataV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SlimeEmotionDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SlimeEmotionDataV01_SlimeEmotionDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5AB RID: 58795 RVA: 0x003C3824 File Offset: 0x003C1A24
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 287897, RefRangeEnd = 287912, XrefRangeStart = 287889, XrefRangeEnd = 287897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SlimeEmotionDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SlimeEmotionDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SlimeEmotionDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E5AC RID: 58796 RVA: 0x0007B747 File Offset: 0x00079947
		public SlimeEmotionDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700497E RID: 18814
		// (get) Token: 0x0600E5AD RID: 58797 RVA: 0x003C3860 File Offset: 0x003C1A60
		// (set) Token: 0x0600E5AE RID: 58798 RVA: 0x0007B750 File Offset: 0x00079950
		public unsafe Dictionary<SlimeEmotions.Emotion, float> EmotionData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeEmotionDataV01.NativeFieldInfoPtr_EmotionData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<SlimeEmotions.Emotion, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeEmotionDataV01.NativeFieldInfoPtr_EmotionData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009538 RID: 38200
		private static readonly IntPtr NativeFieldInfoPtr_EmotionData;

		// Token: 0x04009539 RID: 38201
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400953A RID: 38202
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400953B RID: 38203
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400953C RID: 38204
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400953D RID: 38205
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_SlimeEmotionDataV01_SlimeEmotionDataV01_0;

		// Token: 0x0400953E RID: 38206
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
