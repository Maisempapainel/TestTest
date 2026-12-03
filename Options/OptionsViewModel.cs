using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000673 RID: 1651
	public class OptionsViewModel : Object
	{
		// Token: 0x060085BD RID: 34237 RVA: 0x002875DC File Offset: 0x002857DC
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsViewModel()
		{
			Il2CppClassPointerStore<OptionsViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsViewModel>.NativeClassPtr);
			OptionsViewModel.NativeFieldInfoPtr__ProfileSpecificOptions_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsViewModel>.NativeClassPtr, "<ProfileSpecificOptions>k__BackingField");
			OptionsViewModel.NativeFieldInfoPtr__GameSpecificOptions_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsViewModel>.NativeClassPtr, "<GameSpecificOptions>k__BackingField");
			OptionsViewModel.NativeMethodInfoPtr_get_ProfileSpecificOptions_Private_get_OptionsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsViewModel>.NativeClassPtr, 100679667);
			OptionsViewModel.NativeMethodInfoPtr_get_GameSpecificOptions_Private_get_GameSettingsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsViewModel>.NativeClassPtr, 100679668);
			OptionsViewModel.NativeMethodInfoPtr__ctor_Public_Void_OptionsModel_GameSettingsModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsViewModel>.NativeClassPtr, 100679669);
			OptionsViewModel.NativeMethodInfoPtr_GetOptionsItemsForCategory_Public_IEnumerable_1_OptionsItemModel_OptionsConfiguration_OptionsItemCategory_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsViewModel>.NativeClassPtr, 100679670);
		}

		// Token: 0x17002A7B RID: 10875
		// (get) Token: 0x060085BE RID: 34238 RVA: 0x00287684 File Offset: 0x00285884
		public unsafe OptionsModel ProfileSpecificOptions
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsViewModel.NativeMethodInfoPtr_get_ProfileSpecificOptions_Private_get_OptionsModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsModel>(intPtr3) : null;
			}
		}

		// Token: 0x17002A7C RID: 10876
		// (get) Token: 0x060085BF RID: 34239 RVA: 0x002876C4 File Offset: 0x002858C4
		public unsafe GameSettingsModel GameSpecificOptions
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsViewModel.NativeMethodInfoPtr_get_GameSpecificOptions_Private_get_GameSettingsModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameSettingsModel>(intPtr3) : null;
			}
		}

		// Token: 0x060085C0 RID: 34240 RVA: 0x00287704 File Offset: 0x00285904
		[CallerCount(121)]
		[CachedScanResults(RefRangeStart = 83, RefRangeEnd = 204, XrefRangeStart = 83, XrefRangeEnd = 204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsViewModel(OptionsModel profileOptions, GameSettingsModel gameOptions) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(profileOptions);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(gameOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsViewModel.NativeMethodInfoPtr__ctor_Public_Void_OptionsModel_GameSettingsModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060085C1 RID: 34241 RVA: 0x00287764 File Offset: 0x00285964
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 178739, RefRangeEnd = 178741, XrefRangeStart = 178687, XrefRangeEnd = 178739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<OptionsItemModel> GetOptionsItemsForCategory(OptionsConfiguration optionsConfiguration, OptionsItemCategory category, bool profileSettingsFirst = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsConfiguration);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(category);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref profileSettingsFirst;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsViewModel.NativeMethodInfoPtr_GetOptionsItemsForCategory_Public_IEnumerable_1_OptionsItemModel_OptionsConfiguration_OptionsItemCategory_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<OptionsItemModel>>(intPtr3) : null;
		}

		// Token: 0x060085C2 RID: 34242 RVA: 0x00048CC1 File Offset: 0x00046EC1
		public OptionsViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A79 RID: 10873
		// (get) Token: 0x060085C3 RID: 34243 RVA: 0x002877D4 File Offset: 0x002859D4
		// (set) Token: 0x060085C4 RID: 34244 RVA: 0x00048CCA File Offset: 0x00046ECA
		public unsafe OptionsModel _ProfileSpecificOptions_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsViewModel.NativeFieldInfoPtr__ProfileSpecificOptions_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsViewModel.NativeFieldInfoPtr__ProfileSpecificOptions_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A7A RID: 10874
		// (get) Token: 0x060085C5 RID: 34245 RVA: 0x00287804 File Offset: 0x00285A04
		// (set) Token: 0x060085C6 RID: 34246 RVA: 0x00048CE9 File Offset: 0x00046EE9
		public unsafe GameSettingsModel _GameSpecificOptions_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsViewModel.NativeFieldInfoPtr__GameSpecificOptions_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameSettingsModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsViewModel.NativeFieldInfoPtr__GameSpecificOptions_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04005673 RID: 22131
		private static readonly IntPtr NativeFieldInfoPtr__ProfileSpecificOptions_k__BackingField;

		// Token: 0x04005674 RID: 22132
		private static readonly IntPtr NativeFieldInfoPtr__GameSpecificOptions_k__BackingField;

		// Token: 0x04005675 RID: 22133
		private static readonly IntPtr NativeMethodInfoPtr_get_ProfileSpecificOptions_Private_get_OptionsModel_0;

		// Token: 0x04005676 RID: 22134
		private static readonly IntPtr NativeMethodInfoPtr_get_GameSpecificOptions_Private_get_GameSettingsModel_0;

		// Token: 0x04005677 RID: 22135
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_OptionsModel_GameSettingsModel_0;

		// Token: 0x04005678 RID: 22136
		private static readonly IntPtr NativeMethodInfoPtr_GetOptionsItemsForCategory_Public_IEnumerable_1_OptionsItemModel_OptionsConfiguration_OptionsItemCategory_Boolean_0;

		// Token: 0x0200147E RID: 5246
		[ObfuscatedName("MonomiPark.SlimeRancher.UI.Options.OptionsViewModel+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06016CB3 RID: 93363 RVA: 0x0056D610 File Offset: 0x0056B810
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<OptionsViewModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsViewModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsViewModel.__c>.NativeClassPtr);
				OptionsViewModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsViewModel.__c>.NativeClassPtr, "<>9");
				OptionsViewModel.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsViewModel.__c>.NativeClassPtr, "<>9__7_0");
				OptionsViewModel.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsViewModel.__c>.NativeClassPtr, "<>9__7_1");
				OptionsViewModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsViewModel.__c>.NativeClassPtr, 100679672);
				OptionsViewModel.__c.NativeMethodInfoPtr__GetOptionsItemsForCategory_b__7_0_Internal_Boolean_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsViewModel.__c>.NativeClassPtr, 100679673);
				OptionsViewModel.__c.NativeMethodInfoPtr__GetOptionsItemsForCategory_b__7_1_Internal_Boolean_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsViewModel.__c>.NativeClassPtr, 100679674);
			}

			// Token: 0x06016CB4 RID: 93364 RVA: 0x0056D6B4 File Offset: 0x0056B8B4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsViewModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsViewModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016CB5 RID: 93365 RVA: 0x0056D6F0 File Offset: 0x0056B8F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 178685, XrefRangeEnd = 178687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetOptionsItemsForCategory_b__7_0(OptionsItemModel item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsViewModel.__c.NativeMethodInfoPtr__GetOptionsItemsForCategory_b__7_0_Internal_Boolean_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016CB6 RID: 93366 RVA: 0x0056D740 File Offset: 0x0056B940
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetOptionsItemsForCategory_b__7_1(OptionsItemModel item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(item);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsViewModel.__c.NativeMethodInfoPtr__GetOptionsItemsForCategory_b__7_1_Internal_Boolean_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016CB7 RID: 93367 RVA: 0x000C1673 File Offset: 0x000BF873
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170075CC RID: 30156
			// (get) Token: 0x06016CB8 RID: 93368 RVA: 0x0056D790 File Offset: 0x0056B990
			// (set) Token: 0x06016CB9 RID: 93369 RVA: 0x000C167C File Offset: 0x000BF87C
			public unsafe static OptionsViewModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsViewModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsViewModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsViewModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075CD RID: 30157
			// (get) Token: 0x06016CBA RID: 93370 RVA: 0x0056D7B8 File Offset: 0x0056B9B8
			// (set) Token: 0x06016CBB RID: 93371 RVA: 0x000C168E File Offset: 0x000BF88E
			public unsafe static Func<OptionsItemModel, bool> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsViewModel.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsViewModel.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170075CE RID: 30158
			// (get) Token: 0x06016CBC RID: 93372 RVA: 0x0056D7E0 File Offset: 0x0056B9E0
			// (set) Token: 0x06016CBD RID: 93373 RVA: 0x000C16A0 File Offset: 0x000BF8A0
			public unsafe static Func<OptionsItemModel, bool> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsViewModel.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemModel, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsViewModel.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400ECF1 RID: 60657
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400ECF2 RID: 60658
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400ECF3 RID: 60659
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x0400ECF4 RID: 60660
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400ECF5 RID: 60661
			private static readonly IntPtr NativeMethodInfoPtr__GetOptionsItemsForCategory_b__7_0_Internal_Boolean_OptionsItemModel_0;

			// Token: 0x0400ECF6 RID: 60662
			private static readonly IntPtr NativeMethodInfoPtr__GetOptionsItemsForCategory_b__7_1_Internal_Boolean_OptionsItemModel_0;
		}
	}
}
