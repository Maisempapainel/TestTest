using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B3E RID: 2878
	public class ScriptedFloatOptionDefinition : OptionsItemDefinition
	{
		// Token: 0x0600EC42 RID: 60482 RVA: 0x003D9038 File Offset: 0x003D7238
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptedFloatOptionDefinition()
		{
			Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "ScriptedFloatOptionDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr);
			ScriptedFloatOptionDefinition.NativeFieldInfoPtr__displayFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr, "_displayFormat");
			ScriptedFloatOptionDefinition.NativeFieldInfoPtr__targetValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr, "_targetValue");
			ScriptedFloatOptionDefinition.NativeFieldInfoPtr__minValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr, "_minValue");
			ScriptedFloatOptionDefinition.NativeFieldInfoPtr__maxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr, "_maxValue");
			ScriptedFloatOptionDefinition.NativeFieldInfoPtr__stepSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr, "_stepSize");
			ScriptedFloatOptionDefinition.NativeMethodInfoPtr_CreateOptionItemModel_Public_Virtual_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr, 100692418);
			ScriptedFloatOptionDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr, 100692419);
		}

		// Token: 0x0600EC43 RID: 60483 RVA: 0x003D90F4 File Offset: 0x003D72F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305575, XrefRangeEnd = 305583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override OptionsItemModel CreateOptionItemModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.NativeMethodInfoPtr_CreateOptionItemModel_Public_Virtual_OptionsItemModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsItemModel>(intPtr3) : null;
		}

		// Token: 0x0600EC44 RID: 60484 RVA: 0x003D9140 File Offset: 0x003D7340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305583, XrefRangeEnd = 305584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptedFloatOptionDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC45 RID: 60485 RVA: 0x0007F0CE File Offset: 0x0007D2CE
		public ScriptedFloatOptionDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C0C RID: 19468
		// (get) Token: 0x0600EC46 RID: 60486 RVA: 0x003D917C File Offset: 0x003D737C
		// (set) Token: 0x0600EC47 RID: 60487 RVA: 0x0007F0D7 File Offset: 0x0007D2D7
		public unsafe LocalizedString _displayFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.NativeFieldInfoPtr__displayFormat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.NativeFieldInfoPtr__displayFormat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C0D RID: 19469
		// (get) Token: 0x0600EC48 RID: 60488 RVA: 0x003D91AC File Offset: 0x003D73AC
		// (set) Token: 0x0600EC49 RID: 60489 RVA: 0x0007F0F6 File Offset: 0x0007D2F6
		public unsafe ScriptedFloat _targetValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.NativeFieldInfoPtr__targetValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.NativeFieldInfoPtr__targetValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C0E RID: 19470
		// (get) Token: 0x0600EC4A RID: 60490 RVA: 0x003D91DC File Offset: 0x003D73DC
		// (set) Token: 0x0600EC4B RID: 60491 RVA: 0x0007F115 File Offset: 0x0007D315
		public unsafe int _minValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.NativeFieldInfoPtr__minValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.NativeFieldInfoPtr__minValue)) = value;
			}
		}

		// Token: 0x17004C0F RID: 19471
		// (get) Token: 0x0600EC4C RID: 60492 RVA: 0x003D9204 File Offset: 0x003D7404
		// (set) Token: 0x0600EC4D RID: 60493 RVA: 0x0007F130 File Offset: 0x0007D330
		public unsafe int _maxValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.NativeFieldInfoPtr__maxValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.NativeFieldInfoPtr__maxValue)) = value;
			}
		}

		// Token: 0x17004C10 RID: 19472
		// (get) Token: 0x0600EC4E RID: 60494 RVA: 0x003D922C File Offset: 0x003D742C
		// (set) Token: 0x0600EC4F RID: 60495 RVA: 0x0007F14B File Offset: 0x0007D34B
		public unsafe int _stepSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.NativeFieldInfoPtr__stepSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.NativeFieldInfoPtr__stepSize)) = value;
			}
		}

		// Token: 0x04009963 RID: 39267
		private static readonly IntPtr NativeFieldInfoPtr__displayFormat;

		// Token: 0x04009964 RID: 39268
		private static readonly IntPtr NativeFieldInfoPtr__targetValue;

		// Token: 0x04009965 RID: 39269
		private static readonly IntPtr NativeFieldInfoPtr__minValue;

		// Token: 0x04009966 RID: 39270
		private static readonly IntPtr NativeFieldInfoPtr__maxValue;

		// Token: 0x04009967 RID: 39271
		private static readonly IntPtr NativeFieldInfoPtr__stepSize;

		// Token: 0x04009968 RID: 39272
		private static readonly IntPtr NativeMethodInfoPtr_CreateOptionItemModel_Public_Virtual_OptionsItemModel_0;

		// Token: 0x04009969 RID: 39273
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001725 RID: 5925
		public class Model : OptionsItemModel
		{
			// Token: 0x06018FB5 RID: 102325 RVA: 0x005D9104 File Offset: 0x005D7304
			// Note: this type is marked as 'beforefieldinit'.
			static Model()
			{
				Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptedFloatOptionDefinition>.NativeClassPtr, "Model");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr);
				ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr__definition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, "_definition");
				ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr__savedValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, "_savedValue");
				ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr__selectedValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, "_selectedValue");
				ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr_SelectedValueChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, "SelectedValueChanged");
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_add_SelectedValueChanged_Public_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692420);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_remove_SelectedValueChanged_Public_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692421);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_GetMinValue_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692422);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_GetMaxValue_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692423);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_GetSelectedValue_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692424);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr__ctor_Public_Void_ScriptedFloatOptionDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692425);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_SetSavedValue_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692426);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_SetSelectedValue_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692427);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_OnPushedFromPersistence_Protected_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692428);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_CreateOptionsControl_Public_Virtual_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692429);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_GetDetails_Public_Virtual_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692430);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_HasUnsavedSelection_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692431);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_DiscardSelectedValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692432);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_HandleApplyError_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692433);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_SaveSelectedValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692434);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_ApplyTemporaryValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692435);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_ApplySelectedValue_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692436);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692437);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_StepUp_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692438);
				ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_StepDown_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr, 100692439);
			}

			// Token: 0x06018FB6 RID: 102326 RVA: 0x005D9310 File Offset: 0x005D7510
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 305524, RefRangeEnd = 305525, XrefRangeStart = 305519, XrefRangeEnd = 305524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void add_SelectedValueChanged(Action<int> value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_add_SelectedValueChanged_Public_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FB7 RID: 102327 RVA: 0x005D9354 File Offset: 0x005D7554
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 305530, RefRangeEnd = 305531, XrefRangeStart = 305525, XrefRangeEnd = 305530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void remove_SelectedValueChanged(Action<int> value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_remove_SelectedValueChanged_Public_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FB8 RID: 102328 RVA: 0x005D9398 File Offset: 0x005D7598
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 305531, RefRangeEnd = 305533, XrefRangeStart = 305531, XrefRangeEnd = 305531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetMinValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_GetMinValue_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018FB9 RID: 102329 RVA: 0x005D93D4 File Offset: 0x005D75D4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 305533, RefRangeEnd = 305535, XrefRangeStart = 305533, XrefRangeEnd = 305533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int GetMaxValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_GetMaxValue_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018FBA RID: 102330 RVA: 0x005D9410 File Offset: 0x005D7610
			[CallerCount(0)]
			public unsafe int GetSelectedValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_GetSelectedValue_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018FBB RID: 102331 RVA: 0x005D944C File Offset: 0x005D764C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305535, XrefRangeEnd = 305541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Model(ScriptedFloatOptionDefinition definition) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedFloatOptionDefinition.Model>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr__ctor_Public_Void_ScriptedFloatOptionDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FBC RID: 102332 RVA: 0x005D9498 File Offset: 0x005D7698
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305541, XrefRangeEnd = 305544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetSavedValue(int value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_SetSavedValue_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FBD RID: 102333 RVA: 0x005D94D8 File Offset: 0x005D76D8
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 305544, RefRangeEnd = 305546, XrefRangeStart = 305544, XrefRangeEnd = 305544, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetSelectedValue(int value)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_SetSelectedValue_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FBE RID: 102334 RVA: 0x005D9518 File Offset: 0x005D7718
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305546, XrefRangeEnd = 305549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void OnPushedFromPersistence(string valueKey)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(valueKey);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_OnPushedFromPersistence_Protected_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FBF RID: 102335 RVA: 0x005D9568 File Offset: 0x005D7768
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305549, XrefRangeEnd = 305561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override GameObject CreateOptionsControl()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_CreateOptionsControl_Public_Virtual_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}

			// Token: 0x06018FC0 RID: 102336 RVA: 0x005D95B4 File Offset: 0x005D77B4
			[CallerCount(354)]
			[CachedScanResults(RefRangeStart = 44584, RefRangeEnd = 44938, XrefRangeStart = 44584, XrefRangeEnd = 44938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override GameObject GetDetails()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_GetDetails_Public_Virtual_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}

			// Token: 0x06018FC1 RID: 102337 RVA: 0x005D9600 File Offset: 0x005D7800
			[CallerCount(0)]
			public unsafe override bool HasUnsavedSelection()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_HasUnsavedSelection_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018FC2 RID: 102338 RVA: 0x005D9648 File Offset: 0x005D7848
			[CallerCount(0)]
			public unsafe override void DiscardSelectedValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_DiscardSelectedValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FC3 RID: 102339 RVA: 0x005D9684 File Offset: 0x005D7884
			[CallerCount(0)]
			public unsafe override void HandleApplyError()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_HandleApplyError_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FC4 RID: 102340 RVA: 0x005D96C0 File Offset: 0x005D78C0
			[CallerCount(0)]
			public unsafe override void SaveSelectedValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_SaveSelectedValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FC5 RID: 102341 RVA: 0x005D96FC File Offset: 0x005D78FC
			[CallerCount(0)]
			public unsafe override void ApplyTemporaryValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_ApplyTemporaryValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FC6 RID: 102342 RVA: 0x005D9738 File Offset: 0x005D7938
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305561, XrefRangeEnd = 305567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void ApplySelectedValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_ApplySelectedValue_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FC7 RID: 102343 RVA: 0x005D9774 File Offset: 0x005D7974
			[CallerCount(0)]
			public unsafe override void Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_Reset_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FC8 RID: 102344 RVA: 0x005D97B0 File Offset: 0x005D79B0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 305569, RefRangeEnd = 305571, XrefRangeStart = 305567, XrefRangeEnd = 305569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void StepUp()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_StepUp_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FC9 RID: 102345 RVA: 0x005D97E4 File Offset: 0x005D79E4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 305573, RefRangeEnd = 305575, XrefRangeStart = 305571, XrefRangeEnd = 305573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void StepDown()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedFloatOptionDefinition.Model.NativeMethodInfoPtr_StepDown_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FCA RID: 102346 RVA: 0x000D0F33 File Offset: 0x000CF133
			public Model(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FFC RID: 32764
			// (get) Token: 0x06018FCB RID: 102347 RVA: 0x005D9818 File Offset: 0x005D7A18
			// (set) Token: 0x06018FCC RID: 102348 RVA: 0x000D0F3C File Offset: 0x000CF13C
			public unsafe ScriptedFloatOptionDefinition _definition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr__definition);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloatOptionDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr__definition), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FFD RID: 32765
			// (get) Token: 0x06018FCD RID: 102349 RVA: 0x005D9848 File Offset: 0x005D7A48
			// (set) Token: 0x06018FCE RID: 102350 RVA: 0x000D0F5B File Offset: 0x000CF15B
			public unsafe int _savedValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr__savedValue);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr__savedValue)) = value;
				}
			}

			// Token: 0x17007FFE RID: 32766
			// (get) Token: 0x06018FCF RID: 102351 RVA: 0x005D9870 File Offset: 0x005D7A70
			// (set) Token: 0x06018FD0 RID: 102352 RVA: 0x000D0F76 File Offset: 0x000CF176
			public unsafe int _selectedValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr__selectedValue);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr__selectedValue)) = value;
				}
			}

			// Token: 0x17007FFF RID: 32767
			// (get) Token: 0x06018FD1 RID: 102353 RVA: 0x005D9898 File Offset: 0x005D7A98
			// (set) Token: 0x06018FD2 RID: 102354 RVA: 0x000D0F91 File Offset: 0x000CF191
			public unsafe Action<int> SelectedValueChanged
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr_SelectedValueChanged);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedFloatOptionDefinition.Model.NativeFieldInfoPtr_SelectedValueChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401027C RID: 66172
			private static readonly IntPtr NativeFieldInfoPtr__definition;

			// Token: 0x0401027D RID: 66173
			private static readonly IntPtr NativeFieldInfoPtr__savedValue;

			// Token: 0x0401027E RID: 66174
			private static readonly IntPtr NativeFieldInfoPtr__selectedValue;

			// Token: 0x0401027F RID: 66175
			private static readonly IntPtr NativeFieldInfoPtr_SelectedValueChanged;

			// Token: 0x04010280 RID: 66176
			private static readonly IntPtr NativeMethodInfoPtr_add_SelectedValueChanged_Public_add_Void_Action_1_Int32_0;

			// Token: 0x04010281 RID: 66177
			private static readonly IntPtr NativeMethodInfoPtr_remove_SelectedValueChanged_Public_rem_Void_Action_1_Int32_0;

			// Token: 0x04010282 RID: 66178
			private static readonly IntPtr NativeMethodInfoPtr_GetMinValue_Public_Int32_0;

			// Token: 0x04010283 RID: 66179
			private static readonly IntPtr NativeMethodInfoPtr_GetMaxValue_Public_Int32_0;

			// Token: 0x04010284 RID: 66180
			private static readonly IntPtr NativeMethodInfoPtr_GetSelectedValue_Public_Int32_0;

			// Token: 0x04010285 RID: 66181
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ScriptedFloatOptionDefinition_0;

			// Token: 0x04010286 RID: 66182
			private static readonly IntPtr NativeMethodInfoPtr_SetSavedValue_Private_Void_Int32_0;

			// Token: 0x04010287 RID: 66183
			private static readonly IntPtr NativeMethodInfoPtr_SetSelectedValue_Private_Void_Int32_0;

			// Token: 0x04010288 RID: 66184
			private static readonly IntPtr NativeMethodInfoPtr_OnPushedFromPersistence_Protected_Virtual_Void_String_0;

			// Token: 0x04010289 RID: 66185
			private static readonly IntPtr NativeMethodInfoPtr_CreateOptionsControl_Public_Virtual_GameObject_0;

			// Token: 0x0401028A RID: 66186
			private static readonly IntPtr NativeMethodInfoPtr_GetDetails_Public_Virtual_GameObject_0;

			// Token: 0x0401028B RID: 66187
			private static readonly IntPtr NativeMethodInfoPtr_HasUnsavedSelection_Public_Virtual_Boolean_0;

			// Token: 0x0401028C RID: 66188
			private static readonly IntPtr NativeMethodInfoPtr_DiscardSelectedValue_Public_Virtual_Void_0;

			// Token: 0x0401028D RID: 66189
			private static readonly IntPtr NativeMethodInfoPtr_HandleApplyError_Public_Virtual_Void_0;

			// Token: 0x0401028E RID: 66190
			private static readonly IntPtr NativeMethodInfoPtr_SaveSelectedValue_Public_Virtual_Void_0;

			// Token: 0x0401028F RID: 66191
			private static readonly IntPtr NativeMethodInfoPtr_ApplyTemporaryValue_Public_Virtual_Void_0;

			// Token: 0x04010290 RID: 66192
			private static readonly IntPtr NativeMethodInfoPtr_ApplySelectedValue_Public_Virtual_Void_0;

			// Token: 0x04010291 RID: 66193
			private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_Void_0;

			// Token: 0x04010292 RID: 66194
			private static readonly IntPtr NativeMethodInfoPtr_StepUp_Public_Void_0;

			// Token: 0x04010293 RID: 66195
			private static readonly IntPtr NativeMethodInfoPtr_StepDown_Public_Void_0;
		}
	}
}
