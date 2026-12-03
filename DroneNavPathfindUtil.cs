using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BEA RID: 3050
	public static class DroneNavPathfindUtil : Il2CppSystem.Object
	{
		// Token: 0x0600F890 RID: 63632 RVA: 0x004007E4 File Offset: 0x003FE9E4
		// Note: this type is marked as 'beforefieldinit'.
		static DroneNavPathfindUtil()
		{
			Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneNavPathfindUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr);
			DroneNavPathfindUtil.NativeMethodInfoPtr_PathIsBlocked_Private_Static_Boolean_Vector3_Vector3_LayerMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr, 100693841);
			DroneNavPathfindUtil.NativeMethodInfoPtr_PathPredicate_Private_Static_Boolean_Vector3_Vector3_LayerMask_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr, 100693842);
			DroneNavPathfindUtil.NativeMethodInfoPtr_NearestAccessibleNode_Public_Static_RanchDroneNavNode_List_1_RanchDroneNavNode_Vector3_LayerMask_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr, 100693843);
			DroneNavPathfindUtil.NativeMethodInfoPtr_GeneratePathNodes_Public_Static_LinkedList_1_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_Vector3_Vector3_LayerMask_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr, 100693844);
			DroneNavPathfindUtil.NativeMethodInfoPtr_FindPathAStar_Public_Static_LinkedList_1_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_RanchDroneNavNode_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr, 100693845);
			DroneNavPathfindUtil.NativeMethodInfoPtr_GetNodeWithLowestFCost_Private_Static_RanchDroneNavNode_List_1_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr, 100693846);
			DroneNavPathfindUtil.NativeMethodInfoPtr_ReconstructPath_Private_Static_LinkedList_1_RanchDroneNavNode_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr, 100693847);
		}

		// Token: 0x0600F891 RID: 63633 RVA: 0x004008A0 File Offset: 0x003FEAA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316851, XrefRangeEnd = 316858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PathIsBlocked(Vector3 start, Vector3 end, LayerMask avoidanceMask)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref start;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avoidanceMask;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.NativeMethodInfoPtr_PathIsBlocked_Private_Static_Boolean_Vector3_Vector3_LayerMask_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F892 RID: 63634 RVA: 0x004008FC File Offset: 0x003FEAFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 316866, RefRangeEnd = 316868, XrefRangeStart = 316858, XrefRangeEnd = 316866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool PathPredicate(Vector3 start, Vector3 end, LayerMask avoidanceMask, float sqrMaxConnectionDist)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref start;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avoidanceMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sqrMaxConnectionDist;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.NativeMethodInfoPtr_PathPredicate_Private_Static_Boolean_Vector3_Vector3_LayerMask_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F893 RID: 63635 RVA: 0x00400964 File Offset: 0x003FEB64
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 316874, RefRangeEnd = 316876, XrefRangeStart = 316868, XrefRangeEnd = 316874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchDroneNavNode NearestAccessibleNode(List<RanchDroneNavNode> nodes, Vector3 pos, LayerMask avoidanceMask, float sqrMaxConnectionDist)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avoidanceMask;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sqrMaxConnectionDist;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.NativeMethodInfoPtr_NearestAccessibleNode_Public_Static_RanchDroneNavNode_List_1_RanchDroneNavNode_Vector3_LayerMask_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneNavNode>(intPtr3) : null;
		}

		// Token: 0x0600F894 RID: 63636 RVA: 0x004009D4 File Offset: 0x003FEBD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 316888, RefRangeEnd = 316890, XrefRangeStart = 316876, XrefRangeEnd = 316888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LinkedList<RanchDroneNavNode> GeneratePathNodes(List<RanchDroneNavGraph.GraphEntry> graph, List<RanchDroneNavNode> nodes, Vector3 start, Vector3 end, LayerMask avoidanceMask, float sqrMaxConnectionDist)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avoidanceMask;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sqrMaxConnectionDist;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.NativeMethodInfoPtr_GeneratePathNodes_Public_Static_LinkedList_1_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_Vector3_Vector3_LayerMask_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LinkedList<RanchDroneNavNode>>(intPtr3) : null;
		}

		// Token: 0x0600F895 RID: 63637 RVA: 0x00400A64 File Offset: 0x003FEC64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 316977, RefRangeEnd = 316978, XrefRangeStart = 316890, XrefRangeEnd = 316977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LinkedList<RanchDroneNavNode> FindPathAStar(List<RanchDroneNavGraph.GraphEntry> graph, List<RanchDroneNavNode> nodes, RanchDroneNavNode startNode, RanchDroneNavNode goalNode)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(startNode);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(goalNode);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.NativeMethodInfoPtr_FindPathAStar_Public_Static_LinkedList_1_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_RanchDroneNavNode_RanchDroneNavNode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LinkedList<RanchDroneNavNode>>(intPtr3) : null;
		}

		// Token: 0x0600F896 RID: 63638 RVA: 0x00400AE0 File Offset: 0x003FECE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317000, RefRangeEnd = 317001, XrefRangeStart = 316978, XrefRangeEnd = 317000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchDroneNavNode GetNodeWithLowestFCost(List<RanchDroneNavNode> openList)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(openList);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.NativeMethodInfoPtr_GetNodeWithLowestFCost_Private_Static_RanchDroneNavNode_List_1_RanchDroneNavNode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneNavNode>(intPtr3) : null;
		}

		// Token: 0x0600F897 RID: 63639 RVA: 0x00400B24 File Offset: 0x003FED24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317010, RefRangeEnd = 317011, XrefRangeStart = 317001, XrefRangeEnd = 317010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static LinkedList<RanchDroneNavNode> ReconstructPath(RanchDroneNavNode goalNode)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(goalNode);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.NativeMethodInfoPtr_ReconstructPath_Private_Static_LinkedList_1_RanchDroneNavNode_RanchDroneNavNode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<LinkedList<RanchDroneNavNode>>(intPtr3) : null;
		}

		// Token: 0x0600F898 RID: 63640 RVA: 0x000857D5 File Offset: 0x000839D5
		public DroneNavPathfindUtil(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A150 RID: 41296
		private static readonly IntPtr NativeMethodInfoPtr_PathIsBlocked_Private_Static_Boolean_Vector3_Vector3_LayerMask_0;

		// Token: 0x0400A151 RID: 41297
		private static readonly IntPtr NativeMethodInfoPtr_PathPredicate_Private_Static_Boolean_Vector3_Vector3_LayerMask_Single_0;

		// Token: 0x0400A152 RID: 41298
		private static readonly IntPtr NativeMethodInfoPtr_NearestAccessibleNode_Public_Static_RanchDroneNavNode_List_1_RanchDroneNavNode_Vector3_LayerMask_Single_0;

		// Token: 0x0400A153 RID: 41299
		private static readonly IntPtr NativeMethodInfoPtr_GeneratePathNodes_Public_Static_LinkedList_1_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_Vector3_Vector3_LayerMask_Single_0;

		// Token: 0x0400A154 RID: 41300
		private static readonly IntPtr NativeMethodInfoPtr_FindPathAStar_Public_Static_LinkedList_1_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_RanchDroneNavNode_RanchDroneNavNode_0;

		// Token: 0x0400A155 RID: 41301
		private static readonly IntPtr NativeMethodInfoPtr_GetNodeWithLowestFCost_Private_Static_RanchDroneNavNode_List_1_RanchDroneNavNode_0;

		// Token: 0x0400A156 RID: 41302
		private static readonly IntPtr NativeMethodInfoPtr_ReconstructPath_Private_Static_LinkedList_1_RanchDroneNavNode_RanchDroneNavNode_0;

		// Token: 0x02001780 RID: 6016
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.DroneNavPathfindUtil+<>c__DisplayClass4_0")]
		public sealed class __c__DisplayClass4_0 : Il2CppSystem.Object
		{
			// Token: 0x06019306 RID: 103174 RVA: 0x005E26B0 File Offset: 0x005E08B0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass4_0()
			{
				Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_0>.NativeClassPtr);
				DroneNavPathfindUtil.__c__DisplayClass4_0.NativeFieldInfoPtr_currentNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_0>.NativeClassPtr, "currentNode");
				DroneNavPathfindUtil.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_0>.NativeClassPtr, 100693848);
				DroneNavPathfindUtil.__c__DisplayClass4_0.NativeMethodInfoPtr__FindPathAStar_b__0_Internal_Boolean_GraphEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_0>.NativeClassPtr, 100693849);
			}

			// Token: 0x06019307 RID: 103175 RVA: 0x005E2718 File Offset: 0x005E0918
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass4_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019308 RID: 103176 RVA: 0x005E2754 File Offset: 0x005E0954
			[CallerCount(0)]
			public unsafe bool _FindPathAStar_b__0(RanchDroneNavGraph.GraphEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.__c__DisplayClass4_0.NativeMethodInfoPtr__FindPathAStar_b__0_Internal_Boolean_GraphEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019309 RID: 103177 RVA: 0x000D2AA6 File Offset: 0x000D0CA6
			public __c__DisplayClass4_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080E6 RID: 32998
			// (get) Token: 0x0601930A RID: 103178 RVA: 0x005E27A4 File Offset: 0x005E09A4
			// (set) Token: 0x0601930B RID: 103179 RVA: 0x000D2AAF File Offset: 0x000D0CAF
			public unsafe RanchDroneNavNode currentNode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneNavPathfindUtil.__c__DisplayClass4_0.NativeFieldInfoPtr_currentNode);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneNavNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneNavPathfindUtil.__c__DisplayClass4_0.NativeFieldInfoPtr_currentNode), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401046A RID: 66666
			private static readonly IntPtr NativeFieldInfoPtr_currentNode;

			// Token: 0x0401046B RID: 66667
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401046C RID: 66668
			private static readonly IntPtr NativeMethodInfoPtr__FindPathAStar_b__0_Internal_Boolean_GraphEntry_0;
		}

		// Token: 0x02001781 RID: 6017
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.DroneNavPathfindUtil+<>c__DisplayClass4_1")]
		public sealed class __c__DisplayClass4_1 : Il2CppSystem.Object
		{
			// Token: 0x0601930C RID: 103180 RVA: 0x005E27D4 File Offset: 0x005E09D4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass4_1()
			{
				Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneNavPathfindUtil>.NativeClassPtr, "<>c__DisplayClass4_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_1>.NativeClassPtr);
				DroneNavPathfindUtil.__c__DisplayClass4_1.NativeFieldInfoPtr_neighborId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_1>.NativeClassPtr, "neighborId");
				DroneNavPathfindUtil.__c__DisplayClass4_1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_1>.NativeClassPtr, 100693850);
				DroneNavPathfindUtil.__c__DisplayClass4_1.NativeMethodInfoPtr__FindPathAStar_b__1_Internal_Boolean_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_1>.NativeClassPtr, 100693851);
			}

			// Token: 0x0601930D RID: 103181 RVA: 0x005E283C File Offset: 0x005E0A3C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass4_1() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneNavPathfindUtil.__c__DisplayClass4_1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.__c__DisplayClass4_1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601930E RID: 103182 RVA: 0x005E2878 File Offset: 0x005E0A78
			[CallerCount(0)]
			public unsafe bool _FindPathAStar_b__1(RanchDroneNavNode node)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneNavPathfindUtil.__c__DisplayClass4_1.NativeMethodInfoPtr__FindPathAStar_b__1_Internal_Boolean_RanchDroneNavNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601930F RID: 103183 RVA: 0x000D2ACE File Offset: 0x000D0CCE
			public __c__DisplayClass4_1(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080E7 RID: 32999
			// (get) Token: 0x06019310 RID: 103184 RVA: 0x005E28C8 File Offset: 0x005E0AC8
			// (set) Token: 0x06019311 RID: 103185 RVA: 0x000D2AD7 File Offset: 0x000D0CD7
			public unsafe int neighborId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneNavPathfindUtil.__c__DisplayClass4_1.NativeFieldInfoPtr_neighborId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneNavPathfindUtil.__c__DisplayClass4_1.NativeFieldInfoPtr_neighborId)) = value;
				}
			}

			// Token: 0x0401046D RID: 66669
			private static readonly IntPtr NativeFieldInfoPtr_neighborId;

			// Token: 0x0401046E RID: 66670
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401046F RID: 66671
			private static readonly IntPtr NativeMethodInfoPtr__FindPathAStar_b__1_Internal_Boolean_RanchDroneNavNode_0;
		}
	}
}
