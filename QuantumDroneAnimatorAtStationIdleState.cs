using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C12 RID: 3090
	public class QuantumDroneAnimatorAtStationIdleState : StateMachineBehaviour
	{
		// Token: 0x0600FC48 RID: 64584 RVA: 0x0040C838 File Offset: 0x0040AA38
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDroneAnimatorAtStationIdleState()
		{
			Il2CppClassPointerStore<QuantumDroneAnimatorAtStationIdleState>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDroneAnimatorAtStationIdleState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneAnimatorAtStationIdleState>.NativeClassPtr);
			QuantumDroneAnimatorAtStationIdleState.NativeFieldInfoPtr__atStationHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimatorAtStationIdleState>.NativeClassPtr, "_atStationHash");
			QuantumDroneAnimatorAtStationIdleState.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimatorAtStationIdleState>.NativeClassPtr, 100694267);
			QuantumDroneAnimatorAtStationIdleState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimatorAtStationIdleState>.NativeClassPtr, 100694268);
		}

		// Token: 0x0600FC49 RID: 64585 RVA: 0x0040C8A4 File Offset: 0x0040AAA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320427, XrefRangeEnd = 320429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), QuantumDroneAnimatorAtStationIdleState.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC4A RID: 64586 RVA: 0x0040C910 File Offset: 0x0040AB10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320429, XrefRangeEnd = 320433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDroneAnimatorAtStationIdleState() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAnimatorAtStationIdleState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimatorAtStationIdleState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC4B RID: 64587 RVA: 0x00087834 File Offset: 0x00085A34
		public QuantumDroneAnimatorAtStationIdleState(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700516B RID: 20843
		// (get) Token: 0x0600FC4C RID: 64588 RVA: 0x0040C94C File Offset: 0x0040AB4C
		// (set) Token: 0x0600FC4D RID: 64589 RVA: 0x0008783D File Offset: 0x00085A3D
		public unsafe int _atStationHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimatorAtStationIdleState.NativeFieldInfoPtr__atStationHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimatorAtStationIdleState.NativeFieldInfoPtr__atStationHash)) = value;
			}
		}

		// Token: 0x0400A3CF RID: 41935
		private static readonly IntPtr NativeFieldInfoPtr__atStationHash;

		// Token: 0x0400A3D0 RID: 41936
		private static readonly IntPtr NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400A3D1 RID: 41937
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
