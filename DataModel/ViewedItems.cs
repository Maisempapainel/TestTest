using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D50 RID: 3408
	public class ViewedItems : Object
	{
		// Token: 0x0601195C RID: 72028 RVA: 0x00470864 File Offset: 0x0046EA64
		// Note: this type is marked as 'beforefieldinit'.
		static ViewedItems()
		{
			Il2CppClassPointerStore<ViewedItems>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ViewedItems");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr);
			ViewedItems.NativeFieldInfoPtr_OnAnyViewedItemChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "OnAnyViewedItemChanged");
			ViewedItems.NativeFieldInfoPtr__viewedPediaEntries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "_viewedPediaEntries");
			ViewedItems.NativeFieldInfoPtr__viewedBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "_viewedBlueprints");
			ViewedItems.NativeFieldInfoPtr__viewedUpgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "_viewedUpgrades");
			ViewedItems.NativeFieldInfoPtr__viewedMusicTracks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "_viewedMusicTracks");
			ViewedItems.NativeFieldInfoPtr__markGadgetPediaEntriesAndVariantsAsSeen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "_markGadgetPediaEntriesAndVariantsAsSeen");
			ViewedItems.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697969);
			ViewedItems.NativeMethodInfoPtr__ctor_Public_Void_HashSet_1_String_HashSet_1_Int32_HashSet_1_Int32_HashSet_1_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697970);
			ViewedItems.NativeMethodInfoPtr_Persist_Public_ViewedItemsV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697971);
			ViewedItems.NativeMethodInfoPtr_Add_Public_Void_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697972);
			ViewedItems.NativeMethodInfoPtr_AddImpl_Private_Boolean_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697973);
			ViewedItems.NativeMethodInfoPtr_DoesNotContain_Public_Boolean_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697974);
			ViewedItems.NativeMethodInfoPtr_Add_Public_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697975);
			ViewedItems.NativeMethodInfoPtr_AddImpl_Private_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697976);
			ViewedItems.NativeMethodInfoPtr_DoesNotContain_Public_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697977);
			ViewedItems.NativeMethodInfoPtr_Add_Public_Boolean_UpgradeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697978);
			ViewedItems.NativeMethodInfoPtr_AddImpl_Private_Boolean_UpgradeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697979);
			ViewedItems.NativeMethodInfoPtr_DoesNotContain_Public_Boolean_UpgradeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697980);
			ViewedItems.NativeMethodInfoPtr_Add_Public_Boolean_MusicPlayerMusicDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697981);
			ViewedItems.NativeMethodInfoPtr_AddImpl_Private_Boolean_MusicPlayerMusicDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697982);
			ViewedItems.NativeMethodInfoPtr_DoesNotContain_Public_Boolean_MusicPlayerMusicDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697983);
			ViewedItems.NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_MusicPlayerMusicDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697984);
			ViewedItems.NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_UpgradeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697985);
			ViewedItems.NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697986);
			ViewedItems.NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697987);
			ViewedItems.NativeMethodInfoPtr_GetGadgetUnseenOwnedVariantsCount_Public_Static_Int32_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697988);
			ViewedItems.NativeMethodInfoPtr_GetGadgetUnseenVariantsCount_Public_Static_Int32_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697989);
			ViewedItems.NativeMethodInfoPtr_DoesGadgetHaveUnseenVariants_Public_Static_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697990);
			ViewedItems.NativeMethodInfoPtr_MaybeMarkGadgetPediaEntriesAndVariantsAsSeen_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697991);
			ViewedItems.NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_PediaEntry_ViewedItemChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697992);
			ViewedItems.NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_GadgetDefinition_ViewedItemChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697993);
			ViewedItems.NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_UpgradeDefinition_ViewedItemChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697994);
			ViewedItems.NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_MusicPlayerMusicDefinition_ViewedItemChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697995);
			ViewedItems.NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_PediaEntry_ViewedItemChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697996);
			ViewedItems.NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_GadgetDefinition_ViewedItemChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697997);
			ViewedItems.NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_UpgradeDefinition_ViewedItemChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697998);
			ViewedItems.NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_MusicPlayerMusicDefinition_ViewedItemChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, 100697999);
		}

		// Token: 0x0601195D RID: 72029 RVA: 0x00470B78 File Offset: 0x0046ED78
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353258, RefRangeEnd = 353259, XrefRangeStart = 353237, XrefRangeEnd = 353258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ViewedItems() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601195E RID: 72030 RVA: 0x00470BB4 File Offset: 0x0046EDB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 353345, RefRangeEnd = 353347, XrefRangeStart = 353259, XrefRangeEnd = 353345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ViewedItems(HashSet<string> viewedPediaEntries, HashSet<int> viewedBlueprints, HashSet<int> viewedUpgrades, HashSet<string> viewedMusicTracks, bool markGadgetPediaEntriesAndVariantsAsSeen = false) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(viewedPediaEntries);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(viewedBlueprints);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(viewedUpgrades);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(viewedMusicTracks);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref markGadgetPediaEntriesAndVariantsAsSeen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr__ctor_Public_Void_HashSet_1_String_HashSet_1_Int32_HashSet_1_Int32_HashSet_1_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601195F RID: 72031 RVA: 0x00470C44 File Offset: 0x0046EE44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353367, RefRangeEnd = 353368, XrefRangeStart = 353347, XrefRangeEnd = 353367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ViewedItemsV02 Persist()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_Persist_Public_ViewedItemsV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ViewedItemsV02>(intPtr3) : null;
		}

		// Token: 0x06011960 RID: 72032 RVA: 0x00470C84 File Offset: 0x0046EE84
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 353371, RefRangeEnd = 353377, XrefRangeStart = 353368, XrefRangeEnd = 353371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Add(PediaEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_Add_Public_Void_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011961 RID: 72033 RVA: 0x00470CC8 File Offset: 0x0046EEC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353381, RefRangeEnd = 353382, XrefRangeStart = 353377, XrefRangeEnd = 353381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddImpl(PediaEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_AddImpl_Private_Boolean_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011962 RID: 72034 RVA: 0x00470D18 File Offset: 0x0046EF18
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 353385, RefRangeEnd = 353397, XrefRangeStart = 353382, XrefRangeEnd = 353385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesNotContain(PediaEntry entry)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_DoesNotContain_Public_Boolean_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011963 RID: 72035 RVA: 0x00470D68 File Offset: 0x0046EF68
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 353398, RefRangeEnd = 353406, XrefRangeStart = 353397, XrefRangeEnd = 353398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Add(GadgetDefinition blueprint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_Add_Public_Boolean_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011964 RID: 72036 RVA: 0x00470DB8 File Offset: 0x0046EFB8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 353416, RefRangeEnd = 353419, XrefRangeStart = 353406, XrefRangeEnd = 353416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddImpl(GadgetDefinition blueprint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_AddImpl_Private_Boolean_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011965 RID: 72037 RVA: 0x00470E08 File Offset: 0x0046F008
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 353422, RefRangeEnd = 353428, XrefRangeStart = 353419, XrefRangeEnd = 353422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesNotContain(GadgetDefinition blueprint)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_DoesNotContain_Public_Boolean_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011966 RID: 72038 RVA: 0x00470E58 File Offset: 0x0046F058
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353429, RefRangeEnd = 353430, XrefRangeStart = 353428, XrefRangeEnd = 353429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Add(UpgradeDefinition upgrade)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(upgrade);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_Add_Public_Boolean_UpgradeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011967 RID: 72039 RVA: 0x00470EA8 File Offset: 0x0046F0A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 353440, RefRangeEnd = 353442, XrefRangeStart = 353430, XrefRangeEnd = 353440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddImpl(UpgradeDefinition upgrade)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(upgrade);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_AddImpl_Private_Boolean_UpgradeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011968 RID: 72040 RVA: 0x00470EF8 File Offset: 0x0046F0F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353449, RefRangeEnd = 353450, XrefRangeStart = 353442, XrefRangeEnd = 353449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesNotContain(UpgradeDefinition upgrade)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(upgrade);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_DoesNotContain_Public_Boolean_UpgradeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011969 RID: 72041 RVA: 0x00470F48 File Offset: 0x0046F148
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 353453, RefRangeEnd = 353455, XrefRangeStart = 353450, XrefRangeEnd = 353453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Add(MusicPlayerMusicDefinition track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_Add_Public_Boolean_MusicPlayerMusicDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601196A RID: 72042 RVA: 0x00470F98 File Offset: 0x0046F198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353455, XrefRangeEnd = 353459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddImpl(MusicPlayerMusicDefinition track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_AddImpl_Private_Boolean_MusicPlayerMusicDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601196B RID: 72043 RVA: 0x00470FE8 File Offset: 0x0046F1E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 353462, RefRangeEnd = 353465, XrefRangeStart = 353459, XrefRangeEnd = 353462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DoesNotContain(MusicPlayerMusicDefinition track)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_DoesNotContain_Public_Boolean_MusicPlayerMusicDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601196C RID: 72044 RVA: 0x00471038 File Offset: 0x0046F238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353465, XrefRangeEnd = 353490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddAll(IEnumerable<MusicPlayerMusicDefinition> items)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(items);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_MusicPlayerMusicDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601196D RID: 72045 RVA: 0x00471088 File Offset: 0x0046F288
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353490, XrefRangeEnd = 353513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddAll(IEnumerable<UpgradeDefinition> items)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(items);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_UpgradeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601196E RID: 72046 RVA: 0x004710D8 File Offset: 0x0046F2D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353513, XrefRangeEnd = 353536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddAll(IEnumerable<GadgetDefinition> items)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(items);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601196F RID: 72047 RVA: 0x00471128 File Offset: 0x0046F328
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353561, RefRangeEnd = 353562, XrefRangeStart = 353536, XrefRangeEnd = 353561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddAll(IEnumerable<PediaEntry> items)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(items);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011970 RID: 72048 RVA: 0x00471178 File Offset: 0x0046F378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353562, XrefRangeEnd = 353578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetGadgetUnseenOwnedVariantsCount(GadgetDefinition gadgetDef)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDef);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_GetGadgetUnseenOwnedVariantsCount_Public_Static_Int32_GadgetDefinition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011971 RID: 72049 RVA: 0x004711BC File Offset: 0x0046F3BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353578, XrefRangeEnd = 353594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetGadgetUnseenVariantsCount(GadgetDefinition gadgetDef)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDef);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_GetGadgetUnseenVariantsCount_Public_Static_Int32_GadgetDefinition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011972 RID: 72050 RVA: 0x00471200 File Offset: 0x0046F400
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353610, RefRangeEnd = 353611, XrefRangeStart = 353594, XrefRangeEnd = 353610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool DoesGadgetHaveUnseenVariants(GadgetDefinition gadgetDef)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDef);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_DoesGadgetHaveUnseenVariants_Public_Static_Boolean_GadgetDefinition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011973 RID: 72051 RVA: 0x00471244 File Offset: 0x0046F444
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353652, RefRangeEnd = 353653, XrefRangeStart = 353611, XrefRangeEnd = 353652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MaybeMarkGadgetPediaEntriesAndVariantsAsSeen()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_MaybeMarkGadgetPediaEntriesAndVariantsAsSeen_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011974 RID: 72052 RVA: 0x00471278 File Offset: 0x0046F478
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353653, XrefRangeEnd = 353657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterItemViewedChanged(PediaEntry pediaEntry, ViewedItems.ViewedItemChangedDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(pediaEntry);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_PediaEntry_ViewedItemChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011975 RID: 72053 RVA: 0x004712CC File Offset: 0x0046F4CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353657, XrefRangeEnd = 353661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterItemViewedChanged(GadgetDefinition blueprint, ViewedItems.ViewedItemChangedDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_GadgetDefinition_ViewedItemChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011976 RID: 72054 RVA: 0x00471320 File Offset: 0x0046F520
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353661, XrefRangeEnd = 353665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterItemViewedChanged(UpgradeDefinition upgrade, ViewedItems.ViewedItemChangedDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(upgrade);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_UpgradeDefinition_ViewedItemChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011977 RID: 72055 RVA: 0x00471374 File Offset: 0x0046F574
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 353669, RefRangeEnd = 353670, XrefRangeStart = 353665, XrefRangeEnd = 353669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterItemViewedChanged(MusicPlayerMusicDefinition track, ViewedItems.ViewedItemChangedDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_MusicPlayerMusicDefinition_ViewedItemChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011978 RID: 72056 RVA: 0x004713C8 File Offset: 0x0046F5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353670, XrefRangeEnd = 353674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterItemViewedChanged(PediaEntry pediaEntry, ViewedItems.ViewedItemChangedDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(pediaEntry);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_PediaEntry_ViewedItemChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011979 RID: 72057 RVA: 0x0047141C File Offset: 0x0046F61C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353674, XrefRangeEnd = 353678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterItemViewedChanged(GadgetDefinition blueprint, ViewedItems.ViewedItemChangedDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_GadgetDefinition_ViewedItemChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601197A RID: 72058 RVA: 0x00471470 File Offset: 0x0046F670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353678, XrefRangeEnd = 353682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterItemViewedChanged(UpgradeDefinition upgrade, ViewedItems.ViewedItemChangedDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(upgrade);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_UpgradeDefinition_ViewedItemChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601197B RID: 72059 RVA: 0x004714C4 File Offset: 0x0046F6C4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 353686, RefRangeEnd = 353689, XrefRangeStart = 353682, XrefRangeEnd = 353686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterItemViewedChanged(MusicPlayerMusicDefinition track, ViewedItems.ViewedItemChangedDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_MusicPlayerMusicDefinition_ViewedItemChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601197C RID: 72060 RVA: 0x0009666E File Offset: 0x0009486E
		public ViewedItems(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005AB0 RID: 23216
		// (get) Token: 0x0601197D RID: 72061 RVA: 0x00471518 File Offset: 0x0046F718
		// (set) Token: 0x0601197E RID: 72062 RVA: 0x00096677 File Offset: 0x00094877
		public unsafe ViewedItems.OnAnyViewedItemChangedDelegate OnAnyViewedItemChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr_OnAnyViewedItemChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItems.OnAnyViewedItemChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr_OnAnyViewedItemChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AB1 RID: 23217
		// (get) Token: 0x0601197F RID: 72063 RVA: 0x00471548 File Offset: 0x0046F748
		// (set) Token: 0x06011980 RID: 72064 RVA: 0x00096696 File Offset: 0x00094896
		public unsafe ViewedItems.ViewedItemSet<PediaEntry, string> _viewedPediaEntries
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr__viewedPediaEntries);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItems.ViewedItemSet<PediaEntry, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr__viewedPediaEntries), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AB2 RID: 23218
		// (get) Token: 0x06011981 RID: 72065 RVA: 0x00471578 File Offset: 0x0046F778
		// (set) Token: 0x06011982 RID: 72066 RVA: 0x000966B5 File Offset: 0x000948B5
		public unsafe ViewedItems.ViewedItemSet<GadgetDefinition, int> _viewedBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr__viewedBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItems.ViewedItemSet<GadgetDefinition, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr__viewedBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AB3 RID: 23219
		// (get) Token: 0x06011983 RID: 72067 RVA: 0x004715A8 File Offset: 0x0046F7A8
		// (set) Token: 0x06011984 RID: 72068 RVA: 0x000966D4 File Offset: 0x000948D4
		public unsafe ViewedItems.ViewedItemSet<UpgradeDefinition, int> _viewedUpgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr__viewedUpgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItems.ViewedItemSet<UpgradeDefinition, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr__viewedUpgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AB4 RID: 23220
		// (get) Token: 0x06011985 RID: 72069 RVA: 0x004715D8 File Offset: 0x0046F7D8
		// (set) Token: 0x06011986 RID: 72070 RVA: 0x000966F3 File Offset: 0x000948F3
		public unsafe ViewedItems.ViewedItemSet<MusicPlayerMusicDefinition, string> _viewedMusicTracks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr__viewedMusicTracks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItems.ViewedItemSet<MusicPlayerMusicDefinition, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr__viewedMusicTracks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005AB5 RID: 23221
		// (get) Token: 0x06011987 RID: 72071 RVA: 0x00471608 File Offset: 0x0046F808
		// (set) Token: 0x06011988 RID: 72072 RVA: 0x00096712 File Offset: 0x00094912
		public unsafe bool _markGadgetPediaEntriesAndVariantsAsSeen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr__markGadgetPediaEntriesAndVariantsAsSeen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.NativeFieldInfoPtr__markGadgetPediaEntriesAndVariantsAsSeen)) = value;
			}
		}

		// Token: 0x0400B6CE RID: 46798
		private static readonly IntPtr NativeFieldInfoPtr_OnAnyViewedItemChanged;

		// Token: 0x0400B6CF RID: 46799
		private static readonly IntPtr NativeFieldInfoPtr__viewedPediaEntries;

		// Token: 0x0400B6D0 RID: 46800
		private static readonly IntPtr NativeFieldInfoPtr__viewedBlueprints;

		// Token: 0x0400B6D1 RID: 46801
		private static readonly IntPtr NativeFieldInfoPtr__viewedUpgrades;

		// Token: 0x0400B6D2 RID: 46802
		private static readonly IntPtr NativeFieldInfoPtr__viewedMusicTracks;

		// Token: 0x0400B6D3 RID: 46803
		private static readonly IntPtr NativeFieldInfoPtr__markGadgetPediaEntriesAndVariantsAsSeen;

		// Token: 0x0400B6D4 RID: 46804
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B6D5 RID: 46805
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_HashSet_1_String_HashSet_1_Int32_HashSet_1_Int32_HashSet_1_String_Boolean_0;

		// Token: 0x0400B6D6 RID: 46806
		private static readonly IntPtr NativeMethodInfoPtr_Persist_Public_ViewedItemsV02_0;

		// Token: 0x0400B6D7 RID: 46807
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Void_PediaEntry_0;

		// Token: 0x0400B6D8 RID: 46808
		private static readonly IntPtr NativeMethodInfoPtr_AddImpl_Private_Boolean_PediaEntry_0;

		// Token: 0x0400B6D9 RID: 46809
		private static readonly IntPtr NativeMethodInfoPtr_DoesNotContain_Public_Boolean_PediaEntry_0;

		// Token: 0x0400B6DA RID: 46810
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Boolean_GadgetDefinition_0;

		// Token: 0x0400B6DB RID: 46811
		private static readonly IntPtr NativeMethodInfoPtr_AddImpl_Private_Boolean_GadgetDefinition_0;

		// Token: 0x0400B6DC RID: 46812
		private static readonly IntPtr NativeMethodInfoPtr_DoesNotContain_Public_Boolean_GadgetDefinition_0;

		// Token: 0x0400B6DD RID: 46813
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Boolean_UpgradeDefinition_0;

		// Token: 0x0400B6DE RID: 46814
		private static readonly IntPtr NativeMethodInfoPtr_AddImpl_Private_Boolean_UpgradeDefinition_0;

		// Token: 0x0400B6DF RID: 46815
		private static readonly IntPtr NativeMethodInfoPtr_DoesNotContain_Public_Boolean_UpgradeDefinition_0;

		// Token: 0x0400B6E0 RID: 46816
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Boolean_MusicPlayerMusicDefinition_0;

		// Token: 0x0400B6E1 RID: 46817
		private static readonly IntPtr NativeMethodInfoPtr_AddImpl_Private_Boolean_MusicPlayerMusicDefinition_0;

		// Token: 0x0400B6E2 RID: 46818
		private static readonly IntPtr NativeMethodInfoPtr_DoesNotContain_Public_Boolean_MusicPlayerMusicDefinition_0;

		// Token: 0x0400B6E3 RID: 46819
		private static readonly IntPtr NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_MusicPlayerMusicDefinition_0;

		// Token: 0x0400B6E4 RID: 46820
		private static readonly IntPtr NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_UpgradeDefinition_0;

		// Token: 0x0400B6E5 RID: 46821
		private static readonly IntPtr NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_GadgetDefinition_0;

		// Token: 0x0400B6E6 RID: 46822
		private static readonly IntPtr NativeMethodInfoPtr_AddAll_Public_Boolean_IEnumerable_1_PediaEntry_0;

		// Token: 0x0400B6E7 RID: 46823
		private static readonly IntPtr NativeMethodInfoPtr_GetGadgetUnseenOwnedVariantsCount_Public_Static_Int32_GadgetDefinition_0;

		// Token: 0x0400B6E8 RID: 46824
		private static readonly IntPtr NativeMethodInfoPtr_GetGadgetUnseenVariantsCount_Public_Static_Int32_GadgetDefinition_0;

		// Token: 0x0400B6E9 RID: 46825
		private static readonly IntPtr NativeMethodInfoPtr_DoesGadgetHaveUnseenVariants_Public_Static_Boolean_GadgetDefinition_0;

		// Token: 0x0400B6EA RID: 46826
		private static readonly IntPtr NativeMethodInfoPtr_MaybeMarkGadgetPediaEntriesAndVariantsAsSeen_Public_Void_0;

		// Token: 0x0400B6EB RID: 46827
		private static readonly IntPtr NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_PediaEntry_ViewedItemChangedDelegate_0;

		// Token: 0x0400B6EC RID: 46828
		private static readonly IntPtr NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_GadgetDefinition_ViewedItemChangedDelegate_0;

		// Token: 0x0400B6ED RID: 46829
		private static readonly IntPtr NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_UpgradeDefinition_ViewedItemChangedDelegate_0;

		// Token: 0x0400B6EE RID: 46830
		private static readonly IntPtr NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_MusicPlayerMusicDefinition_ViewedItemChangedDelegate_0;

		// Token: 0x0400B6EF RID: 46831
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_PediaEntry_ViewedItemChangedDelegate_0;

		// Token: 0x0400B6F0 RID: 46832
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_GadgetDefinition_ViewedItemChangedDelegate_0;

		// Token: 0x0400B6F1 RID: 46833
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_UpgradeDefinition_ViewedItemChangedDelegate_0;

		// Token: 0x0400B6F2 RID: 46834
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_MusicPlayerMusicDefinition_ViewedItemChangedDelegate_0;

		// Token: 0x020018B2 RID: 6322
		public sealed class OnAnyViewedItemChangedDelegate : MulticastDelegate
		{
			// Token: 0x06019D20 RID: 105760 RVA: 0x0060039C File Offset: 0x005FE59C
			// Note: this type is marked as 'beforefieldinit'.
			static OnAnyViewedItemChangedDelegate()
			{
				Il2CppClassPointerStore<ViewedItems.OnAnyViewedItemChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "OnAnyViewedItemChangedDelegate");
				ViewedItems.OnAnyViewedItemChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.OnAnyViewedItemChangedDelegate>.NativeClassPtr, 100698000);
				ViewedItems.OnAnyViewedItemChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.OnAnyViewedItemChangedDelegate>.NativeClassPtr, 100698001);
				ViewedItems.OnAnyViewedItemChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.OnAnyViewedItemChangedDelegate>.NativeClassPtr, 100698002);
				ViewedItems.OnAnyViewedItemChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.OnAnyViewedItemChangedDelegate>.NativeClassPtr, 100698003);
			}

			// Token: 0x06019D21 RID: 105761 RVA: 0x00600410 File Offset: 0x005FE610
			[CallerCount(767)]
			[CachedScanResults(RefRangeStart = 7985, RefRangeEnd = 8752, XrefRangeStart = 7985, XrefRangeEnd = 8752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnAnyViewedItemChangedDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItems.OnAnyViewedItemChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.OnAnyViewedItemChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D22 RID: 105762 RVA: 0x0060046C File Offset: 0x005FE66C
			[CallerCount(0)]
			public unsafe void Invoke()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.OnAnyViewedItemChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D23 RID: 105763 RVA: 0x006004A0 File Offset: 0x005FE6A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.OnAnyViewedItemChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019D24 RID: 105764 RVA: 0x00600504 File Offset: 0x005FE704
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.OnAnyViewedItemChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D25 RID: 105765 RVA: 0x000D7AA3 File Offset: 0x000D5CA3
			public OnAnyViewedItemChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019D26 RID: 105766 RVA: 0x000D7AAC File Offset: 0x000D5CAC
			public static implicit operator ViewedItems.OnAnyViewedItemChangedDelegate(Action A_0)
			{
				return DelegateSupport.ConvertDelegate<ViewedItems.OnAnyViewedItemChangedDelegate>(A_0);
			}

			// Token: 0x06019D27 RID: 105767 RVA: 0x000D7AB4 File Offset: 0x000D5CB4
			public static ViewedItems.OnAnyViewedItemChangedDelegate operator +(ViewedItems.OnAnyViewedItemChangedDelegate A_0, ViewedItems.OnAnyViewedItemChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ViewedItems.OnAnyViewedItemChangedDelegate>();
			}

			// Token: 0x06019D28 RID: 105768 RVA: 0x000D7AC2 File Offset: 0x000D5CC2
			public static ViewedItems.OnAnyViewedItemChangedDelegate operator -(ViewedItems.OnAnyViewedItemChangedDelegate A_0, ViewedItems.OnAnyViewedItemChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<ViewedItems.OnAnyViewedItemChangedDelegate>();
				}
				return result;
			}

			// Token: 0x04010A8C RID: 68236
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04010A8D RID: 68237
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_0;

			// Token: 0x04010A8E RID: 68238
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_AsyncCallback_Object_0;

			// Token: 0x04010A8F RID: 68239
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x020018B3 RID: 6323
		public sealed class ViewedItemChangedDelegate : MulticastDelegate
		{
			// Token: 0x06019D29 RID: 105769 RVA: 0x00600548 File Offset: 0x005FE748
			// Note: this type is marked as 'beforefieldinit'.
			static ViewedItemChangedDelegate()
			{
				Il2CppClassPointerStore<ViewedItems.ViewedItemChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "ViewedItemChangedDelegate");
				ViewedItems.ViewedItemChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemChangedDelegate>.NativeClassPtr, 100698004);
				ViewedItems.ViewedItemChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemChangedDelegate>.NativeClassPtr, 100698005);
				ViewedItems.ViewedItemChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Object_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemChangedDelegate>.NativeClassPtr, 100698006);
				ViewedItems.ViewedItemChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemChangedDelegate>.NativeClassPtr, 100698007);
			}

			// Token: 0x06019D2A RID: 105770 RVA: 0x006005BC File Offset: 0x005FE7BC
			[CallerCount(980)]
			[CachedScanResults(RefRangeStart = 6988, RefRangeEnd = 7968, XrefRangeStart = 6988, XrefRangeEnd = 7968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ViewedItemChangedDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItems.ViewedItemChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D2B RID: 105771 RVA: 0x00600618 File Offset: 0x005FE818
			[CallerCount(0)]
			public unsafe void Invoke(Object item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D2C RID: 105772 RVA: 0x0060065C File Offset: 0x005FE85C
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(Object item, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Object_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019D2D RID: 105773 RVA: 0x006006D0 File Offset: 0x005FE8D0
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D2E RID: 105774 RVA: 0x000D7AD3 File Offset: 0x000D5CD3
			public ViewedItemChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019D2F RID: 105775 RVA: 0x000D7ADC File Offset: 0x000D5CDC
			public static implicit operator ViewedItems.ViewedItemChangedDelegate(Action<Object> A_0)
			{
				return DelegateSupport.ConvertDelegate<ViewedItems.ViewedItemChangedDelegate>(A_0);
			}

			// Token: 0x06019D30 RID: 105776 RVA: 0x000D7AE4 File Offset: 0x000D5CE4
			public static ViewedItems.ViewedItemChangedDelegate operator +(ViewedItems.ViewedItemChangedDelegate A_0, ViewedItems.ViewedItemChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<ViewedItems.ViewedItemChangedDelegate>();
			}

			// Token: 0x06019D31 RID: 105777 RVA: 0x000D7AF2 File Offset: 0x000D5CF2
			public static ViewedItems.ViewedItemChangedDelegate operator -(ViewedItems.ViewedItemChangedDelegate A_0, ViewedItems.ViewedItemChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<ViewedItems.ViewedItemChangedDelegate>();
				}
				return result;
			}

			// Token: 0x04010A90 RID: 68240
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04010A91 RID: 68241
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Object_0;

			// Token: 0x04010A92 RID: 68242
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Object_AsyncCallback_Object_0;

			// Token: 0x04010A93 RID: 68243
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x020018B4 RID: 6324
		public class ViewedItemSet<TSourceType, TKey> : Object
		{
			// Token: 0x06019D32 RID: 105778 RVA: 0x00600714 File Offset: 0x005FE914
			// Note: this type is marked as 'beforefieldinit'.
			static ViewedItemSet()
			{
				Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "ViewedItemSet`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TSourceType>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TKey>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeFieldInfoPtr__getKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, "_getKey");
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeFieldInfoPtr__entries = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, "_entries");
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeFieldInfoPtr__changeListeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, "_changeListeners");
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698008);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr__ctor_Public_Void_Func_2_TSourceType_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698009);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr__ctor_Public_Void_Func_2_TSourceType_TKey_HashSet_1_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698010);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_GetEntries_Public_HashSet_1_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698011);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_Add_Public_Boolean_TSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698012);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_Remove_Public_Boolean_TSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698013);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_Contains_Public_Boolean_TSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698014);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_ContainsByKey_Public_Boolean_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698015);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_GetKey_Private_TKey_TSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698016);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_NotifyItemViewedChanged_Private_Void_TSourceType_TKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698017);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_TSourceType_ViewedItemChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698018);
				ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_TSourceType_ViewedItemChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr, 100698019);
			}

			// Token: 0x17008353 RID: 33619
			// (get) Token: 0x06019D33 RID: 105779 RVA: 0x006008B8 File Offset: 0x005FEAB8
			public unsafe int Count
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 353162, RefRangeEnd = 353170, XrefRangeStart = 353162, XrefRangeEnd = 353162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06019D34 RID: 105780 RVA: 0x006008F4 File Offset: 0x005FEAF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353170, XrefRangeEnd = 353180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ViewedItemSet(Func<TSourceType, TKey> getKey) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(getKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr__ctor_Public_Void_Func_2_TSourceType_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D35 RID: 105781 RVA: 0x00600940 File Offset: 0x005FEB40
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 353187, RefRangeEnd = 353189, XrefRangeStart = 353180, XrefRangeEnd = 353187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ViewedItemSet(Func<TSourceType, TKey> getKey, HashSet<TKey> entries) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItems.ViewedItemSet<TSourceType, TKey>>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(getKey);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(entries);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr__ctor_Public_Void_Func_2_TSourceType_TKey_HashSet_1_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D36 RID: 105782 RVA: 0x006009A0 File Offset: 0x005FEBA0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 353191, RefRangeEnd = 353193, XrefRangeStart = 353189, XrefRangeEnd = 353191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe HashSet<TKey> GetEntries()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_GetEntries_Public_HashSet_1_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<HashSet<TKey>>(intPtr3) : null;
			}

			// Token: 0x06019D37 RID: 105783 RVA: 0x006009E0 File Offset: 0x005FEBE0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 353195, RefRangeEnd = 353197, XrefRangeStart = 353193, XrefRangeEnd = 353195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Add(TSourceType source)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				TSourceType ptr4;
				if (!typeof(TSourceType).IsValueType)
				{
					TSourceType tsourceType = source;
					if (!(tsourceType is string))
					{
						ref TSourceType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsourceType as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsourceType as string);
					}
				}
				else
				{
					ptr4 = ref source;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_Add_Public_Boolean_TSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019D38 RID: 105784 RVA: 0x00600A78 File Offset: 0x005FEC78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353197, XrefRangeEnd = 353199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Remove(TSourceType source)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				TSourceType ptr4;
				if (!typeof(TSourceType).IsValueType)
				{
					TSourceType tsourceType = source;
					if (!(tsourceType is string))
					{
						ref TSourceType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsourceType as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsourceType as string);
					}
				}
				else
				{
					ptr4 = ref source;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_Remove_Public_Boolean_TSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019D39 RID: 105785 RVA: 0x00600B10 File Offset: 0x005FED10
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 353205, RefRangeEnd = 353209, XrefRangeStart = 353199, XrefRangeEnd = 353205, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Contains(TSourceType source)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				TSourceType ptr4;
				if (!typeof(TSourceType).IsValueType)
				{
					TSourceType tsourceType = source;
					if (!(tsourceType is string))
					{
						ref TSourceType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsourceType as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsourceType as string);
					}
				}
				else
				{
					ptr4 = ref source;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_Contains_Public_Boolean_TSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019D3A RID: 105786 RVA: 0x00600BA8 File Offset: 0x005FEDA8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 353213, RefRangeEnd = 353214, XrefRangeStart = 353209, XrefRangeEnd = 353213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool ContainsByKey(TKey key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				TKey ptr4;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					if (!(tkey is string))
					{
						ref TKey ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(tkey as string);
					}
				}
				else
				{
					ptr4 = ref key;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_ContainsByKey_Public_Boolean_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019D3B RID: 105787 RVA: 0x00600C40 File Offset: 0x005FEE40
			[CallerCount(0)]
			public unsafe TKey GetKey(TSourceType source)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				TSourceType ptr4;
				if (!typeof(TSourceType).IsValueType)
				{
					TSourceType tsourceType = source;
					if (!(tsourceType is string))
					{
						ref TSourceType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsourceType as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsourceType as string);
					}
				}
				else
				{
					ptr4 = ref source;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_GetKey_Private_TKey_TSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TKey>(intPtr, false, true);
			}

			// Token: 0x06019D3C RID: 105788 RVA: 0x00600CD8 File Offset: 0x005FEED8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353214, XrefRangeEnd = 353215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void NotifyItemViewedChanged(TSourceType source, TKey key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				TSourceType ptr4;
				if (!typeof(TSourceType).IsValueType)
				{
					TSourceType tsourceType = source;
					if (!(tsourceType is string))
					{
						ref TSourceType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsourceType as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsourceType as string);
					}
				}
				else
				{
					ptr4 = ref source;
				}
				*ptr2 = ref ptr4;
				IntPtr* ptr5 = ptr + checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr);
				TKey ptr7;
				if (!typeof(TKey).IsValueType)
				{
					TKey tkey = key;
					if (!(tkey is string))
					{
						ref TKey ptr6 = ptr7 = IL2CPP.Il2CppObjectBaseToPtr(tkey as Il2CppObjectBase);
						if (ref ptr6 != null)
						{
							ptr7 = ref ptr6;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr6)))
							{
								ptr7 = IL2CPP.il2cpp_object_unbox(ref ptr6);
							}
						}
					}
					else
					{
						ptr7 = IL2CPP.ManagedStringToIl2Cpp(tkey as string);
					}
				}
				else
				{
					ptr7 = ref key;
				}
				*ptr5 = ref ptr7;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_NotifyItemViewedChanged_Private_Void_TSourceType_TKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D3D RID: 105789 RVA: 0x00600DC4 File Offset: 0x005FEFC4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 353222, RefRangeEnd = 353224, XrefRangeStart = 353215, XrefRangeEnd = 353222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void RegisterItemViewedChanged(TSourceType source, ViewedItems.ViewedItemChangedDelegate callback)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				TSourceType ptr4;
				if (!typeof(TSourceType).IsValueType)
				{
					TSourceType tsourceType = source;
					if (!(tsourceType is string))
					{
						ref TSourceType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsourceType as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsourceType as string);
					}
				}
				else
				{
					ptr4 = ref source;
				}
				*ptr2 = ref ptr4;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_TSourceType_ViewedItemChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D3E RID: 105790 RVA: 0x00600E64 File Offset: 0x005FF064
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 353230, RefRangeEnd = 353232, XrefRangeStart = 353224, XrefRangeEnd = 353230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void UnregisterItemViewedChanged(TSourceType source, ViewedItems.ViewedItemChangedDelegate callback)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				TSourceType ptr4;
				if (!typeof(TSourceType).IsValueType)
				{
					TSourceType tsourceType = source;
					if (!(tsourceType is string))
					{
						ref TSourceType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tsourceType as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(tsourceType as string);
					}
				}
				else
				{
					ptr4 = ref source;
				}
				*ptr2 = ref ptr4;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_TSourceType_ViewedItemChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D3F RID: 105791 RVA: 0x000D7B03 File Offset: 0x000D5D03
			public ViewedItemSet(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008350 RID: 33616
			// (get) Token: 0x06019D40 RID: 105792 RVA: 0x00600F04 File Offset: 0x005FF104
			// (set) Token: 0x06019D41 RID: 105793 RVA: 0x000D7B0C File Offset: 0x000D5D0C
			public unsafe Func<TSourceType, TKey> _getKey
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeFieldInfoPtr__getKey);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<TSourceType, TKey>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeFieldInfoPtr__getKey), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008351 RID: 33617
			// (get) Token: 0x06019D42 RID: 105794 RVA: 0x00600F34 File Offset: 0x005FF134
			// (set) Token: 0x06019D43 RID: 105795 RVA: 0x000D7B2B File Offset: 0x000D5D2B
			public unsafe HashSet<TKey> _entries
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeFieldInfoPtr__entries);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<TKey>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeFieldInfoPtr__entries), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008352 RID: 33618
			// (get) Token: 0x06019D44 RID: 105796 RVA: 0x00600F64 File Offset: 0x005FF164
			// (set) Token: 0x06019D45 RID: 105797 RVA: 0x000D7B4A File Offset: 0x000D5D4A
			public unsafe Dictionary<TKey, ViewedItems.ViewedItemChangedDelegate> _changeListeners
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeFieldInfoPtr__changeListeners);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<TKey, ViewedItems.ViewedItemChangedDelegate>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.ViewedItemSet<TSourceType, TKey>.NativeFieldInfoPtr__changeListeners), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A94 RID: 68244
			private static readonly IntPtr NativeFieldInfoPtr__getKey;

			// Token: 0x04010A95 RID: 68245
			private static readonly IntPtr NativeFieldInfoPtr__entries;

			// Token: 0x04010A96 RID: 68246
			private static readonly IntPtr NativeFieldInfoPtr__changeListeners;

			// Token: 0x04010A97 RID: 68247
			private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

			// Token: 0x04010A98 RID: 68248
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Func_2_TSourceType_TKey_0;

			// Token: 0x04010A99 RID: 68249
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Func_2_TSourceType_TKey_HashSet_1_TKey_0;

			// Token: 0x04010A9A RID: 68250
			private static readonly IntPtr NativeMethodInfoPtr_GetEntries_Public_HashSet_1_TKey_0;

			// Token: 0x04010A9B RID: 68251
			private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Boolean_TSourceType_0;

			// Token: 0x04010A9C RID: 68252
			private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Boolean_TSourceType_0;

			// Token: 0x04010A9D RID: 68253
			private static readonly IntPtr NativeMethodInfoPtr_Contains_Public_Boolean_TSourceType_0;

			// Token: 0x04010A9E RID: 68254
			private static readonly IntPtr NativeMethodInfoPtr_ContainsByKey_Public_Boolean_TKey_0;

			// Token: 0x04010A9F RID: 68255
			private static readonly IntPtr NativeMethodInfoPtr_GetKey_Private_TKey_TSourceType_0;

			// Token: 0x04010AA0 RID: 68256
			private static readonly IntPtr NativeMethodInfoPtr_NotifyItemViewedChanged_Private_Void_TSourceType_TKey_0;

			// Token: 0x04010AA1 RID: 68257
			private static readonly IntPtr NativeMethodInfoPtr_RegisterItemViewedChanged_Public_Void_TSourceType_ViewedItemChangedDelegate_0;

			// Token: 0x04010AA2 RID: 68258
			private static readonly IntPtr NativeMethodInfoPtr_UnregisterItemViewedChanged_Public_Void_TSourceType_ViewedItemChangedDelegate_0;
		}

		// Token: 0x020018B5 RID: 6325
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ViewedItems+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019D46 RID: 105798 RVA: 0x00600F94 File Offset: 0x005FF194
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr);
				ViewedItems.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr, "<>9");
				ViewedItems.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr, "<>9__10_0");
				ViewedItems.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr, "<>9__10_1");
				ViewedItems.__c.NativeFieldInfoPtr___9__10_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr, "<>9__10_2");
				ViewedItems.__c.NativeFieldInfoPtr___9__10_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr, "<>9__10_3");
				ViewedItems.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr, 100698021);
				ViewedItems.__c.NativeMethodInfoPtr___ctor_b__10_0_Internal_String_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr, 100698022);
				ViewedItems.__c.NativeMethodInfoPtr___ctor_b__10_1_Internal_Int32_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr, 100698023);
				ViewedItems.__c.NativeMethodInfoPtr___ctor_b__10_2_Internal_Int32_UpgradeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr, 100698024);
				ViewedItems.__c.NativeMethodInfoPtr___ctor_b__10_3_Internal_String_MusicPlayerMusicDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr, 100698025);
			}

			// Token: 0x06019D47 RID: 105799 RVA: 0x00601088 File Offset: 0x005FF288
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItems.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D48 RID: 105800 RVA: 0x006010C4 File Offset: 0x005FF2C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __ctor_b__10_0(PediaEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.__c.NativeMethodInfoPtr___ctor_b__10_0_Internal_String_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019D49 RID: 105801 RVA: 0x0060110C File Offset: 0x005FF30C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353232, XrefRangeEnd = 353234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int __ctor_b__10_1(GadgetDefinition blueprint)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.__c.NativeMethodInfoPtr___ctor_b__10_1_Internal_Int32_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019D4A RID: 105802 RVA: 0x0060115C File Offset: 0x005FF35C
			[CallerCount(0)]
			public unsafe int __ctor_b__10_2(UpgradeDefinition upgrade)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(upgrade);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.__c.NativeMethodInfoPtr___ctor_b__10_2_Internal_Int32_UpgradeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019D4B RID: 105803 RVA: 0x006011AC File Offset: 0x005FF3AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __ctor_b__10_3(MusicPlayerMusicDefinition track)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(track);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.__c.NativeMethodInfoPtr___ctor_b__10_3_Internal_String_MusicPlayerMusicDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019D4C RID: 105804 RVA: 0x000D7B69 File Offset: 0x000D5D69
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008354 RID: 33620
			// (get) Token: 0x06019D4D RID: 105805 RVA: 0x006011F4 File Offset: 0x005FF3F4
			// (set) Token: 0x06019D4E RID: 105806 RVA: 0x000D7B72 File Offset: 0x000D5D72
			public unsafe static ViewedItems.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ViewedItems.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItems.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ViewedItems.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008355 RID: 33621
			// (get) Token: 0x06019D4F RID: 105807 RVA: 0x0060121C File Offset: 0x005FF41C
			// (set) Token: 0x06019D50 RID: 105808 RVA: 0x000D7B84 File Offset: 0x000D5D84
			public unsafe static Func<PediaEntry, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ViewedItems.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<PediaEntry, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ViewedItems.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008356 RID: 33622
			// (get) Token: 0x06019D51 RID: 105809 RVA: 0x00601244 File Offset: 0x005FF444
			// (set) Token: 0x06019D52 RID: 105810 RVA: 0x000D7B96 File Offset: 0x000D5D96
			public unsafe static Func<GadgetDefinition, int> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ViewedItems.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<GadgetDefinition, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ViewedItems.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008357 RID: 33623
			// (get) Token: 0x06019D53 RID: 105811 RVA: 0x0060126C File Offset: 0x005FF46C
			// (set) Token: 0x06019D54 RID: 105812 RVA: 0x000D7BA8 File Offset: 0x000D5DA8
			public unsafe static Func<UpgradeDefinition, int> __9__10_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ViewedItems.__c.NativeFieldInfoPtr___9__10_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<UpgradeDefinition, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ViewedItems.__c.NativeFieldInfoPtr___9__10_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008358 RID: 33624
			// (get) Token: 0x06019D55 RID: 105813 RVA: 0x00601294 File Offset: 0x005FF494
			// (set) Token: 0x06019D56 RID: 105814 RVA: 0x000D7BBA File Offset: 0x000D5DBA
			public unsafe static Func<MusicPlayerMusicDefinition, string> __9__10_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ViewedItems.__c.NativeFieldInfoPtr___9__10_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MusicPlayerMusicDefinition, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ViewedItems.__c.NativeFieldInfoPtr___9__10_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010AA3 RID: 68259
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010AA4 RID: 68260
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x04010AA5 RID: 68261
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x04010AA6 RID: 68262
			private static readonly IntPtr NativeFieldInfoPtr___9__10_2;

			// Token: 0x04010AA7 RID: 68263
			private static readonly IntPtr NativeFieldInfoPtr___9__10_3;

			// Token: 0x04010AA8 RID: 68264
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010AA9 RID: 68265
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__10_0_Internal_String_PediaEntry_0;

			// Token: 0x04010AAA RID: 68266
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__10_1_Internal_Int32_GadgetDefinition_0;

			// Token: 0x04010AAB RID: 68267
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__10_2_Internal_Int32_UpgradeDefinition_0;

			// Token: 0x04010AAC RID: 68268
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__10_3_Internal_String_MusicPlayerMusicDefinition_0;
		}

		// Token: 0x020018B6 RID: 6326
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ViewedItems+<>c__DisplayClass28_0")]
		public sealed class __c__DisplayClass28_0 : Object
		{
			// Token: 0x06019D57 RID: 105815 RVA: 0x006012BC File Offset: 0x005FF4BC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass28_0()
			{
				Il2CppClassPointerStore<ViewedItems.__c__DisplayClass28_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "<>c__DisplayClass28_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ViewedItems.__c__DisplayClass28_0>.NativeClassPtr);
				ViewedItems.__c__DisplayClass28_0.NativeFieldInfoPtr_viewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems.__c__DisplayClass28_0>.NativeClassPtr, "viewedItems");
				ViewedItems.__c__DisplayClass28_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.__c__DisplayClass28_0>.NativeClassPtr, 100698026);
				ViewedItems.__c__DisplayClass28_0.NativeMethodInfoPtr__GetGadgetUnseenOwnedVariantsCount_b__0_Internal_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.__c__DisplayClass28_0>.NativeClassPtr, 100698027);
			}

			// Token: 0x06019D58 RID: 105816 RVA: 0x00601324 File Offset: 0x005FF524
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass28_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItems.__c__DisplayClass28_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.__c__DisplayClass28_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D59 RID: 105817 RVA: 0x00601360 File Offset: 0x005FF560
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 353234, XrefRangeEnd = 353237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetGadgetUnseenOwnedVariantsCount_b__0(GadgetDefinition v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.__c__DisplayClass28_0.NativeMethodInfoPtr__GetGadgetUnseenOwnedVariantsCount_b__0_Internal_Boolean_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019D5A RID: 105818 RVA: 0x000D7BCC File Offset: 0x000D5DCC
			public __c__DisplayClass28_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008359 RID: 33625
			// (get) Token: 0x06019D5B RID: 105819 RVA: 0x006013B0 File Offset: 0x005FF5B0
			// (set) Token: 0x06019D5C RID: 105820 RVA: 0x000D7BD5 File Offset: 0x000D5DD5
			public unsafe ViewedItems viewedItems
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.__c__DisplayClass28_0.NativeFieldInfoPtr_viewedItems);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItems>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.__c__DisplayClass28_0.NativeFieldInfoPtr_viewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010AAD RID: 68269
			private static readonly IntPtr NativeFieldInfoPtr_viewedItems;

			// Token: 0x04010AAE RID: 68270
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010AAF RID: 68271
			private static readonly IntPtr NativeMethodInfoPtr__GetGadgetUnseenOwnedVariantsCount_b__0_Internal_Boolean_GadgetDefinition_0;
		}

		// Token: 0x020018B7 RID: 6327
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ViewedItems+<>c__DisplayClass29_0")]
		public sealed class __c__DisplayClass29_0 : Object
		{
			// Token: 0x06019D5D RID: 105821 RVA: 0x006013E0 File Offset: 0x005FF5E0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass29_0()
			{
				Il2CppClassPointerStore<ViewedItems.__c__DisplayClass29_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ViewedItems>.NativeClassPtr, "<>c__DisplayClass29_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ViewedItems.__c__DisplayClass29_0>.NativeClassPtr);
				ViewedItems.__c__DisplayClass29_0.NativeFieldInfoPtr_viewedItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ViewedItems.__c__DisplayClass29_0>.NativeClassPtr, "viewedItems");
				ViewedItems.__c__DisplayClass29_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.__c__DisplayClass29_0>.NativeClassPtr, 100698028);
				ViewedItems.__c__DisplayClass29_0.NativeMethodInfoPtr__GetGadgetUnseenVariantsCount_b__0_Internal_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ViewedItems.__c__DisplayClass29_0>.NativeClassPtr, 100698029);
			}

			// Token: 0x06019D5E RID: 105822 RVA: 0x00601448 File Offset: 0x005FF648
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass29_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ViewedItems.__c__DisplayClass29_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.__c__DisplayClass29_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019D5F RID: 105823 RVA: 0x00601484 File Offset: 0x005FF684
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetGadgetUnseenVariantsCount_b__0(GadgetDefinition v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(v);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ViewedItems.__c__DisplayClass29_0.NativeMethodInfoPtr__GetGadgetUnseenVariantsCount_b__0_Internal_Boolean_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019D60 RID: 105824 RVA: 0x000D7BF4 File Offset: 0x000D5DF4
			public __c__DisplayClass29_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700835A RID: 33626
			// (get) Token: 0x06019D61 RID: 105825 RVA: 0x006014D4 File Offset: 0x005FF6D4
			// (set) Token: 0x06019D62 RID: 105826 RVA: 0x000D7BFD File Offset: 0x000D5DFD
			public unsafe ViewedItems viewedItems
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.__c__DisplayClass29_0.NativeFieldInfoPtr_viewedItems);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewedItems>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ViewedItems.__c__DisplayClass29_0.NativeFieldInfoPtr_viewedItems), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010AB0 RID: 68272
			private static readonly IntPtr NativeFieldInfoPtr_viewedItems;

			// Token: 0x04010AB1 RID: 68273
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010AB2 RID: 68274
			private static readonly IntPtr NativeMethodInfoPtr__GetGadgetUnseenVariantsCount_b__0_Internal_Boolean_GadgetDefinition_0;
		}
	}
}
