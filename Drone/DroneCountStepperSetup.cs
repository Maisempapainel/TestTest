using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200087D RID: 2173
	public class DroneCountStepperSetup : Object
	{
		// Token: 0x0600AFDF RID: 45023 RVA: 0x00317DA0 File Offset: 0x00315FA0
		// Note: this type is marked as 'beforefieldinit'.
		static DroneCountStepperSetup()
		{
			Il2CppClassPointerStore<DroneCountStepperSetup>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneCountStepperSetup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCountStepperSetup>.NativeClassPtr);
			DroneCountStepperSetup.NativeFieldInfoPtr_Mode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperSetup>.NativeClassPtr, "Mode");
			DroneCountStepperSetup.NativeFieldInfoPtr_ItemEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCountStepperSetup>.NativeClassPtr, "ItemEntry");
			DroneCountStepperSetup.NativeMethodInfoPtr__ctor_Public_Void_DroneCountStepperMode_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCountStepperSetup>.NativeClassPtr, 100684938);
		}

		// Token: 0x0600AFE0 RID: 45024 RVA: 0x00317E0C File Offset: 0x0031600C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 224569, RefRangeEnd = 224579, XrefRangeStart = 224567, XrefRangeEnd = 224569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCountStepperSetup(DroneCountStepperMode mode, DroneCloudInventoryItemViewModel itemEntry) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCountStepperSetup>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref mode;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(itemEntry);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCountStepperSetup.NativeMethodInfoPtr__ctor_Public_Void_DroneCountStepperMode_DroneCloudInventoryItemViewModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600AFE1 RID: 45025 RVA: 0x0005DBEF File Offset: 0x0005BDEF
		public DroneCountStepperSetup(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700372F RID: 14127
		// (get) Token: 0x0600AFE2 RID: 45026 RVA: 0x00317E68 File Offset: 0x00316068
		// (set) Token: 0x0600AFE3 RID: 45027 RVA: 0x0005DBF8 File Offset: 0x0005BDF8
		public unsafe DroneCountStepperMode Mode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperSetup.NativeFieldInfoPtr_Mode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperSetup.NativeFieldInfoPtr_Mode)) = value;
			}
		}

		// Token: 0x17003730 RID: 14128
		// (get) Token: 0x0600AFE4 RID: 45028 RVA: 0x00317E90 File Offset: 0x00316090
		// (set) Token: 0x0600AFE5 RID: 45029 RVA: 0x0005DC13 File Offset: 0x0005BE13
		public unsafe DroneCloudInventoryItemViewModel ItemEntry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperSetup.NativeFieldInfoPtr_ItemEntry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneCloudInventoryItemViewModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCountStepperSetup.NativeFieldInfoPtr_ItemEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007332 RID: 29490
		private static readonly IntPtr NativeFieldInfoPtr_Mode;

		// Token: 0x04007333 RID: 29491
		private static readonly IntPtr NativeFieldInfoPtr_ItemEntry;

		// Token: 0x04007334 RID: 29492
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneCountStepperMode_DroneCloudInventoryItemViewModel_0;
	}
}
