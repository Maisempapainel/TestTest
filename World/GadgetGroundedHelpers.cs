using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000432 RID: 1074
	public static class GadgetGroundedHelpers : Il2CppSystem.Object
	{
		// Token: 0x06005DC0 RID: 24000 RVA: 0x00208A1C File Offset: 0x00206C1C
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetGroundedHelpers()
		{
			Il2CppClassPointerStore<GadgetGroundedHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "GadgetGroundedHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetGroundedHelpers>.NativeClassPtr);
			GadgetGroundedHelpers.NativeFieldInfoPtr_GROUNDED_CHECK_RAY_MASK = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetGroundedHelpers>.NativeClassPtr, "GROUNDED_CHECK_RAY_MASK");
			GadgetGroundedHelpers.NativeMethodInfoPtr_CreateGroundedCheckVertices_Public_Static_Il2CppStructArray_1_Vector3_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetGroundedHelpers>.NativeClassPtr, 100675447);
			GadgetGroundedHelpers.NativeMethodInfoPtr_IsGrounded_Public_Static_Boolean_Collider_IEnumerable_1_Vector3_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetGroundedHelpers>.NativeClassPtr, 100675448);
		}

		// Token: 0x06005DC1 RID: 24001 RVA: 0x00208A88 File Offset: 0x00206C88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140083, RefRangeEnd = 140084, XrefRangeStart = 140059, XrefRangeEnd = 140083, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<Vector3> CreateGroundedCheckVertices(Collider collider)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetGroundedHelpers.NativeMethodInfoPtr_CreateGroundedCheckVertices_Public_Static_Il2CppStructArray_1_Vector3_Collider_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<Vector3>>(intPtr3) : null;
		}

		// Token: 0x06005DC2 RID: 24002 RVA: 0x00208ACC File Offset: 0x00206CCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 140117, RefRangeEnd = 140118, XrefRangeStart = 140084, XrefRangeEnd = 140117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsGrounded(Collider bounds, IEnumerable<Vector3> vertices, float groundedCheckAdjustment = 0.2f, float groundedRaycastDistance = 0.5f)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(bounds);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vertices);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref groundedCheckAdjustment;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref groundedRaycastDistance;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetGroundedHelpers.NativeMethodInfoPtr_IsGrounded_Public_Static_Boolean_Collider_IEnumerable_1_Vector3_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06005DC3 RID: 24003 RVA: 0x00033003 File Offset: 0x00031203
		public GadgetGroundedHelpers(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E1A RID: 7706
		// (get) Token: 0x06005DC4 RID: 24004 RVA: 0x00208B3C File Offset: 0x00206D3C
		// (set) Token: 0x06005DC5 RID: 24005 RVA: 0x0003300C File Offset: 0x0003120C
		public unsafe static int GROUNDED_CHECK_RAY_MASK
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(GadgetGroundedHelpers.NativeFieldInfoPtr_GROUNDED_CHECK_RAY_MASK, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetGroundedHelpers.NativeFieldInfoPtr_GROUNDED_CHECK_RAY_MASK, (void*)(&value));
			}
		}

		// Token: 0x04003D61 RID: 15713
		private static readonly IntPtr NativeFieldInfoPtr_GROUNDED_CHECK_RAY_MASK;

		// Token: 0x04003D62 RID: 15714
		private static readonly IntPtr NativeMethodInfoPtr_CreateGroundedCheckVertices_Public_Static_Il2CppStructArray_1_Vector3_Collider_0;

		// Token: 0x04003D63 RID: 15715
		private static readonly IntPtr NativeMethodInfoPtr_IsGrounded_Public_Static_Boolean_Collider_IEnumerable_1_Vector3_Single_Single_0;
	}
}
