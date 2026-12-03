using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.ButtonBehavior;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200088A RID: 2186
	public class DroneProgramOptionButton : MonoBehaviour
	{
		// Token: 0x0600B175 RID: 45429 RVA: 0x0031C68C File Offset: 0x0031A88C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneProgramOptionButton()
		{
			Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneProgramOptionButton");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr);
			DroneProgramOptionButton.NativeFieldInfoPtr_INVALID_SELECTION_TRIGGER = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "INVALID_SELECTION_TRIGGER");
			DroneProgramOptionButton.NativeFieldInfoPtr__selectionIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_selectionIcon");
			DroneProgramOptionButton.NativeFieldInfoPtr__headerLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_headerLabel");
			DroneProgramOptionButton.NativeFieldInfoPtr__selectionLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_selectionLabel");
			DroneProgramOptionButton.NativeFieldInfoPtr__button = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_button");
			DroneProgramOptionButton.NativeFieldInfoPtr__animator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_animator");
			DroneProgramOptionButton.NativeFieldInfoPtr__promptContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_promptContainer");
			DroneProgramOptionButton.NativeFieldInfoPtr__stretchToSidesWhenCentered = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_stretchToSidesWhenCentered");
			DroneProgramOptionButton.NativeFieldInfoPtr__emptyTargetString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_emptyTargetString");
			DroneProgramOptionButton.NativeFieldInfoPtr__invalidOptionString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_invalidOptionString");
			DroneProgramOptionButton.NativeFieldInfoPtr__validSelectionColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_validSelectionColor");
			DroneProgramOptionButton.NativeFieldInfoPtr__invalidSelectionColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_invalidSelectionColor");
			DroneProgramOptionButton.NativeFieldInfoPtr__onHasValidTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_onHasValidTarget");
			DroneProgramOptionButton.NativeFieldInfoPtr__onHasEmptyTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_onHasEmptyTarget");
			DroneProgramOptionButton.NativeFieldInfoPtr__beforeClearInvalidTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_beforeClearInvalidTarget");
			DroneProgramOptionButton.NativeFieldInfoPtr__afterClearInvalidTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_afterClearInvalidTarget");
			DroneProgramOptionButton.NativeFieldInfoPtr__onSetLabelColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_onSetLabelColor");
			DroneProgramOptionButton.NativeFieldInfoPtr__onSubmit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_onSubmit");
			DroneProgramOptionButton.NativeFieldInfoPtr__errorLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_errorLabel");
			DroneProgramOptionButton.NativeFieldInfoPtr__overrideSelectionLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_overrideSelectionLabel");
			DroneProgramOptionButton.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_data");
			DroneProgramOptionButton.NativeFieldInfoPtr__delayDataUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_delayDataUpdate");
			DroneProgramOptionButton.NativeFieldInfoPtr__delayReason = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, "_delayReason");
			DroneProgramOptionButton.NativeMethodInfoPtr_add_Submitted_Public_add_Void_UnityAction_1_DroneProgramOptionButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685047);
			DroneProgramOptionButton.NativeMethodInfoPtr_remove_Submitted_Public_rem_Void_UnityAction_1_DroneProgramOptionButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685048);
			DroneProgramOptionButton.NativeMethodInfoPtr_get_IsButtonFocusable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685049);
			DroneProgramOptionButton.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685050);
			DroneProgramOptionButton.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685051);
			DroneProgramOptionButton.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685052);
			DroneProgramOptionButton.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685053);
			DroneProgramOptionButton.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685054);
			DroneProgramOptionButton.NativeMethodInfoPtr_UnbindData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685055);
			DroneProgramOptionButton.NativeMethodInfoPtr_SetData_Public_Void_IDroneProgramOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685056);
			DroneProgramOptionButton.NativeMethodInfoPtr_SetError_Public_Void_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685057);
			DroneProgramOptionButton.NativeMethodInfoPtr_ClearError_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685058);
			DroneProgramOptionButton.NativeMethodInfoPtr_PlayInvalidAnimation_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685059);
			DroneProgramOptionButton.NativeMethodInfoPtr_ResumeDataUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685060);
			DroneProgramOptionButton.NativeMethodInfoPtr_NotifyInvalidSelectionAnimationComplete_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685061);
			DroneProgramOptionButton.NativeMethodInfoPtr_ShowInvalidOptionLabel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685062);
			DroneProgramOptionButton.NativeMethodInfoPtr_StopShowingInvalidOptionLabel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685063);
			DroneProgramOptionButton.NativeMethodInfoPtr_GetCurrentLabelString_Private_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685064);
			DroneProgramOptionButton.NativeMethodInfoPtr_GetCurrentLabelColor_Private_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685065);
			DroneProgramOptionButton.NativeMethodInfoPtr_HandleDataChanged_Private_Void_ProgramChangeReason_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685066);
			DroneProgramOptionButton.NativeMethodInfoPtr_CenterAlignContent_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685067);
			DroneProgramOptionButton.NativeMethodInfoPtr_CenterAlignX_Private_Static_Void_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685068);
			DroneProgramOptionButton.NativeMethodInfoPtr_CenterXNormalized_Private_Static_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685069);
			DroneProgramOptionButton.NativeMethodInfoPtr_UnityEngine_EventSystems_ISubmitHandler_OnSubmit_Private_Virtual_Final_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685070);
			DroneProgramOptionButton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr, 100685071);
		}

		// Token: 0x0600B176 RID: 45430 RVA: 0x0031CA7C File Offset: 0x0031AC7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226007, XrefRangeEnd = 226011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Submitted(UnityAction<DroneProgramOptionButton> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_add_Submitted_Public_add_Void_UnityAction_1_DroneProgramOptionButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B177 RID: 45431 RVA: 0x0031CAC0 File Offset: 0x0031ACC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226011, XrefRangeEnd = 226015, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Submitted(UnityAction<DroneProgramOptionButton> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_remove_Submitted_Public_rem_Void_UnityAction_1_DroneProgramOptionButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170037D5 RID: 14293
		// (get) Token: 0x0600B178 RID: 45432 RVA: 0x0031CB04 File Offset: 0x0031AD04
		public unsafe bool IsButtonFocusable
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226015, XrefRangeEnd = 226021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_get_IsButtonFocusable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B179 RID: 45433 RVA: 0x0031CB40 File Offset: 0x0031AD40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226021, XrefRangeEnd = 226026, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B17A RID: 45434 RVA: 0x0031CB74 File Offset: 0x0031AD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226026, XrefRangeEnd = 226027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B17B RID: 45435 RVA: 0x0031CBA8 File Offset: 0x0031ADA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226027, XrefRangeEnd = 226028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B17C RID: 45436 RVA: 0x0031CBDC File Offset: 0x0031ADDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226028, XrefRangeEnd = 226030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B17D RID: 45437 RVA: 0x0031CC10 File Offset: 0x0031AE10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226030, XrefRangeEnd = 226032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B17E RID: 45438 RVA: 0x0031CC44 File Offset: 0x0031AE44
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 226041, RefRangeEnd = 226043, XrefRangeStart = 226032, XrefRangeEnd = 226041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnbindData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_UnbindData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B17F RID: 45439 RVA: 0x0031CC78 File Offset: 0x0031AE78
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 226055, RefRangeEnd = 226058, XrefRangeStart = 226043, XrefRangeEnd = 226055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetData(IDroneProgramOption data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_SetData_Public_Void_IDroneProgramOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B180 RID: 45440 RVA: 0x0031CCBC File Offset: 0x0031AEBC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 226068, RefRangeEnd = 226072, XrefRangeStart = 226058, XrefRangeEnd = 226068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetError(LocalizedString errorString)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(errorString);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_SetError_Public_Void_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B181 RID: 45441 RVA: 0x0031CD00 File Offset: 0x0031AF00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226072, XrefRangeEnd = 226073, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearError()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_ClearError_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B182 RID: 45442 RVA: 0x0031CD34 File Offset: 0x0031AF34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226073, XrefRangeEnd = 226079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PlayInvalidAnimation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_PlayInvalidAnimation_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B183 RID: 45443 RVA: 0x0031CD68 File Offset: 0x0031AF68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226079, XrefRangeEnd = 226080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResumeDataUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_ResumeDataUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B184 RID: 45444 RVA: 0x0031CD9C File Offset: 0x0031AF9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226080, XrefRangeEnd = 226081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyInvalidSelectionAnimationComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_NotifyInvalidSelectionAnimationComplete_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B185 RID: 45445 RVA: 0x0031CDD0 File Offset: 0x0031AFD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226081, XrefRangeEnd = 226087, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ShowInvalidOptionLabel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_ShowInvalidOptionLabel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B186 RID: 45446 RVA: 0x0031CE04 File Offset: 0x0031B004
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226087, XrefRangeEnd = 226099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StopShowingInvalidOptionLabel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_StopShowingInvalidOptionLabel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B187 RID: 45447 RVA: 0x0031CE38 File Offset: 0x0031B038
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 226102, RefRangeEnd = 226104, XrefRangeStart = 226099, XrefRangeEnd = 226102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalizedString GetCurrentLabelString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_GetCurrentLabelString_Private_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600B188 RID: 45448 RVA: 0x0031CE78 File Offset: 0x0031B078
		[CallerCount(0)]
		public unsafe Color GetCurrentLabelColor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_GetCurrentLabelColor_Private_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B189 RID: 45449 RVA: 0x0031CEB4 File Offset: 0x0031B0B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 226124, RefRangeEnd = 226126, XrefRangeStart = 226104, XrefRangeEnd = 226124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDataChanged(ProgramChangeReason reason)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref reason;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_HandleDataChanged_Private_Void_ProgramChangeReason_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B18A RID: 45450 RVA: 0x0031CEF4 File Offset: 0x0031B0F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 226144, RefRangeEnd = 226145, XrefRangeStart = 226126, XrefRangeEnd = 226144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CenterAlignContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_CenterAlignContent_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B18B RID: 45451 RVA: 0x0031CF28 File Offset: 0x0031B128
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 226156, RefRangeEnd = 226158, XrefRangeStart = 226145, XrefRangeEnd = 226156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CenterAlignX(RectTransform target)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_CenterAlignX_Private_Static_Void_RectTransform_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B18C RID: 45452 RVA: 0x0031CF60 File Offset: 0x0031B160
		[CallerCount(0)]
		public unsafe static Vector2 CenterXNormalized(Vector2 value)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_CenterXNormalized_Private_Static_Vector2_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B18D RID: 45453 RVA: 0x0031CFA0 File Offset: 0x0031B1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226158, XrefRangeEnd = 226161, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_EventSystems_ISubmitHandler_OnSubmit(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr_UnityEngine_EventSystems_ISubmitHandler_OnSubmit_Private_Virtual_Final_New_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B18E RID: 45454 RVA: 0x0031CFE4 File Offset: 0x0031B1E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226161, XrefRangeEnd = 226208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneProgramOptionButton() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneProgramOptionButton>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneProgramOptionButton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B18F RID: 45455 RVA: 0x0005EDFE File Offset: 0x0005CFFE
		public DroneProgramOptionButton(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170037BE RID: 14270
		// (get) Token: 0x0600B190 RID: 45456 RVA: 0x0031D020 File Offset: 0x0031B220
		// (set) Token: 0x0600B191 RID: 45457 RVA: 0x0005EE07 File Offset: 0x0005D007
		public unsafe static int INVALID_SELECTION_TRIGGER
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(DroneProgramOptionButton.NativeFieldInfoPtr_INVALID_SELECTION_TRIGGER, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneProgramOptionButton.NativeFieldInfoPtr_INVALID_SELECTION_TRIGGER, (void*)(&value));
			}
		}

		// Token: 0x170037BF RID: 14271
		// (get) Token: 0x0600B192 RID: 45458 RVA: 0x0031D03C File Offset: 0x0031B23C
		// (set) Token: 0x0600B193 RID: 45459 RVA: 0x0005EE15 File Offset: 0x0005D015
		public unsafe Image _selectionIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__selectionIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__selectionIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037C0 RID: 14272
		// (get) Token: 0x0600B194 RID: 45460 RVA: 0x0031D06C File Offset: 0x0031B26C
		// (set) Token: 0x0600B195 RID: 45461 RVA: 0x0005EE34 File Offset: 0x0005D034
		public unsafe TMP_Text _headerLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__headerLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__headerLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037C1 RID: 14273
		// (get) Token: 0x0600B196 RID: 45462 RVA: 0x0031D09C File Offset: 0x0031B29C
		// (set) Token: 0x0600B197 RID: 45463 RVA: 0x0005EE53 File Offset: 0x0005D053
		public unsafe LocalizeStringEvent _selectionLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__selectionLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__selectionLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037C2 RID: 14274
		// (get) Token: 0x0600B198 RID: 45464 RVA: 0x0031D0CC File Offset: 0x0031B2CC
		// (set) Token: 0x0600B199 RID: 45465 RVA: 0x0005EE72 File Offset: 0x0005D072
		public unsafe SRButton _button
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__button);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SRButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__button), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037C3 RID: 14275
		// (get) Token: 0x0600B19A RID: 45466 RVA: 0x0031D0FC File Offset: 0x0031B2FC
		// (set) Token: 0x0600B19B RID: 45467 RVA: 0x0005EE91 File Offset: 0x0005D091
		public unsafe Animator _animator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__animator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__animator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037C4 RID: 14276
		// (get) Token: 0x0600B19C RID: 45468 RVA: 0x0031D12C File Offset: 0x0031B32C
		// (set) Token: 0x0600B19D RID: 45469 RVA: 0x0005EEB0 File Offset: 0x0005D0B0
		public unsafe RectTransform _promptContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__promptContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__promptContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037C5 RID: 14277
		// (get) Token: 0x0600B19E RID: 45470 RVA: 0x0031D15C File Offset: 0x0031B35C
		// (set) Token: 0x0600B19F RID: 45471 RVA: 0x0005EECF File Offset: 0x0005D0CF
		public unsafe Il2CppReferenceArray<RectTransform> _stretchToSidesWhenCentered
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__stretchToSidesWhenCentered);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RectTransform>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__stretchToSidesWhenCentered), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037C6 RID: 14278
		// (get) Token: 0x0600B1A0 RID: 45472 RVA: 0x0031D18C File Offset: 0x0031B38C
		// (set) Token: 0x0600B1A1 RID: 45473 RVA: 0x0005EEEE File Offset: 0x0005D0EE
		public unsafe LocalizedString _emptyTargetString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__emptyTargetString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__emptyTargetString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037C7 RID: 14279
		// (get) Token: 0x0600B1A2 RID: 45474 RVA: 0x0031D1BC File Offset: 0x0031B3BC
		// (set) Token: 0x0600B1A3 RID: 45475 RVA: 0x0005EF0D File Offset: 0x0005D10D
		public unsafe LocalizedString _invalidOptionString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__invalidOptionString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__invalidOptionString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037C8 RID: 14280
		// (get) Token: 0x0600B1A4 RID: 45476 RVA: 0x0031D1EC File Offset: 0x0031B3EC
		// (set) Token: 0x0600B1A5 RID: 45477 RVA: 0x0005EF2C File Offset: 0x0005D12C
		public unsafe Color _validSelectionColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__validSelectionColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__validSelectionColor)) = value;
			}
		}

		// Token: 0x170037C9 RID: 14281
		// (get) Token: 0x0600B1A6 RID: 45478 RVA: 0x0031D214 File Offset: 0x0031B414
		// (set) Token: 0x0600B1A7 RID: 45479 RVA: 0x0005EF47 File Offset: 0x0005D147
		public unsafe Color _invalidSelectionColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__invalidSelectionColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__invalidSelectionColor)) = value;
			}
		}

		// Token: 0x170037CA RID: 14282
		// (get) Token: 0x0600B1A8 RID: 45480 RVA: 0x0031D23C File Offset: 0x0031B43C
		// (set) Token: 0x0600B1A9 RID: 45481 RVA: 0x0005EF62 File Offset: 0x0005D162
		public unsafe UnityEvent _onHasValidTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__onHasValidTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__onHasValidTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037CB RID: 14283
		// (get) Token: 0x0600B1AA RID: 45482 RVA: 0x0031D26C File Offset: 0x0031B46C
		// (set) Token: 0x0600B1AB RID: 45483 RVA: 0x0005EF81 File Offset: 0x0005D181
		public unsafe UnityEvent _onHasEmptyTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__onHasEmptyTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__onHasEmptyTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037CC RID: 14284
		// (get) Token: 0x0600B1AC RID: 45484 RVA: 0x0031D29C File Offset: 0x0031B49C
		// (set) Token: 0x0600B1AD RID: 45485 RVA: 0x0005EFA0 File Offset: 0x0005D1A0
		public unsafe UnityEvent _beforeClearInvalidTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__beforeClearInvalidTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__beforeClearInvalidTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037CD RID: 14285
		// (get) Token: 0x0600B1AE RID: 45486 RVA: 0x0031D2CC File Offset: 0x0031B4CC
		// (set) Token: 0x0600B1AF RID: 45487 RVA: 0x0005EFBF File Offset: 0x0005D1BF
		public unsafe UnityEvent _afterClearInvalidTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__afterClearInvalidTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__afterClearInvalidTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037CE RID: 14286
		// (get) Token: 0x0600B1B0 RID: 45488 RVA: 0x0031D2FC File Offset: 0x0031B4FC
		// (set) Token: 0x0600B1B1 RID: 45489 RVA: 0x0005EFDE File Offset: 0x0005D1DE
		public unsafe UnityEvent<Color> _onSetLabelColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__onSetLabelColor);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent<Color>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__onSetLabelColor), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037CF RID: 14287
		// (get) Token: 0x0600B1B2 RID: 45490 RVA: 0x0031D32C File Offset: 0x0031B52C
		// (set) Token: 0x0600B1B3 RID: 45491 RVA: 0x0005EFFD File Offset: 0x0005D1FD
		public unsafe UnityEvent<DroneProgramOptionButton> _onSubmit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__onSubmit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEvent<DroneProgramOptionButton>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__onSubmit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037D0 RID: 14288
		// (get) Token: 0x0600B1B4 RID: 45492 RVA: 0x0031D35C File Offset: 0x0031B55C
		// (set) Token: 0x0600B1B5 RID: 45493 RVA: 0x0005F01C File Offset: 0x0005D21C
		public unsafe LocalizedString _errorLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__errorLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__errorLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037D1 RID: 14289
		// (get) Token: 0x0600B1B6 RID: 45494 RVA: 0x0031D38C File Offset: 0x0031B58C
		// (set) Token: 0x0600B1B7 RID: 45495 RVA: 0x0005F03B File Offset: 0x0005D23B
		public unsafe LocalizedString _overrideSelectionLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__overrideSelectionLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__overrideSelectionLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037D2 RID: 14290
		// (get) Token: 0x0600B1B8 RID: 45496 RVA: 0x0031D3BC File Offset: 0x0031B5BC
		// (set) Token: 0x0600B1B9 RID: 45497 RVA: 0x0005F05A File Offset: 0x0005D25A
		public unsafe IDroneProgramOption _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDroneProgramOption>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037D3 RID: 14291
		// (get) Token: 0x0600B1BA RID: 45498 RVA: 0x0031D3EC File Offset: 0x0031B5EC
		// (set) Token: 0x0600B1BB RID: 45499 RVA: 0x0005F079 File Offset: 0x0005D279
		public unsafe bool _delayDataUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__delayDataUpdate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__delayDataUpdate)) = value;
			}
		}

		// Token: 0x170037D4 RID: 14292
		// (get) Token: 0x0600B1BC RID: 45500 RVA: 0x0031D414 File Offset: 0x0031B614
		// (set) Token: 0x0600B1BD RID: 45501 RVA: 0x0005F094 File Offset: 0x0005D294
		public unsafe ProgramChangeReason _delayReason
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__delayReason);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneProgramOptionButton.NativeFieldInfoPtr__delayReason)) = value;
			}
		}

		// Token: 0x04007426 RID: 29734
		private static readonly IntPtr NativeFieldInfoPtr_INVALID_SELECTION_TRIGGER;

		// Token: 0x04007427 RID: 29735
		private static readonly IntPtr NativeFieldInfoPtr__selectionIcon;

		// Token: 0x04007428 RID: 29736
		private static readonly IntPtr NativeFieldInfoPtr__headerLabel;

		// Token: 0x04007429 RID: 29737
		private static readonly IntPtr NativeFieldInfoPtr__selectionLabel;

		// Token: 0x0400742A RID: 29738
		private static readonly IntPtr NativeFieldInfoPtr__button;

		// Token: 0x0400742B RID: 29739
		private static readonly IntPtr NativeFieldInfoPtr__animator;

		// Token: 0x0400742C RID: 29740
		private static readonly IntPtr NativeFieldInfoPtr__promptContainer;

		// Token: 0x0400742D RID: 29741
		private static readonly IntPtr NativeFieldInfoPtr__stretchToSidesWhenCentered;

		// Token: 0x0400742E RID: 29742
		private static readonly IntPtr NativeFieldInfoPtr__emptyTargetString;

		// Token: 0x0400742F RID: 29743
		private static readonly IntPtr NativeFieldInfoPtr__invalidOptionString;

		// Token: 0x04007430 RID: 29744
		private static readonly IntPtr NativeFieldInfoPtr__validSelectionColor;

		// Token: 0x04007431 RID: 29745
		private static readonly IntPtr NativeFieldInfoPtr__invalidSelectionColor;

		// Token: 0x04007432 RID: 29746
		private static readonly IntPtr NativeFieldInfoPtr__onHasValidTarget;

		// Token: 0x04007433 RID: 29747
		private static readonly IntPtr NativeFieldInfoPtr__onHasEmptyTarget;

		// Token: 0x04007434 RID: 29748
		private static readonly IntPtr NativeFieldInfoPtr__beforeClearInvalidTarget;

		// Token: 0x04007435 RID: 29749
		private static readonly IntPtr NativeFieldInfoPtr__afterClearInvalidTarget;

		// Token: 0x04007436 RID: 29750
		private static readonly IntPtr NativeFieldInfoPtr__onSetLabelColor;

		// Token: 0x04007437 RID: 29751
		private static readonly IntPtr NativeFieldInfoPtr__onSubmit;

		// Token: 0x04007438 RID: 29752
		private static readonly IntPtr NativeFieldInfoPtr__errorLabel;

		// Token: 0x04007439 RID: 29753
		private static readonly IntPtr NativeFieldInfoPtr__overrideSelectionLabel;

		// Token: 0x0400743A RID: 29754
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x0400743B RID: 29755
		private static readonly IntPtr NativeFieldInfoPtr__delayDataUpdate;

		// Token: 0x0400743C RID: 29756
		private static readonly IntPtr NativeFieldInfoPtr__delayReason;

		// Token: 0x0400743D RID: 29757
		private static readonly IntPtr NativeMethodInfoPtr_add_Submitted_Public_add_Void_UnityAction_1_DroneProgramOptionButton_0;

		// Token: 0x0400743E RID: 29758
		private static readonly IntPtr NativeMethodInfoPtr_remove_Submitted_Public_rem_Void_UnityAction_1_DroneProgramOptionButton_0;

		// Token: 0x0400743F RID: 29759
		private static readonly IntPtr NativeMethodInfoPtr_get_IsButtonFocusable_Public_get_Boolean_0;

		// Token: 0x04007440 RID: 29760
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04007441 RID: 29761
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04007442 RID: 29762
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04007443 RID: 29763
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04007444 RID: 29764
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04007445 RID: 29765
		private static readonly IntPtr NativeMethodInfoPtr_UnbindData_Private_Void_0;

		// Token: 0x04007446 RID: 29766
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Void_IDroneProgramOption_0;

		// Token: 0x04007447 RID: 29767
		private static readonly IntPtr NativeMethodInfoPtr_SetError_Public_Void_LocalizedString_0;

		// Token: 0x04007448 RID: 29768
		private static readonly IntPtr NativeMethodInfoPtr_ClearError_Public_Void_0;

		// Token: 0x04007449 RID: 29769
		private static readonly IntPtr NativeMethodInfoPtr_PlayInvalidAnimation_Public_Void_0;

		// Token: 0x0400744A RID: 29770
		private static readonly IntPtr NativeMethodInfoPtr_ResumeDataUpdate_Public_Void_0;

		// Token: 0x0400744B RID: 29771
		private static readonly IntPtr NativeMethodInfoPtr_NotifyInvalidSelectionAnimationComplete_Public_Void_0;

		// Token: 0x0400744C RID: 29772
		private static readonly IntPtr NativeMethodInfoPtr_ShowInvalidOptionLabel_Public_Void_0;

		// Token: 0x0400744D RID: 29773
		private static readonly IntPtr NativeMethodInfoPtr_StopShowingInvalidOptionLabel_Public_Void_0;

		// Token: 0x0400744E RID: 29774
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentLabelString_Private_LocalizedString_0;

		// Token: 0x0400744F RID: 29775
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentLabelColor_Private_Color_0;

		// Token: 0x04007450 RID: 29776
		private static readonly IntPtr NativeMethodInfoPtr_HandleDataChanged_Private_Void_ProgramChangeReason_0;

		// Token: 0x04007451 RID: 29777
		private static readonly IntPtr NativeMethodInfoPtr_CenterAlignContent_Public_Void_0;

		// Token: 0x04007452 RID: 29778
		private static readonly IntPtr NativeMethodInfoPtr_CenterAlignX_Private_Static_Void_RectTransform_0;

		// Token: 0x04007453 RID: 29779
		private static readonly IntPtr NativeMethodInfoPtr_CenterXNormalized_Private_Static_Vector2_Vector2_0;

		// Token: 0x04007454 RID: 29780
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_ISubmitHandler_OnSubmit_Private_Virtual_Final_New_Void_BaseEventData_0;

		// Token: 0x04007455 RID: 29781
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
