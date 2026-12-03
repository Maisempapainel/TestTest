using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.ScriptedValue;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B3F RID: 2879
	public class ScriptedValuePresetOptionDefinition : PresetOptionsItemDefinition
	{
		// Token: 0x0600EC50 RID: 60496 RVA: 0x003D9254 File Offset: 0x003D7454
		// Note: this type is marked as 'beforefieldinit'.
		static ScriptedValuePresetOptionDefinition()
		{
			Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "ScriptedValuePresetOptionDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr);
			ScriptedValuePresetOptionDefinition.NativeFieldInfoPtr__optionsPresets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr, "_optionsPresets");
			ScriptedValuePresetOptionDefinition.NativeFieldInfoPtr__defaultValueIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr, "_defaultValueIndex");
			ScriptedValuePresetOptionDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr, 100692440);
			ScriptedValuePresetOptionDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr, 100692441);
			ScriptedValuePresetOptionDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr, 100692442);
			ScriptedValuePresetOptionDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr, 100692443);
		}

		// Token: 0x0600EC51 RID: 60497 RVA: 0x003D92FC File Offset: 0x003D74FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305622, XrefRangeEnd = 305644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override OptionPresetSet GetOptionsPresets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedValuePresetOptionDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet>(intPtr3) : null;
		}

		// Token: 0x0600EC52 RID: 60498 RVA: 0x003D9348 File Offset: 0x003D7548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305644, XrefRangeEnd = 305647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyPresetSelection(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedValuePresetOptionDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC53 RID: 60499 RVA: 0x003D9394 File Offset: 0x003D7594
		[CallerCount(0)]
		public unsafe override int GetDefaultPresetIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScriptedValuePresetOptionDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EC54 RID: 60500 RVA: 0x003D93DC File Offset: 0x003D75DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScriptedValuePresetOptionDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValuePresetOptionDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC55 RID: 60501 RVA: 0x0007F166 File Offset: 0x0007D366
		public ScriptedValuePresetOptionDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C11 RID: 19473
		// (get) Token: 0x0600EC56 RID: 60502 RVA: 0x003D9418 File Offset: 0x003D7618
		// (set) Token: 0x0600EC57 RID: 60503 RVA: 0x0007F16F File Offset: 0x0007D36F
		public unsafe Il2CppReferenceArray<ScriptedValuePresetOptionDefinition.ScriptedValuePreset> _optionsPresets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.NativeFieldInfoPtr__optionsPresets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.NativeFieldInfoPtr__optionsPresets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C12 RID: 19474
		// (get) Token: 0x0600EC58 RID: 60504 RVA: 0x003D9448 File Offset: 0x003D7648
		// (set) Token: 0x0600EC59 RID: 60505 RVA: 0x0007F18E File Offset: 0x0007D38E
		public unsafe int _defaultValueIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.NativeFieldInfoPtr__defaultValueIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.NativeFieldInfoPtr__defaultValueIndex)) = value;
			}
		}

		// Token: 0x0400996A RID: 39274
		private static readonly IntPtr NativeFieldInfoPtr__optionsPresets;

		// Token: 0x0400996B RID: 39275
		private static readonly IntPtr NativeFieldInfoPtr__defaultValueIndex;

		// Token: 0x0400996C RID: 39276
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0;

		// Token: 0x0400996D RID: 39277
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0;

		// Token: 0x0400996E RID: 39278
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0;

		// Token: 0x0400996F RID: 39279
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001726 RID: 5926
		[Serializable]
		public class ScriptedValuePreset : Object
		{
			// Token: 0x06018FD3 RID: 102355 RVA: 0x005D98C8 File Offset: 0x005D7AC8
			// Note: this type is marked as 'beforefieldinit'.
			static ScriptedValuePreset()
			{
				Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr, "ScriptedValuePreset");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr);
				ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__referenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr, "_referenceId");
				ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__presetLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr, "_presetLabel");
				ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedFloatSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr, "_scriptedFloatSettings");
				ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedBoolSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr, "_scriptedBoolSettings");
				ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedIntSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr, "_scriptedIntSettings");
				ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedQualitySettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr, "_scriptedQualitySettings");
				ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeMethodInfoPtr_get_PresetLabel_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr, 100692444);
				ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeMethodInfoPtr_get_ReferenceId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr, 100692445);
				ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeMethodInfoPtr_ApplyValues_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr, 100692446);
				ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr, 100692447);
			}

			// Token: 0x17008006 RID: 32774
			// (get) Token: 0x06018FD4 RID: 102356 RVA: 0x005D99BC File Offset: 0x005D7BBC
			public unsafe LocalizedString PresetLabel
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeMethodInfoPtr_get_PresetLabel_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
				}
			}

			// Token: 0x17008007 RID: 32775
			// (get) Token: 0x06018FD5 RID: 102357 RVA: 0x005D99FC File Offset: 0x005D7BFC
			public unsafe string ReferenceId
			{
				[CallerCount(60)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeMethodInfoPtr_get_ReferenceId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06018FD6 RID: 102358 RVA: 0x005D9A34 File Offset: 0x005D7C34
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 305613, RefRangeEnd = 305614, XrefRangeStart = 305584, XrefRangeEnd = 305613, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ApplyValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeMethodInfoPtr_ApplyValues_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FD7 RID: 102359 RVA: 0x005D9A68 File Offset: 0x005D7C68
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ScriptedValuePreset() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValuePreset>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FD8 RID: 102360 RVA: 0x000D0FB0 File Offset: 0x000CF1B0
			public ScriptedValuePreset(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008000 RID: 32768
			// (get) Token: 0x06018FD9 RID: 102361 RVA: 0x005D9AA4 File Offset: 0x005D7CA4
			// (set) Token: 0x06018FDA RID: 102362 RVA: 0x000D0FB9 File Offset: 0x000CF1B9
			public unsafe string _referenceId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__referenceId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__referenceId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17008001 RID: 32769
			// (get) Token: 0x06018FDB RID: 102363 RVA: 0x005D9ACC File Offset: 0x005D7CCC
			// (set) Token: 0x06018FDC RID: 102364 RVA: 0x000D0FD8 File Offset: 0x000CF1D8
			public unsafe LocalizedString _presetLabel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__presetLabel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__presetLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008002 RID: 32770
			// (get) Token: 0x06018FDD RID: 102365 RVA: 0x005D9AFC File Offset: 0x005D7CFC
			// (set) Token: 0x06018FDE RID: 102366 RVA: 0x000D0FF7 File Offset: 0x000CF1F7
			public unsafe Il2CppReferenceArray<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<ScriptedFloat, float>> _scriptedFloatSettings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedFloatSettings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<ScriptedFloat, float>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedFloatSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008003 RID: 32771
			// (get) Token: 0x06018FDF RID: 102367 RVA: 0x005D9B2C File Offset: 0x005D7D2C
			// (set) Token: 0x06018FE0 RID: 102368 RVA: 0x000D1016 File Offset: 0x000CF216
			public unsafe Il2CppReferenceArray<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<ScriptedBool, bool>> _scriptedBoolSettings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedBoolSettings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<ScriptedBool, bool>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedBoolSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008004 RID: 32772
			// (get) Token: 0x06018FE1 RID: 102369 RVA: 0x005D9B5C File Offset: 0x005D7D5C
			// (set) Token: 0x06018FE2 RID: 102370 RVA: 0x000D1035 File Offset: 0x000CF235
			public unsafe Il2CppReferenceArray<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<ScriptedInt, int>> _scriptedIntSettings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedIntSettings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<ScriptedInt, int>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedIntSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008005 RID: 32773
			// (get) Token: 0x06018FE3 RID: 102371 RVA: 0x005D9B8C File Offset: 0x005D7D8C
			// (set) Token: 0x06018FE4 RID: 102372 RVA: 0x000D1054 File Offset: 0x000CF254
			public unsafe List<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<ScriptedQuality, QualityLevel>> _scriptedQualitySettings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedQualitySettings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<ScriptedQuality, QualityLevel>>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValuePreset.NativeFieldInfoPtr__scriptedQualitySettings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010294 RID: 66196
			private static readonly IntPtr NativeFieldInfoPtr__referenceId;

			// Token: 0x04010295 RID: 66197
			private static readonly IntPtr NativeFieldInfoPtr__presetLabel;

			// Token: 0x04010296 RID: 66198
			private static readonly IntPtr NativeFieldInfoPtr__scriptedFloatSettings;

			// Token: 0x04010297 RID: 66199
			private static readonly IntPtr NativeFieldInfoPtr__scriptedBoolSettings;

			// Token: 0x04010298 RID: 66200
			private static readonly IntPtr NativeFieldInfoPtr__scriptedIntSettings;

			// Token: 0x04010299 RID: 66201
			private static readonly IntPtr NativeFieldInfoPtr__scriptedQualitySettings;

			// Token: 0x0401029A RID: 66202
			private static readonly IntPtr NativeMethodInfoPtr_get_PresetLabel_Public_get_LocalizedString_0;

			// Token: 0x0401029B RID: 66203
			private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_get_String_0;

			// Token: 0x0401029C RID: 66204
			private static readonly IntPtr NativeMethodInfoPtr_ApplyValues_Public_Void_0;

			// Token: 0x0401029D RID: 66205
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001727 RID: 5927
		[Serializable]
		public class ScriptedValueSetting<T, TV> : Object where T : ScriptedValue<TV>
		{
			// Token: 0x06018FE5 RID: 102373 RVA: 0x005D9BBC File Offset: 0x005D7DBC
			// Note: this type is marked as 'beforefieldinit'.
			static ScriptedValueSetting()
			{
				Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr, "ScriptedValueSetting`2"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)),
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TV>.NativeClassPtr))
				})).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>>.NativeClassPtr);
				ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>.NativeFieldInfoPtr__scriptedValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>>.NativeClassPtr, "_scriptedValue");
				ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>>.NativeClassPtr, "_value");
				ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>.NativeMethodInfoPtr_ApplyValue_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>>.NativeClassPtr, 100692448);
				ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>>.NativeClassPtr, 100692449);
			}

			// Token: 0x06018FE6 RID: 102374 RVA: 0x005D9C84 File Offset: 0x005D7E84
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 305614, RefRangeEnd = 305615, XrefRangeStart = 305614, XrefRangeEnd = 305614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ApplyValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>.NativeMethodInfoPtr_ApplyValue_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FE7 RID: 102375 RVA: 0x005D9CB8 File Offset: 0x005D7EB8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ScriptedValueSetting() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FE8 RID: 102376 RVA: 0x000D1073 File Offset: 0x000CF273
			public ScriptedValueSetting(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008008 RID: 32776
			// (get) Token: 0x06018FE9 RID: 102377 RVA: 0x005D9CF4 File Offset: 0x005D7EF4
			// (set) Token: 0x06018FEA RID: 102378 RVA: 0x005D9D1C File Offset: 0x005D7F1C
			public unsafe T _scriptedValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>.NativeFieldInfoPtr__scriptedValue);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>.NativeFieldInfoPtr__scriptedValue);
					Type typeFromHandle = typeof(T);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase);
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x17008009 RID: 32777
			// (get) Token: 0x06018FEB RID: 102379 RVA: 0x005D9DC4 File Offset: 0x005D7FC4
			// (set) Token: 0x06018FEC RID: 102380 RVA: 0x005D9DEC File Offset: 0x005D7FEC
			public unsafe TV _value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>.NativeFieldInfoPtr__value);
					return IL2CPP.PointerToValueGeneric<TV>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ScriptedValuePresetOptionDefinition.ScriptedValueSetting<T, TV>.NativeFieldInfoPtr__value);
					Type typeFromHandle = typeof(TV);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase);
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x0401029E RID: 66206
			private static readonly IntPtr NativeFieldInfoPtr__scriptedValue;

			// Token: 0x0401029F RID: 66207
			private static readonly IntPtr NativeFieldInfoPtr__value;

			// Token: 0x040102A0 RID: 66208
			private static readonly IntPtr NativeMethodInfoPtr_ApplyValue_Public_Void_0;

			// Token: 0x040102A1 RID: 66209
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001728 RID: 5928
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.ScriptedValuePresetOptionDefinition+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018FED RID: 102381 RVA: 0x005D9E94 File Offset: 0x005D8094
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.__c>.NativeClassPtr);
				ScriptedValuePresetOptionDefinition.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.__c>.NativeClassPtr, "<>9");
				ScriptedValuePresetOptionDefinition.__c.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.__c>.NativeClassPtr, "<>9__4_0");
				ScriptedValuePresetOptionDefinition.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.__c>.NativeClassPtr, 100692451);
				ScriptedValuePresetOptionDefinition.__c.NativeMethodInfoPtr__GetOptionsPresets_b__4_0_Internal_OptionPreset_ScriptedValuePreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.__c>.NativeClassPtr, 100692452);
			}

			// Token: 0x06018FEE RID: 102382 RVA: 0x005D9F10 File Offset: 0x005D8110
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScriptedValuePresetOptionDefinition.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValuePresetOptionDefinition.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FEF RID: 102383 RVA: 0x005D9F4C File Offset: 0x005D814C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305615, XrefRangeEnd = 305622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionPresetSet.OptionPreset _GetOptionsPresets_b__4_0(ScriptedValuePresetOptionDefinition.ScriptedValuePreset scriptedValuePreset)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scriptedValuePreset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScriptedValuePresetOptionDefinition.__c.NativeMethodInfoPtr__GetOptionsPresets_b__4_0_Internal_OptionPreset_ScriptedValuePreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet.OptionPreset>(intPtr3) : null;
			}

			// Token: 0x06018FF0 RID: 102384 RVA: 0x000D107C File Offset: 0x000CF27C
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700800A RID: 32778
			// (get) Token: 0x06018FF1 RID: 102385 RVA: 0x005D9F9C File Offset: 0x005D819C
			// (set) Token: 0x06018FF2 RID: 102386 RVA: 0x000D1085 File Offset: 0x000CF285
			public unsafe static ScriptedValuePresetOptionDefinition.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptedValuePresetOptionDefinition.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScriptedValuePresetOptionDefinition.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptedValuePresetOptionDefinition.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700800B RID: 32779
			// (get) Token: 0x06018FF3 RID: 102387 RVA: 0x005D9FC4 File Offset: 0x005D81C4
			// (set) Token: 0x06018FF4 RID: 102388 RVA: 0x000D1097 File Offset: 0x000CF297
			public unsafe static Func<ScriptedValuePresetOptionDefinition.ScriptedValuePreset, OptionPresetSet.OptionPreset> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ScriptedValuePresetOptionDefinition.__c.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ScriptedValuePresetOptionDefinition.ScriptedValuePreset, OptionPresetSet.OptionPreset>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ScriptedValuePresetOptionDefinition.__c.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040102A2 RID: 66210
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040102A3 RID: 66211
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x040102A4 RID: 66212
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040102A5 RID: 66213
			private static readonly IntPtr NativeMethodInfoPtr__GetOptionsPresets_b__4_0_Internal_OptionPreset_ScriptedValuePreset_0;
		}
	}
}
