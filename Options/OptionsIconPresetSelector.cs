using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x0200066D RID: 1645
	public class OptionsIconPresetSelector : OptionsPresetSelectorBase
	{
		// Token: 0x060084D1 RID: 34001 RVA: 0x0028493C File Offset: 0x00282B3C
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsIconPresetSelector()
		{
			Il2CppClassPointerStore<OptionsIconPresetSelector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsIconPresetSelector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsIconPresetSelector>.NativeClassPtr);
			OptionsIconPresetSelector.NativeFieldInfoPtr_icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsIconPresetSelector>.NativeClassPtr, "icon");
			OptionsIconPresetSelector.NativeFieldInfoPtr_gameIconCollection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsIconPresetSelector>.NativeClassPtr, "gameIconCollection");
			OptionsIconPresetSelector.NativeMethodInfoPtr_OnSelectionChanged_Protected_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsIconPresetSelector>.NativeClassPtr, 100679571);
			OptionsIconPresetSelector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsIconPresetSelector>.NativeClassPtr, 100679572);
		}

		// Token: 0x060084D2 RID: 34002 RVA: 0x002849BC File Offset: 0x00282BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177364, XrefRangeEnd = 177379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnSelectionChanged(int selection)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref selection;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsIconPresetSelector.NativeMethodInfoPtr_OnSelectionChanged_Protected_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084D3 RID: 34003 RVA: 0x00284A08 File Offset: 0x00282C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177379, XrefRangeEnd = 177382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsIconPresetSelector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsIconPresetSelector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsIconPresetSelector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084D4 RID: 34004 RVA: 0x00048365 File Offset: 0x00046565
		public OptionsIconPresetSelector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A2C RID: 10796
		// (get) Token: 0x060084D5 RID: 34005 RVA: 0x00284A44 File Offset: 0x00282C44
		// (set) Token: 0x060084D6 RID: 34006 RVA: 0x0004836E File Offset: 0x0004656E
		public unsafe Image icon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsIconPresetSelector.NativeFieldInfoPtr_icon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsIconPresetSelector.NativeFieldInfoPtr_icon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A2D RID: 10797
		// (get) Token: 0x060084D7 RID: 34007 RVA: 0x00284A74 File Offset: 0x00282C74
		// (set) Token: 0x060084D8 RID: 34008 RVA: 0x0004838D File Offset: 0x0004658D
		public unsafe GameIconDefinitionCollection gameIconCollection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsIconPresetSelector.NativeFieldInfoPtr_gameIconCollection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameIconDefinitionCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsIconPresetSelector.NativeFieldInfoPtr_gameIconCollection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040055DD RID: 21981
		private static readonly IntPtr NativeFieldInfoPtr_icon;

		// Token: 0x040055DE RID: 21982
		private static readonly IntPtr NativeFieldInfoPtr_gameIconCollection;

		// Token: 0x040055DF RID: 21983
		private static readonly IntPtr NativeMethodInfoPtr_OnSelectionChanged_Protected_Virtual_Void_Int32_0;

		// Token: 0x040055E0 RID: 21984
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
