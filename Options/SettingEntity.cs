using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B41 RID: 2881
	public class SettingEntity : Object
	{
		// Token: 0x0600EC71 RID: 60529 RVA: 0x003D98E0 File Offset: 0x003D7AE0
		// Note: this type is marked as 'beforefieldinit'.
		static SettingEntity()
		{
			Il2CppClassPointerStore<SettingEntity>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "SettingEntity");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr);
			SettingEntity.NativeFieldInfoPtr__label = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, "_label");
			SettingEntity.NativeFieldInfoPtr__presets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, "_presets");
			SettingEntity.NativeFieldInfoPtr__applyPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, "_applyPreset");
			SettingEntity.NativeFieldInfoPtr__currentPreset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, "_currentPreset");
			SettingEntity.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, "_model");
			SettingEntity.NativeMethodInfoPtr_get_Label_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, 100692460);
			SettingEntity.NativeMethodInfoPtr_get_Presets_Public_get_List_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, 100692461);
			SettingEntity.NativeMethodInfoPtr_get_ApplyPreset_Public_get_Action_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, 100692462);
			SettingEntity.NativeMethodInfoPtr_get_CurrentPreset_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, 100692463);
			SettingEntity.NativeMethodInfoPtr__ctor_Public_Void_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, 100692464);
			SettingEntity.NativeMethodInfoPtr_BuildPresetList_Protected_Void_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, 100692465);
			SettingEntity.NativeMethodInfoPtr_BuildApplyCallback_Protected_Void_OptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, 100692466);
		}

		// Token: 0x17004C1F RID: 19487
		// (get) Token: 0x0600EC72 RID: 60530 RVA: 0x003D9A00 File Offset: 0x003D7C00
		public unsafe string Label
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.NativeMethodInfoPtr_get_Label_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004C20 RID: 19488
		// (get) Token: 0x0600EC73 RID: 60531 RVA: 0x003D9A38 File Offset: 0x003D7C38
		public unsafe List<string> Presets
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305737, XrefRangeEnd = 305738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.NativeMethodInfoPtr_get_Presets_Public_get_List_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr3) : null;
			}
		}

		// Token: 0x17004C21 RID: 19489
		// (get) Token: 0x0600EC74 RID: 60532 RVA: 0x003D9A78 File Offset: 0x003D7C78
		public unsafe Action<string> ApplyPreset
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.NativeMethodInfoPtr_get_ApplyPreset_Public_get_Action_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<string>>(intPtr3) : null;
			}
		}

		// Token: 0x17004C22 RID: 19490
		// (get) Token: 0x0600EC75 RID: 60533 RVA: 0x003D9AB8 File Offset: 0x003D7CB8
		public unsafe string CurrentPreset
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305738, XrefRangeEnd = 305739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.NativeMethodInfoPtr_get_CurrentPreset_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600EC76 RID: 60534 RVA: 0x003D9AF0 File Offset: 0x003D7CF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305758, RefRangeEnd = 305759, XrefRangeStart = 305739, XrefRangeEnd = 305758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SettingEntity(OptionsItemModel optionsItemModel) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.NativeMethodInfoPtr__ctor_Public_Void_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC77 RID: 60535 RVA: 0x003D9B3C File Offset: 0x003D7D3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 305795, RefRangeEnd = 305797, XrefRangeStart = 305759, XrefRangeEnd = 305795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildPresetList(OptionsItemModel optionsItemModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.NativeMethodInfoPtr_BuildPresetList_Protected_Void_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC78 RID: 60536 RVA: 0x003D9B80 File Offset: 0x003D7D80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305828, RefRangeEnd = 305829, XrefRangeStart = 305797, XrefRangeEnd = 305828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BuildApplyCallback(OptionsItemModel optionsItemModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(optionsItemModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.NativeMethodInfoPtr_BuildApplyCallback_Protected_Void_OptionsItemModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC79 RID: 60537 RVA: 0x0007F277 File Offset: 0x0007D477
		public SettingEntity(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C1A RID: 19482
		// (get) Token: 0x0600EC7A RID: 60538 RVA: 0x003D9BC4 File Offset: 0x003D7DC4
		// (set) Token: 0x0600EC7B RID: 60539 RVA: 0x0007F280 File Offset: 0x0007D480
		public unsafe string _label
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.NativeFieldInfoPtr__label);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.NativeFieldInfoPtr__label), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004C1B RID: 19483
		// (get) Token: 0x0600EC7C RID: 60540 RVA: 0x003D9BEC File Offset: 0x003D7DEC
		// (set) Token: 0x0600EC7D RID: 60541 RVA: 0x0007F29F File Offset: 0x0007D49F
		public unsafe List<string> _presets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.NativeFieldInfoPtr__presets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.NativeFieldInfoPtr__presets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C1C RID: 19484
		// (get) Token: 0x0600EC7E RID: 60542 RVA: 0x003D9C1C File Offset: 0x003D7E1C
		// (set) Token: 0x0600EC7F RID: 60543 RVA: 0x0007F2BE File Offset: 0x0007D4BE
		public unsafe Action<string> _applyPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.NativeFieldInfoPtr__applyPreset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.NativeFieldInfoPtr__applyPreset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C1D RID: 19485
		// (get) Token: 0x0600EC80 RID: 60544 RVA: 0x003D9C4C File Offset: 0x003D7E4C
		// (set) Token: 0x0600EC81 RID: 60545 RVA: 0x0007F2DD File Offset: 0x0007D4DD
		public unsafe Func<string> _currentPreset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.NativeFieldInfoPtr__currentPreset);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.NativeFieldInfoPtr__currentPreset), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C1E RID: 19486
		// (get) Token: 0x0600EC82 RID: 60546 RVA: 0x003D9C7C File Offset: 0x003D7E7C
		// (set) Token: 0x0600EC83 RID: 60547 RVA: 0x0007F2FC File Offset: 0x0007D4FC
		public unsafe OptionsItemModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsItemModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400997E RID: 39294
		private static readonly IntPtr NativeFieldInfoPtr__label;

		// Token: 0x0400997F RID: 39295
		private static readonly IntPtr NativeFieldInfoPtr__presets;

		// Token: 0x04009980 RID: 39296
		private static readonly IntPtr NativeFieldInfoPtr__applyPreset;

		// Token: 0x04009981 RID: 39297
		private static readonly IntPtr NativeFieldInfoPtr__currentPreset;

		// Token: 0x04009982 RID: 39298
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04009983 RID: 39299
		private static readonly IntPtr NativeMethodInfoPtr_get_Label_Public_get_String_0;

		// Token: 0x04009984 RID: 39300
		private static readonly IntPtr NativeMethodInfoPtr_get_Presets_Public_get_List_1_String_0;

		// Token: 0x04009985 RID: 39301
		private static readonly IntPtr NativeMethodInfoPtr_get_ApplyPreset_Public_get_Action_1_String_0;

		// Token: 0x04009986 RID: 39302
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentPreset_Public_get_String_0;

		// Token: 0x04009987 RID: 39303
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_OptionsItemModel_0;

		// Token: 0x04009988 RID: 39304
		private static readonly IntPtr NativeMethodInfoPtr_BuildPresetList_Protected_Void_OptionsItemModel_0;

		// Token: 0x04009989 RID: 39305
		private static readonly IntPtr NativeMethodInfoPtr_BuildApplyCallback_Protected_Void_OptionsItemModel_0;

		// Token: 0x02001729 RID: 5929
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.SettingEntity+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018FF5 RID: 102389 RVA: 0x005D9FEC File Offset: 0x005D81EC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<SettingEntity.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SettingEntity.__c>.NativeClassPtr);
				SettingEntity.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingEntity.__c>.NativeClassPtr, "<>9");
				SettingEntity.__c.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingEntity.__c>.NativeClassPtr, "<>9__14_0");
				SettingEntity.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity.__c>.NativeClassPtr, 100692468);
				SettingEntity.__c.NativeMethodInfoPtr__BuildPresetList_b__14_0_Internal_String_OptionPreset_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity.__c>.NativeClassPtr, 100692469);
			}

			// Token: 0x06018FF6 RID: 102390 RVA: 0x005DA068 File Offset: 0x005D8268
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SettingEntity.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FF7 RID: 102391 RVA: 0x005DA0A4 File Offset: 0x005D82A4
			[CallerCount(0)]
			public unsafe string _BuildPresetList_b__14_0(OptionPresetSet.OptionPreset p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.__c.NativeMethodInfoPtr__BuildPresetList_b__14_0_Internal_String_OptionPreset_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018FF8 RID: 102392 RVA: 0x000D10A9 File Offset: 0x000CF2A9
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700800C RID: 32780
			// (get) Token: 0x06018FF9 RID: 102393 RVA: 0x005DA0EC File Offset: 0x005D82EC
			// (set) Token: 0x06018FFA RID: 102394 RVA: 0x000D10B2 File Offset: 0x000CF2B2
			public unsafe static SettingEntity.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SettingEntity.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SettingEntity.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SettingEntity.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700800D RID: 32781
			// (get) Token: 0x06018FFB RID: 102395 RVA: 0x005DA114 File Offset: 0x005D8314
			// (set) Token: 0x06018FFC RID: 102396 RVA: 0x000D10C4 File Offset: 0x000CF2C4
			public unsafe static Func<OptionPresetSet.OptionPreset, string> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(SettingEntity.__c.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionPresetSet.OptionPreset, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(SettingEntity.__c.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040102A6 RID: 66214
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040102A7 RID: 66215
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x040102A8 RID: 66216
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040102A9 RID: 66217
			private static readonly IntPtr NativeMethodInfoPtr__BuildPresetList_b__14_0_Internal_String_OptionPreset_0;
		}

		// Token: 0x0200172A RID: 5930
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.SettingEntity+<>c__DisplayClass13_0")]
		public sealed class __c__DisplayClass13_0 : Object
		{
			// Token: 0x06018FFD RID: 102397 RVA: 0x005DA13C File Offset: 0x005D833C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass13_0()
			{
				Il2CppClassPointerStore<SettingEntity.__c__DisplayClass13_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass13_0>.NativeClassPtr);
				SettingEntity.__c__DisplayClass13_0.NativeFieldInfoPtr_optionsItemModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass13_0>.NativeClassPtr, "optionsItemModel");
				SettingEntity.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass13_0>.NativeClassPtr, 100692470);
				SettingEntity.__c__DisplayClass13_0.NativeMethodInfoPtr___ctor_b__0_Internal_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass13_0>.NativeClassPtr, 100692471);
			}

			// Token: 0x06018FFE RID: 102398 RVA: 0x005DA1A4 File Offset: 0x005D83A4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass13_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass13_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FFF RID: 102399 RVA: 0x005DA1E0 File Offset: 0x005D83E0
			[CallerCount(0)]
			public unsafe string __ctor_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.__c__DisplayClass13_0.NativeMethodInfoPtr___ctor_b__0_Internal_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06019000 RID: 102400 RVA: 0x000D10D6 File Offset: 0x000CF2D6
			public __c__DisplayClass13_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700800E RID: 32782
			// (get) Token: 0x06019001 RID: 102401 RVA: 0x005DA218 File Offset: 0x005D8418
			// (set) Token: 0x06019002 RID: 102402 RVA: 0x000D10DF File Offset: 0x000CF2DF
			public unsafe OptionsItemModel optionsItemModel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.__c__DisplayClass13_0.NativeFieldInfoPtr_optionsItemModel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsItemModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.__c__DisplayClass13_0.NativeFieldInfoPtr_optionsItemModel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040102AA RID: 66218
			private static readonly IntPtr NativeFieldInfoPtr_optionsItemModel;

			// Token: 0x040102AB RID: 66219
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040102AC RID: 66220
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_String_0;
		}

		// Token: 0x0200172B RID: 5931
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.SettingEntity+<>c__DisplayClass15_0")]
		public sealed class __c__DisplayClass15_0 : Object
		{
			// Token: 0x06019003 RID: 102403 RVA: 0x005DA248 File Offset: 0x005D8448
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass15_0()
			{
				Il2CppClassPointerStore<SettingEntity.__c__DisplayClass15_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SettingEntity>.NativeClassPtr, "<>c__DisplayClass15_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass15_0>.NativeClassPtr);
				SettingEntity.__c__DisplayClass15_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass15_0>.NativeClassPtr, "<>4__this");
				SettingEntity.__c__DisplayClass15_0.NativeFieldInfoPtr__presetOptionsItemModel_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass15_0>.NativeClassPtr, "<presetOptionsItemModel>5__2");
				SettingEntity.__c__DisplayClass15_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass15_0>.NativeClassPtr, 100692472);
				SettingEntity.__c__DisplayClass15_0.NativeMethodInfoPtr__BuildApplyCallback_b__0_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass15_0>.NativeClassPtr, 100692473);
			}

			// Token: 0x06019004 RID: 102404 RVA: 0x005DA2C4 File Offset: 0x005D84C4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass15_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SettingEntity.__c__DisplayClass15_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.__c__DisplayClass15_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019005 RID: 102405 RVA: 0x005DA300 File Offset: 0x005D8500
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305722, XrefRangeEnd = 305737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _BuildApplyCallback_b__0(string preset)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(preset);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SettingEntity.__c__DisplayClass15_0.NativeMethodInfoPtr__BuildApplyCallback_b__0_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019006 RID: 102406 RVA: 0x000D10FE File Offset: 0x000CF2FE
			public __c__DisplayClass15_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700800F RID: 32783
			// (get) Token: 0x06019007 RID: 102407 RVA: 0x005DA344 File Offset: 0x005D8544
			// (set) Token: 0x06019008 RID: 102408 RVA: 0x000D1107 File Offset: 0x000CF307
			public unsafe SettingEntity __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.__c__DisplayClass15_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SettingEntity>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.__c__DisplayClass15_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008010 RID: 32784
			// (get) Token: 0x06019009 RID: 102409 RVA: 0x005DA374 File Offset: 0x005D8574
			// (set) Token: 0x0601900A RID: 102410 RVA: 0x000D1126 File Offset: 0x000CF326
			public unsafe PresetOptionsItemModel _presetOptionsItemModel_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.__c__DisplayClass15_0.NativeFieldInfoPtr__presetOptionsItemModel_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PresetOptionsItemModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SettingEntity.__c__DisplayClass15_0.NativeFieldInfoPtr__presetOptionsItemModel_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040102AD RID: 66221
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x040102AE RID: 66222
			private static readonly IntPtr NativeFieldInfoPtr__presetOptionsItemModel_5__2;

			// Token: 0x040102AF RID: 66223
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040102B0 RID: 66224
			private static readonly IntPtr NativeMethodInfoPtr__BuildApplyCallback_b__0_Internal_Void_String_0;
		}
	}
}
