using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Analytics.Event;
using Il2CppMonomiPark.SlimeRancher.Input;
using Il2CppMonomiPark.SlimeRancher.UI.CommonControls;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppMonomiPark.SlimeRancher.UI.Framework;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Audio;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Components;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Displays;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200087B RID: 2171
	public class DroneCloudInventoryMenu : MonoBehaviour
	{
		// Token: 0x0600AFA8 RID: 44968 RVA: 0x003172C4 File Offset: 0x003154C4
		// Note: this type is marked as 'beforefieldinit'.
		static DroneCloudInventoryMenu()
		{
			Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneCloudInventoryMenu");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr);
			DroneCloudInventoryMenu.NativeFieldInfoPtr__inventoryList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_inventoryList");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__tooltip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_tooltip");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__inputLegend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_inputLegend");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__inputRegistrar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_inputRegistrar");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__hiddenItemName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_hiddenItemName");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__droneConfirmPopup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_droneConfirmPopup");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToRefineryCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_sendToRefineryCue");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToMarketCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_sendToMarketCue");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__withdrawFromStationCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_withdrawFromStationCue");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__manageInventoryLegendConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_manageInventoryLegendConfig");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__defaultLegendConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_defaultLegendConfig");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__withdrawInputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_withdrawInputEvent");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToMarketInputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_sendToMarketInputEvent");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToRefineryInputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_sendToRefineryInputEvent");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__viewModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_viewModel");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__lastSelectedItem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_lastSelectedItem");
			DroneCloudInventoryMenu.NativeFieldInfoPtr__tooltipItemIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "_tooltipItemIndex");
			DroneCloudInventoryMenu.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684913);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684914);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684915);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleScrollChanged_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684916);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleSelectionChanged_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684917);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleSelectedItemCountChanged_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684918);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_TryUpdateInputLegend_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684919);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_UpdateTooltip_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684920);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_GetTooltipDisplayName_Private_LocalizedString_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684921);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleTooltipItemChanged_Private_Void_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684922);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_BindForCloudManagementInputs_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684923);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_TryGetSelectedItem_Private_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684924);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_SendQuantumCloudInteractionAnalytics_Private_Void_CloudInteractionType_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684925);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleSendToRefinery_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684926);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleSendToMarket_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684927);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleWithdrawItem_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684928);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_UnbindFromCloudManagementInputs_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684929);
			DroneCloudInventoryMenu.NativeMethodInfoPtr_SetViewModel_Public_Void_DroneCloudInventoryViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684930);
			DroneCloudInventoryMenu.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, 100684931);
		}

		// Token: 0x0600AFA9 RID: 44969 RVA: 0x003175C4 File Offset: 0x003157C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224221, XrefRangeEnd = 224254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFAA RID: 44970 RVA: 0x003175F8 File Offset: 0x003157F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224254, XrefRangeEnd = 224256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFAB RID: 44971 RVA: 0x0031762C File Offset: 0x0031582C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224256, XrefRangeEnd = 224257, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFAC RID: 44972 RVA: 0x00317660 File Offset: 0x00315860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224257, XrefRangeEnd = 224265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleScrollChanged(double scrollPercent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref scrollPercent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleScrollChanged_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFAD RID: 44973 RVA: 0x003176A0 File Offset: 0x003158A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224265, XrefRangeEnd = 224267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSelectionChanged(int itemIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref itemIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleSelectionChanged_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFAE RID: 44974 RVA: 0x003176E0 File Offset: 0x003158E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224267, XrefRangeEnd = 224268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSelectedItemCountChanged(int oldCount, int newCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldCount;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleSelectedItemCountChanged_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFAF RID: 44975 RVA: 0x0031772C File Offset: 0x0031592C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 224301, RefRangeEnd = 224306, XrefRangeStart = 224268, XrefRangeEnd = 224301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryUpdateInputLegend()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_TryUpdateInputLegend_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFB0 RID: 44976 RVA: 0x00317760 File Offset: 0x00315960
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 224340, RefRangeEnd = 224343, XrefRangeStart = 224306, XrefRangeEnd = 224340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTooltip(int itemIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref itemIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_UpdateTooltip_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFB1 RID: 44977 RVA: 0x003177A0 File Offset: 0x003159A0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 224347, RefRangeEnd = 224349, XrefRangeStart = 224343, XrefRangeEnd = 224347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalizedString GetTooltipDisplayName(bool hasDisplayItem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref hasDisplayItem;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_GetTooltipDisplayName_Private_LocalizedString_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600AFB2 RID: 44978 RVA: 0x003177EC File Offset: 0x003159EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224349, XrefRangeEnd = 224364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleTooltipItemChanged(DroneCloudInventoryItemViewModel item)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleTooltipItemChanged_Private_Void_DroneCloudInventoryItemViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFB3 RID: 44979 RVA: 0x00317830 File Offset: 0x00315A30
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 224384, RefRangeEnd = 224387, XrefRangeStart = 224364, XrefRangeEnd = 224384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindForCloudManagementInputs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_BindForCloudManagementInputs_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFB4 RID: 44980 RVA: 0x00317864 File Offset: 0x00315A64
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 224399, RefRangeEnd = 224403, XrefRangeStart = 224387, XrefRangeEnd = 224399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCloudInventoryItemViewModel TryGetSelectedItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_TryGetSelectedItem_Private_DroneCloudInventoryItemViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryItemViewModel>(intPtr3) : null;
		}

		// Token: 0x0600AFB5 RID: 44981 RVA: 0x003178A4 File Offset: 0x00315AA4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 224412, RefRangeEnd = 224415, XrefRangeStart = 224403, XrefRangeEnd = 224412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendQuantumCloudInteractionAnalytics(CloudInteractionType type, IdentifiableType identType, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_SendQuantumCloudInteractionAnalytics_Private_Void_CloudInteractionType_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFB6 RID: 44982 RVA: 0x00317904 File Offset: 0x00315B04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224415, XrefRangeEnd = 224447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSendToRefinery(InputEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref eventData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleSendToRefinery_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFB7 RID: 44983 RVA: 0x00317944 File Offset: 0x00315B44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224447, XrefRangeEnd = 224477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSendToMarket(InputEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref eventData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleSendToMarket_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFB8 RID: 44984 RVA: 0x00317984 File Offset: 0x00315B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224477, XrefRangeEnd = 224507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleWithdrawItem(InputEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref eventData;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_HandleWithdrawItem_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFB9 RID: 44985 RVA: 0x003179C4 File Offset: 0x00315BC4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 224527, RefRangeEnd = 224531, XrefRangeStart = 224507, XrefRangeEnd = 224527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnbindFromCloudManagementInputs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_UnbindFromCloudManagementInputs_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFBA RID: 44986 RVA: 0x003179F8 File Offset: 0x00315BF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224531, XrefRangeEnd = 224552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetViewModel(DroneCloudInventoryViewModel viewModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(viewModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr_SetViewModel_Public_Void_DroneCloudInventoryViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFBB RID: 44987 RVA: 0x00317A3C File Offset: 0x00315C3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224552, XrefRangeEnd = 224567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCloudInventoryMenu() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFBC RID: 44988 RVA: 0x0005D99F File Offset: 0x0005BB9F
		public DroneCloudInventoryMenu(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700371E RID: 14110
		// (get) Token: 0x0600AFBD RID: 44989 RVA: 0x00317A78 File Offset: 0x00315C78
		// (set) Token: 0x0600AFBE RID: 44990 RVA: 0x0005D9A8 File Offset: 0x0005BBA8
		public unsafe ComponentInterface<IDataListView> _inventoryList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__inventoryList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentInterface<IDataListView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__inventoryList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700371F RID: 14111
		// (get) Token: 0x0600AFBF RID: 44991 RVA: 0x00317AA8 File Offset: 0x00315CA8
		// (set) Token: 0x0600AFC0 RID: 44992 RVA: 0x0005D9C7 File Offset: 0x0005BBC7
		public unsafe TooltipLabel _tooltip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__tooltip);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TooltipLabel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__tooltip), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003720 RID: 14112
		// (get) Token: 0x0600AFC1 RID: 44993 RVA: 0x00317AD8 File Offset: 0x00315CD8
		// (set) Token: 0x0600AFC2 RID: 44994 RVA: 0x0005D9E6 File Offset: 0x0005BBE6
		public unsafe ComponentInterface<IInputLegend> _inputLegend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__inputLegend);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentInterface<IInputLegend>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__inputLegend), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003721 RID: 14113
		// (get) Token: 0x0600AFC3 RID: 44995 RVA: 0x00317B08 File Offset: 0x00315D08
		// (set) Token: 0x0600AFC4 RID: 44996 RVA: 0x0005DA05 File Offset: 0x0005BC05
		public unsafe UIInputFocusRegistrar _inputRegistrar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__inputRegistrar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIInputFocusRegistrar>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__inputRegistrar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003722 RID: 14114
		// (get) Token: 0x0600AFC5 RID: 44997 RVA: 0x00317B38 File Offset: 0x00315D38
		// (set) Token: 0x0600AFC6 RID: 44998 RVA: 0x0005DA24 File Offset: 0x0005BC24
		public unsafe LocalizedString _hiddenItemName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__hiddenItemName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__hiddenItemName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003723 RID: 14115
		// (get) Token: 0x0600AFC7 RID: 44999 RVA: 0x00317B68 File Offset: 0x00315D68
		// (set) Token: 0x0600AFC8 RID: 45000 RVA: 0x0005DA43 File Offset: 0x0005BC43
		public UIDisplayHandleWithDataAndResult<int, DroneCountStepperSetup> _droneConfirmPopup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__droneConfirmPopup);
				return new UIDisplayHandleWithDataAndResult<int, DroneCountStepperSetup>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIDisplayHandleWithDataAndResult<int, DroneCountStepperSetup>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__droneConfirmPopup), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIDisplayHandleWithDataAndResult<int, DroneCountStepperSetup>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17003724 RID: 14116
		// (get) Token: 0x0600AFC9 RID: 45001 RVA: 0x00317B98 File Offset: 0x00315D98
		// (set) Token: 0x0600AFCA RID: 45002 RVA: 0x0005DA71 File Offset: 0x0005BC71
		public UIAudioCueHandle _sendToRefineryCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToRefineryCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToRefineryCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17003725 RID: 14117
		// (get) Token: 0x0600AFCB RID: 45003 RVA: 0x00317BC8 File Offset: 0x00315DC8
		// (set) Token: 0x0600AFCC RID: 45004 RVA: 0x0005DA9F File Offset: 0x0005BC9F
		public UIAudioCueHandle _sendToMarketCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToMarketCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToMarketCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17003726 RID: 14118
		// (get) Token: 0x0600AFCD RID: 45005 RVA: 0x00317BF8 File Offset: 0x00315DF8
		// (set) Token: 0x0600AFCE RID: 45006 RVA: 0x0005DACD File Offset: 0x0005BCCD
		public UIAudioCueHandle _withdrawFromStationCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__withdrawFromStationCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__withdrawFromStationCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17003727 RID: 14119
		// (get) Token: 0x0600AFCF RID: 45007 RVA: 0x00317C28 File Offset: 0x00315E28
		// (set) Token: 0x0600AFD0 RID: 45008 RVA: 0x0005DAFB File Offset: 0x0005BCFB
		public unsafe InputLegendConfiguration _manageInventoryLegendConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__manageInventoryLegendConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputLegendConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__manageInventoryLegendConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003728 RID: 14120
		// (get) Token: 0x0600AFD1 RID: 45009 RVA: 0x00317C58 File Offset: 0x00315E58
		// (set) Token: 0x0600AFD2 RID: 45010 RVA: 0x0005DB1A File Offset: 0x0005BD1A
		public unsafe InputLegendConfiguration _defaultLegendConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__defaultLegendConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputLegendConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__defaultLegendConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003729 RID: 14121
		// (get) Token: 0x0600AFD3 RID: 45011 RVA: 0x00317C88 File Offset: 0x00315E88
		// (set) Token: 0x0600AFD4 RID: 45012 RVA: 0x0005DB39 File Offset: 0x0005BD39
		public unsafe InputEvent _withdrawInputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__withdrawInputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__withdrawInputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700372A RID: 14122
		// (get) Token: 0x0600AFD5 RID: 45013 RVA: 0x00317CB8 File Offset: 0x00315EB8
		// (set) Token: 0x0600AFD6 RID: 45014 RVA: 0x0005DB58 File Offset: 0x0005BD58
		public unsafe InputEvent _sendToMarketInputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToMarketInputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToMarketInputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700372B RID: 14123
		// (get) Token: 0x0600AFD7 RID: 45015 RVA: 0x00317CE8 File Offset: 0x00315EE8
		// (set) Token: 0x0600AFD8 RID: 45016 RVA: 0x0005DB77 File Offset: 0x0005BD77
		public unsafe InputEvent _sendToRefineryInputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToRefineryInputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__sendToRefineryInputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700372C RID: 14124
		// (get) Token: 0x0600AFD9 RID: 45017 RVA: 0x00317D18 File Offset: 0x00315F18
		// (set) Token: 0x0600AFDA RID: 45018 RVA: 0x0005DB96 File Offset: 0x0005BD96
		public unsafe DroneCloudInventoryViewModel _viewModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__viewModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__viewModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700372D RID: 14125
		// (get) Token: 0x0600AFDB RID: 45019 RVA: 0x00317D48 File Offset: 0x00315F48
		// (set) Token: 0x0600AFDC RID: 45020 RVA: 0x0005DBB5 File Offset: 0x0005BDB5
		public unsafe DroneCloudInventoryItemViewModel _lastSelectedItem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__lastSelectedItem);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryItemViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__lastSelectedItem), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700372E RID: 14126
		// (get) Token: 0x0600AFDD RID: 45021 RVA: 0x00317D78 File Offset: 0x00315F78
		// (set) Token: 0x0600AFDE RID: 45022 RVA: 0x0005DBD4 File Offset: 0x0005BDD4
		public unsafe int _tooltipItemIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__tooltipItemIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.NativeFieldInfoPtr__tooltipItemIndex)) = value;
			}
		}

		// Token: 0x0400730A RID: 29450
		private static readonly IntPtr NativeFieldInfoPtr__inventoryList;

		// Token: 0x0400730B RID: 29451
		private static readonly IntPtr NativeFieldInfoPtr__tooltip;

		// Token: 0x0400730C RID: 29452
		private static readonly IntPtr NativeFieldInfoPtr__inputLegend;

		// Token: 0x0400730D RID: 29453
		private static readonly IntPtr NativeFieldInfoPtr__inputRegistrar;

		// Token: 0x0400730E RID: 29454
		private static readonly IntPtr NativeFieldInfoPtr__hiddenItemName;

		// Token: 0x0400730F RID: 29455
		private static readonly IntPtr NativeFieldInfoPtr__droneConfirmPopup;

		// Token: 0x04007310 RID: 29456
		private static readonly IntPtr NativeFieldInfoPtr__sendToRefineryCue;

		// Token: 0x04007311 RID: 29457
		private static readonly IntPtr NativeFieldInfoPtr__sendToMarketCue;

		// Token: 0x04007312 RID: 29458
		private static readonly IntPtr NativeFieldInfoPtr__withdrawFromStationCue;

		// Token: 0x04007313 RID: 29459
		private static readonly IntPtr NativeFieldInfoPtr__manageInventoryLegendConfig;

		// Token: 0x04007314 RID: 29460
		private static readonly IntPtr NativeFieldInfoPtr__defaultLegendConfig;

		// Token: 0x04007315 RID: 29461
		private static readonly IntPtr NativeFieldInfoPtr__withdrawInputEvent;

		// Token: 0x04007316 RID: 29462
		private static readonly IntPtr NativeFieldInfoPtr__sendToMarketInputEvent;

		// Token: 0x04007317 RID: 29463
		private static readonly IntPtr NativeFieldInfoPtr__sendToRefineryInputEvent;

		// Token: 0x04007318 RID: 29464
		private static readonly IntPtr NativeFieldInfoPtr__viewModel;

		// Token: 0x04007319 RID: 29465
		private static readonly IntPtr NativeFieldInfoPtr__lastSelectedItem;

		// Token: 0x0400731A RID: 29466
		private static readonly IntPtr NativeFieldInfoPtr__tooltipItemIndex;

		// Token: 0x0400731B RID: 29467
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x0400731C RID: 29468
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400731D RID: 29469
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x0400731E RID: 29470
		private static readonly IntPtr NativeMethodInfoPtr_HandleScrollChanged_Private_Void_Double_0;

		// Token: 0x0400731F RID: 29471
		private static readonly IntPtr NativeMethodInfoPtr_HandleSelectionChanged_Private_Void_Int32_0;

		// Token: 0x04007320 RID: 29472
		private static readonly IntPtr NativeMethodInfoPtr_HandleSelectedItemCountChanged_Private_Void_Int32_Int32_0;

		// Token: 0x04007321 RID: 29473
		private static readonly IntPtr NativeMethodInfoPtr_TryUpdateInputLegend_Private_Void_0;

		// Token: 0x04007322 RID: 29474
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTooltip_Private_Void_Int32_0;

		// Token: 0x04007323 RID: 29475
		private static readonly IntPtr NativeMethodInfoPtr_GetTooltipDisplayName_Private_LocalizedString_Boolean_0;

		// Token: 0x04007324 RID: 29476
		private static readonly IntPtr NativeMethodInfoPtr_HandleTooltipItemChanged_Private_Void_DroneCloudInventoryItemViewModel_0;

		// Token: 0x04007325 RID: 29477
		private static readonly IntPtr NativeMethodInfoPtr_BindForCloudManagementInputs_Private_Void_0;

		// Token: 0x04007326 RID: 29478
		private static readonly IntPtr NativeMethodInfoPtr_TryGetSelectedItem_Private_DroneCloudInventoryItemViewModel_0;

		// Token: 0x04007327 RID: 29479
		private static readonly IntPtr NativeMethodInfoPtr_SendQuantumCloudInteractionAnalytics_Private_Void_CloudInteractionType_IdentifiableType_Int32_0;

		// Token: 0x04007328 RID: 29480
		private static readonly IntPtr NativeMethodInfoPtr_HandleSendToRefinery_Private_Void_InputEventData_0;

		// Token: 0x04007329 RID: 29481
		private static readonly IntPtr NativeMethodInfoPtr_HandleSendToMarket_Private_Void_InputEventData_0;

		// Token: 0x0400732A RID: 29482
		private static readonly IntPtr NativeMethodInfoPtr_HandleWithdrawItem_Private_Void_InputEventData_0;

		// Token: 0x0400732B RID: 29483
		private static readonly IntPtr NativeMethodInfoPtr_UnbindFromCloudManagementInputs_Private_Void_0;

		// Token: 0x0400732C RID: 29484
		private static readonly IntPtr NativeMethodInfoPtr_SetViewModel_Public_Void_DroneCloudInventoryViewModel_0;

		// Token: 0x0400732D RID: 29485
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001591 RID: 5521
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.DroneCloudInventoryMenu+<>c__DisplayClass30_0")]
		public sealed class __c__DisplayClass30_0 : Il2CppSystem.Object
		{
			// Token: 0x0601763B RID: 95803 RVA: 0x005895D0 File Offset: 0x005877D0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass30_0()
			{
				Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass30_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "<>c__DisplayClass30_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass30_0>.NativeClassPtr);
				DroneCloudInventoryMenu.__c__DisplayClass30_0.NativeFieldInfoPtr_item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass30_0>.NativeClassPtr, "item");
				DroneCloudInventoryMenu.__c__DisplayClass30_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass30_0>.NativeClassPtr, "<>4__this");
				DroneCloudInventoryMenu.__c__DisplayClass30_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass30_0>.NativeClassPtr, 100684932);
				DroneCloudInventoryMenu.__c__DisplayClass30_0.NativeMethodInfoPtr__HandleSendToRefinery_b__0_Internal_Void_UIRuntimeDisplay_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass30_0>.NativeClassPtr, 100684933);
			}

			// Token: 0x0601763C RID: 95804 RVA: 0x0058964C File Offset: 0x0058784C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass30_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass30_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.__c__DisplayClass30_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601763D RID: 95805 RVA: 0x00589688 File Offset: 0x00587888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224189, XrefRangeEnd = 224191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _HandleSendToRefinery_b__0(UIRuntimeDisplay display, int confirmedCount)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(display);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref confirmedCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.__c__DisplayClass30_0.NativeMethodInfoPtr__HandleSendToRefinery_b__0_Internal_Void_UIRuntimeDisplay_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601763E RID: 95806 RVA: 0x000C65F6 File Offset: 0x000C47F6
			public __c__DisplayClass30_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007847 RID: 30791
			// (get) Token: 0x0601763F RID: 95807 RVA: 0x005896D8 File Offset: 0x005878D8
			// (set) Token: 0x06017640 RID: 95808 RVA: 0x000C65FF File Offset: 0x000C47FF
			public unsafe DroneCloudInventoryItemViewModel item
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass30_0.NativeFieldInfoPtr_item);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryItemViewModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass30_0.NativeFieldInfoPtr_item), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007848 RID: 30792
			// (get) Token: 0x06017641 RID: 95809 RVA: 0x00589708 File Offset: 0x00587908
			// (set) Token: 0x06017642 RID: 95810 RVA: 0x000C661E File Offset: 0x000C481E
			public unsafe DroneCloudInventoryMenu __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass30_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryMenu>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass30_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F243 RID: 62019
			private static readonly IntPtr NativeFieldInfoPtr_item;

			// Token: 0x0400F244 RID: 62020
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400F245 RID: 62021
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F246 RID: 62022
			private static readonly IntPtr NativeMethodInfoPtr__HandleSendToRefinery_b__0_Internal_Void_UIRuntimeDisplay_Int32_0;
		}

		// Token: 0x02001592 RID: 5522
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.DroneCloudInventoryMenu+<>c__DisplayClass31_0")]
		public sealed class __c__DisplayClass31_0 : Il2CppSystem.Object
		{
			// Token: 0x06017643 RID: 95811 RVA: 0x00589738 File Offset: 0x00587938
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass31_0()
			{
				Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass31_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "<>c__DisplayClass31_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass31_0>.NativeClassPtr);
				DroneCloudInventoryMenu.__c__DisplayClass31_0.NativeFieldInfoPtr_item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass31_0>.NativeClassPtr, "item");
				DroneCloudInventoryMenu.__c__DisplayClass31_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass31_0>.NativeClassPtr, "<>4__this");
				DroneCloudInventoryMenu.__c__DisplayClass31_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass31_0>.NativeClassPtr, 100684934);
				DroneCloudInventoryMenu.__c__DisplayClass31_0.NativeMethodInfoPtr__HandleSendToMarket_b__0_Internal_Void_UIRuntimeDisplay_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass31_0>.NativeClassPtr, 100684935);
			}

			// Token: 0x06017644 RID: 95812 RVA: 0x005897B4 File Offset: 0x005879B4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass31_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass31_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.__c__DisplayClass31_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017645 RID: 95813 RVA: 0x005897F0 File Offset: 0x005879F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224191, XrefRangeEnd = 224210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _HandleSendToMarket_b__0(UIRuntimeDisplay display, int confirmedCount)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(display);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref confirmedCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.__c__DisplayClass31_0.NativeMethodInfoPtr__HandleSendToMarket_b__0_Internal_Void_UIRuntimeDisplay_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017646 RID: 95814 RVA: 0x000C663D File Offset: 0x000C483D
			public __c__DisplayClass31_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007849 RID: 30793
			// (get) Token: 0x06017647 RID: 95815 RVA: 0x00589840 File Offset: 0x00587A40
			// (set) Token: 0x06017648 RID: 95816 RVA: 0x000C6646 File Offset: 0x000C4846
			public unsafe DroneCloudInventoryItemViewModel item
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass31_0.NativeFieldInfoPtr_item);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryItemViewModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass31_0.NativeFieldInfoPtr_item), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700784A RID: 30794
			// (get) Token: 0x06017649 RID: 95817 RVA: 0x00589870 File Offset: 0x00587A70
			// (set) Token: 0x0601764A RID: 95818 RVA: 0x000C6665 File Offset: 0x000C4865
			public unsafe DroneCloudInventoryMenu __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass31_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryMenu>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass31_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F247 RID: 62023
			private static readonly IntPtr NativeFieldInfoPtr_item;

			// Token: 0x0400F248 RID: 62024
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400F249 RID: 62025
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F24A RID: 62026
			private static readonly IntPtr NativeMethodInfoPtr__HandleSendToMarket_b__0_Internal_Void_UIRuntimeDisplay_Int32_0;
		}

		// Token: 0x02001593 RID: 5523
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.DroneCloudInventoryMenu+<>c__DisplayClass32_0")]
		public sealed class __c__DisplayClass32_0 : Il2CppSystem.Object
		{
			// Token: 0x0601764B RID: 95819 RVA: 0x005898A0 File Offset: 0x00587AA0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass32_0()
			{
				Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass32_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneCloudInventoryMenu>.NativeClassPtr, "<>c__DisplayClass32_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass32_0>.NativeClassPtr);
				DroneCloudInventoryMenu.__c__DisplayClass32_0.NativeFieldInfoPtr_item = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass32_0>.NativeClassPtr, "item");
				DroneCloudInventoryMenu.__c__DisplayClass32_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass32_0>.NativeClassPtr, "<>4__this");
				DroneCloudInventoryMenu.__c__DisplayClass32_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass32_0>.NativeClassPtr, 100684936);
				DroneCloudInventoryMenu.__c__DisplayClass32_0.NativeMethodInfoPtr__HandleWithdrawItem_b__0_Internal_Void_UIRuntimeDisplay_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass32_0>.NativeClassPtr, 100684937);
			}

			// Token: 0x0601764C RID: 95820 RVA: 0x0058991C File Offset: 0x00587B1C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass32_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCloudInventoryMenu.__c__DisplayClass32_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.__c__DisplayClass32_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601764D RID: 95821 RVA: 0x00589958 File Offset: 0x00587B58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224210, XrefRangeEnd = 224221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _HandleWithdrawItem_b__0(UIRuntimeDisplay display, int confirmedCount)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(display);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref confirmedCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCloudInventoryMenu.__c__DisplayClass32_0.NativeMethodInfoPtr__HandleWithdrawItem_b__0_Internal_Void_UIRuntimeDisplay_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601764E RID: 95822 RVA: 0x000C6684 File Offset: 0x000C4884
			public __c__DisplayClass32_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700784B RID: 30795
			// (get) Token: 0x0601764F RID: 95823 RVA: 0x005899A8 File Offset: 0x00587BA8
			// (set) Token: 0x06017650 RID: 95824 RVA: 0x000C668D File Offset: 0x000C488D
			public unsafe DroneCloudInventoryItemViewModel item
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass32_0.NativeFieldInfoPtr_item);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryItemViewModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass32_0.NativeFieldInfoPtr_item), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700784C RID: 30796
			// (get) Token: 0x06017651 RID: 95825 RVA: 0x005899D8 File Offset: 0x00587BD8
			// (set) Token: 0x06017652 RID: 95826 RVA: 0x000C66AC File Offset: 0x000C48AC
			public unsafe DroneCloudInventoryMenu __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass32_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryMenu>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCloudInventoryMenu.__c__DisplayClass32_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F24B RID: 62027
			private static readonly IntPtr NativeFieldInfoPtr_item;

			// Token: 0x0400F24C RID: 62028
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400F24D RID: 62029
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F24E RID: 62030
			private static readonly IntPtr NativeMethodInfoPtr__HandleWithdrawItem_b__0_Internal_Void_UIRuntimeDisplay_Int32_0;
		}
	}
}
