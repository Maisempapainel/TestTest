using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D01 RID: 3329
	public class ActorIdProvider : Object
	{
		// Token: 0x06011237 RID: 70199 RVA: 0x00454898 File Offset: 0x00452A98
		// Note: this type is marked as 'beforefieldinit'.
		static ActorIdProvider()
		{
			Il2CppClassPointerStore<ActorIdProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ActorIdProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorIdProvider>.NativeClassPtr);
			ActorIdProvider.NativeFieldInfoPtr_PLAYER_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorIdProvider>.NativeClassPtr, "PLAYER_ID");
			ActorIdProvider.NativeFieldInfoPtr_INITIAL_NEXT_ACTOR_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorIdProvider>.NativeClassPtr, "INITIAL_NEXT_ACTOR_ID");
			ActorIdProvider.NativeFieldInfoPtr__nextActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorIdProvider>.NativeClassPtr, "_nextActorId");
			ActorIdProvider.NativeMethodInfoPtr_ClaimId_Public_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorIdProvider>.NativeClassPtr, 100696792);
			ActorIdProvider.NativeMethodInfoPtr_GetNewId_Public_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorIdProvider>.NativeClassPtr, 100696793);
			ActorIdProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorIdProvider>.NativeClassPtr, 100696794);
		}

		// Token: 0x06011238 RID: 70200 RVA: 0x00454940 File Offset: 0x00452B40
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 342219, RefRangeEnd = 342231, XrefRangeStart = 342215, XrefRangeEnd = 342219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClaimId(long idValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref idValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorIdProvider.NativeMethodInfoPtr_ClaimId_Public_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011239 RID: 70201 RVA: 0x00454980 File Offset: 0x00452B80
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 342231, RefRangeEnd = 342242, XrefRangeStart = 342231, XrefRangeEnd = 342231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorId GetNewId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorIdProvider.NativeMethodInfoPtr_GetNewId_Public_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601123A RID: 70202 RVA: 0x004549BC File Offset: 0x00452BBC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 342243, RefRangeEnd = 342246, XrefRangeStart = 342242, XrefRangeEnd = 342243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorIdProvider() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorIdProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorIdProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601123B RID: 70203 RVA: 0x0009356D File Offset: 0x0009176D
		public ActorIdProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170058E3 RID: 22755
		// (get) Token: 0x0601123C RID: 70204 RVA: 0x004549F8 File Offset: 0x00452BF8
		// (set) Token: 0x0601123D RID: 70205 RVA: 0x00093576 File Offset: 0x00091776
		public unsafe static ActorId PLAYER_ID
		{
			get
			{
				ActorId result;
				IL2CPP.il2cpp_field_static_get_value(ActorIdProvider.NativeFieldInfoPtr_PLAYER_ID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorIdProvider.NativeFieldInfoPtr_PLAYER_ID, (void*)(&value));
			}
		}

		// Token: 0x170058E4 RID: 22756
		// (get) Token: 0x0601123E RID: 70206 RVA: 0x00454A14 File Offset: 0x00452C14
		// (set) Token: 0x0601123F RID: 70207 RVA: 0x00093584 File Offset: 0x00091784
		public unsafe static long INITIAL_NEXT_ACTOR_ID
		{
			get
			{
				long result;
				IL2CPP.il2cpp_field_static_get_value(ActorIdProvider.NativeFieldInfoPtr_INITIAL_NEXT_ACTOR_ID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorIdProvider.NativeFieldInfoPtr_INITIAL_NEXT_ACTOR_ID, (void*)(&value));
			}
		}

		// Token: 0x170058E5 RID: 22757
		// (get) Token: 0x06011240 RID: 70208 RVA: 0x00454A30 File Offset: 0x00452C30
		// (set) Token: 0x06011241 RID: 70209 RVA: 0x00093592 File Offset: 0x00091792
		public unsafe long _nextActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorIdProvider.NativeFieldInfoPtr__nextActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorIdProvider.NativeFieldInfoPtr__nextActorId)) = value;
			}
		}

		// Token: 0x0400B1D6 RID: 45526
		private static readonly IntPtr NativeFieldInfoPtr_PLAYER_ID;

		// Token: 0x0400B1D7 RID: 45527
		private static readonly IntPtr NativeFieldInfoPtr_INITIAL_NEXT_ACTOR_ID;

		// Token: 0x0400B1D8 RID: 45528
		private static readonly IntPtr NativeFieldInfoPtr__nextActorId;

		// Token: 0x0400B1D9 RID: 45529
		private static readonly IntPtr NativeMethodInfoPtr_ClaimId_Public_Void_Int64_0;

		// Token: 0x0400B1DA RID: 45530
		private static readonly IntPtr NativeMethodInfoPtr_GetNewId_Public_ActorId_0;

		// Token: 0x0400B1DB RID: 45531
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
