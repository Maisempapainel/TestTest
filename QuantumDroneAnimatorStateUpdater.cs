using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C15 RID: 3093
	public class QuantumDroneAnimatorStateUpdater : StateMachineBehaviour
	{
		// Token: 0x0600FC5A RID: 64602 RVA: 0x0040CBEC File Offset: 0x0040ADEC
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDroneAnimatorStateUpdater()
		{
			Il2CppClassPointerStore<QuantumDroneAnimatorStateUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDroneAnimatorStateUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneAnimatorStateUpdater>.NativeClassPtr);
			QuantumDroneAnimatorStateUpdater.NativeFieldInfoPtr__currentStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimatorStateUpdater>.NativeClassPtr, "_currentStateHash");
			QuantumDroneAnimatorStateUpdater.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimatorStateUpdater>.NativeClassPtr, 100694273);
			QuantumDroneAnimatorStateUpdater.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimatorStateUpdater>.NativeClassPtr, 100694274);
		}

		// Token: 0x0600FC5B RID: 64603 RVA: 0x0040CC58 File Offset: 0x0040AE58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320443, XrefRangeEnd = 320446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), QuantumDroneAnimatorStateUpdater.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC5C RID: 64604 RVA: 0x0040CCC4 File Offset: 0x0040AEC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320446, XrefRangeEnd = 320450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDroneAnimatorStateUpdater() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAnimatorStateUpdater>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimatorStateUpdater.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC5D RID: 64605 RVA: 0x000878A0 File Offset: 0x00085AA0
		public QuantumDroneAnimatorStateUpdater(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700516E RID: 20846
		// (get) Token: 0x0600FC5E RID: 64606 RVA: 0x0040CD00 File Offset: 0x0040AF00
		// (set) Token: 0x0600FC5F RID: 64607 RVA: 0x000878A9 File Offset: 0x00085AA9
		public unsafe int _currentStateHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimatorStateUpdater.NativeFieldInfoPtr__currentStateHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimatorStateUpdater.NativeFieldInfoPtr__currentStateHash)) = value;
			}
		}

		// Token: 0x0400A3D8 RID: 41944
		private static readonly IntPtr NativeFieldInfoPtr__currentStateHash;

		// Token: 0x0400A3D9 RID: 41945
		private static readonly IntPtr NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400A3DA RID: 41946
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
