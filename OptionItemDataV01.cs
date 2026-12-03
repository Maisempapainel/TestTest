using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AA4 RID: 2724
	public class OptionItemDataV01 : PersistedDataSet
	{
		// Token: 0x0600DED4 RID: 57044 RVA: 0x003AE01C File Offset: 0x003AC21C
		// Note: this type is marked as 'beforefieldinit'.
		static OptionItemDataV01()
		{
			Il2CppClassPointerStore<OptionItemDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "OptionItemDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionItemDataV01>.NativeClassPtr);
			OptionItemDataV01.NativeFieldInfoPtr_PersistenceKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionItemDataV01>.NativeClassPtr, "PersistenceKey");
			OptionItemDataV01.NativeFieldInfoPtr_OptionValueKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionItemDataV01>.NativeClassPtr, "OptionValueKey");
			OptionItemDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionItemDataV01>.NativeClassPtr, 100689968);
			OptionItemDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionItemDataV01>.NativeClassPtr, 100689969);
			OptionItemDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_OptionItemDataV01_OptionItemDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionItemDataV01>.NativeClassPtr, 100689970);
			OptionItemDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionItemDataV01>.NativeClassPtr, 100689971);
		}

		// Token: 0x0600DED5 RID: 57045 RVA: 0x003AE0C4 File Offset: 0x003AC2C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269586, XrefRangeEnd = 269589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionItemDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DED6 RID: 57046 RVA: 0x003AE114 File Offset: 0x003AC314
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269589, XrefRangeEnd = 269590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionItemDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DED7 RID: 57047 RVA: 0x003AE164 File Offset: 0x003AC364
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(OptionItemDataV01 expectedOptionItem, OptionItemDataV01 actualOptionItem)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expectedOptionItem);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actualOptionItem);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionItemDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_OptionItemDataV01_OptionItemDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DED8 RID: 57048 RVA: 0x003AE1AC File Offset: 0x003AC3AC
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionItemDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionItemDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionItemDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DED9 RID: 57049 RVA: 0x0007757A File Offset: 0x0007577A
		public OptionItemDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046EF RID: 18159
		// (get) Token: 0x0600DEDA RID: 57050 RVA: 0x003AE1E8 File Offset: 0x003AC3E8
		// (set) Token: 0x0600DEDB RID: 57051 RVA: 0x00077583 File Offset: 0x00075783
		public unsafe string PersistenceKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionItemDataV01.NativeFieldInfoPtr_PersistenceKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionItemDataV01.NativeFieldInfoPtr_PersistenceKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170046F0 RID: 18160
		// (get) Token: 0x0600DEDC RID: 57052 RVA: 0x003AE210 File Offset: 0x003AC410
		// (set) Token: 0x0600DEDD RID: 57053 RVA: 0x000775A2 File Offset: 0x000757A2
		public unsafe string OptionValueKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionItemDataV01.NativeFieldInfoPtr_OptionValueKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionItemDataV01.NativeFieldInfoPtr_OptionValueKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400910B RID: 37131
		private static readonly IntPtr NativeFieldInfoPtr_PersistenceKey;

		// Token: 0x0400910C RID: 37132
		private static readonly IntPtr NativeFieldInfoPtr_OptionValueKey;

		// Token: 0x0400910D RID: 37133
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400910E RID: 37134
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400910F RID: 37135
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_OptionItemDataV01_OptionItemDataV01_0;

		// Token: 0x04009110 RID: 37136
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
