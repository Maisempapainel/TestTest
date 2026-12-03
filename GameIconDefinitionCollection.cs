using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x0200037A RID: 890
	public class GameIconDefinitionCollection : ListAsset<GameIconDefinition>
	{
		// Token: 0x06004E97 RID: 20119 RVA: 0x0002A6D5 File Offset: 0x000288D5
		// Note: this type is marked as 'beforefieldinit'.
		static GameIconDefinitionCollection()
		{
			Il2CppClassPointerStore<GameIconDefinitionCollection>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GameIconDefinitionCollection");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameIconDefinitionCollection>.NativeClassPtr);
			GameIconDefinitionCollection.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameIconDefinitionCollection>.NativeClassPtr, 100674078);
		}

		// Token: 0x06004E98 RID: 20120 RVA: 0x001DAA74 File Offset: 0x001D8C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 125178, XrefRangeEnd = 125181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GameIconDefinitionCollection() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GameIconDefinitionCollection>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameIconDefinitionCollection.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004E99 RID: 20121 RVA: 0x0002A70E File Offset: 0x0002890E
		public GameIconDefinitionCollection(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400342D RID: 13357
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
