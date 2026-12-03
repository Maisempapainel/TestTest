using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.Map;
using Il2CppMonomiPark.SlimeRancher.UI.ButtonBehavior;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Data;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Interaction.Focus;
using Il2CppMonomiPark.SlimeRancher.UI.Style;
using Il2CppSystem;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x02000882 RID: 2178
	public class DroneListButton : MonoBehaviour
	{
		// Token: 0x0600B01F RID: 45087 RVA: 0x003189B8 File Offset: 0x00316BB8
		// Note: this type is marked as 'beforefieldinit'.
		static DroneListButton()
		{
			Il2CppClassPointerStore<DroneListButton>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneListButton");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr);
			DroneListButton.NativeFieldInfoPtr__typeIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_typeIcon");
			DroneListButton.NativeFieldInfoPtr__fuelIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_fuelIcon");
			DroneListButton.NativeFieldInfoPtr__faceIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_faceIcon");
			DroneListButton.NativeFieldInfoPtr__locationIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_locationIcon");
			DroneListButton.NativeFieldInfoPtr__targetIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_targetIcon");
			DroneListButton.NativeFieldInfoPtr__sourceIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_sourceIcon");
			DroneListButton.NativeFieldInfoPtr__destinationIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_destinationIcon");
			DroneListButton.NativeFieldInfoPtr__fuelBacker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_fuelBacker");
			DroneListButton.NativeFieldInfoPtr__fuelLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_fuelLabel");
			DroneListButton.NativeFieldInfoPtr__button = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_button");
			DroneListButton.NativeFieldInfoPtr__displayConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_displayConfiguration");
			DroneListButton.NativeFieldInfoPtr__fuelIconsConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_fuelIconsConfiguration");
			DroneListButton.NativeFieldInfoPtr__faceIconsConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_faceIconsConfiguration");
			DroneListButton.NativeFieldInfoPtr__energyLevelConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_energyLevelConfig");
			DroneListButton.NativeFieldInfoPtr__sceneGroupMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_sceneGroupMapping");
			DroneListButton.NativeFieldInfoPtr__mainColorStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_mainColorStyle");
			DroneListButton.NativeFieldInfoPtr__alternateIndexColorStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_alternateIndexColorStyle");
			DroneListButton.NativeFieldInfoPtr__fuelLevelLabelColors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_fuelLevelLabelColors");
			DroneListButton.NativeFieldInfoPtr__viewModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "_viewModel");
			DroneListButton.NativeMethodInfoPtr_BindItem_Public_Virtual_Final_New_Void_Int32_DroneListEntryViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, 100684959);
			DroneListButton.NativeMethodInfoPtr_TrySetSpriteOrHide_Private_Static_Void_Image_IUIDisplayData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, 100684960);
			DroneListButton.NativeMethodInfoPtr_UnbindItem_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, 100684961);
			DroneListButton.NativeMethodInfoPtr_UnityEngine_EventSystems_ISubmitHandler_OnSubmit_Private_Virtual_Final_New_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, 100684962);
			DroneListButton.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Interaction_IFocusReceivedHandler_OnFocusReceived_Private_Virtual_Final_New_Void_FocusChangeEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, 100684963);
			DroneListButton.NativeMethodInfoPtr_OnFocusLost_Public_Virtual_Final_New_Void_FocusChangeEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, 100684964);
			DroneListButton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, 100684965);
		}

		// Token: 0x0600B020 RID: 45088 RVA: 0x00318BF0 File Offset: 0x00316DF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224737, XrefRangeEnd = 224803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void BindItem(int index, DroneListEntryViewModel data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListButton.NativeMethodInfoPtr_BindItem_Public_Virtual_Final_New_Void_Int32_DroneListEntryViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B021 RID: 45089 RVA: 0x00318C40 File Offset: 0x00316E40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224803, XrefRangeEnd = 224809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void TrySetSpriteOrHide(Image icon, IUIDisplayData source)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(icon);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListButton.NativeMethodInfoPtr_TrySetSpriteOrHide_Private_Static_Void_Image_IUIDisplayData_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B022 RID: 45090 RVA: 0x00318C88 File Offset: 0x00316E88
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnbindItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListButton.NativeMethodInfoPtr_UnbindItem_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B023 RID: 45091 RVA: 0x00318CBC File Offset: 0x00316EBC
		[CallerCount(0)]
		public unsafe virtual void UnityEngine_EventSystems_ISubmitHandler_OnSubmit(BaseEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListButton.NativeMethodInfoPtr_UnityEngine_EventSystems_ISubmitHandler_OnSubmit_Private_Virtual_Final_New_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B024 RID: 45092 RVA: 0x00318D00 File Offset: 0x00316F00
		[CallerCount(0)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Interaction_IFocusReceivedHandler_OnFocusReceived(FocusChangeEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListButton.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Interaction_IFocusReceivedHandler_OnFocusReceived_Private_Virtual_Final_New_Void_FocusChangeEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B025 RID: 45093 RVA: 0x00318D44 File Offset: 0x00316F44
		[CallerCount(0)]
		public unsafe virtual void OnFocusLost(FocusChangeEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListButton.NativeMethodInfoPtr_OnFocusLost_Public_Virtual_Final_New_Void_FocusChangeEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B026 RID: 45094 RVA: 0x00318D88 File Offset: 0x00316F88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224809, XrefRangeEnd = 224849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneListButton() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListButton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B027 RID: 45095 RVA: 0x0005DE3E File Offset: 0x0005C03E
		public DroneListButton(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003742 RID: 14146
		// (get) Token: 0x0600B028 RID: 45096 RVA: 0x00318DC4 File Offset: 0x00316FC4
		// (set) Token: 0x0600B029 RID: 45097 RVA: 0x0005DE47 File Offset: 0x0005C047
		public unsafe Image _typeIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__typeIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__typeIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003743 RID: 14147
		// (get) Token: 0x0600B02A RID: 45098 RVA: 0x00318DF4 File Offset: 0x00316FF4
		// (set) Token: 0x0600B02B RID: 45099 RVA: 0x0005DE66 File Offset: 0x0005C066
		public unsafe Image _fuelIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__fuelIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__fuelIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003744 RID: 14148
		// (get) Token: 0x0600B02C RID: 45100 RVA: 0x00318E24 File Offset: 0x00317024
		// (set) Token: 0x0600B02D RID: 45101 RVA: 0x0005DE85 File Offset: 0x0005C085
		public unsafe Image _faceIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__faceIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__faceIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003745 RID: 14149
		// (get) Token: 0x0600B02E RID: 45102 RVA: 0x00318E54 File Offset: 0x00317054
		// (set) Token: 0x0600B02F RID: 45103 RVA: 0x0005DEA4 File Offset: 0x0005C0A4
		public unsafe Image _locationIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__locationIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__locationIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003746 RID: 14150
		// (get) Token: 0x0600B030 RID: 45104 RVA: 0x00318E84 File Offset: 0x00317084
		// (set) Token: 0x0600B031 RID: 45105 RVA: 0x0005DEC3 File Offset: 0x0005C0C3
		public unsafe Image _targetIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__targetIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__targetIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003747 RID: 14151
		// (get) Token: 0x0600B032 RID: 45106 RVA: 0x00318EB4 File Offset: 0x003170B4
		// (set) Token: 0x0600B033 RID: 45107 RVA: 0x0005DEE2 File Offset: 0x0005C0E2
		public unsafe Image _sourceIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__sourceIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__sourceIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003748 RID: 14152
		// (get) Token: 0x0600B034 RID: 45108 RVA: 0x00318EE4 File Offset: 0x003170E4
		// (set) Token: 0x0600B035 RID: 45109 RVA: 0x0005DF01 File Offset: 0x0005C101
		public unsafe Image _destinationIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__destinationIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__destinationIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003749 RID: 14153
		// (get) Token: 0x0600B036 RID: 45110 RVA: 0x00318F14 File Offset: 0x00317114
		// (set) Token: 0x0600B037 RID: 45111 RVA: 0x0005DF20 File Offset: 0x0005C120
		public unsafe Graphic _fuelBacker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__fuelBacker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Graphic>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__fuelBacker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700374A RID: 14154
		// (get) Token: 0x0600B038 RID: 45112 RVA: 0x00318F44 File Offset: 0x00317144
		// (set) Token: 0x0600B039 RID: 45113 RVA: 0x0005DF3F File Offset: 0x0005C13F
		public unsafe TMP_Text _fuelLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__fuelLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__fuelLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700374B RID: 14155
		// (get) Token: 0x0600B03A RID: 45114 RVA: 0x00318F74 File Offset: 0x00317174
		// (set) Token: 0x0600B03B RID: 45115 RVA: 0x0005DF5E File Offset: 0x0005C15E
		public unsafe SRButton _button
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__button);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SRButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__button), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700374C RID: 14156
		// (get) Token: 0x0600B03C RID: 45116 RVA: 0x00318FA4 File Offset: 0x003171A4
		// (set) Token: 0x0600B03D RID: 45117 RVA: 0x0005DF7D File Offset: 0x0005C17D
		public unsafe DroneTypeDisplayConfiguration _displayConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__displayConfiguration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTypeDisplayConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__displayConfiguration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700374D RID: 14157
		// (get) Token: 0x0600B03E RID: 45118 RVA: 0x00318FD4 File Offset: 0x003171D4
		// (set) Token: 0x0600B03F RID: 45119 RVA: 0x0005DF9C File Offset: 0x0005C19C
		public unsafe DroneIconsConfiguration _fuelIconsConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__fuelIconsConfiguration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneIconsConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__fuelIconsConfiguration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700374E RID: 14158
		// (get) Token: 0x0600B040 RID: 45120 RVA: 0x00319004 File Offset: 0x00317204
		// (set) Token: 0x0600B041 RID: 45121 RVA: 0x0005DFBB File Offset: 0x0005C1BB
		public unsafe DroneIconsConfiguration _faceIconsConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__faceIconsConfiguration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneIconsConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__faceIconsConfiguration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700374F RID: 14159
		// (get) Token: 0x0600B042 RID: 45122 RVA: 0x00319034 File Offset: 0x00317234
		// (set) Token: 0x0600B043 RID: 45123 RVA: 0x0005DFDA File Offset: 0x0005C1DA
		public unsafe DroneEnergyLevelConfig _energyLevelConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__energyLevelConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneEnergyLevelConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__energyLevelConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003750 RID: 14160
		// (get) Token: 0x0600B044 RID: 45124 RVA: 0x00319064 File Offset: 0x00317264
		// (set) Token: 0x0600B045 RID: 45125 RVA: 0x0005DFF9 File Offset: 0x0005C1F9
		public unsafe ZoneSceneGroupMapping _sceneGroupMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__sceneGroupMapping);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneSceneGroupMapping>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__sceneGroupMapping), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003751 RID: 14161
		// (get) Token: 0x0600B046 RID: 45126 RVA: 0x00319094 File Offset: 0x00317294
		// (set) Token: 0x0600B047 RID: 45127 RVA: 0x0005E018 File Offset: 0x0005C218
		public unsafe ButtonStateColorsSingleStyle _mainColorStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__mainColorStyle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ButtonStateColorsSingleStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__mainColorStyle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003752 RID: 14162
		// (get) Token: 0x0600B048 RID: 45128 RVA: 0x003190C4 File Offset: 0x003172C4
		// (set) Token: 0x0600B049 RID: 45129 RVA: 0x0005E037 File Offset: 0x0005C237
		public unsafe ButtonStateColorsSingleStyle _alternateIndexColorStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__alternateIndexColorStyle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ButtonStateColorsSingleStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__alternateIndexColorStyle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003753 RID: 14163
		// (get) Token: 0x0600B04A RID: 45130 RVA: 0x003190F4 File Offset: 0x003172F4
		// (set) Token: 0x0600B04B RID: 45131 RVA: 0x0005E056 File Offset: 0x0005C256
		public unsafe Il2CppReferenceArray<DroneListButton.FuelLevelColors> _fuelLevelLabelColors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__fuelLevelLabelColors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DroneListButton.FuelLevelColors>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__fuelLevelLabelColors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003754 RID: 14164
		// (get) Token: 0x0600B04C RID: 45132 RVA: 0x00319124 File Offset: 0x00317324
		// (set) Token: 0x0600B04D RID: 45133 RVA: 0x0005E075 File Offset: 0x0005C275
		public unsafe DroneListEntryViewModel _viewModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__viewModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneListEntryViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.NativeFieldInfoPtr__viewModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007356 RID: 29526
		private static readonly IntPtr NativeFieldInfoPtr__typeIcon;

		// Token: 0x04007357 RID: 29527
		private static readonly IntPtr NativeFieldInfoPtr__fuelIcon;

		// Token: 0x04007358 RID: 29528
		private static readonly IntPtr NativeFieldInfoPtr__faceIcon;

		// Token: 0x04007359 RID: 29529
		private static readonly IntPtr NativeFieldInfoPtr__locationIcon;

		// Token: 0x0400735A RID: 29530
		private static readonly IntPtr NativeFieldInfoPtr__targetIcon;

		// Token: 0x0400735B RID: 29531
		private static readonly IntPtr NativeFieldInfoPtr__sourceIcon;

		// Token: 0x0400735C RID: 29532
		private static readonly IntPtr NativeFieldInfoPtr__destinationIcon;

		// Token: 0x0400735D RID: 29533
		private static readonly IntPtr NativeFieldInfoPtr__fuelBacker;

		// Token: 0x0400735E RID: 29534
		private static readonly IntPtr NativeFieldInfoPtr__fuelLabel;

		// Token: 0x0400735F RID: 29535
		private static readonly IntPtr NativeFieldInfoPtr__button;

		// Token: 0x04007360 RID: 29536
		private static readonly IntPtr NativeFieldInfoPtr__displayConfiguration;

		// Token: 0x04007361 RID: 29537
		private static readonly IntPtr NativeFieldInfoPtr__fuelIconsConfiguration;

		// Token: 0x04007362 RID: 29538
		private static readonly IntPtr NativeFieldInfoPtr__faceIconsConfiguration;

		// Token: 0x04007363 RID: 29539
		private static readonly IntPtr NativeFieldInfoPtr__energyLevelConfig;

		// Token: 0x04007364 RID: 29540
		private static readonly IntPtr NativeFieldInfoPtr__sceneGroupMapping;

		// Token: 0x04007365 RID: 29541
		private static readonly IntPtr NativeFieldInfoPtr__mainColorStyle;

		// Token: 0x04007366 RID: 29542
		private static readonly IntPtr NativeFieldInfoPtr__alternateIndexColorStyle;

		// Token: 0x04007367 RID: 29543
		private static readonly IntPtr NativeFieldInfoPtr__fuelLevelLabelColors;

		// Token: 0x04007368 RID: 29544
		private static readonly IntPtr NativeFieldInfoPtr__viewModel;

		// Token: 0x04007369 RID: 29545
		private static readonly IntPtr NativeMethodInfoPtr_BindItem_Public_Virtual_Final_New_Void_Int32_DroneListEntryViewModel_0;

		// Token: 0x0400736A RID: 29546
		private static readonly IntPtr NativeMethodInfoPtr_TrySetSpriteOrHide_Private_Static_Void_Image_IUIDisplayData_0;

		// Token: 0x0400736B RID: 29547
		private static readonly IntPtr NativeMethodInfoPtr_UnbindItem_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400736C RID: 29548
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_ISubmitHandler_OnSubmit_Private_Virtual_Final_New_Void_BaseEventData_0;

		// Token: 0x0400736D RID: 29549
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Interaction_IFocusReceivedHandler_OnFocusReceived_Private_Virtual_Final_New_Void_FocusChangeEvent_0;

		// Token: 0x0400736E RID: 29550
		private static readonly IntPtr NativeMethodInfoPtr_OnFocusLost_Public_Virtual_Final_New_Void_FocusChangeEvent_0;

		// Token: 0x0400736F RID: 29551
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001597 RID: 5527
		[Serializable]
		public class FuelLevelColors : Il2CppSystem.Object
		{
			// Token: 0x06017671 RID: 95857 RVA: 0x00589DB4 File Offset: 0x00587FB4
			// Note: this type is marked as 'beforefieldinit'.
			static FuelLevelColors()
			{
				Il2CppClassPointerStore<DroneListButton.FuelLevelColors>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "FuelLevelColors");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneListButton.FuelLevelColors>.NativeClassPtr);
				DroneListButton.FuelLevelColors.NativeFieldInfoPtr_EnergyMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton.FuelLevelColors>.NativeClassPtr, "EnergyMode");
				DroneListButton.FuelLevelColors.NativeFieldInfoPtr_TextColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton.FuelLevelColors>.NativeClassPtr, "TextColor");
				DroneListButton.FuelLevelColors.NativeFieldInfoPtr_BackgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton.FuelLevelColors>.NativeClassPtr, "BackgroundColor");
				DroneListButton.FuelLevelColors.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListButton.FuelLevelColors>.NativeClassPtr, 100684966);
			}

			// Token: 0x06017672 RID: 95858 RVA: 0x00589E30 File Offset: 0x00588030
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224735, XrefRangeEnd = 224737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FuelLevelColors() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneListButton.FuelLevelColors>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListButton.FuelLevelColors.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017673 RID: 95859 RVA: 0x000C681A File Offset: 0x000C4A1A
			public FuelLevelColors(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007857 RID: 30807
			// (get) Token: 0x06017674 RID: 95860 RVA: 0x00589E6C File Offset: 0x0058806C
			// (set) Token: 0x06017675 RID: 95861 RVA: 0x000C6823 File Offset: 0x000C4A23
			public unsafe EnergyMode EnergyMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.FuelLevelColors.NativeFieldInfoPtr_EnergyMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.FuelLevelColors.NativeFieldInfoPtr_EnergyMode)) = value;
				}
			}

			// Token: 0x17007858 RID: 30808
			// (get) Token: 0x06017676 RID: 95862 RVA: 0x00589E94 File Offset: 0x00588094
			// (set) Token: 0x06017677 RID: 95863 RVA: 0x000C683E File Offset: 0x000C4A3E
			public unsafe Color TextColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.FuelLevelColors.NativeFieldInfoPtr_TextColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.FuelLevelColors.NativeFieldInfoPtr_TextColor)) = value;
				}
			}

			// Token: 0x17007859 RID: 30809
			// (get) Token: 0x06017678 RID: 95864 RVA: 0x00589EBC File Offset: 0x005880BC
			// (set) Token: 0x06017679 RID: 95865 RVA: 0x000C6859 File Offset: 0x000C4A59
			public unsafe Color BackgroundColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.FuelLevelColors.NativeFieldInfoPtr_BackgroundColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.FuelLevelColors.NativeFieldInfoPtr_BackgroundColor)) = value;
				}
			}

			// Token: 0x0400F25B RID: 62043
			private static readonly IntPtr NativeFieldInfoPtr_EnergyMode;

			// Token: 0x0400F25C RID: 62044
			private static readonly IntPtr NativeFieldInfoPtr_TextColor;

			// Token: 0x0400F25D RID: 62045
			private static readonly IntPtr NativeFieldInfoPtr_BackgroundColor;

			// Token: 0x0400F25E RID: 62046
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001598 RID: 5528
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.DroneListButton+<>c__DisplayClass20_0")]
		public sealed class __c__DisplayClass20_0 : Il2CppSystem.Object
		{
			// Token: 0x0601767A RID: 95866 RVA: 0x00589EE4 File Offset: 0x005880E4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass20_0()
			{
				Il2CppClassPointerStore<DroneListButton.__c__DisplayClass20_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneListButton>.NativeClassPtr, "<>c__DisplayClass20_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneListButton.__c__DisplayClass20_0>.NativeClassPtr);
				DroneListButton.__c__DisplayClass20_0.NativeFieldInfoPtr_energyMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneListButton.__c__DisplayClass20_0>.NativeClassPtr, "energyMode");
				DroneListButton.__c__DisplayClass20_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListButton.__c__DisplayClass20_0>.NativeClassPtr, 100684967);
				DroneListButton.__c__DisplayClass20_0.NativeMethodInfoPtr__BindItem_b__0_Internal_Boolean_FuelLevelColors_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneListButton.__c__DisplayClass20_0>.NativeClassPtr, 100684968);
			}

			// Token: 0x0601767B RID: 95867 RVA: 0x00589F4C File Offset: 0x0058814C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass20_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneListButton.__c__DisplayClass20_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListButton.__c__DisplayClass20_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601767C RID: 95868 RVA: 0x00589F88 File Offset: 0x00588188
			[CallerCount(0)]
			public unsafe bool _BindItem_b__0(DroneListButton.FuelLevelColors entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneListButton.__c__DisplayClass20_0.NativeMethodInfoPtr__BindItem_b__0_Internal_Boolean_FuelLevelColors_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601767D RID: 95869 RVA: 0x000C6874 File Offset: 0x000C4A74
			public __c__DisplayClass20_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700785A RID: 30810
			// (get) Token: 0x0601767E RID: 95870 RVA: 0x00589FD8 File Offset: 0x005881D8
			// (set) Token: 0x0601767F RID: 95871 RVA: 0x000C687D File Offset: 0x000C4A7D
			public unsafe EnergyMode energyMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.__c__DisplayClass20_0.NativeFieldInfoPtr_energyMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneListButton.__c__DisplayClass20_0.NativeFieldInfoPtr_energyMode)) = value;
				}
			}

			// Token: 0x0400F25F RID: 62047
			private static readonly IntPtr NativeFieldInfoPtr_energyMode;

			// Token: 0x0400F260 RID: 62048
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F261 RID: 62049
			private static readonly IntPtr NativeMethodInfoPtr__BindItem_b__0_Internal_Boolean_FuelLevelColors_0;
		}
	}
}
