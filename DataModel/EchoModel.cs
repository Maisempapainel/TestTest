using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D12 RID: 3346
	public class EchoModel : ActorModel
	{
		// Token: 0x060113A0 RID: 70560 RVA: 0x00093F3D File Offset: 0x0009213D
		// Note: this type is marked as 'beforefieldinit'.
		static EchoModel()
		{
			Il2CppClassPointerStore<EchoModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "EchoModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EchoModel>.NativeClassPtr);
			EchoModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EchoModel>.NativeClassPtr, 100697028);
		}

		// Token: 0x060113A1 RID: 70561 RVA: 0x00459FE8 File Offset: 0x004581E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342973, RefRangeEnd = 342974, XrefRangeStart = 342973, XrefRangeEnd = 342974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EchoModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, Quaternion rotation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EchoModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EchoModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113A2 RID: 70562 RVA: 0x00093F76 File Offset: 0x00092176
		public EchoModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400B2CE RID: 45774
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;
	}
}
