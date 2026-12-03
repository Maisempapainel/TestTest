using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200087F RID: 2175
	public class DroneCountStepperWidgetBase : MonoBehaviour
	{
		// Token: 0x0600B00B RID: 45067 RVA: 0x0031858C File Offset: 0x0031678C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneCountStepperWidgetBase()
		{
			Il2CppClassPointerStore<DroneCountStepperWidgetBase>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneCountStepperWidgetBase");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCountStepperWidgetBase>.NativeClassPtr);
			DroneCountStepperWidgetBase.NativeMethodInfoPtr_SetData_Public_Abstract_Virtual_New_Void_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperWidgetBase>.NativeClassPtr, 100684951);
			DroneCountStepperWidgetBase.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperWidgetBase>.NativeClassPtr, 100684952);
		}

		// Token: 0x0600B00C RID: 45068 RVA: 0x003185E4 File Offset: 0x003167E4
		[CallerCount(0)]
		public unsafe virtual void SetData(DroneCloudInventoryItemViewModel cloudItem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cloudItem);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneCountStepperWidgetBase.NativeMethodInfoPtr_SetData_Public_Abstract_Virtual_New_Void_DroneCloudInventoryItemViewModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B00D RID: 45069 RVA: 0x00318634 File Offset: 0x00316834
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCountStepperWidgetBase() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCountStepperWidgetBase>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperWidgetBase.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B00E RID: 45070 RVA: 0x0005DDC6 File Offset: 0x0005BFC6
		public DroneCountStepperWidgetBase(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400734B RID: 29515
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Abstract_Virtual_New_Void_DroneCloudInventoryItemViewModel_0;

		// Token: 0x0400734C RID: 29516
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
