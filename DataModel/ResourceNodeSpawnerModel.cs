using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D38 RID: 3384
	public class ResourceNodeSpawnerModel : PersistedDataModel<ResourceNodeSpawnerModel, ResourceNodeV01>
	{
		// Token: 0x060117DB RID: 71643 RVA: 0x0046B1B4 File Offset: 0x004693B4
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceNodeSpawnerModel()
		{
			Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ResourceNodeSpawnerModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr);
			ResourceNodeSpawnerModel.NativeFieldInfoPtr_nodeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, "nodeId");
			ResourceNodeSpawnerModel.NativeFieldInfoPtr_nodeState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, "nodeState");
			ResourceNodeSpawnerModel.NativeFieldInfoPtr_despawnAtWorldTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, "despawnAtWorldTime");
			ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourceNodeDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, "resourceNodeDefinition");
			ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourceNodeVariantIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, "resourceNodeVariantIndex");
			ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourcesToSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, "resourcesToSpawn");
			ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourceNodeDefinitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, "resourceNodeDefinitions");
			ResourceNodeSpawnerModel.NativeMethodInfoPtr__ctor_Public_Void_String_IEnumerable_1_ResourceNodeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, 100697747);
			ResourceNodeSpawnerModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, 100697748);
			ResourceNodeSpawnerModel.NativeMethodInfoPtr_Pull_Public_Virtual_Void_ResourceNodeV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, 100697749);
		}

		// Token: 0x060117DC RID: 71644 RVA: 0x0046B2AC File Offset: 0x004694AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 351156, RefRangeEnd = 351158, XrefRangeStart = 351144, XrefRangeEnd = 351156, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNodeSpawnerModel(string id, IEnumerable<ResourceNodeDefinition> resourceNodeDefinitions) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(resourceNodeDefinitions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawnerModel.NativeMethodInfoPtr__ctor_Public_Void_String_IEnumerable_1_ResourceNodeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117DD RID: 71645 RVA: 0x0046B30C File Offset: 0x0046950C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351158, XrefRangeEnd = 351175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Push(ResourceNodeV01 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceNodeSpawnerModel.NativeMethodInfoPtr_Push_Public_Virtual_Void_ResourceNodeV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117DE RID: 71646 RVA: 0x0046B35C File Offset: 0x0046955C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351175, XrefRangeEnd = 351181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Pull(ResourceNodeV01 persistence)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(persistence);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceNodeSpawnerModel.NativeMethodInfoPtr_Pull_Public_Virtual_Void_ResourceNodeV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117DF RID: 71647 RVA: 0x00095B7C File Offset: 0x00093D7C
		public ResourceNodeSpawnerModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A4E RID: 23118
		// (get) Token: 0x060117E0 RID: 71648 RVA: 0x0046B3AC File Offset: 0x004695AC
		// (set) Token: 0x060117E1 RID: 71649 RVA: 0x00095B85 File Offset: 0x00093D85
		public unsafe string nodeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_nodeId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_nodeId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17005A4F RID: 23119
		// (get) Token: 0x060117E2 RID: 71650 RVA: 0x0046B3D4 File Offset: 0x004695D4
		// (set) Token: 0x060117E3 RID: 71651 RVA: 0x00095BA4 File Offset: 0x00093DA4
		public unsafe ResourceNode.NodeState nodeState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_nodeState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_nodeState)) = value;
			}
		}

		// Token: 0x17005A50 RID: 23120
		// (get) Token: 0x060117E4 RID: 71652 RVA: 0x0046B3FC File Offset: 0x004695FC
		// (set) Token: 0x060117E5 RID: 71653 RVA: 0x00095BBF File Offset: 0x00093DBF
		public unsafe double despawnAtWorldTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_despawnAtWorldTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_despawnAtWorldTime)) = value;
			}
		}

		// Token: 0x17005A51 RID: 23121
		// (get) Token: 0x060117E6 RID: 71654 RVA: 0x0046B424 File Offset: 0x00469624
		// (set) Token: 0x060117E7 RID: 71655 RVA: 0x00095BDA File Offset: 0x00093DDA
		public unsafe ResourceNodeDefinition resourceNodeDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourceNodeDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourceNodeDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A52 RID: 23122
		// (get) Token: 0x060117E8 RID: 71656 RVA: 0x0046B454 File Offset: 0x00469654
		// (set) Token: 0x060117E9 RID: 71657 RVA: 0x00095BF9 File Offset: 0x00093DF9
		public unsafe int resourceNodeVariantIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourceNodeVariantIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourceNodeVariantIndex)) = value;
			}
		}

		// Token: 0x17005A53 RID: 23123
		// (get) Token: 0x060117EA RID: 71658 RVA: 0x0046B47C File Offset: 0x0046967C
		// (set) Token: 0x060117EB RID: 71659 RVA: 0x00095C14 File Offset: 0x00093E14
		public unsafe List<IdentifiableType> resourcesToSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourcesToSpawn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourcesToSpawn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A54 RID: 23124
		// (get) Token: 0x060117EC RID: 71660 RVA: 0x0046B4AC File Offset: 0x004696AC
		// (set) Token: 0x060117ED RID: 71661 RVA: 0x00095C33 File Offset: 0x00093E33
		public unsafe IEnumerable<ResourceNodeDefinition> resourceNodeDefinitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourceNodeDefinitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<ResourceNodeDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.NativeFieldInfoPtr_resourceNodeDefinitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B5D3 RID: 46547
		private static readonly IntPtr NativeFieldInfoPtr_nodeId;

		// Token: 0x0400B5D4 RID: 46548
		private static readonly IntPtr NativeFieldInfoPtr_nodeState;

		// Token: 0x0400B5D5 RID: 46549
		private static readonly IntPtr NativeFieldInfoPtr_despawnAtWorldTime;

		// Token: 0x0400B5D6 RID: 46550
		private static readonly IntPtr NativeFieldInfoPtr_resourceNodeDefinition;

		// Token: 0x0400B5D7 RID: 46551
		private static readonly IntPtr NativeFieldInfoPtr_resourceNodeVariantIndex;

		// Token: 0x0400B5D8 RID: 46552
		private static readonly IntPtr NativeFieldInfoPtr_resourcesToSpawn;

		// Token: 0x0400B5D9 RID: 46553
		private static readonly IntPtr NativeFieldInfoPtr_resourceNodeDefinitions;

		// Token: 0x0400B5DA RID: 46554
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_IEnumerable_1_ResourceNodeDefinition_0;

		// Token: 0x0400B5DB RID: 46555
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Virtual_Void_ResourceNodeV01_0;

		// Token: 0x0400B5DC RID: 46556
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Virtual_Void_ResourceNodeV01_0;

		// Token: 0x0200189C RID: 6300
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ResourceNodeSpawnerModel+<>c__DisplayClass8_0")]
		public sealed class __c__DisplayClass8_0 : Object
		{
			// Token: 0x06019C97 RID: 105623 RVA: 0x005FEB20 File Offset: 0x005FCD20
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass8_0()
			{
				Il2CppClassPointerStore<ResourceNodeSpawnerModel.__c__DisplayClass8_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceNodeSpawnerModel>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeSpawnerModel.__c__DisplayClass8_0>.NativeClassPtr);
				ResourceNodeSpawnerModel.__c__DisplayClass8_0.NativeFieldInfoPtr_persistence = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeSpawnerModel.__c__DisplayClass8_0>.NativeClassPtr, "persistence");
				ResourceNodeSpawnerModel.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawnerModel.__c__DisplayClass8_0>.NativeClassPtr, 100697750);
				ResourceNodeSpawnerModel.__c__DisplayClass8_0.NativeMethodInfoPtr__Push_b__0_Internal_Boolean_ResourceNodeDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeSpawnerModel.__c__DisplayClass8_0>.NativeClassPtr, 100697751);
			}

			// Token: 0x06019C98 RID: 105624 RVA: 0x005FEB88 File Offset: 0x005FCD88
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass8_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeSpawnerModel.__c__DisplayClass8_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawnerModel.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C99 RID: 105625 RVA: 0x005FEBC4 File Offset: 0x005FCDC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 351058, XrefRangeEnd = 351144, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _Push_b__0(ResourceNodeDefinition definition)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeSpawnerModel.__c__DisplayClass8_0.NativeMethodInfoPtr__Push_b__0_Internal_Boolean_ResourceNodeDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019C9A RID: 105626 RVA: 0x000D758C File Offset: 0x000D578C
			public __c__DisplayClass8_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700833A RID: 33594
			// (get) Token: 0x06019C9B RID: 105627 RVA: 0x005FEC14 File Offset: 0x005FCE14
			// (set) Token: 0x06019C9C RID: 105628 RVA: 0x000D7595 File Offset: 0x000D5795
			public unsafe ResourceNodeV01 persistence
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.__c__DisplayClass8_0.NativeFieldInfoPtr_persistence);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeV01>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeSpawnerModel.__c__DisplayClass8_0.NativeFieldInfoPtr_persistence), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A46 RID: 68166
			private static readonly IntPtr NativeFieldInfoPtr_persistence;

			// Token: 0x04010A47 RID: 68167
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A48 RID: 68168
			private static readonly IntPtr NativeMethodInfoPtr__Push_b__0_Internal_Boolean_ResourceNodeDefinition_0;
		}
	}
}
