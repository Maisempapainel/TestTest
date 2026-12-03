using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BAF RID: 2991
	public class MouseLookSensitivityXProcessor : InputProcessor<float>
	{
		// Token: 0x0600F465 RID: 62565 RVA: 0x003F357C File Offset: 0x003F177C
		// Note: this type is marked as 'beforefieldinit'.
		static MouseLookSensitivityXProcessor()
		{
			Il2CppClassPointerStore<MouseLookSensitivityXProcessor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "MouseLookSensitivityXProcessor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseLookSensitivityXProcessor>.NativeClassPtr);
			MouseLookSensitivityXProcessor.NativeFieldInfoPtr__inputDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MouseLookSensitivityXProcessor>.NativeClassPtr, "_inputDirector");
			MouseLookSensitivityXProcessor.NativeMethodInfoPtr_Initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLookSensitivityXProcessor>.NativeClassPtr, 100693402);
			MouseLookSensitivityXProcessor.NativeMethodInfoPtr_Process_Public_Virtual_Single_Single_InputControl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLookSensitivityXProcessor>.NativeClassPtr, 100693403);
			MouseLookSensitivityXProcessor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLookSensitivityXProcessor>.NativeClassPtr, 100693404);
		}

		// Token: 0x0600F466 RID: 62566 RVA: 0x003F35FC File Offset: 0x003F17FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312932, XrefRangeEnd = 312938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseLookSensitivityXProcessor.NativeMethodInfoPtr_Initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F467 RID: 62567 RVA: 0x003F3624 File Offset: 0x003F1824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312938, XrefRangeEnd = 312953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float Process(float value, InputControl control)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(control);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MouseLookSensitivityXProcessor.NativeMethodInfoPtr_Process_Public_Virtual_Single_Single_InputControl_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F468 RID: 62568 RVA: 0x003F368C File Offset: 0x003F188C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312953, XrefRangeEnd = 312956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseLookSensitivityXProcessor() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseLookSensitivityXProcessor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseLookSensitivityXProcessor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F469 RID: 62569 RVA: 0x000833DC File Offset: 0x000815DC
		public MouseLookSensitivityXProcessor(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004EB1 RID: 20145
		// (get) Token: 0x0600F46A RID: 62570 RVA: 0x003F36C8 File Offset: 0x003F18C8
		// (set) Token: 0x0600F46B RID: 62571 RVA: 0x000833E5 File Offset: 0x000815E5
		public unsafe InputDirector _inputDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseLookSensitivityXProcessor.NativeFieldInfoPtr__inputDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseLookSensitivityXProcessor.NativeFieldInfoPtr__inputDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009EAA RID: 40618
		private static readonly IntPtr NativeFieldInfoPtr__inputDirector;

		// Token: 0x04009EAB RID: 40619
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Static_Void_0;

		// Token: 0x04009EAC RID: 40620
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Single_Single_InputControl_0;

		// Token: 0x04009EAD RID: 40621
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
