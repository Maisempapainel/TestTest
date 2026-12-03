using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Options;
using Il2CppMonomiPark.SlimeRancher.UI.Adapter;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x0200066C RID: 1644
	public class OptionsDetailsView : ViewHolder<IOptionsItemModel>
	{
		// Token: 0x060084C7 RID: 33991 RVA: 0x0028478C File Offset: 0x0028298C
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsDetailsView()
		{
			Il2CppClassPointerStore<OptionsDetailsView>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsDetailsView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsDetailsView>.NativeClassPtr);
			OptionsDetailsView.NativeFieldInfoPtr__header = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDetailsView>.NativeClassPtr, "_header");
			OptionsDetailsView.NativeFieldInfoPtr__details = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDetailsView>.NativeClassPtr, "_details");
			OptionsDetailsView.NativeFieldInfoPtr__tutorialDisclaimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsDetailsView>.NativeClassPtr, "_tutorialDisclaimer");
			OptionsDetailsView.NativeMethodInfoPtr_BindData_Public_Virtual_Void_IOptionsItemModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDetailsView>.NativeClassPtr, 100679569);
			OptionsDetailsView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsDetailsView>.NativeClassPtr, 100679570);
		}

		// Token: 0x060084C8 RID: 33992 RVA: 0x00284820 File Offset: 0x00282A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177350, XrefRangeEnd = 177361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void BindData(IOptionsItemModel data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsDetailsView.NativeMethodInfoPtr_BindData_Public_Virtual_Void_IOptionsItemModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084C9 RID: 33993 RVA: 0x00284870 File Offset: 0x00282A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177361, XrefRangeEnd = 177364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsDetailsView() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsDetailsView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsDetailsView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084CA RID: 33994 RVA: 0x000482FF File Offset: 0x000464FF
		public OptionsDetailsView(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A29 RID: 10793
		// (get) Token: 0x060084CB RID: 33995 RVA: 0x002848AC File Offset: 0x00282AAC
		// (set) Token: 0x060084CC RID: 33996 RVA: 0x00048308 File Offset: 0x00046508
		public unsafe LocalizeStringEvent _header
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDetailsView.NativeFieldInfoPtr__header);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDetailsView.NativeFieldInfoPtr__header), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A2A RID: 10794
		// (get) Token: 0x060084CD RID: 33997 RVA: 0x002848DC File Offset: 0x00282ADC
		// (set) Token: 0x060084CE RID: 33998 RVA: 0x00048327 File Offset: 0x00046527
		public unsafe LocalizeStringEvent _details
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDetailsView.NativeFieldInfoPtr__details);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDetailsView.NativeFieldInfoPtr__details), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A2B RID: 10795
		// (get) Token: 0x060084CF RID: 33999 RVA: 0x0028490C File Offset: 0x00282B0C
		// (set) Token: 0x060084D0 RID: 34000 RVA: 0x00048346 File Offset: 0x00046546
		public unsafe GameObject _tutorialDisclaimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDetailsView.NativeFieldInfoPtr__tutorialDisclaimer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsDetailsView.NativeFieldInfoPtr__tutorialDisclaimer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040055D8 RID: 21976
		private static readonly IntPtr NativeFieldInfoPtr__header;

		// Token: 0x040055D9 RID: 21977
		private static readonly IntPtr NativeFieldInfoPtr__details;

		// Token: 0x040055DA RID: 21978
		private static readonly IntPtr NativeFieldInfoPtr__tutorialDisclaimer;

		// Token: 0x040055DB RID: 21979
		private static readonly IntPtr NativeMethodInfoPtr_BindData_Public_Virtual_Void_IOptionsItemModel_0;

		// Token: 0x040055DC RID: 21980
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
