using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Options.Conditions;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B38 RID: 2872
	public class OptionsItemCategory : ListAsset<OptionsItemDefinition>
	{
		// Token: 0x0600EBBF RID: 60351 RVA: 0x003D72B0 File Offset: 0x003D54B0
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsItemCategory()
		{
			Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "OptionsItemCategory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr);
			OptionsItemCategory.NativeFieldInfoPtr__title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr, "_title");
			OptionsItemCategory.NativeFieldInfoPtr__icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr, "_icon");
			OptionsItemCategory.NativeFieldInfoPtr__showRebindButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr, "_showRebindButton");
			OptionsItemCategory.NativeFieldInfoPtr__activeCondition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr, "_activeCondition");
			OptionsItemCategory.NativeMethodInfoPtr_get_Title_Public_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr, 100692345);
			OptionsItemCategory.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr, 100692346);
			OptionsItemCategory.NativeMethodInfoPtr_get_ShowRebindButton_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr, 100692347);
			OptionsItemCategory.NativeMethodInfoPtr_CheckIsActive_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr, 100692348);
			OptionsItemCategory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr, 100692349);
		}

		// Token: 0x17004BDE RID: 19422
		// (get) Token: 0x0600EBC0 RID: 60352 RVA: 0x003D7394 File Offset: 0x003D5594
		public unsafe virtual LocalizedString Title
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemCategory.NativeMethodInfoPtr_get_Title_Public_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17004BDF RID: 19423
		// (get) Token: 0x0600EBC1 RID: 60353 RVA: 0x003D73D4 File Offset: 0x003D55D4
		public unsafe virtual Sprite Icon
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemCategory.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x17004BE0 RID: 19424
		// (get) Token: 0x0600EBC2 RID: 60354 RVA: 0x003D7414 File Offset: 0x003D5614
		public unsafe bool ShowRebindButton
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemCategory.NativeMethodInfoPtr_get_ShowRebindButton_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600EBC3 RID: 60355 RVA: 0x003D7450 File Offset: 0x003D5650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305001, XrefRangeEnd = 305005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool CheckIsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemCategory.NativeMethodInfoPtr_CheckIsActive_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600EBC4 RID: 60356 RVA: 0x003D748C File Offset: 0x003D568C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305005, XrefRangeEnd = 305008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsItemCategory() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsItemCategory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemCategory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EBC5 RID: 60357 RVA: 0x0007ED57 File Offset: 0x0007CF57
		public OptionsItemCategory(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BDA RID: 19418
		// (get) Token: 0x0600EBC6 RID: 60358 RVA: 0x003D74C8 File Offset: 0x003D56C8
		// (set) Token: 0x0600EBC7 RID: 60359 RVA: 0x0007ED60 File Offset: 0x0007CF60
		public unsafe LocalizedString _title
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemCategory.NativeFieldInfoPtr__title);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemCategory.NativeFieldInfoPtr__title), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BDB RID: 19419
		// (get) Token: 0x0600EBC8 RID: 60360 RVA: 0x003D74F8 File Offset: 0x003D56F8
		// (set) Token: 0x0600EBC9 RID: 60361 RVA: 0x0007ED7F File Offset: 0x0007CF7F
		public unsafe Sprite _icon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemCategory.NativeFieldInfoPtr__icon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemCategory.NativeFieldInfoPtr__icon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BDC RID: 19420
		// (get) Token: 0x0600EBCA RID: 60362 RVA: 0x003D7528 File Offset: 0x003D5728
		// (set) Token: 0x0600EBCB RID: 60363 RVA: 0x0007ED9E File Offset: 0x0007CF9E
		public unsafe bool _showRebindButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemCategory.NativeFieldInfoPtr__showRebindButton);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemCategory.NativeFieldInfoPtr__showRebindButton)) = value;
			}
		}

		// Token: 0x17004BDD RID: 19421
		// (get) Token: 0x0600EBCC RID: 60364 RVA: 0x003D7550 File Offset: 0x003D5750
		// (set) Token: 0x0600EBCD RID: 60365 RVA: 0x0007EDB9 File Offset: 0x0007CFB9
		public unsafe OptionConditionAsset _activeCondition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemCategory.NativeFieldInfoPtr__activeCondition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionConditionAsset>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemCategory.NativeFieldInfoPtr__activeCondition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009909 RID: 39177
		private static readonly IntPtr NativeFieldInfoPtr__title;

		// Token: 0x0400990A RID: 39178
		private static readonly IntPtr NativeFieldInfoPtr__icon;

		// Token: 0x0400990B RID: 39179
		private static readonly IntPtr NativeFieldInfoPtr__showRebindButton;

		// Token: 0x0400990C RID: 39180
		private static readonly IntPtr NativeFieldInfoPtr__activeCondition;

		// Token: 0x0400990D RID: 39181
		private static readonly IntPtr NativeMethodInfoPtr_get_Title_Public_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x0400990E RID: 39182
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0;

		// Token: 0x0400990F RID: 39183
		private static readonly IntPtr NativeMethodInfoPtr_get_ShowRebindButton_Public_get_Boolean_0;

		// Token: 0x04009910 RID: 39184
		private static readonly IntPtr NativeMethodInfoPtr_CheckIsActive_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04009911 RID: 39185
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
