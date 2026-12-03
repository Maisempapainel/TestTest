using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D17 RID: 3351
	public class GadgetsModel : Object
	{
		// Token: 0x06011401 RID: 70657 RVA: 0x0045BA34 File Offset: 0x00459C34
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetsModel()
		{
			Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "GadgetsModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr);
			GadgetsModel.NativeFieldInfoPtr_MAX_FAVORITES_COUNT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "MAX_FAVORITES_COUNT");
			GadgetsModel.NativeFieldInfoPtr_HAS_LOCKED_GADGET = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "HAS_LOCKED_GADGET");
			GadgetsModel.NativeFieldInfoPtr_LOCKED_GADGET_INDEX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "LOCKED_GADGET_INDEX");
			GadgetsModel.NativeFieldInfoPtr_TOTAL_SLOT_COUNT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "TOTAL_SLOT_COUNT");
			GadgetsModel.NativeFieldInfoPtr_SlottedItemCountChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "SlottedItemCountChanged");
			GadgetsModel.NativeFieldInfoPtr_SlotValueChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "SlotValueChanged");
			GadgetsModel.NativeFieldInfoPtr_IngredientCountChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "IngredientCountChanged");
			GadgetsModel.NativeFieldInfoPtr__SelectedSlotIndex_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "<SelectedSlotIndex>k__BackingField");
			GadgetsModel.NativeFieldInfoPtr_blueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "blueprints");
			GadgetsModel.NativeFieldInfoPtr_availBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "availBlueprints");
			GadgetsModel.NativeFieldInfoPtr_registeredBlueprints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "registeredBlueprints");
			GadgetsModel.NativeFieldInfoPtr__itemCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "_itemCounts");
			GadgetsModel.NativeFieldInfoPtr_placedGadgetCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "placedGadgetCounts");
			GadgetsModel.NativeFieldInfoPtr__favorites = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "_favorites");
			GadgetsModel.NativeFieldInfoPtr__lockedSlot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "_lockedSlot");
			GadgetsModel.NativeFieldInfoPtr_participant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "participant");
			GadgetsModel.NativeMethodInfoPtr_add_SlotValueChanged_Public_add_Void_OnSlotValueChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697115);
			GadgetsModel.NativeMethodInfoPtr_remove_SlotValueChanged_Public_rem_Void_OnSlotValueChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697116);
			GadgetsModel.NativeMethodInfoPtr_add_IngredientCountChanged_Public_add_Void_Action_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697117);
			GadgetsModel.NativeMethodInfoPtr_remove_IngredientCountChanged_Public_rem_Void_Action_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697118);
			GadgetsModel.NativeMethodInfoPtr_get_SelectedSlotIndex_Public_get_ObservableValue_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697119);
			GadgetsModel.NativeMethodInfoPtr_get_Favorites_Public_get_IReadOnlyObservableArray_1_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697120);
			GadgetsModel.NativeMethodInfoPtr_get_LockedSlot_Public_get_ObservableValue_1_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697121);
			GadgetsModel.NativeMethodInfoPtr_get_AllPlayerSlots_Public_get_IEnumerable_1_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697122);
			GadgetsModel.NativeMethodInfoPtr_get_AllPlayerSlotsIndexed_Public_get_IEnumerable_1_KeyValuePair_2_Int32_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697123);
			GadgetsModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697124);
			GadgetsModel.NativeMethodInfoPtr_HandleLockedSlotChanged_Private_Void_GadgetDefinition_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697125);
			GadgetsModel.NativeMethodInfoPtr_HandleFavoriteChanged_Private_Void_Int32_GadgetDefinition_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697126);
			GadgetsModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697127);
			GadgetsModel.NativeMethodInfoPtr_Init_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697128);
			GadgetsModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697129);
			GadgetsModel.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697130);
			GadgetsModel.NativeMethodInfoPtr_InitInitialBlueprints_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697131);
			GadgetsModel.NativeMethodInfoPtr_RegisterBlueprint_Public_Void_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697132);
			GadgetsModel.NativeMethodInfoPtr_GetCount_Public_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697133);
			GadgetsModel.NativeMethodInfoPtr_SetCount_Public_Void_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697134);
			GadgetsModel.NativeMethodInfoPtr_OnCountChanged_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697135);
			GadgetsModel.NativeMethodInfoPtr_SetFavorite_Public_Void_Int32_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697136);
			GadgetsModel.NativeMethodInfoPtr_ClearFavorite_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697137);
			GadgetsModel.NativeMethodInfoPtr_ClearPlayerSlot_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697138);
			GadgetsModel.NativeMethodInfoPtr_SetLockedGadgetIfNotFavorite_Public_Void_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697139);
			GadgetsModel.NativeMethodInfoPtr_TrySelectGadget_Public_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697140);
			GadgetsModel.NativeMethodInfoPtr_ClearLockedGadget_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697141);
			GadgetsModel.NativeMethodInfoPtr_GetSlottedGadget_Public_GadgetDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697142);
			GadgetsModel.NativeMethodInfoPtr_GetSelectedGadget_Public_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697143);
			GadgetsModel.NativeMethodInfoPtr_Push_Public_Void_List_1_GadgetDefinition_List_1_GadgetDefinition_Dictionary_2_IdentifiableType_Int32_List_1_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697144);
			GadgetsModel.NativeMethodInfoPtr_Pull_Public_Void_byref_List_1_Int32_byref_List_1_Int32_byref_List_1_Int32_byref_Dictionary_2_Int32_Int32_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, 100697145);
		}

		// Token: 0x06011402 RID: 70658 RVA: 0x0045BE10 File Offset: 0x0045A010
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345344, RefRangeEnd = 345345, XrefRangeStart = 345340, XrefRangeEnd = 345344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_SlotValueChanged(GadgetsModel.OnSlotValueChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_add_SlotValueChanged_Public_add_Void_OnSlotValueChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011403 RID: 70659 RVA: 0x0045BE54 File Offset: 0x0045A054
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 345349, RefRangeEnd = 345351, XrefRangeStart = 345345, XrefRangeEnd = 345349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_SlotValueChanged(GadgetsModel.OnSlotValueChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_remove_SlotValueChanged_Public_rem_Void_OnSlotValueChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011404 RID: 70660 RVA: 0x0045BE98 File Offset: 0x0045A098
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345356, RefRangeEnd = 345357, XrefRangeStart = 345351, XrefRangeEnd = 345356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_IngredientCountChanged(Action<IdentifiableType, int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_add_IngredientCountChanged_Public_add_Void_Action_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011405 RID: 70661 RVA: 0x0045BEDC File Offset: 0x0045A0DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345362, RefRangeEnd = 345363, XrefRangeStart = 345357, XrefRangeEnd = 345362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_IngredientCountChanged(Action<IdentifiableType, int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_remove_IngredientCountChanged_Public_rem_Void_Action_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005968 RID: 22888
		// (get) Token: 0x06011406 RID: 70662 RVA: 0x0045BF20 File Offset: 0x0045A120
		public unsafe ObservableValue<int> SelectedSlotIndex
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_get_SelectedSlotIndex_Public_get_ObservableValue_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableValue<int>>(intPtr3) : null;
			}
		}

		// Token: 0x17005969 RID: 22889
		// (get) Token: 0x06011407 RID: 70663 RVA: 0x0045BF60 File Offset: 0x0045A160
		public unsafe IReadOnlyObservableArray<GadgetDefinition> Favorites
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 38553, RefRangeEnd = 38554, XrefRangeStart = 38553, XrefRangeEnd = 38554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_get_Favorites_Public_get_IReadOnlyObservableArray_1_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyObservableArray<GadgetDefinition>>(intPtr3) : null;
			}
		}

		// Token: 0x1700596A RID: 22890
		// (get) Token: 0x06011408 RID: 70664 RVA: 0x0045BFA0 File Offset: 0x0045A1A0
		public unsafe ObservableValue<GadgetDefinition> LockedSlot
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_get_LockedSlot_Public_get_ObservableValue_1_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObservableValue<GadgetDefinition>>(intPtr3) : null;
			}
		}

		// Token: 0x1700596B RID: 22891
		// (get) Token: 0x06011409 RID: 70665 RVA: 0x0045BFE0 File Offset: 0x0045A1E0
		public unsafe IEnumerable<GadgetDefinition> AllPlayerSlots
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345363, XrefRangeEnd = 345369, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_get_AllPlayerSlots_Public_get_IEnumerable_1_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<GadgetDefinition>>(intPtr3) : null;
			}
		}

		// Token: 0x1700596C RID: 22892
		// (get) Token: 0x0601140A RID: 70666 RVA: 0x0045C020 File Offset: 0x0045A220
		public unsafe IEnumerable<KeyValuePair<int, GadgetDefinition>> AllPlayerSlotsIndexed
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 345375, RefRangeEnd = 345378, XrefRangeStart = 345369, XrefRangeEnd = 345375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_get_AllPlayerSlotsIndexed_Public_get_IEnumerable_1_KeyValuePair_2_Int32_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<KeyValuePair<int, GadgetDefinition>>>(intPtr3) : null;
			}
		}

		// Token: 0x0601140B RID: 70667 RVA: 0x0045C060 File Offset: 0x0045A260
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345455, RefRangeEnd = 345456, XrefRangeStart = 345378, XrefRangeEnd = 345455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetsModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601140C RID: 70668 RVA: 0x0045C09C File Offset: 0x0045A29C
		[CallerCount(0)]
		public unsafe void HandleLockedSlotChanged(GadgetDefinition oldValue, GadgetDefinition newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldValue);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_HandleLockedSlotChanged_Private_Void_GadgetDefinition_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601140D RID: 70669 RVA: 0x0045C0F0 File Offset: 0x0045A2F0
		[CallerCount(0)]
		public unsafe void HandleFavoriteChanged(int index, GadgetDefinition oldValue, GadgetDefinition newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldValue);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_HandleFavoriteChanged_Private_Void_Int32_GadgetDefinition_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601140E RID: 70670 RVA: 0x0045C154 File Offset: 0x0045A354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetParticipant(GadgetsModel.Participant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601140F RID: 70671 RVA: 0x0045C198 File Offset: 0x0045A398
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345459, RefRangeEnd = 345460, XrefRangeStart = 345456, XrefRangeEnd = 345459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_Init_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011410 RID: 70672 RVA: 0x0045C1CC File Offset: 0x0045A3CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345463, RefRangeEnd = 345464, XrefRangeStart = 345460, XrefRangeEnd = 345463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011411 RID: 70673 RVA: 0x0045C200 File Offset: 0x0045A400
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345492, RefRangeEnd = 345493, XrefRangeStart = 345464, XrefRangeEnd = 345492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011412 RID: 70674 RVA: 0x0045C234 File Offset: 0x0045A434
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitInitialBlueprints()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_InitInitialBlueprints_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011413 RID: 70675 RVA: 0x0045C268 File Offset: 0x0045A468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345493, XrefRangeEnd = 345497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterBlueprint(GadgetDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_RegisterBlueprint_Public_Void_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011414 RID: 70676 RVA: 0x0045C2AC File Offset: 0x0045A4AC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 345500, RefRangeEnd = 345508, XrefRangeStart = 345497, XrefRangeEnd = 345500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCount(IdentifiableType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_GetCount_Public_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011415 RID: 70677 RVA: 0x0045C2FC File Offset: 0x0045A4FC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 345536, RefRangeEnd = 345539, XrefRangeStart = 345508, XrefRangeEnd = 345536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCount(IdentifiableType type, int newCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_SetCount_Public_Void_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011416 RID: 70678 RVA: 0x0045C34C File Offset: 0x0045A54C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345544, RefRangeEnd = 345545, XrefRangeStart = 345539, XrefRangeEnd = 345544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCountChanged(int slotIndex, int newCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref slotIndex;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_OnCountChanged_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011417 RID: 70679 RVA: 0x0045C398 File Offset: 0x0045A598
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 345573, RefRangeEnd = 345578, XrefRangeStart = 345545, XrefRangeEnd = 345573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFavorite(int index, GadgetDefinition gadgetDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_SetFavorite_Public_Void_Int32_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011418 RID: 70680 RVA: 0x0045C3E8 File Offset: 0x0045A5E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345582, RefRangeEnd = 345583, XrefRangeStart = 345578, XrefRangeEnd = 345582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearFavorite(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_ClearFavorite_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011419 RID: 70681 RVA: 0x0045C428 File Offset: 0x0045A628
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 345596, RefRangeEnd = 345598, XrefRangeStart = 345583, XrefRangeEnd = 345596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearPlayerSlot(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_ClearPlayerSlot_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601141A RID: 70682 RVA: 0x0045C468 File Offset: 0x0045A668
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 345620, RefRangeEnd = 345623, XrefRangeStart = 345598, XrefRangeEnd = 345620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetLockedGadgetIfNotFavorite(GadgetDefinition gadgetDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_SetLockedGadgetIfNotFavorite_Public_Void_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601141B RID: 70683 RVA: 0x0045C4AC File Offset: 0x0045A6AC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345643, RefRangeEnd = 345644, XrefRangeStart = 345623, XrefRangeEnd = 345643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TrySelectGadget(GadgetDefinition gadgetDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_TrySelectGadget_Public_Boolean_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601141C RID: 70684 RVA: 0x0045C4FC File Offset: 0x0045A6FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345644, XrefRangeEnd = 345648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearLockedGadget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_ClearLockedGadget_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601141D RID: 70685 RVA: 0x0045C530 File Offset: 0x0045A730
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 345650, RefRangeEnd = 345655, XrefRangeStart = 345648, XrefRangeEnd = 345650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetDefinition GetSlottedGadget(int slotIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref slotIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_GetSlottedGadget_Public_GadgetDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
		}

		// Token: 0x0601141E RID: 70686 RVA: 0x0045C57C File Offset: 0x0045A77C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 345658, RefRangeEnd = 345661, XrefRangeStart = 345655, XrefRangeEnd = 345658, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetDefinition GetSelectedGadget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_GetSelectedGadget_Public_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
		}

		// Token: 0x0601141F RID: 70687 RVA: 0x0045C5BC File Offset: 0x0045A7BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345709, RefRangeEnd = 345710, XrefRangeStart = 345661, XrefRangeEnd = 345709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(List<GadgetDefinition> blueprints, List<GadgetDefinition> availBlueprints, Dictionary<IdentifiableType, int> itemCounts, List<GadgetDefinition> favorites)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(blueprints);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(availBlueprints);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(itemCounts);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(favorites);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_Push_Public_Void_List_1_GadgetDefinition_List_1_GadgetDefinition_Dictionary_2_IdentifiableType_Int32_List_1_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011420 RID: 70688 RVA: 0x0045C638 File Offset: 0x0045A838
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345777, RefRangeEnd = 345778, XrefRangeStart = 345710, XrefRangeEnd = 345777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out List<int> blueprints, out List<int> availBlueprints, out List<int> favoriteGadgets, out Dictionary<int, int> itemCounts, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr3 = 0;
			ptr4 = &intPtr3;
			ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr4 = 0;
			ptr5 = &intPtr4;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr6;
			IntPtr intPtr5 = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.NativeMethodInfoPtr_Pull_Public_Void_byref_List_1_Int32_byref_List_1_Int32_byref_List_1_Int32_byref_Dictionary_2_Int32_Int32_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr6);
			Il2CppException.RaiseExceptionIfNecessary(intPtr6);
			IntPtr intPtr7 = intPtr;
			blueprints = ((intPtr7 == 0) ? null : new List<int>(intPtr7));
			IntPtr intPtr8 = intPtr2;
			availBlueprints = ((intPtr8 == 0) ? null : new List<int>(intPtr8));
			IntPtr intPtr9 = intPtr3;
			favoriteGadgets = ((intPtr9 == 0) ? null : new List<int>(intPtr9));
			IntPtr intPtr10 = intPtr4;
			itemCounts = ((intPtr10 == 0) ? null : new Dictionary<int, int>(intPtr10));
		}

		// Token: 0x06011421 RID: 70689 RVA: 0x00094192 File Offset: 0x00092392
		public GadgetsModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005958 RID: 22872
		// (get) Token: 0x06011422 RID: 70690 RVA: 0x0045C708 File Offset: 0x0045A908
		// (set) Token: 0x06011423 RID: 70691 RVA: 0x0009419B File Offset: 0x0009239B
		public unsafe static int MAX_FAVORITES_COUNT
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(GadgetsModel.NativeFieldInfoPtr_MAX_FAVORITES_COUNT, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetsModel.NativeFieldInfoPtr_MAX_FAVORITES_COUNT, (void*)(&value));
			}
		}

		// Token: 0x17005959 RID: 22873
		// (get) Token: 0x06011424 RID: 70692 RVA: 0x0045C724 File Offset: 0x0045A924
		// (set) Token: 0x06011425 RID: 70693 RVA: 0x000941A9 File Offset: 0x000923A9
		public unsafe static bool HAS_LOCKED_GADGET
		{
			get
			{
				bool result;
				IL2CPP.il2cpp_field_static_get_value(GadgetsModel.NativeFieldInfoPtr_HAS_LOCKED_GADGET, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetsModel.NativeFieldInfoPtr_HAS_LOCKED_GADGET, (void*)(&value));
			}
		}

		// Token: 0x1700595A RID: 22874
		// (get) Token: 0x06011426 RID: 70694 RVA: 0x0045C740 File Offset: 0x0045A940
		// (set) Token: 0x06011427 RID: 70695 RVA: 0x000941B7 File Offset: 0x000923B7
		public unsafe static int LOCKED_GADGET_INDEX
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(GadgetsModel.NativeFieldInfoPtr_LOCKED_GADGET_INDEX, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetsModel.NativeFieldInfoPtr_LOCKED_GADGET_INDEX, (void*)(&value));
			}
		}

		// Token: 0x1700595B RID: 22875
		// (get) Token: 0x06011428 RID: 70696 RVA: 0x0045C75C File Offset: 0x0045A95C
		// (set) Token: 0x06011429 RID: 70697 RVA: 0x000941C5 File Offset: 0x000923C5
		public unsafe static int TOTAL_SLOT_COUNT
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(GadgetsModel.NativeFieldInfoPtr_TOTAL_SLOT_COUNT, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetsModel.NativeFieldInfoPtr_TOTAL_SLOT_COUNT, (void*)(&value));
			}
		}

		// Token: 0x1700595C RID: 22876
		// (get) Token: 0x0601142A RID: 70698 RVA: 0x0045C778 File Offset: 0x0045A978
		// (set) Token: 0x0601142B RID: 70699 RVA: 0x000941D3 File Offset: 0x000923D3
		public unsafe GadgetsModel.OnSlottedItemCountChangedDelegate SlottedItemCountChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_SlottedItemCountChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetsModel.OnSlottedItemCountChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_SlottedItemCountChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700595D RID: 22877
		// (get) Token: 0x0601142C RID: 70700 RVA: 0x0045C7A8 File Offset: 0x0045A9A8
		// (set) Token: 0x0601142D RID: 70701 RVA: 0x000941F2 File Offset: 0x000923F2
		public unsafe GadgetsModel.OnSlotValueChangedDelegate SlotValueChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_SlotValueChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetsModel.OnSlotValueChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_SlotValueChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700595E RID: 22878
		// (get) Token: 0x0601142E RID: 70702 RVA: 0x0045C7D8 File Offset: 0x0045A9D8
		// (set) Token: 0x0601142F RID: 70703 RVA: 0x00094211 File Offset: 0x00092411
		public unsafe Action<IdentifiableType, int> IngredientCountChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_IngredientCountChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_IngredientCountChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700595F RID: 22879
		// (get) Token: 0x06011430 RID: 70704 RVA: 0x0045C808 File Offset: 0x0045AA08
		// (set) Token: 0x06011431 RID: 70705 RVA: 0x00094230 File Offset: 0x00092430
		public unsafe ObservableValue<int> _SelectedSlotIndex_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr__SelectedSlotIndex_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableValue<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr__SelectedSlotIndex_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005960 RID: 22880
		// (get) Token: 0x06011432 RID: 70706 RVA: 0x0045C838 File Offset: 0x0045AA38
		// (set) Token: 0x06011433 RID: 70707 RVA: 0x0009424F File Offset: 0x0009244F
		public unsafe HashSet<GadgetDefinition> blueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_blueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<GadgetDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_blueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005961 RID: 22881
		// (get) Token: 0x06011434 RID: 70708 RVA: 0x0045C868 File Offset: 0x0045AA68
		// (set) Token: 0x06011435 RID: 70709 RVA: 0x0009426E File Offset: 0x0009246E
		public unsafe HashSet<GadgetDefinition> availBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_availBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<GadgetDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_availBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005962 RID: 22882
		// (get) Token: 0x06011436 RID: 70710 RVA: 0x0045C898 File Offset: 0x0045AA98
		// (set) Token: 0x06011437 RID: 70711 RVA: 0x0009428D File Offset: 0x0009248D
		public unsafe HashSet<GadgetDefinition> registeredBlueprints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_registeredBlueprints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<GadgetDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_registeredBlueprints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005963 RID: 22883
		// (get) Token: 0x06011438 RID: 70712 RVA: 0x0045C8C8 File Offset: 0x0045AAC8
		// (set) Token: 0x06011439 RID: 70713 RVA: 0x000942AC File Offset: 0x000924AC
		public unsafe Dictionary<IdentifiableType, int> _itemCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr__itemCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<IdentifiableType, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr__itemCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005964 RID: 22884
		// (get) Token: 0x0601143A RID: 70714 RVA: 0x0045C8F8 File Offset: 0x0045AAF8
		// (set) Token: 0x0601143B RID: 70715 RVA: 0x000942CB File Offset: 0x000924CB
		public unsafe Dictionary<GadgetDefinition, int> placedGadgetCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_placedGadgetCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<GadgetDefinition, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_placedGadgetCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005965 RID: 22885
		// (get) Token: 0x0601143C RID: 70716 RVA: 0x0045C928 File Offset: 0x0045AB28
		// (set) Token: 0x0601143D RID: 70717 RVA: 0x000942EA File Offset: 0x000924EA
		public unsafe ObservableArray<GadgetDefinition> _favorites
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr__favorites);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableArray<GadgetDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr__favorites), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005966 RID: 22886
		// (get) Token: 0x0601143E RID: 70718 RVA: 0x0045C958 File Offset: 0x0045AB58
		// (set) Token: 0x0601143F RID: 70719 RVA: 0x00094309 File Offset: 0x00092509
		public unsafe ObservableValue<GadgetDefinition> _lockedSlot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr__lockedSlot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObservableValue<GadgetDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr__lockedSlot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005967 RID: 22887
		// (get) Token: 0x06011440 RID: 70720 RVA: 0x0045C988 File Offset: 0x0045AB88
		// (set) Token: 0x06011441 RID: 70721 RVA: 0x00094328 File Offset: 0x00092528
		public unsafe GadgetsModel.Participant participant
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_participant);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetsModel.Participant>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.NativeFieldInfoPtr_participant), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B314 RID: 45844
		private static readonly IntPtr NativeFieldInfoPtr_MAX_FAVORITES_COUNT;

		// Token: 0x0400B315 RID: 45845
		private static readonly IntPtr NativeFieldInfoPtr_HAS_LOCKED_GADGET;

		// Token: 0x0400B316 RID: 45846
		private static readonly IntPtr NativeFieldInfoPtr_LOCKED_GADGET_INDEX;

		// Token: 0x0400B317 RID: 45847
		private static readonly IntPtr NativeFieldInfoPtr_TOTAL_SLOT_COUNT;

		// Token: 0x0400B318 RID: 45848
		private static readonly IntPtr NativeFieldInfoPtr_SlottedItemCountChanged;

		// Token: 0x0400B319 RID: 45849
		private static readonly IntPtr NativeFieldInfoPtr_SlotValueChanged;

		// Token: 0x0400B31A RID: 45850
		private static readonly IntPtr NativeFieldInfoPtr_IngredientCountChanged;

		// Token: 0x0400B31B RID: 45851
		private static readonly IntPtr NativeFieldInfoPtr__SelectedSlotIndex_k__BackingField;

		// Token: 0x0400B31C RID: 45852
		private static readonly IntPtr NativeFieldInfoPtr_blueprints;

		// Token: 0x0400B31D RID: 45853
		private static readonly IntPtr NativeFieldInfoPtr_availBlueprints;

		// Token: 0x0400B31E RID: 45854
		private static readonly IntPtr NativeFieldInfoPtr_registeredBlueprints;

		// Token: 0x0400B31F RID: 45855
		private static readonly IntPtr NativeFieldInfoPtr__itemCounts;

		// Token: 0x0400B320 RID: 45856
		private static readonly IntPtr NativeFieldInfoPtr_placedGadgetCounts;

		// Token: 0x0400B321 RID: 45857
		private static readonly IntPtr NativeFieldInfoPtr__favorites;

		// Token: 0x0400B322 RID: 45858
		private static readonly IntPtr NativeFieldInfoPtr__lockedSlot;

		// Token: 0x0400B323 RID: 45859
		private static readonly IntPtr NativeFieldInfoPtr_participant;

		// Token: 0x0400B324 RID: 45860
		private static readonly IntPtr NativeMethodInfoPtr_add_SlotValueChanged_Public_add_Void_OnSlotValueChangedDelegate_0;

		// Token: 0x0400B325 RID: 45861
		private static readonly IntPtr NativeMethodInfoPtr_remove_SlotValueChanged_Public_rem_Void_OnSlotValueChangedDelegate_0;

		// Token: 0x0400B326 RID: 45862
		private static readonly IntPtr NativeMethodInfoPtr_add_IngredientCountChanged_Public_add_Void_Action_2_IdentifiableType_Int32_0;

		// Token: 0x0400B327 RID: 45863
		private static readonly IntPtr NativeMethodInfoPtr_remove_IngredientCountChanged_Public_rem_Void_Action_2_IdentifiableType_Int32_0;

		// Token: 0x0400B328 RID: 45864
		private static readonly IntPtr NativeMethodInfoPtr_get_SelectedSlotIndex_Public_get_ObservableValue_1_Int32_0;

		// Token: 0x0400B329 RID: 45865
		private static readonly IntPtr NativeMethodInfoPtr_get_Favorites_Public_get_IReadOnlyObservableArray_1_GadgetDefinition_0;

		// Token: 0x0400B32A RID: 45866
		private static readonly IntPtr NativeMethodInfoPtr_get_LockedSlot_Public_get_ObservableValue_1_GadgetDefinition_0;

		// Token: 0x0400B32B RID: 45867
		private static readonly IntPtr NativeMethodInfoPtr_get_AllPlayerSlots_Public_get_IEnumerable_1_GadgetDefinition_0;

		// Token: 0x0400B32C RID: 45868
		private static readonly IntPtr NativeMethodInfoPtr_get_AllPlayerSlotsIndexed_Public_get_IEnumerable_1_KeyValuePair_2_Int32_GadgetDefinition_0;

		// Token: 0x0400B32D RID: 45869
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400B32E RID: 45870
		private static readonly IntPtr NativeMethodInfoPtr_HandleLockedSlotChanged_Private_Void_GadgetDefinition_GadgetDefinition_0;

		// Token: 0x0400B32F RID: 45871
		private static readonly IntPtr NativeMethodInfoPtr_HandleFavoriteChanged_Private_Void_Int32_GadgetDefinition_GadgetDefinition_0;

		// Token: 0x0400B330 RID: 45872
		private static readonly IntPtr NativeMethodInfoPtr_SetParticipant_Public_Void_Participant_0;

		// Token: 0x0400B331 RID: 45873
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_0;

		// Token: 0x0400B332 RID: 45874
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B333 RID: 45875
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x0400B334 RID: 45876
		private static readonly IntPtr NativeMethodInfoPtr_InitInitialBlueprints_Private_Void_0;

		// Token: 0x0400B335 RID: 45877
		private static readonly IntPtr NativeMethodInfoPtr_RegisterBlueprint_Public_Void_GadgetDefinition_0;

		// Token: 0x0400B336 RID: 45878
		private static readonly IntPtr NativeMethodInfoPtr_GetCount_Public_Int32_IdentifiableType_0;

		// Token: 0x0400B337 RID: 45879
		private static readonly IntPtr NativeMethodInfoPtr_SetCount_Public_Void_IdentifiableType_Int32_0;

		// Token: 0x0400B338 RID: 45880
		private static readonly IntPtr NativeMethodInfoPtr_OnCountChanged_Private_Void_Int32_Int32_0;

		// Token: 0x0400B339 RID: 45881
		private static readonly IntPtr NativeMethodInfoPtr_SetFavorite_Public_Void_Int32_GadgetDefinition_0;

		// Token: 0x0400B33A RID: 45882
		private static readonly IntPtr NativeMethodInfoPtr_ClearFavorite_Public_Void_Int32_0;

		// Token: 0x0400B33B RID: 45883
		private static readonly IntPtr NativeMethodInfoPtr_ClearPlayerSlot_Public_Void_Int32_0;

		// Token: 0x0400B33C RID: 45884
		private static readonly IntPtr NativeMethodInfoPtr_SetLockedGadgetIfNotFavorite_Public_Void_GadgetDefinition_0;

		// Token: 0x0400B33D RID: 45885
		private static readonly IntPtr NativeMethodInfoPtr_TrySelectGadget_Public_Boolean_GadgetDefinition_0;

		// Token: 0x0400B33E RID: 45886
		private static readonly IntPtr NativeMethodInfoPtr_ClearLockedGadget_Public_Void_0;

		// Token: 0x0400B33F RID: 45887
		private static readonly IntPtr NativeMethodInfoPtr_GetSlottedGadget_Public_GadgetDefinition_Int32_0;

		// Token: 0x0400B340 RID: 45888
		private static readonly IntPtr NativeMethodInfoPtr_GetSelectedGadget_Public_GadgetDefinition_0;

		// Token: 0x0400B341 RID: 45889
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_List_1_GadgetDefinition_List_1_GadgetDefinition_Dictionary_2_IdentifiableType_Int32_List_1_GadgetDefinition_0;

		// Token: 0x0400B342 RID: 45890
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_List_1_Int32_byref_List_1_Int32_byref_List_1_Int32_byref_Dictionary_2_Int32_Int32_ISaveReferenceTranslation_0;

		// Token: 0x0200186D RID: 6253
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019B24 RID: 105252 RVA: 0x000D6ADD File Offset: 0x000D4CDD
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<GadgetsModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "Participant");
				GadgetsModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GadgetsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.Participant>.NativeClassPtr, 100697146);
				GadgetsModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GadgetsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.Participant>.NativeClassPtr, 100697147);
			}

			// Token: 0x06019B25 RID: 105253 RVA: 0x005FA30C File Offset: 0x005F850C
			[CallerCount(0)]
			public unsafe virtual void InitModel(GadgetsModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetsModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GadgetsModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B26 RID: 105254 RVA: 0x005FA35C File Offset: 0x005F855C
			[CallerCount(0)]
			public unsafe virtual void SetModel(GadgetsModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetsModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GadgetsModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B27 RID: 105255 RVA: 0x000D6B1B File Offset: 0x000D4D1B
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010977 RID: 67959
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GadgetsModel_0;

			// Token: 0x04010978 RID: 67960
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GadgetsModel_0;
		}

		// Token: 0x0200186E RID: 6254
		public sealed class OnSlottedItemCountChangedDelegate : MulticastDelegate
		{
			// Token: 0x06019B28 RID: 105256 RVA: 0x005FA3AC File Offset: 0x005F85AC
			// Note: this type is marked as 'beforefieldinit'.
			static OnSlottedItemCountChangedDelegate()
			{
				Il2CppClassPointerStore<GadgetsModel.OnSlottedItemCountChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "OnSlottedItemCountChangedDelegate");
				GadgetsModel.OnSlottedItemCountChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.OnSlottedItemCountChangedDelegate>.NativeClassPtr, 100697148);
				GadgetsModel.OnSlottedItemCountChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.OnSlottedItemCountChangedDelegate>.NativeClassPtr, 100697149);
				GadgetsModel.OnSlottedItemCountChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.OnSlottedItemCountChangedDelegate>.NativeClassPtr, 100697150);
				GadgetsModel.OnSlottedItemCountChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.OnSlottedItemCountChangedDelegate>.NativeClassPtr, 100697151);
			}

			// Token: 0x06019B29 RID: 105257 RVA: 0x005FA420 File Offset: 0x005F8620
			[CallerCount(221)]
			[CachedScanResults(RefRangeStart = 199035, RefRangeEnd = 199256, XrefRangeStart = 199035, XrefRangeEnd = 199256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnSlottedItemCountChangedDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetsModel.OnSlottedItemCountChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.OnSlottedItemCountChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B2A RID: 105258 RVA: 0x005FA47C File Offset: 0x005F867C
			[CallerCount(0)]
			public unsafe void Invoke(int slottedIndex, int newCount)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref slottedIndex;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.OnSlottedItemCountChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B2B RID: 105259 RVA: 0x005FA4C8 File Offset: 0x005F86C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(int slottedIndex, int newCount, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref slottedIndex;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.OnSlottedItemCountChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019B2C RID: 105260 RVA: 0x005FA548 File Offset: 0x005F8748
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.OnSlottedItemCountChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B2D RID: 105261 RVA: 0x000D6B24 File Offset: 0x000D4D24
			public OnSlottedItemCountChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019B2E RID: 105262 RVA: 0x000D6B2D File Offset: 0x000D4D2D
			public static implicit operator GadgetsModel.OnSlottedItemCountChangedDelegate(Action<int, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<GadgetsModel.OnSlottedItemCountChangedDelegate>(A_0);
			}

			// Token: 0x06019B2F RID: 105263 RVA: 0x000D6B35 File Offset: 0x000D4D35
			public static GadgetsModel.OnSlottedItemCountChangedDelegate operator +(GadgetsModel.OnSlottedItemCountChangedDelegate A_0, GadgetsModel.OnSlottedItemCountChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<GadgetsModel.OnSlottedItemCountChangedDelegate>();
			}

			// Token: 0x06019B30 RID: 105264 RVA: 0x000D6B43 File Offset: 0x000D4D43
			public static GadgetsModel.OnSlottedItemCountChangedDelegate operator -(GadgetsModel.OnSlottedItemCountChangedDelegate A_0, GadgetsModel.OnSlottedItemCountChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<GadgetsModel.OnSlottedItemCountChangedDelegate>();
				}
				return result;
			}

			// Token: 0x04010979 RID: 67961
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0401097A RID: 67962
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_0;

			// Token: 0x0401097B RID: 67963
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_AsyncCallback_Object_0;

			// Token: 0x0401097C RID: 67964
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200186F RID: 6255
		public sealed class OnSlotValueChangedDelegate : MulticastDelegate
		{
			// Token: 0x06019B31 RID: 105265 RVA: 0x005FA58C File Offset: 0x005F878C
			// Note: this type is marked as 'beforefieldinit'.
			static OnSlotValueChangedDelegate()
			{
				Il2CppClassPointerStore<GadgetsModel.OnSlotValueChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "OnSlotValueChangedDelegate");
				GadgetsModel.OnSlotValueChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.OnSlotValueChangedDelegate>.NativeClassPtr, 100697152);
				GadgetsModel.OnSlotValueChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_GadgetDefinition_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.OnSlotValueChangedDelegate>.NativeClassPtr, 100697153);
				GadgetsModel.OnSlotValueChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_GadgetDefinition_GadgetDefinition_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.OnSlotValueChangedDelegate>.NativeClassPtr, 100697154);
				GadgetsModel.OnSlotValueChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.OnSlotValueChangedDelegate>.NativeClassPtr, 100697155);
			}

			// Token: 0x06019B32 RID: 105266 RVA: 0x005FA600 File Offset: 0x005F8800
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 128871, RefRangeEnd = 128878, XrefRangeStart = 128871, XrefRangeEnd = 128878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnSlotValueChangedDelegate(Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetsModel.OnSlotValueChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.OnSlotValueChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B33 RID: 105267 RVA: 0x005FA65C File Offset: 0x005F885C
			[CallerCount(0)]
			public unsafe void Invoke(int slottedIndex, GadgetDefinition oldValue, GadgetDefinition newValue)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref slottedIndex;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldValue);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.OnSlotValueChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_GadgetDefinition_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B34 RID: 105268 RVA: 0x005FA6C0 File Offset: 0x005F88C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(int slottedIndex, GadgetDefinition oldValue, GadgetDefinition newValue, AsyncCallback callback, Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref slottedIndex;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(oldValue);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newValue);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.OnSlotValueChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_GadgetDefinition_GadgetDefinition_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019B35 RID: 105269 RVA: 0x005FA758 File Offset: 0x005F8958
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.OnSlotValueChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B36 RID: 105270 RVA: 0x000D6B54 File Offset: 0x000D4D54
			public OnSlotValueChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019B37 RID: 105271 RVA: 0x000D6B5D File Offset: 0x000D4D5D
			public static implicit operator GadgetsModel.OnSlotValueChangedDelegate(Action<int, GadgetDefinition, GadgetDefinition> A_0)
			{
				return DelegateSupport.ConvertDelegate<GadgetsModel.OnSlotValueChangedDelegate>(A_0);
			}

			// Token: 0x06019B38 RID: 105272 RVA: 0x000D6B65 File Offset: 0x000D4D65
			public static GadgetsModel.OnSlotValueChangedDelegate operator +(GadgetsModel.OnSlotValueChangedDelegate A_0, GadgetsModel.OnSlotValueChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<GadgetsModel.OnSlotValueChangedDelegate>();
			}

			// Token: 0x06019B39 RID: 105273 RVA: 0x000D6B73 File Offset: 0x000D4D73
			public static GadgetsModel.OnSlotValueChangedDelegate operator -(GadgetsModel.OnSlotValueChangedDelegate A_0, GadgetsModel.OnSlotValueChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<GadgetsModel.OnSlotValueChangedDelegate>();
				}
				return result;
			}

			// Token: 0x0401097D RID: 67965
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0401097E RID: 67966
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_GadgetDefinition_GadgetDefinition_0;

			// Token: 0x0401097F RID: 67967
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_GadgetDefinition_GadgetDefinition_AsyncCallback_Object_0;

			// Token: 0x04010980 RID: 67968
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02001870 RID: 6256
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.GadgetsModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019B3A RID: 105274 RVA: 0x005FA79C File Offset: 0x005F899C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GadgetsModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetsModel.__c>.NativeClassPtr);
				GadgetsModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel.__c>.NativeClassPtr, "<>9");
				GadgetsModel.__c.NativeFieldInfoPtr___9__54_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel.__c>.NativeClassPtr, "<>9__54_1");
				GadgetsModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.__c>.NativeClassPtr, 100697157);
				GadgetsModel.__c.NativeMethodInfoPtr__Pull_b__54_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.__c>.NativeClassPtr, 100697158);
			}

			// Token: 0x06019B3B RID: 105275 RVA: 0x005FA818 File Offset: 0x005F8A18
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetsModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B3C RID: 105276 RVA: 0x005FA854 File Offset: 0x005F8A54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345281, XrefRangeEnd = 345282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__54_1(KeyValuePair<IdentifiableType, int> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.__c.NativeMethodInfoPtr__Pull_b__54_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B3D RID: 105277 RVA: 0x000D6B84 File Offset: 0x000D4D84
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082F1 RID: 33521
			// (get) Token: 0x06019B3E RID: 105278 RVA: 0x005FA8A8 File Offset: 0x005F8AA8
			// (set) Token: 0x06019B3F RID: 105279 RVA: 0x000D6B8D File Offset: 0x000D4D8D
			public unsafe static GadgetsModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetsModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetsModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetsModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082F2 RID: 33522
			// (get) Token: 0x06019B40 RID: 105280 RVA: 0x005FA8D0 File Offset: 0x005F8AD0
			// (set) Token: 0x06019B41 RID: 105281 RVA: 0x000D6B9F File Offset: 0x000D4D9F
			public unsafe static Func<KeyValuePair<IdentifiableType, int>, int> __9__54_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetsModel.__c.NativeFieldInfoPtr___9__54_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<IdentifiableType, int>, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetsModel.__c.NativeFieldInfoPtr___9__54_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010981 RID: 67969
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010982 RID: 67970
			private static readonly IntPtr NativeFieldInfoPtr___9__54_1;

			// Token: 0x04010983 RID: 67971
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010984 RID: 67972
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__54_1_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0;
		}

		// Token: 0x02001871 RID: 6257
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.GadgetsModel+<>c__DisplayClass48_0")]
		public sealed class __c__DisplayClass48_0 : Object
		{
			// Token: 0x06019B42 RID: 105282 RVA: 0x005FA8F8 File Offset: 0x005F8AF8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass48_0()
			{
				Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass48_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "<>c__DisplayClass48_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass48_0>.NativeClassPtr);
				GadgetsModel.__c__DisplayClass48_0.NativeFieldInfoPtr_gadgetDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass48_0>.NativeClassPtr, "gadgetDefinition");
				GadgetsModel.__c__DisplayClass48_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass48_0>.NativeClassPtr, 100697159);
				GadgetsModel.__c__DisplayClass48_0.NativeMethodInfoPtr__SetLockedGadgetIfNotFavorite_b__0_Internal_Boolean_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass48_0>.NativeClassPtr, 100697160);
			}

			// Token: 0x06019B43 RID: 105283 RVA: 0x005FA960 File Offset: 0x005F8B60
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass48_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass48_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.__c__DisplayClass48_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B44 RID: 105284 RVA: 0x005FA99C File Offset: 0x005F8B9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _SetLockedGadgetIfNotFavorite_b__0(GadgetDefinition definition)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.__c__DisplayClass48_0.NativeMethodInfoPtr__SetLockedGadgetIfNotFavorite_b__0_Internal_Boolean_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B45 RID: 105285 RVA: 0x000D6BB1 File Offset: 0x000D4DB1
			public __c__DisplayClass48_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082F3 RID: 33523
			// (get) Token: 0x06019B46 RID: 105286 RVA: 0x005FA9EC File Offset: 0x005F8BEC
			// (set) Token: 0x06019B47 RID: 105287 RVA: 0x000D6BBA File Offset: 0x000D4DBA
			public unsafe GadgetDefinition gadgetDefinition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.__c__DisplayClass48_0.NativeFieldInfoPtr_gadgetDefinition);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.__c__DisplayClass48_0.NativeFieldInfoPtr_gadgetDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010985 RID: 67973
			private static readonly IntPtr NativeFieldInfoPtr_gadgetDefinition;

			// Token: 0x04010986 RID: 67974
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010987 RID: 67975
			private static readonly IntPtr NativeMethodInfoPtr__SetLockedGadgetIfNotFavorite_b__0_Internal_Boolean_GadgetDefinition_0;
		}

		// Token: 0x02001872 RID: 6258
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.GadgetsModel+<>c__DisplayClass54_0")]
		public sealed class __c__DisplayClass54_0 : Object
		{
			// Token: 0x06019B48 RID: 105288 RVA: 0x005FAA1C File Offset: 0x005F8C1C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass54_0()
			{
				Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass54_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "<>c__DisplayClass54_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass54_0>.NativeClassPtr);
				GadgetsModel.__c__DisplayClass54_0.NativeFieldInfoPtr_lookups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass54_0>.NativeClassPtr, "lookups");
				GadgetsModel.__c__DisplayClass54_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass54_0>.NativeClassPtr, 100697161);
				GadgetsModel.__c__DisplayClass54_0.NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass54_0>.NativeClassPtr, 100697162);
			}

			// Token: 0x06019B49 RID: 105289 RVA: 0x005FAA84 File Offset: 0x005F8C84
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass54_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetsModel.__c__DisplayClass54_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.__c__DisplayClass54_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B4A RID: 105290 RVA: 0x005FAAC0 File Offset: 0x005F8CC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345282, XrefRangeEnd = 345287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _Pull_b__0(KeyValuePair<IdentifiableType, int> kv)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(kv));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel.__c__DisplayClass54_0.NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B4B RID: 105291 RVA: 0x000D6BD9 File Offset: 0x000D4DD9
			public __c__DisplayClass54_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082F4 RID: 33524
			// (get) Token: 0x06019B4C RID: 105292 RVA: 0x005FAB14 File Offset: 0x005F8D14
			// (set) Token: 0x06019B4D RID: 105293 RVA: 0x000D6BE2 File Offset: 0x000D4DE2
			public unsafe ISaveReferenceTranslation lookups
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.__c__DisplayClass54_0.NativeFieldInfoPtr_lookups);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISaveReferenceTranslation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel.__c__DisplayClass54_0.NativeFieldInfoPtr_lookups), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010988 RID: 67976
			private static readonly IntPtr NativeFieldInfoPtr_lookups;

			// Token: 0x04010989 RID: 67977
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401098A RID: 67978
			private static readonly IntPtr NativeMethodInfoPtr__Pull_b__0_Internal_Int32_KeyValuePair_2_IdentifiableType_Int32_0;
		}

		// Token: 0x02001873 RID: 6259
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.GadgetsModel+<get_AllPlayerSlots>d__29")]
		public sealed class _get_AllPlayerSlots_d__29 : Object
		{
			// Token: 0x06019B4E RID: 105294 RVA: 0x005FAB44 File Offset: 0x005F8D44
			// Note: this type is marked as 'beforefieldinit'.
			static _get_AllPlayerSlots_d__29()
			{
				Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "<get_AllPlayerSlots>d__29");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr);
				GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, "<>1__state");
				GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, "<>2__current");
				GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, "<>l__initialThreadId");
				GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, "<>4__this");
				GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, "<>7__wrap1");
				GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, 100697163);
				GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, 100697164);
				GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, 100697165);
				GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, 100697166);
				GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_GadgetDefinition__get_Current_Private_Virtual_Final_New_get_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, 100697167);
				GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, 100697168);
				GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, 100697169);
				GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_GadgetDefinition__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, 100697170);
				GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr, 100697171);
			}

			// Token: 0x06019B4F RID: 105295 RVA: 0x005FAC88 File Offset: 0x005F8E88
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _get_AllPlayerSlots_d__29(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlots_d__29>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B50 RID: 105296 RVA: 0x005FACD0 File Offset: 0x005F8ED0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 345292, RefRangeEnd = 345293, XrefRangeStart = 345287, XrefRangeEnd = 345292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B51 RID: 105297 RVA: 0x005FAD04 File Offset: 0x005F8F04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345293, XrefRangeEnd = 345316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B52 RID: 105298 RVA: 0x005FAD40 File Offset: 0x005F8F40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345316, XrefRangeEnd = 345319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170082FA RID: 33530
			// (get) Token: 0x06019B53 RID: 105299 RVA: 0x005FAD74 File Offset: 0x005F8F74
			public unsafe GadgetDefinition Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_GadgetDefinition__get_Current_Private_Virtual_Final_New_get_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
				}
			}

			// Token: 0x06019B54 RID: 105300 RVA: 0x005FADB4 File Offset: 0x005F8FB4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345319, XrefRangeEnd = 345324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170082FB RID: 33531
			// (get) Token: 0x06019B55 RID: 105301 RVA: 0x005FADE8 File Offset: 0x005F8FE8
			public unsafe Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06019B56 RID: 105302 RVA: 0x005FAE28 File Offset: 0x005F9028
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345324, XrefRangeEnd = 345326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<GadgetDefinition> System_Collections_Generic_IEnumerable_GadgetDefinition__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_GadgetDefinition__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<GadgetDefinition>>(intPtr3) : null;
			}

			// Token: 0x06019B57 RID: 105303 RVA: 0x005FAE68 File Offset: 0x005F9068
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlots_d__29.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06019B58 RID: 105304 RVA: 0x000D6C01 File Offset: 0x000D4E01
			public _get_AllPlayerSlots_d__29(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082F5 RID: 33525
			// (get) Token: 0x06019B59 RID: 105305 RVA: 0x005FAEA8 File Offset: 0x005F90A8
			// (set) Token: 0x06019B5A RID: 105306 RVA: 0x000D6C0A File Offset: 0x000D4E0A
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170082F6 RID: 33526
			// (get) Token: 0x06019B5B RID: 105307 RVA: 0x005FAED0 File Offset: 0x005F90D0
			// (set) Token: 0x06019B5C RID: 105308 RVA: 0x000D6C25 File Offset: 0x000D4E25
			public unsafe GadgetDefinition __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082F7 RID: 33527
			// (get) Token: 0x06019B5D RID: 105309 RVA: 0x005FAF00 File Offset: 0x005F9100
			// (set) Token: 0x06019B5E RID: 105310 RVA: 0x000D6C44 File Offset: 0x000D4E44
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x170082F8 RID: 33528
			// (get) Token: 0x06019B5F RID: 105311 RVA: 0x005FAF28 File Offset: 0x005F9128
			// (set) Token: 0x06019B60 RID: 105312 RVA: 0x000D6C5F File Offset: 0x000D4E5F
			public unsafe GadgetsModel __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetsModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082F9 RID: 33529
			// (get) Token: 0x06019B61 RID: 105313 RVA: 0x005FAF58 File Offset: 0x005F9158
			// (set) Token: 0x06019B62 RID: 105314 RVA: 0x000D6C7E File Offset: 0x000D4E7E
			public unsafe IEnumerator<GadgetDefinition> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<GadgetDefinition>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlots_d__29.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401098B RID: 67979
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0401098C RID: 67980
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0401098D RID: 67981
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x0401098E RID: 67982
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0401098F RID: 67983
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x04010990 RID: 67984
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04010991 RID: 67985
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010992 RID: 67986
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04010993 RID: 67987
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04010994 RID: 67988
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_GadgetDefinition__get_Current_Private_Virtual_Final_New_get_GadgetDefinition_0;

			// Token: 0x04010995 RID: 67989
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010996 RID: 67990
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04010997 RID: 67991
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_GadgetDefinition__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_GadgetDefinition_0;

			// Token: 0x04010998 RID: 67992
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x02001874 RID: 6260
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.GadgetsModel+<get_AllPlayerSlotsIndexed>d__31")]
		public sealed class _get_AllPlayerSlotsIndexed_d__31 : Object
		{
			// Token: 0x06019B63 RID: 105315 RVA: 0x005FAF88 File Offset: 0x005F9188
			// Note: this type is marked as 'beforefieldinit'.
			static _get_AllPlayerSlotsIndexed_d__31()
			{
				Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetsModel>.NativeClassPtr, "<get_AllPlayerSlotsIndexed>d__31");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr);
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, "<>1__state");
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, "<>2__current");
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, "<>l__initialThreadId");
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, "<>4__this");
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr__i_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, "<i>5__2");
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, 100697172);
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, 100697173);
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, 100697174);
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_get_KeyValuePair_2_Int32_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, 100697175);
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, 100697176);
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, 100697177);
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_Int32_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, 100697178);
				GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr, 100697179);
			}

			// Token: 0x06019B64 RID: 105316 RVA: 0x005FB0B8 File Offset: 0x005F92B8
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 171391, RefRangeEnd = 171411, XrefRangeStart = 171391, XrefRangeEnd = 171411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _get_AllPlayerSlotsIndexed_d__31(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetsModel._get_AllPlayerSlotsIndexed_d__31>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B65 RID: 105317 RVA: 0x005FB100 File Offset: 0x005F9300
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B66 RID: 105318 RVA: 0x005FB134 File Offset: 0x005F9334
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345326, XrefRangeEnd = 345330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17008301 RID: 33537
			// (get) Token: 0x06019B67 RID: 105319 RVA: 0x005FB170 File Offset: 0x005F9370
			public unsafe KeyValuePair<int, GadgetDefinition> prop_KeyValuePair_2_Int32_GadgetDefinition_0
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr;
					IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_get_KeyValuePair_2_Int32_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
					Il2CppException.RaiseExceptionIfNecessary(intPtr);
					return new KeyValuePair<int, GadgetDefinition>(pointer);
				}
			}

			// Token: 0x06019B68 RID: 105320 RVA: 0x005FB1A8 File Offset: 0x005F93A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345330, XrefRangeEnd = 345335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17008302 RID: 33538
			// (get) Token: 0x06019B69 RID: 105321 RVA: 0x005FB1DC File Offset: 0x005F93DC
			public unsafe Object Current
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345335, XrefRangeEnd = 345338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06019B6A RID: 105322 RVA: 0x005FB21C File Offset: 0x005F941C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345338, XrefRangeEnd = 345340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<KeyValuePair<int, GadgetDefinition>> Method_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_Int32_GadgetDefinition_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_Int32_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<KeyValuePair<int, GadgetDefinition>>>(intPtr3) : null;
			}

			// Token: 0x06019B6B RID: 105323 RVA: 0x005FB25C File Offset: 0x005F945C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06019B6C RID: 105324 RVA: 0x000D6C9D File Offset: 0x000D4E9D
			public _get_AllPlayerSlotsIndexed_d__31(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082FC RID: 33532
			// (get) Token: 0x06019B6D RID: 105325 RVA: 0x005FB29C File Offset: 0x005F949C
			// (set) Token: 0x06019B6E RID: 105326 RVA: 0x000D6CA6 File Offset: 0x000D4EA6
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170082FD RID: 33533
			// (get) Token: 0x06019B6F RID: 105327 RVA: 0x005FB2C4 File Offset: 0x005F94C4
			// (set) Token: 0x06019B70 RID: 105328 RVA: 0x000D6CC1 File Offset: 0x000D4EC1
			public KeyValuePair<int, GadgetDefinition> __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___2__current);
					return new KeyValuePair<int, GadgetDefinition>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<KeyValuePair<int, GadgetDefinition>>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___2__current), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<KeyValuePair<int, GadgetDefinition>>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170082FE RID: 33534
			// (get) Token: 0x06019B71 RID: 105329 RVA: 0x005FB2F4 File Offset: 0x005F94F4
			// (set) Token: 0x06019B72 RID: 105330 RVA: 0x000D6CEF File Offset: 0x000D4EEF
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x170082FF RID: 33535
			// (get) Token: 0x06019B73 RID: 105331 RVA: 0x005FB31C File Offset: 0x005F951C
			// (set) Token: 0x06019B74 RID: 105332 RVA: 0x000D6D0A File Offset: 0x000D4F0A
			public unsafe GadgetsModel __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetsModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008300 RID: 33536
			// (get) Token: 0x06019B75 RID: 105333 RVA: 0x005FB34C File Offset: 0x005F954C
			// (set) Token: 0x06019B76 RID: 105334 RVA: 0x000D6D29 File Offset: 0x000D4F29
			public unsafe int _i_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr__i_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetsModel._get_AllPlayerSlotsIndexed_d__31.NativeFieldInfoPtr__i_5__2)) = value;
				}
			}

			// Token: 0x04010999 RID: 67993
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0401099A RID: 67994
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0401099B RID: 67995
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x0401099C RID: 67996
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0401099D RID: 67997
			private static readonly IntPtr NativeFieldInfoPtr__i_5__2;

			// Token: 0x0401099E RID: 67998
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0401099F RID: 67999
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040109A0 RID: 68000
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040109A1 RID: 68001
			private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_get_KeyValuePair_2_Int32_GadgetDefinition_0;

			// Token: 0x040109A2 RID: 68002
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040109A3 RID: 68003
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040109A4 RID: 68004
			private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Virtual_Final_New_IEnumerator_1_KeyValuePair_2_Int32_GadgetDefinition_0;

			// Token: 0x040109A5 RID: 68005
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
