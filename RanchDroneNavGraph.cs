using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C28 RID: 3112
	public class RanchDroneNavGraph : ScriptableObject
	{
		// Token: 0x06010022 RID: 65570 RVA: 0x00417994 File Offset: 0x00415B94
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneNavGraph()
		{
			Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneNavGraph");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr);
			RanchDroneNavGraph.NativeFieldInfoPtr__nodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, "_nodes");
			RanchDroneNavGraph.NativeFieldInfoPtr_Graph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, "Graph");
			RanchDroneNavGraph.NativeMethodInfoPtr_get_Nodes_Public_get_List_1_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, 100694553);
			RanchDroneNavGraph.NativeMethodInfoPtr_Remove_Public_Static_Void_List_1_GraphEntry_List_1_RanchDroneNavNode_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, 100694554);
			RanchDroneNavGraph.NativeMethodInfoPtr_GetNeighbors_Public_Static_IEnumerable_1_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, 100694555);
			RanchDroneNavGraph.NativeMethodInfoPtr_Add_Public_Static_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, 100694556);
			RanchDroneNavGraph.NativeMethodInfoPtr_CreateConnection_Public_Static_Void_List_1_GraphEntry_RanchDroneNavNode_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, 100694557);
			RanchDroneNavGraph.NativeMethodInfoPtr_GetEntry_Public_Static_GraphEntry_List_1_GraphEntry_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, 100694558);
			RanchDroneNavGraph.NativeMethodInfoPtr_GetEntry_Public_Static_GraphEntry_List_1_GraphEntry_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, 100694559);
			RanchDroneNavGraph.NativeMethodInfoPtr_DeleteConnection_Public_Static_Void_List_1_GraphEntry_RanchDroneNavNode_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, 100694560);
			RanchDroneNavGraph.NativeMethodInfoPtr_FindNodeById_Public_Static_RanchDroneNavNode_List_1_RanchDroneNavNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, 100694561);
			RanchDroneNavGraph.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, 100694562);
		}

		// Token: 0x1700530C RID: 21260
		// (get) Token: 0x06010023 RID: 65571 RVA: 0x00417AB4 File Offset: 0x00415CB4
		public unsafe List<RanchDroneNavNode> Nodes
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.NativeMethodInfoPtr_get_Nodes_Public_get_List_1_RanchDroneNavNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<RanchDroneNavNode>>(intPtr3) : null;
			}
		}

		// Token: 0x06010024 RID: 65572 RVA: 0x00417AF4 File Offset: 0x00415CF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322282, XrefRangeEnd = 322319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Remove(List<RanchDroneNavGraph.GraphEntry> graph, List<RanchDroneNavNode> nodes, RanchDroneNavNode node)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.NativeMethodInfoPtr_Remove_Public_Static_Void_List_1_GraphEntry_List_1_RanchDroneNavNode_RanchDroneNavNode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010025 RID: 65573 RVA: 0x00417B50 File Offset: 0x00415D50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322319, XrefRangeEnd = 322335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<RanchDroneNavNode> GetNeighbors(List<RanchDroneNavGraph.GraphEntry> graph, List<RanchDroneNavNode> nodes, RanchDroneNavNode node)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.NativeMethodInfoPtr_GetNeighbors_Public_Static_IEnumerable_1_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_RanchDroneNavNode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<RanchDroneNavNode>>(intPtr3) : null;
		}

		// Token: 0x06010026 RID: 65574 RVA: 0x00417BB8 File Offset: 0x00415DB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322335, XrefRangeEnd = 322381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchDroneNavNode Add(List<RanchDroneNavGraph.GraphEntry> graph, List<RanchDroneNavNode> nodes, Vector3 position)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.NativeMethodInfoPtr_Add_Public_Static_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneNavNode>(intPtr3) : null;
		}

		// Token: 0x06010027 RID: 65575 RVA: 0x00417C1C File Offset: 0x00415E1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322381, XrefRangeEnd = 322388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateConnection(List<RanchDroneNavGraph.GraphEntry> graph, RanchDroneNavNode node, RanchDroneNavNode neighborNode)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(neighborNode);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.NativeMethodInfoPtr_CreateConnection_Public_Static_Void_List_1_GraphEntry_RanchDroneNavNode_RanchDroneNavNode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010028 RID: 65576 RVA: 0x00417C78 File Offset: 0x00415E78
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 322403, RefRangeEnd = 322408, XrefRangeStart = 322388, XrefRangeEnd = 322403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchDroneNavGraph.GraphEntry GetEntry(List<RanchDroneNavGraph.GraphEntry> graph, RanchDroneNavNode node)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.NativeMethodInfoPtr_GetEntry_Public_Static_GraphEntry_List_1_GraphEntry_RanchDroneNavNode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneNavGraph.GraphEntry>(intPtr3) : null;
		}

		// Token: 0x06010029 RID: 65577 RVA: 0x00417CD0 File Offset: 0x00415ED0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322408, XrefRangeEnd = 322422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchDroneNavGraph.GraphEntry GetEntry(List<RanchDroneNavGraph.GraphEntry> graph, int id)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.NativeMethodInfoPtr_GetEntry_Public_Static_GraphEntry_List_1_GraphEntry_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneNavGraph.GraphEntry>(intPtr3) : null;
		}

		// Token: 0x0601002A RID: 65578 RVA: 0x00417D24 File Offset: 0x00415F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322422, XrefRangeEnd = 322430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DeleteConnection(List<RanchDroneNavGraph.GraphEntry> graph, RanchDroneNavNode nodeA, RanchDroneNavNode nodeB)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(graph);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nodeA);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nodeB);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.NativeMethodInfoPtr_DeleteConnection_Public_Static_Void_List_1_GraphEntry_RanchDroneNavNode_RanchDroneNavNode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601002B RID: 65579 RVA: 0x00417D80 File Offset: 0x00415F80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322430, XrefRangeEnd = 322444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchDroneNavNode FindNodeById(List<RanchDroneNavNode> nodes, int id)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodes);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.NativeMethodInfoPtr_FindNodeById_Public_Static_RanchDroneNavNode_List_1_RanchDroneNavNode_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneNavNode>(intPtr3) : null;
		}

		// Token: 0x0601002C RID: 65580 RVA: 0x00417DD4 File Offset: 0x00415FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322444, XrefRangeEnd = 322459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneNavGraph() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601002D RID: 65581 RVA: 0x00089ECE File Offset: 0x000880CE
		public RanchDroneNavGraph(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700530A RID: 21258
		// (get) Token: 0x0601002E RID: 65582 RVA: 0x00417E10 File Offset: 0x00416010
		// (set) Token: 0x0601002F RID: 65583 RVA: 0x00089ED7 File Offset: 0x000880D7
		public unsafe List<RanchDroneNavNode> _nodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.NativeFieldInfoPtr__nodes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RanchDroneNavNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.NativeFieldInfoPtr__nodes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700530B RID: 21259
		// (get) Token: 0x06010030 RID: 65584 RVA: 0x00417E40 File Offset: 0x00416040
		// (set) Token: 0x06010031 RID: 65585 RVA: 0x00089EF6 File Offset: 0x000880F6
		public unsafe List<RanchDroneNavGraph.GraphEntry> Graph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.NativeFieldInfoPtr_Graph);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RanchDroneNavGraph.GraphEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.NativeFieldInfoPtr_Graph), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A62C RID: 42540
		private static readonly IntPtr NativeFieldInfoPtr__nodes;

		// Token: 0x0400A62D RID: 42541
		private static readonly IntPtr NativeFieldInfoPtr_Graph;

		// Token: 0x0400A62E RID: 42542
		private static readonly IntPtr NativeMethodInfoPtr_get_Nodes_Public_get_List_1_RanchDroneNavNode_0;

		// Token: 0x0400A62F RID: 42543
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Static_Void_List_1_GraphEntry_List_1_RanchDroneNavNode_RanchDroneNavNode_0;

		// Token: 0x0400A630 RID: 42544
		private static readonly IntPtr NativeMethodInfoPtr_GetNeighbors_Public_Static_IEnumerable_1_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_RanchDroneNavNode_0;

		// Token: 0x0400A631 RID: 42545
		private static readonly IntPtr NativeMethodInfoPtr_Add_Public_Static_RanchDroneNavNode_List_1_GraphEntry_List_1_RanchDroneNavNode_Vector3_0;

		// Token: 0x0400A632 RID: 42546
		private static readonly IntPtr NativeMethodInfoPtr_CreateConnection_Public_Static_Void_List_1_GraphEntry_RanchDroneNavNode_RanchDroneNavNode_0;

		// Token: 0x0400A633 RID: 42547
		private static readonly IntPtr NativeMethodInfoPtr_GetEntry_Public_Static_GraphEntry_List_1_GraphEntry_RanchDroneNavNode_0;

		// Token: 0x0400A634 RID: 42548
		private static readonly IntPtr NativeMethodInfoPtr_GetEntry_Public_Static_GraphEntry_List_1_GraphEntry_Int32_0;

		// Token: 0x0400A635 RID: 42549
		private static readonly IntPtr NativeMethodInfoPtr_DeleteConnection_Public_Static_Void_List_1_GraphEntry_RanchDroneNavNode_RanchDroneNavNode_0;

		// Token: 0x0400A636 RID: 42550
		private static readonly IntPtr NativeMethodInfoPtr_FindNodeById_Public_Static_RanchDroneNavNode_List_1_RanchDroneNavNode_Int32_0;

		// Token: 0x0400A637 RID: 42551
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020017AE RID: 6062
		[Serializable]
		public class GraphEntry : Il2CppSystem.Object
		{
			// Token: 0x0601945D RID: 103517 RVA: 0x005E6350 File Offset: 0x005E4550
			// Note: this type is marked as 'beforefieldinit'.
			static GraphEntry()
			{
				Il2CppClassPointerStore<RanchDroneNavGraph.GraphEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, "GraphEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneNavGraph.GraphEntry>.NativeClassPtr);
				RanchDroneNavGraph.GraphEntry.NativeFieldInfoPtr_NodeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavGraph.GraphEntry>.NativeClassPtr, "NodeId");
				RanchDroneNavGraph.GraphEntry.NativeFieldInfoPtr_NeighborIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavGraph.GraphEntry>.NativeClassPtr, "NeighborIds");
				RanchDroneNavGraph.GraphEntry.NativeMethodInfoPtr__ctor_Public_Void_Int32_List_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.GraphEntry>.NativeClassPtr, 100694563);
			}

			// Token: 0x0601945E RID: 103518 RVA: 0x005E63B8 File Offset: 0x005E45B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322260, XrefRangeEnd = 322268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GraphEntry(int nodeId, List<int> neighborIds = null) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneNavGraph.GraphEntry>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref nodeId;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(neighborIds);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.GraphEntry.NativeMethodInfoPtr__ctor_Public_Void_Int32_List_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601945F RID: 103519 RVA: 0x000D3500 File Offset: 0x000D1700
			public GraphEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008133 RID: 33075
			// (get) Token: 0x06019460 RID: 103520 RVA: 0x005E6414 File Offset: 0x005E4614
			// (set) Token: 0x06019461 RID: 103521 RVA: 0x000D3509 File Offset: 0x000D1709
			public unsafe int NodeId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.GraphEntry.NativeFieldInfoPtr_NodeId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.GraphEntry.NativeFieldInfoPtr_NodeId)) = value;
				}
			}

			// Token: 0x17008134 RID: 33076
			// (get) Token: 0x06019462 RID: 103522 RVA: 0x005E643C File Offset: 0x005E463C
			// (set) Token: 0x06019463 RID: 103523 RVA: 0x000D3524 File Offset: 0x000D1724
			public unsafe List<int> NeighborIds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.GraphEntry.NativeFieldInfoPtr_NeighborIds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.GraphEntry.NativeFieldInfoPtr_NeighborIds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010562 RID: 66914
			private static readonly IntPtr NativeFieldInfoPtr_NodeId;

			// Token: 0x04010563 RID: 66915
			private static readonly IntPtr NativeFieldInfoPtr_NeighborIds;

			// Token: 0x04010564 RID: 66916
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_List_1_Int32_0;
		}

		// Token: 0x020017AF RID: 6063
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneNavGraph+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019464 RID: 103524 RVA: 0x005E646C File Offset: 0x005E466C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneNavGraph.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneNavGraph.__c>.NativeClassPtr);
				RanchDroneNavGraph.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavGraph.__c>.NativeClassPtr, "<>9");
				RanchDroneNavGraph.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavGraph.__c>.NativeClassPtr, "<>9__7_0");
				RanchDroneNavGraph.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.__c>.NativeClassPtr, 100694565);
				RanchDroneNavGraph.__c.NativeMethodInfoPtr__Add_b__7_0_Internal_Int32_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.__c>.NativeClassPtr, 100694566);
			}

			// Token: 0x06019465 RID: 103525 RVA: 0x005E64E8 File Offset: 0x005E46E8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneNavGraph.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019466 RID: 103526 RVA: 0x005E6524 File Offset: 0x005E4724
			[CallerCount(0)]
			public unsafe int _Add_b__7_0(RanchDroneNavNode g)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(g);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.__c.NativeMethodInfoPtr__Add_b__7_0_Internal_Int32_RanchDroneNavNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019467 RID: 103527 RVA: 0x000D3543 File Offset: 0x000D1743
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008135 RID: 33077
			// (get) Token: 0x06019468 RID: 103528 RVA: 0x005E6574 File Offset: 0x005E4774
			// (set) Token: 0x06019469 RID: 103529 RVA: 0x000D354C File Offset: 0x000D174C
			public unsafe static RanchDroneNavGraph.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneNavGraph.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneNavGraph.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneNavGraph.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008136 RID: 33078
			// (get) Token: 0x0601946A RID: 103530 RVA: 0x005E659C File Offset: 0x005E479C
			// (set) Token: 0x0601946B RID: 103531 RVA: 0x000D355E File Offset: 0x000D175E
			public unsafe static Func<RanchDroneNavNode, int> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneNavGraph.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<RanchDroneNavNode, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneNavGraph.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010565 RID: 66917
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010566 RID: 66918
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010567 RID: 66919
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010568 RID: 66920
			private static readonly IntPtr NativeMethodInfoPtr__Add_b__7_0_Internal_Int32_RanchDroneNavNode_0;
		}

		// Token: 0x020017B0 RID: 6064
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneNavGraph+<>c__DisplayClass10_0")]
		public sealed class __c__DisplayClass10_0 : Il2CppSystem.Object
		{
			// Token: 0x0601946C RID: 103532 RVA: 0x005E65C4 File Offset: 0x005E47C4
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass10_0()
			{
				Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass10_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, "<>c__DisplayClass10_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass10_0>.NativeClassPtr);
				RanchDroneNavGraph.__c__DisplayClass10_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass10_0>.NativeClassPtr, "id");
				RanchDroneNavGraph.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass10_0>.NativeClassPtr, 100694567);
				RanchDroneNavGraph.__c__DisplayClass10_0.NativeMethodInfoPtr__GetEntry_b__0_Internal_Boolean_GraphEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass10_0>.NativeClassPtr, 100694568);
			}

			// Token: 0x0601946D RID: 103533 RVA: 0x005E662C File Offset: 0x005E482C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass10_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass10_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.__c__DisplayClass10_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601946E RID: 103534 RVA: 0x005E6668 File Offset: 0x005E4868
			[CallerCount(0)]
			public unsafe bool _GetEntry_b__0(RanchDroneNavGraph.GraphEntry n)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.__c__DisplayClass10_0.NativeMethodInfoPtr__GetEntry_b__0_Internal_Boolean_GraphEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601946F RID: 103535 RVA: 0x000D3570 File Offset: 0x000D1770
			public __c__DisplayClass10_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008137 RID: 33079
			// (get) Token: 0x06019470 RID: 103536 RVA: 0x005E66B8 File Offset: 0x005E48B8
			// (set) Token: 0x06019471 RID: 103537 RVA: 0x000D3579 File Offset: 0x000D1779
			public unsafe int id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.__c__DisplayClass10_0.NativeFieldInfoPtr_id);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.__c__DisplayClass10_0.NativeFieldInfoPtr_id)) = value;
				}
			}

			// Token: 0x04010569 RID: 66921
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0401056A RID: 66922
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401056B RID: 66923
			private static readonly IntPtr NativeMethodInfoPtr__GetEntry_b__0_Internal_Boolean_GraphEntry_0;
		}

		// Token: 0x020017B1 RID: 6065
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneNavGraph+<>c__DisplayClass12_0")]
		public sealed class __c__DisplayClass12_0 : Il2CppSystem.Object
		{
			// Token: 0x06019472 RID: 103538 RVA: 0x005E66E0 File Offset: 0x005E48E0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass12_0()
			{
				Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass12_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, "<>c__DisplayClass12_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass12_0>.NativeClassPtr);
				RanchDroneNavGraph.__c__DisplayClass12_0.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass12_0>.NativeClassPtr, "id");
				RanchDroneNavGraph.__c__DisplayClass12_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass12_0>.NativeClassPtr, 100694569);
				RanchDroneNavGraph.__c__DisplayClass12_0.NativeMethodInfoPtr__FindNodeById_b__0_Internal_Boolean_RanchDroneNavNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass12_0>.NativeClassPtr, 100694570);
			}

			// Token: 0x06019473 RID: 103539 RVA: 0x005E6748 File Offset: 0x005E4948
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass12_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass12_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.__c__DisplayClass12_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019474 RID: 103540 RVA: 0x005E6784 File Offset: 0x005E4984
			[CallerCount(0)]
			public unsafe bool _FindNodeById_b__0(RanchDroneNavNode n)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.__c__DisplayClass12_0.NativeMethodInfoPtr__FindNodeById_b__0_Internal_Boolean_RanchDroneNavNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019475 RID: 103541 RVA: 0x000D3594 File Offset: 0x000D1794
			public __c__DisplayClass12_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008138 RID: 33080
			// (get) Token: 0x06019476 RID: 103542 RVA: 0x005E67D4 File Offset: 0x005E49D4
			// (set) Token: 0x06019477 RID: 103543 RVA: 0x000D359D File Offset: 0x000D179D
			public unsafe int id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.__c__DisplayClass12_0.NativeFieldInfoPtr_id);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.__c__DisplayClass12_0.NativeFieldInfoPtr_id)) = value;
				}
			}

			// Token: 0x0401056C RID: 66924
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0401056D RID: 66925
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401056E RID: 66926
			private static readonly IntPtr NativeMethodInfoPtr__FindNodeById_b__0_Internal_Boolean_RanchDroneNavNode_0;
		}

		// Token: 0x020017B2 RID: 6066
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneNavGraph+<>c__DisplayClass6_0")]
		public sealed class __c__DisplayClass6_0 : Il2CppSystem.Object
		{
			// Token: 0x06019478 RID: 103544 RVA: 0x005E67FC File Offset: 0x005E49FC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass6_0()
			{
				Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass6_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass6_0>.NativeClassPtr);
				RanchDroneNavGraph.__c__DisplayClass6_0.NativeFieldInfoPtr_nodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass6_0>.NativeClassPtr, "nodes");
				RanchDroneNavGraph.__c__DisplayClass6_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass6_0>.NativeClassPtr, 100694571);
				RanchDroneNavGraph.__c__DisplayClass6_0.NativeMethodInfoPtr__GetNeighbors_b__0_Internal_RanchDroneNavNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass6_0>.NativeClassPtr, 100694572);
			}

			// Token: 0x06019479 RID: 103545 RVA: 0x005E6864 File Offset: 0x005E4A64
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass6_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass6_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.__c__DisplayClass6_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601947A RID: 103546 RVA: 0x005E68A0 File Offset: 0x005E4AA0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322268, XrefRangeEnd = 322282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RanchDroneNavNode _GetNeighbors_b__0(int id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.__c__DisplayClass6_0.NativeMethodInfoPtr__GetNeighbors_b__0_Internal_RanchDroneNavNode_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneNavNode>(intPtr3) : null;
			}

			// Token: 0x0601947B RID: 103547 RVA: 0x000D35B8 File Offset: 0x000D17B8
			public __c__DisplayClass6_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008139 RID: 33081
			// (get) Token: 0x0601947C RID: 103548 RVA: 0x005E68EC File Offset: 0x005E4AEC
			// (set) Token: 0x0601947D RID: 103549 RVA: 0x000D35C1 File Offset: 0x000D17C1
			public unsafe List<RanchDroneNavNode> nodes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.__c__DisplayClass6_0.NativeFieldInfoPtr_nodes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<RanchDroneNavNode>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.__c__DisplayClass6_0.NativeFieldInfoPtr_nodes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401056F RID: 66927
			private static readonly IntPtr NativeFieldInfoPtr_nodes;

			// Token: 0x04010570 RID: 66928
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010571 RID: 66929
			private static readonly IntPtr NativeMethodInfoPtr__GetNeighbors_b__0_Internal_RanchDroneNavNode_Int32_0;
		}

		// Token: 0x020017B3 RID: 6067
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneNavGraph+<>c__DisplayClass9_0")]
		public sealed class __c__DisplayClass9_0 : Il2CppSystem.Object
		{
			// Token: 0x0601947E RID: 103550 RVA: 0x005E691C File Offset: 0x005E4B1C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass9_0()
			{
				Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass9_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneNavGraph>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass9_0>.NativeClassPtr);
				RanchDroneNavGraph.__c__DisplayClass9_0.NativeFieldInfoPtr_node = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass9_0>.NativeClassPtr, "node");
				RanchDroneNavGraph.__c__DisplayClass9_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass9_0>.NativeClassPtr, 100694573);
				RanchDroneNavGraph.__c__DisplayClass9_0.NativeMethodInfoPtr__GetEntry_b__0_Internal_Boolean_GraphEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass9_0>.NativeClassPtr, 100694574);
			}

			// Token: 0x0601947F RID: 103551 RVA: 0x005E6984 File Offset: 0x005E4B84
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass9_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneNavGraph.__c__DisplayClass9_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.__c__DisplayClass9_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019480 RID: 103552 RVA: 0x005E69C0 File Offset: 0x005E4BC0
			[CallerCount(0)]
			public unsafe bool _GetEntry_b__0(RanchDroneNavGraph.GraphEntry n)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(n);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavGraph.__c__DisplayClass9_0.NativeMethodInfoPtr__GetEntry_b__0_Internal_Boolean_GraphEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019481 RID: 103553 RVA: 0x000D35E0 File Offset: 0x000D17E0
			public __c__DisplayClass9_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700813A RID: 33082
			// (get) Token: 0x06019482 RID: 103554 RVA: 0x005E6A10 File Offset: 0x005E4C10
			// (set) Token: 0x06019483 RID: 103555 RVA: 0x000D35E9 File Offset: 0x000D17E9
			public unsafe RanchDroneNavNode node
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.__c__DisplayClass9_0.NativeFieldInfoPtr_node);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneNavNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavGraph.__c__DisplayClass9_0.NativeFieldInfoPtr_node), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010572 RID: 66930
			private static readonly IntPtr NativeFieldInfoPtr_node;

			// Token: 0x04010573 RID: 66931
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010574 RID: 66932
			private static readonly IntPtr NativeMethodInfoPtr__GetEntry_b__0_Internal_Boolean_GraphEntry_0;
		}
	}
}
