using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C10 RID: 3088
	public static class OrientationUtil : Il2CppSystem.Object
	{
		// Token: 0x0600FC24 RID: 64548 RVA: 0x0040C06C File Offset: 0x0040A26C
		// Note: this type is marked as 'beforefieldinit'.
		static OrientationUtil()
		{
			Il2CppClassPointerStore<OrientationUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "OrientationUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OrientationUtil>.NativeClassPtr);
			OrientationUtil.NativeFieldInfoPtr_DRONE_RADIUS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil>.NativeClassPtr, "DRONE_RADIUS");
			OrientationUtil.NativeMethodInfoPtr_GetTargetOrientationCatcher_Public_Static_CatcherOrientation_GameObject_LayerMask_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil>.NativeClassPtr, 100694238);
			OrientationUtil.NativeMethodInfoPtr_GetTargetOrientationsGather_Public_Static_IEnumerable_1_Orientation_GameObject_Int32_Single_Single_Single_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil>.NativeClassPtr, 100694239);
			OrientationUtil.NativeMethodInfoPtr_SpaceIsClearForDrone_Public_Static_Boolean_Vector3_LayerMask_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil>.NativeClassPtr, 100694240);
		}

		// Token: 0x0600FC25 RID: 64549 RVA: 0x0040C0EC File Offset: 0x0040A2EC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 319978, RefRangeEnd = 319983, XrefRangeStart = 319938, XrefRangeEnd = 319978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CatcherOrientation GetTargetOrientationCatcher(GameObject source, LayerMask avoidanceMask, float clearRadius)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avoidanceMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearRadius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil.NativeMethodInfoPtr_GetTargetOrientationCatcher_Public_Static_CatcherOrientation_GameObject_LayerMask_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CatcherOrientation>(intPtr3) : null;
		}

		// Token: 0x0600FC26 RID: 64550 RVA: 0x0040C14C File Offset: 0x0040A34C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 319989, RefRangeEnd = 319996, XrefRangeStart = 319983, XrefRangeEnd = 319989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Orientation> GetTargetOrientationsGather(GameObject source, int attempts, float distHor, float distVer, float clearRadius, LayerMask avoidanceMask)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attempts;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distHor;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distVer;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clearRadius;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avoidanceMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil.NativeMethodInfoPtr_GetTargetOrientationsGather_Public_Static_IEnumerable_1_Orientation_GameObject_Int32_Single_Single_Single_LayerMask_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x0600FC27 RID: 64551 RVA: 0x0040C1D8 File Offset: 0x0040A3D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320001, RefRangeEnd = 320002, XrefRangeStart = 319996, XrefRangeEnd = 320001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool SpaceIsClearForDrone(Vector3 pos, LayerMask avoidanceMask, float radius)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avoidanceMask;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref radius;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil.NativeMethodInfoPtr_SpaceIsClearForDrone_Public_Static_Boolean_Vector3_LayerMask_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC28 RID: 64552 RVA: 0x00087754 File Offset: 0x00085954
		public OrientationUtil(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005162 RID: 20834
		// (get) Token: 0x0600FC29 RID: 64553 RVA: 0x0040C234 File Offset: 0x0040A434
		// (set) Token: 0x0600FC2A RID: 64554 RVA: 0x0008775D File Offset: 0x0008595D
		public unsafe static float DRONE_RADIUS
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(OrientationUtil.NativeFieldInfoPtr_DRONE_RADIUS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OrientationUtil.NativeFieldInfoPtr_DRONE_RADIUS, (void*)(&value));
			}
		}

		// Token: 0x0400A3B8 RID: 41912
		private static readonly IntPtr NativeFieldInfoPtr_DRONE_RADIUS;

		// Token: 0x0400A3B9 RID: 41913
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientationCatcher_Public_Static_CatcherOrientation_GameObject_LayerMask_Single_0;

		// Token: 0x0400A3BA RID: 41914
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientationsGather_Public_Static_IEnumerable_1_Orientation_GameObject_Int32_Single_Single_Single_LayerMask_0;

		// Token: 0x0400A3BB RID: 41915
		private static readonly IntPtr NativeMethodInfoPtr_SpaceIsClearForDrone_Public_Static_Boolean_Vector3_LayerMask_Single_0;

		// Token: 0x0200179A RID: 6042
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.OrientationUtil+<GetTargetOrientationsGather>d__2")]
		public sealed class _GetTargetOrientationsGather_d__2 : Il2CppSystem.Object
		{
			// Token: 0x060193E8 RID: 103400 RVA: 0x005E4FC4 File Offset: 0x005E31C4
			// Note: this type is marked as 'beforefieldinit'.
			static _GetTargetOrientationsGather_d__2()
			{
				Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OrientationUtil>.NativeClassPtr, "<GetTargetOrientationsGather>d__2");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr);
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<>1__state");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<>2__current");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<>l__initialThreadId");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_attempts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "attempts");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__attempts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<>3__attempts");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_distHor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "distHor");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__distHor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<>3__distHor");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_distVer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "distVer");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__distVer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<>3__distVer");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "source");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<>3__source");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_avoidanceMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "avoidanceMask");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__avoidanceMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<>3__avoidanceMask");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_clearRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "clearRadius");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__clearRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<>3__clearRadius");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr__angle_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<angle>5__2");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr__delta_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<delta>5__3");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr__ii_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, "<ii>5__4");
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, 100694241);
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, 100694242);
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, 100694243);
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, 100694244);
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, 100694245);
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, 100694246);
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, 100694247);
				OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr, 100694248);
			}

			// Token: 0x060193E9 RID: 103401 RVA: 0x005E51F8 File Offset: 0x005E33F8
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetTargetOrientationsGather_d__2(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OrientationUtil._GetTargetOrientationsGather_d__2>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193EA RID: 103402 RVA: 0x005E5240 File Offset: 0x005E3440
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060193EB RID: 103403 RVA: 0x005E5274 File Offset: 0x005E3474
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319903, XrefRangeEnd = 319925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700811F RID: 33055
			// (get) Token: 0x060193EC RID: 103404 RVA: 0x005E52B0 File Offset: 0x005E34B0
			public unsafe Orientation Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr3) : null;
				}
			}

			// Token: 0x060193ED RID: 103405 RVA: 0x005E52F0 File Offset: 0x005E34F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319925, XrefRangeEnd = 319930, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17008120 RID: 33056
			// (get) Token: 0x060193EE RID: 103406 RVA: 0x005E5324 File Offset: 0x005E3524
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060193EF RID: 103407 RVA: 0x005E5364 File Offset: 0x005E3564
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319930, XrefRangeEnd = 319938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Orientation> System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Orientation>>(intPtr3) : null;
			}

			// Token: 0x060193F0 RID: 103408 RVA: 0x005E53A4 File Offset: 0x005E35A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OrientationUtil._GetTargetOrientationsGather_d__2.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x060193F1 RID: 103409 RVA: 0x000D30F9 File Offset: 0x000D12F9
			public _GetTargetOrientationsGather_d__2(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700810D RID: 33037
			// (get) Token: 0x060193F2 RID: 103410 RVA: 0x005E53E4 File Offset: 0x005E35E4
			// (set) Token: 0x060193F3 RID: 103411 RVA: 0x000D3102 File Offset: 0x000D1302
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x1700810E RID: 33038
			// (get) Token: 0x060193F4 RID: 103412 RVA: 0x005E540C File Offset: 0x005E360C
			// (set) Token: 0x060193F5 RID: 103413 RVA: 0x000D311D File Offset: 0x000D131D
			public unsafe Orientation __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700810F RID: 33039
			// (get) Token: 0x060193F6 RID: 103414 RVA: 0x005E543C File Offset: 0x005E363C
			// (set) Token: 0x060193F7 RID: 103415 RVA: 0x000D313C File Offset: 0x000D133C
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x17008110 RID: 33040
			// (get) Token: 0x060193F8 RID: 103416 RVA: 0x005E5464 File Offset: 0x005E3664
			// (set) Token: 0x060193F9 RID: 103417 RVA: 0x000D3157 File Offset: 0x000D1357
			public unsafe int attempts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_attempts);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_attempts)) = value;
				}
			}

			// Token: 0x17008111 RID: 33041
			// (get) Token: 0x060193FA RID: 103418 RVA: 0x005E548C File Offset: 0x005E368C
			// (set) Token: 0x060193FB RID: 103419 RVA: 0x000D3172 File Offset: 0x000D1372
			public unsafe int __3__attempts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__attempts);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__attempts)) = value;
				}
			}

			// Token: 0x17008112 RID: 33042
			// (get) Token: 0x060193FC RID: 103420 RVA: 0x005E54B4 File Offset: 0x005E36B4
			// (set) Token: 0x060193FD RID: 103421 RVA: 0x000D318D File Offset: 0x000D138D
			public unsafe float distHor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_distHor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_distHor)) = value;
				}
			}

			// Token: 0x17008113 RID: 33043
			// (get) Token: 0x060193FE RID: 103422 RVA: 0x005E54DC File Offset: 0x005E36DC
			// (set) Token: 0x060193FF RID: 103423 RVA: 0x000D31A8 File Offset: 0x000D13A8
			public unsafe float __3__distHor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__distHor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__distHor)) = value;
				}
			}

			// Token: 0x17008114 RID: 33044
			// (get) Token: 0x06019400 RID: 103424 RVA: 0x005E5504 File Offset: 0x005E3704
			// (set) Token: 0x06019401 RID: 103425 RVA: 0x000D31C3 File Offset: 0x000D13C3
			public unsafe float distVer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_distVer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_distVer)) = value;
				}
			}

			// Token: 0x17008115 RID: 33045
			// (get) Token: 0x06019402 RID: 103426 RVA: 0x005E552C File Offset: 0x005E372C
			// (set) Token: 0x06019403 RID: 103427 RVA: 0x000D31DE File Offset: 0x000D13DE
			public unsafe float __3__distVer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__distVer);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__distVer)) = value;
				}
			}

			// Token: 0x17008116 RID: 33046
			// (get) Token: 0x06019404 RID: 103428 RVA: 0x005E5554 File Offset: 0x005E3754
			// (set) Token: 0x06019405 RID: 103429 RVA: 0x000D31F9 File Offset: 0x000D13F9
			public unsafe GameObject source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008117 RID: 33047
			// (get) Token: 0x06019406 RID: 103430 RVA: 0x005E5584 File Offset: 0x005E3784
			// (set) Token: 0x06019407 RID: 103431 RVA: 0x000D3218 File Offset: 0x000D1418
			public unsafe GameObject __3__source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__source);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__source), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008118 RID: 33048
			// (get) Token: 0x06019408 RID: 103432 RVA: 0x005E55B4 File Offset: 0x005E37B4
			// (set) Token: 0x06019409 RID: 103433 RVA: 0x000D3237 File Offset: 0x000D1437
			public unsafe LayerMask avoidanceMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_avoidanceMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_avoidanceMask)) = value;
				}
			}

			// Token: 0x17008119 RID: 33049
			// (get) Token: 0x0601940A RID: 103434 RVA: 0x005E55DC File Offset: 0x005E37DC
			// (set) Token: 0x0601940B RID: 103435 RVA: 0x000D3252 File Offset: 0x000D1452
			public unsafe LayerMask __3__avoidanceMask
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__avoidanceMask);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__avoidanceMask)) = value;
				}
			}

			// Token: 0x1700811A RID: 33050
			// (get) Token: 0x0601940C RID: 103436 RVA: 0x005E5604 File Offset: 0x005E3804
			// (set) Token: 0x0601940D RID: 103437 RVA: 0x000D326D File Offset: 0x000D146D
			public unsafe float clearRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_clearRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr_clearRadius)) = value;
				}
			}

			// Token: 0x1700811B RID: 33051
			// (get) Token: 0x0601940E RID: 103438 RVA: 0x005E562C File Offset: 0x005E382C
			// (set) Token: 0x0601940F RID: 103439 RVA: 0x000D3288 File Offset: 0x000D1488
			public unsafe float __3__clearRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__clearRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr___3__clearRadius)) = value;
				}
			}

			// Token: 0x1700811C RID: 33052
			// (get) Token: 0x06019410 RID: 103440 RVA: 0x005E5654 File Offset: 0x005E3854
			// (set) Token: 0x06019411 RID: 103441 RVA: 0x000D32A3 File Offset: 0x000D14A3
			public unsafe float _angle_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr__angle_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr__angle_5__2)) = value;
				}
			}

			// Token: 0x1700811D RID: 33053
			// (get) Token: 0x06019412 RID: 103442 RVA: 0x005E567C File Offset: 0x005E387C
			// (set) Token: 0x06019413 RID: 103443 RVA: 0x000D32BE File Offset: 0x000D14BE
			public unsafe float _delta_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr__delta_5__3);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr__delta_5__3)) = value;
				}
			}

			// Token: 0x1700811E RID: 33054
			// (get) Token: 0x06019414 RID: 103444 RVA: 0x005E56A4 File Offset: 0x005E38A4
			// (set) Token: 0x06019415 RID: 103445 RVA: 0x000D32D9 File Offset: 0x000D14D9
			public unsafe int _ii_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr__ii_5__4);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OrientationUtil._GetTargetOrientationsGather_d__2.NativeFieldInfoPtr__ii_5__4)) = value;
				}
			}

			// Token: 0x040104E6 RID: 66790
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x040104E7 RID: 66791
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x040104E8 RID: 66792
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x040104E9 RID: 66793
			private static readonly IntPtr NativeFieldInfoPtr_attempts;

			// Token: 0x040104EA RID: 66794
			private static readonly IntPtr NativeFieldInfoPtr___3__attempts;

			// Token: 0x040104EB RID: 66795
			private static readonly IntPtr NativeFieldInfoPtr_distHor;

			// Token: 0x040104EC RID: 66796
			private static readonly IntPtr NativeFieldInfoPtr___3__distHor;

			// Token: 0x040104ED RID: 66797
			private static readonly IntPtr NativeFieldInfoPtr_distVer;

			// Token: 0x040104EE RID: 66798
			private static readonly IntPtr NativeFieldInfoPtr___3__distVer;

			// Token: 0x040104EF RID: 66799
			private static readonly IntPtr NativeFieldInfoPtr_source;

			// Token: 0x040104F0 RID: 66800
			private static readonly IntPtr NativeFieldInfoPtr___3__source;

			// Token: 0x040104F1 RID: 66801
			private static readonly IntPtr NativeFieldInfoPtr_avoidanceMask;

			// Token: 0x040104F2 RID: 66802
			private static readonly IntPtr NativeFieldInfoPtr___3__avoidanceMask;

			// Token: 0x040104F3 RID: 66803
			private static readonly IntPtr NativeFieldInfoPtr_clearRadius;

			// Token: 0x040104F4 RID: 66804
			private static readonly IntPtr NativeFieldInfoPtr___3__clearRadius;

			// Token: 0x040104F5 RID: 66805
			private static readonly IntPtr NativeFieldInfoPtr__angle_5__2;

			// Token: 0x040104F6 RID: 66806
			private static readonly IntPtr NativeFieldInfoPtr__delta_5__3;

			// Token: 0x040104F7 RID: 66807
			private static readonly IntPtr NativeFieldInfoPtr__ii_5__4;

			// Token: 0x040104F8 RID: 66808
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040104F9 RID: 66809
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040104FA RID: 66810
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040104FB RID: 66811
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0;

			// Token: 0x040104FC RID: 66812
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040104FD RID: 66813
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040104FE RID: 66814
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0;

			// Token: 0x040104FF RID: 66815
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
