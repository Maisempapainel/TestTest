using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BEF RID: 3055
	public class DroneStationAnimatorInitState : StateMachineBehaviour
	{
		// Token: 0x0600F926 RID: 63782 RVA: 0x004028C4 File Offset: 0x00400AC4
		// Note: this type is marked as 'beforefieldinit'.
		static DroneStationAnimatorInitState()
		{
			Il2CppClassPointerStore<DroneStationAnimatorInitState>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneStationAnimatorInitState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStationAnimatorInitState>.NativeClassPtr);
			DroneStationAnimatorInitState.NativeFieldInfoPtr__uploadHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationAnimatorInitState>.NativeClassPtr, "_uploadHash");
			DroneStationAnimatorInitState.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAnimatorInitState>.NativeClassPtr, 100693920);
			DroneStationAnimatorInitState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationAnimatorInitState>.NativeClassPtr, 100693921);
		}

		// Token: 0x0600F927 RID: 63783 RVA: 0x00402930 File Offset: 0x00400B30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317602, XrefRangeEnd = 317604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(animator);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateInfo;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layerIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneStationAnimatorInitState.NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F928 RID: 63784 RVA: 0x0040299C File Offset: 0x00400B9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317604, XrefRangeEnd = 317608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStationAnimatorInitState() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStationAnimatorInitState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationAnimatorInitState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F929 RID: 63785 RVA: 0x00085C93 File Offset: 0x00083E93
		public DroneStationAnimatorInitState(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700503B RID: 20539
		// (get) Token: 0x0600F92A RID: 63786 RVA: 0x004029D8 File Offset: 0x00400BD8
		// (set) Token: 0x0600F92B RID: 63787 RVA: 0x00085C9C File Offset: 0x00083E9C
		public unsafe int _uploadHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAnimatorInitState.NativeFieldInfoPtr__uploadHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationAnimatorInitState.NativeFieldInfoPtr__uploadHash)) = value;
			}
		}

		// Token: 0x0400A1BA RID: 41402
		private static readonly IntPtr NativeFieldInfoPtr__uploadHash;

		// Token: 0x0400A1BB RID: 41403
		private static readonly IntPtr NativeMethodInfoPtr_OnStateEnter_Public_Virtual_Void_Animator_AnimatorStateInfo_Int32_0;

		// Token: 0x0400A1BC RID: 41404
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
