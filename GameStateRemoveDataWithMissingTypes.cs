using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.Persist;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x02000380 RID: 896
	public static class GameStateRemoveDataWithMissingTypes : Object
	{
		// Token: 0x06004F11 RID: 20241 RVA: 0x0002A912 File Offset: 0x00028B12
		// Note: this type is marked as 'beforefieldinit'.
		static GameStateRemoveDataWithMissingTypes()
		{
			Il2CppClassPointerStore<GameStateRemoveDataWithMissingTypes>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GameStateRemoveDataWithMissingTypes");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GameStateRemoveDataWithMissingTypes>.NativeClassPtr);
			GameStateRemoveDataWithMissingTypes.NativeMethodInfoPtr_RemoveDataWithMissingTypes_Public_Static_Void_GameV11_ISaveReferenceTranslation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GameStateRemoveDataWithMissingTypes>.NativeClassPtr, 100674182);
		}

		// Token: 0x06004F12 RID: 20242 RVA: 0x001DCE90 File Offset: 0x001DB090
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 127498, RefRangeEnd = 127499, XrefRangeStart = 127435, XrefRangeEnd = 127498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RemoveDataWithMissingTypes(GameV11 gameState, ISaveReferenceTranslation saveReferenceTranslation)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameState);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(saveReferenceTranslation);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GameStateRemoveDataWithMissingTypes.NativeMethodInfoPtr_RemoveDataWithMissingTypes_Public_Static_Void_GameV11_ISaveReferenceTranslation_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004F13 RID: 20243 RVA: 0x0002A94B File Offset: 0x00028B4B
		public GameStateRemoveDataWithMissingTypes(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400348B RID: 13451
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDataWithMissingTypes_Public_Static_Void_GameV11_ISaveReferenceTranslation_0;
	}
}
