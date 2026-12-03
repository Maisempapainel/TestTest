using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Util;

namespace Il2CppMonomiPark.SlimeRancher.Ranch
{
	// Token: 0x02000A50 RID: 2640
	public class PaletteSlotIdentifier : ScriptableObjectWithGuid
	{
		// Token: 0x0600D6CB RID: 54987 RVA: 0x00072A9A File Offset: 0x00070C9A
		// Note: this type is marked as 'beforefieldinit'.
		static PaletteSlotIdentifier()
		{
			Il2CppClassPointerStore<PaletteSlotIdentifier>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Ranch", "PaletteSlotIdentifier");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PaletteSlotIdentifier>.NativeClassPtr);
			PaletteSlotIdentifier.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PaletteSlotIdentifier>.NativeClassPtr, 100689169);
		}

		// Token: 0x0600D6CC RID: 54988 RVA: 0x00394B20 File Offset: 0x00392D20
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 39376, RefRangeEnd = 39380, XrefRangeStart = 39376, XrefRangeEnd = 39380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PaletteSlotIdentifier() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PaletteSlotIdentifier>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PaletteSlotIdentifier.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D6CD RID: 54989 RVA: 0x00072AD3 File Offset: 0x00070CD3
		public PaletteSlotIdentifier(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04008C12 RID: 35858
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
