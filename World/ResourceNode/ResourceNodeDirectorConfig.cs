using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.ResourceNode
{
	// Token: 0x02000469 RID: 1129
	public class ResourceNodeDirectorConfig : ScriptableObject
	{
		// Token: 0x060061CF RID: 25039 RVA: 0x00214EAC File Offset: 0x002130AC
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceNodeDirectorConfig()
		{
			Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.ResourceNode", "ResourceNodeDirectorConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr);
			ResourceNodeDirectorConfig.NativeFieldInfoPtr__resourceNodeWeightMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr, "_resourceNodeWeightMap");
			ResourceNodeDirectorConfig.NativeFieldInfoPtr__maxActiveNodes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr, "_maxActiveNodes");
			ResourceNodeDirectorConfig.NativeFieldInfoPtr__updateNodesIntervalHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr, "_updateNodesIntervalHours");
			ResourceNodeDirectorConfig.NativeMethodInfoPtr_get_ResourceNodeWeightMap_Public_get_IEnumerable_1_WeightedEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr, 100675881);
			ResourceNodeDirectorConfig.NativeMethodInfoPtr_get_MaxActiveNodes_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr, 100675882);
			ResourceNodeDirectorConfig.NativeMethodInfoPtr_get_UpdateNodesIntervalHours_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr, 100675883);
			ResourceNodeDirectorConfig.NativeMethodInfoPtr_get_HasResourceNodeWeights_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr, 100675884);
			ResourceNodeDirectorConfig.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr, 100675885);
		}

		// Token: 0x17001F75 RID: 8053
		// (get) Token: 0x060061D0 RID: 25040 RVA: 0x00214F7C File Offset: 0x0021317C
		public unsafe IEnumerable<ResourceNodeDirectorConfig.WeightedEntry> ResourceNodeWeightMap
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirectorConfig.NativeMethodInfoPtr_get_ResourceNodeWeightMap_Public_get_IEnumerable_1_WeightedEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ResourceNodeDirectorConfig.WeightedEntry>>(intPtr3) : null;
			}
		}

		// Token: 0x17001F76 RID: 8054
		// (get) Token: 0x060061D1 RID: 25041 RVA: 0x00214FBC File Offset: 0x002131BC
		public unsafe int MaxActiveNodes
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 73994, RefRangeEnd = 73995, XrefRangeStart = 73994, XrefRangeEnd = 73995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirectorConfig.NativeMethodInfoPtr_get_MaxActiveNodes_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001F77 RID: 8055
		// (get) Token: 0x060061D2 RID: 25042 RVA: 0x00214FF8 File Offset: 0x002131F8
		public unsafe float UpdateNodesIntervalHours
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirectorConfig.NativeMethodInfoPtr_get_UpdateNodesIntervalHours_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001F78 RID: 8056
		// (get) Token: 0x060061D3 RID: 25043 RVA: 0x00215034 File Offset: 0x00213234
		public unsafe bool HasResourceNodeWeights
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirectorConfig.NativeMethodInfoPtr_get_HasResourceNodeWeights_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060061D4 RID: 25044 RVA: 0x00215070 File Offset: 0x00213270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143600, XrefRangeEnd = 143605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNodeDirectorConfig() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirectorConfig.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061D5 RID: 25045 RVA: 0x00035472 File Offset: 0x00033672
		public ResourceNodeDirectorConfig(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F72 RID: 8050
		// (get) Token: 0x060061D6 RID: 25046 RVA: 0x002150AC File Offset: 0x002132AC
		// (set) Token: 0x060061D7 RID: 25047 RVA: 0x0003547B File Offset: 0x0003367B
		public unsafe Il2CppReferenceArray<ResourceNodeDirectorConfig.WeightedEntry> _resourceNodeWeightMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirectorConfig.NativeFieldInfoPtr__resourceNodeWeightMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ResourceNodeDirectorConfig.WeightedEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirectorConfig.NativeFieldInfoPtr__resourceNodeWeightMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F73 RID: 8051
		// (get) Token: 0x060061D8 RID: 25048 RVA: 0x002150DC File Offset: 0x002132DC
		// (set) Token: 0x060061D9 RID: 25049 RVA: 0x0003549A File Offset: 0x0003369A
		public unsafe int _maxActiveNodes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirectorConfig.NativeFieldInfoPtr__maxActiveNodes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirectorConfig.NativeFieldInfoPtr__maxActiveNodes)) = value;
			}
		}

		// Token: 0x17001F74 RID: 8052
		// (get) Token: 0x060061DA RID: 25050 RVA: 0x00215104 File Offset: 0x00213304
		// (set) Token: 0x060061DB RID: 25051 RVA: 0x000354B5 File Offset: 0x000336B5
		public unsafe float _updateNodesIntervalHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirectorConfig.NativeFieldInfoPtr__updateNodesIntervalHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirectorConfig.NativeFieldInfoPtr__updateNodesIntervalHours)) = value;
			}
		}

		// Token: 0x04003FD7 RID: 16343
		private static readonly IntPtr NativeFieldInfoPtr__resourceNodeWeightMap;

		// Token: 0x04003FD8 RID: 16344
		private static readonly IntPtr NativeFieldInfoPtr__maxActiveNodes;

		// Token: 0x04003FD9 RID: 16345
		private static readonly IntPtr NativeFieldInfoPtr__updateNodesIntervalHours;

		// Token: 0x04003FDA RID: 16346
		private static readonly IntPtr NativeMethodInfoPtr_get_ResourceNodeWeightMap_Public_get_IEnumerable_1_WeightedEntry_0;

		// Token: 0x04003FDB RID: 16347
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxActiveNodes_Public_get_Int32_0;

		// Token: 0x04003FDC RID: 16348
		private static readonly IntPtr NativeMethodInfoPtr_get_UpdateNodesIntervalHours_Public_get_Single_0;

		// Token: 0x04003FDD RID: 16349
		private static readonly IntPtr NativeMethodInfoPtr_get_HasResourceNodeWeights_Public_get_Boolean_0;

		// Token: 0x04003FDE RID: 16350
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001379 RID: 4985
		[Serializable]
		public class WeightedEntry : Il2CppSystem.Object
		{
			// Token: 0x060165EA RID: 91626 RVA: 0x0055955C File Offset: 0x0055775C
			// Note: this type is marked as 'beforefieldinit'.
			static WeightedEntry()
			{
				Il2CppClassPointerStore<ResourceNodeDirectorConfig.WeightedEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceNodeDirectorConfig>.NativeClassPtr, "WeightedEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeDirectorConfig.WeightedEntry>.NativeClassPtr);
				ResourceNodeDirectorConfig.WeightedEntry.NativeFieldInfoPtr_NodeDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirectorConfig.WeightedEntry>.NativeClassPtr, "NodeDefinition");
				ResourceNodeDirectorConfig.WeightedEntry.NativeFieldInfoPtr_Weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNodeDirectorConfig.WeightedEntry>.NativeClassPtr, "Weight");
				ResourceNodeDirectorConfig.WeightedEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDirectorConfig.WeightedEntry>.NativeClassPtr, 100675886);
			}

			// Token: 0x060165EB RID: 91627 RVA: 0x005595C4 File Offset: 0x005577C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WeightedEntry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeDirectorConfig.WeightedEntry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDirectorConfig.WeightedEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165EC RID: 91628 RVA: 0x000BE18E File Offset: 0x000BC38E
			public WeightedEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007404 RID: 29700
			// (get) Token: 0x060165ED RID: 91629 RVA: 0x00559600 File Offset: 0x00557800
			// (set) Token: 0x060165EE RID: 91630 RVA: 0x000BE197 File Offset: 0x000BC397
			public unsafe ResourceNodeDefinition NodeDefinition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirectorConfig.WeightedEntry.NativeFieldInfoPtr_NodeDefinition);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirectorConfig.WeightedEntry.NativeFieldInfoPtr_NodeDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007405 RID: 29701
			// (get) Token: 0x060165EF RID: 91631 RVA: 0x00559630 File Offset: 0x00557830
			// (set) Token: 0x060165F0 RID: 91632 RVA: 0x000BE1B6 File Offset: 0x000BC3B6
			public unsafe float Weight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirectorConfig.WeightedEntry.NativeFieldInfoPtr_Weight);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNodeDirectorConfig.WeightedEntry.NativeFieldInfoPtr_Weight)) = value;
				}
			}

			// Token: 0x0400E8D8 RID: 59608
			private static readonly IntPtr NativeFieldInfoPtr_NodeDefinition;

			// Token: 0x0400E8D9 RID: 59609
			private static readonly IntPtr NativeFieldInfoPtr_Weight;

			// Token: 0x0400E8DA RID: 59610
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
