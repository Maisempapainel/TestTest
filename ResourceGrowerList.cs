using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2Cpp
{
	// Token: 0x02000240 RID: 576
	public class ResourceGrowerList : ListAsset<ResourceGrowerDefinition>
	{
		// Token: 0x0600361F RID: 13855 RVA: 0x0001EE86 File Offset: 0x0001D086
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceGrowerList()
		{
			Il2CppClassPointerStore<ResourceGrowerList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ResourceGrowerList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceGrowerList>.NativeClassPtr);
			ResourceGrowerList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerList>.NativeClassPtr, 100669293);
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x0018612C File Offset: 0x0018432C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91047, XrefRangeEnd = 91050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceGrowerList() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceGrowerList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x0001EEBF File Offset: 0x0001D0BF
		public ResourceGrowerList(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040021EC RID: 8684
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
