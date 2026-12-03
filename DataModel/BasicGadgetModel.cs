using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D08 RID: 3336
	public class BasicGadgetModel : GadgetModel
	{
		// Token: 0x060112A7 RID: 70311 RVA: 0x00093870 File Offset: 0x00091A70
		// Note: this type is marked as 'beforefieldinit'.
		static BasicGadgetModel()
		{
			Il2CppClassPointerStore<BasicGadgetModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "BasicGadgetModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BasicGadgetModel>.NativeClassPtr);
			BasicGadgetModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BasicGadgetModel>.NativeClassPtr, 100696864);
		}

		// Token: 0x060112A8 RID: 70312 RVA: 0x00456338 File Offset: 0x00454538
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342975, RefRangeEnd = 342977, XrefRangeStart = 342974, XrefRangeEnd = 342975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BasicGadgetModel(ActorId actorId, IdentifiableType identType, SceneGroup sceneGroup, Vector3 pos, bool isPrePlaced) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BasicGadgetModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BasicGadgetModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060112A9 RID: 70313 RVA: 0x000938A9 File Offset: 0x00091AA9
		public BasicGadgetModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400B221 RID: 45601
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0;
	}
}
