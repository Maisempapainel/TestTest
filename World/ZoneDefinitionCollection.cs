using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000457 RID: 1111
	public class ZoneDefinitionCollection : ListAsset<ZoneDefinition>
	{
		// Token: 0x0600606B RID: 24683 RVA: 0x000348DA File Offset: 0x00032ADA
		// Note: this type is marked as 'beforefieldinit'.
		static ZoneDefinitionCollection()
		{
			Il2CppClassPointerStore<ZoneDefinitionCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "ZoneDefinitionCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneDefinitionCollection>.NativeClassPtr);
			ZoneDefinitionCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinitionCollection>.NativeClassPtr, 100675729);
		}

		// Token: 0x0600606C RID: 24684 RVA: 0x002108F8 File Offset: 0x0020EAF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142101, XrefRangeEnd = 142104, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneDefinitionCollection() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneDefinitionCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinitionCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600606D RID: 24685 RVA: 0x00034913 File Offset: 0x00032B13
		public ZoneDefinitionCollection(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003EF7 RID: 16119
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
