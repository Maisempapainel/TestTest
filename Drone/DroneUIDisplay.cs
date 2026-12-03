using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Tutorial;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Audio;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Displays;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200088F RID: 2191
	public class DroneUIDisplay : MonoBehaviour
	{
		// Token: 0x0600B1EB RID: 45547 RVA: 0x0031DCD4 File Offset: 0x0031BED4
		// Note: this type is marked as 'beforefieldinit'.
		static DroneUIDisplay()
		{
			Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneUIDisplay");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr);
			DroneUIDisplay.NativeFieldInfoPtr__menuRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_menuRoot");
			DroneUIDisplay.NativeFieldInfoPtr__openCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_openCue");
			DroneUIDisplay.NativeFieldInfoPtr__closeCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_closeCue");
			DroneUIDisplay.NativeFieldInfoPtr__confirmationPopup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_confirmationPopup");
			DroneUIDisplay.NativeFieldInfoPtr__droneBusyConfirm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_droneBusyConfirm");
			DroneUIDisplay.NativeFieldInfoPtr__unappliedChangesConfirm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_unappliedChangesConfirm");
			DroneUIDisplay.NativeFieldInfoPtr__tipPopup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_tipPopup");
			DroneUIDisplay.NativeFieldInfoPtr__droneProgrammingTutorial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_droneProgrammingTutorial");
			DroneUIDisplay.NativeFieldInfoPtr__quantumCloudTutorial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_quantumCloudTutorial");
			DroneUIDisplay.NativeFieldInfoPtr__tutorialCompletedEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_tutorialCompletedEvent");
			DroneUIDisplay.NativeFieldInfoPtr__viewModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_viewModel");
			DroneUIDisplay.NativeFieldInfoPtr__skipCloseAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "_skipCloseAudio");
			DroneUIDisplay.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685086);
			DroneUIDisplay.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayShowDataHandler_MonomiPark_SlimeRancher_Drone_IDroneTaskAssignable__UpdateShowData_Private_Virtual_Final_New_Void_IDroneTaskAssignable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685087);
			DroneUIDisplay.NativeMethodInfoPtr_HandleApplySelections_Private_Boolean_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685088);
			DroneUIDisplay.NativeMethodInfoPtr_PopulateMockData_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685089);
			DroneUIDisplay.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayOpenHandler_OnDisplayOpen_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685090);
			DroneUIDisplay.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayCloseHandler_OnDisplayClose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685091);
			DroneUIDisplay.NativeMethodInfoPtr_CloseThisDisplay_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685092);
			DroneUIDisplay.NativeMethodInfoPtr_TryShowTutorialFor_Private_Void_DroneMenuTabs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685093);
			DroneUIDisplay.NativeMethodInfoPtr_TryShowTutorial_Private_Void_TutorialDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685094);
			DroneUIDisplay.NativeMethodInfoPtr_ShowTutorialPopup_Private_Void_TutorialDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685095);
			DroneUIDisplay.NativeMethodInfoPtr_ShouldShowTutorial_Private_Boolean_TutorialDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685096);
			DroneUIDisplay.NativeMethodInfoPtr_CompleteTutorial_Private_Void_TutorialDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685097);
			DroneUIDisplay.NativeMethodInfoPtr_OnCancel_Public_Virtual_Final_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685098);
			DroneUIDisplay.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685099);
			DroneUIDisplay.NativeMethodInfoPtr__OnCancel_b__24_0_Private_Void_UIRuntimeDisplay_ConfirmPopupResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, 100685100);
		}

		// Token: 0x0600B1EC RID: 45548 RVA: 0x0031DF20 File Offset: 0x0031C120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226253, XrefRangeEnd = 226264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1ED RID: 45549 RVA: 0x0031DF54 File Offset: 0x0031C154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226264, XrefRangeEnd = 226313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayShowDataHandler_MonomiPark_SlimeRancher_Drone_IDroneTaskAssignable__UpdateShowData(IDroneTaskAssignable data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayShowDataHandler_MonomiPark_SlimeRancher_Drone_IDroneTaskAssignable__UpdateShowData_Private_Virtual_Final_New_Void_IDroneTaskAssignable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1EE RID: 45550 RVA: 0x0031DF98 File Offset: 0x0031C198
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226313, XrefRangeEnd = 226336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HandleApplySelections(Action applySelectionsCallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(applySelectionsCallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_HandleApplySelections_Private_Boolean_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B1EF RID: 45551 RVA: 0x0031DFE8 File Offset: 0x0031C1E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226336, XrefRangeEnd = 226345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PopulateMockData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_PopulateMockData_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1F0 RID: 45552 RVA: 0x0031E01C File Offset: 0x0031C21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226345, XrefRangeEnd = 226346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayOpenHandler_OnDisplayOpen()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayOpenHandler_OnDisplayOpen_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1F1 RID: 45553 RVA: 0x0031E050 File Offset: 0x0031C250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226346, XrefRangeEnd = 226347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayCloseHandler_OnDisplayClose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayCloseHandler_OnDisplayClose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1F2 RID: 45554 RVA: 0x0031E084 File Offset: 0x0031C284
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CloseThisDisplay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_CloseThisDisplay_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1F3 RID: 45555 RVA: 0x0031E0B8 File Offset: 0x0031C2B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226347, XrefRangeEnd = 226349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryShowTutorialFor(DroneMenuTabs tab)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref tab;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_TryShowTutorialFor_Private_Void_DroneMenuTabs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1F4 RID: 45556 RVA: 0x0031E0F8 File Offset: 0x0031C2F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 226377, RefRangeEnd = 226380, XrefRangeStart = 226349, XrefRangeEnd = 226377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryShowTutorial(TutorialDefinition tutorial)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(tutorial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_TryShowTutorial_Private_Void_TutorialDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1F5 RID: 45557 RVA: 0x0031E13C File Offset: 0x0031C33C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226380, XrefRangeEnd = 226408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShowTutorialPopup(TutorialDefinition tutorial)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(tutorial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_ShowTutorialPopup_Private_Void_TutorialDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1F6 RID: 45558 RVA: 0x0031E180 File Offset: 0x0031C380
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 226430, RefRangeEnd = 226431, XrefRangeStart = 226408, XrefRangeEnd = 226430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldShowTutorial(TutorialDefinition tutorial)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(tutorial);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_ShouldShowTutorial_Private_Boolean_TutorialDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B1F7 RID: 45559 RVA: 0x0031E1D0 File Offset: 0x0031C3D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226431, XrefRangeEnd = 226435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteTutorial(TutorialDefinition tutorialDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(tutorialDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_CompleteTutorial_Private_Void_TutorialDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1F8 RID: 45560 RVA: 0x0031E214 File Offset: 0x0031C414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226435, XrefRangeEnd = 226456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnCancel(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr_OnCancel_Public_Virtual_Final_New_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1F9 RID: 45561 RVA: 0x0031E258 File Offset: 0x0031C458
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneUIDisplay() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1FA RID: 45562 RVA: 0x0031E294 File Offset: 0x0031C494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226456, XrefRangeEnd = 226463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _OnCancel_b__24_0(UIRuntimeDisplay display, ConfirmPopupResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(display);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref result;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.NativeMethodInfoPtr__OnCancel_b__24_0_Private_Void_UIRuntimeDisplay_ConfirmPopupResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1FB RID: 45563 RVA: 0x0005F256 File Offset: 0x0005D456
		public DroneUIDisplay(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170037E2 RID: 14306
		// (get) Token: 0x0600B1FC RID: 45564 RVA: 0x0031E2E4 File Offset: 0x0031C4E4
		// (set) Token: 0x0600B1FD RID: 45565 RVA: 0x0005F25F File Offset: 0x0005D45F
		public unsafe DroneMenuUI _menuRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__menuRoot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneMenuUI>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__menuRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037E3 RID: 14307
		// (get) Token: 0x0600B1FE RID: 45566 RVA: 0x0031E314 File Offset: 0x0031C514
		// (set) Token: 0x0600B1FF RID: 45567 RVA: 0x0005F27E File Offset: 0x0005D47E
		public UIAudioCueHandle _openCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__openCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__openCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170037E4 RID: 14308
		// (get) Token: 0x0600B200 RID: 45568 RVA: 0x0031E344 File Offset: 0x0031C544
		// (set) Token: 0x0600B201 RID: 45569 RVA: 0x0005F2AC File Offset: 0x0005D4AC
		public UIAudioCueHandle _closeCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__closeCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__closeCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170037E5 RID: 14309
		// (get) Token: 0x0600B202 RID: 45570 RVA: 0x0031E374 File Offset: 0x0031C574
		// (set) Token: 0x0600B203 RID: 45571 RVA: 0x0005F2DA File Offset: 0x0005D4DA
		public UIDisplayHandleWithDataAndResult<ConfirmPopupResult, ConfirmPopupSetup> _confirmationPopup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__confirmationPopup);
				return new UIDisplayHandleWithDataAndResult<ConfirmPopupResult, ConfirmPopupSetup>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIDisplayHandleWithDataAndResult<ConfirmPopupResult, ConfirmPopupSetup>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__confirmationPopup), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIDisplayHandleWithDataAndResult<ConfirmPopupResult, ConfirmPopupSetup>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170037E6 RID: 14310
		// (get) Token: 0x0600B204 RID: 45572 RVA: 0x0031E3A4 File Offset: 0x0031C5A4
		// (set) Token: 0x0600B205 RID: 45573 RVA: 0x0005F308 File Offset: 0x0005D508
		public unsafe ConfirmPopupSetup _droneBusyConfirm
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__droneBusyConfirm);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfirmPopupSetup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__droneBusyConfirm), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037E7 RID: 14311
		// (get) Token: 0x0600B206 RID: 45574 RVA: 0x0031E3D4 File Offset: 0x0031C5D4
		// (set) Token: 0x0600B207 RID: 45575 RVA: 0x0005F327 File Offset: 0x0005D527
		public unsafe ConfirmPopupSetup _unappliedChangesConfirm
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__unappliedChangesConfirm);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConfirmPopupSetup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__unappliedChangesConfirm), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037E8 RID: 14312
		// (get) Token: 0x0600B208 RID: 45576 RVA: 0x0031E404 File Offset: 0x0031C604
		// (set) Token: 0x0600B209 RID: 45577 RVA: 0x0005F346 File Offset: 0x0005D546
		public UIDisplayHandleWithData<TipPopupEntryList> _tipPopup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__tipPopup);
				return new UIDisplayHandleWithData<TipPopupEntryList>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIDisplayHandleWithData<TipPopupEntryList>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__tipPopup), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIDisplayHandleWithData<TipPopupEntryList>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170037E9 RID: 14313
		// (get) Token: 0x0600B20A RID: 45578 RVA: 0x0031E434 File Offset: 0x0031C634
		// (set) Token: 0x0600B20B RID: 45579 RVA: 0x0005F374 File Offset: 0x0005D574
		public unsafe TutorialDefinition _droneProgrammingTutorial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__droneProgrammingTutorial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TutorialDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__droneProgrammingTutorial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037EA RID: 14314
		// (get) Token: 0x0600B20C RID: 45580 RVA: 0x0031E464 File Offset: 0x0031C664
		// (set) Token: 0x0600B20D RID: 45581 RVA: 0x0005F393 File Offset: 0x0005D593
		public unsafe TutorialDefinition _quantumCloudTutorial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__quantumCloudTutorial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TutorialDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__quantumCloudTutorial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037EB RID: 14315
		// (get) Token: 0x0600B20E RID: 45582 RVA: 0x0031E494 File Offset: 0x0031C694
		// (set) Token: 0x0600B20F RID: 45583 RVA: 0x0005F3B2 File Offset: 0x0005D5B2
		public unsafe TutorialEventProducer _tutorialCompletedEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__tutorialCompletedEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TutorialEventProducer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__tutorialCompletedEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037EC RID: 14316
		// (get) Token: 0x0600B210 RID: 45584 RVA: 0x0031E4C4 File Offset: 0x0031C6C4
		// (set) Token: 0x0600B211 RID: 45585 RVA: 0x0005F3D1 File Offset: 0x0005D5D1
		public unsafe DroneMenuViewModel _viewModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__viewModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneMenuViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__viewModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037ED RID: 14317
		// (get) Token: 0x0600B212 RID: 45586 RVA: 0x0031E4F4 File Offset: 0x0031C6F4
		// (set) Token: 0x0600B213 RID: 45587 RVA: 0x0005F3F0 File Offset: 0x0005D5F0
		public unsafe bool _skipCloseAudio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__skipCloseAudio);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.NativeFieldInfoPtr__skipCloseAudio)) = value;
			}
		}

		// Token: 0x0400746F RID: 29807
		private static readonly IntPtr NativeFieldInfoPtr__menuRoot;

		// Token: 0x04007470 RID: 29808
		private static readonly IntPtr NativeFieldInfoPtr__openCue;

		// Token: 0x04007471 RID: 29809
		private static readonly IntPtr NativeFieldInfoPtr__closeCue;

		// Token: 0x04007472 RID: 29810
		private static readonly IntPtr NativeFieldInfoPtr__confirmationPopup;

		// Token: 0x04007473 RID: 29811
		private static readonly IntPtr NativeFieldInfoPtr__droneBusyConfirm;

		// Token: 0x04007474 RID: 29812
		private static readonly IntPtr NativeFieldInfoPtr__unappliedChangesConfirm;

		// Token: 0x04007475 RID: 29813
		private static readonly IntPtr NativeFieldInfoPtr__tipPopup;

		// Token: 0x04007476 RID: 29814
		private static readonly IntPtr NativeFieldInfoPtr__droneProgrammingTutorial;

		// Token: 0x04007477 RID: 29815
		private static readonly IntPtr NativeFieldInfoPtr__quantumCloudTutorial;

		// Token: 0x04007478 RID: 29816
		private static readonly IntPtr NativeFieldInfoPtr__tutorialCompletedEvent;

		// Token: 0x04007479 RID: 29817
		private static readonly IntPtr NativeFieldInfoPtr__viewModel;

		// Token: 0x0400747A RID: 29818
		private static readonly IntPtr NativeFieldInfoPtr__skipCloseAudio;

		// Token: 0x0400747B RID: 29819
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400747C RID: 29820
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayShowDataHandler_MonomiPark_SlimeRancher_Drone_IDroneTaskAssignable__UpdateShowData_Private_Virtual_Final_New_Void_IDroneTaskAssignable_0;

		// Token: 0x0400747D RID: 29821
		private static readonly IntPtr NativeMethodInfoPtr_HandleApplySelections_Private_Boolean_Action_0;

		// Token: 0x0400747E RID: 29822
		private static readonly IntPtr NativeMethodInfoPtr_PopulateMockData_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400747F RID: 29823
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayOpenHandler_OnDisplayOpen_Private_Virtual_Final_New_Void_0;

		// Token: 0x04007480 RID: 29824
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayCloseHandler_OnDisplayClose_Private_Virtual_Final_New_Void_0;

		// Token: 0x04007481 RID: 29825
		private static readonly IntPtr NativeMethodInfoPtr_CloseThisDisplay_Private_Void_0;

		// Token: 0x04007482 RID: 29826
		private static readonly IntPtr NativeMethodInfoPtr_TryShowTutorialFor_Private_Void_DroneMenuTabs_0;

		// Token: 0x04007483 RID: 29827
		private static readonly IntPtr NativeMethodInfoPtr_TryShowTutorial_Private_Void_TutorialDefinition_0;

		// Token: 0x04007484 RID: 29828
		private static readonly IntPtr NativeMethodInfoPtr_ShowTutorialPopup_Private_Void_TutorialDefinition_0;

		// Token: 0x04007485 RID: 29829
		private static readonly IntPtr NativeMethodInfoPtr_ShouldShowTutorial_Private_Boolean_TutorialDefinition_0;

		// Token: 0x04007486 RID: 29830
		private static readonly IntPtr NativeMethodInfoPtr_CompleteTutorial_Private_Void_TutorialDefinition_0;

		// Token: 0x04007487 RID: 29831
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Public_Virtual_Final_New_Void_BaseEventData_0;

		// Token: 0x04007488 RID: 29832
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04007489 RID: 29833
		private static readonly IntPtr NativeMethodInfoPtr__OnCancel_b__24_0_Private_Void_UIRuntimeDisplay_ConfirmPopupResult_0;

		// Token: 0x0200159C RID: 5532
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.DroneUIDisplay+<>c__DisplayClass14_0")]
		public sealed class __c__DisplayClass14_0 : Il2CppSystem.Object
		{
			// Token: 0x06017695 RID: 95893 RVA: 0x0058A320 File Offset: 0x00588520
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass14_0()
			{
				Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass14_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "<>c__DisplayClass14_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass14_0>.NativeClassPtr);
				DroneUIDisplay.__c__DisplayClass14_0.NativeFieldInfoPtr_applySelectionsCallback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass14_0>.NativeClassPtr, "applySelectionsCallback");
				DroneUIDisplay.__c__DisplayClass14_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass14_0>.NativeClassPtr, 100685101);
				DroneUIDisplay.__c__DisplayClass14_0.NativeMethodInfoPtr__HandleApplySelections_b__0_Internal_Void_UIRuntimeDisplay_ConfirmPopupResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass14_0>.NativeClassPtr, 100685102);
			}

			// Token: 0x06017696 RID: 95894 RVA: 0x0058A388 File Offset: 0x00588588
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass14_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass14_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.__c__DisplayClass14_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017697 RID: 95895 RVA: 0x0058A3C4 File Offset: 0x005885C4
			[CallerCount(0)]
			public unsafe void _HandleApplySelections_b__0(UIRuntimeDisplay display, ConfirmPopupResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(display);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref result;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.__c__DisplayClass14_0.NativeMethodInfoPtr__HandleApplySelections_b__0_Internal_Void_UIRuntimeDisplay_ConfirmPopupResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017698 RID: 95896 RVA: 0x000C6946 File Offset: 0x000C4B46
			public __c__DisplayClass14_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007860 RID: 30816
			// (get) Token: 0x06017699 RID: 95897 RVA: 0x0058A414 File Offset: 0x00588614
			// (set) Token: 0x0601769A RID: 95898 RVA: 0x000C694F File Offset: 0x000C4B4F
			public unsafe Action applySelectionsCallback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.__c__DisplayClass14_0.NativeFieldInfoPtr_applySelectionsCallback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.__c__DisplayClass14_0.NativeFieldInfoPtr_applySelectionsCallback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F26B RID: 62059
			private static readonly IntPtr NativeFieldInfoPtr_applySelectionsCallback;

			// Token: 0x0400F26C RID: 62060
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F26D RID: 62061
			private static readonly IntPtr NativeMethodInfoPtr__HandleApplySelections_b__0_Internal_Void_UIRuntimeDisplay_ConfirmPopupResult_0;
		}

		// Token: 0x0200159D RID: 5533
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.DroneUIDisplay+<>c__DisplayClass21_0")]
		public sealed class __c__DisplayClass21_0 : Il2CppSystem.Object
		{
			// Token: 0x0601769B RID: 95899 RVA: 0x0058A444 File Offset: 0x00588644
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass21_0()
			{
				Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass21_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneUIDisplay>.NativeClassPtr, "<>c__DisplayClass21_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass21_0>.NativeClassPtr);
				DroneUIDisplay.__c__DisplayClass21_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass21_0>.NativeClassPtr, "<>4__this");
				DroneUIDisplay.__c__DisplayClass21_0.NativeFieldInfoPtr_tutorial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass21_0>.NativeClassPtr, "tutorial");
				DroneUIDisplay.__c__DisplayClass21_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass21_0>.NativeClassPtr, 100685103);
				DroneUIDisplay.__c__DisplayClass21_0.NativeMethodInfoPtr__ShowTutorialPopup_b__0_Internal_Void_UIRuntimeDisplay_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass21_0>.NativeClassPtr, 100685104);
			}

			// Token: 0x0601769C RID: 95900 RVA: 0x0058A4C0 File Offset: 0x005886C0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass21_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneUIDisplay.__c__DisplayClass21_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.__c__DisplayClass21_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601769D RID: 95901 RVA: 0x0058A4FC File Offset: 0x005886FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226249, XrefRangeEnd = 226253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _ShowTutorialPopup_b__0(UIRuntimeDisplay display, Il2CppSystem.Object unusedResult)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(display);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(unusedResult);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIDisplay.__c__DisplayClass21_0.NativeMethodInfoPtr__ShowTutorialPopup_b__0_Internal_Void_UIRuntimeDisplay_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601769E RID: 95902 RVA: 0x000C696E File Offset: 0x000C4B6E
			public __c__DisplayClass21_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007861 RID: 30817
			// (get) Token: 0x0601769F RID: 95903 RVA: 0x0058A550 File Offset: 0x00588750
			// (set) Token: 0x060176A0 RID: 95904 RVA: 0x000C6977 File Offset: 0x000C4B77
			public unsafe DroneUIDisplay __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.__c__DisplayClass21_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneUIDisplay>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.__c__DisplayClass21_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007862 RID: 30818
			// (get) Token: 0x060176A1 RID: 95905 RVA: 0x0058A580 File Offset: 0x00588780
			// (set) Token: 0x060176A2 RID: 95906 RVA: 0x000C6996 File Offset: 0x000C4B96
			public unsafe TutorialDefinition tutorial
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.__c__DisplayClass21_0.NativeFieldInfoPtr_tutorial);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TutorialDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIDisplay.__c__DisplayClass21_0.NativeFieldInfoPtr_tutorial), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F26E RID: 62062
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400F26F RID: 62063
			private static readonly IntPtr NativeFieldInfoPtr_tutorial;

			// Token: 0x0400F270 RID: 62064
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F271 RID: 62065
			private static readonly IntPtr NativeMethodInfoPtr__ShowTutorialPopup_b__0_Internal_Void_UIRuntimeDisplay_Object_0;
		}
	}
}
