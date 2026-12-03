using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000243 RID: 579
	public class ResourceNodeSpawner : IdHandler
	{
		// Token: 0x0600367C RID: 13948 RVA: 0x00187200 File Offset: 0x00185400
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceNodeSpawner()
		{
			Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ResourceNodeSpawner");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr);
			ResourceNodeSpawner.NativeFieldInfoPtr__resourceNodeDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, "_resourceNodeDefinitions");
			ResourceNodeSpawner.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, "_model");
			ResourceNodeSpawner.NativeFieldInfoPtr__attachedResourceNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, "_attachedResourceNode");
			ResourceNodeSpawner.NativeFieldInfoPtr__previewObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, "_previewObject");
			ResourceNodeSpawner.NativeFieldInfoPtr__debugHighlight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, "_debugHighlight");
			ResourceNodeSpawner.NativeMethodInfoPtr_get_ResourceNodeDefinitions_Public_get_Il2CppReferenceArray_1_ResourceNodeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669337);
			ResourceNodeSpawner.NativeMethodInfoPtr_get_HasAttachedNode_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669338);
			ResourceNodeSpawner.NativeMethodInfoPtr_get_AttachedNode_Public_get_ResourceNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669339);
			ResourceNodeSpawner.NativeMethodInfoPtr_get_AttachedNodeDefinition_Public_get_ResourceNodeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669340);
			ResourceNodeSpawner.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669341);
			ResourceNodeSpawner.NativeMethodInfoPtr_SpawnNode_Public_Void_ResourceNodeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669342);
			ResourceNodeSpawner.NativeMethodInfoPtr_CreateResourceNode_Private_Void_ResourceNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669343);
			ResourceNodeSpawner.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ResourceNodeSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669344);
			ResourceNodeSpawner.NativeMethodInfoPtr_DespawnNode_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669345);
			ResourceNodeSpawner.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669346);
			ResourceNodeSpawner.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669347);
			ResourceNodeSpawner.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669348);
			ResourceNodeSpawner.NativeMethodInfoPtr__DespawnNode_b__17_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr, 100669349);
		}

		// Token: 0x170011C9 RID: 4553
		// (get) Token: 0x0600367D RID: 13949 RVA: 0x00187398 File Offset: 0x00185598
		public unsafe Il2CppReferenceArray<ResourceNodeDefinition> ResourceNodeDefinitions
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr_get_ResourceNodeDefinitions_Public_get_Il2CppReferenceArray_1_ResourceNodeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ResourceNodeDefinition>>(intPtr3) : null;
			}
		}

		// Token: 0x170011CA RID: 4554
		// (get) Token: 0x0600367E RID: 13950 RVA: 0x001873D8 File Offset: 0x001855D8
		public unsafe bool HasAttachedNode
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 91446, RefRangeEnd = 91450, XrefRangeStart = 91442, XrefRangeEnd = 91446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr_get_HasAttachedNode_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170011CB RID: 4555
		// (get) Token: 0x0600367F RID: 13951 RVA: 0x00187414 File Offset: 0x00185614
		public unsafe ResourceNode AttachedNode
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 30008, RefRangeEnd = 30009, XrefRangeStart = 30008, XrefRangeEnd = 30009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr_get_AttachedNode_Public_get_ResourceNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNode>(intPtr3) : null;
			}
		}

		// Token: 0x170011CC RID: 4556
		// (get) Token: 0x06003680 RID: 13952 RVA: 0x00187454 File Offset: 0x00185654
		public unsafe ResourceNodeDefinition AttachedNodeDefinition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr_get_AttachedNodeDefinition_Public_get_ResourceNodeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ResourceNodeDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x06003681 RID: 13953 RVA: 0x00187494 File Offset: 0x00185694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91450, XrefRangeEnd = 91459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003682 RID: 13954 RVA: 0x001874C8 File Offset: 0x001856C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 91477, RefRangeEnd = 91478, XrefRangeStart = 91459, XrefRangeEnd = 91477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnNode(ResourceNodeDefinition nodeDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodeDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr_SpawnNode_Public_Void_ResourceNodeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003683 RID: 13955 RVA: 0x0018750C File Offset: 0x0018570C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 91509, RefRangeEnd = 91511, XrefRangeStart = 91478, XrefRangeEnd = 91509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateResourceNode(ResourceNode randomResourceSpawnerPrefab)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(randomResourceSpawnerPrefab);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr_CreateResourceNode_Private_Void_ResourceNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003684 RID: 13956 RVA: 0x00187550 File Offset: 0x00185750
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91511, XrefRangeEnd = 91522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(ResourceNodeSpawnerModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ResourceNodeSpawnerModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003685 RID: 13957 RVA: 0x00187594 File Offset: 0x00185794
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91522, XrefRangeEnd = 91561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DespawnNode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr_DespawnNode_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x001875C8 File Offset: 0x001857C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91561, XrefRangeEnd = 91563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string IdPrefix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceNodeSpawner.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06003687 RID: 13959 RVA: 0x0018760C File Offset: 0x0018580C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91563, XrefRangeEnd = 91586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003688 RID: 13960 RVA: 0x00187640 File Offset: 0x00185840
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNodeSpawner() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeSpawner>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003689 RID: 13961 RVA: 0x0018767C File Offset: 0x0018587C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91586, XrefRangeEnd = 91599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DespawnNode_b__17_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawner.NativeMethodInfoPtr__DespawnNode_b__17_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600368A RID: 13962 RVA: 0x0001F212 File Offset: 0x0001D412
		public ResourceNodeSpawner(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x0600368B RID: 13963 RVA: 0x001876B0 File Offset: 0x001858B0
		// (set) Token: 0x0600368C RID: 13964 RVA: 0x0001F21B File Offset: 0x0001D41B
		public unsafe Il2CppReferenceArray<ResourceNodeDefinition> _resourceNodeDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawner.NativeFieldInfoPtr__resourceNodeDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ResourceNodeDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawner.NativeFieldInfoPtr__resourceNodeDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x0600368D RID: 13965 RVA: 0x001876E0 File Offset: 0x001858E0
		// (set) Token: 0x0600368E RID: 13966 RVA: 0x0001F23A File Offset: 0x0001D43A
		public unsafe ResourceNodeSpawnerModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawner.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeSpawnerModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawner.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x0600368F RID: 13967 RVA: 0x00187710 File Offset: 0x00185910
		// (set) Token: 0x06003690 RID: 13968 RVA: 0x0001F259 File Offset: 0x0001D459
		public unsafe ResourceNode _attachedResourceNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawner.NativeFieldInfoPtr__attachedResourceNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawner.NativeFieldInfoPtr__attachedResourceNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x06003691 RID: 13969 RVA: 0x00187740 File Offset: 0x00185940
		// (set) Token: 0x06003692 RID: 13970 RVA: 0x0001F278 File Offset: 0x0001D478
		public unsafe GameObject _previewObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawner.NativeFieldInfoPtr__previewObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawner.NativeFieldInfoPtr__previewObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x06003693 RID: 13971 RVA: 0x00187770 File Offset: 0x00185970
		// (set) Token: 0x06003694 RID: 13972 RVA: 0x0001F297 File Offset: 0x0001D497
		public unsafe bool _debugHighlight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawner.NativeFieldInfoPtr__debugHighlight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawner.NativeFieldInfoPtr__debugHighlight)) = value;
			}
		}

		// Token: 0x04002227 RID: 8743
		private static readonly IntPtr NativeFieldInfoPtr__resourceNodeDefinitions;

		// Token: 0x04002228 RID: 8744
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04002229 RID: 8745
		private static readonly IntPtr NativeFieldInfoPtr__attachedResourceNode;

		// Token: 0x0400222A RID: 8746
		private static readonly IntPtr NativeFieldInfoPtr__previewObject;

		// Token: 0x0400222B RID: 8747
		private static readonly IntPtr NativeFieldInfoPtr__debugHighlight;

		// Token: 0x0400222C RID: 8748
		private static readonly IntPtr NativeMethodInfoPtr_get_ResourceNodeDefinitions_Public_get_Il2CppReferenceArray_1_ResourceNodeDefinition_0;

		// Token: 0x0400222D RID: 8749
		private static readonly IntPtr NativeMethodInfoPtr_get_HasAttachedNode_Public_get_Boolean_0;

		// Token: 0x0400222E RID: 8750
		private static readonly IntPtr NativeMethodInfoPtr_get_AttachedNode_Public_get_ResourceNode_0;

		// Token: 0x0400222F RID: 8751
		private static readonly IntPtr NativeMethodInfoPtr_get_AttachedNodeDefinition_Public_get_ResourceNodeDefinition_0;

		// Token: 0x04002230 RID: 8752
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04002231 RID: 8753
		private static readonly IntPtr NativeMethodInfoPtr_SpawnNode_Public_Void_ResourceNodeDefinition_0;

		// Token: 0x04002232 RID: 8754
		private static readonly IntPtr NativeMethodInfoPtr_CreateResourceNode_Private_Void_ResourceNode_0;

		// Token: 0x04002233 RID: 8755
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ResourceNodeSpawnerModel_0;

		// Token: 0x04002234 RID: 8756
		private static readonly IntPtr NativeMethodInfoPtr_DespawnNode_Public_Void_0;

		// Token: 0x04002235 RID: 8757
		private static readonly IntPtr NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0;

		// Token: 0x04002236 RID: 8758
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04002237 RID: 8759
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002238 RID: 8760
		private static readonly IntPtr NativeMethodInfoPtr__DespawnNode_b__17_0_Private_Void_0;
	}
}
