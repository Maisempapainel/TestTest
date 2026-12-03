using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.CommonControls;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppMonomiPark.SlimeRancher.UI.Framework;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Animation;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Audio;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Data;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x02000888 RID: 2184
	public class DroneOptionPickerUI : MonoBehaviour
	{
		// Token: 0x0600B0BA RID: 45242 RVA: 0x0031A57C File Offset: 0x0031877C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneOptionPickerUI()
		{
			Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneOptionPickerUI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr);
			DroneOptionPickerUI.NativeFieldInfoPtr__listView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_listView");
			DroneOptionPickerUI.NativeFieldInfoPtr__fader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_fader");
			DroneOptionPickerUI.NativeFieldInfoPtr__titleLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_titleLabel");
			DroneOptionPickerUI.NativeFieldInfoPtr__selectionHeaderLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_selectionHeaderLabel");
			DroneOptionPickerUI.NativeFieldInfoPtr__selectionNameLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_selectionNameLabel");
			DroneOptionPickerUI.NativeFieldInfoPtr__selectionIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_selectionIcon");
			DroneOptionPickerUI.NativeFieldInfoPtr__tooltip = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_tooltip");
			DroneOptionPickerUI.NativeFieldInfoPtr__noneSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_noneSprite");
			DroneOptionPickerUI.NativeFieldInfoPtr__noneLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_noneLabel");
			DroneOptionPickerUI.NativeFieldInfoPtr__openAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_openAudioCue");
			DroneOptionPickerUI.NativeFieldInfoPtr__canceledAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_canceledAudioCue");
			DroneOptionPickerUI.NativeFieldInfoPtr__confirmedAudioCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_confirmedAudioCue");
			DroneOptionPickerUI.NativeFieldInfoPtr__onSubmit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_onSubmit");
			DroneOptionPickerUI.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_data");
			DroneOptionPickerUI.NativeFieldInfoPtr__submitted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "_submitted");
			DroneOptionPickerUI.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, 100685001);
			DroneOptionPickerUI.NativeMethodInfoPtr_HandleListScrollChanged_Private_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, 100685002);
			DroneOptionPickerUI.NativeMethodInfoPtr_HandleSelectionChanged_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, 100685003);
			DroneOptionPickerUI.NativeMethodInfoPtr_UpdateTooltip_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, 100685004);
			DroneOptionPickerUI.NativeMethodInfoPtr_SetData_Public_Void_byref_Setup_IReadOnlyList_1_IDroneUIProgramDefinition_Int32_Action_1_IUIDisplayData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, 100685005);
			DroneOptionPickerUI.NativeMethodInfoPtr_OnSubmit_Public_Virtual_Final_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, 100685006);
			DroneOptionPickerUI.NativeMethodInfoPtr_HandleFadeInStart_Private_Void_IAnimatedFader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, 100685007);
			DroneOptionPickerUI.NativeMethodInfoPtr_HandleFadeOutStart_Private_Void_IAnimatedFader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, 100685008);
			DroneOptionPickerUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, 100685009);
		}

		// Token: 0x0600B0BB RID: 45243 RVA: 0x0031A78C File Offset: 0x0031898C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225187, XrefRangeEnd = 225235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerUI.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0BC RID: 45244 RVA: 0x0031A7C0 File Offset: 0x003189C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225235, XrefRangeEnd = 225243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleListScrollChanged(double scrollPercent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref scrollPercent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerUI.NativeMethodInfoPtr_HandleListScrollChanged_Private_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0BD RID: 45245 RVA: 0x0031A800 File Offset: 0x00318A00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225243, XrefRangeEnd = 225244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSelectionChanged(int itemIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref itemIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerUI.NativeMethodInfoPtr_HandleSelectionChanged_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0BE RID: 45246 RVA: 0x0031A840 File Offset: 0x00318A40
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 225262, RefRangeEnd = 225264, XrefRangeStart = 225244, XrefRangeEnd = 225262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTooltip(int itemIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref itemIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerUI.NativeMethodInfoPtr_UpdateTooltip_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0BF RID: 45247 RVA: 0x0031A880 File Offset: 0x00318A80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 225313, RefRangeEnd = 225316, XrefRangeStart = 225264, XrefRangeEnd = 225313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetData([In] ref DroneOptionPickerUI.Setup setup, IReadOnlyList<IDroneUIProgramDefinition> data, int selectedIndex, Action<IUIDisplayData> onSubmit)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(setup));
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref selectedIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onSubmit);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerUI.NativeMethodInfoPtr_SetData_Public_Void_byref_Setup_IReadOnlyList_1_IDroneUIProgramDefinition_Int32_Action_1_IUIDisplayData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0C0 RID: 45248 RVA: 0x0031A8FC File Offset: 0x00318AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225316, XrefRangeEnd = 225325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnSubmit(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerUI.NativeMethodInfoPtr_OnSubmit_Public_Virtual_Final_New_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0C1 RID: 45249 RVA: 0x0031A940 File Offset: 0x00318B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225325, XrefRangeEnd = 225326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleFadeInStart(IAnimatedFader sourceFader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceFader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerUI.NativeMethodInfoPtr_HandleFadeInStart_Private_Void_IAnimatedFader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0C2 RID: 45250 RVA: 0x0031A984 File Offset: 0x00318B84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225326, XrefRangeEnd = 225327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleFadeOutStart(IAnimatedFader sourceFader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sourceFader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerUI.NativeMethodInfoPtr_HandleFadeOutStart_Private_Void_IAnimatedFader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0C3 RID: 45251 RVA: 0x0031A9C8 File Offset: 0x00318BC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225327, XrefRangeEnd = 225342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneOptionPickerUI() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0C4 RID: 45252 RVA: 0x0005E4DD File Offset: 0x0005C6DD
		public DroneOptionPickerUI(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003778 RID: 14200
		// (get) Token: 0x0600B0C5 RID: 45253 RVA: 0x0031AA04 File Offset: 0x00318C04
		// (set) Token: 0x0600B0C6 RID: 45254 RVA: 0x0005E4E6 File Offset: 0x0005C6E6
		public unsafe ComponentInterface<IDataListView> _listView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__listView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentInterface<IDataListView>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__listView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003779 RID: 14201
		// (get) Token: 0x0600B0C7 RID: 45255 RVA: 0x0031AA34 File Offset: 0x00318C34
		// (set) Token: 0x0600B0C8 RID: 45256 RVA: 0x0005E505 File Offset: 0x0005C705
		public unsafe ComponentInterface<IFaderEventBroadcaster> _fader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__fader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentInterface<IFaderEventBroadcaster>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__fader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700377A RID: 14202
		// (get) Token: 0x0600B0C9 RID: 45257 RVA: 0x0031AA64 File Offset: 0x00318C64
		// (set) Token: 0x0600B0CA RID: 45258 RVA: 0x0005E524 File Offset: 0x0005C724
		public unsafe LocalizeStringEvent _titleLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__titleLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__titleLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700377B RID: 14203
		// (get) Token: 0x0600B0CB RID: 45259 RVA: 0x0031AA94 File Offset: 0x00318C94
		// (set) Token: 0x0600B0CC RID: 45260 RVA: 0x0005E543 File Offset: 0x0005C743
		public unsafe LocalizeStringEvent _selectionHeaderLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__selectionHeaderLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__selectionHeaderLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700377C RID: 14204
		// (get) Token: 0x0600B0CD RID: 45261 RVA: 0x0031AAC4 File Offset: 0x00318CC4
		// (set) Token: 0x0600B0CE RID: 45262 RVA: 0x0005E562 File Offset: 0x0005C762
		public unsafe LocalizeStringEvent _selectionNameLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__selectionNameLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__selectionNameLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700377D RID: 14205
		// (get) Token: 0x0600B0CF RID: 45263 RVA: 0x0031AAF4 File Offset: 0x00318CF4
		// (set) Token: 0x0600B0D0 RID: 45264 RVA: 0x0005E581 File Offset: 0x0005C781
		public unsafe Image _selectionIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__selectionIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__selectionIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700377E RID: 14206
		// (get) Token: 0x0600B0D1 RID: 45265 RVA: 0x0031AB24 File Offset: 0x00318D24
		// (set) Token: 0x0600B0D2 RID: 45266 RVA: 0x0005E5A0 File Offset: 0x0005C7A0
		public unsafe TooltipLabel _tooltip
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__tooltip);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TooltipLabel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__tooltip), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700377F RID: 14207
		// (get) Token: 0x0600B0D3 RID: 45267 RVA: 0x0031AB54 File Offset: 0x00318D54
		// (set) Token: 0x0600B0D4 RID: 45268 RVA: 0x0005E5BF File Offset: 0x0005C7BF
		public unsafe Sprite _noneSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__noneSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__noneSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003780 RID: 14208
		// (get) Token: 0x0600B0D5 RID: 45269 RVA: 0x0031AB84 File Offset: 0x00318D84
		// (set) Token: 0x0600B0D6 RID: 45270 RVA: 0x0005E5DE File Offset: 0x0005C7DE
		public unsafe LocalizedString _noneLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__noneLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__noneLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003781 RID: 14209
		// (get) Token: 0x0600B0D7 RID: 45271 RVA: 0x0031ABB4 File Offset: 0x00318DB4
		// (set) Token: 0x0600B0D8 RID: 45272 RVA: 0x0005E5FD File Offset: 0x0005C7FD
		public UIAudioCueHandle _openAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__openAudioCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__openAudioCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17003782 RID: 14210
		// (get) Token: 0x0600B0D9 RID: 45273 RVA: 0x0031ABE4 File Offset: 0x00318DE4
		// (set) Token: 0x0600B0DA RID: 45274 RVA: 0x0005E62B File Offset: 0x0005C82B
		public UIAudioCueHandle _canceledAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__canceledAudioCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__canceledAudioCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17003783 RID: 14211
		// (get) Token: 0x0600B0DB RID: 45275 RVA: 0x0031AC14 File Offset: 0x00318E14
		// (set) Token: 0x0600B0DC RID: 45276 RVA: 0x0005E659 File Offset: 0x0005C859
		public UIAudioCueHandle _confirmedAudioCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__confirmedAudioCue);
				return new UIAudioCueHandle(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__confirmedAudioCue), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<UIAudioCueHandle>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17003784 RID: 14212
		// (get) Token: 0x0600B0DD RID: 45277 RVA: 0x0031AC44 File Offset: 0x00318E44
		// (set) Token: 0x0600B0DE RID: 45278 RVA: 0x0005E687 File Offset: 0x0005C887
		public unsafe Action<IUIDisplayData> _onSubmit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__onSubmit);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IUIDisplayData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__onSubmit), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003785 RID: 14213
		// (get) Token: 0x0600B0DF RID: 45279 RVA: 0x0031AC74 File Offset: 0x00318E74
		// (set) Token: 0x0600B0E0 RID: 45280 RVA: 0x0005E6A6 File Offset: 0x0005C8A6
		public unsafe IReadOnlyList<IUIDisplayData> _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<IUIDisplayData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003786 RID: 14214
		// (get) Token: 0x0600B0E1 RID: 45281 RVA: 0x0031ACA4 File Offset: 0x00318EA4
		// (set) Token: 0x0600B0E2 RID: 45282 RVA: 0x0005E6C5 File Offset: 0x0005C8C5
		public unsafe bool _submitted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__submitted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.NativeFieldInfoPtr__submitted)) = value;
			}
		}

		// Token: 0x040073B5 RID: 29621
		private static readonly IntPtr NativeFieldInfoPtr__listView;

		// Token: 0x040073B6 RID: 29622
		private static readonly IntPtr NativeFieldInfoPtr__fader;

		// Token: 0x040073B7 RID: 29623
		private static readonly IntPtr NativeFieldInfoPtr__titleLabel;

		// Token: 0x040073B8 RID: 29624
		private static readonly IntPtr NativeFieldInfoPtr__selectionHeaderLabel;

		// Token: 0x040073B9 RID: 29625
		private static readonly IntPtr NativeFieldInfoPtr__selectionNameLabel;

		// Token: 0x040073BA RID: 29626
		private static readonly IntPtr NativeFieldInfoPtr__selectionIcon;

		// Token: 0x040073BB RID: 29627
		private static readonly IntPtr NativeFieldInfoPtr__tooltip;

		// Token: 0x040073BC RID: 29628
		private static readonly IntPtr NativeFieldInfoPtr__noneSprite;

		// Token: 0x040073BD RID: 29629
		private static readonly IntPtr NativeFieldInfoPtr__noneLabel;

		// Token: 0x040073BE RID: 29630
		private static readonly IntPtr NativeFieldInfoPtr__openAudioCue;

		// Token: 0x040073BF RID: 29631
		private static readonly IntPtr NativeFieldInfoPtr__canceledAudioCue;

		// Token: 0x040073C0 RID: 29632
		private static readonly IntPtr NativeFieldInfoPtr__confirmedAudioCue;

		// Token: 0x040073C1 RID: 29633
		private static readonly IntPtr NativeFieldInfoPtr__onSubmit;

		// Token: 0x040073C2 RID: 29634
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x040073C3 RID: 29635
		private static readonly IntPtr NativeFieldInfoPtr__submitted;

		// Token: 0x040073C4 RID: 29636
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x040073C5 RID: 29637
		private static readonly IntPtr NativeMethodInfoPtr_HandleListScrollChanged_Private_Void_Double_0;

		// Token: 0x040073C6 RID: 29638
		private static readonly IntPtr NativeMethodInfoPtr_HandleSelectionChanged_Private_Void_Int32_0;

		// Token: 0x040073C7 RID: 29639
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTooltip_Private_Void_Int32_0;

		// Token: 0x040073C8 RID: 29640
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Void_byref_Setup_IReadOnlyList_1_IDroneUIProgramDefinition_Int32_Action_1_IUIDisplayData_0;

		// Token: 0x040073C9 RID: 29641
		private static readonly IntPtr NativeMethodInfoPtr_OnSubmit_Public_Virtual_Final_New_Void_BaseEventData_0;

		// Token: 0x040073CA RID: 29642
		private static readonly IntPtr NativeMethodInfoPtr_HandleFadeInStart_Private_Void_IAnimatedFader_0;

		// Token: 0x040073CB RID: 29643
		private static readonly IntPtr NativeMethodInfoPtr_HandleFadeOutStart_Private_Void_IAnimatedFader_0;

		// Token: 0x040073CC RID: 29644
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200159A RID: 5530
		[Serializable]
		public sealed class Setup : ValueType
		{
			// Token: 0x06017686 RID: 95878 RVA: 0x0058A124 File Offset: 0x00588324
			// Note: this type is marked as 'beforefieldinit'.
			static Setup()
			{
				Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneOptionPickerUI>.NativeClassPtr, "Setup");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr);
				DroneOptionPickerUI.Setup.NativeFieldInfoPtr_Title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr, "Title");
				DroneOptionPickerUI.Setup.NativeFieldInfoPtr_SelectionHeader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr, "SelectionHeader");
			}

			// Token: 0x06017687 RID: 95879 RVA: 0x000C68C0 File Offset: 0x000C4AC0
			public Setup(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06017688 RID: 95880 RVA: 0x000C68C9 File Offset: 0x000C4AC9
			public Setup() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneOptionPickerUI.Setup>.NativeClassPtr))
			{
			}

			// Token: 0x1700785C RID: 30812
			// (get) Token: 0x06017689 RID: 95881 RVA: 0x0058A178 File Offset: 0x00588378
			// (set) Token: 0x0601768A RID: 95882 RVA: 0x000C68DB File Offset: 0x000C4ADB
			public unsafe LocalizedString Title
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.Setup.NativeFieldInfoPtr_Title);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.Setup.NativeFieldInfoPtr_Title), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700785D RID: 30813
			// (get) Token: 0x0601768B RID: 95883 RVA: 0x0058A1A8 File Offset: 0x005883A8
			// (set) Token: 0x0601768C RID: 95884 RVA: 0x000C68FA File Offset: 0x000C4AFA
			public unsafe LocalizedString SelectionHeader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.Setup.NativeFieldInfoPtr_SelectionHeader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerUI.Setup.NativeFieldInfoPtr_SelectionHeader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F265 RID: 62053
			private static readonly IntPtr NativeFieldInfoPtr_Title;

			// Token: 0x0400F266 RID: 62054
			private static readonly IntPtr NativeFieldInfoPtr_SelectionHeader;
		}
	}
}
