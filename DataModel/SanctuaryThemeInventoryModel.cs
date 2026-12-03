using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.UI.Themes;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D3A RID: 3386
	public class SanctuaryThemeInventoryModel : BaseDataModel<SanctuaryThemeInventoryModel>
	{
		// Token: 0x060117FC RID: 71676 RVA: 0x0046B89C File Offset: 0x00469A9C
		// Note: this type is marked as 'beforefieldinit'.
		static SanctuaryThemeInventoryModel()
		{
			Il2CppClassPointerStore<SanctuaryThemeInventoryModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "SanctuaryThemeInventoryModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SanctuaryThemeInventoryModel>.NativeClassPtr);
			SanctuaryThemeInventoryModel.NativeFieldInfoPtr__ownedThemes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SanctuaryThemeInventoryModel>.NativeClassPtr, "_ownedThemes");
			SanctuaryThemeInventoryModel.NativeMethodInfoPtr_SetThemeOwned_Public_Void_ThemeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryModel>.NativeClassPtr, 100697762);
			SanctuaryThemeInventoryModel.NativeMethodInfoPtr_SetThemeUnowned_Public_Void_ThemeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryModel>.NativeClassPtr, 100697763);
			SanctuaryThemeInventoryModel.NativeMethodInfoPtr_IsThemeOwned_Public_Boolean_ThemeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryModel>.NativeClassPtr, 100697764);
			SanctuaryThemeInventoryModel.NativeMethodInfoPtr_LoadFrom_Public_Void_SanctuaryThemeInventoryV01_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryModel>.NativeClassPtr, 100697765);
			SanctuaryThemeInventoryModel.NativeMethodInfoPtr_SaveTo_Public_Void_SanctuaryThemeInventoryV01_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryModel>.NativeClassPtr, 100697766);
			SanctuaryThemeInventoryModel.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SanctuaryThemeInventoryModel>.NativeClassPtr, 100697767);
		}

		// Token: 0x060117FD RID: 71677 RVA: 0x0046B958 File Offset: 0x00469B58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351263, RefRangeEnd = 351264, XrefRangeStart = 351259, XrefRangeEnd = 351263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetThemeOwned(ThemeDefinition themeDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(themeDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryThemeInventoryModel.NativeMethodInfoPtr_SetThemeOwned_Public_Void_ThemeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117FE RID: 71678 RVA: 0x0046B99C File Offset: 0x00469B9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351264, XrefRangeEnd = 351268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetThemeUnowned(ThemeDefinition themeDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(themeDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryThemeInventoryModel.NativeMethodInfoPtr_SetThemeUnowned_Public_Void_ThemeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117FF RID: 71679 RVA: 0x0046B9E0 File Offset: 0x00469BE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351272, RefRangeEnd = 351273, XrefRangeStart = 351268, XrefRangeEnd = 351272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsThemeOwned(ThemeDefinition themeDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(themeDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryThemeInventoryModel.NativeMethodInfoPtr_IsThemeOwned_Public_Boolean_ThemeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011800 RID: 71680 RVA: 0x0046BA30 File Offset: 0x00469C30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351288, RefRangeEnd = 351289, XrefRangeStart = 351273, XrefRangeEnd = 351288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadFrom(SanctuaryThemeInventoryV01 persistence, ILoadReferenceTranslation referenceTranslation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(referenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryThemeInventoryModel.NativeMethodInfoPtr_LoadFrom_Public_Void_SanctuaryThemeInventoryV01_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011801 RID: 71681 RVA: 0x0046BA84 File Offset: 0x00469C84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351312, RefRangeEnd = 351313, XrefRangeStart = 351289, XrefRangeEnd = 351312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveTo(SanctuaryThemeInventoryV01 persistence, ISaveReferenceTranslation referenceTranslation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(referenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryThemeInventoryModel.NativeMethodInfoPtr_SaveTo_Public_Void_SanctuaryThemeInventoryV01_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011802 RID: 71682 RVA: 0x0046BAD8 File Offset: 0x00469CD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351323, RefRangeEnd = 351324, XrefRangeStart = 351313, XrefRangeEnd = 351323, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SanctuaryThemeInventoryModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SanctuaryThemeInventoryModel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SanctuaryThemeInventoryModel.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011803 RID: 71683 RVA: 0x00095C99 File Offset: 0x00093E99
		public SanctuaryThemeInventoryModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A57 RID: 23127
		// (get) Token: 0x06011804 RID: 71684 RVA: 0x0046BB14 File Offset: 0x00469D14
		// (set) Token: 0x06011805 RID: 71685 RVA: 0x00095CA2 File Offset: 0x00093EA2
		public unsafe HashSet<ThemeDefinition> _ownedThemes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryThemeInventoryModel.NativeFieldInfoPtr__ownedThemes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<ThemeDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SanctuaryThemeInventoryModel.NativeFieldInfoPtr__ownedThemes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B5E7 RID: 46567
		private static readonly IntPtr NativeFieldInfoPtr__ownedThemes;

		// Token: 0x0400B5E8 RID: 46568
		private static readonly IntPtr NativeMethodInfoPtr_SetThemeOwned_Public_Void_ThemeDefinition_0;

		// Token: 0x0400B5E9 RID: 46569
		private static readonly IntPtr NativeMethodInfoPtr_SetThemeUnowned_Public_Void_ThemeDefinition_0;

		// Token: 0x0400B5EA RID: 46570
		private static readonly IntPtr NativeMethodInfoPtr_IsThemeOwned_Public_Boolean_ThemeDefinition_0;

		// Token: 0x0400B5EB RID: 46571
		private static readonly IntPtr NativeMethodInfoPtr_LoadFrom_Public_Void_SanctuaryThemeInventoryV01_ILoadReferenceTranslation_0;

		// Token: 0x0400B5EC RID: 46572
		private static readonly IntPtr NativeMethodInfoPtr_SaveTo_Public_Void_SanctuaryThemeInventoryV01_ISaveReferenceTranslation_0;

		// Token: 0x0400B5ED RID: 46573
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
