using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Adapter;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000668 RID: 1640
	public class OptionsAboutView : ViewHolder<OptionsAboutViewModel>
	{
		// Token: 0x0600848F RID: 33935 RVA: 0x00283C18 File Offset: 0x00281E18
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsAboutView()
		{
			Il2CppClassPointerStore<OptionsAboutView>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsAboutView");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsAboutView>.NativeClassPtr);
			OptionsAboutView.NativeFieldInfoPtr__leftPanelImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutView>.NativeClassPtr, "_leftPanelImage");
			OptionsAboutView.NativeFieldInfoPtr__leftPanelCopyrightText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutView>.NativeClassPtr, "_leftPanelCopyrightText");
			OptionsAboutView.NativeFieldInfoPtr__leftPanelLinkText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutView>.NativeClassPtr, "_leftPanelLinkText");
			OptionsAboutView.NativeFieldInfoPtr__rightPanelText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutView>.NativeClassPtr, "_rightPanelText");
			OptionsAboutView.NativeFieldInfoPtr__creditsFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutView>.NativeClassPtr, "_creditsFormat");
			OptionsAboutView.NativeMethodInfoPtr_BindData_Public_Virtual_Void_OptionsAboutViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutView>.NativeClassPtr, 100679543);
			OptionsAboutView.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutView>.NativeClassPtr, 100679544);
		}

		// Token: 0x06008490 RID: 33936 RVA: 0x00283CD4 File Offset: 0x00281ED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177212, XrefRangeEnd = 177224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void BindData(OptionsAboutViewModel data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), OptionsAboutView.NativeMethodInfoPtr_BindData_Public_Virtual_Void_OptionsAboutViewModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008491 RID: 33937 RVA: 0x00283D24 File Offset: 0x00281F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 177224, XrefRangeEnd = 177227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsAboutView() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsAboutView>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutView.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06008492 RID: 33938 RVA: 0x00048148 File Offset: 0x00046348
		public OptionsAboutView(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A17 RID: 10775
		// (get) Token: 0x06008493 RID: 33939 RVA: 0x00283D60 File Offset: 0x00281F60
		// (set) Token: 0x06008494 RID: 33940 RVA: 0x00048151 File Offset: 0x00046351
		public unsafe Image _leftPanelImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutView.NativeFieldInfoPtr__leftPanelImage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutView.NativeFieldInfoPtr__leftPanelImage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A18 RID: 10776
		// (get) Token: 0x06008495 RID: 33941 RVA: 0x00283D90 File Offset: 0x00281F90
		// (set) Token: 0x06008496 RID: 33942 RVA: 0x00048170 File Offset: 0x00046370
		public unsafe LocalizeStringEvent _leftPanelCopyrightText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutView.NativeFieldInfoPtr__leftPanelCopyrightText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutView.NativeFieldInfoPtr__leftPanelCopyrightText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A19 RID: 10777
		// (get) Token: 0x06008497 RID: 33943 RVA: 0x00283DC0 File Offset: 0x00281FC0
		// (set) Token: 0x06008498 RID: 33944 RVA: 0x0004818F File Offset: 0x0004638F
		public unsafe LocalizeStringEvent _leftPanelLinkText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutView.NativeFieldInfoPtr__leftPanelLinkText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutView.NativeFieldInfoPtr__leftPanelLinkText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A1A RID: 10778
		// (get) Token: 0x06008499 RID: 33945 RVA: 0x00283DF0 File Offset: 0x00281FF0
		// (set) Token: 0x0600849A RID: 33946 RVA: 0x000481AE File Offset: 0x000463AE
		public unsafe LocalizeStringEvent _rightPanelText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutView.NativeFieldInfoPtr__rightPanelText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutView.NativeFieldInfoPtr__rightPanelText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A1B RID: 10779
		// (get) Token: 0x0600849B RID: 33947 RVA: 0x00283E20 File Offset: 0x00282020
		// (set) Token: 0x0600849C RID: 33948 RVA: 0x000481CD File Offset: 0x000463CD
		public unsafe LocalizedString _creditsFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutView.NativeFieldInfoPtr__creditsFormat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutView.NativeFieldInfoPtr__creditsFormat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040055B5 RID: 21941
		private static readonly IntPtr NativeFieldInfoPtr__leftPanelImage;

		// Token: 0x040055B6 RID: 21942
		private static readonly IntPtr NativeFieldInfoPtr__leftPanelCopyrightText;

		// Token: 0x040055B7 RID: 21943
		private static readonly IntPtr NativeFieldInfoPtr__leftPanelLinkText;

		// Token: 0x040055B8 RID: 21944
		private static readonly IntPtr NativeFieldInfoPtr__rightPanelText;

		// Token: 0x040055B9 RID: 21945
		private static readonly IntPtr NativeFieldInfoPtr__creditsFormat;

		// Token: 0x040055BA RID: 21946
		private static readonly IntPtr NativeMethodInfoPtr_BindData_Public_Virtual_Void_OptionsAboutViewModel_0;

		// Token: 0x040055BB RID: 21947
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
