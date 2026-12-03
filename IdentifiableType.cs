using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.Validation;
using Il2CppMonomiPark.SlimeRancher.World;
using Il2CppMonomiPark.UnitPropertySystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Localization;

namespace Il2Cpp
{
	// Token: 0x02000098 RID: 152
	public class IdentifiableType : ScriptableObject
	{
		// Token: 0x06000E33 RID: 3635 RVA: 0x0010B048 File Offset: 0x00109248
		// Note: this type is marked as 'beforefieldinit'.
		static IdentifiableType()
		{
			Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "IdentifiableType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr);
			IdentifiableType.NativeFieldInfoPtr_IsPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "IsPlayer");
			IdentifiableType.NativeFieldInfoPtr_IsAnimal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "IsAnimal");
			IdentifiableType.NativeFieldInfoPtr_IsPlort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "IsPlort");
			IdentifiableType.NativeFieldInfoPtr_IsUnstable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "IsUnstable");
			IdentifiableType.NativeFieldInfoPtr__pediaPersistenceSuffix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "_pediaPersistenceSuffix");
			IdentifiableType.NativeFieldInfoPtr_localizedName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "localizedName");
			IdentifiableType.NativeFieldInfoPtr_IsSceneObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "IsSceneObject");
			IdentifiableType.NativeFieldInfoPtr_groupType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "groupType");
			IdentifiableType.NativeFieldInfoPtr_FashionParentOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "FashionParentOffset");
			IdentifiableType.NativeFieldInfoPtr_needsInstantiation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "needsInstantiation");
			IdentifiableType.NativeFieldInfoPtr_prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "prefab");
			IdentifiableType.NativeFieldInfoPtr_gordoSnareBaitPrefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "gordoSnareBaitPrefab");
			IdentifiableType.NativeFieldInfoPtr_icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "icon");
			IdentifiableType.NativeFieldInfoPtr__fullArt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "_fullArt");
			IdentifiableType.NativeFieldInfoPtr__requiresFullArt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "_requiresFullArt");
			IdentifiableType.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "color");
			IdentifiableType.NativeFieldInfoPtr_properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "properties");
			IdentifiableType.NativeFieldInfoPtr_defaultPropertyValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "defaultPropertyValues");
			IdentifiableType.NativeFieldInfoPtr_amountAcquiredPerVac = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "amountAcquiredPerVac");
			IdentifiableType.NativeFieldInfoPtr_debugIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "debugIcon");
			IdentifiableType.NativeFieldInfoPtr_showForZones = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "showForZones");
			IdentifiableType.NativeFieldInfoPtr_referenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "referenceId");
			IdentifiableType.NativeFieldInfoPtr_initializedHashId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "initializedHashId");
			IdentifiableType.NativeFieldInfoPtr_stableHashedId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "stableHashedId");
			IdentifiableType.NativeFieldInfoPtr_Categories = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, "Categories");
			IdentifiableType.NativeMethodInfoPtr_get_PediaPersistenceSuffix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664927);
			IdentifiableType.NativeMethodInfoPtr_set_PediaPersistenceSuffix_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664928);
			IdentifiableType.NativeMethodInfoPtr_get_LocalizedName_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664929);
			IdentifiableType.NativeMethodInfoPtr_set_LocalizedName_Public_set_Void_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664930);
			IdentifiableType.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664931);
			IdentifiableType.NativeMethodInfoPtr_get_AnalyticsName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664932);
			IdentifiableType.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664933);
			IdentifiableType.NativeMethodInfoPtr_get_Icon_Public_Virtual_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664934);
			IdentifiableType.NativeMethodInfoPtr_get_FullArtReference_Public_Virtual_Final_New_get_AssetReferenceT_1_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664935);
			IdentifiableType.NativeMethodInfoPtr_get_RequiresFullArt_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664936);
			IdentifiableType.NativeMethodInfoPtr_SetIconAndArt_Public_Virtual_Final_New_Void_Sprite_AssetReferenceT_1_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664937);
			IdentifiableType.NativeMethodInfoPtr_get_IsAvailable_Public_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664938);
			IdentifiableType.NativeMethodInfoPtr_get_StableHashedId_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664939);
			IdentifiableType.NativeMethodInfoPtr_TryGetId_Public_Static_Boolean_GameObject_byref_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664940);
			IdentifiableType.NativeMethodInfoPtr_TryGetId_Public_Static_Boolean_GameObject_byref_Identifiable_byref_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664941);
			IdentifiableType.NativeMethodInfoPtr_TryGetId_Public_Static_IdentifiableType_GameObject_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664942);
			IdentifiableType.NativeMethodInfoPtr_Validate_Public_Virtual_New_Void_IValidatableIssueReporter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664943);
			IdentifiableType.NativeMethodInfoPtr_CreateBlankAmmoMetadata_Public_AmmoMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664944);
			IdentifiableType.NativeMethodInfoPtr_get_MapDisplayName_Public_Virtual_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664945);
			IdentifiableType.NativeMethodInfoPtr_get_MapIcon_Public_Virtual_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664946);
			IdentifiableType.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr, 100664947);
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000E34 RID: 3636 RVA: 0x0010B410 File Offset: 0x00109610
		// (set) Token: 0x06000E35 RID: 3637 RVA: 0x0010B448 File Offset: 0x00109648
		public unsafe string PediaPersistenceSuffix
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_get_PediaPersistenceSuffix_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 47699, RefRangeEnd = 47708, XrefRangeStart = 47698, XrefRangeEnd = 47699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_set_PediaPersistenceSuffix_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x0010B48C File Offset: 0x0010968C
		// (set) Token: 0x06000E37 RID: 3639 RVA: 0x0010B4CC File Offset: 0x001096CC
		public unsafe LocalizedString LocalizedName
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_get_LocalizedName_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_set_LocalizedName_Public_set_Void_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x0010B510 File Offset: 0x00109710
		public unsafe virtual string ReferenceId
		{
			[CallerCount(31)]
			[CachedScanResults(RefRangeStart = 47715, RefRangeEnd = 47746, XrefRangeStart = 47708, XrefRangeEnd = 47715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x0010B548 File Offset: 0x00109748
		public unsafe string AnalyticsName
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 47747, RefRangeEnd = 47760, XrefRangeStart = 47746, XrefRangeEnd = 47747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_get_AnalyticsName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x0010B580 File Offset: 0x00109780
		public unsafe virtual LocalizedString DisplayName
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000E3B RID: 3643 RVA: 0x0010B5C0 File Offset: 0x001097C0
		public unsafe virtual Sprite Icon
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentifiableType.NativeMethodInfoPtr_get_Icon_Public_Virtual_New_get_Sprite_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000E3C RID: 3644 RVA: 0x0010B60C File Offset: 0x0010980C
		public unsafe virtual AssetReferenceT<Sprite> FullArtReference
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 46212, RefRangeEnd = 46229, XrefRangeStart = 46212, XrefRangeEnd = 46229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_get_FullArtReference_Public_Virtual_Final_New_get_AssetReferenceT_1_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AssetReferenceT<Sprite>>(intPtr3) : null;
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000E3D RID: 3645 RVA: 0x0010B64C File Offset: 0x0010984C
		public unsafe virtual bool RequiresFullArt
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_get_RequiresFullArt_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E3E RID: 3646 RVA: 0x0010B688 File Offset: 0x00109888
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 47762, RefRangeEnd = 47764, XrefRangeStart = 47760, XrefRangeEnd = 47762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetIconAndArt(Sprite newIcon, AssetReferenceT<Sprite> fullArt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(newIcon);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fullArt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_SetIconAndArt_Public_Virtual_Final_New_Void_Sprite_AssetReferenceT_1_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x0010B6DC File Offset: 0x001098DC
		public unsafe virtual bool IsAvailable
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentifiableType.NativeMethodInfoPtr_get_IsAvailable_Public_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x0010B724 File Offset: 0x00109924
		public unsafe int StableHashedId
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 47766, RefRangeEnd = 47769, XrefRangeStart = 47764, XrefRangeEnd = 47766, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_get_StableHashedId_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000E41 RID: 3649 RVA: 0x0010B760 File Offset: 0x00109960
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 47776, RefRangeEnd = 47789, XrefRangeStart = 47769, XrefRangeEnd = 47776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetId(GameObject gameObject, out IdentifiableType identType)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_TryGetId_Public_Static_Boolean_GameObject_byref_IdentifiableType_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			identType = ((intPtr4 == 0) ? null : new IdentifiableType(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000E42 RID: 3650 RVA: 0x0010B7C4 File Offset: 0x001099C4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 47796, RefRangeEnd = 47798, XrefRangeStart = 47789, XrefRangeEnd = 47796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetId(GameObject gameObject, out Identifiable ident, out IdentifiableType identType)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_TryGetId_Public_Static_Boolean_GameObject_byref_Identifiable_byref_IdentifiableType_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			ident = ((intPtr5 == 0) ? null : new Identifiable(intPtr5));
			IntPtr intPtr6 = intPtr2;
			identType = ((intPtr6 == 0) ? null : new IdentifiableType(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000E43 RID: 3651 RVA: 0x0010B84C File Offset: 0x00109A4C
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 47804, RefRangeEnd = 47816, XrefRangeStart = 47798, XrefRangeEnd = 47804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IdentifiableType TryGetId(GameObject gameObject, IdentifiableType defaultIdentType)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(defaultIdentType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_TryGetId_Public_Static_IdentifiableType_GameObject_IdentifiableType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
		}

		// Token: 0x06000E44 RID: 3652 RVA: 0x0010B8A4 File Offset: 0x00109AA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 47823, RefRangeEnd = 47825, XrefRangeStart = 47816, XrefRangeEnd = 47823, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Validate(IValidatableIssueReporter issues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(issues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentifiableType.NativeMethodInfoPtr_Validate_Public_Virtual_New_Void_IValidatableIssueReporter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E45 RID: 3653 RVA: 0x0010B8F4 File Offset: 0x00109AF4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 47826, RefRangeEnd = 47832, XrefRangeStart = 47825, XrefRangeEnd = 47826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AmmoSlot.AmmoMetadata CreateBlankAmmoMetadata()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr_CreateBlankAmmoMetadata_Public_AmmoMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new AmmoSlot.AmmoMetadata(pointer);
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x0010B92C File Offset: 0x00109B2C
		public unsafe virtual LocalizedString MapDisplayName
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentifiableType.NativeMethodInfoPtr_get_MapDisplayName_Public_Virtual_New_get_LocalizedString_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x0010B978 File Offset: 0x00109B78
		public unsafe virtual Sprite MapIcon
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 46166, RefRangeEnd = 46211, XrefRangeStart = 46166, XrefRangeEnd = 46211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IdentifiableType.NativeMethodInfoPtr_get_MapIcon_Public_Virtual_New_get_Sprite_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x06000E48 RID: 3656 RVA: 0x0010B9C4 File Offset: 0x00109BC4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 47852, RefRangeEnd = 47856, XrefRangeStart = 47832, XrefRangeEnd = 47852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableType() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableType>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableType.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E49 RID: 3657 RVA: 0x000095AE File Offset: 0x000077AE
		public IdentifiableType(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x0010BA00 File Offset: 0x00109C00
		// (set) Token: 0x06000E4B RID: 3659 RVA: 0x000095B7 File Offset: 0x000077B7
		public unsafe bool IsPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_IsPlayer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_IsPlayer)) = value;
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x0010BA28 File Offset: 0x00109C28
		// (set) Token: 0x06000E4D RID: 3661 RVA: 0x000095D2 File Offset: 0x000077D2
		public unsafe bool IsAnimal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_IsAnimal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_IsAnimal)) = value;
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x0010BA50 File Offset: 0x00109C50
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x000095ED File Offset: 0x000077ED
		public unsafe bool IsPlort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_IsPlort);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_IsPlort)) = value;
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x0010BA78 File Offset: 0x00109C78
		// (set) Token: 0x06000E51 RID: 3665 RVA: 0x00009608 File Offset: 0x00007808
		public unsafe bool IsUnstable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_IsUnstable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_IsUnstable)) = value;
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x0010BAA0 File Offset: 0x00109CA0
		// (set) Token: 0x06000E53 RID: 3667 RVA: 0x00009623 File Offset: 0x00007823
		public unsafe string _pediaPersistenceSuffix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr__pediaPersistenceSuffix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr__pediaPersistenceSuffix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x0010BAC8 File Offset: 0x00109CC8
		// (set) Token: 0x06000E55 RID: 3669 RVA: 0x00009642 File Offset: 0x00007842
		public unsafe LocalizedString localizedName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_localizedName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_localizedName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x0010BAF8 File Offset: 0x00109CF8
		// (set) Token: 0x06000E57 RID: 3671 RVA: 0x00009661 File Offset: 0x00007861
		public unsafe bool IsSceneObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_IsSceneObject);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_IsSceneObject)) = value;
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x0010BB20 File Offset: 0x00109D20
		// (set) Token: 0x06000E59 RID: 3673 RVA: 0x0000967C File Offset: 0x0000787C
		public unsafe IdentifiableTypeGroup groupType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_groupType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_groupType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x0010BB50 File Offset: 0x00109D50
		// (set) Token: 0x06000E5B RID: 3675 RVA: 0x0000969B File Offset: 0x0000789B
		public unsafe Vector3 FashionParentOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_FashionParentOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_FashionParentOffset)) = value;
			}
		}

		// Token: 0x170004C1 RID: 1217
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x0010BB78 File Offset: 0x00109D78
		// (set) Token: 0x06000E5D RID: 3677 RVA: 0x000096B6 File Offset: 0x000078B6
		public unsafe bool needsInstantiation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_needsInstantiation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_needsInstantiation)) = value;
			}
		}

		// Token: 0x170004C2 RID: 1218
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x0010BBA0 File Offset: 0x00109DA0
		// (set) Token: 0x06000E5F RID: 3679 RVA: 0x000096D1 File Offset: 0x000078D1
		public unsafe GameObject prefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_prefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_prefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C3 RID: 1219
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x0010BBD0 File Offset: 0x00109DD0
		// (set) Token: 0x06000E61 RID: 3681 RVA: 0x000096F0 File Offset: 0x000078F0
		public unsafe GameObject gordoSnareBaitPrefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_gordoSnareBaitPrefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_gordoSnareBaitPrefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x0010BC00 File Offset: 0x00109E00
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x0000970F File Offset: 0x0000790F
		public unsafe Sprite icon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_icon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_icon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x0010BC30 File Offset: 0x00109E30
		// (set) Token: 0x06000E65 RID: 3685 RVA: 0x0000972E File Offset: 0x0000792E
		public unsafe AssetReferenceT<Sprite> _fullArt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr__fullArt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AssetReferenceT<Sprite>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr__fullArt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x0010BC60 File Offset: 0x00109E60
		// (set) Token: 0x06000E67 RID: 3687 RVA: 0x0000974D File Offset: 0x0000794D
		public unsafe bool _requiresFullArt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr__requiresFullArt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr__requiresFullArt)) = value;
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x0010BC88 File Offset: 0x00109E88
		// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00009768 File Offset: 0x00007968
		public unsafe Color color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_color)) = value;
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x0010BCB0 File Offset: 0x00109EB0
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x00009783 File Offset: 0x00007983
		public unsafe PropertySet properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertySet>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x0010BCE0 File Offset: 0x00109EE0
		// (set) Token: 0x06000E6D RID: 3693 RVA: 0x000097A2 File Offset: 0x000079A2
		public unsafe List<PropertyDefinition.PropertyDefaultOverride> defaultPropertyValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_defaultPropertyValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PropertyDefinition.PropertyDefaultOverride>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_defaultPropertyValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x0010BD10 File Offset: 0x00109F10
		// (set) Token: 0x06000E6F RID: 3695 RVA: 0x000097C1 File Offset: 0x000079C1
		public unsafe int amountAcquiredPerVac
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_amountAcquiredPerVac);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_amountAcquiredPerVac)) = value;
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x0010BD38 File Offset: 0x00109F38
		// (set) Token: 0x06000E71 RID: 3697 RVA: 0x000097DC File Offset: 0x000079DC
		public unsafe Sprite debugIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_debugIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_debugIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x0010BD68 File Offset: 0x00109F68
		// (set) Token: 0x06000E73 RID: 3699 RVA: 0x000097FB File Offset: 0x000079FB
		public unsafe Il2CppReferenceArray<ZoneDefinition> showForZones
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_showForZones);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ZoneDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_showForZones), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x0010BD98 File Offset: 0x00109F98
		// (set) Token: 0x06000E75 RID: 3701 RVA: 0x0000981A File Offset: 0x00007A1A
		public unsafe string referenceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_referenceId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_referenceId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x0010BDC0 File Offset: 0x00109FC0
		// (set) Token: 0x06000E77 RID: 3703 RVA: 0x00009839 File Offset: 0x00007A39
		public unsafe bool initializedHashId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_initializedHashId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_initializedHashId)) = value;
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x0010BDE8 File Offset: 0x00109FE8
		// (set) Token: 0x06000E79 RID: 3705 RVA: 0x00009854 File Offset: 0x00007A54
		public unsafe int stableHashedId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_stableHashedId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_stableHashedId)) = value;
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x0010BE10 File Offset: 0x0010A010
		// (set) Token: 0x06000E7B RID: 3707 RVA: 0x0000986F File Offset: 0x00007A6F
		public unsafe List<IdentifiableCategory> Categories
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_Categories);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableCategory>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IdentifiableType.NativeFieldInfoPtr_Categories), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008F6 RID: 2294
		private static readonly IntPtr NativeFieldInfoPtr_IsPlayer;

		// Token: 0x040008F7 RID: 2295
		private static readonly IntPtr NativeFieldInfoPtr_IsAnimal;

		// Token: 0x040008F8 RID: 2296
		private static readonly IntPtr NativeFieldInfoPtr_IsPlort;

		// Token: 0x040008F9 RID: 2297
		private static readonly IntPtr NativeFieldInfoPtr_IsUnstable;

		// Token: 0x040008FA RID: 2298
		private static readonly IntPtr NativeFieldInfoPtr__pediaPersistenceSuffix;

		// Token: 0x040008FB RID: 2299
		private static readonly IntPtr NativeFieldInfoPtr_localizedName;

		// Token: 0x040008FC RID: 2300
		private static readonly IntPtr NativeFieldInfoPtr_IsSceneObject;

		// Token: 0x040008FD RID: 2301
		private static readonly IntPtr NativeFieldInfoPtr_groupType;

		// Token: 0x040008FE RID: 2302
		private static readonly IntPtr NativeFieldInfoPtr_FashionParentOffset;

		// Token: 0x040008FF RID: 2303
		private static readonly IntPtr NativeFieldInfoPtr_needsInstantiation;

		// Token: 0x04000900 RID: 2304
		private static readonly IntPtr NativeFieldInfoPtr_prefab;

		// Token: 0x04000901 RID: 2305
		private static readonly IntPtr NativeFieldInfoPtr_gordoSnareBaitPrefab;

		// Token: 0x04000902 RID: 2306
		private static readonly IntPtr NativeFieldInfoPtr_icon;

		// Token: 0x04000903 RID: 2307
		private static readonly IntPtr NativeFieldInfoPtr__fullArt;

		// Token: 0x04000904 RID: 2308
		private static readonly IntPtr NativeFieldInfoPtr__requiresFullArt;

		// Token: 0x04000905 RID: 2309
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x04000906 RID: 2310
		private static readonly IntPtr NativeFieldInfoPtr_properties;

		// Token: 0x04000907 RID: 2311
		private static readonly IntPtr NativeFieldInfoPtr_defaultPropertyValues;

		// Token: 0x04000908 RID: 2312
		private static readonly IntPtr NativeFieldInfoPtr_amountAcquiredPerVac;

		// Token: 0x04000909 RID: 2313
		private static readonly IntPtr NativeFieldInfoPtr_debugIcon;

		// Token: 0x0400090A RID: 2314
		private static readonly IntPtr NativeFieldInfoPtr_showForZones;

		// Token: 0x0400090B RID: 2315
		private static readonly IntPtr NativeFieldInfoPtr_referenceId;

		// Token: 0x0400090C RID: 2316
		private static readonly IntPtr NativeFieldInfoPtr_initializedHashId;

		// Token: 0x0400090D RID: 2317
		private static readonly IntPtr NativeFieldInfoPtr_stableHashedId;

		// Token: 0x0400090E RID: 2318
		private static readonly IntPtr NativeFieldInfoPtr_Categories;

		// Token: 0x0400090F RID: 2319
		private static readonly IntPtr NativeMethodInfoPtr_get_PediaPersistenceSuffix_Public_get_String_0;

		// Token: 0x04000910 RID: 2320
		private static readonly IntPtr NativeMethodInfoPtr_set_PediaPersistenceSuffix_Public_set_Void_String_0;

		// Token: 0x04000911 RID: 2321
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalizedName_Public_get_LocalizedString_0;

		// Token: 0x04000912 RID: 2322
		private static readonly IntPtr NativeMethodInfoPtr_set_LocalizedName_Public_set_Void_LocalizedString_0;

		// Token: 0x04000913 RID: 2323
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04000914 RID: 2324
		private static readonly IntPtr NativeMethodInfoPtr_get_AnalyticsName_Public_get_String_0;

		// Token: 0x04000915 RID: 2325
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x04000916 RID: 2326
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_Virtual_New_get_Sprite_0;

		// Token: 0x04000917 RID: 2327
		private static readonly IntPtr NativeMethodInfoPtr_get_FullArtReference_Public_Virtual_Final_New_get_AssetReferenceT_1_Sprite_0;

		// Token: 0x04000918 RID: 2328
		private static readonly IntPtr NativeMethodInfoPtr_get_RequiresFullArt_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x04000919 RID: 2329
		private static readonly IntPtr NativeMethodInfoPtr_SetIconAndArt_Public_Virtual_Final_New_Void_Sprite_AssetReferenceT_1_Sprite_0;

		// Token: 0x0400091A RID: 2330
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAvailable_Public_Virtual_New_get_Boolean_0;

		// Token: 0x0400091B RID: 2331
		private static readonly IntPtr NativeMethodInfoPtr_get_StableHashedId_Public_get_Int32_0;

		// Token: 0x0400091C RID: 2332
		private static readonly IntPtr NativeMethodInfoPtr_TryGetId_Public_Static_Boolean_GameObject_byref_IdentifiableType_0;

		// Token: 0x0400091D RID: 2333
		private static readonly IntPtr NativeMethodInfoPtr_TryGetId_Public_Static_Boolean_GameObject_byref_Identifiable_byref_IdentifiableType_0;

		// Token: 0x0400091E RID: 2334
		private static readonly IntPtr NativeMethodInfoPtr_TryGetId_Public_Static_IdentifiableType_GameObject_IdentifiableType_0;

		// Token: 0x0400091F RID: 2335
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Public_Virtual_New_Void_IValidatableIssueReporter_0;

		// Token: 0x04000920 RID: 2336
		private static readonly IntPtr NativeMethodInfoPtr_CreateBlankAmmoMetadata_Public_AmmoMetadata_0;

		// Token: 0x04000921 RID: 2337
		private static readonly IntPtr NativeMethodInfoPtr_get_MapDisplayName_Public_Virtual_New_get_LocalizedString_0;

		// Token: 0x04000922 RID: 2338
		private static readonly IntPtr NativeMethodInfoPtr_get_MapIcon_Public_Virtual_New_get_Sprite_0;

		// Token: 0x04000923 RID: 2339
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
