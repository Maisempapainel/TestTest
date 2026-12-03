using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Drone.Data;
using Il2CppTMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x02000884 RID: 2180
	public class DroneMarketPriceWidget : DroneCountStepperWidgetBase
	{
		// Token: 0x0600B058 RID: 45144 RVA: 0x003192F8 File Offset: 0x003174F8
		// Note: this type is marked as 'beforefieldinit'.
		static DroneMarketPriceWidget()
		{
			Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneMarketPriceWidget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr);
			DroneMarketPriceWidget.NativeFieldInfoPtr__valueLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr, "_valueLabel");
			DroneMarketPriceWidget.NativeFieldInfoPtr__changeIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr, "_changeIcon");
			DroneMarketPriceWidget.NativeFieldInfoPtr__changeLessSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr, "_changeLessSprite");
			DroneMarketPriceWidget.NativeFieldInfoPtr__changeNeutralSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr, "_changeNeutralSprite");
			DroneMarketPriceWidget.NativeFieldInfoPtr__changeMoreSprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr, "_changeMoreSprite");
			DroneMarketPriceWidget.NativeMethodInfoPtr_PickChangeSprite_Private_Sprite_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr, 100684971);
			DroneMarketPriceWidget.NativeMethodInfoPtr_SetData_Public_Virtual_Void_DroneCloudInventoryItemViewModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr, 100684972);
			DroneMarketPriceWidget.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr, 100684973);
		}

		// Token: 0x0600B059 RID: 45145 RVA: 0x003193C8 File Offset: 0x003175C8
		[CallerCount(0)]
		public unsafe Sprite PickChangeSprite(int delta)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref delta;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMarketPriceWidget.NativeMethodInfoPtr_PickChangeSprite_Private_Sprite_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
		}

		// Token: 0x0600B05A RID: 45146 RVA: 0x00319414 File Offset: 0x00317614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224860, XrefRangeEnd = 224868, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetData(DroneCloudInventoryItemViewModel cloudItem)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cloudItem);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneMarketPriceWidget.NativeMethodInfoPtr_SetData_Public_Virtual_Void_DroneCloudInventoryItemViewModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B05B RID: 45147 RVA: 0x00319464 File Offset: 0x00317664
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneMarketPriceWidget() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneMarketPriceWidget>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneMarketPriceWidget.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B05C RID: 45148 RVA: 0x0005E0FA File Offset: 0x0005C2FA
		public DroneMarketPriceWidget(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003758 RID: 14168
		// (get) Token: 0x0600B05D RID: 45149 RVA: 0x003194A0 File Offset: 0x003176A0
		// (set) Token: 0x0600B05E RID: 45150 RVA: 0x0005E103 File Offset: 0x0005C303
		public unsafe TMP_Text _valueLabel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketPriceWidget.NativeFieldInfoPtr__valueLabel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TMP_Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketPriceWidget.NativeFieldInfoPtr__valueLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003759 RID: 14169
		// (get) Token: 0x0600B05F RID: 45151 RVA: 0x003194D0 File Offset: 0x003176D0
		// (set) Token: 0x0600B060 RID: 45152 RVA: 0x0005E122 File Offset: 0x0005C322
		public unsafe Image _changeIcon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketPriceWidget.NativeFieldInfoPtr__changeIcon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketPriceWidget.NativeFieldInfoPtr__changeIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700375A RID: 14170
		// (get) Token: 0x0600B061 RID: 45153 RVA: 0x00319500 File Offset: 0x00317700
		// (set) Token: 0x0600B062 RID: 45154 RVA: 0x0005E141 File Offset: 0x0005C341
		public unsafe Sprite _changeLessSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketPriceWidget.NativeFieldInfoPtr__changeLessSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketPriceWidget.NativeFieldInfoPtr__changeLessSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700375B RID: 14171
		// (get) Token: 0x0600B063 RID: 45155 RVA: 0x00319530 File Offset: 0x00317730
		// (set) Token: 0x0600B064 RID: 45156 RVA: 0x0005E160 File Offset: 0x0005C360
		public unsafe Sprite _changeNeutralSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketPriceWidget.NativeFieldInfoPtr__changeNeutralSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketPriceWidget.NativeFieldInfoPtr__changeNeutralSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700375C RID: 14172
		// (get) Token: 0x0600B065 RID: 45157 RVA: 0x00319560 File Offset: 0x00317760
		// (set) Token: 0x0600B066 RID: 45158 RVA: 0x0005E17F File Offset: 0x0005C37F
		public unsafe Sprite _changeMoreSprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketPriceWidget.NativeFieldInfoPtr__changeMoreSprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneMarketPriceWidget.NativeFieldInfoPtr__changeMoreSprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007375 RID: 29557
		private static readonly IntPtr NativeFieldInfoPtr__valueLabel;

		// Token: 0x04007376 RID: 29558
		private static readonly IntPtr NativeFieldInfoPtr__changeIcon;

		// Token: 0x04007377 RID: 29559
		private static readonly IntPtr NativeFieldInfoPtr__changeLessSprite;

		// Token: 0x04007378 RID: 29560
		private static readonly IntPtr NativeFieldInfoPtr__changeNeutralSprite;

		// Token: 0x04007379 RID: 29561
		private static readonly IntPtr NativeFieldInfoPtr__changeMoreSprite;

		// Token: 0x0400737A RID: 29562
		private static readonly IntPtr NativeMethodInfoPtr_PickChangeSprite_Private_Sprite_Int32_0;

		// Token: 0x0400737B RID: 29563
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Virtual_Void_DroneCloudInventoryItemViewModel_0;

		// Token: 0x0400737C RID: 29564
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
