using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C13 RID: 3091
	public class QuantumDroneAnimatorAtStationState : StateMachineBehaviour
	{
		// Token: 0x0600FC4E RID: 64590 RVA: 0x0040C974 File Offset: 0x0040AB74
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDroneAnimatorAtStationState()
		{
			Il2CppClassPointerStore<QuantumDroneAnimatorAtStationState>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDroneAnimatorAtStationState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneAnimatorAtStationState>.NativeClassPtr);
			QuantumDroneAnimatorAtStationState.NativeFieldInfoPtr__atStationIdleHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimatorAtStationState>.NativeClassPtr, "_atStationIdleHash");
			QuantumDroneAnimatorAtStationState.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimatorAtStationState>.NativeClassPtr, 100694269);
			QuantumDroneAnimatorAtStationState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimatorAtStationState>.NativeClassPtr, 100694270);
		}

		// Token: 0x0600FC4F RID: 64591 RVA: 0x0040C9E0 File Offset: 0x0040ABE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320433, XrefRangeEnd = 320435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), QuantumDroneAnimatorAtStationState.NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC50 RID: 64592 RVA: 0x0040CA4C File Offset: 0x0040AC4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320435, XrefRangeEnd = 320439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDroneAnimatorAtStationState() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAnimatorAtStationState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimatorAtStationState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC51 RID: 64593 RVA: 0x00087858 File Offset: 0x00085A58
		public QuantumDroneAnimatorAtStationState(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700516C RID: 20844
		// (get) Token: 0x0600FC52 RID: 64594 RVA: 0x0040CA88 File Offset: 0x0040AC88
		// (set) Token: 0x0600FC53 RID: 64595 RVA: 0x00087861 File Offset: 0x00085A61
		public unsafe int _atStationIdleHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimatorAtStationState.NativeFieldInfoPtr__atStationIdleHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimatorAtStationState.NativeFieldInfoPtr__atStationIdleHash)) = value;
			}
		}

		// Token: 0x0400A3D2 RID: 41938
		private static readonly IntPtr NativeFieldInfoPtr__atStationIdleHash;

		// Token: 0x0400A3D3 RID: 41939
		private static readonly IntPtr NativeMethodInfoPtr_OnStateExit_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400A3D4 RID: 41940
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
