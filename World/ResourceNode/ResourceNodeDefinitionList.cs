using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.World.ResourceNode
{
	// Token: 0x02000467 RID: 1127
	public class ResourceNodeDefinitionList : ListAsset<ResourceNodeDefinition>
	{
		// Token: 0x060061B4 RID: 25012 RVA: 0x0003537E File Offset: 0x0003357E
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceNodeDefinitionList()
		{
			Il2CppClassPointerStore<ResourceNodeDefinitionList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.ResourceNode", "ResourceNodeDefinitionList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNodeDefinitionList>.NativeClassPtr);
			ResourceNodeDefinitionList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNodeDefinitionList>.NativeClassPtr, 100675864);
		}

		// Token: 0x060061B5 RID: 25013 RVA: 0x002149B4 File Offset: 0x00212BB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143423, XrefRangeEnd = 143426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNodeDefinitionList() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNodeDefinitionList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNodeDefinitionList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061B6 RID: 25014 RVA: 0x000353B7 File Offset: 0x000335B7
		public ResourceNodeDefinitionList(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003FC6 RID: 16326
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
