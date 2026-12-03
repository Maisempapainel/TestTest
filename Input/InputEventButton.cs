using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BA6 RID: 2982
	public class InputEventButton : MonoBehaviour
	{
		// Token: 0x0600F3D6 RID: 62422 RVA: 0x003F170C File Offset: 0x003EF90C
		// Note: this type is marked as 'beforefieldinit'.
		static InputEventButton()
		{
			Il2CppClassPointerStore<InputEventButton>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputEventButton");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr);
			InputEventButton.NativeFieldInfoPtr__pointerInside = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, "_pointerInside");
			InputEventButton.NativeFieldInfoPtr_InputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, "InputEvent");
			InputEventButton.NativeFieldInfoPtr__inputValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, "_inputValue");
			InputEventButton.NativeFieldInfoPtr__button = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, "_button");
			InputEventButton.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, 100693311);
			InputEventButton.NativeMethodInfoPtr_CreateInputEventData_Private_InputEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, 100693312);
			InputEventButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerDownHandler_OnPointerDown_Private_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, 100693313);
			InputEventButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp_Private_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, 100693314);
			InputEventButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerEnterHandler_OnPointerEnter_Private_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, 100693315);
			InputEventButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerExitHandler_OnPointerExit_Private_Virtual_Final_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, 100693316);
			InputEventButton.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr, 100693317);
		}

		// Token: 0x0600F3D7 RID: 62423 RVA: 0x003F1818 File Offset: 0x003EFA18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312170, XrefRangeEnd = 312181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventButton.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3D8 RID: 62424 RVA: 0x003F184C File Offset: 0x003EFA4C
		[CallerCount(0)]
		public unsafe InputEventData CreateInputEventData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventButton.NativeMethodInfoPtr_CreateInputEventData_Private_InputEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F3D9 RID: 62425 RVA: 0x003F1888 File Offset: 0x003EFA88
		[CallerCount(0)]
		public unsafe virtual void UnityEngine_EventSystems_IPointerDownHandler_OnPointerDown(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerDownHandler_OnPointerDown_Private_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3DA RID: 62426 RVA: 0x003F18CC File Offset: 0x003EFACC
		[CallerCount(0)]
		public unsafe virtual void UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp_Private_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3DB RID: 62427 RVA: 0x003F1910 File Offset: 0x003EFB10
		[CallerCount(0)]
		public unsafe virtual void UnityEngine_EventSystems_IPointerEnterHandler_OnPointerEnter(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerEnterHandler_OnPointerEnter_Private_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3DC RID: 62428 RVA: 0x003F1954 File Offset: 0x003EFB54
		[CallerCount(0)]
		public unsafe virtual void UnityEngine_EventSystems_IPointerExitHandler_OnPointerExit(PointerEventData eventData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventButton.NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerExitHandler_OnPointerExit_Private_Virtual_Final_New_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3DD RID: 62429 RVA: 0x003F1998 File Offset: 0x003EFB98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InputEventButton() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InputEventButton>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventButton.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F3DE RID: 62430 RVA: 0x00082FC5 File Offset: 0x000811C5
		public InputEventButton(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E87 RID: 20103
		// (get) Token: 0x0600F3DF RID: 62431 RVA: 0x003F19D4 File Offset: 0x003EFBD4
		// (set) Token: 0x0600F3E0 RID: 62432 RVA: 0x00082FCE File Offset: 0x000811CE
		public unsafe bool _pointerInside
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventButton.NativeFieldInfoPtr__pointerInside);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventButton.NativeFieldInfoPtr__pointerInside)) = value;
			}
		}

		// Token: 0x17004E88 RID: 20104
		// (get) Token: 0x0600F3E1 RID: 62433 RVA: 0x003F19FC File Offset: 0x003EFBFC
		// (set) Token: 0x0600F3E2 RID: 62434 RVA: 0x00082FE9 File Offset: 0x000811E9
		public unsafe InputEvent InputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventButton.NativeFieldInfoPtr_InputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventButton.NativeFieldInfoPtr_InputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004E89 RID: 20105
		// (get) Token: 0x0600F3E3 RID: 62435 RVA: 0x003F1A2C File Offset: 0x003EFC2C
		// (set) Token: 0x0600F3E4 RID: 62436 RVA: 0x00083008 File Offset: 0x00081208
		public unsafe float _inputValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventButton.NativeFieldInfoPtr__inputValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventButton.NativeFieldInfoPtr__inputValue)) = value;
			}
		}

		// Token: 0x17004E8A RID: 20106
		// (get) Token: 0x0600F3E5 RID: 62437 RVA: 0x003F1A54 File Offset: 0x003EFC54
		// (set) Token: 0x0600F3E6 RID: 62438 RVA: 0x00083023 File Offset: 0x00081223
		public unsafe Button _button
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventButton.NativeFieldInfoPtr__button);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Button>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InputEventButton.NativeFieldInfoPtr__button), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009E4F RID: 40527
		private static readonly IntPtr NativeFieldInfoPtr__pointerInside;

		// Token: 0x04009E50 RID: 40528
		private static readonly IntPtr NativeFieldInfoPtr_InputEvent;

		// Token: 0x04009E51 RID: 40529
		private static readonly IntPtr NativeFieldInfoPtr__inputValue;

		// Token: 0x04009E52 RID: 40530
		private static readonly IntPtr NativeFieldInfoPtr__button;

		// Token: 0x04009E53 RID: 40531
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04009E54 RID: 40532
		private static readonly IntPtr NativeMethodInfoPtr_CreateInputEventData_Private_InputEventData_0;

		// Token: 0x04009E55 RID: 40533
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerDownHandler_OnPointerDown_Private_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04009E56 RID: 40534
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerUpHandler_OnPointerUp_Private_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04009E57 RID: 40535
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerEnterHandler_OnPointerEnter_Private_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04009E58 RID: 40536
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_EventSystems_IPointerExitHandler_OnPointerExit_Private_Virtual_Final_New_Void_PointerEventData_0;

		// Token: 0x04009E59 RID: 40537
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
