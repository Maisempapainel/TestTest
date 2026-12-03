using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BF6 RID: 3062
	public class DroneTaskConfig : ScriptableObject
	{
		// Token: 0x0600F9B0 RID: 63920 RVA: 0x00404138 File Offset: 0x00402338
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTaskConfig()
		{
			Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneTaskConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr);
			DroneTaskConfig.NativeFieldInfoPtr_FruitTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "FruitTypeGroup");
			DroneTaskConfig.NativeFieldInfoPtr_VeggieTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "VeggieTypeGroup");
			DroneTaskConfig.NativeFieldInfoPtr_AnimalTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "AnimalTypeGroup");
			DroneTaskConfig.NativeFieldInfoPtr_PlortTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "PlortTypeGroup");
			DroneTaskConfig.NativeFieldInfoPtr_FoodTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "FoodTypeGroup");
			DroneTaskConfig.NativeFieldInfoPtr_HenType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "HenType");
			DroneTaskConfig.NativeFieldInfoPtr_RoosterType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "RoosterType");
			DroneTaskConfig.NativeFieldInfoPtr_MeatTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "MeatTypeGroup");
			DroneTaskConfig.NativeFieldInfoPtr_CommonHenTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "CommonHenTypeGroup");
			DroneTaskConfig.NativeFieldInfoPtr_RareHenTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "RareHenTypeGroup");
			DroneTaskConfig.NativeFieldInfoPtr_EatersTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "EatersTypeGroup");
			DroneTaskConfig.NativeFieldInfoPtr_PuddleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "PuddleType");
			DroneTaskConfig.NativeFieldInfoPtr_FireType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "FireType");
			DroneTaskConfig.NativeFieldInfoPtr_SprinkleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "SprinkleType");
			DroneTaskConfig.NativeFieldInfoPtr_SprinkleCurrencyDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "SprinkleCurrencyDef");
			DroneTaskConfig.NativeFieldInfoPtr_NoneType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "NoneType");
			DroneTaskConfig.NativeFieldInfoPtr_RoosterMinRemaining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "RoosterMinRemaining");
			DroneTaskConfig.NativeFieldInfoPtr_RareHenMinRemainingEach = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "RareHenMinRemainingEach");
			DroneTaskConfig.NativeFieldInfoPtr_HenMinRemaining = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "HenMinRemaining");
			DroneTaskConfig.NativeFieldInfoPtr__targetTypeToIdentGroupMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "_targetTypeToIdentGroupMapping");
			DroneTaskConfig.NativeFieldInfoPtr_RanchTargetSingleTypesFromGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "RanchTargetSingleTypesFromGroups");
			DroneTaskConfig.NativeFieldInfoPtr_RanchTargetSingleTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "RanchTargetSingleTypes");
			DroneTaskConfig.NativeFieldInfoPtr_RanchTargetBlockList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "RanchTargetBlockList");
			DroneTaskConfig.NativeFieldInfoPtr_ExploreTargetSingleTypesFromGroups = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "ExploreTargetSingleTypesFromGroups");
			DroneTaskConfig.NativeFieldInfoPtr_ExplorerTargetSingleTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "ExplorerTargetSingleTypes");
			DroneTaskConfig.NativeFieldInfoPtr_ExploreTargetBlockList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "ExploreTargetBlockList");
			DroneTaskConfig.NativeMethodInfoPtr_GetIdentGroup_Public_IdentifiableTypeGroup_DroneTaskTargetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, 100693960);
			DroneTaskConfig.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, 100693961);
		}

		// Token: 0x0600F9B1 RID: 63921 RVA: 0x00404398 File Offset: 0x00402598
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 317822, RefRangeEnd = 317824, XrefRangeStart = 317808, XrefRangeEnd = 317822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableTypeGroup GetIdentGroup(DroneTaskTargetType targetType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref targetType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskConfig.NativeMethodInfoPtr_GetIdentGroup_Public_IdentifiableTypeGroup_DroneTaskTargetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr3) : null;
		}

		// Token: 0x0600F9B2 RID: 63922 RVA: 0x004043E4 File Offset: 0x004025E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317824, XrefRangeEnd = 317825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskConfig() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskConfig.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F9B3 RID: 63923 RVA: 0x00086198 File Offset: 0x00084398
		public DroneTaskConfig(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700506D RID: 20589
		// (get) Token: 0x0600F9B4 RID: 63924 RVA: 0x00404420 File Offset: 0x00402620
		// (set) Token: 0x0600F9B5 RID: 63925 RVA: 0x000861A1 File Offset: 0x000843A1
		public unsafe IdentifiableTypeGroup FruitTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_FruitTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_FruitTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700506E RID: 20590
		// (get) Token: 0x0600F9B6 RID: 63926 RVA: 0x00404450 File Offset: 0x00402650
		// (set) Token: 0x0600F9B7 RID: 63927 RVA: 0x000861C0 File Offset: 0x000843C0
		public unsafe IdentifiableTypeGroup VeggieTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_VeggieTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_VeggieTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700506F RID: 20591
		// (get) Token: 0x0600F9B8 RID: 63928 RVA: 0x00404480 File Offset: 0x00402680
		// (set) Token: 0x0600F9B9 RID: 63929 RVA: 0x000861DF File Offset: 0x000843DF
		public unsafe IdentifiableTypeGroup AnimalTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_AnimalTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_AnimalTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005070 RID: 20592
		// (get) Token: 0x0600F9BA RID: 63930 RVA: 0x004044B0 File Offset: 0x004026B0
		// (set) Token: 0x0600F9BB RID: 63931 RVA: 0x000861FE File Offset: 0x000843FE
		public unsafe IdentifiableTypeGroup PlortTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_PlortTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_PlortTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005071 RID: 20593
		// (get) Token: 0x0600F9BC RID: 63932 RVA: 0x004044E0 File Offset: 0x004026E0
		// (set) Token: 0x0600F9BD RID: 63933 RVA: 0x0008621D File Offset: 0x0008441D
		public unsafe IdentifiableTypeGroup FoodTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_FoodTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_FoodTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005072 RID: 20594
		// (get) Token: 0x0600F9BE RID: 63934 RVA: 0x00404510 File Offset: 0x00402710
		// (set) Token: 0x0600F9BF RID: 63935 RVA: 0x0008623C File Offset: 0x0008443C
		public unsafe IdentifiableType HenType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_HenType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_HenType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005073 RID: 20595
		// (get) Token: 0x0600F9C0 RID: 63936 RVA: 0x00404540 File Offset: 0x00402740
		// (set) Token: 0x0600F9C1 RID: 63937 RVA: 0x0008625B File Offset: 0x0008445B
		public unsafe IdentifiableType RoosterType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RoosterType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RoosterType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005074 RID: 20596
		// (get) Token: 0x0600F9C2 RID: 63938 RVA: 0x00404570 File Offset: 0x00402770
		// (set) Token: 0x0600F9C3 RID: 63939 RVA: 0x0008627A File Offset: 0x0008447A
		public unsafe IdentifiableTypeGroup MeatTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_MeatTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_MeatTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005075 RID: 20597
		// (get) Token: 0x0600F9C4 RID: 63940 RVA: 0x004045A0 File Offset: 0x004027A0
		// (set) Token: 0x0600F9C5 RID: 63941 RVA: 0x00086299 File Offset: 0x00084499
		public unsafe IdentifiableTypeGroup CommonHenTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_CommonHenTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_CommonHenTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005076 RID: 20598
		// (get) Token: 0x0600F9C6 RID: 63942 RVA: 0x004045D0 File Offset: 0x004027D0
		// (set) Token: 0x0600F9C7 RID: 63943 RVA: 0x000862B8 File Offset: 0x000844B8
		public unsafe IdentifiableTypeGroup RareHenTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RareHenTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RareHenTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005077 RID: 20599
		// (get) Token: 0x0600F9C8 RID: 63944 RVA: 0x00404600 File Offset: 0x00402800
		// (set) Token: 0x0600F9C9 RID: 63945 RVA: 0x000862D7 File Offset: 0x000844D7
		public unsafe IdentifiableTypeGroup EatersTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_EatersTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_EatersTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005078 RID: 20600
		// (get) Token: 0x0600F9CA RID: 63946 RVA: 0x00404630 File Offset: 0x00402830
		// (set) Token: 0x0600F9CB RID: 63947 RVA: 0x000862F6 File Offset: 0x000844F6
		public unsafe IdentifiableType PuddleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_PuddleType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_PuddleType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005079 RID: 20601
		// (get) Token: 0x0600F9CC RID: 63948 RVA: 0x00404660 File Offset: 0x00402860
		// (set) Token: 0x0600F9CD RID: 63949 RVA: 0x00086315 File Offset: 0x00084515
		public unsafe IdentifiableType FireType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_FireType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_FireType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700507A RID: 20602
		// (get) Token: 0x0600F9CE RID: 63950 RVA: 0x00404690 File Offset: 0x00402890
		// (set) Token: 0x0600F9CF RID: 63951 RVA: 0x00086334 File Offset: 0x00084534
		public unsafe IdentifiableType SprinkleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_SprinkleType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_SprinkleType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700507B RID: 20603
		// (get) Token: 0x0600F9D0 RID: 63952 RVA: 0x004046C0 File Offset: 0x004028C0
		// (set) Token: 0x0600F9D1 RID: 63953 RVA: 0x00086353 File Offset: 0x00084553
		public unsafe CurrencyDefinition SprinkleCurrencyDef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_SprinkleCurrencyDef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CurrencyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_SprinkleCurrencyDef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700507C RID: 20604
		// (get) Token: 0x0600F9D2 RID: 63954 RVA: 0x004046F0 File Offset: 0x004028F0
		// (set) Token: 0x0600F9D3 RID: 63955 RVA: 0x00086372 File Offset: 0x00084572
		public unsafe IdentifiableType NoneType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_NoneType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_NoneType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700507D RID: 20605
		// (get) Token: 0x0600F9D4 RID: 63956 RVA: 0x00404720 File Offset: 0x00402920
		// (set) Token: 0x0600F9D5 RID: 63957 RVA: 0x00086391 File Offset: 0x00084591
		public unsafe int RoosterMinRemaining
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RoosterMinRemaining);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RoosterMinRemaining)) = value;
			}
		}

		// Token: 0x1700507E RID: 20606
		// (get) Token: 0x0600F9D6 RID: 63958 RVA: 0x00404748 File Offset: 0x00402948
		// (set) Token: 0x0600F9D7 RID: 63959 RVA: 0x000863AC File Offset: 0x000845AC
		public unsafe int RareHenMinRemainingEach
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RareHenMinRemainingEach);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RareHenMinRemainingEach)) = value;
			}
		}

		// Token: 0x1700507F RID: 20607
		// (get) Token: 0x0600F9D8 RID: 63960 RVA: 0x00404770 File Offset: 0x00402970
		// (set) Token: 0x0600F9D9 RID: 63961 RVA: 0x000863C7 File Offset: 0x000845C7
		public unsafe int HenMinRemaining
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_HenMinRemaining);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_HenMinRemaining)) = value;
			}
		}

		// Token: 0x17005080 RID: 20608
		// (get) Token: 0x0600F9DA RID: 63962 RVA: 0x00404798 File Offset: 0x00402998
		// (set) Token: 0x0600F9DB RID: 63963 RVA: 0x000863E2 File Offset: 0x000845E2
		public unsafe List<DroneTaskConfig.TargetTypeToIdentGroupEntry> _targetTypeToIdentGroupMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr__targetTypeToIdentGroupMapping);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneTaskConfig.TargetTypeToIdentGroupEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr__targetTypeToIdentGroupMapping), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005081 RID: 20609
		// (get) Token: 0x0600F9DC RID: 63964 RVA: 0x004047C8 File Offset: 0x004029C8
		// (set) Token: 0x0600F9DD RID: 63965 RVA: 0x00086401 File Offset: 0x00084601
		public unsafe List<IdentifiableTypeGroup> RanchTargetSingleTypesFromGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RanchTargetSingleTypesFromGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableTypeGroup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RanchTargetSingleTypesFromGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005082 RID: 20610
		// (get) Token: 0x0600F9DE RID: 63966 RVA: 0x004047F8 File Offset: 0x004029F8
		// (set) Token: 0x0600F9DF RID: 63967 RVA: 0x00086420 File Offset: 0x00084620
		public unsafe List<IdentifiableType> RanchTargetSingleTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RanchTargetSingleTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RanchTargetSingleTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005083 RID: 20611
		// (get) Token: 0x0600F9E0 RID: 63968 RVA: 0x00404828 File Offset: 0x00402A28
		// (set) Token: 0x0600F9E1 RID: 63969 RVA: 0x0008643F File Offset: 0x0008463F
		public unsafe List<IdentifiableType> RanchTargetBlockList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RanchTargetBlockList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_RanchTargetBlockList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005084 RID: 20612
		// (get) Token: 0x0600F9E2 RID: 63970 RVA: 0x00404858 File Offset: 0x00402A58
		// (set) Token: 0x0600F9E3 RID: 63971 RVA: 0x0008645E File Offset: 0x0008465E
		public unsafe List<IdentifiableTypeGroup> ExploreTargetSingleTypesFromGroups
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_ExploreTargetSingleTypesFromGroups);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableTypeGroup>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_ExploreTargetSingleTypesFromGroups), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005085 RID: 20613
		// (get) Token: 0x0600F9E4 RID: 63972 RVA: 0x00404888 File Offset: 0x00402A88
		// (set) Token: 0x0600F9E5 RID: 63973 RVA: 0x0008647D File Offset: 0x0008467D
		public unsafe List<IdentifiableType> ExplorerTargetSingleTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_ExplorerTargetSingleTypes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_ExplorerTargetSingleTypes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005086 RID: 20614
		// (get) Token: 0x0600F9E6 RID: 63974 RVA: 0x004048B8 File Offset: 0x00402AB8
		// (set) Token: 0x0600F9E7 RID: 63975 RVA: 0x0008649C File Offset: 0x0008469C
		public unsafe List<IdentifiableType> ExploreTargetBlockList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_ExploreTargetBlockList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.NativeFieldInfoPtr_ExploreTargetBlockList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A20B RID: 41483
		private static readonly IntPtr NativeFieldInfoPtr_FruitTypeGroup;

		// Token: 0x0400A20C RID: 41484
		private static readonly IntPtr NativeFieldInfoPtr_VeggieTypeGroup;

		// Token: 0x0400A20D RID: 41485
		private static readonly IntPtr NativeFieldInfoPtr_AnimalTypeGroup;

		// Token: 0x0400A20E RID: 41486
		private static readonly IntPtr NativeFieldInfoPtr_PlortTypeGroup;

		// Token: 0x0400A20F RID: 41487
		private static readonly IntPtr NativeFieldInfoPtr_FoodTypeGroup;

		// Token: 0x0400A210 RID: 41488
		private static readonly IntPtr NativeFieldInfoPtr_HenType;

		// Token: 0x0400A211 RID: 41489
		private static readonly IntPtr NativeFieldInfoPtr_RoosterType;

		// Token: 0x0400A212 RID: 41490
		private static readonly IntPtr NativeFieldInfoPtr_MeatTypeGroup;

		// Token: 0x0400A213 RID: 41491
		private static readonly IntPtr NativeFieldInfoPtr_CommonHenTypeGroup;

		// Token: 0x0400A214 RID: 41492
		private static readonly IntPtr NativeFieldInfoPtr_RareHenTypeGroup;

		// Token: 0x0400A215 RID: 41493
		private static readonly IntPtr NativeFieldInfoPtr_EatersTypeGroup;

		// Token: 0x0400A216 RID: 41494
		private static readonly IntPtr NativeFieldInfoPtr_PuddleType;

		// Token: 0x0400A217 RID: 41495
		private static readonly IntPtr NativeFieldInfoPtr_FireType;

		// Token: 0x0400A218 RID: 41496
		private static readonly IntPtr NativeFieldInfoPtr_SprinkleType;

		// Token: 0x0400A219 RID: 41497
		private static readonly IntPtr NativeFieldInfoPtr_SprinkleCurrencyDef;

		// Token: 0x0400A21A RID: 41498
		private static readonly IntPtr NativeFieldInfoPtr_NoneType;

		// Token: 0x0400A21B RID: 41499
		private static readonly IntPtr NativeFieldInfoPtr_RoosterMinRemaining;

		// Token: 0x0400A21C RID: 41500
		private static readonly IntPtr NativeFieldInfoPtr_RareHenMinRemainingEach;

		// Token: 0x0400A21D RID: 41501
		private static readonly IntPtr NativeFieldInfoPtr_HenMinRemaining;

		// Token: 0x0400A21E RID: 41502
		private static readonly IntPtr NativeFieldInfoPtr__targetTypeToIdentGroupMapping;

		// Token: 0x0400A21F RID: 41503
		private static readonly IntPtr NativeFieldInfoPtr_RanchTargetSingleTypesFromGroups;

		// Token: 0x0400A220 RID: 41504
		private static readonly IntPtr NativeFieldInfoPtr_RanchTargetSingleTypes;

		// Token: 0x0400A221 RID: 41505
		private static readonly IntPtr NativeFieldInfoPtr_RanchTargetBlockList;

		// Token: 0x0400A222 RID: 41506
		private static readonly IntPtr NativeFieldInfoPtr_ExploreTargetSingleTypesFromGroups;

		// Token: 0x0400A223 RID: 41507
		private static readonly IntPtr NativeFieldInfoPtr_ExplorerTargetSingleTypes;

		// Token: 0x0400A224 RID: 41508
		private static readonly IntPtr NativeFieldInfoPtr_ExploreTargetBlockList;

		// Token: 0x0400A225 RID: 41509
		private static readonly IntPtr NativeMethodInfoPtr_GetIdentGroup_Public_IdentifiableTypeGroup_DroneTaskTargetType_0;

		// Token: 0x0400A226 RID: 41510
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001786 RID: 6022
		[Serializable]
		public class TargetTypeToIdentGroupEntry : Il2CppSystem.Object
		{
			// Token: 0x06019336 RID: 103222 RVA: 0x005E2F6C File Offset: 0x005E116C
			// Note: this type is marked as 'beforefieldinit'.
			static TargetTypeToIdentGroupEntry()
			{
				Il2CppClassPointerStore<DroneTaskConfig.TargetTypeToIdentGroupEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "TargetTypeToIdentGroupEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTaskConfig.TargetTypeToIdentGroupEntry>.NativeClassPtr);
				DroneTaskConfig.TargetTypeToIdentGroupEntry.NativeFieldInfoPtr_TargetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig.TargetTypeToIdentGroupEntry>.NativeClassPtr, "TargetType");
				DroneTaskConfig.TargetTypeToIdentGroupEntry.NativeFieldInfoPtr_IdentGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig.TargetTypeToIdentGroupEntry>.NativeClassPtr, "IdentGroup");
				DroneTaskConfig.TargetTypeToIdentGroupEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskConfig.TargetTypeToIdentGroupEntry>.NativeClassPtr, 100693962);
			}

			// Token: 0x06019337 RID: 103223 RVA: 0x005E2FD4 File Offset: 0x005E11D4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TargetTypeToIdentGroupEntry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskConfig.TargetTypeToIdentGroupEntry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskConfig.TargetTypeToIdentGroupEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019338 RID: 103224 RVA: 0x000D2BE4 File Offset: 0x000D0DE4
			public TargetTypeToIdentGroupEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080EB RID: 33003
			// (get) Token: 0x06019339 RID: 103225 RVA: 0x005E3010 File Offset: 0x005E1210
			// (set) Token: 0x0601933A RID: 103226 RVA: 0x000D2BED File Offset: 0x000D0DED
			public unsafe DroneTaskTargetType TargetType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.TargetTypeToIdentGroupEntry.NativeFieldInfoPtr_TargetType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.TargetTypeToIdentGroupEntry.NativeFieldInfoPtr_TargetType)) = value;
				}
			}

			// Token: 0x170080EC RID: 33004
			// (get) Token: 0x0601933B RID: 103227 RVA: 0x005E3038 File Offset: 0x005E1238
			// (set) Token: 0x0601933C RID: 103228 RVA: 0x000D2C08 File Offset: 0x000D0E08
			public unsafe IdentifiableTypeGroup IdentGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.TargetTypeToIdentGroupEntry.NativeFieldInfoPtr_IdentGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.TargetTypeToIdentGroupEntry.NativeFieldInfoPtr_IdentGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010480 RID: 66688
			private static readonly IntPtr NativeFieldInfoPtr_TargetType;

			// Token: 0x04010481 RID: 66689
			private static readonly IntPtr NativeFieldInfoPtr_IdentGroup;

			// Token: 0x04010482 RID: 66690
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001787 RID: 6023
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.DroneTaskConfig+<>c__DisplayClass27_0")]
		public sealed class __c__DisplayClass27_0 : Il2CppSystem.Object
		{
			// Token: 0x0601933D RID: 103229 RVA: 0x005E3068 File Offset: 0x005E1268
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass27_0()
			{
				Il2CppClassPointerStore<DroneTaskConfig.__c__DisplayClass27_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneTaskConfig>.NativeClassPtr, "<>c__DisplayClass27_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTaskConfig.__c__DisplayClass27_0>.NativeClassPtr);
				DroneTaskConfig.__c__DisplayClass27_0.NativeFieldInfoPtr_targetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskConfig.__c__DisplayClass27_0>.NativeClassPtr, "targetType");
				DroneTaskConfig.__c__DisplayClass27_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskConfig.__c__DisplayClass27_0>.NativeClassPtr, 100693963);
				DroneTaskConfig.__c__DisplayClass27_0.NativeMethodInfoPtr__GetIdentGroup_b__0_Internal_Boolean_TargetTypeToIdentGroupEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskConfig.__c__DisplayClass27_0>.NativeClassPtr, 100693964);
			}

			// Token: 0x0601933E RID: 103230 RVA: 0x005E30D0 File Offset: 0x005E12D0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass27_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskConfig.__c__DisplayClass27_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskConfig.__c__DisplayClass27_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601933F RID: 103231 RVA: 0x005E310C File Offset: 0x005E130C
			[CallerCount(0)]
			public unsafe bool _GetIdentGroup_b__0(DroneTaskConfig.TargetTypeToIdentGroupEntry pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskConfig.__c__DisplayClass27_0.NativeMethodInfoPtr__GetIdentGroup_b__0_Internal_Boolean_TargetTypeToIdentGroupEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019340 RID: 103232 RVA: 0x000D2C27 File Offset: 0x000D0E27
			public __c__DisplayClass27_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080ED RID: 33005
			// (get) Token: 0x06019341 RID: 103233 RVA: 0x005E315C File Offset: 0x005E135C
			// (set) Token: 0x06019342 RID: 103234 RVA: 0x000D2C30 File Offset: 0x000D0E30
			public unsafe DroneTaskTargetType targetType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.__c__DisplayClass27_0.NativeFieldInfoPtr_targetType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskConfig.__c__DisplayClass27_0.NativeFieldInfoPtr_targetType)) = value;
				}
			}

			// Token: 0x04010483 RID: 66691
			private static readonly IntPtr NativeFieldInfoPtr_targetType;

			// Token: 0x04010484 RID: 66692
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010485 RID: 66693
			private static readonly IntPtr NativeMethodInfoPtr__GetIdentGroup_b__0_Internal_Boolean_TargetTypeToIdentGroupEntry_0;
		}
	}
}
