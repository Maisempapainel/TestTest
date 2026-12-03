using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000434 RID: 1076
	public static class GadgetOverlapHelpers : Il2CppSystem.Object
	{
		// Token: 0x06005DCE RID: 24014 RVA: 0x00208D44 File Offset: 0x00206F44
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetOverlapHelpers()
		{
			Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "GadgetOverlapHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr);
			GadgetOverlapHelpers.NativeMethodInfoPtr_IsGadgetOverlapping_Public_Static_Boolean_Transform_Collider_IdentifiableType_Single_LayerMask_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, 100675454);
			GadgetOverlapHelpers.NativeMethodInfoPtr_IsGadgetOverlapping_Public_Static_Boolean_Transform_Collider_IdentifiableType_byref_GadgetOverlapInfo_Single_LayerMask_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, 100675455);
			GadgetOverlapHelpers.NativeMethodInfoPtr_IsBoxColliderOverlapping_Private_Static_Boolean_Transform_BoxCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, 100675456);
			GadgetOverlapHelpers.NativeMethodInfoPtr_IsSphereColliderOverlapping_Private_Static_Boolean_Transform_SphereCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, 100675457);
			GadgetOverlapHelpers.NativeMethodInfoPtr_IsCapsuleColliderOverlapping_Private_Static_Boolean_Transform_CapsuleCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, 100675458);
			GadgetOverlapHelpers.NativeMethodInfoPtr_IsMeshColliderOverlapping_Private_Static_Boolean_Transform_MeshCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, 100675459);
			GadgetOverlapHelpers.NativeMethodInfoPtr_IsOverlappingExtraSlimeSpaceCheck_Private_Static_Boolean_Transform_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, 100675460);
			GadgetOverlapHelpers.NativeMethodInfoPtr_RemoveGadgetIgnoredColliders_Private_Static_Void_byref_GadgetOverlapInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, 100675461);
			GadgetOverlapHelpers.NativeMethodInfoPtr_RemoveGadgetColliders_Private_Static_Void_Transform_byref_GadgetOverlapInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, 100675462);
		}

		// Token: 0x06005DCF RID: 24015 RVA: 0x00208E28 File Offset: 0x00207028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140237, XrefRangeEnd = 140242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGadgetOverlapping(Transform gadgetTransform, Collider bounds, IdentifiableType identifiableType, float overlapPlacementFloorTolerance = 0f, LayerMask overlapLayerMask = default(LayerMask), bool skipIgnored = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetTransform);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bounds);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identifiableType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapPlacementFloorTolerance;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapLayerMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipIgnored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.NativeMethodInfoPtr_IsGadgetOverlapping_Public_Static_Boolean_Transform_Collider_IdentifiableType_Single_LayerMask_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DD0 RID: 24016 RVA: 0x00208EB8 File Offset: 0x002070B8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 140352, RefRangeEnd = 140355, XrefRangeStart = 140242, XrefRangeEnd = 140352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGadgetOverlapping(Transform gadgetTransform, Collider bounds, IdentifiableType identifiableType, ref GadgetOverlapInfo overlapInfo, float overlapPlacementFloorTolerance = 0f, LayerMask overlapLayerMask = default(LayerMask), bool skipIgnored = false)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetTransform);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bounds);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identifiableType);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(overlapInfo));
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapPlacementFloorTolerance;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapLayerMask;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipIgnored;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.NativeMethodInfoPtr_IsGadgetOverlapping_Public_Static_Boolean_Transform_Collider_IdentifiableType_byref_GadgetOverlapInfo_Single_LayerMask_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DD1 RID: 24017 RVA: 0x00208F60 File Offset: 0x00207160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140355, XrefRangeEnd = 140372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsBoxColliderOverlapping(Transform gadgetTransform, BoxCollider boxCollider, Vector3 overlapCheckVerticalOffset, LayerMask overlapLayerMask, bool skipIgnored, ref GadgetOverlapInfo overlapInfo)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetTransform);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(boxCollider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapCheckVerticalOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapLayerMask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipIgnored;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(overlapInfo));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.NativeMethodInfoPtr_IsBoxColliderOverlapping_Private_Static_Boolean_Transform_BoxCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DD2 RID: 24018 RVA: 0x00208FF8 File Offset: 0x002071F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140372, XrefRangeEnd = 140414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsSphereColliderOverlapping(Transform gadgetTransform, SphereCollider sphereCollider, Vector3 overlapCheckVerticalOffset, LayerMask overlapLayerMask, bool skipIgnored, ref GadgetOverlapInfo overlapInfo)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetTransform);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sphereCollider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapCheckVerticalOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapLayerMask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipIgnored;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(overlapInfo));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.NativeMethodInfoPtr_IsSphereColliderOverlapping_Private_Static_Boolean_Transform_SphereCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DD3 RID: 24019 RVA: 0x00209090 File Offset: 0x00207290
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140467, RefRangeEnd = 140468, XrefRangeStart = 140414, XrefRangeEnd = 140467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsCapsuleColliderOverlapping(Transform gadgetTransform, CapsuleCollider capsuleCollider, Vector3 overlapCheckVerticalOffset, LayerMask overlapLayerMask, bool skipIgnored, ref GadgetOverlapInfo overlapInfo)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetTransform);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(capsuleCollider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapCheckVerticalOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapLayerMask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipIgnored;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(overlapInfo));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.NativeMethodInfoPtr_IsCapsuleColliderOverlapping_Private_Static_Boolean_Transform_CapsuleCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DD4 RID: 24020 RVA: 0x00209128 File Offset: 0x00207328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140468, XrefRangeEnd = 140498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsMeshColliderOverlapping(Transform gadgetTransform, MeshCollider meshCollider, Vector3 overlapCheckVerticalOffset, LayerMask overlapLayerMask, bool skipIgnored, ref GadgetOverlapInfo overlapInfo)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetTransform);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(meshCollider);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapCheckVerticalOffset;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapLayerMask;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipIgnored;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(overlapInfo));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.NativeMethodInfoPtr_IsMeshColliderOverlapping_Private_Static_Boolean_Transform_MeshCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DD5 RID: 24021 RVA: 0x002091C0 File Offset: 0x002073C0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 140506, RefRangeEnd = 140513, XrefRangeStart = 140498, XrefRangeEnd = 140506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsOverlappingExtraSlimeSpaceCheck(Transform gadgetTransform, Vector3 topPosition, LayerMask overlapLayerMask, bool skipIgnored, ref GadgetOverlapInfo overlapInfo)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetTransform);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref topPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overlapLayerMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipIgnored;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(overlapInfo));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.NativeMethodInfoPtr_IsOverlappingExtraSlimeSpaceCheck_Private_Static_Boolean_Transform_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DD6 RID: 24022 RVA: 0x00209244 File Offset: 0x00207444
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 140525, RefRangeEnd = 140533, XrefRangeStart = 140513, XrefRangeEnd = 140525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveGadgetIgnoredColliders(ref GadgetOverlapInfo overlapInfo)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(overlapInfo));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.NativeMethodInfoPtr_RemoveGadgetIgnoredColliders_Private_Static_Void_byref_GadgetOverlapInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DD7 RID: 24023 RVA: 0x00209280 File Offset: 0x00207480
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 140537, RefRangeEnd = 140545, XrefRangeStart = 140533, XrefRangeEnd = 140537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveGadgetColliders(Transform gadgetTransform, ref GadgetOverlapInfo overlapInfo)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetTransform);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(overlapInfo));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.NativeMethodInfoPtr_RemoveGadgetColliders_Private_Static_Void_Transform_byref_GadgetOverlapInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DD8 RID: 24024 RVA: 0x00033035 File Offset: 0x00031235
		public GadgetOverlapHelpers(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003D69 RID: 15721
		private static readonly IntPtr NativeMethodInfoPtr_IsGadgetOverlapping_Public_Static_Boolean_Transform_Collider_IdentifiableType_Single_LayerMask_Boolean_0;

		// Token: 0x04003D6A RID: 15722
		private static readonly IntPtr NativeMethodInfoPtr_IsGadgetOverlapping_Public_Static_Boolean_Transform_Collider_IdentifiableType_byref_GadgetOverlapInfo_Single_LayerMask_Boolean_0;

		// Token: 0x04003D6B RID: 15723
		private static readonly IntPtr NativeMethodInfoPtr_IsBoxColliderOverlapping_Private_Static_Boolean_Transform_BoxCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0;

		// Token: 0x04003D6C RID: 15724
		private static readonly IntPtr NativeMethodInfoPtr_IsSphereColliderOverlapping_Private_Static_Boolean_Transform_SphereCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0;

		// Token: 0x04003D6D RID: 15725
		private static readonly IntPtr NativeMethodInfoPtr_IsCapsuleColliderOverlapping_Private_Static_Boolean_Transform_CapsuleCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0;

		// Token: 0x04003D6E RID: 15726
		private static readonly IntPtr NativeMethodInfoPtr_IsMeshColliderOverlapping_Private_Static_Boolean_Transform_MeshCollider_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0;

		// Token: 0x04003D6F RID: 15727
		private static readonly IntPtr NativeMethodInfoPtr_IsOverlappingExtraSlimeSpaceCheck_Private_Static_Boolean_Transform_Vector3_LayerMask_Boolean_byref_GadgetOverlapInfo_0;

		// Token: 0x04003D70 RID: 15728
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGadgetIgnoredColliders_Private_Static_Void_byref_GadgetOverlapInfo_0;

		// Token: 0x04003D71 RID: 15729
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGadgetColliders_Private_Static_Void_Transform_byref_GadgetOverlapInfo_0;

		// Token: 0x0200135C RID: 4956
		[ObfuscatedName("MonomiPark.SlimeRancher.World.GadgetOverlapHelpers+<>c__DisplayClass3_0")]
		public sealed class __c__DisplayClass3_0 : Il2CppSystem.Object
		{
			// Token: 0x0601648D RID: 91277 RVA: 0x005558BC File Offset: 0x00553ABC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass3_0()
			{
				Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass3_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass3_0>.NativeClassPtr);
				GadgetOverlapHelpers.__c__DisplayClass3_0.NativeFieldInfoPtr_r = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass3_0>.NativeClassPtr, "r");
				GadgetOverlapHelpers.__c__DisplayClass3_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass3_0>.NativeClassPtr, 100675463);
				GadgetOverlapHelpers.__c__DisplayClass3_0.NativeMethodInfoPtr__IsSphereColliderOverlapping_b__0_Internal_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass3_0>.NativeClassPtr, 100675464);
			}

			// Token: 0x0601648E RID: 91278 RVA: 0x00555924 File Offset: 0x00553B24
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass3_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass3_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.__c__DisplayClass3_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601648F RID: 91279 RVA: 0x00555960 File Offset: 0x00553B60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140235, XrefRangeEnd = 140236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _IsSphereColliderOverlapping_b__0(int xyz)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref xyz;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.__c__DisplayClass3_0.NativeMethodInfoPtr__IsSphereColliderOverlapping_b__0_Internal_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016490 RID: 91280 RVA: 0x000BD5AE File Offset: 0x000BB7AE
			public __c__DisplayClass3_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700738F RID: 29583
			// (get) Token: 0x06016491 RID: 91281 RVA: 0x005559AC File Offset: 0x00553BAC
			// (set) Token: 0x06016492 RID: 91282 RVA: 0x000BD5B7 File Offset: 0x000BB7B7
			public unsafe Vector3 r
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOverlapHelpers.__c__DisplayClass3_0.NativeFieldInfoPtr_r);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOverlapHelpers.__c__DisplayClass3_0.NativeFieldInfoPtr_r)) = value;
				}
			}

			// Token: 0x0400E811 RID: 59409
			private static readonly IntPtr NativeFieldInfoPtr_r;

			// Token: 0x0400E812 RID: 59410
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E813 RID: 59411
			private static readonly IntPtr NativeMethodInfoPtr__IsSphereColliderOverlapping_b__0_Internal_Single_Int32_0;
		}

		// Token: 0x0200135D RID: 4957
		[ObfuscatedName("MonomiPark.SlimeRancher.World.GadgetOverlapHelpers+<>c__DisplayClass4_0")]
		public sealed class __c__DisplayClass4_0 : Il2CppSystem.Object
		{
			// Token: 0x06016493 RID: 91283 RVA: 0x005559D4 File Offset: 0x00553BD4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass4_0()
			{
				Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass4_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetOverlapHelpers>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass4_0>.NativeClassPtr);
				GadgetOverlapHelpers.__c__DisplayClass4_0.NativeFieldInfoPtr_capsuleCollider = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass4_0>.NativeClassPtr, "capsuleCollider");
				GadgetOverlapHelpers.__c__DisplayClass4_0.NativeFieldInfoPtr_r = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass4_0>.NativeClassPtr, "r");
				GadgetOverlapHelpers.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass4_0>.NativeClassPtr, 100675465);
				GadgetOverlapHelpers.__c__DisplayClass4_0.NativeMethodInfoPtr__IsCapsuleColliderOverlapping_b__0_Internal_Single_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass4_0>.NativeClassPtr, 100675466);
			}

			// Token: 0x06016494 RID: 91284 RVA: 0x00555A50 File Offset: 0x00553C50
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass4_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetOverlapHelpers.__c__DisplayClass4_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016495 RID: 91285 RVA: 0x00555A8C File Offset: 0x00553C8C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140236, XrefRangeEnd = 140237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _IsCapsuleColliderOverlapping_b__0(int xyz)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref xyz;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapHelpers.__c__DisplayClass4_0.NativeMethodInfoPtr__IsCapsuleColliderOverlapping_b__0_Internal_Single_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06016496 RID: 91286 RVA: 0x000BD5D2 File Offset: 0x000BB7D2
			public __c__DisplayClass4_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007390 RID: 29584
			// (get) Token: 0x06016497 RID: 91287 RVA: 0x00555AD8 File Offset: 0x00553CD8
			// (set) Token: 0x06016498 RID: 91288 RVA: 0x000BD5DB File Offset: 0x000BB7DB
			public unsafe CapsuleCollider capsuleCollider
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOverlapHelpers.__c__DisplayClass4_0.NativeFieldInfoPtr_capsuleCollider);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CapsuleCollider>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOverlapHelpers.__c__DisplayClass4_0.NativeFieldInfoPtr_capsuleCollider), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007391 RID: 29585
			// (get) Token: 0x06016499 RID: 91289 RVA: 0x00555B08 File Offset: 0x00553D08
			// (set) Token: 0x0601649A RID: 91290 RVA: 0x000BD5FA File Offset: 0x000BB7FA
			public unsafe Vector3 r
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOverlapHelpers.__c__DisplayClass4_0.NativeFieldInfoPtr_r);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOverlapHelpers.__c__DisplayClass4_0.NativeFieldInfoPtr_r)) = value;
				}
			}

			// Token: 0x0400E814 RID: 59412
			private static readonly IntPtr NativeFieldInfoPtr_capsuleCollider;

			// Token: 0x0400E815 RID: 59413
			private static readonly IntPtr NativeFieldInfoPtr_r;

			// Token: 0x0400E816 RID: 59414
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E817 RID: 59415
			private static readonly IntPtr NativeMethodInfoPtr__IsCapsuleColliderOverlapping_b__0_Internal_Single_Int32_0;
		}
	}
}
