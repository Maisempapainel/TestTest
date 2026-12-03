using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppMonomiPark.SlimeRancher.Util;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A4B RID: 2635
	public class Palette : ScriptableObjectWithGuid
	{
		// Token: 0x0600D684 RID: 54916 RVA: 0x0039393C File Offset: 0x00391B3C
		// Note: this type is marked as 'beforefieldinit'.
		static Palette()
		{
			Il2CppClassPointerStore<Palette>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "Palette");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Palette>.NativeClassPtr);
			Palette.NativeFieldInfoPtr__pediaEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Palette>.NativeClassPtr, "_pediaEntry");
			Palette.NativeMethodInfoPtr_get_PediaEntry_Public_get_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Palette>.NativeClassPtr, 100689126);
			Palette.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Palette>.NativeClassPtr, 100689127);
			Palette.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Palette>.NativeClassPtr, 100689128);
			Palette.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Palette>.NativeClassPtr, 100689129);
			Palette.NativeMethodInfoPtr_get_Description_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Palette>.NativeClassPtr, 100689130);
			Palette.NativeMethodInfoPtr_get_FullArtReference_Public_Virtual_Final_New_get_AssetReferenceT_1_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Palette>.NativeClassPtr, 100689131);
			Palette.NativeMethodInfoPtr_get_RequiresFullArt_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Palette>.NativeClassPtr, 100689132);
			Palette.NativeMethodInfoPtr_SetIconAndArt_Public_Virtual_Final_New_Void_Sprite_AssetReferenceT_1_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Palette>.NativeClassPtr, 100689133);
			Palette.NativeMethodInfoPtr_GetArtAndIconSource_Public_Virtual_Final_New_IFullArtAndIconSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Palette>.NativeClassPtr, 100689134);
			Palette.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Palette>.NativeClassPtr, 100689135);
		}

		// Token: 0x170043F2 RID: 17394
		// (get) Token: 0x0600D685 RID: 54917 RVA: 0x00393A48 File Offset: 0x00391C48
		public unsafe PediaEntry PediaEntry
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Palette.NativeMethodInfoPtr_get_PediaEntry_Public_get_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PediaEntry>(intPtr3) : null;
			}
		}

		// Token: 0x170043F3 RID: 17395
		// (get) Token: 0x0600D686 RID: 54918 RVA: 0x00393A88 File Offset: 0x00391C88
		public unsafe override string ReferenceId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258526, XrefRangeEnd = 258529, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Palette.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170043F4 RID: 17396
		// (get) Token: 0x0600D687 RID: 54919 RVA: 0x00393ACC File Offset: 0x00391CCC
		public unsafe virtual Sprite Icon
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 258533, RefRangeEnd = 258535, XrefRangeStart = 258529, XrefRangeEnd = 258533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Palette.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x170043F5 RID: 17397
		// (get) Token: 0x0600D688 RID: 54920 RVA: 0x00393B0C File Offset: 0x00391D0C
		public unsafe virtual LocalizedString DisplayName
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 258539, RefRangeEnd = 258541, XrefRangeStart = 258535, XrefRangeEnd = 258539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Palette.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x170043F6 RID: 17398
		// (get) Token: 0x0600D689 RID: 54921 RVA: 0x00393B4C File Offset: 0x00391D4C
		public unsafe LocalizedString Description
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258541, XrefRangeEnd = 258545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Palette.NativeMethodInfoPtr_get_Description_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x170043F7 RID: 17399
		// (get) Token: 0x0600D68A RID: 54922 RVA: 0x00393B8C File Offset: 0x00391D8C
		public unsafe virtual AssetReferenceT<Sprite> FullArtReference
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258545, XrefRangeEnd = 258549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Palette.NativeMethodInfoPtr_get_FullArtReference_Public_Virtual_Final_New_get_AssetReferenceT_1_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssetReferenceT<Sprite>>(intPtr3) : null;
			}
		}

		// Token: 0x170043F8 RID: 17400
		// (get) Token: 0x0600D68B RID: 54923 RVA: 0x00393BCC File Offset: 0x00391DCC
		public unsafe virtual bool RequiresFullArt
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258549, XrefRangeEnd = 258553, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Palette.NativeMethodInfoPtr_get_RequiresFullArt_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D68C RID: 54924 RVA: 0x00393C08 File Offset: 0x00391E08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 258553, XrefRangeEnd = 258557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetIconAndArt(Sprite icon, AssetReferenceT<Sprite> fullArt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(icon);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fullArt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Palette.NativeMethodInfoPtr_SetIconAndArt_Public_Virtual_Final_New_Void_Sprite_AssetReferenceT_1_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D68D RID: 54925 RVA: 0x00393C5C File Offset: 0x00391E5C
		[CallerCount(731)]
		[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IFullArtAndIconSource GetArtAndIconSource()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Palette.NativeMethodInfoPtr_GetArtAndIconSource_Public_Virtual_Final_New_IFullArtAndIconSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFullArtAndIconSource>(intPtr3) : null;
		}

		// Token: 0x0600D68E RID: 54926 RVA: 0x00393C9C File Offset: 0x00391E9C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 39376, RefRangeEnd = 39380, XrefRangeStart = 39376, XrefRangeEnd = 39380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Palette() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Palette>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Palette.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D68F RID: 54927 RVA: 0x00072944 File Offset: 0x00070B44
		public Palette(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170043F1 RID: 17393
		// (get) Token: 0x0600D690 RID: 54928 RVA: 0x00393CD8 File Offset: 0x00391ED8
		// (set) Token: 0x0600D691 RID: 54929 RVA: 0x0007294D File Offset: 0x00070B4D
		public unsafe PediaEntry _pediaEntry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Palette.NativeFieldInfoPtr__pediaEntry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Palette.NativeFieldInfoPtr__pediaEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008BDF RID: 35807
		private static readonly IntPtr NativeFieldInfoPtr__pediaEntry;

		// Token: 0x04008BE0 RID: 35808
		private static readonly IntPtr NativeMethodInfoPtr_get_PediaEntry_Public_get_PediaEntry_0;

		// Token: 0x04008BE1 RID: 35809
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_get_String_0;

		// Token: 0x04008BE2 RID: 35810
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0;

		// Token: 0x04008BE3 RID: 35811
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x04008BE4 RID: 35812
		private static readonly IntPtr NativeMethodInfoPtr_get_Description_Public_get_LocalizedString_0;

		// Token: 0x04008BE5 RID: 35813
		private static readonly IntPtr NativeMethodInfoPtr_get_FullArtReference_Public_Virtual_Final_New_get_AssetReferenceT_1_Sprite_0;

		// Token: 0x04008BE6 RID: 35814
		private static readonly IntPtr NativeMethodInfoPtr_get_RequiresFullArt_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04008BE7 RID: 35815
		private static readonly IntPtr NativeMethodInfoPtr_SetIconAndArt_Public_Virtual_Final_New_Void_Sprite_AssetReferenceT_1_Sprite_0;

		// Token: 0x04008BE8 RID: 35816
		private static readonly IntPtr NativeMethodInfoPtr_GetArtAndIconSource_Public_Virtual_Final_New_IFullArtAndIconSource_0;

		// Token: 0x04008BE9 RID: 35817
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
