using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x02000404 RID: 1028
	public class GhostDroneDebugDisplayController : GenericDebugTextHUDController<GhostDroneDebugDisplay>
	{
		// Token: 0x06005A39 RID: 23097 RVA: 0x001FF1C8 File Offset: 0x001FD3C8
		// Note: this type is marked as 'beforefieldinit'.
		static GhostDroneDebugDisplayController()
		{
			Il2CppClassPointerStore<GhostDroneDebugDisplayController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "GhostDroneDebugDisplayController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GhostDroneDebugDisplayController>.NativeClassPtr);
			GhostDroneDebugDisplayController.NativeMethodInfoPtr_GetAllPossibleTargets_Protected_Virtual_IEnumerable_1_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneDebugDisplayController>.NativeClassPtr, 100675180);
			GhostDroneDebugDisplayController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneDebugDisplayController>.NativeClassPtr, 100675181);
		}

		// Token: 0x06005A3A RID: 23098 RVA: 0x001FF220 File Offset: 0x001FD420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 136530, XrefRangeEnd = 136554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<GameObject> GetAllPossibleTargets()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GhostDroneDebugDisplayController.NativeMethodInfoPtr_GetAllPossibleTargets_Protected_Virtual_IEnumerable_1_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<GameObject>>(intPtr3) : null;
		}

		// Token: 0x06005A3B RID: 23099 RVA: 0x001FF26C File Offset: 0x001FD46C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 136554, XrefRangeEnd = 136557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GhostDroneDebugDisplayController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GhostDroneDebugDisplayController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneDebugDisplayController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005A3C RID: 23100 RVA: 0x00030CEE File Offset: 0x0002EEEE
		public GhostDroneDebugDisplayController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003B62 RID: 15202
		private static readonly IntPtr NativeMethodInfoPtr_GetAllPossibleTargets_Protected_Virtual_IEnumerable_1_GameObject_0;

		// Token: 0x04003B63 RID: 15203
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001349 RID: 4937
		[ObfuscatedName("MonomiPark.SlimeRancher.GhostDroneDebugDisplayController+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060163F6 RID: 91126 RVA: 0x00553E88 File Offset: 0x00552088
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GhostDroneDebugDisplayController.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GhostDroneDebugDisplayController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GhostDroneDebugDisplayController.__c>.NativeClassPtr);
				GhostDroneDebugDisplayController.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GhostDroneDebugDisplayController.__c>.NativeClassPtr, "<>9");
				GhostDroneDebugDisplayController.__c.NativeFieldInfoPtr___9__0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GhostDroneDebugDisplayController.__c>.NativeClassPtr, "<>9__0_0");
				GhostDroneDebugDisplayController.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneDebugDisplayController.__c>.NativeClassPtr, 100675183);
				GhostDroneDebugDisplayController.__c.NativeMethodInfoPtr__GetAllPossibleTargets_b__0_0_Internal_GameObject_ComponentAcquisitionDroneController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GhostDroneDebugDisplayController.__c>.NativeClassPtr, 100675184);
			}

			// Token: 0x060163F7 RID: 91127 RVA: 0x00553F04 File Offset: 0x00552104
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GhostDroneDebugDisplayController.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneDebugDisplayController.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060163F8 RID: 91128 RVA: 0x00553F40 File Offset: 0x00552140
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GameObject _GetAllPossibleTargets_b__0_0(ComponentAcquisitionDroneController region)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(region);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GhostDroneDebugDisplayController.__c.NativeMethodInfoPtr__GetAllPossibleTargets_b__0_0_Internal_GameObject_ComponentAcquisitionDroneController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}

			// Token: 0x060163F9 RID: 91129 RVA: 0x000BD17E File Offset: 0x000BB37E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007366 RID: 29542
			// (get) Token: 0x060163FA RID: 91130 RVA: 0x00553F90 File Offset: 0x00552190
			// (set) Token: 0x060163FB RID: 91131 RVA: 0x000BD187 File Offset: 0x000BB387
			public unsafe static GhostDroneDebugDisplayController.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GhostDroneDebugDisplayController.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GhostDroneDebugDisplayController.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GhostDroneDebugDisplayController.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007367 RID: 29543
			// (get) Token: 0x060163FC RID: 91132 RVA: 0x00553FB8 File Offset: 0x005521B8
			// (set) Token: 0x060163FD RID: 91133 RVA: 0x000BD199 File Offset: 0x000BB399
			public unsafe static Func<ComponentAcquisitionDroneController, GameObject> __9__0_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GhostDroneDebugDisplayController.__c.NativeFieldInfoPtr___9__0_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ComponentAcquisitionDroneController, GameObject>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GhostDroneDebugDisplayController.__c.NativeFieldInfoPtr___9__0_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E7AD RID: 59309
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400E7AE RID: 59310
			private static readonly IntPtr NativeFieldInfoPtr___9__0_0;

			// Token: 0x0400E7AF RID: 59311
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E7B0 RID: 59312
			private static readonly IntPtr NativeMethodInfoPtr__GetAllPossibleTargets_b__0_0_Internal_GameObject_ComponentAcquisitionDroneController_0;
		}
	}
}
