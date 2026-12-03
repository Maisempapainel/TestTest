using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C14 RID: 3092
	public class QuantumDroneAnimatorBadProgramState : StateMachineBehaviour
	{
		// Token: 0x0600FC54 RID: 64596 RVA: 0x0040CAB0 File Offset: 0x0040ACB0
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDroneAnimatorBadProgramState()
		{
			Il2CppClassPointerStore<QuantumDroneAnimatorBadProgramState>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDroneAnimatorBadProgramState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneAnimatorBadProgramState>.NativeClassPtr);
			QuantumDroneAnimatorBadProgramState.NativeFieldInfoPtr__badProgramHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimatorBadProgramState>.NativeClassPtr, "_badProgramHash");
			QuantumDroneAnimatorBadProgramState.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimatorBadProgramState>.NativeClassPtr, 100694271);
			QuantumDroneAnimatorBadProgramState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimatorBadProgramState>.NativeClassPtr, 100694272);
		}

		// Token: 0x0600FC55 RID: 64597 RVA: 0x0040CB1C File Offset: 0x0040AD1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), QuantumDroneAnimatorBadProgramState.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC56 RID: 64598 RVA: 0x0040CB88 File Offset: 0x0040AD88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320439, XrefRangeEnd = 320443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDroneAnimatorBadProgramState() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAnimatorBadProgramState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimatorBadProgramState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC57 RID: 64599 RVA: 0x0008787C File Offset: 0x00085A7C
		public QuantumDroneAnimatorBadProgramState(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700516D RID: 20845
		// (get) Token: 0x0600FC58 RID: 64600 RVA: 0x0040CBC4 File Offset: 0x0040ADC4
		// (set) Token: 0x0600FC59 RID: 64601 RVA: 0x00087885 File Offset: 0x00085A85
		public unsafe int _badProgramHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimatorBadProgramState.NativeFieldInfoPtr__badProgramHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimatorBadProgramState.NativeFieldInfoPtr__badProgramHash)) = value;
			}
		}

		// Token: 0x0400A3D5 RID: 41941
		private static readonly IntPtr NativeFieldInfoPtr__badProgramHash;

		// Token: 0x0400A3D6 RID: 41942
		private static readonly IntPtr NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400A3D7 RID: 41943
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
