using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B40 RID: 2880
	public class ScriptedValueRangeOptionDefinition : PresetOptionsItemDefinition
	{
		// Token: 0x0600EC5A RID: 60506 RVA: 0x003D9470 File Offset: 0x003D7670
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptedValueRangeOptionDefinition()
		{
			Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "ScriptedValueRangeOptionDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr);
			ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__targetValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, "_targetValue");
			ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__minValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, "_minValue");
			ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__maxValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, "_maxValue");
			ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__valueStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, "_valueStep");
			ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__normalizeOutputValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, "_normalizeOutputValue");
			ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, "_defaultValue");
			ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__displayFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, "_displayFormat");
			ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, 100692453);
			ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, 100692454);
			ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr_GetValueForIndex_Private_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, 100692455);
			ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr_GetDisplayForValue_Private_LocalizedString_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, 100692456);
			ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, 100692457);
			ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, 100692458);
			ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr__GetOptionsPresets_b__8_0_Private_OptionPreset_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr, 100692459);
		}

		// Token: 0x0600EC5B RID: 60507 RVA: 0x003D95B8 File Offset: 0x003D77B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305647, XrefRangeEnd = 305651, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetDefaultPresetIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC5C RID: 60508 RVA: 0x003D9600 File Offset: 0x003D7800
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305651, XrefRangeEnd = 305669, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override OptionPresetSet GetOptionsPresets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet>(intPtr3) : null;
		}

		// Token: 0x0600EC5D RID: 60509 RVA: 0x003D964C File Offset: 0x003D784C
		[CallerCount(0)]
		public unsafe float GetValueForIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr_GetValueForIndex_Private_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC5E RID: 60510 RVA: 0x003D9698 File Offset: 0x003D7898
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305669, XrefRangeEnd = 305687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalizedString GetDisplayForValue(float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr_GetDisplayForValue_Private_LocalizedString_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600EC5F RID: 60511 RVA: 0x003D96E4 File Offset: 0x003D78E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305687, XrefRangeEnd = 305691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyPresetSelection(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC60 RID: 60512 RVA: 0x003D9730 File Offset: 0x003D7930
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305691, XrefRangeEnd = 305692, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptedValueRangeOptionDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedValueRangeOptionDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC61 RID: 60513 RVA: 0x003D976C File Offset: 0x003D796C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305692, XrefRangeEnd = 305722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionPresetSet.OptionPreset _GetOptionsPresets_b__8_0(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValueRangeOptionDefinition.NativeMethodInfoPtr__GetOptionsPresets_b__8_0_Private_OptionPreset_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet.OptionPreset>(intPtr3) : null;
		}

		// Token: 0x0600EC62 RID: 60514 RVA: 0x0007F1A9 File Offset: 0x0007D3A9
		public ScriptedValueRangeOptionDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C13 RID: 19475
		// (get) Token: 0x0600EC63 RID: 60515 RVA: 0x003D97B8 File Offset: 0x003D79B8
		// (set) Token: 0x0600EC64 RID: 60516 RVA: 0x0007F1B2 File Offset: 0x0007D3B2
		public unsafe ScriptedFloat _targetValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__targetValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedFloat>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__targetValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C14 RID: 19476
		// (get) Token: 0x0600EC65 RID: 60517 RVA: 0x003D97E8 File Offset: 0x003D79E8
		// (set) Token: 0x0600EC66 RID: 60518 RVA: 0x0007F1D1 File Offset: 0x0007D3D1
		public unsafe float _minValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__minValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__minValue)) = value;
			}
		}

		// Token: 0x17004C15 RID: 19477
		// (get) Token: 0x0600EC67 RID: 60519 RVA: 0x003D9810 File Offset: 0x003D7A10
		// (set) Token: 0x0600EC68 RID: 60520 RVA: 0x0007F1EC File Offset: 0x0007D3EC
		public unsafe float _maxValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__maxValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__maxValue)) = value;
			}
		}

		// Token: 0x17004C16 RID: 19478
		// (get) Token: 0x0600EC69 RID: 60521 RVA: 0x003D9838 File Offset: 0x003D7A38
		// (set) Token: 0x0600EC6A RID: 60522 RVA: 0x0007F207 File Offset: 0x0007D407
		public unsafe float _valueStep
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__valueStep);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__valueStep)) = value;
			}
		}

		// Token: 0x17004C17 RID: 19479
		// (get) Token: 0x0600EC6B RID: 60523 RVA: 0x003D9860 File Offset: 0x003D7A60
		// (set) Token: 0x0600EC6C RID: 60524 RVA: 0x0007F222 File Offset: 0x0007D422
		public unsafe bool _normalizeOutputValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__normalizeOutputValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__normalizeOutputValue)) = value;
			}
		}

		// Token: 0x17004C18 RID: 19480
		// (get) Token: 0x0600EC6D RID: 60525 RVA: 0x003D9888 File Offset: 0x003D7A88
		// (set) Token: 0x0600EC6E RID: 60526 RVA: 0x0007F23D File Offset: 0x0007D43D
		public unsafe float _defaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__defaultValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__defaultValue)) = value;
			}
		}

		// Token: 0x17004C19 RID: 19481
		// (get) Token: 0x0600EC6F RID: 60527 RVA: 0x003D98B0 File Offset: 0x003D7AB0
		// (set) Token: 0x0600EC70 RID: 60528 RVA: 0x0007F258 File Offset: 0x0007D458
		public unsafe LocalizedString _displayFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__displayFormat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValueRangeOptionDefinition.NativeFieldInfoPtr__displayFormat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009970 RID: 39280
		private static readonly IntPtr NativeFieldInfoPtr__targetValue;

		// Token: 0x04009971 RID: 39281
		private static readonly IntPtr NativeFieldInfoPtr__minValue;

		// Token: 0x04009972 RID: 39282
		private static readonly IntPtr NativeFieldInfoPtr__maxValue;

		// Token: 0x04009973 RID: 39283
		private static readonly IntPtr NativeFieldInfoPtr__valueStep;

		// Token: 0x04009974 RID: 39284
		private static readonly IntPtr NativeFieldInfoPtr__normalizeOutputValue;

		// Token: 0x04009975 RID: 39285
		private static readonly IntPtr NativeFieldInfoPtr__defaultValue;

		// Token: 0x04009976 RID: 39286
		private static readonly IntPtr NativeFieldInfoPtr__displayFormat;

		// Token: 0x04009977 RID: 39287
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0;

		// Token: 0x04009978 RID: 39288
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0;

		// Token: 0x04009979 RID: 39289
		private static readonly IntPtr NativeMethodInfoPtr_GetValueForIndex_Private_Single_Int32_0;

		// Token: 0x0400997A RID: 39290
		private static readonly IntPtr NativeMethodInfoPtr_GetDisplayForValue_Private_LocalizedString_Single_0;

		// Token: 0x0400997B RID: 39291
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0;

		// Token: 0x0400997C RID: 39292
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400997D RID: 39293
		private static readonly IntPtr NativeMethodInfoPtr__GetOptionsPresets_b__8_0_Private_OptionPreset_Int32_0;
	}
}
