using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B30 RID: 2864
	public class LanguageOptionsDefinition : PresetOptionsItemDefinition
	{
		// Token: 0x0600EB49 RID: 60233 RVA: 0x003D58A4 File Offset: 0x003D3AA4
		// Note: this type is marked as 'beforefieldinit'.
		static LanguageOptionsDefinition()
		{
			Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "LanguageOptionsDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr);
			LanguageOptionsDefinition.NativeFieldInfoPtr__displayFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr, "_displayFormat");
			LanguageOptionsDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr, 100692258);
			LanguageOptionsDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr, 100692259);
			LanguageOptionsDefinition.NativeMethodInfoPtr_GetLocales_Private_Static_IReadOnlyList_1_Locale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr, 100692260);
			LanguageOptionsDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr, 100692261);
			LanguageOptionsDefinition.NativeMethodInfoPtr_GetLabelForLocale_Private_LocalizedString_Locale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr, 100692262);
			LanguageOptionsDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr, 100692263);
			LanguageOptionsDefinition.NativeMethodInfoPtr__GetOptionsPresets_b__2_0_Private_OptionPreset_Locale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr, 100692264);
		}

		// Token: 0x0600EB4A RID: 60234 RVA: 0x003D5974 File Offset: 0x003D3B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304398, XrefRangeEnd = 304412, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ApplyPresetSelection(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LanguageOptionsDefinition.NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB4B RID: 60235 RVA: 0x003D59C0 File Offset: 0x003D3BC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304412, XrefRangeEnd = 304428, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override OptionPresetSet GetOptionsPresets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LanguageOptionsDefinition.NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet>(intPtr3) : null;
		}

		// Token: 0x0600EB4C RID: 60236 RVA: 0x003D5A0C File Offset: 0x003D3C0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304428, XrefRangeEnd = 304431, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IReadOnlyList<Locale> GetLocales()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LanguageOptionsDefinition.NativeMethodInfoPtr_GetLocales_Private_Static_IReadOnlyList_1_Locale_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<Locale>>(intPtr3) : null;
		}

		// Token: 0x0600EB4D RID: 60237 RVA: 0x003D5A40 File Offset: 0x003D3C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304431, XrefRangeEnd = 304489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetDefaultPresetIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LanguageOptionsDefinition.NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EB4E RID: 60238 RVA: 0x003D5A88 File Offset: 0x003D3C88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304489, XrefRangeEnd = 304499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LocalizedString GetLabelForLocale(Locale locale)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(locale);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LanguageOptionsDefinition.NativeMethodInfoPtr_GetLabelForLocale_Private_LocalizedString_Locale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
		}

		// Token: 0x0600EB4F RID: 60239 RVA: 0x003D5AD8 File Offset: 0x003D3CD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LanguageOptionsDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LanguageOptionsDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB50 RID: 60240 RVA: 0x003D5B14 File Offset: 0x003D3D14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304499, XrefRangeEnd = 304516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionPresetSet.OptionPreset _GetOptionsPresets_b__2_0(Locale locale)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(locale);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LanguageOptionsDefinition.NativeMethodInfoPtr__GetOptionsPresets_b__2_0_Private_OptionPreset_Locale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionPresetSet.OptionPreset>(intPtr3) : null;
		}

		// Token: 0x0600EB51 RID: 60241 RVA: 0x0007EA3B File Offset: 0x0007CC3B
		public LanguageOptionsDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BBD RID: 19389
		// (get) Token: 0x0600EB52 RID: 60242 RVA: 0x003D5B64 File Offset: 0x003D3D64
		// (set) Token: 0x0600EB53 RID: 60243 RVA: 0x0007EA44 File Offset: 0x0007CC44
		public unsafe LocalizedString _displayFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LanguageOptionsDefinition.NativeFieldInfoPtr__displayFormat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LanguageOptionsDefinition.NativeFieldInfoPtr__displayFormat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040098BB RID: 39099
		private static readonly IntPtr NativeFieldInfoPtr__displayFormat;

		// Token: 0x040098BC RID: 39100
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPresetSelection_Public_Virtual_Void_Int32_0;

		// Token: 0x040098BD RID: 39101
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionsPresets_Public_Virtual_OptionPresetSet_0;

		// Token: 0x040098BE RID: 39102
		private static readonly IntPtr NativeMethodInfoPtr_GetLocales_Private_Static_IReadOnlyList_1_Locale_0;

		// Token: 0x040098BF RID: 39103
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultPresetIndex_Public_Virtual_Int32_0;

		// Token: 0x040098C0 RID: 39104
		private static readonly IntPtr NativeMethodInfoPtr_GetLabelForLocale_Private_LocalizedString_Locale_0;

		// Token: 0x040098C1 RID: 39105
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040098C2 RID: 39106
		private static readonly IntPtr NativeMethodInfoPtr__GetOptionsPresets_b__2_0_Private_OptionPreset_Locale_0;

		// Token: 0x02001715 RID: 5909
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.LanguageOptionsDefinition+<>c__DisplayClass4_0")]
		public sealed class __c__DisplayClass4_0 : Object
		{
			// Token: 0x06018F38 RID: 102200 RVA: 0x005D79AC File Offset: 0x005D5BAC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass4_0()
			{
				Il2CppClassPointerStore<LanguageOptionsDefinition.__c__DisplayClass4_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LanguageOptionsDefinition>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LanguageOptionsDefinition.__c__DisplayClass4_0>.NativeClassPtr);
				LanguageOptionsDefinition.__c__DisplayClass4_0.NativeFieldInfoPtr_currentLanguage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LanguageOptionsDefinition.__c__DisplayClass4_0>.NativeClassPtr, "currentLanguage");
				LanguageOptionsDefinition.__c__DisplayClass4_0.NativeFieldInfoPtr_english = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LanguageOptionsDefinition.__c__DisplayClass4_0>.NativeClassPtr, "english");
				LanguageOptionsDefinition.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageOptionsDefinition.__c__DisplayClass4_0>.NativeClassPtr, 100692265);
				LanguageOptionsDefinition.__c__DisplayClass4_0.NativeMethodInfoPtr__GetDefaultPresetIndex_b__0_Internal_Boolean_Locale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageOptionsDefinition.__c__DisplayClass4_0>.NativeClassPtr, 100692266);
				LanguageOptionsDefinition.__c__DisplayClass4_0.NativeMethodInfoPtr__GetDefaultPresetIndex_b__1_Internal_Boolean_Locale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LanguageOptionsDefinition.__c__DisplayClass4_0>.NativeClassPtr, 100692267);
			}

			// Token: 0x06018F39 RID: 102201 RVA: 0x005D7A3C File Offset: 0x005D5C3C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass4_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LanguageOptionsDefinition.__c__DisplayClass4_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LanguageOptionsDefinition.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F3A RID: 102202 RVA: 0x005D7A78 File Offset: 0x005D5C78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304396, XrefRangeEnd = 304397, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetDefaultPresetIndex_b__0(Locale entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LanguageOptionsDefinition.__c__DisplayClass4_0.NativeMethodInfoPtr__GetDefaultPresetIndex_b__0_Internal_Boolean_Locale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018F3B RID: 102203 RVA: 0x005D7AC8 File Offset: 0x005D5CC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304397, XrefRangeEnd = 304398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetDefaultPresetIndex_b__1(Locale entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LanguageOptionsDefinition.__c__DisplayClass4_0.NativeMethodInfoPtr__GetDefaultPresetIndex_b__1_Internal_Boolean_Locale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018F3C RID: 102204 RVA: 0x000D0BDA File Offset: 0x000CEDDA
			public __c__DisplayClass4_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FDB RID: 32731
			// (get) Token: 0x06018F3D RID: 102205 RVA: 0x005D7B18 File Offset: 0x005D5D18
			// (set) Token: 0x06018F3E RID: 102206 RVA: 0x000D0BE3 File Offset: 0x000CEDE3
			public LocaleIdentifier currentLanguage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LanguageOptionsDefinition.__c__DisplayClass4_0.NativeFieldInfoPtr_currentLanguage);
					return new LocaleIdentifier(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LocaleIdentifier>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LanguageOptionsDefinition.__c__DisplayClass4_0.NativeFieldInfoPtr_currentLanguage), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LocaleIdentifier>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17007FDC RID: 32732
			// (get) Token: 0x06018F3F RID: 102207 RVA: 0x005D7B48 File Offset: 0x005D5D48
			// (set) Token: 0x06018F40 RID: 102208 RVA: 0x000D0C11 File Offset: 0x000CEE11
			public LocaleIdentifier english
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LanguageOptionsDefinition.__c__DisplayClass4_0.NativeFieldInfoPtr_english);
					return new LocaleIdentifier(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LocaleIdentifier>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LanguageOptionsDefinition.__c__DisplayClass4_0.NativeFieldInfoPtr_english), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<LocaleIdentifier>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04010236 RID: 66102
			private static readonly IntPtr NativeFieldInfoPtr_currentLanguage;

			// Token: 0x04010237 RID: 66103
			private static readonly IntPtr NativeFieldInfoPtr_english;

			// Token: 0x04010238 RID: 66104
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010239 RID: 66105
			private static readonly IntPtr NativeMethodInfoPtr__GetDefaultPresetIndex_b__0_Internal_Boolean_Locale_0;

			// Token: 0x0401023A RID: 66106
			private static readonly IntPtr NativeMethodInfoPtr__GetDefaultPresetIndex_b__1_Internal_Boolean_Locale_0;
		}
	}
}
