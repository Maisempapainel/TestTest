using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BAE RID: 2990
	public class KeyboardMouseIconSet : InputIconSet<KeyboardMouseIcon>
	{
		// Token: 0x0600F462 RID: 62562 RVA: 0x0008339A File Offset: 0x0008159A
		// Note: this type is marked as 'beforefieldinit'.
		static KeyboardMouseIconSet()
		{
			Il2CppClassPointerStore<KeyboardMouseIconSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "KeyboardMouseIconSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardMouseIconSet>.NativeClassPtr);
			KeyboardMouseIconSet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardMouseIconSet>.NativeClassPtr, 100693401);
		}

		// Token: 0x0600F463 RID: 62563 RVA: 0x003F3540 File Offset: 0x003F1740
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312929, XrefRangeEnd = 312932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyboardMouseIconSet() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardMouseIconSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardMouseIconSet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F464 RID: 62564 RVA: 0x000833D3 File Offset: 0x000815D3
		public KeyboardMouseIconSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04009EA9 RID: 40617
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
