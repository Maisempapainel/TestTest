using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D13 RID: 3347
	public class EchoNetModel : GadgetModel
	{
		// Token: 0x060113A3 RID: 70563 RVA: 0x0045A070 File Offset: 0x00458270
		// Note: this type is marked as 'beforefieldinit'.
		static EchoNetModel()
		{
			Il2CppClassPointerStore<EchoNetModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "EchoNetModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EchoNetModel>.NativeClassPtr);
			EchoNetModel.NativeFieldInfoPtr_lastSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EchoNetModel>.NativeClassPtr, "lastSpawnTime");
			EchoNetModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EchoNetModel>.NativeClassPtr, 100697029);
			EchoNetModel.NativeMethodInfoPtr_Push_Public_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EchoNetModel>.NativeClassPtr, 100697030);
			EchoNetModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EchoNetModel>.NativeClassPtr, 100697031);
		}

		// Token: 0x060113A4 RID: 70564 RVA: 0x0045A0F0 File Offset: 0x004582F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342975, RefRangeEnd = 342977, XrefRangeStart = 342975, XrefRangeEnd = 342977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EchoNetModel(ActorId actorId, IdentifiableType identType, SceneGroup sceneGroup, Vector3 pos, bool isPrePlaced) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EchoNetModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(identType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EchoNetModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113A5 RID: 70565 RVA: 0x0045A178 File Offset: 0x00458378
		[CallerCount(0)]
		public unsafe void Push(double lastSpawnTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref lastSpawnTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EchoNetModel.NativeMethodInfoPtr_Push_Public_Void_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113A6 RID: 70566 RVA: 0x0045A1B8 File Offset: 0x004583B8
		[CallerCount(0)]
		public unsafe void Pull(out double lastSpawnTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &lastSpawnTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EchoNetModel.NativeMethodInfoPtr_Pull_Public_Void_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113A7 RID: 70567 RVA: 0x00093F7F File Offset: 0x0009217F
		public EchoNetModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005941 RID: 22849
		// (get) Token: 0x060113A8 RID: 70568 RVA: 0x0045A1F8 File Offset: 0x004583F8
		// (set) Token: 0x060113A9 RID: 70569 RVA: 0x00093F88 File Offset: 0x00092188
		public unsafe double lastSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EchoNetModel.NativeFieldInfoPtr_lastSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EchoNetModel.NativeFieldInfoPtr_lastSpawnTime)) = value;
			}
		}

		// Token: 0x0400B2CF RID: 45775
		private static readonly IntPtr NativeFieldInfoPtr_lastSpawnTime;

		// Token: 0x0400B2D0 RID: 45776
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0;

		// Token: 0x0400B2D1 RID: 45777
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Double_0;

		// Token: 0x0400B2D2 RID: 45778
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_Double_0;
	}
}
