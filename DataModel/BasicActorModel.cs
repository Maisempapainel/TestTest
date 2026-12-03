using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D07 RID: 3335
	public class BasicActorModel : ActorModel
	{
		// Token: 0x060112A4 RID: 70308 RVA: 0x0009382E File Offset: 0x00091A2E
		// Note: this type is marked as 'beforefieldinit'.
		static BasicActorModel()
		{
			Il2CppClassPointerStore<BasicActorModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "BasicActorModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BasicActorModel>.NativeClassPtr);
			BasicActorModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicActorModel>.NativeClassPtr, 100696863);
		}

		// Token: 0x060112A5 RID: 70309 RVA: 0x004562B0 File Offset: 0x004544B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342973, RefRangeEnd = 342974, XrefRangeStart = 342972, XrefRangeEnd = 342973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BasicActorModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, Quaternion rotation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BasicActorModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BasicActorModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112A6 RID: 70310 RVA: 0x00093867 File Offset: 0x00091A67
		public BasicActorModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400B220 RID: 45600
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;
	}
}
