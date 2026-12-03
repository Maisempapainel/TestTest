using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B92 RID: 2962
	public class GamepadIconSet : InputIconSet<GamepadIcon>
	{
		// Token: 0x0600F25A RID: 62042 RVA: 0x0008253E File Offset: 0x0008073E
		// Note: this type is marked as 'beforefieldinit'.
		static GamepadIconSet()
		{
			Il2CppClassPointerStore<GamepadIconSet>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "GamepadIconSet");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GamepadIconSet>.NativeClassPtr);
			GamepadIconSet.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadIconSet>.NativeClassPtr, 100693080);
		}

		// Token: 0x0600F25B RID: 62043 RVA: 0x003EBFE8 File Offset: 0x003EA1E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310308, XrefRangeEnd = 310311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GamepadIconSet() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GamepadIconSet>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadIconSet.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F25C RID: 62044 RVA: 0x00082577 File Offset: 0x00080777
		public GamepadIconSet(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04009D3E RID: 40254
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
