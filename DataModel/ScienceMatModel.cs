using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D3B RID: 3387
	public class ScienceMatModel : ResourceModel
	{
		// Token: 0x06011806 RID: 71686 RVA: 0x00095CC1 File Offset: 0x00093EC1
		// Note: this type is marked as 'beforefieldinit'.
		static ScienceMatModel()
		{
			Il2CppClassPointerStore<ScienceMatModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ScienceMatModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScienceMatModel>.NativeClassPtr);
			ScienceMatModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScienceMatModel>.NativeClassPtr, 100697768);
		}

		// Token: 0x06011807 RID: 71687 RVA: 0x0046BB44 File Offset: 0x00469D44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342973, RefRangeEnd = 342974, XrefRangeStart = 342973, XrefRangeEnd = 342974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScienceMatModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, Quaternion rotation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScienceMatModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScienceMatModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011808 RID: 71688 RVA: 0x00095CFA File Offset: 0x00093EFA
		public ScienceMatModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400B5EE RID: 46574
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;
	}
}
