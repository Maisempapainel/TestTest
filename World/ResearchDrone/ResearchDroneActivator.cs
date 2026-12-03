using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.ResearchDrone
{
	// Token: 0x0200046A RID: 1130
	public class ResearchDroneActivator : UIActivator
	{
		// Token: 0x060061DC RID: 25052 RVA: 0x0021512C File Offset: 0x0021332C
		// Note: this type is marked as 'beforefieldinit'.
		static ResearchDroneActivator()
		{
			Il2CppClassPointerStore<ResearchDroneActivator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.ResearchDrone", "ResearchDroneActivator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResearchDroneActivator>.NativeClassPtr);
			ResearchDroneActivator.NativeFieldInfoPtr__researchDroneController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResearchDroneActivator>.NativeClassPtr, "_researchDroneController");
			ResearchDroneActivator.NativeMethodInfoPtr_OnInteract_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneActivator>.NativeClassPtr, 100675887);
			ResearchDroneActivator.NativeMethodInfoPtr_SetupUI_Protected_Virtual_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneActivator>.NativeClassPtr, 100675888);
			ResearchDroneActivator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResearchDroneActivator>.NativeClassPtr, 100675889);
		}

		// Token: 0x060061DD RID: 25053 RVA: 0x002151AC File Offset: 0x002133AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143605, XrefRangeEnd = 143609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnInteract()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResearchDroneActivator.NativeMethodInfoPtr_OnInteract_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061DE RID: 25054 RVA: 0x002151E8 File Offset: 0x002133E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 143609, XrefRangeEnd = 143619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetupUI(GameObject ui)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(ui);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResearchDroneActivator.NativeMethodInfoPtr_SetupUI_Protected_Virtual_Void_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061DF RID: 25055 RVA: 0x00215238 File Offset: 0x00213438
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 43666, RefRangeEnd = 43680, XrefRangeStart = 43666, XrefRangeEnd = 43680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResearchDroneActivator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResearchDroneActivator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResearchDroneActivator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060061E0 RID: 25056 RVA: 0x000354D0 File Offset: 0x000336D0
		public ResearchDroneActivator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F79 RID: 8057
		// (get) Token: 0x060061E1 RID: 25057 RVA: 0x00215274 File Offset: 0x00213474
		// (set) Token: 0x060061E2 RID: 25058 RVA: 0x000354D9 File Offset: 0x000336D9
		public unsafe ResearchDroneController _researchDroneController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneActivator.NativeFieldInfoPtr__researchDroneController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResearchDroneController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResearchDroneActivator.NativeFieldInfoPtr__researchDroneController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003FDF RID: 16351
		private static readonly IntPtr NativeFieldInfoPtr__researchDroneController;

		// Token: 0x04003FE0 RID: 16352
		private static readonly IntPtr NativeMethodInfoPtr_OnInteract_Protected_Virtual_Void_0;

		// Token: 0x04003FE1 RID: 16353
		private static readonly IntPtr NativeMethodInfoPtr_SetupUI_Protected_Virtual_Void_GameObject_0;

		// Token: 0x04003FE2 RID: 16354
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
