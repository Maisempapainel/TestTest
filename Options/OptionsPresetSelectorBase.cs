using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.UI.Adapter;
using Il2CppMonomiPark.SlimeRancher.UI.ButtonBehavior;
using Il2CppSystem;
using UnityEngine.EventSystems;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000670 RID: 1648
	public class OptionsPresetSelectorBase : ViewHolder<PresetOptionsItemModel>
	{
		// Token: 0x06008509 RID: 34057 RVA: 0x00285350 File Offset: 0x00283550
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsPresetSelectorBase()
		{
			Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsPresetSelectorBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr);
			OptionsPresetSelectorBase.NativeFieldInfoPtr_onNextCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, "onNextCue");
			OptionsPresetSelectorBase.NativeFieldInfoPtr__previousButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, "_previousButton");
			OptionsPresetSelectorBase.NativeFieldInfoPtr__nextButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, "_nextButton");
			OptionsPresetSelectorBase.NativeFieldInfoPtr_optionsItemModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, "optionsItemModel");
			OptionsPresetSelectorBase.NativeFieldInfoPtr_ShouldBeSelected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, "ShouldBeSelected");
			OptionsPresetSelectorBase.NativeFieldInfoPtr_wrapAround = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, "wrapAround");
			OptionsPresetSelectorBase.NativeFieldInfoPtr_isEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, "isEnabled");
			OptionsPresetSelectorBase.NativeMethodInfoPtr_add_ShouldBeSelected_Public_Virtual_Final_New_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679587);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_remove_ShouldBeSelected_Public_Virtual_Final_New_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679588);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_get_NextButton_Public_get_SRButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679589);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_get_PreviousButton_Public_get_SRButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679590);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_OnEnable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679591);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_OnDisable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679592);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_BindData_Public_Virtual_Void_PresetOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679593);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_OnNextClicked_Private_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679594);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_OnPrevClicked_Private_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679595);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_OnNextPressed_Private_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679596);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_OnPrevPressed_Private_Void_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679597);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679598);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_Previous_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679599);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_SetEnabled_Public_Virtual_Final_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679600);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_OnSelectionChanged_Protected_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679601);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_HasNext_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679602);
			OptionsPresetSelectorBase.NativeMethodInfoPtr_HasPrevious_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679603);
			OptionsPresetSelectorBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr, 100679604);
		}

		// Token: 0x0600850A RID: 34058 RVA: 0x00285574 File Offset: 0x00283774
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177490, XrefRangeEnd = 177494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_ShouldBeSelected(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_add_ShouldBeSelected_Public_Virtual_Final_New_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600850B RID: 34059 RVA: 0x002855B8 File Offset: 0x002837B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177494, XrefRangeEnd = 177498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_ShouldBeSelected(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_remove_ShouldBeSelected_Public_Virtual_Final_New_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17002A44 RID: 10820
		// (get) Token: 0x0600850C RID: 34060 RVA: 0x002855FC File Offset: 0x002837FC
		public unsafe SRButton NextButton
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 46212, RefRangeEnd = 46229, XrefRangeStart = 46212, XrefRangeEnd = 46229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_get_NextButton_Public_get_SRButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SRButton>(intPtr3) : null;
			}
		}

		// Token: 0x17002A45 RID: 10821
		// (get) Token: 0x0600850D RID: 34061 RVA: 0x0028563C File Offset: 0x0028383C
		public unsafe SRButton PreviousButton
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_get_PreviousButton_Public_get_SRButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SRButton>(intPtr3) : null;
			}
		}

		// Token: 0x0600850E RID: 34062 RVA: 0x0028567C File Offset: 0x0028387C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177498, XrefRangeEnd = 177528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_OnEnable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600850F RID: 34063 RVA: 0x002856B0 File Offset: 0x002838B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177528, XrefRangeEnd = 177558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_OnDisable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008510 RID: 34064 RVA: 0x002856E4 File Offset: 0x002838E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177558, XrefRangeEnd = 177568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void BindData(PresetOptionsItemModel data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsPresetSelectorBase.NativeMethodInfoPtr_BindData_Public_Virtual_Void_PresetOptionsItemModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008511 RID: 34065 RVA: 0x00285734 File Offset: 0x00283934
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177568, XrefRangeEnd = 177573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnNextClicked(BaseEventData evtData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(evtData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_OnNextClicked_Private_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008512 RID: 34066 RVA: 0x00285778 File Offset: 0x00283978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177573, XrefRangeEnd = 177578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPrevClicked(BaseEventData evtData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(evtData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_OnPrevClicked_Private_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008513 RID: 34067 RVA: 0x002857BC File Offset: 0x002839BC
		[CallerCount(0)]
		public unsafe void OnNextPressed(BaseEventData obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_OnNextPressed_Private_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008514 RID: 34068 RVA: 0x00285800 File Offset: 0x00283A00
		[CallerCount(0)]
		public unsafe void OnPrevPressed(BaseEventData obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_OnPrevPressed_Private_Void_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008515 RID: 34069 RVA: 0x00285844 File Offset: 0x00283A44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Next()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008516 RID: 34070 RVA: 0x00285878 File Offset: 0x00283A78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Previous()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_Previous_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008517 RID: 34071 RVA: 0x002858AC File Offset: 0x00283AAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177578, XrefRangeEnd = 177585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetEnabled(bool shouldBeEnabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref shouldBeEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_SetEnabled_Public_Virtual_Final_New_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008518 RID: 34072 RVA: 0x002858EC File Offset: 0x00283AEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 177597, RefRangeEnd = 177599, XrefRangeStart = 177585, XrefRangeEnd = 177597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnSelectionChanged(int selection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref selection;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsPresetSelectorBase.NativeMethodInfoPtr_OnSelectionChanged_Protected_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008519 RID: 34073 RVA: 0x00285938 File Offset: 0x00283B38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177599, XrefRangeEnd = 177600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasNext()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_HasNext_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600851A RID: 34074 RVA: 0x00285974 File Offset: 0x00283B74
		[CallerCount(0)]
		public unsafe bool HasPrevious()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr_HasPrevious_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600851B RID: 34075 RVA: 0x002859B0 File Offset: 0x00283BB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsPresetSelectorBase() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsPresetSelectorBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelectorBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600851C RID: 34076 RVA: 0x00048583 File Offset: 0x00046783
		public OptionsPresetSelectorBase(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A3D RID: 10813
		// (get) Token: 0x0600851D RID: 34077 RVA: 0x002859EC File Offset: 0x00283BEC
		// (set) Token: 0x0600851E RID: 34078 RVA: 0x0004858C File Offset: 0x0004678C
		public unsafe SECTR_AudioCue onNextCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr_onNextCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr_onNextCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A3E RID: 10814
		// (get) Token: 0x0600851F RID: 34079 RVA: 0x00285A1C File Offset: 0x00283C1C
		// (set) Token: 0x06008520 RID: 34080 RVA: 0x000485AB File Offset: 0x000467AB
		public unsafe SRButton _previousButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr__previousButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SRButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr__previousButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A3F RID: 10815
		// (get) Token: 0x06008521 RID: 34081 RVA: 0x00285A4C File Offset: 0x00283C4C
		// (set) Token: 0x06008522 RID: 34082 RVA: 0x000485CA File Offset: 0x000467CA
		public unsafe SRButton _nextButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr__nextButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SRButton>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr__nextButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A40 RID: 10816
		// (get) Token: 0x06008523 RID: 34083 RVA: 0x00285A7C File Offset: 0x00283C7C
		// (set) Token: 0x06008524 RID: 34084 RVA: 0x000485E9 File Offset: 0x000467E9
		public unsafe PresetOptionsItemModel optionsItemModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr_optionsItemModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PresetOptionsItemModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr_optionsItemModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A41 RID: 10817
		// (get) Token: 0x06008525 RID: 34085 RVA: 0x00285AAC File Offset: 0x00283CAC
		// (set) Token: 0x06008526 RID: 34086 RVA: 0x00048608 File Offset: 0x00046808
		public unsafe Action ShouldBeSelected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr_ShouldBeSelected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr_ShouldBeSelected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A42 RID: 10818
		// (get) Token: 0x06008527 RID: 34087 RVA: 0x00285ADC File Offset: 0x00283CDC
		// (set) Token: 0x06008528 RID: 34088 RVA: 0x00048627 File Offset: 0x00046827
		public unsafe bool wrapAround
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr_wrapAround);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr_wrapAround)) = value;
			}
		}

		// Token: 0x17002A43 RID: 10819
		// (get) Token: 0x06008529 RID: 34089 RVA: 0x00285B04 File Offset: 0x00283D04
		// (set) Token: 0x0600852A RID: 34090 RVA: 0x00048642 File Offset: 0x00046842
		public unsafe bool isEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr_isEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelectorBase.NativeFieldInfoPtr_isEnabled)) = value;
			}
		}

		// Token: 0x040055FE RID: 22014
		private static readonly IntPtr NativeFieldInfoPtr_onNextCue;

		// Token: 0x040055FF RID: 22015
		private static readonly IntPtr NativeFieldInfoPtr__previousButton;

		// Token: 0x04005600 RID: 22016
		private static readonly IntPtr NativeFieldInfoPtr__nextButton;

		// Token: 0x04005601 RID: 22017
		private static readonly IntPtr NativeFieldInfoPtr_optionsItemModel;

		// Token: 0x04005602 RID: 22018
		private static readonly IntPtr NativeFieldInfoPtr_ShouldBeSelected;

		// Token: 0x04005603 RID: 22019
		private static readonly IntPtr NativeFieldInfoPtr_wrapAround;

		// Token: 0x04005604 RID: 22020
		private static readonly IntPtr NativeFieldInfoPtr_isEnabled;

		// Token: 0x04005605 RID: 22021
		private static readonly IntPtr NativeMethodInfoPtr_add_ShouldBeSelected_Public_Virtual_Final_New_add_Void_Action_0;

		// Token: 0x04005606 RID: 22022
		private static readonly IntPtr NativeMethodInfoPtr_remove_ShouldBeSelected_Public_Virtual_Final_New_rem_Void_Action_0;

		// Token: 0x04005607 RID: 22023
		private static readonly IntPtr NativeMethodInfoPtr_get_NextButton_Public_get_SRButton_0;

		// Token: 0x04005608 RID: 22024
		private static readonly IntPtr NativeMethodInfoPtr_get_PreviousButton_Public_get_SRButton_0;

		// Token: 0x04005609 RID: 22025
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Void_0;

		// Token: 0x0400560A RID: 22026
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Public_Void_0;

		// Token: 0x0400560B RID: 22027
		private static readonly IntPtr NativeMethodInfoPtr_BindData_Public_Virtual_Void_PresetOptionsItemModel_0;

		// Token: 0x0400560C RID: 22028
		private static readonly IntPtr NativeMethodInfoPtr_OnNextClicked_Private_Void_BaseEventData_0;

		// Token: 0x0400560D RID: 22029
		private static readonly IntPtr NativeMethodInfoPtr_OnPrevClicked_Private_Void_BaseEventData_0;

		// Token: 0x0400560E RID: 22030
		private static readonly IntPtr NativeMethodInfoPtr_OnNextPressed_Private_Void_BaseEventData_0;

		// Token: 0x0400560F RID: 22031
		private static readonly IntPtr NativeMethodInfoPtr_OnPrevPressed_Private_Void_BaseEventData_0;

		// Token: 0x04005610 RID: 22032
		private static readonly IntPtr NativeMethodInfoPtr_Next_Public_Virtual_Final_New_Void_0;

		// Token: 0x04005611 RID: 22033
		private static readonly IntPtr NativeMethodInfoPtr_Previous_Public_Virtual_Final_New_Void_0;

		// Token: 0x04005612 RID: 22034
		private static readonly IntPtr NativeMethodInfoPtr_SetEnabled_Public_Virtual_Final_New_Void_Boolean_0;

		// Token: 0x04005613 RID: 22035
		private static readonly IntPtr NativeMethodInfoPtr_OnSelectionChanged_Protected_Virtual_New_Void_Int32_0;

		// Token: 0x04005614 RID: 22036
		private static readonly IntPtr NativeMethodInfoPtr_HasNext_Private_Boolean_0;

		// Token: 0x04005615 RID: 22037
		private static readonly IntPtr NativeMethodInfoPtr_HasPrevious_Private_Boolean_0;

		// Token: 0x04005616 RID: 22038
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
