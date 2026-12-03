using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Components;
using UnityEngine.Localization.Components;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x0200066F RID: 1647
	public class OptionsPresetSelector : OptionsPresetSelectorBase
	{
		// Token: 0x06008501 RID: 34049 RVA: 0x002851E8 File Offset: 0x002833E8
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsPresetSelector()
		{
			Il2CppClassPointerStore<OptionsPresetSelector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsPresetSelector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsPresetSelector>.NativeClassPtr);
			OptionsPresetSelector.NativeFieldInfoPtr__currentSelectionText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsPresetSelector>.NativeClassPtr, "_currentSelectionText");
			OptionsPresetSelector.NativeFieldInfoPtr__localizedFont = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsPresetSelector>.NativeClassPtr, "_localizedFont");
			OptionsPresetSelector.NativeMethodInfoPtr_OnSelectionChanged_Protected_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelector>.NativeClassPtr, 100679585);
			OptionsPresetSelector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsPresetSelector>.NativeClassPtr, 100679586);
		}

		// Token: 0x06008502 RID: 34050 RVA: 0x00285268 File Offset: 0x00283468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177483, XrefRangeEnd = 177490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnSelectionChanged(int selection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref selection;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsPresetSelector.NativeMethodInfoPtr_OnSelectionChanged_Protected_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008503 RID: 34051 RVA: 0x002852B4 File Offset: 0x002834B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsPresetSelector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsPresetSelector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsPresetSelector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008504 RID: 34052 RVA: 0x0004853C File Offset: 0x0004673C
		public OptionsPresetSelector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A3B RID: 10811
		// (get) Token: 0x06008505 RID: 34053 RVA: 0x002852F0 File Offset: 0x002834F0
		// (set) Token: 0x06008506 RID: 34054 RVA: 0x00048545 File Offset: 0x00046745
		public unsafe LocalizeStringEvent _currentSelectionText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelector.NativeFieldInfoPtr__currentSelectionText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelector.NativeFieldInfoPtr__currentSelectionText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A3C RID: 10812
		// (get) Token: 0x06008507 RID: 34055 RVA: 0x00285320 File Offset: 0x00283520
		// (set) Token: 0x06008508 RID: 34056 RVA: 0x00048564 File Offset: 0x00046764
		public unsafe LocalizeFontEvent _localizedFont
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelector.NativeFieldInfoPtr__localizedFont);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeFontEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsPresetSelector.NativeFieldInfoPtr__localizedFont), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040055FA RID: 22010
		private static readonly IntPtr NativeFieldInfoPtr__currentSelectionText;

		// Token: 0x040055FB RID: 22011
		private static readonly IntPtr NativeFieldInfoPtr__localizedFont;

		// Token: 0x040055FC RID: 22012
		private static readonly IntPtr NativeMethodInfoPtr_OnSelectionChanged_Protected_Virtual_Void_Int32_0;

		// Token: 0x040055FD RID: 22013
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
