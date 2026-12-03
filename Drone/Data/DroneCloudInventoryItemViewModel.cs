using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.Drone.Cloud;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x02000891 RID: 2193
	public class DroneCloudInventoryItemViewModel : Il2CppSystem.Object
	{
		// Token: 0x0600B217 RID: 45591 RVA: 0x0031E55C File Offset: 0x0031C75C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneCloudInventoryItemViewModel()
		{
			Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneCloudInventoryItemViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr);
			DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_CountChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, "CountChanged");
			DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_ItemStateChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, "ItemStateChanged");
			DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_DroneExtractionStateChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, "DroneExtractionStateChanged");
			DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_Item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, "Item");
			DroneCloudInventoryItemViewModel.NativeFieldInfoPtr__cloudModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, "_cloudModel");
			DroneCloudInventoryItemViewModel.NativeFieldInfoPtr__canManageInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, "_canManageInventory");
			DroneCloudInventoryItemViewModel.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, "_count");
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_add_CountChanged_Public_add_Void_CountChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685106);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_remove_CountChanged_Public_rem_Void_CountChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685107);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_add_ItemStateChanged_Public_add_Void_Action_1_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685108);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_remove_ItemStateChanged_Public_rem_Void_Action_1_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685109);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_add_DroneExtractionStateChanged_Public_add_Void_DroneExtractionStateDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685110);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_remove_DroneExtractionStateChanged_Public_rem_Void_DroneExtractionStateDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685111);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685112);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_DroneCloudModel_Boolean_DroneExtractionStateDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685113);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_UpdateCount_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685114);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_CanManageItem_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685115);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_CheckCanWithdrawItem_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685116);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_CheckCanSendItemToRefinery_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685117);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_CheckCanSendItemToMarket_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685118);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_GetIconOrHidden_Public_Sprite_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685119);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_GetDisplayNameOrHidden_Public_LocalizedString_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685120);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_CheckIfKnownItem_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685121);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_TryUnlockPediaEntry_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685122);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_WithdrawItem_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685123);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_SendToMarket_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685124);
			DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_SendToRefinery_Public_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, 100685125);
		}

		// Token: 0x0600B218 RID: 45592 RVA: 0x0031E7A8 File Offset: 0x0031C9A8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 226468, RefRangeEnd = 226470, XrefRangeStart = 226464, XrefRangeEnd = 226468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_CountChanged(DroneCloudInventoryItemViewModel.CountChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_add_CountChanged_Public_add_Void_CountChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B219 RID: 45593 RVA: 0x0031E7EC File Offset: 0x0031C9EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 226474, RefRangeEnd = 226477, XrefRangeStart = 226470, XrefRangeEnd = 226474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_CountChanged(DroneCloudInventoryItemViewModel.CountChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_remove_CountChanged_Public_rem_Void_CountChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B21A RID: 45594 RVA: 0x0031E830 File Offset: 0x0031CA30
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 226482, RefRangeEnd = 226484, XrefRangeStart = 226477, XrefRangeEnd = 226482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_ItemStateChanged(Action<DroneCloudInventoryItemViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_add_ItemStateChanged_Public_add_Void_Action_1_DroneCloudInventoryItemViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B21B RID: 45595 RVA: 0x0031E874 File Offset: 0x0031CA74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 226489, RefRangeEnd = 226492, XrefRangeStart = 226484, XrefRangeEnd = 226489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_ItemStateChanged(Action<DroneCloudInventoryItemViewModel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_remove_ItemStateChanged_Public_rem_Void_Action_1_DroneCloudInventoryItemViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B21C RID: 45596 RVA: 0x0031E8B8 File Offset: 0x0031CAB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226492, XrefRangeEnd = 226496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_DroneExtractionStateChanged(IDroneTaskAssignable.DroneExtractionStateDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_add_DroneExtractionStateChanged_Public_add_Void_DroneExtractionStateDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B21D RID: 45597 RVA: 0x0031E8FC File Offset: 0x0031CAFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226496, XrefRangeEnd = 226500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_DroneExtractionStateChanged(IDroneTaskAssignable.DroneExtractionStateDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_remove_DroneExtractionStateChanged_Public_rem_Void_DroneExtractionStateDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170037F5 RID: 14325
		// (get) Token: 0x0600B21E RID: 45598 RVA: 0x0031E940 File Offset: 0x0031CB40
		public unsafe int Count
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B21F RID: 45599 RVA: 0x0031E97C File Offset: 0x0031CB7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226500, XrefRangeEnd = 226509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCloudInventoryItemViewModel(IdentifiableType item, DroneCloudModel cloudModel, bool canManageInventory, IDroneTaskAssignable.DroneExtractionStateDelegate droneExtractionStateChanged) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cloudModel);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canManageInventory;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneExtractionStateChanged);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_DroneCloudModel_Boolean_DroneExtractionStateDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B220 RID: 45600 RVA: 0x0031E9FC File Offset: 0x0031CBFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 226510, RefRangeEnd = 226512, XrefRangeStart = 226509, XrefRangeEnd = 226510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCount(int newCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_UpdateCount_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B221 RID: 45601 RVA: 0x0031EA3C File Offset: 0x0031CC3C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 226516, RefRangeEnd = 226528, XrefRangeStart = 226512, XrefRangeEnd = 226516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanManageItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_CanManageItem_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B222 RID: 45602 RVA: 0x0031EA78 File Offset: 0x0031CC78
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 226530, RefRangeEnd = 226534, XrefRangeStart = 226528, XrefRangeEnd = 226530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCanWithdrawItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_CheckCanWithdrawItem_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B223 RID: 45603 RVA: 0x0031EAB4 File Offset: 0x0031CCB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226534, XrefRangeEnd = 226537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCanSendItemToRefinery()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_CheckCanSendItemToRefinery_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B224 RID: 45604 RVA: 0x0031EAF0 File Offset: 0x0031CCF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226537, XrefRangeEnd = 226538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckCanSendItemToMarket()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_CheckCanSendItemToMarket_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B225 RID: 45605 RVA: 0x0031EB2C File Offset: 0x0031CD2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226538, XrefRangeEnd = 226539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Sprite GetIconOrHidden(Sprite hiddenIcon)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(hiddenIcon);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_GetIconOrHidden_Public_Sprite_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
		}

		// Token: 0x0600B226 RID: 45606 RVA: 0x0031EB7C File Offset: 0x0031CD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226539, XrefRangeEnd = 226540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalizedString GetDisplayNameOrHidden(LocalizedString hiddenLabel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(hiddenLabel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_GetDisplayNameOrHidden_Public_LocalizedString_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600B227 RID: 45607 RVA: 0x0031EBCC File Offset: 0x0031CDCC
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 226546, RefRangeEnd = 226561, XrefRangeStart = 226540, XrefRangeEnd = 226546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckIfKnownItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_CheckIfKnownItem_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B228 RID: 45608 RVA: 0x0031EC08 File Offset: 0x0031CE08
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 226564, RefRangeEnd = 226566, XrefRangeStart = 226561, XrefRangeEnd = 226564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryUnlockPediaEntry(bool wasKnownBefore)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref wasKnownBefore;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_TryUnlockPediaEntry_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B229 RID: 45609 RVA: 0x0031EC48 File Offset: 0x0031CE48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226566, XrefRangeEnd = 226575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool WithdrawItem(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_WithdrawItem_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B22A RID: 45610 RVA: 0x0031EC94 File Offset: 0x0031CE94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226575, XrefRangeEnd = 226593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SendToMarket(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_SendToMarket_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B22B RID: 45611 RVA: 0x0031ECE0 File Offset: 0x0031CEE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 226606, RefRangeEnd = 226607, XrefRangeStart = 226593, XrefRangeEnd = 226606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SendToRefinery(int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.NativeMethodInfoPtr_SendToRefinery_Public_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B22C RID: 45612 RVA: 0x0005F44D File Offset: 0x0005D64D
		public DroneCloudInventoryItemViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170037EE RID: 14318
		// (get) Token: 0x0600B22D RID: 45613 RVA: 0x0031ED2C File Offset: 0x0031CF2C
		// (set) Token: 0x0600B22E RID: 45614 RVA: 0x0005F456 File Offset: 0x0005D656
		public unsafe DroneCloudInventoryItemViewModel.CountChangedDelegate CountChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_CountChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryItemViewModel.CountChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_CountChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037EF RID: 14319
		// (get) Token: 0x0600B22F RID: 45615 RVA: 0x0031ED5C File Offset: 0x0031CF5C
		// (set) Token: 0x0600B230 RID: 45616 RVA: 0x0005F475 File Offset: 0x0005D675
		public unsafe Action<DroneCloudInventoryItemViewModel> ItemStateChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_ItemStateChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneCloudInventoryItemViewModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_ItemStateChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037F0 RID: 14320
		// (get) Token: 0x0600B231 RID: 45617 RVA: 0x0031ED8C File Offset: 0x0031CF8C
		// (set) Token: 0x0600B232 RID: 45618 RVA: 0x0005F494 File Offset: 0x0005D694
		public unsafe IDroneTaskAssignable.DroneExtractionStateDelegate DroneExtractionStateChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_DroneExtractionStateChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDroneTaskAssignable.DroneExtractionStateDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_DroneExtractionStateChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037F1 RID: 14321
		// (get) Token: 0x0600B233 RID: 45619 RVA: 0x0031EDBC File Offset: 0x0031CFBC
		// (set) Token: 0x0600B234 RID: 45620 RVA: 0x0005F4B3 File Offset: 0x0005D6B3
		public unsafe IdentifiableType Item
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_Item);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr_Item), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037F2 RID: 14322
		// (get) Token: 0x0600B235 RID: 45621 RVA: 0x0031EDEC File Offset: 0x0031CFEC
		// (set) Token: 0x0600B236 RID: 45622 RVA: 0x0005F4D2 File Offset: 0x0005D6D2
		public unsafe DroneCloudModel _cloudModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr__cloudModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr__cloudModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037F3 RID: 14323
		// (get) Token: 0x0600B237 RID: 45623 RVA: 0x0031EE1C File Offset: 0x0031D01C
		// (set) Token: 0x0600B238 RID: 45624 RVA: 0x0005F4F1 File Offset: 0x0005D6F1
		public unsafe bool _canManageInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr__canManageInventory);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr__canManageInventory)) = value;
			}
		}

		// Token: 0x170037F4 RID: 14324
		// (get) Token: 0x0600B239 RID: 45625 RVA: 0x0031EE44 File Offset: 0x0031D044
		// (set) Token: 0x0600B23A RID: 45626 RVA: 0x0005F50C File Offset: 0x0005D70C
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryItemViewModel.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x0400748B RID: 29835
		private static readonly IntPtr NativeFieldInfoPtr_CountChanged;

		// Token: 0x0400748C RID: 29836
		private static readonly IntPtr NativeFieldInfoPtr_ItemStateChanged;

		// Token: 0x0400748D RID: 29837
		private static readonly IntPtr NativeFieldInfoPtr_DroneExtractionStateChanged;

		// Token: 0x0400748E RID: 29838
		private static readonly IntPtr NativeFieldInfoPtr_Item;

		// Token: 0x0400748F RID: 29839
		private static readonly IntPtr NativeFieldInfoPtr__cloudModel;

		// Token: 0x04007490 RID: 29840
		private static readonly IntPtr NativeFieldInfoPtr__canManageInventory;

		// Token: 0x04007491 RID: 29841
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x04007492 RID: 29842
		private static readonly IntPtr NativeMethodInfoPtr_add_CountChanged_Public_add_Void_CountChangedDelegate_0;

		// Token: 0x04007493 RID: 29843
		private static readonly IntPtr NativeMethodInfoPtr_remove_CountChanged_Public_rem_Void_CountChangedDelegate_0;

		// Token: 0x04007494 RID: 29844
		private static readonly IntPtr NativeMethodInfoPtr_add_ItemStateChanged_Public_add_Void_Action_1_DroneCloudInventoryItemViewModel_0;

		// Token: 0x04007495 RID: 29845
		private static readonly IntPtr NativeMethodInfoPtr_remove_ItemStateChanged_Public_rem_Void_Action_1_DroneCloudInventoryItemViewModel_0;

		// Token: 0x04007496 RID: 29846
		private static readonly IntPtr NativeMethodInfoPtr_add_DroneExtractionStateChanged_Public_add_Void_DroneExtractionStateDelegate_0;

		// Token: 0x04007497 RID: 29847
		private static readonly IntPtr NativeMethodInfoPtr_remove_DroneExtractionStateChanged_Public_rem_Void_DroneExtractionStateDelegate_0;

		// Token: 0x04007498 RID: 29848
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x04007499 RID: 29849
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IdentifiableType_DroneCloudModel_Boolean_DroneExtractionStateDelegate_0;

		// Token: 0x0400749A RID: 29850
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCount_Private_Void_Int32_0;

		// Token: 0x0400749B RID: 29851
		private static readonly IntPtr NativeMethodInfoPtr_CanManageItem_Private_Boolean_0;

		// Token: 0x0400749C RID: 29852
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanWithdrawItem_Public_Boolean_0;

		// Token: 0x0400749D RID: 29853
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanSendItemToRefinery_Public_Boolean_0;

		// Token: 0x0400749E RID: 29854
		private static readonly IntPtr NativeMethodInfoPtr_CheckCanSendItemToMarket_Public_Boolean_0;

		// Token: 0x0400749F RID: 29855
		private static readonly IntPtr NativeMethodInfoPtr_GetIconOrHidden_Public_Sprite_Sprite_0;

		// Token: 0x040074A0 RID: 29856
		private static readonly IntPtr NativeMethodInfoPtr_GetDisplayNameOrHidden_Public_LocalizedString_LocalizedString_0;

		// Token: 0x040074A1 RID: 29857
		private static readonly IntPtr NativeMethodInfoPtr_CheckIfKnownItem_Public_Boolean_0;

		// Token: 0x040074A2 RID: 29858
		private static readonly IntPtr NativeMethodInfoPtr_TryUnlockPediaEntry_Private_Void_Boolean_0;

		// Token: 0x040074A3 RID: 29859
		private static readonly IntPtr NativeMethodInfoPtr_WithdrawItem_Public_Boolean_Int32_0;

		// Token: 0x040074A4 RID: 29860
		private static readonly IntPtr NativeMethodInfoPtr_SendToMarket_Public_Boolean_Int32_0;

		// Token: 0x040074A5 RID: 29861
		private static readonly IntPtr NativeMethodInfoPtr_SendToRefinery_Public_Boolean_Int32_0;

		// Token: 0x0200159E RID: 5534
		public sealed class CountChangedDelegate : MulticastDelegate
		{
			// Token: 0x060176A3 RID: 95907 RVA: 0x0058A5B0 File Offset: 0x005887B0
			// Note: this type is marked as 'beforefieldinit'.
			static CountChangedDelegate()
			{
				Il2CppClassPointerStore<DroneCloudInventoryItemViewModel.CountChangedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel>.NativeClassPtr, "CountChangedDelegate");
				DroneCloudInventoryItemViewModel.CountChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel.CountChangedDelegate>.NativeClassPtr, 100685126);
				DroneCloudInventoryItemViewModel.CountChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel.CountChangedDelegate>.NativeClassPtr, 100685127);
				DroneCloudInventoryItemViewModel.CountChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel.CountChangedDelegate>.NativeClassPtr, 100685128);
				DroneCloudInventoryItemViewModel.CountChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel.CountChangedDelegate>.NativeClassPtr, 100685129);
			}

			// Token: 0x060176A4 RID: 95908 RVA: 0x0058A624 File Offset: 0x00588824
			[CallerCount(221)]
			[CachedScanResults(RefRangeStart = 199035, RefRangeEnd = 199256, XrefRangeStart = 199035, XrefRangeEnd = 199256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CountChangedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudInventoryItemViewModel.CountChangedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.CountChangedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176A5 RID: 95909 RVA: 0x0058A680 File Offset: 0x00588880
			[CallerCount(0)]
			public unsafe void Invoke(int oldCount, int newCount)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref oldCount;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.CountChangedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176A6 RID: 95910 RVA: 0x0058A6CC File Offset: 0x005888CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(int oldCount, int newCount, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref oldCount;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newCount;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.CountChangedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x060176A7 RID: 95911 RVA: 0x0058A74C File Offset: 0x0058894C
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryItemViewModel.CountChangedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060176A8 RID: 95912 RVA: 0x000C69B5 File Offset: 0x000C4BB5
			public CountChangedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x060176A9 RID: 95913 RVA: 0x000C69BE File Offset: 0x000C4BBE
			public static implicit operator DroneCloudInventoryItemViewModel.CountChangedDelegate(Action<int, int> A_0)
			{
				return DelegateSupport.ConvertDelegate<DroneCloudInventoryItemViewModel.CountChangedDelegate>(A_0);
			}

			// Token: 0x060176AA RID: 95914 RVA: 0x000C69C6 File Offset: 0x000C4BC6
			public static DroneCloudInventoryItemViewModel.CountChangedDelegate operator +(DroneCloudInventoryItemViewModel.CountChangedDelegate A_0, DroneCloudInventoryItemViewModel.CountChangedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DroneCloudInventoryItemViewModel.CountChangedDelegate>();
			}

			// Token: 0x060176AB RID: 95915 RVA: 0x000C69D4 File Offset: 0x000C4BD4
			public static DroneCloudInventoryItemViewModel.CountChangedDelegate operator -(DroneCloudInventoryItemViewModel.CountChangedDelegate A_0, DroneCloudInventoryItemViewModel.CountChangedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<DroneCloudInventoryItemViewModel.CountChangedDelegate>();
				}
				return result;
			}

			// Token: 0x0400F272 RID: 62066
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400F273 RID: 62067
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Int32_Int32_0;

			// Token: 0x0400F274 RID: 62068
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Int32_Int32_AsyncCallback_Object_0;

			// Token: 0x0400F275 RID: 62069
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}
	}
}
