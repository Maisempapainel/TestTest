using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B33 RID: 2867
	public class OptionPresetSet : Object
	{
		// Token: 0x0600EB63 RID: 60259 RVA: 0x003D5F14 File Offset: 0x003D4114
		// Note: this type is marked as 'beforefieldinit'.
		static OptionPresetSet()
		{
			Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "OptionPresetSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr);
			OptionPresetSet.NativeFieldInfoPtr_OnSelectionChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr, "OnSelectionChanged");
			OptionPresetSet.NativeFieldInfoPtr__optionPresets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr, "_optionPresets");
			OptionPresetSet.NativeMethodInfoPtr_add_OnSelectionChanged_Public_add_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr, 100692286);
			OptionPresetSet.NativeMethodInfoPtr_remove_OnSelectionChanged_Public_rem_Void_Action_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr, 100692287);
			OptionPresetSet.NativeMethodInfoPtr_get_OptionPresets_Public_get_List_1_OptionPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr, 100692288);
			OptionPresetSet.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_OptionPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr, 100692289);
		}

		// Token: 0x0600EB64 RID: 60260 RVA: 0x003D5FBC File Offset: 0x003D41BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304605, XrefRangeEnd = 304610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnSelectionChanged(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.NativeMethodInfoPtr_add_OnSelectionChanged_Public_add_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB65 RID: 60261 RVA: 0x003D6000 File Offset: 0x003D4200
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304610, XrefRangeEnd = 304615, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnSelectionChanged(Action<int> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.NativeMethodInfoPtr_remove_OnSelectionChanged_Public_rem_Void_Action_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17004BC2 RID: 19394
		// (get) Token: 0x0600EB66 RID: 60262 RVA: 0x003D6044 File Offset: 0x003D4244
		public unsafe List<OptionPresetSet.OptionPreset> OptionPresets
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.NativeMethodInfoPtr_get_OptionPresets_Public_get_List_1_OptionPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<OptionPresetSet.OptionPreset>>(intPtr3) : null;
			}
		}

		// Token: 0x0600EB67 RID: 60263 RVA: 0x003D6084 File Offset: 0x003D4284
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 304640, RefRangeEnd = 304648, XrefRangeStart = 304615, XrefRangeEnd = 304640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionPresetSet(IEnumerable<OptionPresetSet.OptionPreset> optionPresets) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionPresets);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_OptionPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB68 RID: 60264 RVA: 0x0007EAAF File Offset: 0x0007CCAF
		public OptionPresetSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BC0 RID: 19392
		// (get) Token: 0x0600EB69 RID: 60265 RVA: 0x003D60D0 File Offset: 0x003D42D0
		// (set) Token: 0x0600EB6A RID: 60266 RVA: 0x0007EAB8 File Offset: 0x0007CCB8
		public unsafe Action<int> OnSelectionChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionPresetSet.NativeFieldInfoPtr_OnSelectionChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionPresetSet.NativeFieldInfoPtr_OnSelectionChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BC1 RID: 19393
		// (get) Token: 0x0600EB6B RID: 60267 RVA: 0x003D6100 File Offset: 0x003D4300
		// (set) Token: 0x0600EB6C RID: 60268 RVA: 0x0007EAD7 File Offset: 0x0007CCD7
		public unsafe List<OptionPresetSet.OptionPreset> _optionPresets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionPresetSet.NativeFieldInfoPtr__optionPresets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<OptionPresetSet.OptionPreset>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionPresetSet.NativeFieldInfoPtr__optionPresets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040098CC RID: 39116
		private static readonly IntPtr NativeFieldInfoPtr_OnSelectionChanged;

		// Token: 0x040098CD RID: 39117
		private static readonly IntPtr NativeFieldInfoPtr__optionPresets;

		// Token: 0x040098CE RID: 39118
		private static readonly IntPtr NativeMethodInfoPtr_add_OnSelectionChanged_Public_add_Void_Action_1_Int32_0;

		// Token: 0x040098CF RID: 39119
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnSelectionChanged_Public_rem_Void_Action_1_Int32_0;

		// Token: 0x040098D0 RID: 39120
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionPresets_Public_get_List_1_OptionPreset_0;

		// Token: 0x040098D1 RID: 39121
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_OptionPreset_0;

		// Token: 0x02001719 RID: 5913
		public class OptionPreset : Object
		{
			// Token: 0x06018F5F RID: 102239 RVA: 0x005D80E4 File Offset: 0x005D62E4
			// Note: this type is marked as 'beforefieldinit'.
			static OptionPreset()
			{
				Il2CppClassPointerStore<OptionPresetSet.OptionPreset>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr, "OptionPreset");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionPresetSet.OptionPreset>.NativeClassPtr);
				OptionPresetSet.OptionPreset.NativeFieldInfoPtr__ReferenceId_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionPresetSet.OptionPreset>.NativeClassPtr, "<ReferenceId>k__BackingField");
				OptionPresetSet.OptionPreset.NativeFieldInfoPtr__Label_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionPresetSet.OptionPreset>.NativeClassPtr, "<Label>k__BackingField");
				OptionPresetSet.OptionPreset.NativeFieldInfoPtr__LocaleOverride_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionPresetSet.OptionPreset>.NativeClassPtr, "<LocaleOverride>k__BackingField");
				OptionPresetSet.OptionPreset.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet.OptionPreset>.NativeClassPtr, 100692290);
				OptionPresetSet.OptionPreset.NativeMethodInfoPtr_get_Label_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet.OptionPreset>.NativeClassPtr, 100692291);
				OptionPresetSet.OptionPreset.NativeMethodInfoPtr_get_LocaleOverride_Public_get_Locale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet.OptionPreset>.NativeClassPtr, 100692292);
				OptionPresetSet.OptionPreset.NativeMethodInfoPtr__ctor_Public_Void_String_LocalizedString_Locale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet.OptionPreset>.NativeClassPtr, 100692293);
			}

			// Token: 0x17007FEB RID: 32747
			// (get) Token: 0x06018F60 RID: 102240 RVA: 0x005D819C File Offset: 0x005D639C
			public unsafe virtual string ReferenceId
			{
				[CallerCount(60)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.OptionPreset.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x17007FEC RID: 32748
			// (get) Token: 0x06018F61 RID: 102241 RVA: 0x005D81D4 File Offset: 0x005D63D4
			public unsafe LocalizedString Label
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.OptionPreset.NativeMethodInfoPtr_get_Label_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
				}
			}

			// Token: 0x17007FED RID: 32749
			// (get) Token: 0x06018F62 RID: 102242 RVA: 0x005D8214 File Offset: 0x005D6414
			public unsafe Locale LocaleOverride
			{
				[CallerCount(731)]
				[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.OptionPreset.NativeMethodInfoPtr_get_LocaleOverride_Public_get_Locale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Locale>(intPtr3) : null;
				}
			}

			// Token: 0x06018F63 RID: 102243 RVA: 0x005D8254 File Offset: 0x005D6454
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 204467, RefRangeEnd = 204482, XrefRangeStart = 204467, XrefRangeEnd = 204482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionPreset(string referenceId, LocalizedString label, Locale localeOverride = null) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionPresetSet.OptionPreset>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(referenceId);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(label);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(localeOverride);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.OptionPreset.NativeMethodInfoPtr__ctor_Public_Void_String_LocalizedString_Locale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F64 RID: 102244 RVA: 0x000D0D15 File Offset: 0x000CEF15
			public OptionPreset(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FE8 RID: 32744
			// (get) Token: 0x06018F65 RID: 102245 RVA: 0x005D82C4 File Offset: 0x005D64C4
			// (set) Token: 0x06018F66 RID: 102246 RVA: 0x000D0D1E File Offset: 0x000CEF1E
			public unsafe string _ReferenceId_k__BackingField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionPresetSet.OptionPreset.NativeFieldInfoPtr__ReferenceId_k__BackingField);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionPresetSet.OptionPreset.NativeFieldInfoPtr__ReferenceId_k__BackingField), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007FE9 RID: 32745
			// (get) Token: 0x06018F67 RID: 102247 RVA: 0x005D82EC File Offset: 0x005D64EC
			// (set) Token: 0x06018F68 RID: 102248 RVA: 0x000D0D3D File Offset: 0x000CEF3D
			public unsafe LocalizedString _Label_k__BackingField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionPresetSet.OptionPreset.NativeFieldInfoPtr__Label_k__BackingField);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionPresetSet.OptionPreset.NativeFieldInfoPtr__Label_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FEA RID: 32746
			// (get) Token: 0x06018F69 RID: 102249 RVA: 0x005D831C File Offset: 0x005D651C
			// (set) Token: 0x06018F6A RID: 102250 RVA: 0x000D0D5C File Offset: 0x000CEF5C
			public unsafe Locale _LocaleOverride_k__BackingField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionPresetSet.OptionPreset.NativeFieldInfoPtr__LocaleOverride_k__BackingField);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Locale>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionPresetSet.OptionPreset.NativeFieldInfoPtr__LocaleOverride_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401024C RID: 66124
			private static readonly IntPtr NativeFieldInfoPtr__ReferenceId_k__BackingField;

			// Token: 0x0401024D RID: 66125
			private static readonly IntPtr NativeFieldInfoPtr__Label_k__BackingField;

			// Token: 0x0401024E RID: 66126
			private static readonly IntPtr NativeFieldInfoPtr__LocaleOverride_k__BackingField;

			// Token: 0x0401024F RID: 66127
			private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0;

			// Token: 0x04010250 RID: 66128
			private static readonly IntPtr NativeMethodInfoPtr_get_Label_Public_get_LocalizedString_0;

			// Token: 0x04010251 RID: 66129
			private static readonly IntPtr NativeMethodInfoPtr_get_LocaleOverride_Public_get_Locale_0;

			// Token: 0x04010252 RID: 66130
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_LocalizedString_Locale_0;
		}

		// Token: 0x0200171A RID: 5914
		public class OptionPresetComparer : Object
		{
			// Token: 0x06018F6B RID: 102251 RVA: 0x005D834C File Offset: 0x005D654C
			// Note: this type is marked as 'beforefieldinit'.
			static OptionPresetComparer()
			{
				Il2CppClassPointerStore<OptionPresetSet.OptionPresetComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr, "OptionPresetComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionPresetSet.OptionPresetComparer>.NativeClassPtr);
				OptionPresetSet.OptionPresetComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_OptionPreset_OptionPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet.OptionPresetComparer>.NativeClassPtr, 100692294);
				OptionPresetSet.OptionPresetComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_OptionPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet.OptionPresetComparer>.NativeClassPtr, 100692295);
				OptionPresetSet.OptionPresetComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet.OptionPresetComparer>.NativeClassPtr, 100692296);
			}

			// Token: 0x06018F6C RID: 102252 RVA: 0x005D83B4 File Offset: 0x005D65B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304592, XrefRangeEnd = 304598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Equals(OptionPresetSet.OptionPreset x, OptionPresetSet.OptionPreset y)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(x);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(y);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.OptionPresetComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_OptionPreset_OptionPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018F6D RID: 102253 RVA: 0x005D8414 File Offset: 0x005D6614
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 304598, XrefRangeEnd = 304605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int GetHashCode(OptionPresetSet.OptionPreset obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.OptionPresetComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_OptionPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018F6E RID: 102254 RVA: 0x005D8464 File Offset: 0x005D6664
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OptionPresetComparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionPresetSet.OptionPresetComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.OptionPresetComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F6F RID: 102255 RVA: 0x000D0D7B File Offset: 0x000CEF7B
			public OptionPresetComparer(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010253 RID: 66131
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_OptionPreset_OptionPreset_0;

			// Token: 0x04010254 RID: 66132
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_OptionPreset_0;

			// Token: 0x04010255 RID: 66133
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200171B RID: 5915
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.OptionPresetSet+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018F70 RID: 102256 RVA: 0x005D84A0 File Offset: 0x005D66A0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<OptionPresetSet.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionPresetSet>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionPresetSet.__c>.NativeClassPtr);
				OptionPresetSet.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionPresetSet.__c>.NativeClassPtr, "<>9");
				OptionPresetSet.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionPresetSet.__c>.NativeClassPtr, "<>9__8_0");
				OptionPresetSet.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet.__c>.NativeClassPtr, 100692298);
				OptionPresetSet.__c.NativeMethodInfoPtr___ctor_b__8_0_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionPresetSet.__c>.NativeClassPtr, 100692299);
			}

			// Token: 0x06018F71 RID: 102257 RVA: 0x005D851C File Offset: 0x005D671C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionPresetSet.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F72 RID: 102258 RVA: 0x005D8558 File Offset: 0x005D6758
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__8_0(int <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <p0>;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionPresetSet.__c.NativeMethodInfoPtr___ctor_b__8_0_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F73 RID: 102259 RVA: 0x000D0D84 File Offset: 0x000CEF84
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FEE RID: 32750
			// (get) Token: 0x06018F74 RID: 102260 RVA: 0x005D8598 File Offset: 0x005D6798
			// (set) Token: 0x06018F75 RID: 102261 RVA: 0x000D0D8D File Offset: 0x000CEF8D
			public unsafe static OptionPresetSet.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionPresetSet.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionPresetSet.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionPresetSet.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FEF RID: 32751
			// (get) Token: 0x06018F76 RID: 102262 RVA: 0x005D85C0 File Offset: 0x005D67C0
			// (set) Token: 0x06018F77 RID: 102263 RVA: 0x000D0D9F File Offset: 0x000CEF9F
			public unsafe static Action<int> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionPresetSet.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionPresetSet.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010256 RID: 66134
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010257 RID: 66135
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x04010258 RID: 66136
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010259 RID: 66137
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__8_0_Internal_Void_Int32_0;
		}
	}
}
