using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000097 RID: 151
	public sealed class IdentifiableCategory : ScriptableObject
	{
		// Token: 0x06000E30 RID: 3632 RVA: 0x0000956C File Offset: 0x0000776C
		// Note: this type is marked as 'beforefieldinit'.
		static IdentifiableCategory()
		{
			Il2CppClassPointerStore<IdentifiableCategory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "IdentifiableCategory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IdentifiableCategory>.NativeClassPtr);
			IdentifiableCategory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IdentifiableCategory>.NativeClassPtr, 100664926);
		}

		// Token: 0x06000E31 RID: 3633 RVA: 0x0010B00C File Offset: 0x0010920C
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IdentifiableCategory() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IdentifiableCategory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IdentifiableCategory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E32 RID: 3634 RVA: 0x000095A5 File Offset: 0x000077A5
		public IdentifiableCategory(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040008F5 RID: 2293
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
