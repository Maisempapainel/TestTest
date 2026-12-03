using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000ADC RID: 2780
	public class ResourceWaterV01 : PersistedDataSet
	{
		// Token: 0x0600E51A RID: 58650 RVA: 0x003C12C4 File Offset: 0x003BF4C4
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceWaterV01()
		{
			Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ResourceWaterV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr);
			ResourceWaterV01.NativeFieldInfoPtr_Spawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr, "Spawn");
			ResourceWaterV01.NativeFieldInfoPtr_Water = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr, "Water");
			ResourceWaterV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr, 100690803);
			ResourceWaterV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr, 100690804);
			ResourceWaterV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr, 100690805);
			ResourceWaterV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr, 100690806);
			ResourceWaterV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr, 100690807);
			ResourceWaterV01.NativeMethodInfoPtr_Load_Public_Static_ResourceWaterV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr, 100690808);
			ResourceWaterV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ResourceWaterV01_ResourceWaterV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr, 100690809);
		}

		// Token: 0x17004957 RID: 18775
		// (get) Token: 0x0600E51B RID: 58651 RVA: 0x003C13A8 File Offset: 0x003BF5A8
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287080, XrefRangeEnd = 287082, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceWaterV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004958 RID: 18776
		// (get) Token: 0x0600E51C RID: 58652 RVA: 0x003C13EC File Offset: 0x003BF5EC
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceWaterV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E51D RID: 58653 RVA: 0x003C1434 File Offset: 0x003BF634
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceWaterV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceWaterV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceWaterV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E51E RID: 58654 RVA: 0x003C1470 File Offset: 0x003BF670
		[CallerCount(0)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceWaterV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E51F RID: 58655 RVA: 0x003C14C0 File Offset: 0x003BF6C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 287082, XrefRangeEnd = 287083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceWaterV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E520 RID: 58656 RVA: 0x003C1510 File Offset: 0x003BF710
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 287088, RefRangeEnd = 287097, XrefRangeStart = 287083, XrefRangeEnd = 287088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ResourceWaterV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceWaterV01.NativeMethodInfoPtr_Load_Public_Static_ResourceWaterV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceWaterV01>(intPtr3) : null;
		}

		// Token: 0x0600E521 RID: 58657 RVA: 0x003C1554 File Offset: 0x003BF754
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ResourceWaterV01 expected, ResourceWaterV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceWaterV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ResourceWaterV01_ResourceWaterV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E522 RID: 58658 RVA: 0x0007B4A4 File Offset: 0x000796A4
		public ResourceWaterV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004955 RID: 18773
		// (get) Token: 0x0600E523 RID: 58659 RVA: 0x003C159C File Offset: 0x003BF79C
		// (set) Token: 0x0600E524 RID: 58660 RVA: 0x0007B4AD File Offset: 0x000796AD
		public unsafe double Spawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceWaterV01.NativeFieldInfoPtr_Spawn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceWaterV01.NativeFieldInfoPtr_Spawn)) = value;
			}
		}

		// Token: 0x17004956 RID: 18774
		// (get) Token: 0x0600E525 RID: 58661 RVA: 0x003C15C4 File Offset: 0x003BF7C4
		// (set) Token: 0x0600E526 RID: 58662 RVA: 0x0007B4C8 File Offset: 0x000796C8
		public unsafe float Water
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceWaterV01.NativeFieldInfoPtr_Water);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceWaterV01.NativeFieldInfoPtr_Water)) = value;
			}
		}

		// Token: 0x040094D6 RID: 38102
		private static readonly IntPtr NativeFieldInfoPtr_Spawn;

		// Token: 0x040094D7 RID: 38103
		private static readonly IntPtr NativeFieldInfoPtr_Water;

		// Token: 0x040094D8 RID: 38104
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040094D9 RID: 38105
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040094DA RID: 38106
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040094DB RID: 38107
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040094DC RID: 38108
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040094DD RID: 38109
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_ResourceWaterV01_BinaryReader_0;

		// Token: 0x040094DE RID: 38110
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ResourceWaterV01_ResourceWaterV01_0;
	}
}
