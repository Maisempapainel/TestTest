using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AFA RID: 2810
	public class ViewedItemsV02 : VersionedPersistedDataSet<ViewedItemsV01>
	{
		// Token: 0x0600E6B9 RID: 59065 RVA: 0x003C78E0 File Offset: 0x003C5AE0
		// Note: this type is marked as 'beforefieldinit'.
		static ViewedItemsV02()
		{
			Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "ViewedItemsV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr);
			ViewedItemsV02.NativeFieldInfoPtr_ViewedPediaEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, "ViewedPediaEntries");
			ViewedItemsV02.NativeFieldInfoPtr_ViewedMusicTracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, "ViewedMusicTracks");
			ViewedItemsV02.NativeFieldInfoPtr_ViewedBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, "ViewedBlueprints");
			ViewedItemsV02.NativeFieldInfoPtr_ViewedUpgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, "ViewedUpgrades");
			ViewedItemsV02.NativeFieldInfoPtr_OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, "OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen");
			ViewedItemsV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, 100691072);
			ViewedItemsV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, 100691073);
			ViewedItemsV02.NativeMethodInfoPtr_Upgrade_Public_Static_ViewedItemsV02_ViewedItemsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, 100691074);
			ViewedItemsV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, 100691075);
			ViewedItemsV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, 100691076);
			ViewedItemsV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ViewedItemsV02_ViewedItemsV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, 100691077);
			ViewedItemsV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ViewedItemsV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, 100691078);
			ViewedItemsV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr, 100691079);
		}

		// Token: 0x170049D6 RID: 18902
		// (get) Token: 0x0600E6BA RID: 59066 RVA: 0x003C7A14 File Offset: 0x003C5C14
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289228, XrefRangeEnd = 289230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ViewedItemsV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049D7 RID: 18903
		// (get) Token: 0x0600E6BB RID: 59067 RVA: 0x003C7A58 File Offset: 0x003C5C58
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ViewedItemsV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E6BC RID: 59068 RVA: 0x003C7AA0 File Offset: 0x003C5CA0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 289260, RefRangeEnd = 289261, XrefRangeStart = 289230, XrefRangeEnd = 289260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ViewedItemsV02 Upgrade(ViewedItemsV01 legacy)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacy);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItemsV02.NativeMethodInfoPtr_Upgrade_Public_Static_ViewedItemsV02_ViewedItemsV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ViewedItemsV02>(intPtr3) : null;
		}

		// Token: 0x0600E6BD RID: 59069 RVA: 0x003C7AE4 File Offset: 0x003C5CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289261, XrefRangeEnd = 289265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ViewedItemsV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6BE RID: 59070 RVA: 0x003C7B34 File Offset: 0x003C5D34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289265, XrefRangeEnd = 289269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ViewedItemsV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6BF RID: 59071 RVA: 0x003C7B84 File Offset: 0x003C5D84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 289288, RefRangeEnd = 289289, XrefRangeStart = 289269, XrefRangeEnd = 289288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(ViewedItemsV02 expected, ViewedItemsV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItemsV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ViewedItemsV02_ViewedItemsV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6C0 RID: 59072 RVA: 0x003C7BCC File Offset: 0x003C5DCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 289289, XrefRangeEnd = 289296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(ViewedItemsV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ViewedItemsV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ViewedItemsV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6C1 RID: 59073 RVA: 0x003C7C1C File Offset: 0x003C5E1C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 289323, RefRangeEnd = 289326, XrefRangeStart = 289296, XrefRangeEnd = 289323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ViewedItemsV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItemsV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItemsV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E6C2 RID: 59074 RVA: 0x0007BE02 File Offset: 0x0007A002
		public ViewedItemsV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049D1 RID: 18897
		// (get) Token: 0x0600E6C3 RID: 59075 RVA: 0x003C7C58 File Offset: 0x003C5E58
		// (set) Token: 0x0600E6C4 RID: 59076 RVA: 0x0007BE0B File Offset: 0x0007A00B
		public unsafe HashSet<string> ViewedPediaEntries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV02.NativeFieldInfoPtr_ViewedPediaEntries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV02.NativeFieldInfoPtr_ViewedPediaEntries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049D2 RID: 18898
		// (get) Token: 0x0600E6C5 RID: 59077 RVA: 0x003C7C88 File Offset: 0x003C5E88
		// (set) Token: 0x0600E6C6 RID: 59078 RVA: 0x0007BE2A File Offset: 0x0007A02A
		public unsafe HashSet<string> ViewedMusicTracks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV02.NativeFieldInfoPtr_ViewedMusicTracks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV02.NativeFieldInfoPtr_ViewedMusicTracks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049D3 RID: 18899
		// (get) Token: 0x0600E6C7 RID: 59079 RVA: 0x003C7CB8 File Offset: 0x003C5EB8
		// (set) Token: 0x0600E6C8 RID: 59080 RVA: 0x0007BE49 File Offset: 0x0007A049
		public unsafe HashSet<int> ViewedBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV02.NativeFieldInfoPtr_ViewedBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV02.NativeFieldInfoPtr_ViewedBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049D4 RID: 18900
		// (get) Token: 0x0600E6C9 RID: 59081 RVA: 0x003C7CE8 File Offset: 0x003C5EE8
		// (set) Token: 0x0600E6CA RID: 59082 RVA: 0x0007BE68 File Offset: 0x0007A068
		public unsafe HashSet<int> ViewedUpgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV02.NativeFieldInfoPtr_ViewedUpgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV02.NativeFieldInfoPtr_ViewedUpgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049D5 RID: 18901
		// (get) Token: 0x0600E6CB RID: 59083 RVA: 0x003C7D18 File Offset: 0x003C5F18
		// (set) Token: 0x0600E6CC RID: 59084 RVA: 0x0007BE87 File Offset: 0x0007A087
		public unsafe bool OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV02.NativeFieldInfoPtr_OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItemsV02.NativeFieldInfoPtr_OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen)) = value;
			}
		}

		// Token: 0x040095F1 RID: 38385
		private static readonly IntPtr NativeFieldInfoPtr_ViewedPediaEntries;

		// Token: 0x040095F2 RID: 38386
		private static readonly IntPtr NativeFieldInfoPtr_ViewedMusicTracks;

		// Token: 0x040095F3 RID: 38387
		private static readonly IntPtr NativeFieldInfoPtr_ViewedBlueprints;

		// Token: 0x040095F4 RID: 38388
		private static readonly IntPtr NativeFieldInfoPtr_ViewedUpgrades;

		// Token: 0x040095F5 RID: 38389
		private static readonly IntPtr NativeFieldInfoPtr_OneTimeMarkGadgetPediaEntriesAndVariantsAsSeen;

		// Token: 0x040095F6 RID: 38390
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040095F7 RID: 38391
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040095F8 RID: 38392
		private static readonly IntPtr NativeMethodInfoPtr_Upgrade_Public_Static_ViewedItemsV02_ViewedItemsV01_0;

		// Token: 0x040095F9 RID: 38393
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040095FA RID: 38394
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040095FB RID: 38395
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_ViewedItemsV02_ViewedItemsV02_0;

		// Token: 0x040095FC RID: 38396
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_ViewedItemsV01_0;

		// Token: 0x040095FD RID: 38397
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
