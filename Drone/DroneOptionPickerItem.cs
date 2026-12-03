using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.UI.Framework.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x02000887 RID: 2183
	public class DroneOptionPickerItem : MonoBehaviour
	{
		// Token: 0x0600B0B0 RID: 45232 RVA: 0x0031A370 File Offset: 0x00318570
		// Note: this type is marked as 'beforefieldinit'.
		static DroneOptionPickerItem()
		{
			Il2CppClassPointerStore<DroneOptionPickerItem>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneOptionPickerItem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneOptionPickerItem>.NativeClassPtr);
			DroneOptionPickerItem.NativeFieldInfoPtr__icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerItem>.NativeClassPtr, "_icon");
			DroneOptionPickerItem.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneOptionPickerItem>.NativeClassPtr, "_data");
			DroneOptionPickerItem.NativeMethodInfoPtr_SetData_Public_Void_IUIDisplayData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerItem>.NativeClassPtr, 100684997);
			DroneOptionPickerItem.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData__BindItem_Private_Virtual_Final_New_Void_Int32_IUIDisplayData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerItem>.NativeClassPtr, 100684998);
			DroneOptionPickerItem.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData__UnbindItem_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerItem>.NativeClassPtr, 100684999);
			DroneOptionPickerItem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneOptionPickerItem>.NativeClassPtr, 100685000);
		}

		// Token: 0x0600B0B1 RID: 45233 RVA: 0x0031A418 File Offset: 0x00318618
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225175, XrefRangeEnd = 225181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetData(IUIDisplayData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerItem.NativeMethodInfoPtr_SetData_Public_Void_IUIDisplayData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0B2 RID: 45234 RVA: 0x0031A45C File Offset: 0x0031865C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 225181, XrefRangeEnd = 225187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData__BindItem(int index, IUIDisplayData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerItem.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData__BindItem_Private_Virtual_Final_New_Void_Int32_IUIDisplayData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0B3 RID: 45235 RVA: 0x0031A4AC File Offset: 0x003186AC
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData__UnbindItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerItem.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData__UnbindItem_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0B4 RID: 45236 RVA: 0x0031A4E0 File Offset: 0x003186E0
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneOptionPickerItem() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneOptionPickerItem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneOptionPickerItem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B0B5 RID: 45237 RVA: 0x0005E496 File Offset: 0x0005C696
		public DroneOptionPickerItem(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003776 RID: 14198
		// (get) Token: 0x0600B0B6 RID: 45238 RVA: 0x0031A51C File Offset: 0x0031871C
		// (set) Token: 0x0600B0B7 RID: 45239 RVA: 0x0005E49F File Offset: 0x0005C69F
		public unsafe Image _icon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerItem.NativeFieldInfoPtr__icon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Image>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerItem.NativeFieldInfoPtr__icon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003777 RID: 14199
		// (get) Token: 0x0600B0B8 RID: 45240 RVA: 0x0031A54C File Offset: 0x0031874C
		// (set) Token: 0x0600B0B9 RID: 45241 RVA: 0x0005E4BE File Offset: 0x0005C6BE
		public unsafe IUIDisplayData _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerItem.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IUIDisplayData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneOptionPickerItem.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040073AF RID: 29615
		private static readonly IntPtr NativeFieldInfoPtr__icon;

		// Token: 0x040073B0 RID: 29616
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x040073B1 RID: 29617
		private static readonly IntPtr NativeMethodInfoPtr_SetData_Public_Void_IUIDisplayData_0;

		// Token: 0x040073B2 RID: 29618
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData__BindItem_Private_Virtual_Final_New_Void_Int32_IUIDisplayData_0;

		// Token: 0x040073B3 RID: 29619
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData__UnbindItem_Private_Virtual_Final_New_Void_0;

		// Token: 0x040073B4 RID: 29620
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
