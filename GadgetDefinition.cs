using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppMonomiPark.SlimeRancher.Validation;
using Il2CppSystem.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2Cpp
{
	// Token: 0x0200021F RID: 543
	public class GadgetDefinition : IdentifiableType
	{
		// Token: 0x0600326A RID: 12906 RVA: 0x0017AE1C File Offset: 0x0017901C
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetDefinition()
		{
			Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GadgetDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr);
			GadgetDefinition.NativeFieldInfoPtr__pediaLink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "_pediaLink");
			GadgetDefinition.NativeFieldInfoPtr_BlueprintCost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "BlueprintCost");
			GadgetDefinition.NativeFieldInfoPtr_CraftingCosts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "CraftingCosts");
			GadgetDefinition.NativeFieldInfoPtr__localizedDescription = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "_localizedDescription");
			GadgetDefinition.NativeFieldInfoPtr_BuyCountLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "BuyCountLimit");
			GadgetDefinition.NativeFieldInfoPtr_CountLimit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "CountLimit");
			GadgetDefinition.NativeFieldInfoPtr_CountOtherDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "CountOtherDefinitions");
			GadgetDefinition.NativeFieldInfoPtr_DestroyOnRemoval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "DestroyOnRemoval");
			GadgetDefinition.NativeFieldInfoPtr_BuyInPairs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "BuyInPairs");
			GadgetDefinition.NativeFieldInfoPtr_DisplayOnMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "DisplayOnMap");
			GadgetDefinition.NativeFieldInfoPtr__optionalMapIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "_optionalMapIcon");
			GadgetDefinition.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "Type");
			GadgetDefinition.NativeFieldInfoPtr_VariantOf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "VariantOf");
			GadgetDefinition.NativeFieldInfoPtr_VariantGradiantFirstColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "VariantGradiantFirstColor");
			GadgetDefinition.NativeFieldInfoPtr_VariantGradiantSecondColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "VariantGradiantSecondColor");
			GadgetDefinition.NativeFieldInfoPtr_VariantMaterialOverride = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "VariantMaterialOverride");
			GadgetDefinition.NativeFieldInfoPtr_LinkedDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "LinkedDefinition");
			GadgetDefinition.NativeFieldInfoPtr_IsSecondary = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "IsSecondary");
			GadgetDefinition.NativeFieldInfoPtr_LinkedGadgetRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "LinkedGadgetRange");
			GadgetDefinition.NativeFieldInfoPtr__hasRanchOrRangeMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "_hasRanchOrRangeMode");
			GadgetDefinition.NativeFieldInfoPtr_RanchLocalizedName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "RanchLocalizedName");
			GadgetDefinition.NativeFieldInfoPtr_RangeLocalizedName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "RangeLocalizedName");
			GadgetDefinition.NativeFieldInfoPtr__isBait = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "_isBait");
			GadgetDefinition.NativeFieldInfoPtr_BaitGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "BaitGroup");
			GadgetDefinition.NativeFieldInfoPtr_GordoTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "GordoTypeGroup");
			GadgetDefinition.NativeFieldInfoPtr_DefaultGordoType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "DefaultGordoType");
			GadgetDefinition.NativeFieldInfoPtr_AdditionalDefaultGordoTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "AdditionalDefaultGordoTypes");
			GadgetDefinition.NativeFieldInfoPtr_GordosUnlockedBySlime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "GordosUnlockedBySlime");
			GadgetDefinition.NativeFieldInfoPtr_FavoredFoodSnareWeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "FavoredFoodSnareWeight");
			GadgetDefinition.NativeFieldInfoPtr_FoodTypeSnareWeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "FoodTypeSnareWeight");
			GadgetDefinition.NativeFieldInfoPtr_DefaultGordoWeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "DefaultGordoWeight");
			GadgetDefinition.NativeFieldInfoPtr_PrismaDetectorForecastHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "PrismaDetectorForecastHours");
			GadgetDefinition.NativeFieldInfoPtr_PrismaDetectorPriorityList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "PrismaDetectorPriorityList");
			GadgetDefinition.NativeFieldInfoPtr_InvalidPlacementWarning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "InvalidPlacementWarning");
			GadgetDefinition.NativeFieldInfoPtr_InvalidPlacementButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "InvalidPlacementButton");
			GadgetDefinition.NativeFieldInfoPtr_LimitReachedWarning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "LimitReachedWarning");
			GadgetDefinition.NativeFieldInfoPtr_LimitReachedButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, "LimitReachedButton");
			GadgetDefinition.NativeMethodInfoPtr_IsLinkedType_Public_Static_Boolean_Types_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668832);
			GadgetDefinition.NativeMethodInfoPtr_get_BaseGadget_Public_get_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668833);
			GadgetDefinition.NativeMethodInfoPtr_get_IsVariant_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668834);
			GadgetDefinition.NativeMethodInfoPtr_get_HasRanchOrRangeMode_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668835);
			GadgetDefinition.NativeMethodInfoPtr_get_IsBait_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668836);
			GadgetDefinition.NativeMethodInfoPtr_get_PrismaDetectorForecastSeconds_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668837);
			GadgetDefinition.NativeMethodInfoPtr_get_PediaEntry_Public_get_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668838);
			GadgetDefinition.NativeMethodInfoPtr_get_Icon_Public_Virtual_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668839);
			GadgetDefinition.NativeMethodInfoPtr_get_LocalizedDescription_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668840);
			GadgetDefinition.NativeMethodInfoPtr_GetGadgetsToCountIds_Public_List_1_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668841);
			GadgetDefinition.NativeMethodInfoPtr_SameBaseGadget_Public_Static_Boolean_GadgetDefinition_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668842);
			GadgetDefinition.NativeMethodInfoPtr_HasItemsInCraftingRecipe_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668843);
			GadgetDefinition.NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668844);
			GadgetDefinition.NativeMethodInfoPtr_get_MapDisplayName_Public_Virtual_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668845);
			GadgetDefinition.NativeMethodInfoPtr_get_MapIcon_Public_Virtual_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668846);
			GadgetDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr, 100668847);
		}

		// Token: 0x0600326B RID: 12907 RVA: 0x0017B270 File Offset: 0x00179470
		[CallerCount(0)]
		public unsafe static bool IsLinkedType(GadgetDefinition.Types type)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_IsLinkedType_Public_Static_Boolean_Types_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x0600326C RID: 12908 RVA: 0x0017B2B0 File Offset: 0x001794B0
		public unsafe GadgetDefinition BaseGadget
		{
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 86787, RefRangeEnd = 86815, XrefRangeStart = 86783, XrefRangeEnd = 86787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_get_BaseGadget_Public_get_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x0600326D RID: 12909 RVA: 0x0017B2F0 File Offset: 0x001794F0
		public unsafe bool IsVariant
		{
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 86819, RefRangeEnd = 86838, XrefRangeStart = 86815, XrefRangeEnd = 86819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_get_IsVariant_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x0600326E RID: 12910 RVA: 0x0017B32C File Offset: 0x0017952C
		public unsafe bool HasRanchOrRangeMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_get_HasRanchOrRangeMode_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x0600326F RID: 12911 RVA: 0x0017B368 File Offset: 0x00179568
		public unsafe bool IsBait
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_get_IsBait_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06003270 RID: 12912 RVA: 0x0017B3A4 File Offset: 0x001795A4
		public unsafe float PrismaDetectorForecastSeconds
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 86838, RefRangeEnd = 86839, XrefRangeStart = 86838, XrefRangeEnd = 86838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_get_PrismaDetectorForecastSeconds_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06003271 RID: 12913 RVA: 0x0017B3E0 File Offset: 0x001795E0
		public unsafe PediaEntry PediaEntry
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_get_PediaEntry_Public_get_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PediaEntry>(intPtr3) : null;
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06003272 RID: 12914 RVA: 0x0017B420 File Offset: 0x00179620
		public unsafe override Sprite Icon
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 86839, XrefRangeEnd = 86846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetDefinition.NativeMethodInfoPtr_get_Icon_Public_Virtual_get_Sprite_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06003273 RID: 12915 RVA: 0x0017B46C File Offset: 0x0017966C
		public unsafe LocalizedString LocalizedDescription
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 86851, RefRangeEnd = 86854, XrefRangeStart = 86846, XrefRangeEnd = 86851, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_get_LocalizedDescription_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x06003274 RID: 12916 RVA: 0x0017B4AC File Offset: 0x001796AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 86860, RefRangeEnd = 86862, XrefRangeStart = 86854, XrefRangeEnd = 86860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<GadgetDefinition> GetGadgetsToCountIds()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_GetGadgetsToCountIds_Public_List_1_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<GadgetDefinition>>(intPtr3) : null;
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x0017B4EC File Offset: 0x001796EC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 86874, RefRangeEnd = 86883, XrefRangeStart = 86862, XrefRangeEnd = 86874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SameBaseGadget(GadgetDefinition first, GadgetDefinition second)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_SameBaseGadget_Public_Static_Boolean_GadgetDefinition_GadgetDefinition_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x0017B540 File Offset: 0x00179740
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 86884, RefRangeEnd = 86888, XrefRangeStart = 86883, XrefRangeEnd = 86884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasItemsInCraftingRecipe()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr_HasItemsInCraftingRecipe_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x0017B57C File Offset: 0x0017977C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 86888, XrefRangeEnd = 86949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Validate(IValidatableIssueReporter issues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(issues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetDefinition.NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06003278 RID: 12920 RVA: 0x0017B5CC File Offset: 0x001797CC
		public unsafe override LocalizedString MapDisplayName
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetDefinition.NativeMethodInfoPtr_get_MapDisplayName_Public_Virtual_get_LocalizedString_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06003279 RID: 12921 RVA: 0x0017B618 File Offset: 0x00179818
		public unsafe override Sprite MapIcon
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 86949, XrefRangeEnd = 86953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetDefinition.NativeMethodInfoPtr_get_MapIcon_Public_Virtual_get_Sprite_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x0017B664 File Offset: 0x00179864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 86953, XrefRangeEnd = 86961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x0001CD8B File Offset: 0x0001AF8B
		public GadgetDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001058 RID: 4184
		// (get) Token: 0x0600327C RID: 12924 RVA: 0x0017B6A0 File Offset: 0x001798A0
		// (set) Token: 0x0600327D RID: 12925 RVA: 0x0001CD94 File Offset: 0x0001AF94
		public unsafe PediaEntry _pediaLink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr__pediaLink);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr__pediaLink), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001059 RID: 4185
		// (get) Token: 0x0600327E RID: 12926 RVA: 0x0017B6D0 File Offset: 0x001798D0
		// (set) Token: 0x0600327F RID: 12927 RVA: 0x0001CDB3 File Offset: 0x0001AFB3
		public unsafe int BlueprintCost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_BlueprintCost);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_BlueprintCost)) = value;
			}
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06003280 RID: 12928 RVA: 0x0017B6F8 File Offset: 0x001798F8
		// (set) Token: 0x06003281 RID: 12929 RVA: 0x0001CDCE File Offset: 0x0001AFCE
		public PurchaseCost CraftingCosts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_CraftingCosts);
				return new PurchaseCost(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<PurchaseCost>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_CraftingCosts), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<PurchaseCost>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06003282 RID: 12930 RVA: 0x0017B728 File Offset: 0x00179928
		// (set) Token: 0x06003283 RID: 12931 RVA: 0x0001CDFC File Offset: 0x0001AFFC
		public unsafe LocalizedString _localizedDescription
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr__localizedDescription);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr__localizedDescription), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x06003284 RID: 12932 RVA: 0x0017B758 File Offset: 0x00179958
		// (set) Token: 0x06003285 RID: 12933 RVA: 0x0001CE1B File Offset: 0x0001B01B
		public unsafe int BuyCountLimit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_BuyCountLimit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_BuyCountLimit)) = value;
			}
		}

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x06003286 RID: 12934 RVA: 0x0017B780 File Offset: 0x00179980
		// (set) Token: 0x06003287 RID: 12935 RVA: 0x0001CE36 File Offset: 0x0001B036
		public unsafe int CountLimit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_CountLimit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_CountLimit)) = value;
			}
		}

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x06003288 RID: 12936 RVA: 0x0017B7A8 File Offset: 0x001799A8
		// (set) Token: 0x06003289 RID: 12937 RVA: 0x0001CE51 File Offset: 0x0001B051
		public unsafe Il2CppReferenceArray<GadgetDefinition> CountOtherDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_CountOtherDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GadgetDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_CountOtherDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x0600328A RID: 12938 RVA: 0x0017B7D8 File Offset: 0x001799D8
		// (set) Token: 0x0600328B RID: 12939 RVA: 0x0001CE70 File Offset: 0x0001B070
		public unsafe bool DestroyOnRemoval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_DestroyOnRemoval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_DestroyOnRemoval)) = value;
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x0600328C RID: 12940 RVA: 0x0017B800 File Offset: 0x00179A00
		// (set) Token: 0x0600328D RID: 12941 RVA: 0x0001CE8B File Offset: 0x0001B08B
		public unsafe bool BuyInPairs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_BuyInPairs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_BuyInPairs)) = value;
			}
		}

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x0600328E RID: 12942 RVA: 0x0017B828 File Offset: 0x00179A28
		// (set) Token: 0x0600328F RID: 12943 RVA: 0x0001CEA6 File Offset: 0x0001B0A6
		public unsafe bool DisplayOnMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_DisplayOnMap);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_DisplayOnMap)) = value;
			}
		}

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06003290 RID: 12944 RVA: 0x0017B850 File Offset: 0x00179A50
		// (set) Token: 0x06003291 RID: 12945 RVA: 0x0001CEC1 File Offset: 0x0001B0C1
		public unsafe Sprite _optionalMapIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr__optionalMapIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr__optionalMapIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x06003292 RID: 12946 RVA: 0x0017B880 File Offset: 0x00179A80
		// (set) Token: 0x06003293 RID: 12947 RVA: 0x0001CEE0 File Offset: 0x0001B0E0
		public unsafe GadgetDefinition.Types Type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_Type);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_Type)) = value;
			}
		}

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x06003294 RID: 12948 RVA: 0x0017B8A8 File Offset: 0x00179AA8
		// (set) Token: 0x06003295 RID: 12949 RVA: 0x0001CEFB File Offset: 0x0001B0FB
		public unsafe GadgetDefinition VariantOf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_VariantOf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_VariantOf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06003296 RID: 12950 RVA: 0x0017B8D8 File Offset: 0x00179AD8
		// (set) Token: 0x06003297 RID: 12951 RVA: 0x0001CF1A File Offset: 0x0001B11A
		public unsafe Color VariantGradiantFirstColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_VariantGradiantFirstColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_VariantGradiantFirstColor)) = value;
			}
		}

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06003298 RID: 12952 RVA: 0x0017B900 File Offset: 0x00179B00
		// (set) Token: 0x06003299 RID: 12953 RVA: 0x0001CF35 File Offset: 0x0001B135
		public unsafe Color VariantGradiantSecondColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_VariantGradiantSecondColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_VariantGradiantSecondColor)) = value;
			}
		}

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x0600329A RID: 12954 RVA: 0x0017B928 File Offset: 0x00179B28
		// (set) Token: 0x0600329B RID: 12955 RVA: 0x0001CF50 File Offset: 0x0001B150
		public unsafe Material VariantMaterialOverride
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_VariantMaterialOverride);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_VariantMaterialOverride), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x0600329C RID: 12956 RVA: 0x0017B958 File Offset: 0x00179B58
		// (set) Token: 0x0600329D RID: 12957 RVA: 0x0001CF6F File Offset: 0x0001B16F
		public unsafe GadgetDefinition LinkedDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_LinkedDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_LinkedDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x0600329E RID: 12958 RVA: 0x0017B988 File Offset: 0x00179B88
		// (set) Token: 0x0600329F RID: 12959 RVA: 0x0001CF8E File Offset: 0x0001B18E
		public unsafe bool IsSecondary
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_IsSecondary);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_IsSecondary)) = value;
			}
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x060032A0 RID: 12960 RVA: 0x0017B9B0 File Offset: 0x00179BB0
		// (set) Token: 0x060032A1 RID: 12961 RVA: 0x0001CFA9 File Offset: 0x0001B1A9
		public unsafe float LinkedGadgetRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_LinkedGadgetRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_LinkedGadgetRange)) = value;
			}
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x060032A2 RID: 12962 RVA: 0x0017B9D8 File Offset: 0x00179BD8
		// (set) Token: 0x060032A3 RID: 12963 RVA: 0x0001CFC4 File Offset: 0x0001B1C4
		public unsafe bool _hasRanchOrRangeMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr__hasRanchOrRangeMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr__hasRanchOrRangeMode)) = value;
			}
		}

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x060032A4 RID: 12964 RVA: 0x0017BA00 File Offset: 0x00179C00
		// (set) Token: 0x060032A5 RID: 12965 RVA: 0x0001CFDF File Offset: 0x0001B1DF
		public unsafe LocalizedString RanchLocalizedName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_RanchLocalizedName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_RanchLocalizedName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x060032A6 RID: 12966 RVA: 0x0017BA30 File Offset: 0x00179C30
		// (set) Token: 0x060032A7 RID: 12967 RVA: 0x0001CFFE File Offset: 0x0001B1FE
		public unsafe LocalizedString RangeLocalizedName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_RangeLocalizedName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_RangeLocalizedName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x060032A8 RID: 12968 RVA: 0x0017BA60 File Offset: 0x00179C60
		// (set) Token: 0x060032A9 RID: 12969 RVA: 0x0001D01D File Offset: 0x0001B21D
		public unsafe bool _isBait
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr__isBait);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr__isBait)) = value;
			}
		}

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x060032AA RID: 12970 RVA: 0x0017BA88 File Offset: 0x00179C88
		// (set) Token: 0x060032AB RID: 12971 RVA: 0x0001D038 File Offset: 0x0001B238
		public unsafe IdentifiableTypeGroup BaitGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_BaitGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_BaitGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x060032AC RID: 12972 RVA: 0x0017BAB8 File Offset: 0x00179CB8
		// (set) Token: 0x060032AD RID: 12973 RVA: 0x0001D057 File Offset: 0x0001B257
		public unsafe IdentifiableTypeGroup GordoTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_GordoTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_GordoTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x060032AE RID: 12974 RVA: 0x0017BAE8 File Offset: 0x00179CE8
		// (set) Token: 0x060032AF RID: 12975 RVA: 0x0001D076 File Offset: 0x0001B276
		public unsafe IdentifiableType DefaultGordoType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_DefaultGordoType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_DefaultGordoType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x060032B0 RID: 12976 RVA: 0x0017BB18 File Offset: 0x00179D18
		// (set) Token: 0x060032B1 RID: 12977 RVA: 0x0001D095 File Offset: 0x0001B295
		public unsafe Il2CppReferenceArray<IdentifiableType> AdditionalDefaultGordoTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_AdditionalDefaultGordoTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_AdditionalDefaultGordoTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x060032B2 RID: 12978 RVA: 0x0017BB48 File Offset: 0x00179D48
		// (set) Token: 0x060032B3 RID: 12979 RVA: 0x0001D0B4 File Offset: 0x0001B2B4
		public unsafe IdentifiableTypeGroup GordosUnlockedBySlime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_GordosUnlockedBySlime);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_GordosUnlockedBySlime), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x060032B4 RID: 12980 RVA: 0x0017BB78 File Offset: 0x00179D78
		// (set) Token: 0x060032B5 RID: 12981 RVA: 0x0001D0D3 File Offset: 0x0001B2D3
		public unsafe int FavoredFoodSnareWeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_FavoredFoodSnareWeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_FavoredFoodSnareWeight)) = value;
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x060032B6 RID: 12982 RVA: 0x0017BBA0 File Offset: 0x00179DA0
		// (set) Token: 0x060032B7 RID: 12983 RVA: 0x0001D0EE File Offset: 0x0001B2EE
		public unsafe int FoodTypeSnareWeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_FoodTypeSnareWeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_FoodTypeSnareWeight)) = value;
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x060032B8 RID: 12984 RVA: 0x0017BBC8 File Offset: 0x00179DC8
		// (set) Token: 0x060032B9 RID: 12985 RVA: 0x0001D109 File Offset: 0x0001B309
		public unsafe int DefaultGordoWeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_DefaultGordoWeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_DefaultGordoWeight)) = value;
			}
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x060032BA RID: 12986 RVA: 0x0017BBF0 File Offset: 0x00179DF0
		// (set) Token: 0x060032BB RID: 12987 RVA: 0x0001D124 File Offset: 0x0001B324
		public unsafe float PrismaDetectorForecastHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_PrismaDetectorForecastHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_PrismaDetectorForecastHours)) = value;
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x060032BC RID: 12988 RVA: 0x0017BC18 File Offset: 0x00179E18
		// (set) Token: 0x060032BD RID: 12989 RVA: 0x0001D13F File Offset: 0x0001B33F
		public unsafe List<PrismaDetectorGadgetModel.DisruptionStatusIconMapping> PrismaDetectorPriorityList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_PrismaDetectorPriorityList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PrismaDetectorGadgetModel.DisruptionStatusIconMapping>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_PrismaDetectorPriorityList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x060032BE RID: 12990 RVA: 0x0017BC48 File Offset: 0x00179E48
		// (set) Token: 0x060032BF RID: 12991 RVA: 0x0001D15E File Offset: 0x0001B35E
		public unsafe LocalizedString InvalidPlacementWarning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_InvalidPlacementWarning);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_InvalidPlacementWarning), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x060032C0 RID: 12992 RVA: 0x0017BC78 File Offset: 0x00179E78
		// (set) Token: 0x060032C1 RID: 12993 RVA: 0x0001D17D File Offset: 0x0001B37D
		public unsafe LocalizedString InvalidPlacementButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_InvalidPlacementButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_InvalidPlacementButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x060032C2 RID: 12994 RVA: 0x0017BCA8 File Offset: 0x00179EA8
		// (set) Token: 0x060032C3 RID: 12995 RVA: 0x0001D19C File Offset: 0x0001B39C
		public unsafe LocalizedString LimitReachedWarning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_LimitReachedWarning);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_LimitReachedWarning), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x060032C4 RID: 12996 RVA: 0x0017BCD8 File Offset: 0x00179ED8
		// (set) Token: 0x060032C5 RID: 12997 RVA: 0x0001D1BB File Offset: 0x0001B3BB
		public unsafe LocalizedString LimitReachedButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_LimitReachedButton);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetDefinition.NativeFieldInfoPtr_LimitReachedButton), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001F9B RID: 8091
		private static readonly IntPtr NativeFieldInfoPtr__pediaLink;

		// Token: 0x04001F9C RID: 8092
		private static readonly IntPtr NativeFieldInfoPtr_BlueprintCost;

		// Token: 0x04001F9D RID: 8093
		private static readonly IntPtr NativeFieldInfoPtr_CraftingCosts;

		// Token: 0x04001F9E RID: 8094
		private static readonly IntPtr NativeFieldInfoPtr__localizedDescription;

		// Token: 0x04001F9F RID: 8095
		private static readonly IntPtr NativeFieldInfoPtr_BuyCountLimit;

		// Token: 0x04001FA0 RID: 8096
		private static readonly IntPtr NativeFieldInfoPtr_CountLimit;

		// Token: 0x04001FA1 RID: 8097
		private static readonly IntPtr NativeFieldInfoPtr_CountOtherDefinitions;

		// Token: 0x04001FA2 RID: 8098
		private static readonly IntPtr NativeFieldInfoPtr_DestroyOnRemoval;

		// Token: 0x04001FA3 RID: 8099
		private static readonly IntPtr NativeFieldInfoPtr_BuyInPairs;

		// Token: 0x04001FA4 RID: 8100
		private static readonly IntPtr NativeFieldInfoPtr_DisplayOnMap;

		// Token: 0x04001FA5 RID: 8101
		private static readonly IntPtr NativeFieldInfoPtr__optionalMapIcon;

		// Token: 0x04001FA6 RID: 8102
		private static readonly IntPtr NativeFieldInfoPtr_Type;

		// Token: 0x04001FA7 RID: 8103
		private static readonly IntPtr NativeFieldInfoPtr_VariantOf;

		// Token: 0x04001FA8 RID: 8104
		private static readonly IntPtr NativeFieldInfoPtr_VariantGradiantFirstColor;

		// Token: 0x04001FA9 RID: 8105
		private static readonly IntPtr NativeFieldInfoPtr_VariantGradiantSecondColor;

		// Token: 0x04001FAA RID: 8106
		private static readonly IntPtr NativeFieldInfoPtr_VariantMaterialOverride;

		// Token: 0x04001FAB RID: 8107
		private static readonly IntPtr NativeFieldInfoPtr_LinkedDefinition;

		// Token: 0x04001FAC RID: 8108
		private static readonly IntPtr NativeFieldInfoPtr_IsSecondary;

		// Token: 0x04001FAD RID: 8109
		private static readonly IntPtr NativeFieldInfoPtr_LinkedGadgetRange;

		// Token: 0x04001FAE RID: 8110
		private static readonly IntPtr NativeFieldInfoPtr__hasRanchOrRangeMode;

		// Token: 0x04001FAF RID: 8111
		private static readonly IntPtr NativeFieldInfoPtr_RanchLocalizedName;

		// Token: 0x04001FB0 RID: 8112
		private static readonly IntPtr NativeFieldInfoPtr_RangeLocalizedName;

		// Token: 0x04001FB1 RID: 8113
		private static readonly IntPtr NativeFieldInfoPtr__isBait;

		// Token: 0x04001FB2 RID: 8114
		private static readonly IntPtr NativeFieldInfoPtr_BaitGroup;

		// Token: 0x04001FB3 RID: 8115
		private static readonly IntPtr NativeFieldInfoPtr_GordoTypeGroup;

		// Token: 0x04001FB4 RID: 8116
		private static readonly IntPtr NativeFieldInfoPtr_DefaultGordoType;

		// Token: 0x04001FB5 RID: 8117
		private static readonly IntPtr NativeFieldInfoPtr_AdditionalDefaultGordoTypes;

		// Token: 0x04001FB6 RID: 8118
		private static readonly IntPtr NativeFieldInfoPtr_GordosUnlockedBySlime;

		// Token: 0x04001FB7 RID: 8119
		private static readonly IntPtr NativeFieldInfoPtr_FavoredFoodSnareWeight;

		// Token: 0x04001FB8 RID: 8120
		private static readonly IntPtr NativeFieldInfoPtr_FoodTypeSnareWeight;

		// Token: 0x04001FB9 RID: 8121
		private static readonly IntPtr NativeFieldInfoPtr_DefaultGordoWeight;

		// Token: 0x04001FBA RID: 8122
		private static readonly IntPtr NativeFieldInfoPtr_PrismaDetectorForecastHours;

		// Token: 0x04001FBB RID: 8123
		private static readonly IntPtr NativeFieldInfoPtr_PrismaDetectorPriorityList;

		// Token: 0x04001FBC RID: 8124
		private static readonly IntPtr NativeFieldInfoPtr_InvalidPlacementWarning;

		// Token: 0x04001FBD RID: 8125
		private static readonly IntPtr NativeFieldInfoPtr_InvalidPlacementButton;

		// Token: 0x04001FBE RID: 8126
		private static readonly IntPtr NativeFieldInfoPtr_LimitReachedWarning;

		// Token: 0x04001FBF RID: 8127
		private static readonly IntPtr NativeFieldInfoPtr_LimitReachedButton;

		// Token: 0x04001FC0 RID: 8128
		private static readonly IntPtr NativeMethodInfoPtr_IsLinkedType_Public_Static_Boolean_Types_0;

		// Token: 0x04001FC1 RID: 8129
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseGadget_Public_get_GadgetDefinition_0;

		// Token: 0x04001FC2 RID: 8130
		private static readonly IntPtr NativeMethodInfoPtr_get_IsVariant_Public_get_Boolean_0;

		// Token: 0x04001FC3 RID: 8131
		private static readonly IntPtr NativeMethodInfoPtr_get_HasRanchOrRangeMode_Public_get_Boolean_0;

		// Token: 0x04001FC4 RID: 8132
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBait_Public_get_Boolean_0;

		// Token: 0x04001FC5 RID: 8133
		private static readonly IntPtr NativeMethodInfoPtr_get_PrismaDetectorForecastSeconds_Public_get_Single_0;

		// Token: 0x04001FC6 RID: 8134
		private static readonly IntPtr NativeMethodInfoPtr_get_PediaEntry_Public_get_PediaEntry_0;

		// Token: 0x04001FC7 RID: 8135
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_Virtual_get_Sprite_0;

		// Token: 0x04001FC8 RID: 8136
		private static readonly IntPtr NativeMethodInfoPtr_get_LocalizedDescription_Public_get_LocalizedString_0;

		// Token: 0x04001FC9 RID: 8137
		private static readonly IntPtr NativeMethodInfoPtr_GetGadgetsToCountIds_Public_List_1_GadgetDefinition_0;

		// Token: 0x04001FCA RID: 8138
		private static readonly IntPtr NativeMethodInfoPtr_SameBaseGadget_Public_Static_Boolean_GadgetDefinition_GadgetDefinition_0;

		// Token: 0x04001FCB RID: 8139
		private static readonly IntPtr NativeMethodInfoPtr_HasItemsInCraftingRecipe_Public_Boolean_0;

		// Token: 0x04001FCC RID: 8140
		private static readonly IntPtr NativeMethodInfoPtr_Validate_Public_Virtual_Void_IValidatableIssueReporter_0;

		// Token: 0x04001FCD RID: 8141
		private static readonly IntPtr NativeMethodInfoPtr_get_MapDisplayName_Public_Virtual_get_LocalizedString_0;

		// Token: 0x04001FCE RID: 8142
		private static readonly IntPtr NativeMethodInfoPtr_get_MapIcon_Public_Virtual_get_Sprite_0;

		// Token: 0x04001FCF RID: 8143
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001082 RID: 4226
		[OriginalName("Assembly-CSharp.dll", "", "Types")]
		public enum Types
		{
			// Token: 0x0400D534 RID: 54580
			DEFAULT,
			// Token: 0x0400D535 RID: 54581
			TELEPORTER,
			// Token: 0x0400D536 RID: 54582
			WARP_DEPOT,
			// Token: 0x0400D537 RID: 54583
			SNARE,
			// Token: 0x0400D538 RID: 54584
			ECHO_NET,
			// Token: 0x0400D539 RID: 54585
			DRONE,
			// Token: 0x0400D53A RID: 54586
			CANNON,
			// Token: 0x0400D53B RID: 54587
			ITEM_DISPLAY,
			// Token: 0x0400D53C RID: 54588
			LINKED_CANNON,
			// Token: 0x0400D53D RID: 54589
			PRISMA_DETECTOR,
			// Token: 0x0400D53E RID: 54590
			DRONE_STATION
		}
	}
}
