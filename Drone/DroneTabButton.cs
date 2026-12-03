using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x0200088D RID: 2189
	public class DroneTabButton : MonoBehaviour
	{
		// Token: 0x0600B1CF RID: 45519 RVA: 0x0031D6EC File Offset: 0x0031B8EC
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTabButton()
		{
			Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneTabButton");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr);
			DroneTabButton.NativeFieldInfoPtr_OnClicked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr, "OnClicked");
			DroneTabButton.NativeFieldInfoPtr__labelText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr, "_labelText");
			DroneTabButton.NativeFieldInfoPtr__target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr, "_target");
			DroneTabButton.NativeMethodInfoPtr_add_OnClicked_Public_add_Void_Action_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr, 100685076);
			DroneTabButton.NativeMethodInfoPtr_remove_OnClicked_Public_rem_Void_Action_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr, 100685077);
			DroneTabButton.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_DroneTabSetup__BindItem_Private_Virtual_Final_New_Void_Int32_DroneTabSetup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr, 100685078);
			DroneTabButton.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_DroneTabSetup__UnbindItem_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr, 100685079);
			DroneTabButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerClickHandler_OnPointerClick_Private_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr, 100685080);
			DroneTabButton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr, 100685081);
		}

		// Token: 0x0600B1D0 RID: 45520 RVA: 0x0031D7D0 File Offset: 0x0031B9D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226221, XrefRangeEnd = 226226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnClicked(Action<Il2CppSystem.Object> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTabButton.NativeMethodInfoPtr_add_OnClicked_Public_add_Void_Action_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1D1 RID: 45521 RVA: 0x0031D814 File Offset: 0x0031BA14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226226, XrefRangeEnd = 226231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnClicked(Action<Il2CppSystem.Object> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTabButton.NativeMethodInfoPtr_remove_OnClicked_Public_rem_Void_Action_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1D2 RID: 45522 RVA: 0x0031D858 File Offset: 0x0031BA58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226231, XrefRangeEnd = 226234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_DroneTabSetup__BindItem(int index, DroneTabSetup data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref index;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTabButton.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_DroneTabSetup__BindItem_Private_Virtual_Final_New_Void_Int32_DroneTabSetup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1D3 RID: 45523 RVA: 0x0031D8A8 File Offset: 0x0031BAA8
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_DroneTabSetup__UnbindItem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTabButton.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_DroneTabSetup__UnbindItem_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1D4 RID: 45524 RVA: 0x0031D8DC File Offset: 0x0031BADC
		[CallerCount(0)]
		public unsafe virtual void UnityEngine_EventSystems_IPointerClickHandler_OnPointerClick(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTabButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerClickHandler_OnPointerClick_Private_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1D5 RID: 45525 RVA: 0x0031D920 File Offset: 0x0031BB20
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTabButton() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTabButton>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTabButton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B1D6 RID: 45526 RVA: 0x0005F16B File Offset: 0x0005D36B
		public DroneTabButton(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170037DB RID: 14299
		// (get) Token: 0x0600B1D7 RID: 45527 RVA: 0x0031D95C File Offset: 0x0031BB5C
		// (set) Token: 0x0600B1D8 RID: 45528 RVA: 0x0005F174 File Offset: 0x0005D374
		public unsafe Action<Il2CppSystem.Object> OnClicked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabButton.NativeFieldInfoPtr_OnClicked);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Il2CppSystem.Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabButton.NativeFieldInfoPtr_OnClicked), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037DC RID: 14300
		// (get) Token: 0x0600B1D9 RID: 45529 RVA: 0x0031D98C File Offset: 0x0031BB8C
		// (set) Token: 0x0600B1DA RID: 45530 RVA: 0x0005F193 File Offset: 0x0005D393
		public unsafe LocalizeStringEvent _labelText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabButton.NativeFieldInfoPtr__labelText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizeStringEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabButton.NativeFieldInfoPtr__labelText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037DD RID: 14301
		// (get) Token: 0x0600B1DB RID: 45531 RVA: 0x0031D9BC File Offset: 0x0031BBBC
		// (set) Token: 0x0600B1DC RID: 45532 RVA: 0x0005F1B2 File Offset: 0x0005D3B2
		public unsafe Il2CppSystem.Object _target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabButton.NativeFieldInfoPtr__target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTabButton.NativeFieldInfoPtr__target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400745E RID: 29790
		private static readonly IntPtr NativeFieldInfoPtr_OnClicked;

		// Token: 0x0400745F RID: 29791
		private static readonly IntPtr NativeFieldInfoPtr__labelText;

		// Token: 0x04007460 RID: 29792
		private static readonly IntPtr NativeFieldInfoPtr__target;

		// Token: 0x04007461 RID: 29793
		private static readonly IntPtr NativeMethodInfoPtr_add_OnClicked_Public_add_Void_Action_1_Object_0;

		// Token: 0x04007462 RID: 29794
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnClicked_Public_rem_Void_Action_1_Object_0;

		// Token: 0x04007463 RID: 29795
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_DroneTabSetup__BindItem_Private_Virtual_Final_New_Void_Int32_DroneTabSetup_0;

		// Token: 0x04007464 RID: 29796
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IListViewEntry_MonomiPark_SlimeRancher_UI_Drone_DroneTabSetup__UnbindItem_Private_Virtual_Final_New_Void_0;

		// Token: 0x04007465 RID: 29797
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerClickHandler_OnPointerClick_Private_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04007466 RID: 29798
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
