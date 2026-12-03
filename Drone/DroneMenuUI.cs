using System;
using System.Runtime.InteropServices;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppMonomiPark.SlimeRancher.UI.Framework;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Audio;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppMonomiPark.SlimeRancher.UI.SDFUI;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x02000886 RID: 2182
	public class DroneMenuUI : MonoBehaviour
	{
		// Token: 0x0600B067 RID: 45159 RVA: 0x00319590 File Offset: 0x00317790
		// Note: this type is marked as 'beforefieldinit'.
		static DroneMenuUI()
		{
			Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneMenuUI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr);
			DroneMenuUI.NativeFieldInfoPtr_TabChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "TabChanged");
			DroneMenuUI.NativeFieldInfoPtr__tabbedControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_tabbedControl");
			DroneMenuUI.NativeFieldInfoPtr__viewSwitcher = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_viewSwitcher");
			DroneMenuUI.NativeFieldInfoPtr__mainContentTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_mainContentTransform");
			DroneMenuUI.NativeFieldInfoPtr__contentBorder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_contentBorder");
			DroneMenuUI.NativeFieldInfoPtr__tabList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_tabList");
			DroneMenuUI.NativeFieldInfoPtr__droneList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_droneList");
			DroneMenuUI.NativeFieldInfoPtr__cloudInventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_cloudInventory");
			DroneMenuUI.NativeFieldInfoPtr__droneProgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_droneProgram");
			DroneMenuUI.NativeFieldInfoPtr__tabs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_tabs");
			DroneMenuUI.NativeFieldInfoPtr__taskConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_taskConfig");
			DroneMenuUI.NativeFieldInfoPtr__audioTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_audioTable");
			DroneMenuUI.NativeFieldInfoPtr__validProgramBorderColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_validProgramBorderColor");
			DroneMenuUI.NativeFieldInfoPtr__validProgramBorderSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_validProgramBorderSize");
			DroneMenuUI.NativeFieldInfoPtr__validProgramBorderRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_validProgramBorderRadius");
			DroneMenuUI.NativeFieldInfoPtr__invalidProgramBorderColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_invalidProgramBorderColor");
			DroneMenuUI.NativeFieldInfoPtr__invalidProgramBorderSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_invalidProgramBorderSize");
			DroneMenuUI.NativeFieldInfoPtr__invalidProgramBorderRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_invalidProgramBorderRadius");
			DroneMenuUI.NativeFieldInfoPtr__sceneGroupList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_sceneGroupList");
			DroneMenuUI.NativeFieldInfoPtr__targetTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_targetTypes");
			DroneMenuUI.NativeFieldInfoPtr__sourceOfTargetTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_sourceOfTargetTypes");
			DroneMenuUI.NativeFieldInfoPtr__destinationOfTargetTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_destinationOfTargetTypes");
			DroneMenuUI.NativeFieldInfoPtr__cloudStorageTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_cloudStorageTypes");
			DroneMenuUI.NativeFieldInfoPtr__viewModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_viewModel");
			DroneMenuUI.NativeFieldInfoPtr__definitionSources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "_definitionSources");
			DroneMenuUI.NativeMethodInfoPtr_add_TabChanged_Public_add_Void_Action_1_DroneMenuTabs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684974);
			DroneMenuUI.NativeMethodInfoPtr_remove_TabChanged_Public_rem_Void_Action_1_DroneMenuTabs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684975);
			DroneMenuUI.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684976);
			DroneMenuUI.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684977);
			DroneMenuUI.NativeMethodInfoPtr_TryInitialize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684978);
			DroneMenuUI.NativeMethodInfoPtr_HandleProgramOptionPickerOpened_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684979);
			DroneMenuUI.NativeMethodInfoPtr_HandleActiveIndexChanged_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684980);
			DroneMenuUI.NativeMethodInfoPtr_GetCurrentTabType_Public_DroneMenuTabs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684981);
			DroneMenuUI.NativeMethodInfoPtr_SetSampleViewModel_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684982);
			DroneMenuUI.NativeMethodInfoPtr_SetViewModel_Public_DroneMenuViewModel_DroneDirector_TimeDirector_IDroneTaskAssignable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684983);
			DroneMenuUI.NativeMethodInfoPtr_SetViewModel_Public_Void_DroneMenuViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684984);
			DroneMenuUI.NativeMethodInfoPtr_HandleDroneProgramChanged_Private_Void_DroneProgramViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684985);
			DroneMenuUI.NativeMethodInfoPtr_RemoveTab_Private_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684986);
			DroneMenuUI.NativeMethodInfoPtr_HandleTabChanged_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684987);
			DroneMenuUI.NativeMethodInfoPtr_PopulateMockData_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684988);
			DroneMenuUI.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_EnumerateAudioCueHandles_Private_Virtual_Final_New_IEnumerable_1_UIAudioCueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684989);
			DroneMenuUI.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_EnumerateAudioCues_Private_Virtual_Final_New_IEnumerable_1_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684990);
			DroneMenuUI.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_GetAudioCue_Private_Virtual_Final_New_SECTR_AudioCue_byref_UIAudioCueHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684991);
			DroneMenuUI.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_ValidateCueName_Private_Virtual_Final_New_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684992);
			DroneMenuUI.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_HasCueDefinedByName_Private_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684993);
			DroneMenuUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, 100684994);
		}

		// Token: 0x0600B068 RID: 45160 RVA: 0x00319958 File Offset: 0x00317B58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224873, XrefRangeEnd = 224878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_TabChanged(Action<DroneMenuTabs> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_add_TabChanged_Public_add_Void_Action_1_DroneMenuTabs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B069 RID: 45161 RVA: 0x0031999C File Offset: 0x00317B9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224878, XrefRangeEnd = 224883, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_TabChanged(Action<DroneMenuTabs> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_remove_TabChanged_Public_rem_Void_Action_1_DroneMenuTabs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B06A RID: 45162 RVA: 0x003199E0 File Offset: 0x00317BE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224883, XrefRangeEnd = 224913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B06B RID: 45163 RVA: 0x00319A14 File Offset: 0x00317C14
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 224913, RefRangeEnd = 224924, XrefRangeStart = 224913, XrefRangeEnd = 224913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B06C RID: 45164 RVA: 0x00319A48 File Offset: 0x00317C48
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 224929, RefRangeEnd = 224935, XrefRangeStart = 224924, XrefRangeEnd = 224929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryInitialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_TryInitialize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B06D RID: 45165 RVA: 0x00319A7C File Offset: 0x00317C7C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleProgramOptionPickerOpened(bool isOpen)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isOpen;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_HandleProgramOptionPickerOpened_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B06E RID: 45166 RVA: 0x00319ABC File Offset: 0x00317CBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224935, XrefRangeEnd = 224943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleActiveIndexChanged(int oldIndex, int newIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldIndex;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_HandleActiveIndexChanged_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B06F RID: 45167 RVA: 0x00319B08 File Offset: 0x00317D08
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 224953, RefRangeEnd = 224957, XrefRangeStart = 224943, XrefRangeEnd = 224953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneMenuTabs GetCurrentTabType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_GetCurrentTabType_Public_DroneMenuTabs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B070 RID: 45168 RVA: 0x00319B44 File Offset: 0x00317D44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224957, XrefRangeEnd = 224960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetSampleViewModel(bool withTargetStation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref withTargetStation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_SetSampleViewModel_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B071 RID: 45169 RVA: 0x00319B84 File Offset: 0x00317D84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 224997, RefRangeEnd = 224998, XrefRangeStart = 224960, XrefRangeEnd = 224997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneMenuViewModel SetViewModel(DroneDirector droneDirector, TimeDirector timeDirector, IDroneTaskAssignable droneTaskAssignable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(droneDirector);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDirector);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(droneTaskAssignable);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_SetViewModel_Public_DroneMenuViewModel_DroneDirector_TimeDirector_IDroneTaskAssignable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneMenuViewModel>(intPtr3) : null;
		}

		// Token: 0x0600B072 RID: 45170 RVA: 0x00319BF8 File Offset: 0x00317DF8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 225090, RefRangeEnd = 225095, XrefRangeStart = 224998, XrefRangeEnd = 225090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetViewModel(DroneMenuViewModel viewModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(viewModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_SetViewModel_Public_Void_DroneMenuViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B073 RID: 45171 RVA: 0x00319C3C File Offset: 0x00317E3C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 225107, RefRangeEnd = 225108, XrefRangeStart = 225095, XrefRangeEnd = 225107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDroneProgramChanged(DroneProgramViewModel programViewModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(programViewModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_HandleDroneProgramChanged_Private_Void_DroneProgramViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B074 RID: 45172 RVA: 0x00319C80 File Offset: 0x00317E80
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 225131, RefRangeEnd = 225133, XrefRangeStart = 225108, XrefRangeEnd = 225131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveTab(Transform forObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(forObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_RemoveTab_Private_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B075 RID: 45173 RVA: 0x00319CC4 File Offset: 0x00317EC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225133, XrefRangeEnd = 225139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleTabChanged(int oldIndex, int newIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldIndex;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_HandleTabChanged_Private_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B076 RID: 45174 RVA: 0x00319D10 File Offset: 0x00317F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225139, XrefRangeEnd = 225148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void PopulateMockData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_PopulateMockData_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B077 RID: 45175 RVA: 0x00319D44 File Offset: 0x00317F44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225148, XrefRangeEnd = 225150, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerable<UIAudioCueHandle> MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_EnumerateAudioCueHandles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_EnumerateAudioCueHandles_Private_Virtual_Final_New_IEnumerable_1_UIAudioCueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<UIAudioCueHandle>>(intPtr3) : null;
		}

		// Token: 0x0600B078 RID: 45176 RVA: 0x00319D84 File Offset: 0x00317F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225150, XrefRangeEnd = 225152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerable<SECTR_AudioCue> MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_EnumerateAudioCues()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_EnumerateAudioCues_Private_Virtual_Final_New_IEnumerable_1_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<SECTR_AudioCue>>(intPtr3) : null;
		}

		// Token: 0x0600B079 RID: 45177 RVA: 0x00319DC4 File Offset: 0x00317FC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225152, XrefRangeEnd = 225154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual SECTR_AudioCue MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_GetAudioCue([In] ref UIAudioCueHandle cueHandle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cueHandle));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_GetAudioCue_Private_Virtual_Final_New_SECTR_AudioCue_byref_UIAudioCueHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr3) : null;
		}

		// Token: 0x0600B07A RID: 45178 RVA: 0x00319E1C File Offset: 0x0031801C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225154, XrefRangeEnd = 225156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_ValidateCueName(string cueName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(cueName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_ValidateCueName_Private_Virtual_Final_New_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600B07B RID: 45179 RVA: 0x00319E64 File Offset: 0x00318064
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225156, XrefRangeEnd = 225158, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_HasCueDefinedByName(string cueName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(cueName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_HasCueDefinedByName_Private_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B07C RID: 45180 RVA: 0x00319EB4 File Offset: 0x003180B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225158, XrefRangeEnd = 225175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneMenuUI() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B07D RID: 45181 RVA: 0x0005E19E File Offset: 0x0005C39E
		public DroneMenuUI(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700375D RID: 14173
		// (get) Token: 0x0600B07E RID: 45182 RVA: 0x00319EF0 File Offset: 0x003180F0
		// (set) Token: 0x0600B07F RID: 45183 RVA: 0x0005E1A7 File Offset: 0x0005C3A7
		public unsafe Action<DroneMenuTabs> TabChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr_TabChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneMenuTabs>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr_TabChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700375E RID: 14174
		// (get) Token: 0x0600B080 RID: 45184 RVA: 0x00319F20 File Offset: 0x00318120
		// (set) Token: 0x0600B081 RID: 45185 RVA: 0x0005E1C6 File Offset: 0x0005C3C6
		public unsafe TabbedControl _tabbedControl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__tabbedControl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TabbedControl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__tabbedControl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700375F RID: 14175
		// (get) Token: 0x0600B082 RID: 45186 RVA: 0x00319F50 File Offset: 0x00318150
		// (set) Token: 0x0600B083 RID: 45187 RVA: 0x0005E1E5 File Offset: 0x0005C3E5
		public unsafe ViewSwitcher _viewSwitcher
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__viewSwitcher);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewSwitcher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__viewSwitcher), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003760 RID: 14176
		// (get) Token: 0x0600B084 RID: 45188 RVA: 0x00319F80 File Offset: 0x00318180
		// (set) Token: 0x0600B085 RID: 45189 RVA: 0x0005E204 File Offset: 0x0005C404
		public unsafe RectTransform _mainContentTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__mainContentTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__mainContentTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003761 RID: 14177
		// (get) Token: 0x0600B086 RID: 45190 RVA: 0x00319FB0 File Offset: 0x003181B0
		// (set) Token: 0x0600B087 RID: 45191 RVA: 0x0005E223 File Offset: 0x0005C423
		public unsafe SDFRoundedRectangle _contentBorder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__contentBorder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDFRoundedRectangle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__contentBorder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003762 RID: 14178
		// (get) Token: 0x0600B088 RID: 45192 RVA: 0x00319FE0 File Offset: 0x003181E0
		// (set) Token: 0x0600B089 RID: 45193 RVA: 0x0005E242 File Offset: 0x0005C442
		public unsafe ComponentInterface<IDataListView> _tabList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__tabList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentInterface<IDataListView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__tabList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003763 RID: 14179
		// (get) Token: 0x0600B08A RID: 45194 RVA: 0x0031A010 File Offset: 0x00318210
		// (set) Token: 0x0600B08B RID: 45195 RVA: 0x0005E261 File Offset: 0x0005C461
		public unsafe DroneListMenu _droneList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__droneList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneListMenu>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__droneList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003764 RID: 14180
		// (get) Token: 0x0600B08C RID: 45196 RVA: 0x0031A040 File Offset: 0x00318240
		// (set) Token: 0x0600B08D RID: 45197 RVA: 0x0005E280 File Offset: 0x0005C480
		public unsafe DroneCloudInventoryMenu _cloudInventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__cloudInventory);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryMenu>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__cloudInventory), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003765 RID: 14181
		// (get) Token: 0x0600B08E RID: 45198 RVA: 0x0031A070 File Offset: 0x00318270
		// (set) Token: 0x0600B08F RID: 45199 RVA: 0x0005E29F File Offset: 0x0005C49F
		public unsafe DroneProgramMenu _droneProgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__droneProgram);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneProgramMenu>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__droneProgram), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003766 RID: 14182
		// (get) Token: 0x0600B090 RID: 45200 RVA: 0x0031A0A0 File Offset: 0x003182A0
		// (set) Token: 0x0600B091 RID: 45201 RVA: 0x0005E2BE File Offset: 0x0005C4BE
		public unsafe List<DroneTabSetup> _tabs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__tabs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneTabSetup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__tabs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003767 RID: 14183
		// (get) Token: 0x0600B092 RID: 45202 RVA: 0x0031A0D0 File Offset: 0x003182D0
		// (set) Token: 0x0600B093 RID: 45203 RVA: 0x0005E2DD File Offset: 0x0005C4DD
		public unsafe DroneTaskConfig _taskConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__taskConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__taskConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003768 RID: 14184
		// (get) Token: 0x0600B094 RID: 45204 RVA: 0x0031A100 File Offset: 0x00318300
		// (set) Token: 0x0600B095 RID: 45205 RVA: 0x0005E2FC File Offset: 0x0005C4FC
		public unsafe UIAudioTable _audioTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__audioTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIAudioTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__audioTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003769 RID: 14185
		// (get) Token: 0x0600B096 RID: 45206 RVA: 0x0031A130 File Offset: 0x00318330
		// (set) Token: 0x0600B097 RID: 45207 RVA: 0x0005E31B File Offset: 0x0005C51B
		public unsafe Color _validProgramBorderColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__validProgramBorderColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__validProgramBorderColor)) = value;
			}
		}

		// Token: 0x1700376A RID: 14186
		// (get) Token: 0x0600B098 RID: 45208 RVA: 0x0031A158 File Offset: 0x00318358
		// (set) Token: 0x0600B099 RID: 45209 RVA: 0x0005E336 File Offset: 0x0005C536
		public unsafe Vector4 _validProgramBorderSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__validProgramBorderSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__validProgramBorderSize)) = value;
			}
		}

		// Token: 0x1700376B RID: 14187
		// (get) Token: 0x0600B09A RID: 45210 RVA: 0x0031A180 File Offset: 0x00318380
		// (set) Token: 0x0600B09B RID: 45211 RVA: 0x0005E351 File Offset: 0x0005C551
		public unsafe float _validProgramBorderRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__validProgramBorderRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__validProgramBorderRadius)) = value;
			}
		}

		// Token: 0x1700376C RID: 14188
		// (get) Token: 0x0600B09C RID: 45212 RVA: 0x0031A1A8 File Offset: 0x003183A8
		// (set) Token: 0x0600B09D RID: 45213 RVA: 0x0005E36C File Offset: 0x0005C56C
		public unsafe Color _invalidProgramBorderColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__invalidProgramBorderColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__invalidProgramBorderColor)) = value;
			}
		}

		// Token: 0x1700376D RID: 14189
		// (get) Token: 0x0600B09E RID: 45214 RVA: 0x0031A1D0 File Offset: 0x003183D0
		// (set) Token: 0x0600B09F RID: 45215 RVA: 0x0005E387 File Offset: 0x0005C587
		public unsafe Vector4 _invalidProgramBorderSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__invalidProgramBorderSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__invalidProgramBorderSize)) = value;
			}
		}

		// Token: 0x1700376E RID: 14190
		// (get) Token: 0x0600B0A0 RID: 45216 RVA: 0x0031A1F8 File Offset: 0x003183F8
		// (set) Token: 0x0600B0A1 RID: 45217 RVA: 0x0005E3A2 File Offset: 0x0005C5A2
		public unsafe float _invalidProgramBorderRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__invalidProgramBorderRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__invalidProgramBorderRadius)) = value;
			}
		}

		// Token: 0x1700376F RID: 14191
		// (get) Token: 0x0600B0A2 RID: 45218 RVA: 0x0031A220 File Offset: 0x00318420
		// (set) Token: 0x0600B0A3 RID: 45219 RVA: 0x0005E3BD File Offset: 0x0005C5BD
		public unsafe SceneGroupList _sceneGroupList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__sceneGroupList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroupList>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__sceneGroupList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003770 RID: 14192
		// (get) Token: 0x0600B0A4 RID: 45220 RVA: 0x0031A250 File Offset: 0x00318450
		// (set) Token: 0x0600B0A5 RID: 45221 RVA: 0x0005E3DC File Offset: 0x0005C5DC
		public unsafe DroneTargetDefinitions _targetTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__targetTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTargetDefinitions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__targetTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003771 RID: 14193
		// (get) Token: 0x0600B0A6 RID: 45222 RVA: 0x0031A280 File Offset: 0x00318480
		// (set) Token: 0x0600B0A7 RID: 45223 RVA: 0x0005E3FB File Offset: 0x0005C5FB
		public unsafe DroneSourceDefinitions _sourceOfTargetTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__sourceOfTargetTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneSourceDefinitions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__sourceOfTargetTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003772 RID: 14194
		// (get) Token: 0x0600B0A8 RID: 45224 RVA: 0x0031A2B0 File Offset: 0x003184B0
		// (set) Token: 0x0600B0A9 RID: 45225 RVA: 0x0005E41A File Offset: 0x0005C61A
		public unsafe DroneSinkDefinitions _destinationOfTargetTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__destinationOfTargetTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneSinkDefinitions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__destinationOfTargetTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003773 RID: 14195
		// (get) Token: 0x0600B0AA RID: 45226 RVA: 0x0031A2E0 File Offset: 0x003184E0
		// (set) Token: 0x0600B0AB RID: 45227 RVA: 0x0005E439 File Offset: 0x0005C639
		public unsafe IdentifiableTypeGroup _cloudStorageTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__cloudStorageTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__cloudStorageTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003774 RID: 14196
		// (get) Token: 0x0600B0AC RID: 45228 RVA: 0x0031A310 File Offset: 0x00318510
		// (set) Token: 0x0600B0AD RID: 45229 RVA: 0x0005E458 File Offset: 0x0005C658
		public unsafe DroneMenuViewModel _viewModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__viewModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneMenuViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__viewModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003775 RID: 14197
		// (get) Token: 0x0600B0AE RID: 45230 RVA: 0x0031A340 File Offset: 0x00318540
		// (set) Token: 0x0600B0AF RID: 45231 RVA: 0x0005E477 File Offset: 0x0005C677
		public unsafe IDroneUIDefinitionSource _definitionSources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__definitionSources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDroneUIDefinitionSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.NativeFieldInfoPtr__definitionSources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007381 RID: 29569
		private static readonly IntPtr NativeFieldInfoPtr_TabChanged;

		// Token: 0x04007382 RID: 29570
		private static readonly IntPtr NativeFieldInfoPtr__tabbedControl;

		// Token: 0x04007383 RID: 29571
		private static readonly IntPtr NativeFieldInfoPtr__viewSwitcher;

		// Token: 0x04007384 RID: 29572
		private static readonly IntPtr NativeFieldInfoPtr__mainContentTransform;

		// Token: 0x04007385 RID: 29573
		private static readonly IntPtr NativeFieldInfoPtr__contentBorder;

		// Token: 0x04007386 RID: 29574
		private static readonly IntPtr NativeFieldInfoPtr__tabList;

		// Token: 0x04007387 RID: 29575
		private static readonly IntPtr NativeFieldInfoPtr__droneList;

		// Token: 0x04007388 RID: 29576
		private static readonly IntPtr NativeFieldInfoPtr__cloudInventory;

		// Token: 0x04007389 RID: 29577
		private static readonly IntPtr NativeFieldInfoPtr__droneProgram;

		// Token: 0x0400738A RID: 29578
		private static readonly IntPtr NativeFieldInfoPtr__tabs;

		// Token: 0x0400738B RID: 29579
		private static readonly IntPtr NativeFieldInfoPtr__taskConfig;

		// Token: 0x0400738C RID: 29580
		private static readonly IntPtr NativeFieldInfoPtr__audioTable;

		// Token: 0x0400738D RID: 29581
		private static readonly IntPtr NativeFieldInfoPtr__validProgramBorderColor;

		// Token: 0x0400738E RID: 29582
		private static readonly IntPtr NativeFieldInfoPtr__validProgramBorderSize;

		// Token: 0x0400738F RID: 29583
		private static readonly IntPtr NativeFieldInfoPtr__validProgramBorderRadius;

		// Token: 0x04007390 RID: 29584
		private static readonly IntPtr NativeFieldInfoPtr__invalidProgramBorderColor;

		// Token: 0x04007391 RID: 29585
		private static readonly IntPtr NativeFieldInfoPtr__invalidProgramBorderSize;

		// Token: 0x04007392 RID: 29586
		private static readonly IntPtr NativeFieldInfoPtr__invalidProgramBorderRadius;

		// Token: 0x04007393 RID: 29587
		private static readonly IntPtr NativeFieldInfoPtr__sceneGroupList;

		// Token: 0x04007394 RID: 29588
		private static readonly IntPtr NativeFieldInfoPtr__targetTypes;

		// Token: 0x04007395 RID: 29589
		private static readonly IntPtr NativeFieldInfoPtr__sourceOfTargetTypes;

		// Token: 0x04007396 RID: 29590
		private static readonly IntPtr NativeFieldInfoPtr__destinationOfTargetTypes;

		// Token: 0x04007397 RID: 29591
		private static readonly IntPtr NativeFieldInfoPtr__cloudStorageTypes;

		// Token: 0x04007398 RID: 29592
		private static readonly IntPtr NativeFieldInfoPtr__viewModel;

		// Token: 0x04007399 RID: 29593
		private static readonly IntPtr NativeFieldInfoPtr__definitionSources;

		// Token: 0x0400739A RID: 29594
		private static readonly IntPtr NativeMethodInfoPtr_add_TabChanged_Public_add_Void_Action_1_DroneMenuTabs_0;

		// Token: 0x0400739B RID: 29595
		private static readonly IntPtr NativeMethodInfoPtr_remove_TabChanged_Public_rem_Void_Action_1_DroneMenuTabs_0;

		// Token: 0x0400739C RID: 29596
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400739D RID: 29597
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400739E RID: 29598
		private static readonly IntPtr NativeMethodInfoPtr_TryInitialize_Private_Void_0;

		// Token: 0x0400739F RID: 29599
		private static readonly IntPtr NativeMethodInfoPtr_HandleProgramOptionPickerOpened_Private_Void_Boolean_0;

		// Token: 0x040073A0 RID: 29600
		private static readonly IntPtr NativeMethodInfoPtr_HandleActiveIndexChanged_Private_Void_Int32_Int32_0;

		// Token: 0x040073A1 RID: 29601
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTabType_Public_DroneMenuTabs_0;

		// Token: 0x040073A2 RID: 29602
		private static readonly IntPtr NativeMethodInfoPtr_SetSampleViewModel_Public_Void_Boolean_0;

		// Token: 0x040073A3 RID: 29603
		private static readonly IntPtr NativeMethodInfoPtr_SetViewModel_Public_DroneMenuViewModel_DroneDirector_TimeDirector_IDroneTaskAssignable_0;

		// Token: 0x040073A4 RID: 29604
		private static readonly IntPtr NativeMethodInfoPtr_SetViewModel_Public_Void_DroneMenuViewModel_0;

		// Token: 0x040073A5 RID: 29605
		private static readonly IntPtr NativeMethodInfoPtr_HandleDroneProgramChanged_Private_Void_DroneProgramViewModel_0;

		// Token: 0x040073A6 RID: 29606
		private static readonly IntPtr NativeMethodInfoPtr_RemoveTab_Private_Void_Transform_0;

		// Token: 0x040073A7 RID: 29607
		private static readonly IntPtr NativeMethodInfoPtr_HandleTabChanged_Private_Void_Int32_Int32_0;

		// Token: 0x040073A8 RID: 29608
		private static readonly IntPtr NativeMethodInfoPtr_PopulateMockData_Public_Virtual_Final_New_Void_0;

		// Token: 0x040073A9 RID: 29609
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_EnumerateAudioCueHandles_Private_Virtual_Final_New_IEnumerable_1_UIAudioCueHandle_0;

		// Token: 0x040073AA RID: 29610
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_EnumerateAudioCues_Private_Virtual_Final_New_IEnumerable_1_SECTR_AudioCue_0;

		// Token: 0x040073AB RID: 29611
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_GetAudioCue_Private_Virtual_Final_New_SECTR_AudioCue_byref_UIAudioCueHandle_0;

		// Token: 0x040073AC RID: 29612
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_ValidateCueName_Private_Virtual_Final_New_String_String_0;

		// Token: 0x040073AD RID: 29613
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Audio_IUIAudioSource_HasCueDefinedByName_Private_Virtual_Final_New_Boolean_String_0;

		// Token: 0x040073AE RID: 29614
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001599 RID: 5529
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.DroneMenuUI+<>c__DisplayClass37_0")]
		public sealed class __c__DisplayClass37_0 : Il2CppSystem.Object
		{
			// Token: 0x06017680 RID: 95872 RVA: 0x0058A000 File Offset: 0x00588200
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass37_0()
			{
				Il2CppClassPointerStore<DroneMenuUI.__c__DisplayClass37_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneMenuUI>.NativeClassPtr, "<>c__DisplayClass37_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneMenuUI.__c__DisplayClass37_0>.NativeClassPtr);
				DroneMenuUI.__c__DisplayClass37_0.NativeFieldInfoPtr_forObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMenuUI.__c__DisplayClass37_0>.NativeClassPtr, "forObject");
				DroneMenuUI.__c__DisplayClass37_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI.__c__DisplayClass37_0>.NativeClassPtr, 100684995);
				DroneMenuUI.__c__DisplayClass37_0.NativeMethodInfoPtr__RemoveTab_b__0_Internal_Boolean_DroneTabSetup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMenuUI.__c__DisplayClass37_0>.NativeClassPtr, 100684996);
			}

			// Token: 0x06017681 RID: 95873 RVA: 0x0058A068 File Offset: 0x00588268
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass37_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneMenuUI.__c__DisplayClass37_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.__c__DisplayClass37_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017682 RID: 95874 RVA: 0x0058A0A4 File Offset: 0x005882A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224868, XrefRangeEnd = 224873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _RemoveTab_b__0(DroneTabSetup tab)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tab);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMenuUI.__c__DisplayClass37_0.NativeMethodInfoPtr__RemoveTab_b__0_Internal_Boolean_DroneTabSetup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017683 RID: 95875 RVA: 0x000C6898 File Offset: 0x000C4A98
			public __c__DisplayClass37_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700785B RID: 30811
			// (get) Token: 0x06017684 RID: 95876 RVA: 0x0058A0F4 File Offset: 0x005882F4
			// (set) Token: 0x06017685 RID: 95877 RVA: 0x000C68A1 File Offset: 0x000C4AA1
			public unsafe Transform forObject
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.__c__DisplayClass37_0.NativeFieldInfoPtr_forObject);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMenuUI.__c__DisplayClass37_0.NativeFieldInfoPtr_forObject), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F262 RID: 62050
			private static readonly IntPtr NativeFieldInfoPtr_forObject;

			// Token: 0x0400F263 RID: 62051
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F264 RID: 62052
			private static readonly IntPtr NativeMethodInfoPtr__RemoveTab_b__0_Internal_Boolean_DroneTabSetup_0;
		}
	}
}
