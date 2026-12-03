using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Util;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200042A RID: 1066
	public class AreaDefinition : ScriptableObjectWithGuid
	{
		// Token: 0x06005BD6 RID: 23510 RVA: 0x00031CE2 File Offset: 0x0002FEE2
		// Note: this type is marked as 'beforefieldinit'.
		static AreaDefinition()
		{
			Il2CppClassPointerStore<AreaDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "AreaDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AreaDefinition>.NativeClassPtr);
			AreaDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AreaDefinition>.NativeClassPtr, 100675321);
		}

		// Token: 0x06005BD7 RID: 23511 RVA: 0x002038D4 File Offset: 0x00201AD4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 39376, RefRangeEnd = 39380, XrefRangeStart = 39376, XrefRangeEnd = 39380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AreaDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AreaDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AreaDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005BD8 RID: 23512 RVA: 0x00031D1B File Offset: 0x0002FF1B
		public AreaDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003C3F RID: 15423
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
