using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000242 RID: 578
	public class ResourceNodeDefinition : ResourceSpawnerDefinition
	{
		// Token: 0x0600366F RID: 13935 RVA: 0x00186F78 File Offset: 0x00185178
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceNodeDefinition()
		{
			Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ResourceNodeDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr);
			ResourceNodeDefinition.NativeFieldInfoPtr__nodePrefabs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr, "_nodePrefabs");
			ResourceNodeDefinition.NativeFieldInfoPtr__minLifetimeHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr, "_minLifetimeHours");
			ResourceNodeDefinition.NativeFieldInfoPtr__maxLifetimeHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr, "_maxLifetimeHours");
			ResourceNodeDefinition.NativeMethodInfoPtr_get_NodePrefabObjects_Public_get_Il2CppReferenceArray_1_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr, 100669329);
			ResourceNodeDefinition.NativeMethodInfoPtr_get_NodePrefabs_Public_get_Il2CppReferenceArray_1_ResourceNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr, 100669330);
			ResourceNodeDefinition.NativeMethodInfoPtr_GetRandomResourceSpawnerPrefab_Public_ResourceNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr, 100669331);
			ResourceNodeDefinition.NativeMethodInfoPtr_GetRandomLifetimeHours_Public_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr, 100669332);
			ResourceNodeDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr, 100669333);
		}

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x06003670 RID: 13936 RVA: 0x00187048 File Offset: 0x00185248
		public unsafe Il2CppReferenceArray<GameObject> NodePrefabObjects
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDefinition.NativeMethodInfoPtr_get_NodePrefabObjects_Public_get_Il2CppReferenceArray_1_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr3) : null;
			}
		}

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x06003671 RID: 13937 RVA: 0x00187088 File Offset: 0x00185288
		public unsafe Il2CppReferenceArray<ResourceNode> NodePrefabs
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 91420, RefRangeEnd = 91424, XrefRangeStart = 91399, XrefRangeEnd = 91420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDefinition.NativeMethodInfoPtr_get_NodePrefabs_Public_get_Il2CppReferenceArray_1_ResourceNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ResourceNode>>(intPtr3) : null;
			}
		}

		// Token: 0x06003672 RID: 13938 RVA: 0x001870C8 File Offset: 0x001852C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 91433, RefRangeEnd = 91435, XrefRangeStart = 91424, XrefRangeEnd = 91433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNode GetRandomResourceSpawnerPrefab()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDefinition.NativeMethodInfoPtr_GetRandomResourceSpawnerPrefab_Public_ResourceNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNode>(intPtr3) : null;
		}

		// Token: 0x06003673 RID: 13939 RVA: 0x00187108 File Offset: 0x00185308
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91435, XrefRangeEnd = 91441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetRandomLifetimeHours()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDefinition.NativeMethodInfoPtr_GetRandomLifetimeHours_Public_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003674 RID: 13940 RVA: 0x00187144 File Offset: 0x00185344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91441, XrefRangeEnd = 91442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNodeDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003675 RID: 13941 RVA: 0x0001F1B4 File Offset: 0x0001D3B4
		public ResourceNodeDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x06003676 RID: 13942 RVA: 0x00187180 File Offset: 0x00185380
		// (set) Token: 0x06003677 RID: 13943 RVA: 0x0001F1BD File Offset: 0x0001D3BD
		public unsafe Il2CppReferenceArray<GameObject> _nodePrefabs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDefinition.NativeFieldInfoPtr__nodePrefabs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDefinition.NativeFieldInfoPtr__nodePrefabs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x06003678 RID: 13944 RVA: 0x001871B0 File Offset: 0x001853B0
		// (set) Token: 0x06003679 RID: 13945 RVA: 0x0001F1DC File Offset: 0x0001D3DC
		public unsafe float _minLifetimeHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDefinition.NativeFieldInfoPtr__minLifetimeHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDefinition.NativeFieldInfoPtr__minLifetimeHours)) = value;
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x0600367A RID: 13946 RVA: 0x001871D8 File Offset: 0x001853D8
		// (set) Token: 0x0600367B RID: 13947 RVA: 0x0001F1F7 File Offset: 0x0001D3F7
		public unsafe float _maxLifetimeHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDefinition.NativeFieldInfoPtr__maxLifetimeHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDefinition.NativeFieldInfoPtr__maxLifetimeHours)) = value;
			}
		}

		// Token: 0x0400221F RID: 8735
		private static readonly IntPtr NativeFieldInfoPtr__nodePrefabs;

		// Token: 0x04002220 RID: 8736
		private static readonly IntPtr NativeFieldInfoPtr__minLifetimeHours;

		// Token: 0x04002221 RID: 8737
		private static readonly IntPtr NativeFieldInfoPtr__maxLifetimeHours;

		// Token: 0x04002222 RID: 8738
		private static readonly IntPtr NativeMethodInfoPtr_get_NodePrefabObjects_Public_get_Il2CppReferenceArray_1_GameObject_0;

		// Token: 0x04002223 RID: 8739
		private static readonly IntPtr NativeMethodInfoPtr_get_NodePrefabs_Public_get_Il2CppReferenceArray_1_ResourceNode_0;

		// Token: 0x04002224 RID: 8740
		private static readonly IntPtr NativeMethodInfoPtr_GetRandomResourceSpawnerPrefab_Public_ResourceNode_0;

		// Token: 0x04002225 RID: 8741
		private static readonly IntPtr NativeMethodInfoPtr_GetRandomLifetimeHours_Public_Single_0;

		// Token: 0x04002226 RID: 8742
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020010A6 RID: 4262
		[ObfuscatedName("ResourceNodeDefinition+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06014B4E RID: 84814 RVA: 0x005067A4 File Offset: 0x005049A4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ResourceNodeDefinition.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceNodeDefinition>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeDefinition.__c>.NativeClassPtr);
				ResourceNodeDefinition.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDefinition.__c>.NativeClassPtr, "<>9");
				ResourceNodeDefinition.__c.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDefinition.__c>.NativeClassPtr, "<>9__4_0");
				ResourceNodeDefinition.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDefinition.__c>.NativeClassPtr, 100669335);
				ResourceNodeDefinition.__c.NativeMethodInfoPtr__get_NodePrefabs_b__4_0_Internal_ResourceNode_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDefinition.__c>.NativeClassPtr, 100669336);
			}

			// Token: 0x06014B4F RID: 84815 RVA: 0x00506820 File Offset: 0x00504A20
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeDefinition.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDefinition.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B50 RID: 84816 RVA: 0x0050685C File Offset: 0x00504A5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91393, XrefRangeEnd = 91399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceNode _get_NodePrefabs_b__4_0(GameObject prefab)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(prefab);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDefinition.__c.NativeMethodInfoPtr__get_NodePrefabs_b__4_0_Internal_ResourceNode_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNode>(intPtr3) : null;
			}

			// Token: 0x06014B51 RID: 84817 RVA: 0x000B19DF File Offset: 0x000AFBDF
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006A97 RID: 27287
			// (get) Token: 0x06014B52 RID: 84818 RVA: 0x005068AC File Offset: 0x00504AAC
			// (set) Token: 0x06014B53 RID: 84819 RVA: 0x000B19E8 File Offset: 0x000AFBE8
			public unsafe static ResourceNodeDefinition.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeDefinition.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeDefinition.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeDefinition.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006A98 RID: 27288
			// (get) Token: 0x06014B54 RID: 84820 RVA: 0x005068D4 File Offset: 0x00504AD4
			// (set) Token: 0x06014B55 RID: 84821 RVA: 0x000B19FA File Offset: 0x000AFBFA
			public unsafe static Func<GameObject, ResourceNode> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ResourceNodeDefinition.__c.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<GameObject, ResourceNode>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ResourceNodeDefinition.__c.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400D614 RID: 54804
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400D615 RID: 54805
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x0400D616 RID: 54806
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400D617 RID: 54807
			private static readonly IntPtr NativeMethodInfoPtr__get_NodePrefabs_b__4_0_Internal_ResourceNode_GameObject_0;
		}
	}
}
