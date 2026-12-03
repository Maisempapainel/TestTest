using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AF9 RID: 2809
	public class ViewedItemsV01 : PersistedDataSet
	{
		// Token: 0x0600E6AB RID: 59051 RVA: 0x003C7634 File Offset: 0x003C5834
		// Note: this type is marked as 'beforefieldinit'.
		static ViewedItemsV01()
		{
			Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ViewedItemsV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr);
			ViewedItemsV01.NativeFieldInfoPtr_ViewedPediaEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr, "ViewedPediaEntries");
			ViewedItemsV01.NativeFieldInfoPtr_ViewedBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr, "ViewedBlueprints");
			ViewedItemsV01.NativeFieldInfoPtr_ViewedUpgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr, "ViewedUpgrades");
			ViewedItemsV01.NativeFieldInfoPtr_OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr, "OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen");
			ViewedItemsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr, 100691068);
			ViewedItemsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr, 100691069);
			ViewedItemsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ViewedItemsV01_ViewedItemsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr, 100691070);
			ViewedItemsV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr, 100691071);
		}

		// Token: 0x0600E6AC RID: 59052 RVA: 0x003C7704 File Offset: 0x003C5904
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289156, XrefRangeEnd = 289159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ViewedItemsV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6AD RID: 59053 RVA: 0x003C7754 File Offset: 0x003C5954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289159, XrefRangeEnd = 289162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ViewedItemsV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6AE RID: 59054 RVA: 0x003C77A4 File Offset: 0x003C59A4
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 289177, RefRangeEnd = 289186, XrefRangeStart = 289162, XrefRangeEnd = 289177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ViewedItemsV01 expected, ViewedItemsV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItemsV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ViewedItemsV01_ViewedItemsV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6AF RID: 59055 RVA: 0x003C77EC File Offset: 0x003C59EC
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 289206, RefRangeEnd = 289228, XrefRangeStart = 289186, XrefRangeEnd = 289206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ViewedItemsV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItemsV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItemsV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6B0 RID: 59056 RVA: 0x0007BD81 File Offset: 0x00079F81
		public ViewedItemsV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049CD RID: 18893
		// (get) Token: 0x0600E6B1 RID: 59057 RVA: 0x003C7828 File Offset: 0x003C5A28
		// (set) Token: 0x0600E6B2 RID: 59058 RVA: 0x0007BD8A File Offset: 0x00079F8A
		public unsafe HashSet<string> ViewedPediaEntries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV01.NativeFieldInfoPtr_ViewedPediaEntries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV01.NativeFieldInfoPtr_ViewedPediaEntries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049CE RID: 18894
		// (get) Token: 0x0600E6B3 RID: 59059 RVA: 0x003C7858 File Offset: 0x003C5A58
		// (set) Token: 0x0600E6B4 RID: 59060 RVA: 0x0007BDA9 File Offset: 0x00079FA9
		public unsafe HashSet<int> ViewedBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV01.NativeFieldInfoPtr_ViewedBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV01.NativeFieldInfoPtr_ViewedBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049CF RID: 18895
		// (get) Token: 0x0600E6B5 RID: 59061 RVA: 0x003C7888 File Offset: 0x003C5A88
		// (set) Token: 0x0600E6B6 RID: 59062 RVA: 0x0007BDC8 File Offset: 0x00079FC8
		public unsafe HashSet<int> ViewedUpgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV01.NativeFieldInfoPtr_ViewedUpgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV01.NativeFieldInfoPtr_ViewedUpgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049D0 RID: 18896
		// (get) Token: 0x0600E6B7 RID: 59063 RVA: 0x003C78B8 File Offset: 0x003C5AB8
		// (set) Token: 0x0600E6B8 RID: 59064 RVA: 0x0007BDE7 File Offset: 0x00079FE7
		public unsafe bool OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV01.NativeFieldInfoPtr_OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV01.NativeFieldInfoPtr_OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen)) = value;
			}
		}

		// Token: 0x040095E9 RID: 38377
		private static readonly IntPtr NativeFieldInfoPtr_ViewedPediaEntries;

		// Token: 0x040095EA RID: 38378
		private static readonly IntPtr NativeFieldInfoPtr_ViewedBlueprints;

		// Token: 0x040095EB RID: 38379
		private static readonly IntPtr NativeFieldInfoPtr_ViewedUpgrades;

		// Token: 0x040095EC RID: 38380
		private static readonly IntPtr NativeFieldInfoPtr_OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen;

		// Token: 0x040095ED RID: 38381
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040095EE RID: 38382
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040095EF RID: 38383
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ViewedItemsV01_ViewedItemsV01_0;

		// Token: 0x040095F0 RID: 38384
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
