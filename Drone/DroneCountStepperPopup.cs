using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Input;
using Il2CppMonomiPark.SlimeRancher.UI.Framework;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.CommonControls;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Components;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200087E RID: 2174
	public class DroneCountStepperPopup : CountStepperPopupBase
	{
		// Token: 0x0600AFE6 RID: 45030 RVA: 0x00317EC0 File Offset: 0x003160C0
		// Note: this type is marked as 'beforefieldinit'.
		static DroneCountStepperPopup()
		{
			Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneCountStepperPopup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr);
			DroneCountStepperPopup.NativeFieldInfoPtr__widgetContainer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_widgetContainer");
			DroneCountStepperPopup.NativeFieldInfoPtr__inputLegend = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_inputLegend");
			DroneCountStepperPopup.NativeFieldInfoPtr__inputRegistrar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_inputRegistrar");
			DroneCountStepperPopup.NativeFieldInfoPtr__submitEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_submitEvent");
			DroneCountStepperPopup.NativeFieldInfoPtr__sendAllHintConfiguration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_sendAllHintConfiguration");
			DroneCountStepperPopup.NativeFieldInfoPtr__notEnoughSpaceRefineryString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_notEnoughSpaceRefineryString");
			DroneCountStepperPopup.NativeFieldInfoPtr__hiddenLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_hiddenLabel");
			DroneCountStepperPopup.NativeFieldInfoPtr__hiddenSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_hiddenSprite");
			DroneCountStepperPopup.NativeFieldInfoPtr__unknownItemMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_unknownItemMaterial");
			DroneCountStepperPopup.NativeFieldInfoPtr__unknownItemAlpha = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_unknownItemAlpha");
			DroneCountStepperPopup.NativeFieldInfoPtr__ignoreAudioCueIfPediaUnlock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_ignoreAudioCueIfPediaUnlock");
			DroneCountStepperPopup.NativeFieldInfoPtr__modeSetups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_modeSetups");
			DroneCountStepperPopup.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "_data");
			DroneCountStepperPopup.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, 100684939);
			DroneCountStepperPopup.NativeMethodInfoPtr_OnCountChanged_Protected_Virtual_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, 100684940);
			DroneCountStepperPopup.NativeMethodInfoPtr_CanPlaySuccessCue_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, 100684941);
			DroneCountStepperPopup.NativeMethodInfoPtr_GetSetup_Private_ModeSetup_DroneCountStepperMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, 100684942);
			DroneCountStepperPopup.NativeMethodInfoPtr_TryGetRefineryCount_Private_Boolean_IdentifiableType_byref_Int32_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, 100684943);
			DroneCountStepperPopup.NativeMethodInfoPtr_ValidateSelection_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, 100684944);
			DroneCountStepperPopup.NativeMethodInfoPtr_HandleSendAllInput_Private_Void_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, 100684945);
			DroneCountStepperPopup.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayShowDataHandler_MonomiPark_SlimeRancher_UI_Drone_DroneCountStepperSetup__UpdateShowData_Private_Virtual_Final_New_Void_DroneCountStepperSetup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, 100684946);
			DroneCountStepperPopup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, 100684947);
		}

		// Token: 0x0600AFE7 RID: 45031 RVA: 0x003180A8 File Offset: 0x003162A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224579, XrefRangeEnd = 224587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperPopup.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFE8 RID: 45032 RVA: 0x003180DC File Offset: 0x003162DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224587, XrefRangeEnd = 224588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCountChanged(double oldCount, double newCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldCount;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneCountStepperPopup.NativeMethodInfoPtr_OnCountChanged_Protected_Virtual_Void_Double_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFE9 RID: 45033 RVA: 0x00318134 File Offset: 0x00316334
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224588, XrefRangeEnd = 224589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanPlaySuccessCue()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneCountStepperPopup.NativeMethodInfoPtr_CanPlaySuccessCue_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600AFEA RID: 45034 RVA: 0x0031817C File Offset: 0x0031637C
		[CallerCount(0)]
		public unsafe DroneCountStepperPopup.ModeSetup GetSetup(DroneCountStepperMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref mode;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperPopup.NativeMethodInfoPtr_GetSetup_Private_ModeSetup_DroneCountStepperMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new DroneCountStepperPopup.ModeSetup(pointer);
		}

		// Token: 0x0600AFEB RID: 45035 RVA: 0x003181C0 File Offset: 0x003163C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224589, XrefRangeEnd = 224590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetRefineryCount(IdentifiableType id, out int count, out int maxCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &count;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &maxCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperPopup.NativeMethodInfoPtr_TryGetRefineryCount_Private_Boolean_IdentifiableType_byref_Int32_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600AFEC RID: 45036 RVA: 0x0031822C File Offset: 0x0031642C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 224606, RefRangeEnd = 224608, XrefRangeStart = 224590, XrefRangeEnd = 224606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ValidateSelection(int selectedCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref selectedCount;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperPopup.NativeMethodInfoPtr_ValidateSelection_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFED RID: 45037 RVA: 0x0031826C File Offset: 0x0031646C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224608, XrefRangeEnd = 224613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSendAllInput(InputEventData arg0)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref arg0;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperPopup.NativeMethodInfoPtr_HandleSendAllInput_Private_Void_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFEE RID: 45038 RVA: 0x003182AC File Offset: 0x003164AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224613, XrefRangeEnd = 224649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayShowDataHandler_MonomiPark_SlimeRancher_UI_Drone_DroneCountStepperSetup__UpdateShowData(DroneCountStepperSetup data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperPopup.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayShowDataHandler_MonomiPark_SlimeRancher_UI_Drone_DroneCountStepperSetup__UpdateShowData_Private_Virtual_Final_New_Void_DroneCountStepperSetup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFEF RID: 45039 RVA: 0x003182F0 File Offset: 0x003164F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224649, XrefRangeEnd = 224695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCountStepperPopup() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperPopup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFF0 RID: 45040 RVA: 0x0005DC32 File Offset: 0x0005BE32
		public DroneCountStepperPopup(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003731 RID: 14129
		// (get) Token: 0x0600AFF1 RID: 45041 RVA: 0x0031832C File Offset: 0x0031652C
		// (set) Token: 0x0600AFF2 RID: 45042 RVA: 0x0005DC3B File Offset: 0x0005BE3B
		public unsafe ViewSwitcher _widgetContainer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__widgetContainer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ViewSwitcher>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__widgetContainer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003732 RID: 14130
		// (get) Token: 0x0600AFF3 RID: 45043 RVA: 0x0031835C File Offset: 0x0031655C
		// (set) Token: 0x0600AFF4 RID: 45044 RVA: 0x0005DC5A File Offset: 0x0005BE5A
		public unsafe ComponentInterface<IInputLegend> _inputLegend
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__inputLegend);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentInterface<IInputLegend>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__inputLegend), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003733 RID: 14131
		// (get) Token: 0x0600AFF5 RID: 45045 RVA: 0x0031838C File Offset: 0x0031658C
		// (set) Token: 0x0600AFF6 RID: 45046 RVA: 0x0005DC79 File Offset: 0x0005BE79
		public unsafe UIInputFocusRegistrar _inputRegistrar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__inputRegistrar);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UIInputFocusRegistrar>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__inputRegistrar), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003734 RID: 14132
		// (get) Token: 0x0600AFF7 RID: 45047 RVA: 0x003183BC File Offset: 0x003165BC
		// (set) Token: 0x0600AFF8 RID: 45048 RVA: 0x0005DC98 File Offset: 0x0005BE98
		public unsafe InputEvent _submitEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__submitEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__submitEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003735 RID: 14133
		// (get) Token: 0x0600AFF9 RID: 45049 RVA: 0x003183EC File Offset: 0x003165EC
		// (set) Token: 0x0600AFFA RID: 45050 RVA: 0x0005DCB7 File Offset: 0x0005BEB7
		public unsafe InputHintConfiguration _sendAllHintConfiguration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__sendAllHintConfiguration);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputHintConfiguration>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__sendAllHintConfiguration), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003736 RID: 14134
		// (get) Token: 0x0600AFFB RID: 45051 RVA: 0x0031841C File Offset: 0x0031661C
		// (set) Token: 0x0600AFFC RID: 45052 RVA: 0x0005DCD6 File Offset: 0x0005BED6
		public unsafe LocalizedString _notEnoughSpaceRefineryString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__notEnoughSpaceRefineryString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__notEnoughSpaceRefineryString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003737 RID: 14135
		// (get) Token: 0x0600AFFD RID: 45053 RVA: 0x0031844C File Offset: 0x0031664C
		// (set) Token: 0x0600AFFE RID: 45054 RVA: 0x0005DCF5 File Offset: 0x0005BEF5
		public unsafe LocalizedString _hiddenLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__hiddenLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__hiddenLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003738 RID: 14136
		// (get) Token: 0x0600AFFF RID: 45055 RVA: 0x0031847C File Offset: 0x0031667C
		// (set) Token: 0x0600B000 RID: 45056 RVA: 0x0005DD14 File Offset: 0x0005BF14
		public unsafe Sprite _hiddenSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__hiddenSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__hiddenSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003739 RID: 14137
		// (get) Token: 0x0600B001 RID: 45057 RVA: 0x003184AC File Offset: 0x003166AC
		// (set) Token: 0x0600B002 RID: 45058 RVA: 0x0005DD33 File Offset: 0x0005BF33
		public unsafe Material _unknownItemMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__unknownItemMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__unknownItemMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700373A RID: 14138
		// (get) Token: 0x0600B003 RID: 45059 RVA: 0x003184DC File Offset: 0x003166DC
		// (set) Token: 0x0600B004 RID: 45060 RVA: 0x0005DD52 File Offset: 0x0005BF52
		public unsafe float _unknownItemAlpha
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__unknownItemAlpha);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__unknownItemAlpha)) = value;
			}
		}

		// Token: 0x1700373B RID: 14139
		// (get) Token: 0x0600B005 RID: 45061 RVA: 0x00318504 File Offset: 0x00316704
		// (set) Token: 0x0600B006 RID: 45062 RVA: 0x0005DD6D File Offset: 0x0005BF6D
		public unsafe bool _ignoreAudioCueIfPediaUnlock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__ignoreAudioCueIfPediaUnlock);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__ignoreAudioCueIfPediaUnlock)) = value;
			}
		}

		// Token: 0x1700373C RID: 14140
		// (get) Token: 0x0600B007 RID: 45063 RVA: 0x0031852C File Offset: 0x0031672C
		// (set) Token: 0x0600B008 RID: 45064 RVA: 0x0005DD88 File Offset: 0x0005BF88
		public unsafe Il2CppReferenceArray<DroneCountStepperPopup.ModeSetup> _modeSetups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__modeSetups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DroneCountStepperPopup.ModeSetup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__modeSetups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700373D RID: 14141
		// (get) Token: 0x0600B009 RID: 45065 RVA: 0x0031855C File Offset: 0x0031675C
		// (set) Token: 0x0600B00A RID: 45066 RVA: 0x0005DDA7 File Offset: 0x0005BFA7
		public unsafe DroneCountStepperSetup _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCountStepperSetup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007335 RID: 29493
		private static readonly IntPtr NativeFieldInfoPtr__widgetContainer;

		// Token: 0x04007336 RID: 29494
		private static readonly IntPtr NativeFieldInfoPtr__inputLegend;

		// Token: 0x04007337 RID: 29495
		private static readonly IntPtr NativeFieldInfoPtr__inputRegistrar;

		// Token: 0x04007338 RID: 29496
		private static readonly IntPtr NativeFieldInfoPtr__submitEvent;

		// Token: 0x04007339 RID: 29497
		private static readonly IntPtr NativeFieldInfoPtr__sendAllHintConfiguration;

		// Token: 0x0400733A RID: 29498
		private static readonly IntPtr NativeFieldInfoPtr__notEnoughSpaceRefineryString;

		// Token: 0x0400733B RID: 29499
		private static readonly IntPtr NativeFieldInfoPtr__hiddenLabel;

		// Token: 0x0400733C RID: 29500
		private static readonly IntPtr NativeFieldInfoPtr__hiddenSprite;

		// Token: 0x0400733D RID: 29501
		private static readonly IntPtr NativeFieldInfoPtr__unknownItemMaterial;

		// Token: 0x0400733E RID: 29502
		private static readonly IntPtr NativeFieldInfoPtr__unknownItemAlpha;

		// Token: 0x0400733F RID: 29503
		private static readonly IntPtr NativeFieldInfoPtr__ignoreAudioCueIfPediaUnlock;

		// Token: 0x04007340 RID: 29504
		private static readonly IntPtr NativeFieldInfoPtr__modeSetups;

		// Token: 0x04007341 RID: 29505
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x04007342 RID: 29506
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04007343 RID: 29507
		private static readonly IntPtr NativeMethodInfoPtr_OnCountChanged_Protected_Virtual_Void_Double_Double_0;

		// Token: 0x04007344 RID: 29508
		private static readonly IntPtr NativeMethodInfoPtr_CanPlaySuccessCue_Protected_Virtual_Boolean_0;

		// Token: 0x04007345 RID: 29509
		private static readonly IntPtr NativeMethodInfoPtr_GetSetup_Private_ModeSetup_DroneCountStepperMode_0;

		// Token: 0x04007346 RID: 29510
		private static readonly IntPtr NativeMethodInfoPtr_TryGetRefineryCount_Private_Boolean_IdentifiableType_byref_Int32_byref_Int32_0;

		// Token: 0x04007347 RID: 29511
		private static readonly IntPtr NativeMethodInfoPtr_ValidateSelection_Private_Void_Int32_0;

		// Token: 0x04007348 RID: 29512
		private static readonly IntPtr NativeMethodInfoPtr_HandleSendAllInput_Private_Void_InputEventData_0;

		// Token: 0x04007349 RID: 29513
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Displays_IDisplayShowDataHandler_MonomiPark_SlimeRancher_UI_Drone_DroneCountStepperSetup__UpdateShowData_Private_Virtual_Final_New_Void_DroneCountStepperSetup_0;

		// Token: 0x0400734A RID: 29514
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001594 RID: 5524
		[Serializable]
		public sealed class ModeSetup : ValueType
		{
			// Token: 0x06017653 RID: 95827 RVA: 0x00589A08 File Offset: 0x00587C08
			// Note: this type is marked as 'beforefieldinit'.
			static ModeSetup()
			{
				Il2CppClassPointerStore<DroneCountStepperPopup.ModeSetup>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "ModeSetup");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCountStepperPopup.ModeSetup>.NativeClassPtr);
				DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_Mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup.ModeSetup>.NativeClassPtr, "Mode");
				DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_TitleIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup.ModeSetup>.NativeClassPtr, "TitleIcon");
				DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_Title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup.ModeSetup>.NativeClassPtr, "Title");
				DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_SendAllLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup.ModeSetup>.NativeClassPtr, "SendAllLabel");
				DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_Widget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup.ModeSetup>.NativeClassPtr, "Widget");
			}

			// Token: 0x06017654 RID: 95828 RVA: 0x000C66CB File Offset: 0x000C48CB
			public ModeSetup(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06017655 RID: 95829 RVA: 0x000C66D4 File Offset: 0x000C48D4
			public ModeSetup() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCountStepperPopup.ModeSetup>.NativeClassPtr))
			{
			}

			// Token: 0x1700784D RID: 30797
			// (get) Token: 0x06017656 RID: 95830 RVA: 0x00589A98 File Offset: 0x00587C98
			// (set) Token: 0x06017657 RID: 95831 RVA: 0x000C66E6 File Offset: 0x000C48E6
			public unsafe DroneCountStepperMode Mode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_Mode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_Mode)) = value;
				}
			}

			// Token: 0x1700784E RID: 30798
			// (get) Token: 0x06017658 RID: 95832 RVA: 0x00589AC0 File Offset: 0x00587CC0
			// (set) Token: 0x06017659 RID: 95833 RVA: 0x000C6701 File Offset: 0x000C4901
			public unsafe Sprite TitleIcon
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_TitleIcon);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_TitleIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700784F RID: 30799
			// (get) Token: 0x0601765A RID: 95834 RVA: 0x00589AF0 File Offset: 0x00587CF0
			// (set) Token: 0x0601765B RID: 95835 RVA: 0x000C6720 File Offset: 0x000C4920
			public unsafe LocalizedString Title
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_Title);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_Title), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007850 RID: 30800
			// (get) Token: 0x0601765C RID: 95836 RVA: 0x00589B20 File Offset: 0x00587D20
			// (set) Token: 0x0601765D RID: 95837 RVA: 0x000C673F File Offset: 0x000C493F
			public unsafe LocalizedString SendAllLabel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_SendAllLabel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_SendAllLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007851 RID: 30801
			// (get) Token: 0x0601765E RID: 95838 RVA: 0x00589B50 File Offset: 0x00587D50
			// (set) Token: 0x0601765F RID: 95839 RVA: 0x000C675E File Offset: 0x000C495E
			public unsafe DroneCountStepperWidgetBase Widget
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_Widget);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCountStepperWidgetBase>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperPopup.ModeSetup.NativeFieldInfoPtr_Widget), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F24F RID: 62031
			private static readonly IntPtr NativeFieldInfoPtr_Mode;

			// Token: 0x0400F250 RID: 62032
			private static readonly IntPtr NativeFieldInfoPtr_TitleIcon;

			// Token: 0x0400F251 RID: 62033
			private static readonly IntPtr NativeFieldInfoPtr_Title;

			// Token: 0x0400F252 RID: 62034
			private static readonly IntPtr NativeFieldInfoPtr_SendAllLabel;

			// Token: 0x0400F253 RID: 62035
			private static readonly IntPtr NativeFieldInfoPtr_Widget;
		}

		// Token: 0x02001595 RID: 5525
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Drone.DroneCountStepperPopup+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06017660 RID: 95840 RVA: 0x00589B80 File Offset: 0x00587D80
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneCountStepperPopup.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneCountStepperPopup>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCountStepperPopup.__c>.NativeClassPtr);
				DroneCountStepperPopup.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup.__c>.NativeClassPtr, "<>9");
				DroneCountStepperPopup.__c.NativeFieldInfoPtr___9__22_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperPopup.__c>.NativeClassPtr, "<>9__22_0");
				DroneCountStepperPopup.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup.__c>.NativeClassPtr, 100684949);
				DroneCountStepperPopup.__c.NativeMethodInfoPtr___ctor_b__22_0_Internal_ModeSetup_DroneCountStepperMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperPopup.__c>.NativeClassPtr, 100684950);
			}

			// Token: 0x06017661 RID: 95841 RVA: 0x00589BFC File Offset: 0x00587DFC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCountStepperPopup.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperPopup.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017662 RID: 95842 RVA: 0x00589C38 File Offset: 0x00587E38
			[CallerCount(0)]
			public unsafe DroneCountStepperPopup.ModeSetup __ctor_b__22_0(DroneCountStepperMode modeValue)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref modeValue;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperPopup.__c.NativeMethodInfoPtr___ctor_b__22_0_Internal_ModeSetup_DroneCountStepperMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new DroneCountStepperPopup.ModeSetup(pointer);
			}

			// Token: 0x06017663 RID: 95843 RVA: 0x000C677D File Offset: 0x000C497D
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007852 RID: 30802
			// (get) Token: 0x06017664 RID: 95844 RVA: 0x00589C7C File Offset: 0x00587E7C
			// (set) Token: 0x06017665 RID: 95845 RVA: 0x000C6786 File Offset: 0x000C4986
			public unsafe static DroneCountStepperPopup.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneCountStepperPopup.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCountStepperPopup.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneCountStepperPopup.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007853 RID: 30803
			// (get) Token: 0x06017666 RID: 95846 RVA: 0x00589CA4 File Offset: 0x00587EA4
			// (set) Token: 0x06017667 RID: 95847 RVA: 0x000C6798 File Offset: 0x000C4998
			public unsafe static Func<DroneCountStepperMode, DroneCountStepperPopup.ModeSetup> __9__22_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneCountStepperPopup.__c.NativeFieldInfoPtr___9__22_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DroneCountStepperMode, DroneCountStepperPopup.ModeSetup>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneCountStepperPopup.__c.NativeFieldInfoPtr___9__22_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F254 RID: 62036
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F255 RID: 62037
			private static readonly IntPtr NativeFieldInfoPtr___9__22_0;

			// Token: 0x0400F256 RID: 62038
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F257 RID: 62039
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__22_0_Internal_ModeSetup_DroneCountStepperMode_0;
		}
	}
}
