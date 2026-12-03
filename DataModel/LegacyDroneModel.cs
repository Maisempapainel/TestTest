using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D20 RID: 3360
	public class LegacyDroneModel : GadgetModel
	{
		// Token: 0x060115F8 RID: 71160 RVA: 0x00094F63 File Offset: 0x00093163
		// Note: this type is marked as 'beforefieldinit'.
		static LegacyDroneModel()
		{
			Il2CppClassPointerStore<LegacyDroneModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "LegacyDroneModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LegacyDroneModel>.NativeClassPtr);
			LegacyDroneModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LegacyDroneModel>.NativeClassPtr, 100697432);
		}

		// Token: 0x060115F9 RID: 71161 RVA: 0x00463AA8 File Offset: 0x00461CA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342975, RefRangeEnd = 342977, XrefRangeStart = 342975, XrefRangeEnd = 342977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LegacyDroneModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, bool isPrePlaced) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LegacyDroneModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LegacyDroneModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060115FA RID: 71162 RVA: 0x00094F9C File Offset: 0x0009319C
		public LegacyDroneModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400B482 RID: 46210
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0;
	}
}
