using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Options;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B34 RID: 2868
	public class OptionsAboutCategory : ScriptableObject
	{
		// Token: 0x0600EB6D RID: 60269 RVA: 0x003D6130 File Offset: 0x003D4330
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsAboutCategory()
		{
			Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "OptionsAboutCategory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr);
			OptionsAboutCategory.NativeFieldInfoPtr__title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr, "_title");
			OptionsAboutCategory.NativeFieldInfoPtr__icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr, "_icon");
			OptionsAboutCategory.NativeFieldInfoPtr__optionsAboutViewModel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr, "_optionsAboutViewModel");
			OptionsAboutCategory.NativeMethodInfoPtr_get_Title_Public_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr, 100692300);
			OptionsAboutCategory.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr, 100692301);
			OptionsAboutCategory.NativeMethodInfoPtr_CheckIsActive_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr, 100692302);
			OptionsAboutCategory.NativeMethodInfoPtr_get_OptionsAboutViewModel_Public_get_OptionsAboutViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr, 100692303);
			OptionsAboutCategory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr, 100692304);
		}

		// Token: 0x17004BC6 RID: 19398
		// (get) Token: 0x0600EB6E RID: 60270 RVA: 0x003D6200 File Offset: 0x003D4400
		public unsafe virtual LocalizedString Title
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutCategory.NativeMethodInfoPtr_get_Title_Public_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17004BC7 RID: 19399
		// (get) Token: 0x0600EB6F RID: 60271 RVA: 0x003D6240 File Offset: 0x003D4440
		public unsafe virtual Sprite Icon
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutCategory.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x0600EB70 RID: 60272 RVA: 0x003D6280 File Offset: 0x003D4480
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CheckIsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutCategory.NativeMethodInfoPtr_CheckIsActive_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17004BC8 RID: 19400
		// (get) Token: 0x0600EB71 RID: 60273 RVA: 0x003D62BC File Offset: 0x003D44BC
		public unsafe OptionsAboutViewModel OptionsAboutViewModel
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutCategory.NativeMethodInfoPtr_get_OptionsAboutViewModel_Public_get_OptionsAboutViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsAboutViewModel>(intPtr3) : null;
			}
		}

		// Token: 0x0600EB72 RID: 60274 RVA: 0x003D62FC File Offset: 0x003D44FC
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsAboutCategory() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsAboutCategory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutCategory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EB73 RID: 60275 RVA: 0x0007EAF6 File Offset: 0x0007CCF6
		public OptionsAboutCategory(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BC3 RID: 19395
		// (get) Token: 0x0600EB74 RID: 60276 RVA: 0x003D6338 File Offset: 0x003D4538
		// (set) Token: 0x0600EB75 RID: 60277 RVA: 0x0007EAFF File Offset: 0x0007CCFF
		public unsafe LocalizedString _title
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutCategory.NativeFieldInfoPtr__title);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutCategory.NativeFieldInfoPtr__title), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BC4 RID: 19396
		// (get) Token: 0x0600EB76 RID: 60278 RVA: 0x003D6368 File Offset: 0x003D4568
		// (set) Token: 0x0600EB77 RID: 60279 RVA: 0x0007EB1E File Offset: 0x0007CD1E
		public unsafe Sprite _icon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutCategory.NativeFieldInfoPtr__icon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutCategory.NativeFieldInfoPtr__icon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BC5 RID: 19397
		// (get) Token: 0x0600EB78 RID: 60280 RVA: 0x003D6398 File Offset: 0x003D4598
		// (set) Token: 0x0600EB79 RID: 60281 RVA: 0x0007EB3D File Offset: 0x0007CD3D
		public unsafe OptionsAboutViewModel _optionsAboutViewModel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutCategory.NativeFieldInfoPtr__optionsAboutViewModel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsAboutViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutCategory.NativeFieldInfoPtr__optionsAboutViewModel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040098D2 RID: 39122
		private static readonly IntPtr NativeFieldInfoPtr__title;

		// Token: 0x040098D3 RID: 39123
		private static readonly IntPtr NativeFieldInfoPtr__icon;

		// Token: 0x040098D4 RID: 39124
		private static readonly IntPtr NativeFieldInfoPtr__optionsAboutViewModel;

		// Token: 0x040098D5 RID: 39125
		private static readonly IntPtr NativeMethodInfoPtr_get_Title_Public_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x040098D6 RID: 39126
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0;

		// Token: 0x040098D7 RID: 39127
		private static readonly IntPtr NativeMethodInfoPtr_CheckIsActive_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x040098D8 RID: 39128
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionsAboutViewModel_Public_get_OptionsAboutViewModel_0;

		// Token: 0x040098D9 RID: 39129
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
