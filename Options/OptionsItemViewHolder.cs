using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppMonomiPark.SlimeRancher.UI.Adapter;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x0200066E RID: 1646
	public class OptionsItemViewHolder : ButtonViewHolder<IOptionsItemModel>
	{
		// Token: 0x060084D9 RID: 34009 RVA: 0x00284AA4 File Offset: 0x00282CA4
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsItemViewHolder()
		{
			Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsItemViewHolder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr);
			OptionsItemViewHolder.NativeFieldInfoPtr_label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "label");
			OptionsItemViewHolder.NativeFieldInfoPtr_controlHolder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "controlHolder");
			OptionsItemViewHolder.NativeFieldInfoPtr__indentElement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_indentElement");
			OptionsItemViewHolder.NativeFieldInfoPtr__backgroundRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_backgroundRect");
			OptionsItemViewHolder.NativeFieldInfoPtr__offsetPerIndent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_offsetPerIndent");
			OptionsItemViewHolder.NativeFieldInfoPtr__control = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_control");
			OptionsItemViewHolder.NativeFieldInfoPtr__enableableOptionControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_enableableOptionControl");
			OptionsItemViewHolder.NativeFieldInfoPtr__selectableOptionControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_selectableOptionControl");
			OptionsItemViewHolder.NativeFieldInfoPtr__stepperOptionControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_stepperOptionControl");
			OptionsItemViewHolder.NativeFieldInfoPtr__activatableOptionControl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_activatableOptionControl");
			OptionsItemViewHolder.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_model");
			OptionsItemViewHolder.NativeFieldInfoPtr__isEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_isEnabled");
			OptionsItemViewHolder.NativeFieldInfoPtr__isDisplayed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, "_isDisplayed");
			OptionsItemViewHolder.NativeMethodInfoPtr_BindData_Public_Virtual_Void_IOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679573);
			OptionsItemViewHolder.NativeMethodInfoPtr_NextSetting_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679574);
			OptionsItemViewHolder.NativeMethodInfoPtr_PreviousSetting_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679575);
			OptionsItemViewHolder.NativeMethodInfoPtr_Activate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679576);
			OptionsItemViewHolder.NativeMethodInfoPtr_OnShouldBeSelected_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679577);
			OptionsItemViewHolder.NativeMethodInfoPtr_OnSelected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679578);
			OptionsItemViewHolder.NativeMethodInfoPtr_RefreshEnabled_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679579);
			OptionsItemViewHolder.NativeMethodInfoPtr_IsItemAvailable_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679580);
			OptionsItemViewHolder.NativeMethodInfoPtr_SetEnabled_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679581);
			OptionsItemViewHolder.NativeMethodInfoPtr_SetDisplayed_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679582);
			OptionsItemViewHolder.NativeMethodInfoPtr_OnEnable_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679583);
			OptionsItemViewHolder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr, 100679584);
		}

		// Token: 0x060084DA RID: 34010 RVA: 0x00284CC8 File Offset: 0x00282EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177382, XrefRangeEnd = 177439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void BindData(IOptionsItemModel data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemViewHolder.NativeMethodInfoPtr_BindData_Public_Virtual_Void_IOptionsItemModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084DB RID: 34011 RVA: 0x00284D18 File Offset: 0x00282F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177439, XrefRangeEnd = 177442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NextSetting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemViewHolder.NativeMethodInfoPtr_NextSetting_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084DC RID: 34012 RVA: 0x00284D4C File Offset: 0x00282F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177442, XrefRangeEnd = 177445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PreviousSetting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemViewHolder.NativeMethodInfoPtr_PreviousSetting_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084DD RID: 34013 RVA: 0x00284D80 File Offset: 0x00282F80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177445, XrefRangeEnd = 177448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Activate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemViewHolder.NativeMethodInfoPtr_Activate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084DE RID: 34014 RVA: 0x00284DB4 File Offset: 0x00282FB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177448, XrefRangeEnd = 177451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnShouldBeSelected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemViewHolder.NativeMethodInfoPtr_OnShouldBeSelected_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084DF RID: 34015 RVA: 0x00284DE8 File Offset: 0x00282FE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177451, XrefRangeEnd = 177457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnSelected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemViewHolder.NativeMethodInfoPtr_OnSelected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084E0 RID: 34016 RVA: 0x00284E24 File Offset: 0x00283024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177457, XrefRangeEnd = 177461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshEnabled()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemViewHolder.NativeMethodInfoPtr_RefreshEnabled_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084E1 RID: 34017 RVA: 0x00284E58 File Offset: 0x00283058
		[CallerCount(0)]
		public unsafe virtual bool IsItemAvailable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsItemViewHolder.NativeMethodInfoPtr_IsItemAvailable_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060084E2 RID: 34018 RVA: 0x00284EA0 File Offset: 0x002830A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 177466, RefRangeEnd = 177469, XrefRangeStart = 177461, XrefRangeEnd = 177466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetEnabled(bool shouldBeEnabled)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref shouldBeEnabled;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemViewHolder.NativeMethodInfoPtr_SetEnabled_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084E3 RID: 34019 RVA: 0x00284EE0 File Offset: 0x002830E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 177474, RefRangeEnd = 177476, XrefRangeStart = 177469, XrefRangeEnd = 177474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetDisplayed(bool displayed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref displayed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemViewHolder.NativeMethodInfoPtr_SetDisplayed_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084E4 RID: 34020 RVA: 0x00284F20 File Offset: 0x00283120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177476, XrefRangeEnd = 177480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemViewHolder.NativeMethodInfoPtr_OnEnable_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084E5 RID: 34021 RVA: 0x00284F54 File Offset: 0x00283154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177480, XrefRangeEnd = 177483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsItemViewHolder() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsItemViewHolder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemViewHolder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084E6 RID: 34022 RVA: 0x000483AC File Offset: 0x000465AC
		public OptionsItemViewHolder(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A2E RID: 10798
		// (get) Token: 0x060084E7 RID: 34023 RVA: 0x00284F90 File Offset: 0x00283190
		// (set) Token: 0x060084E8 RID: 34024 RVA: 0x000483B5 File Offset: 0x000465B5
		public unsafe LocalizeStringEvent label
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr_label);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr_label), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A2F RID: 10799
		// (get) Token: 0x060084E9 RID: 34025 RVA: 0x00284FC0 File Offset: 0x002831C0
		// (set) Token: 0x060084EA RID: 34026 RVA: 0x000483D4 File Offset: 0x000465D4
		public unsafe RectTransform controlHolder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr_controlHolder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr_controlHolder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A30 RID: 10800
		// (get) Token: 0x060084EB RID: 34027 RVA: 0x00284FF0 File Offset: 0x002831F0
		// (set) Token: 0x060084EC RID: 34028 RVA: 0x000483F3 File Offset: 0x000465F3
		public unsafe LayoutElement _indentElement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__indentElement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LayoutElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__indentElement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A31 RID: 10801
		// (get) Token: 0x060084ED RID: 34029 RVA: 0x00285020 File Offset: 0x00283220
		// (set) Token: 0x060084EE RID: 34030 RVA: 0x00048412 File Offset: 0x00046612
		public unsafe RectTransform _backgroundRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__backgroundRect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RectTransform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__backgroundRect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A32 RID: 10802
		// (get) Token: 0x060084EF RID: 34031 RVA: 0x00285050 File Offset: 0x00283250
		// (set) Token: 0x060084F0 RID: 34032 RVA: 0x00048431 File Offset: 0x00046631
		public unsafe float _offsetPerIndent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__offsetPerIndent);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__offsetPerIndent)) = value;
			}
		}

		// Token: 0x17002A33 RID: 10803
		// (get) Token: 0x060084F1 RID: 34033 RVA: 0x00285078 File Offset: 0x00283278
		// (set) Token: 0x060084F2 RID: 34034 RVA: 0x0004844C File Offset: 0x0004664C
		public unsafe GameObject _control
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__control);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__control), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A34 RID: 10804
		// (get) Token: 0x060084F3 RID: 34035 RVA: 0x002850A8 File Offset: 0x002832A8
		// (set) Token: 0x060084F4 RID: 34036 RVA: 0x0004846B File Offset: 0x0004666B
		public unsafe IEnableableOptionControl _enableableOptionControl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__enableableOptionControl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnableableOptionControl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__enableableOptionControl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A35 RID: 10805
		// (get) Token: 0x060084F5 RID: 34037 RVA: 0x002850D8 File Offset: 0x002832D8
		// (set) Token: 0x060084F6 RID: 34038 RVA: 0x0004848A File Offset: 0x0004668A
		public unsafe ISelectableOptionControl _selectableOptionControl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__selectableOptionControl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ISelectableOptionControl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__selectableOptionControl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A36 RID: 10806
		// (get) Token: 0x060084F7 RID: 34039 RVA: 0x00285108 File Offset: 0x00283308
		// (set) Token: 0x060084F8 RID: 34040 RVA: 0x000484A9 File Offset: 0x000466A9
		public unsafe IStepperOptionControl _stepperOptionControl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__stepperOptionControl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStepperOptionControl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__stepperOptionControl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A37 RID: 10807
		// (get) Token: 0x060084F9 RID: 34041 RVA: 0x00285138 File Offset: 0x00283338
		// (set) Token: 0x060084FA RID: 34042 RVA: 0x000484C8 File Offset: 0x000466C8
		public unsafe IActivatableOptionControl _activatableOptionControl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__activatableOptionControl);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IActivatableOptionControl>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__activatableOptionControl), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A38 RID: 10808
		// (get) Token: 0x060084FB RID: 34043 RVA: 0x00285168 File Offset: 0x00283368
		// (set) Token: 0x060084FC RID: 34044 RVA: 0x000484E7 File Offset: 0x000466E7
		public unsafe IOptionsItemModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IOptionsItemModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A39 RID: 10809
		// (get) Token: 0x060084FD RID: 34045 RVA: 0x00285198 File Offset: 0x00283398
		// (set) Token: 0x060084FE RID: 34046 RVA: 0x00048506 File Offset: 0x00046706
		public unsafe bool _isEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__isEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__isEnabled)) = value;
			}
		}

		// Token: 0x17002A3A RID: 10810
		// (get) Token: 0x060084FF RID: 34047 RVA: 0x002851C0 File Offset: 0x002833C0
		// (set) Token: 0x06008500 RID: 34048 RVA: 0x00048521 File Offset: 0x00046721
		public unsafe bool _isDisplayed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__isDisplayed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemViewHolder.NativeFieldInfoPtr__isDisplayed)) = value;
			}
		}

		// Token: 0x040055E1 RID: 21985
		private static readonly IntPtr NativeFieldInfoPtr_label;

		// Token: 0x040055E2 RID: 21986
		private static readonly IntPtr NativeFieldInfoPtr_controlHolder;

		// Token: 0x040055E3 RID: 21987
		private static readonly IntPtr NativeFieldInfoPtr__indentElement;

		// Token: 0x040055E4 RID: 21988
		private static readonly IntPtr NativeFieldInfoPtr__backgroundRect;

		// Token: 0x040055E5 RID: 21989
		private static readonly IntPtr NativeFieldInfoPtr__offsetPerIndent;

		// Token: 0x040055E6 RID: 21990
		private static readonly IntPtr NativeFieldInfoPtr__control;

		// Token: 0x040055E7 RID: 21991
		private static readonly IntPtr NativeFieldInfoPtr__enableableOptionControl;

		// Token: 0x040055E8 RID: 21992
		private static readonly IntPtr NativeFieldInfoPtr__selectableOptionControl;

		// Token: 0x040055E9 RID: 21993
		private static readonly IntPtr NativeFieldInfoPtr__stepperOptionControl;

		// Token: 0x040055EA RID: 21994
		private static readonly IntPtr NativeFieldInfoPtr__activatableOptionControl;

		// Token: 0x040055EB RID: 21995
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x040055EC RID: 21996
		private static readonly IntPtr NativeFieldInfoPtr__isEnabled;

		// Token: 0x040055ED RID: 21997
		private static readonly IntPtr NativeFieldInfoPtr__isDisplayed;

		// Token: 0x040055EE RID: 21998
		private static readonly IntPtr NativeMethodInfoPtr_BindData_Public_Virtual_Void_IOptionsItemModel_0;

		// Token: 0x040055EF RID: 21999
		private static readonly IntPtr NativeMethodInfoPtr_NextSetting_Public_Void_0;

		// Token: 0x040055F0 RID: 22000
		private static readonly IntPtr NativeMethodInfoPtr_PreviousSetting_Public_Void_0;

		// Token: 0x040055F1 RID: 22001
		private static readonly IntPtr NativeMethodInfoPtr_Activate_Public_Void_0;

		// Token: 0x040055F2 RID: 22002
		private static readonly IntPtr NativeMethodInfoPtr_OnShouldBeSelected_Private_Void_0;

		// Token: 0x040055F3 RID: 22003
		private static readonly IntPtr NativeMethodInfoPtr_OnSelected_Public_Virtual_Void_0;

		// Token: 0x040055F4 RID: 22004
		private static readonly IntPtr NativeMethodInfoPtr_RefreshEnabled_Public_Void_0;

		// Token: 0x040055F5 RID: 22005
		private static readonly IntPtr NativeMethodInfoPtr_IsItemAvailable_Public_Virtual_New_Boolean_0;

		// Token: 0x040055F6 RID: 22006
		private static readonly IntPtr NativeMethodInfoPtr_SetEnabled_Private_Void_Boolean_0;

		// Token: 0x040055F7 RID: 22007
		private static readonly IntPtr NativeMethodInfoPtr_SetDisplayed_Private_Void_Boolean_0;

		// Token: 0x040055F8 RID: 22008
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Void_0;

		// Token: 0x040055F9 RID: 22009
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
