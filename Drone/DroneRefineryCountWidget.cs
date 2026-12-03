using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppTMPro;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200088B RID: 2187
	public class DroneRefineryCountWidget : DroneCountStepperWidgetBase
	{
		// Token: 0x0600B1BE RID: 45502 RVA: 0x0031D43C File Offset: 0x0031B63C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneRefineryCountWidget()
		{
			Il2CppClassPointerStore<DroneRefineryCountWidget>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneRefineryCountWidget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneRefineryCountWidget>.NativeClassPtr);
			DroneRefineryCountWidget.NativeFieldInfoPtr__countLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRefineryCountWidget>.NativeClassPtr, "_countLabel");
			DroneRefineryCountWidget.NativeFieldInfoPtr__countFormat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRefineryCountWidget>.NativeClassPtr, "_countFormat");
			DroneRefineryCountWidget.NativeMethodInfoPtr_SetData_Public_Virtual_Void_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRefineryCountWidget>.NativeClassPtr, 100685073);
			DroneRefineryCountWidget.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRefineryCountWidget>.NativeClassPtr, 100685074);
		}

		// Token: 0x0600B1BF RID: 45503 RVA: 0x0031D4BC File Offset: 0x0031B6BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226208, XrefRangeEnd = 226216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetData(DroneCloudInventoryItemViewModel cloudItem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cloudItem);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneRefineryCountWidget.NativeMethodInfoPtr_SetData_Public_Virtual_Void_DroneCloudInventoryItemViewModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1C0 RID: 45504 RVA: 0x0031D50C File Offset: 0x0031B70C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226216, XrefRangeEnd = 226221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneRefineryCountWidget() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneRefineryCountWidget>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRefineryCountWidget.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1C1 RID: 45505 RVA: 0x0005F0AF File Offset: 0x0005D2AF
		public DroneRefineryCountWidget(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170037D6 RID: 14294
		// (get) Token: 0x0600B1C2 RID: 45506 RVA: 0x0031D548 File Offset: 0x0031B748
		// (set) Token: 0x0600B1C3 RID: 45507 RVA: 0x0005F0B8 File Offset: 0x0005D2B8
		public unsafe TMP_Text _countLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryCountWidget.NativeFieldInfoPtr__countLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryCountWidget.NativeFieldInfoPtr__countLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037D7 RID: 14295
		// (get) Token: 0x0600B1C4 RID: 45508 RVA: 0x0031D578 File Offset: 0x0031B778
		// (set) Token: 0x0600B1C5 RID: 45509 RVA: 0x0005F0D7 File Offset: 0x0005D2D7
		public unsafe string _countFormat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryCountWidget.NativeFieldInfoPtr__countFormat);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRefineryCountWidget.NativeFieldInfoPtr__countFormat), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04007456 RID: 29782
		private static readonly IntPtr NativeFieldInfoPtr__countLabel;

		// Token: 0x04007457 RID: 29783
		private static readonly IntPtr NativeFieldInfoPtr__countFormat;

		// Token: 0x04007458 RID: 29784
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Virtual_Void_DroneCloudInventoryItemViewModel_0;

		// Token: 0x04007459 RID: 29785
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
