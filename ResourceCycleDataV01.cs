using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AD9 RID: 2777
	public class ResourceCycleDataV01 : PersistedDataSet
	{
		// Token: 0x0600E4F0 RID: 58608 RVA: 0x003C0998 File Offset: 0x003BEB98
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceCycleDataV01()
		{
			Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ResourceCycleDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr);
			ResourceCycleDataV01.NativeFieldInfoPtr_State = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr, "State");
			ResourceCycleDataV01.NativeFieldInfoPtr_ProgressTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr, "ProgressTime");
			ResourceCycleDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr, 100690782);
			ResourceCycleDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr, 100690783);
			ResourceCycleDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr, 100690784);
			ResourceCycleDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr, 100690785);
			ResourceCycleDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr, 100690786);
			ResourceCycleDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ResourceCycleDataV01_ResourceCycleDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr, 100690787);
		}

		// Token: 0x0600E4F1 RID: 58609 RVA: 0x003C0A68 File Offset: 0x003BEC68
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceCycleDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceCycleDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycleDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17004948 RID: 18760
		// (get) Token: 0x0600E4F2 RID: 58610 RVA: 0x003C0AA4 File Offset: 0x003BECA4
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286985, XrefRangeEnd = 286987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCycleDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004949 RID: 18761
		// (get) Token: 0x0600E4F3 RID: 58611 RVA: 0x003C0AE8 File Offset: 0x003BECE8
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCycleDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E4F4 RID: 58612 RVA: 0x003C0B30 File Offset: 0x003BED30
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCycleDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4F5 RID: 58613 RVA: 0x003C0B80 File Offset: 0x003BED80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286987, XrefRangeEnd = 286988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceCycleDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4F6 RID: 58614 RVA: 0x003C0BD0 File Offset: 0x003BEDD0
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ResourceCycleDataV01 expected, ResourceCycleDataV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCycleDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ResourceCycleDataV01_ResourceCycleDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4F7 RID: 58615 RVA: 0x0007B386 File Offset: 0x00079586
		public ResourceCycleDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004946 RID: 18758
		// (get) Token: 0x0600E4F8 RID: 58616 RVA: 0x003C0C18 File Offset: 0x003BEE18
		// (set) Token: 0x0600E4F9 RID: 58617 RVA: 0x0007B38F File Offset: 0x0007958F
		public unsafe ResourceCycle.State State
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycleDataV01.NativeFieldInfoPtr_State);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycleDataV01.NativeFieldInfoPtr_State)) = value;
			}
		}

		// Token: 0x17004947 RID: 18759
		// (get) Token: 0x0600E4FA RID: 58618 RVA: 0x003C0C40 File Offset: 0x003BEE40
		// (set) Token: 0x0600E4FB RID: 58619 RVA: 0x0007B3AA File Offset: 0x000795AA
		public unsafe double ProgressTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycleDataV01.NativeFieldInfoPtr_ProgressTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCycleDataV01.NativeFieldInfoPtr_ProgressTime)) = value;
			}
		}

		// Token: 0x040094BB RID: 38075
		private static readonly IntPtr NativeFieldInfoPtr_State;

		// Token: 0x040094BC RID: 38076
		private static readonly IntPtr NativeFieldInfoPtr_ProgressTime;

		// Token: 0x040094BD RID: 38077
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040094BE RID: 38078
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040094BF RID: 38079
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040094C0 RID: 38080
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040094C1 RID: 38081
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040094C2 RID: 38082
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ResourceCycleDataV01_ResourceCycleDataV01_0;
	}
}
