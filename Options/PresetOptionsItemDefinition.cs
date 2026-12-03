using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Input;
using Il2CppMonomiPark.SlimeRancher.Platform;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B3B RID: 2875
	public class PresetOptionsItemDefinition : OptionsItemDefinition
	{
		// Token: 0x0600EC0C RID: 60428 RVA: 0x003D82A0 File Offset: 0x003D64A0
		// Note: this type is marked as 'beforefieldinit'.
		static PresetOptionsItemDefinition()
		{
			Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "PresetOptionsItemDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr);
			PresetOptionsItemDefinition.NativeFieldInfoPtr__wrapAround = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, "_wrapAround");
			PresetOptionsItemDefinition.NativeFieldInfoPtr__optionsItemModels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, "_optionsItemModels");
			PresetOptionsItemDefinition.NativeFieldInfoPtr_SupportedInputDeviceAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, "SupportedInputDeviceAssets");
			PresetOptionsItemDefinition.NativeFieldInfoPtr_SupportedPlatforms = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, "SupportedPlatforms");
			PresetOptionsItemDefinition.NativeMethodInfoPtr_get_WrapAround_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, 100692380);
			PresetOptionsItemDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, 100692381);
			PresetOptionsItemDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Abstract_Virtual_New_OptionPresetSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, 100692382);
			PresetOptionsItemDefinition.NativeMethodInfoPtr_CreateOptionItemModel_Public_Virtual_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, 100692383);
			PresetOptionsItemDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Abstract_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, 100692384);
			PresetOptionsItemDefinition.NativeMethodInfoPtr_SetTempPresetIndex_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, 100692385);
			PresetOptionsItemDefinition.NativeMethodInfoPtr_ShouldDisplay_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, 100692386);
			PresetOptionsItemDefinition.NativeMethodInfoPtr_ShouldDisplayBasedOnController_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, 100692387);
			PresetOptionsItemDefinition.NativeMethodInfoPtr_ShouldDisplayBasedOnStoreAndPlatform_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, 100692388);
			PresetOptionsItemDefinition.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, 100692389);
		}

		// Token: 0x17004C01 RID: 19457
		// (get) Token: 0x0600EC0D RID: 60429 RVA: 0x003D83E8 File Offset: 0x003D65E8
		public unsafe bool WrapAround
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemDefinition.NativeMethodInfoPtr_get_WrapAround_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600EC0E RID: 60430 RVA: 0x003D8424 File Offset: 0x003D6624
		[CallerCount(0)]
		public unsafe virtual void ApplyPresetSelection(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC0F RID: 60431 RVA: 0x003D8470 File Offset: 0x003D6670
		[CallerCount(0)]
		public unsafe virtual OptionPresetSet GetOptionsPresets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Abstract_Virtual_New_OptionPresetSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet>(intPtr3) : null;
		}

		// Token: 0x0600EC10 RID: 60432 RVA: 0x003D84BC File Offset: 0x003D66BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305188, XrefRangeEnd = 305195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override OptionsItemModel CreateOptionItemModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemDefinition.NativeMethodInfoPtr_CreateOptionItemModel_Public_Virtual_OptionsItemModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsItemModel>(intPtr3) : null;
		}

		// Token: 0x0600EC11 RID: 60433 RVA: 0x003D8508 File Offset: 0x003D6708
		[CallerCount(0)]
		public unsafe virtual int GetDefaultPresetIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Abstract_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC12 RID: 60434 RVA: 0x003D8550 File Offset: 0x003D6750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305195, XrefRangeEnd = 305209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTempPresetIndex(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemDefinition.NativeMethodInfoPtr_SetTempPresetIndex_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC13 RID: 60435 RVA: 0x003D8590 File Offset: 0x003D6790
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305209, XrefRangeEnd = 305215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool ShouldDisplay()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PresetOptionsItemDefinition.NativeMethodInfoPtr_ShouldDisplay_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC14 RID: 60436 RVA: 0x003D85D8 File Offset: 0x003D67D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305233, RefRangeEnd = 305234, XrefRangeStart = 305215, XrefRangeEnd = 305233, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldDisplayBasedOnController()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemDefinition.NativeMethodInfoPtr_ShouldDisplayBasedOnController_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC15 RID: 60437 RVA: 0x003D8614 File Offset: 0x003D6814
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305246, RefRangeEnd = 305247, XrefRangeStart = 305234, XrefRangeEnd = 305246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldDisplayBasedOnStoreAndPlatform()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemDefinition.NativeMethodInfoPtr_ShouldDisplayBasedOnStoreAndPlatform_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC16 RID: 60438 RVA: 0x003D8650 File Offset: 0x003D6850
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 305255, RefRangeEnd = 305263, XrefRangeStart = 305247, XrefRangeEnd = 305255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PresetOptionsItemDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemDefinition.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC17 RID: 60439 RVA: 0x0007EFA8 File Offset: 0x0007D1A8
		public PresetOptionsItemDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BFD RID: 19453
		// (get) Token: 0x0600EC18 RID: 60440 RVA: 0x003D868C File Offset: 0x003D688C
		// (set) Token: 0x0600EC19 RID: 60441 RVA: 0x0007EFB1 File Offset: 0x0007D1B1
		public unsafe bool _wrapAround
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemDefinition.NativeFieldInfoPtr__wrapAround);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemDefinition.NativeFieldInfoPtr__wrapAround)) = value;
			}
		}

		// Token: 0x17004BFE RID: 19454
		// (get) Token: 0x0600EC1A RID: 60442 RVA: 0x003D86B4 File Offset: 0x003D68B4
		// (set) Token: 0x0600EC1B RID: 60443 RVA: 0x0007EFCC File Offset: 0x0007D1CC
		public unsafe List<PresetOptionsItemModel> _optionsItemModels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemDefinition.NativeFieldInfoPtr__optionsItemModels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PresetOptionsItemModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemDefinition.NativeFieldInfoPtr__optionsItemModels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BFF RID: 19455
		// (get) Token: 0x0600EC1C RID: 60444 RVA: 0x003D86E4 File Offset: 0x003D68E4
		// (set) Token: 0x0600EC1D RID: 60445 RVA: 0x0007EFEB File Offset: 0x0007D1EB
		public unsafe List<InputDeviceAsset> SupportedInputDeviceAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemDefinition.NativeFieldInfoPtr_SupportedInputDeviceAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<InputDeviceAsset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemDefinition.NativeFieldInfoPtr_SupportedInputDeviceAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C00 RID: 19456
		// (get) Token: 0x0600EC1E RID: 60446 RVA: 0x003D8714 File Offset: 0x003D6914
		// (set) Token: 0x0600EC1F RID: 60447 RVA: 0x0007F00A File Offset: 0x0007D20A
		public unsafe List<StoreAndPlatform> SupportedPlatforms
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemDefinition.NativeFieldInfoPtr_SupportedPlatforms);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<StoreAndPlatform>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemDefinition.NativeFieldInfoPtr_SupportedPlatforms), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400993C RID: 39228
		private static readonly IntPtr NativeFieldInfoPtr__wrapAround;

		// Token: 0x0400993D RID: 39229
		private static readonly IntPtr NativeFieldInfoPtr__optionsItemModels;

		// Token: 0x0400993E RID: 39230
		private static readonly IntPtr NativeFieldInfoPtr_SupportedInputDeviceAssets;

		// Token: 0x0400993F RID: 39231
		private static readonly IntPtr NativeFieldInfoPtr_SupportedPlatforms;

		// Token: 0x04009940 RID: 39232
		private static readonly IntPtr NativeMethodInfoPtr_get_WrapAround_Public_get_Boolean_0;

		// Token: 0x04009941 RID: 39233
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPresetSelection_Public_Abstract_Virtual_New_Void_Int32_0;

		// Token: 0x04009942 RID: 39234
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionsPresets_Public_Abstract_Virtual_New_OptionPresetSet_0;

		// Token: 0x04009943 RID: 39235
		private static readonly IntPtr NativeMethodInfoPtr_CreateOptionItemModel_Public_Virtual_OptionsItemModel_0;

		// Token: 0x04009944 RID: 39236
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Abstract_Virtual_New_Int32_0;

		// Token: 0x04009945 RID: 39237
		private static readonly IntPtr NativeMethodInfoPtr_SetTempPresetIndex_Public_Void_Int32_0;

		// Token: 0x04009946 RID: 39238
		private static readonly IntPtr NativeMethodInfoPtr_ShouldDisplay_Public_Virtual_Boolean_0;

		// Token: 0x04009947 RID: 39239
		private static readonly IntPtr NativeMethodInfoPtr_ShouldDisplayBasedOnController_Private_Boolean_0;

		// Token: 0x04009948 RID: 39240
		private static readonly IntPtr NativeMethodInfoPtr_ShouldDisplayBasedOnStoreAndPlatform_Private_Boolean_0;

		// Token: 0x04009949 RID: 39241
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02001721 RID: 5921
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.PresetOptionsItemDefinition+<>c__DisplayClass10_0")]
		public sealed class __c__DisplayClass10_0 : Object
		{
			// Token: 0x06018F9D RID: 102301 RVA: 0x005D8CF4 File Offset: 0x005D6EF4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass10_0()
			{
				Il2CppClassPointerStore<PresetOptionsItemDefinition.__c__DisplayClass10_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PresetOptionsItemDefinition>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PresetOptionsItemDefinition.__c__DisplayClass10_0>.NativeClassPtr);
				PresetOptionsItemDefinition.__c__DisplayClass10_0.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PresetOptionsItemDefinition.__c__DisplayClass10_0>.NativeClassPtr, "value");
				PresetOptionsItemDefinition.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition.__c__DisplayClass10_0>.NativeClassPtr, 100692390);
				PresetOptionsItemDefinition.__c__DisplayClass10_0.NativeMethodInfoPtr__SetTempPresetIndex_b__0_Internal_Void_PresetOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PresetOptionsItemDefinition.__c__DisplayClass10_0>.NativeClassPtr, 100692391);
			}

			// Token: 0x06018F9E RID: 102302 RVA: 0x005D8D5C File Offset: 0x005D6F5C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass10_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PresetOptionsItemDefinition.__c__DisplayClass10_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemDefinition.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F9F RID: 102303 RVA: 0x005D8D98 File Offset: 0x005D6F98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305186, XrefRangeEnd = 305188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SetTempPresetIndex_b__0(PresetOptionsItemModel x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PresetOptionsItemDefinition.__c__DisplayClass10_0.NativeMethodInfoPtr__SetTempPresetIndex_b__0_Internal_Void_PresetOptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FA0 RID: 102304 RVA: 0x000D0EA3 File Offset: 0x000CF0A3
			public __c__DisplayClass10_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FF7 RID: 32759
			// (get) Token: 0x06018FA1 RID: 102305 RVA: 0x005D8DDC File Offset: 0x005D6FDC
			// (set) Token: 0x06018FA2 RID: 102306 RVA: 0x000D0EAC File Offset: 0x000CF0AC
			public unsafe int value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemDefinition.__c__DisplayClass10_0.NativeFieldInfoPtr_value);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PresetOptionsItemDefinition.__c__DisplayClass10_0.NativeFieldInfoPtr_value)) = value;
				}
			}

			// Token: 0x0401026D RID: 66157
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x0401026E RID: 66158
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401026F RID: 66159
			private static readonly IntPtr NativeMethodInfoPtr__SetTempPresetIndex_b__0_Internal_Void_PresetOptionsItemModel_0;
		}
	}
}
