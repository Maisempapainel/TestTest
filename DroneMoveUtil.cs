using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Splines;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BE9 RID: 3049
	public static class DroneMoveUtil : Il2CppSystem.Object
	{
		// Token: 0x0600F88B RID: 63627 RVA: 0x004005A4 File Offset: 0x003FE7A4
		// Note: this type is marked as 'beforefieldinit'.
		static DroneMoveUtil()
		{
			Il2CppClassPointerStore<DroneMoveUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneMoveUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneMoveUtil>.NativeClassPtr);
			DroneMoveUtil.NativeMethodInfoPtr_CreateSingleSegmentSpline_Public_Static_Void_Spline_Vector3_Vector3_Vector3_Vector3_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMoveUtil>.NativeClassPtr, 100693838);
			DroneMoveUtil.NativeMethodInfoPtr_CreateSingleSegmentSplineWithRandomHandles_Public_Static_Void_Spline_Vector3_Vector3_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMoveUtil>.NativeClassPtr, 100693839);
			DroneMoveUtil.NativeMethodInfoPtr_GenerateRandomHandlePosition_Public_Static_Vector3_Vector3_Vector3_Vector3_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMoveUtil>.NativeClassPtr, 100693840);
		}

		// Token: 0x0600F88C RID: 63628 RVA: 0x00400610 File Offset: 0x003FE810
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 316812, RefRangeEnd = 316813, XrefRangeStart = 316785, XrefRangeEnd = 316812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateSingleSegmentSpline(Spline spline, Vector3 startWorldPosition, Vector3 endWorldPosition, Vector3 startHandleWorldDir, Vector3 endHandleWorldDir, float startHandleLengthRatio = 0.3f, float endHandleLengthRatio = 0.3f)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(spline);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startWorldPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endWorldPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startHandleWorldDir;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endHandleWorldDir;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startHandleLengthRatio;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endHandleLengthRatio;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMoveUtil.NativeMethodInfoPtr_CreateSingleSegmentSpline_Public_Static_Void_Spline_Vector3_Vector3_Vector3_Vector3_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F88D RID: 63629 RVA: 0x0040069C File Offset: 0x003FE89C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 316842, RefRangeEnd = 316844, XrefRangeStart = 316813, XrefRangeEnd = 316842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateSingleSegmentSplineWithRandomHandles(Spline spline, Vector3 startWorldPosition, Vector3 endWorldPosition, float handleDirectionLengthMultiplier, float handleDistanceMin = 0f, float handleDistanceMax = 1f, float handleAngleMin = 0f, float handleAngleMax = 360f)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(spline);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startWorldPosition;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endWorldPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleDirectionLengthMultiplier;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleDistanceMin;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleDistanceMax;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleAngleMin;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleAngleMax;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMoveUtil.NativeMethodInfoPtr_CreateSingleSegmentSplineWithRandomHandles_Public_Static_Void_Spline_Vector3_Vector3_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F88E RID: 63630 RVA: 0x00400734 File Offset: 0x003FE934
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 316849, RefRangeEnd = 316851, XrefRangeStart = 316844, XrefRangeEnd = 316849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 GenerateRandomHandlePosition(Vector3 point, Vector3 direction, Vector3 normal, float length, float handleDirectionLengthMultiplier = 1f, float handleDistanceMin = 0f, float handleDistanceMax = 1f, float handleAngleMin = 0f, float handleAngleMax = 360f)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref point;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref direction;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref normal;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleDirectionLengthMultiplier;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleDistanceMin;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleDistanceMax;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleAngleMin;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handleAngleMax;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMoveUtil.NativeMethodInfoPtr_GenerateRandomHandlePosition_Public_Static_Vector3_Vector3_Vector3_Vector3_Single_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F88F RID: 63631 RVA: 0x000857CC File Offset: 0x000839CC
		public DroneMoveUtil(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A14D RID: 41293
		private static readonly IntPtr NativeMethodInfoPtr_CreateSingleSegmentSpline_Public_Static_Void_Spline_Vector3_Vector3_Vector3_Vector3_Single_Single_0;

		// Token: 0x0400A14E RID: 41294
		private static readonly IntPtr NativeMethodInfoPtr_CreateSingleSegmentSplineWithRandomHandles_Public_Static_Void_Spline_Vector3_Vector3_Single_Single_Single_Single_Single_0;

		// Token: 0x0400A14F RID: 41295
		private static readonly IntPtr NativeMethodInfoPtr_GenerateRandomHandlePosition_Public_Static_Vector3_Vector3_Vector3_Vector3_Single_Single_Single_Single_Single_Single_0;
	}
}
