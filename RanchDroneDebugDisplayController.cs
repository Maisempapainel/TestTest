using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x02000402 RID: 1026
	public class RanchDroneDebugDisplayController : GenericDebugTextHUDController<RanchDroneDebugDisplay>
	{
		// Token: 0x06005A30 RID: 23088 RVA: 0x001FF068 File Offset: 0x001FD268
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneDebugDisplayController()
		{
			Il2CppClassPointerStore<RanchDroneDebugDisplayController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "RanchDroneDebugDisplayController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneDebugDisplayController>.NativeClassPtr);
			RanchDroneDebugDisplayController.NativeFieldInfoPtr__targets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugDisplayController>.NativeClassPtr, "_targets");
			RanchDroneDebugDisplayController.NativeMethodInfoPtr_GetAllPossibleTargets_Protected_Virtual_IEnumerable_1_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneDebugDisplayController>.NativeClassPtr, 100675177);
			RanchDroneDebugDisplayController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneDebugDisplayController>.NativeClassPtr, 100675178);
		}

		// Token: 0x06005A31 RID: 23089 RVA: 0x001FF0D4 File Offset: 0x001FD2D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 136491, XrefRangeEnd = 136517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<GameObject> GetAllPossibleTargets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneDebugDisplayController.NativeMethodInfoPtr_GetAllPossibleTargets_Protected_Virtual_IEnumerable_1_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<GameObject>>(intPtr3) : null;
		}

		// Token: 0x06005A32 RID: 23090 RVA: 0x001FF120 File Offset: 0x001FD320
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 136517, XrefRangeEnd = 136527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneDebugDisplayController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneDebugDisplayController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneDebugDisplayController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005A33 RID: 23091 RVA: 0x00030C84 File Offset: 0x0002EE84
		public RanchDroneDebugDisplayController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001CEA RID: 7402
		// (get) Token: 0x06005A34 RID: 23092 RVA: 0x001FF15C File Offset: 0x001FD35C
		// (set) Token: 0x06005A35 RID: 23093 RVA: 0x00030C8D File Offset: 0x0002EE8D
		public unsafe List<GameObject> _targets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugDisplayController.NativeFieldInfoPtr__targets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugDisplayController.NativeFieldInfoPtr__targets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003B5E RID: 15198
		private static readonly IntPtr NativeFieldInfoPtr__targets;

		// Token: 0x04003B5F RID: 15199
		private static readonly IntPtr NativeMethodInfoPtr_GetAllPossibleTargets_Protected_Virtual_IEnumerable_1_GameObject_0;

		// Token: 0x04003B60 RID: 15200
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
