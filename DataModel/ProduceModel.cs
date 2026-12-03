using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D31 RID: 3377
	public class ProduceModel : ResourceModel
	{
		// Token: 0x0601177B RID: 71547 RVA: 0x00469A9C File Offset: 0x00467C9C
		// Note: this type is marked as 'beforefieldinit'.
		static ProduceModel()
		{
			Il2CppClassPointerStore<ProduceModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ProduceModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr);
			ProduceModel.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr, "_state");
			ProduceModel.NativeFieldInfoPtr__isEdibleChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr, "_isEdibleChanged");
			ProduceModel.NativeFieldInfoPtr_progressTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr, "progressTime");
			ProduceModel.NativeMethodInfoPtr_get_state_Public_get_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr, 100697690);
			ProduceModel.NativeMethodInfoPtr_set_state_Public_set_Void_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr, 100697691);
			ProduceModel.NativeMethodInfoPtr_add_IsEdibleChanged_Public_Virtual_Final_New_add_Void_IsEdibleChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr, 100697692);
			ProduceModel.NativeMethodInfoPtr_remove_IsEdibleChanged_Public_Virtual_Final_New_rem_Void_IsEdibleChangedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr, 100697693);
			ProduceModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr, 100697694);
			ProduceModel.NativeMethodInfoPtr_Push_Public_Void_State_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr, 100697695);
			ProduceModel.NativeMethodInfoPtr_Pull_Public_Void_byref_State_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr, 100697696);
		}

		// Token: 0x17005A3D RID: 23101
		// (get) Token: 0x0601177C RID: 71548 RVA: 0x00469B94 File Offset: 0x00467D94
		// (set) Token: 0x0601177D RID: 71549 RVA: 0x00469BD0 File Offset: 0x00467DD0
		public unsafe ResourceCycle.State state
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProduceModel.NativeMethodInfoPtr_get_state_Public_get_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 350661, RefRangeEnd = 350669, XrefRangeStart = 350661, XrefRangeEnd = 350661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProduceModel.NativeMethodInfoPtr_set_state_Public_set_Void_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0601177E RID: 71550 RVA: 0x00469C10 File Offset: 0x00467E10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350669, XrefRangeEnd = 350678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void add_IsEdibleChanged(IsEdibleChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProduceModel.NativeMethodInfoPtr_add_IsEdibleChanged_Public_Virtual_Final_New_add_Void_IsEdibleChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601177F RID: 71551 RVA: 0x00469C54 File Offset: 0x00467E54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350678, XrefRangeEnd = 350686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void remove_IsEdibleChanged(IsEdibleChangedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProduceModel.NativeMethodInfoPtr_remove_IsEdibleChanged_Public_Virtual_Final_New_rem_Void_IsEdibleChangedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011780 RID: 71552 RVA: 0x00469C98 File Offset: 0x00467E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350686, XrefRangeEnd = 350687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProduceModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, Quaternion rotation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ProduceModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProduceModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011781 RID: 71553 RVA: 0x00469D20 File Offset: 0x00467F20
		[CallerCount(0)]
		public unsafe void Push(ResourceCycle.State state, double progressTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref state;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref progressTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProduceModel.NativeMethodInfoPtr_Push_Public_Void_State_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011782 RID: 71554 RVA: 0x00469D6C File Offset: 0x00467F6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350687, RefRangeEnd = 350688, XrefRangeStart = 350687, XrefRangeEnd = 350687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out ResourceCycle.State state, out double progressTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &state;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &progressTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProduceModel.NativeMethodInfoPtr_Pull_Public_Void_byref_State_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011783 RID: 71555 RVA: 0x000958D0 File Offset: 0x00093AD0
		public ProduceModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A3A RID: 23098
		// (get) Token: 0x06011784 RID: 71556 RVA: 0x00469DB8 File Offset: 0x00467FB8
		// (set) Token: 0x06011785 RID: 71557 RVA: 0x000958D9 File Offset: 0x00093AD9
		public unsafe ResourceCycle.State _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProduceModel.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProduceModel.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x17005A3B RID: 23099
		// (get) Token: 0x06011786 RID: 71558 RVA: 0x00469DE0 File Offset: 0x00467FE0
		// (set) Token: 0x06011787 RID: 71559 RVA: 0x000958F4 File Offset: 0x00093AF4
		public unsafe IsEdibleChangedDelegate _isEdibleChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProduceModel.NativeFieldInfoPtr__isEdibleChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IsEdibleChangedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProduceModel.NativeFieldInfoPtr__isEdibleChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A3C RID: 23100
		// (get) Token: 0x06011788 RID: 71560 RVA: 0x00469E10 File Offset: 0x00468010
		// (set) Token: 0x06011789 RID: 71561 RVA: 0x00095913 File Offset: 0x00093B13
		public unsafe double progressTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProduceModel.NativeFieldInfoPtr_progressTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ProduceModel.NativeFieldInfoPtr_progressTime)) = value;
			}
		}

		// Token: 0x0400B593 RID: 46483
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x0400B594 RID: 46484
		private static readonly IntPtr NativeFieldInfoPtr__isEdibleChanged;

		// Token: 0x0400B595 RID: 46485
		private static readonly IntPtr NativeFieldInfoPtr_progressTime;

		// Token: 0x0400B596 RID: 46486
		private static readonly IntPtr NativeMethodInfoPtr_get_state_Public_get_State_0;

		// Token: 0x0400B597 RID: 46487
		private static readonly IntPtr NativeMethodInfoPtr_set_state_Public_set_Void_State_0;

		// Token: 0x0400B598 RID: 46488
		private static readonly IntPtr NativeMethodInfoPtr_add_IsEdibleChanged_Public_Virtual_Final_New_add_Void_IsEdibleChangedDelegate_0;

		// Token: 0x0400B599 RID: 46489
		private static readonly IntPtr NativeMethodInfoPtr_remove_IsEdibleChanged_Public_Virtual_Final_New_rem_Void_IsEdibleChangedDelegate_0;

		// Token: 0x0400B59A RID: 46490
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B59B RID: 46491
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_State_Double_0;

		// Token: 0x0400B59C RID: 46492
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_State_byref_Double_0;
	}
}
