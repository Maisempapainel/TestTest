using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D42 RID: 3394
	public class SlimeModel : ActorModel
	{
		// Token: 0x06011862 RID: 71778 RVA: 0x0046D15C File Offset: 0x0046B35C
		// Note: this type is marked as 'beforefieldinit'.
		static SlimeModel()
		{
			Il2CppClassPointerStore<SlimeModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "SlimeModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr);
			SlimeModel.NativeFieldInfoPtr_Emotions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "Emotions");
			SlimeModel.NativeFieldInfoPtr_disabledAtTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "disabledAtTime");
			SlimeModel.NativeFieldInfoPtr_isFeral = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "isFeral");
			SlimeModel.NativeFieldInfoPtr_isGlitch = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "isGlitch");
			SlimeModel.NativeFieldInfoPtr_isSleeping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "isSleeping");
			SlimeModel.NativeFieldInfoPtr_isStatue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "isStatue");
			SlimeModel.NativeFieldInfoPtr_spawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "spawnTime");
			SlimeModel.NativeFieldInfoPtr_spawnTimeSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "spawnTimeSet");
			SlimeModel.NativeFieldInfoPtr_fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "fashions");
			SlimeModel.NativeFieldInfoPtr_firstAppearanceSaveSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "firstAppearanceSaveSet");
			SlimeModel.NativeFieldInfoPtr_secondAppearanceSaveSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "secondAppearanceSaveSet");
			SlimeModel.NativeFieldInfoPtr_RadiantBaseType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "RadiantBaseType");
			SlimeModel.NativeFieldInfoPtr_IsCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, "IsCollected");
			SlimeModel.NativeMethodInfoPtr_get_IsRadiant_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, 100697828);
			SlimeModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, 100697829);
			SlimeModel.NativeMethodInfoPtr_InitializeEmotions_Public_Void_float4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, 100697830);
			SlimeModel.NativeMethodInfoPtr_GetAmmoMetadata_Public_Virtual_AmmoMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, 100697831);
			SlimeModel.NativeMethodInfoPtr_Push_Public_Void_ActorDataV04_ILoadReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, 100697832);
			SlimeModel.NativeMethodInfoPtr_Pull_Public_Void_ActorDataV04_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr, 100697833);
		}

		// Token: 0x17005A7B RID: 23163
		// (get) Token: 0x06011863 RID: 71779 RVA: 0x0046D308 File Offset: 0x0046B508
		public unsafe bool IsRadiant
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 351952, RefRangeEnd = 351953, XrefRangeStart = 351948, XrefRangeEnd = 351952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SlimeModel.NativeMethodInfoPtr_get_IsRadiant_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06011864 RID: 71780 RVA: 0x0046D344 File Offset: 0x0046B544
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 351961, RefRangeEnd = 351963, XrefRangeStart = 351953, XrefRangeEnd = 351961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SlimeModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, Quaternion rotation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SlimeModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SlimeModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011865 RID: 71781 RVA: 0x0046D3CC File Offset: 0x0046B5CC
		[CallerCount(0)]
		public unsafe void InitializeEmotions(float4 emotions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref emotions;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SlimeModel.NativeMethodInfoPtr_InitializeEmotions_Public_Void_float4_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011866 RID: 71782 RVA: 0x0046D40C File Offset: 0x0046B60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351963, XrefRangeEnd = 351964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override AmmoSlot.AmmoMetadata GetAmmoMetadata()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), SlimeModel.NativeMethodInfoPtr_GetAmmoMetadata_Public_Virtual_AmmoMetadata_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new AmmoSlot.AmmoMetadata(pointer);
		}

		// Token: 0x06011867 RID: 71783 RVA: 0x0046D450 File Offset: 0x0046B650
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 351998, RefRangeEnd = 351999, XrefRangeStart = 351964, XrefRangeEnd = 351998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(ActorDataV04 persistence, ILoadReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SlimeModel.NativeMethodInfoPtr_Push_Public_Void_ActorDataV04_ILoadReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011868 RID: 71784 RVA: 0x0046D4A4 File Offset: 0x0046B6A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 352039, RefRangeEnd = 352040, XrefRangeStart = 351999, XrefRangeEnd = 352039, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(ActorDataV04 persistence, ISaveReferenceTranslation lookups)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(lookups);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SlimeModel.NativeMethodInfoPtr_Pull_Public_Void_ActorDataV04_ISaveReferenceTranslation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011869 RID: 71785 RVA: 0x00095F38 File Offset: 0x00094138
		public SlimeModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A6E RID: 23150
		// (get) Token: 0x0601186A RID: 71786 RVA: 0x0046D4F8 File Offset: 0x0046B6F8
		// (set) Token: 0x0601186B RID: 71787 RVA: 0x00095F41 File Offset: 0x00094141
		public unsafe float4 Emotions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_Emotions);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_Emotions)) = value;
			}
		}

		// Token: 0x17005A6F RID: 23151
		// (get) Token: 0x0601186C RID: 71788 RVA: 0x0046D520 File Offset: 0x0046B720
		// (set) Token: 0x0601186D RID: 71789 RVA: 0x00095F5C File Offset: 0x0009415C
		public Nullable<double> disabledAtTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_disabledAtTime);
				return new Nullable<double>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_disabledAtTime), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<double>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17005A70 RID: 23152
		// (get) Token: 0x0601186E RID: 71790 RVA: 0x0046D550 File Offset: 0x0046B750
		// (set) Token: 0x0601186F RID: 71791 RVA: 0x00095F8A File Offset: 0x0009418A
		public unsafe bool isFeral
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_isFeral);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_isFeral)) = value;
			}
		}

		// Token: 0x17005A71 RID: 23153
		// (get) Token: 0x06011870 RID: 71792 RVA: 0x0046D578 File Offset: 0x0046B778
		// (set) Token: 0x06011871 RID: 71793 RVA: 0x00095FA5 File Offset: 0x000941A5
		public unsafe bool isGlitch
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_isGlitch);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_isGlitch)) = value;
			}
		}

		// Token: 0x17005A72 RID: 23154
		// (get) Token: 0x06011872 RID: 71794 RVA: 0x0046D5A0 File Offset: 0x0046B7A0
		// (set) Token: 0x06011873 RID: 71795 RVA: 0x00095FC0 File Offset: 0x000941C0
		public unsafe bool isSleeping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_isSleeping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_isSleeping)) = value;
			}
		}

		// Token: 0x17005A73 RID: 23155
		// (get) Token: 0x06011874 RID: 71796 RVA: 0x0046D5C8 File Offset: 0x0046B7C8
		// (set) Token: 0x06011875 RID: 71797 RVA: 0x00095FDB File Offset: 0x000941DB
		public unsafe bool isStatue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_isStatue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_isStatue)) = value;
			}
		}

		// Token: 0x17005A74 RID: 23156
		// (get) Token: 0x06011876 RID: 71798 RVA: 0x0046D5F0 File Offset: 0x0046B7F0
		// (set) Token: 0x06011877 RID: 71799 RVA: 0x00095FF6 File Offset: 0x000941F6
		public unsafe double spawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_spawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_spawnTime)) = value;
			}
		}

		// Token: 0x17005A75 RID: 23157
		// (get) Token: 0x06011878 RID: 71800 RVA: 0x0046D618 File Offset: 0x0046B818
		// (set) Token: 0x06011879 RID: 71801 RVA: 0x00096011 File Offset: 0x00094211
		public unsafe bool spawnTimeSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_spawnTimeSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_spawnTimeSet)) = value;
			}
		}

		// Token: 0x17005A76 RID: 23158
		// (get) Token: 0x0601187A RID: 71802 RVA: 0x0046D640 File Offset: 0x0046B840
		// (set) Token: 0x0601187B RID: 71803 RVA: 0x0009602C File Offset: 0x0009422C
		public unsafe List<IdentifiableType> fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A77 RID: 23159
		// (get) Token: 0x0601187C RID: 71804 RVA: 0x0046D670 File Offset: 0x0046B870
		// (set) Token: 0x0601187D RID: 71805 RVA: 0x0009604B File Offset: 0x0009424B
		public unsafe SlimeAppearance.AppearanceSaveSet firstAppearanceSaveSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_firstAppearanceSaveSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_firstAppearanceSaveSet)) = value;
			}
		}

		// Token: 0x17005A78 RID: 23160
		// (get) Token: 0x0601187E RID: 71806 RVA: 0x0046D698 File Offset: 0x0046B898
		// (set) Token: 0x0601187F RID: 71807 RVA: 0x00096066 File Offset: 0x00094266
		public unsafe SlimeAppearance.AppearanceSaveSet secondAppearanceSaveSet
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_secondAppearanceSaveSet);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_secondAppearanceSaveSet)) = value;
			}
		}

		// Token: 0x17005A79 RID: 23161
		// (get) Token: 0x06011880 RID: 71808 RVA: 0x0046D6C0 File Offset: 0x0046B8C0
		// (set) Token: 0x06011881 RID: 71809 RVA: 0x00096081 File Offset: 0x00094281
		public unsafe SlimeDefinition RadiantBaseType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_RadiantBaseType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_RadiantBaseType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A7A RID: 23162
		// (get) Token: 0x06011882 RID: 71810 RVA: 0x0046D6F0 File Offset: 0x0046B8F0
		// (set) Token: 0x06011883 RID: 71811 RVA: 0x000960A0 File Offset: 0x000942A0
		public unsafe bool IsCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_IsCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SlimeModel.NativeFieldInfoPtr_IsCollected)) = value;
			}
		}

		// Token: 0x0400B62B RID: 46635
		private static readonly IntPtr NativeFieldInfoPtr_Emotions;

		// Token: 0x0400B62C RID: 46636
		private static readonly IntPtr NativeFieldInfoPtr_disabledAtTime;

		// Token: 0x0400B62D RID: 46637
		private static readonly IntPtr NativeFieldInfoPtr_isFeral;

		// Token: 0x0400B62E RID: 46638
		private static readonly IntPtr NativeFieldInfoPtr_isGlitch;

		// Token: 0x0400B62F RID: 46639
		private static readonly IntPtr NativeFieldInfoPtr_isSleeping;

		// Token: 0x0400B630 RID: 46640
		private static readonly IntPtr NativeFieldInfoPtr_isStatue;

		// Token: 0x0400B631 RID: 46641
		private static readonly IntPtr NativeFieldInfoPtr_spawnTime;

		// Token: 0x0400B632 RID: 46642
		private static readonly IntPtr NativeFieldInfoPtr_spawnTimeSet;

		// Token: 0x0400B633 RID: 46643
		private static readonly IntPtr NativeFieldInfoPtr_fashions;

		// Token: 0x0400B634 RID: 46644
		private static readonly IntPtr NativeFieldInfoPtr_firstAppearanceSaveSet;

		// Token: 0x0400B635 RID: 46645
		private static readonly IntPtr NativeFieldInfoPtr_secondAppearanceSaveSet;

		// Token: 0x0400B636 RID: 46646
		private static readonly IntPtr NativeFieldInfoPtr_RadiantBaseType;

		// Token: 0x0400B637 RID: 46647
		private static readonly IntPtr NativeFieldInfoPtr_IsCollected;

		// Token: 0x0400B638 RID: 46648
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRadiant_Public_get_Boolean_0;

		// Token: 0x0400B639 RID: 46649
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B63A RID: 46650
		private static readonly IntPtr NativeMethodInfoPtr_InitializeEmotions_Public_Void_float4_0;

		// Token: 0x0400B63B RID: 46651
		private static readonly IntPtr NativeMethodInfoPtr_GetAmmoMetadata_Public_Virtual_AmmoMetadata_0;

		// Token: 0x0400B63C RID: 46652
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_ActorDataV04_ILoadReferenceTranslation_0;

		// Token: 0x0400B63D RID: 46653
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_ActorDataV04_ISaveReferenceTranslation_0;
	}
}
