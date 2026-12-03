using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B32 RID: 2866
	public class OptionGroupPresetOptionDefinition : PresetOptionsItemDefinition
	{
		// Token: 0x0600EB58 RID: 60248 RVA: 0x003D5C98 File Offset: 0x003D3E98
		// Note: this type is marked as 'beforefieldinit'.
		static OptionGroupPresetOptionDefinition()
		{
			Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "OptionGroupPresetOptionDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr);
			OptionGroupPresetOptionDefinition.NativeFieldInfoPtr__defaultValueIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr, "_defaultValueIndex");
			OptionGroupPresetOptionDefinition.NativeFieldInfoPtr__optionsPresets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr, "_optionsPresets");
			OptionGroupPresetOptionDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr, 100692270);
			OptionGroupPresetOptionDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr, 100692271);
			OptionGroupPresetOptionDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr, 100692272);
			OptionGroupPresetOptionDefinition.NativeMethodInfoPtr_GetPreset_Public_OtherOptionsPreset_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr, 100692273);
			OptionGroupPresetOptionDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr, 100692274);
		}

		// Token: 0x0600EB59 RID: 60249 RVA: 0x003D5D54 File Offset: 0x003D3F54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304555, XrefRangeEnd = 304577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override OptionPresetSet GetOptionsPresets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionGroupPresetOptionDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet>(intPtr3) : null;
		}

		// Token: 0x0600EB5A RID: 60250 RVA: 0x003D5DA0 File Offset: 0x003D3FA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304577, XrefRangeEnd = 304591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyPresetSelection(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionGroupPresetOptionDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB5B RID: 60251 RVA: 0x003D5DEC File Offset: 0x003D3FEC
		[CallerCount(0)]
		public unsafe override int GetDefaultPresetIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionGroupPresetOptionDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EB5C RID: 60252 RVA: 0x003D5E34 File Offset: 0x003D4034
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 304591, RefRangeEnd = 304592, XrefRangeStart = 304591, XrefRangeEnd = 304591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionGroupPresetOptionDefinition.OtherOptionsPreset GetPreset(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.NativeMethodInfoPtr_GetPreset_Public_OtherOptionsPreset_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionGroupPresetOptionDefinition.OtherOptionsPreset>(intPtr3) : null;
		}

		// Token: 0x0600EB5D RID: 60253 RVA: 0x003D5E80 File Offset: 0x003D4080
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionGroupPresetOptionDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB5E RID: 60254 RVA: 0x0007EA6C File Offset: 0x0007CC6C
		public OptionGroupPresetOptionDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BBE RID: 19390
		// (get) Token: 0x0600EB5F RID: 60255 RVA: 0x003D5EBC File Offset: 0x003D40BC
		// (set) Token: 0x0600EB60 RID: 60256 RVA: 0x0007EA75 File Offset: 0x0007CC75
		public unsafe int _defaultValueIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.NativeFieldInfoPtr__defaultValueIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.NativeFieldInfoPtr__defaultValueIndex)) = value;
			}
		}

		// Token: 0x17004BBF RID: 19391
		// (get) Token: 0x0600EB61 RID: 60257 RVA: 0x003D5EE4 File Offset: 0x003D40E4
		// (set) Token: 0x0600EB62 RID: 60258 RVA: 0x0007EA90 File Offset: 0x0007CC90
		public unsafe Il2CppReferenceArray<OptionGroupPresetOptionDefinition.OtherOptionsPreset> _optionsPresets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.NativeFieldInfoPtr__optionsPresets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<OptionGroupPresetOptionDefinition.OtherOptionsPreset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.NativeFieldInfoPtr__optionsPresets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040098C5 RID: 39109
		private static readonly IntPtr NativeFieldInfoPtr__defaultValueIndex;

		// Token: 0x040098C6 RID: 39110
		private static readonly IntPtr NativeFieldInfoPtr__optionsPresets;

		// Token: 0x040098C7 RID: 39111
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0;

		// Token: 0x040098C8 RID: 39112
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0;

		// Token: 0x040098C9 RID: 39113
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0;

		// Token: 0x040098CA RID: 39114
		private static readonly IntPtr NativeMethodInfoPtr_GetPreset_Public_OtherOptionsPreset_Int32_0;

		// Token: 0x040098CB RID: 39115
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001716 RID: 5910
		[Serializable]
		public class OtherOptionsPreset : Object
		{
			// Token: 0x06018F41 RID: 102209 RVA: 0x005D7B78 File Offset: 0x005D5D78
			// Note: this type is marked as 'beforefieldinit'.
			static OtherOptionsPreset()
			{
				Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr, "OtherOptionsPreset");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr);
				OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeFieldInfoPtr__referenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr, "_referenceId");
				OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeFieldInfoPtr__presetLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr, "_presetLabel");
				OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeFieldInfoPtr__otherOptionSettings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr, "_otherOptionSettings");
				OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeMethodInfoPtr_get_OtherOptionSettings_Public_get_Il2CppReferenceArray_1_OtherOptionSetting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr, 100692275);
				OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeMethodInfoPtr_get_PresetLabel_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr, 100692276);
				OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeMethodInfoPtr_get_ReferenceId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr, 100692277);
				OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeMethodInfoPtr_ApplyValues_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr, 100692278);
				OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr, 100692279);
			}

			// Token: 0x17007FE0 RID: 32736
			// (get) Token: 0x06018F42 RID: 102210 RVA: 0x005D7C44 File Offset: 0x005D5E44
			public unsafe Il2CppReferenceArray<OptionGroupPresetOptionDefinition.OtherOptionSetting> OtherOptionSettings
			{
				[CallerCount(731)]
				[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeMethodInfoPtr_get_OtherOptionSettings_Public_get_Il2CppReferenceArray_1_OtherOptionSetting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<OptionGroupPresetOptionDefinition.OtherOptionSetting>>(intPtr3) : null;
				}
			}

			// Token: 0x17007FE1 RID: 32737
			// (get) Token: 0x06018F43 RID: 102211 RVA: 0x005D7C84 File Offset: 0x005D5E84
			public unsafe LocalizedString PresetLabel
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeMethodInfoPtr_get_PresetLabel_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
				}
			}

			// Token: 0x17007FE2 RID: 32738
			// (get) Token: 0x06018F44 RID: 102212 RVA: 0x005D7CC4 File Offset: 0x005D5EC4
			public unsafe string ReferenceId
			{
				[CallerCount(60)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeMethodInfoPtr_get_ReferenceId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06018F45 RID: 102213 RVA: 0x005D7CFC File Offset: 0x005D5EFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304519, XrefRangeEnd = 304533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ApplyValues()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeMethodInfoPtr_ApplyValues_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F46 RID: 102214 RVA: 0x005D7D30 File Offset: 0x005D5F30
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OtherOptionsPreset() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionsPreset>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F47 RID: 102215 RVA: 0x000D0C3F File Offset: 0x000CEE3F
			public OtherOptionsPreset(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FDD RID: 32733
			// (get) Token: 0x06018F48 RID: 102216 RVA: 0x005D7D6C File Offset: 0x005D5F6C
			// (set) Token: 0x06018F49 RID: 102217 RVA: 0x000D0C48 File Offset: 0x000CEE48
			public unsafe string _referenceId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeFieldInfoPtr__referenceId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeFieldInfoPtr__referenceId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007FDE RID: 32734
			// (get) Token: 0x06018F4A RID: 102218 RVA: 0x005D7D94 File Offset: 0x005D5F94
			// (set) Token: 0x06018F4B RID: 102219 RVA: 0x000D0C67 File Offset: 0x000CEE67
			public unsafe LocalizedString _presetLabel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeFieldInfoPtr__presetLabel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeFieldInfoPtr__presetLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FDF RID: 32735
			// (get) Token: 0x06018F4C RID: 102220 RVA: 0x005D7DC4 File Offset: 0x005D5FC4
			// (set) Token: 0x06018F4D RID: 102221 RVA: 0x000D0C86 File Offset: 0x000CEE86
			public unsafe Il2CppReferenceArray<OptionGroupPresetOptionDefinition.OtherOptionSetting> _otherOptionSettings
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeFieldInfoPtr__otherOptionSettings);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<OptionGroupPresetOptionDefinition.OtherOptionSetting>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.OtherOptionsPreset.NativeFieldInfoPtr__otherOptionSettings), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401023B RID: 66107
			private static readonly IntPtr NativeFieldInfoPtr__referenceId;

			// Token: 0x0401023C RID: 66108
			private static readonly IntPtr NativeFieldInfoPtr__presetLabel;

			// Token: 0x0401023D RID: 66109
			private static readonly IntPtr NativeFieldInfoPtr__otherOptionSettings;

			// Token: 0x0401023E RID: 66110
			private static readonly IntPtr NativeMethodInfoPtr_get_OtherOptionSettings_Public_get_Il2CppReferenceArray_1_OtherOptionSetting_0;

			// Token: 0x0401023F RID: 66111
			private static readonly IntPtr NativeMethodInfoPtr_get_PresetLabel_Public_get_LocalizedString_0;

			// Token: 0x04010240 RID: 66112
			private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_get_String_0;

			// Token: 0x04010241 RID: 66113
			private static readonly IntPtr NativeMethodInfoPtr_ApplyValues_Public_Void_0;

			// Token: 0x04010242 RID: 66114
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001717 RID: 5911
		[Serializable]
		public class OtherOptionSetting : Object
		{
			// Token: 0x06018F4E RID: 102222 RVA: 0x005D7DF4 File Offset: 0x005D5FF4
			// Note: this type is marked as 'beforefieldinit'.
			static OtherOptionSetting()
			{
				Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionSetting>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr, "OtherOptionSetting");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionSetting>.NativeClassPtr);
				OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeFieldInfoPtr__scriptedPresetOption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionSetting>.NativeClassPtr, "_scriptedPresetOption");
				OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeFieldInfoPtr__presetIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionSetting>.NativeClassPtr, "_presetIndex");
				OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeMethodInfoPtr_get_ScriptedPresetOption_Public_get_PresetOptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionSetting>.NativeClassPtr, 100692280);
				OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeMethodInfoPtr_ApplyValue_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionSetting>.NativeClassPtr, 100692281);
				OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionSetting>.NativeClassPtr, 100692282);
			}

			// Token: 0x17007FE5 RID: 32741
			// (get) Token: 0x06018F4F RID: 102223 RVA: 0x005D7E84 File Offset: 0x005D6084
			public unsafe PresetOptionsItemDefinition ScriptedPresetOption
			{
				[CallerCount(60)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeMethodInfoPtr_get_ScriptedPresetOption_Public_get_PresetOptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PresetOptionsItemDefinition>(intPtr3) : null;
				}
			}

			// Token: 0x06018F50 RID: 102224 RVA: 0x005D7EC4 File Offset: 0x005D60C4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 304547, RefRangeEnd = 304548, XrefRangeStart = 304533, XrefRangeEnd = 304547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void ApplyValue()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeMethodInfoPtr_ApplyValue_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F51 RID: 102225 RVA: 0x005D7EF8 File Offset: 0x005D60F8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OtherOptionSetting() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.OtherOptionSetting>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F52 RID: 102226 RVA: 0x000D0CA5 File Offset: 0x000CEEA5
			public OtherOptionSetting(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FE3 RID: 32739
			// (get) Token: 0x06018F53 RID: 102227 RVA: 0x005D7F34 File Offset: 0x005D6134
			// (set) Token: 0x06018F54 RID: 102228 RVA: 0x000D0CAE File Offset: 0x000CEEAE
			public unsafe PresetOptionsItemDefinition _scriptedPresetOption
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeFieldInfoPtr__scriptedPresetOption);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PresetOptionsItemDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeFieldInfoPtr__scriptedPresetOption), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FE4 RID: 32740
			// (get) Token: 0x06018F55 RID: 102229 RVA: 0x005D7F64 File Offset: 0x005D6164
			// (set) Token: 0x06018F56 RID: 102230 RVA: 0x000D0CCD File Offset: 0x000CEECD
			public unsafe int _presetIndex
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeFieldInfoPtr__presetIndex);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionGroupPresetOptionDefinition.OtherOptionSetting.NativeFieldInfoPtr__presetIndex)) = value;
				}
			}

			// Token: 0x04010243 RID: 66115
			private static readonly IntPtr NativeFieldInfoPtr__scriptedPresetOption;

			// Token: 0x04010244 RID: 66116
			private static readonly IntPtr NativeFieldInfoPtr__presetIndex;

			// Token: 0x04010245 RID: 66117
			private static readonly IntPtr NativeMethodInfoPtr_get_ScriptedPresetOption_Public_get_PresetOptionsItemDefinition_0;

			// Token: 0x04010246 RID: 66118
			private static readonly IntPtr NativeMethodInfoPtr_ApplyValue_Public_Void_0;

			// Token: 0x04010247 RID: 66119
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001718 RID: 5912
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.OptionGroupPresetOptionDefinition+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018F57 RID: 102231 RVA: 0x005D7F8C File Offset: 0x005D618C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.__c>.NativeClassPtr);
				OptionGroupPresetOptionDefinition.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.__c>.NativeClassPtr, "<>9");
				OptionGroupPresetOptionDefinition.__c.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.__c>.NativeClassPtr, "<>9__4_0");
				OptionGroupPresetOptionDefinition.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.__c>.NativeClassPtr, 100692284);
				OptionGroupPresetOptionDefinition.__c.NativeMethodInfoPtr__GetOptionsPresets_b__4_0_Internal_OptionPreset_OtherOptionsPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.__c>.NativeClassPtr, 100692285);
			}

			// Token: 0x06018F58 RID: 102232 RVA: 0x005D8008 File Offset: 0x005D6208
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionGroupPresetOptionDefinition.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F59 RID: 102233 RVA: 0x005D8044 File Offset: 0x005D6244
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304548, XrefRangeEnd = 304555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionPresetSet.OptionPreset _GetOptionsPresets_b__4_0(OptionGroupPresetOptionDefinition.OtherOptionsPreset scriptedValuePreset)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(scriptedValuePreset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionGroupPresetOptionDefinition.__c.NativeMethodInfoPtr__GetOptionsPresets_b__4_0_Internal_OptionPreset_OtherOptionsPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet.OptionPreset>(intPtr3) : null;
			}

			// Token: 0x06018F5A RID: 102234 RVA: 0x000D0CE8 File Offset: 0x000CEEE8
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FE6 RID: 32742
			// (get) Token: 0x06018F5B RID: 102235 RVA: 0x005D8094 File Offset: 0x005D6294
			// (set) Token: 0x06018F5C RID: 102236 RVA: 0x000D0CF1 File Offset: 0x000CEEF1
			public unsafe static OptionGroupPresetOptionDefinition.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionGroupPresetOptionDefinition.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionGroupPresetOptionDefinition.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionGroupPresetOptionDefinition.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FE7 RID: 32743
			// (get) Token: 0x06018F5D RID: 102237 RVA: 0x005D80BC File Offset: 0x005D62BC
			// (set) Token: 0x06018F5E RID: 102238 RVA: 0x000D0D03 File Offset: 0x000CEF03
			public unsafe static Func<OptionGroupPresetOptionDefinition.OtherOptionsPreset, OptionPresetSet.OptionPreset> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionGroupPresetOptionDefinition.__c.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionGroupPresetOptionDefinition.OtherOptionsPreset, OptionPresetSet.OptionPreset>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionGroupPresetOptionDefinition.__c.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010248 RID: 66120
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010249 RID: 66121
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x0401024A RID: 66122
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401024B RID: 66123
			private static readonly IntPtr NativeMethodInfoPtr__GetOptionsPresets_b__4_0_Internal_OptionPreset_OtherOptionsPreset_0;
		}
	}
}
