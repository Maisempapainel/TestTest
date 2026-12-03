using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Options
{
	// Token: 0x02000669 RID: 1641
	public class OptionsAboutViewModel : ScriptableObject
	{
		// Token: 0x0600849D RID: 33949 RVA: 0x00283E50 File Offset: 0x00282050
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsAboutViewModel()
		{
			Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Options", "OptionsAboutViewModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr);
			OptionsAboutViewModel.NativeFieldInfoPtr__copyrightString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, "_copyrightString");
			OptionsAboutViewModel.NativeFieldInfoPtr__middlewareString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, "_middlewareString");
			OptionsAboutViewModel.NativeFieldInfoPtr__linkString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, "_linkString");
			OptionsAboutViewModel.NativeFieldInfoPtr__rightPanelString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, "_rightPanelString");
			OptionsAboutViewModel.NativeFieldInfoPtr__logoImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, "_logoImage");
			OptionsAboutViewModel.NativeMethodInfoPtr_get_LogoImage_Public_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, 100679545);
			OptionsAboutViewModel.NativeMethodInfoPtr_get_MiddlewareString_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, 100679546);
			OptionsAboutViewModel.NativeMethodInfoPtr_get_CreditsString_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, 100679547);
			OptionsAboutViewModel.NativeMethodInfoPtr_get_LinkString_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, 100679548);
			OptionsAboutViewModel.NativeMethodInfoPtr_get_CopyrightString_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, 100679549);
			OptionsAboutViewModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr, 100679550);
		}

		// Token: 0x17002A21 RID: 10785
		// (get) Token: 0x0600849E RID: 33950 RVA: 0x00283F5C File Offset: 0x0028215C
		public unsafe Sprite LogoImage
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutViewModel.NativeMethodInfoPtr_get_LogoImage_Public_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x17002A22 RID: 10786
		// (get) Token: 0x0600849F RID: 33951 RVA: 0x00283F9C File Offset: 0x0028219C
		public unsafe LocalizedString MiddlewareString
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutViewModel.NativeMethodInfoPtr_get_MiddlewareString_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17002A23 RID: 10787
		// (get) Token: 0x060084A0 RID: 33952 RVA: 0x00283FDC File Offset: 0x002821DC
		public unsafe LocalizedString CreditsString
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutViewModel.NativeMethodInfoPtr_get_CreditsString_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17002A24 RID: 10788
		// (get) Token: 0x060084A1 RID: 33953 RVA: 0x0028401C File Offset: 0x0028221C
		public unsafe LocalizedString LinkString
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutViewModel.NativeMethodInfoPtr_get_LinkString_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17002A25 RID: 10789
		// (get) Token: 0x060084A2 RID: 33954 RVA: 0x0028405C File Offset: 0x0028225C
		public unsafe LocalizedString CopyrightString
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutViewModel.NativeMethodInfoPtr_get_CopyrightString_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x060084A3 RID: 33955 RVA: 0x0028409C File Offset: 0x0028229C
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsAboutViewModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsAboutViewModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsAboutViewModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060084A4 RID: 33956 RVA: 0x000481EC File Offset: 0x000463EC
		public OptionsAboutViewModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17002A1C RID: 10780
		// (get) Token: 0x060084A5 RID: 33957 RVA: 0x002840D8 File Offset: 0x002822D8
		// (set) Token: 0x060084A6 RID: 33958 RVA: 0x000481F5 File Offset: 0x000463F5
		public unsafe LocalizedString _copyrightString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutViewModel.NativeFieldInfoPtr__copyrightString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutViewModel.NativeFieldInfoPtr__copyrightString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A1D RID: 10781
		// (get) Token: 0x060084A7 RID: 33959 RVA: 0x00284108 File Offset: 0x00282308
		// (set) Token: 0x060084A8 RID: 33960 RVA: 0x00048214 File Offset: 0x00046414
		public unsafe LocalizedString _middlewareString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutViewModel.NativeFieldInfoPtr__middlewareString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutViewModel.NativeFieldInfoPtr__middlewareString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A1E RID: 10782
		// (get) Token: 0x060084A9 RID: 33961 RVA: 0x00284138 File Offset: 0x00282338
		// (set) Token: 0x060084AA RID: 33962 RVA: 0x00048233 File Offset: 0x00046433
		public unsafe LocalizedString _linkString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutViewModel.NativeFieldInfoPtr__linkString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutViewModel.NativeFieldInfoPtr__linkString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A1F RID: 10783
		// (get) Token: 0x060084AB RID: 33963 RVA: 0x00284168 File Offset: 0x00282368
		// (set) Token: 0x060084AC RID: 33964 RVA: 0x00048252 File Offset: 0x00046452
		public unsafe LocalizedString _rightPanelString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutViewModel.NativeFieldInfoPtr__rightPanelString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutViewModel.NativeFieldInfoPtr__rightPanelString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17002A20 RID: 10784
		// (get) Token: 0x060084AD RID: 33965 RVA: 0x00284198 File Offset: 0x00282398
		// (set) Token: 0x060084AE RID: 33966 RVA: 0x00048271 File Offset: 0x00046471
		public unsafe Sprite _logoImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutViewModel.NativeFieldInfoPtr__logoImage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsAboutViewModel.NativeFieldInfoPtr__logoImage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040055BC RID: 21948
		private static readonly IntPtr NativeFieldInfoPtr__copyrightString;

		// Token: 0x040055BD RID: 21949
		private static readonly IntPtr NativeFieldInfoPtr__middlewareString;

		// Token: 0x040055BE RID: 21950
		private static readonly IntPtr NativeFieldInfoPtr__linkString;

		// Token: 0x040055BF RID: 21951
		private static readonly IntPtr NativeFieldInfoPtr__rightPanelString;

		// Token: 0x040055C0 RID: 21952
		private static readonly IntPtr NativeFieldInfoPtr__logoImage;

		// Token: 0x040055C1 RID: 21953
		private static readonly IntPtr NativeMethodInfoPtr_get_LogoImage_Public_get_Sprite_0;

		// Token: 0x040055C2 RID: 21954
		private static readonly IntPtr NativeMethodInfoPtr_get_MiddlewareString_Public_get_LocalizedString_0;

		// Token: 0x040055C3 RID: 21955
		private static readonly IntPtr NativeMethodInfoPtr_get_CreditsString_Public_get_LocalizedString_0;

		// Token: 0x040055C4 RID: 21956
		private static readonly IntPtr NativeMethodInfoPtr_get_LinkString_Public_get_LocalizedString_0;

		// Token: 0x040055C5 RID: 21957
		private static readonly IntPtr NativeMethodInfoPtr_get_CopyrightString_Public_get_LocalizedString_0;

		// Token: 0x040055C6 RID: 21958
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
