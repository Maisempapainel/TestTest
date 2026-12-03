using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BB0 RID: 2992
	public class MouseLookSensitivityYProcessor : InputProcessor<float>
	{
		// Token: 0x0600F46C RID: 62572 RVA: 0x003F36F8 File Offset: 0x003F18F8
		// Note: this type is marked as 'beforefieldinit'.
		static MouseLookSensitivityYProcessor()
		{
			Il2CppClassPointerStore<MouseLookSensitivityYProcessor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "MouseLookSensitivityYProcessor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseLookSensitivityYProcessor>.NativeClassPtr);
			MouseLookSensitivityYProcessor.NativeFieldInfoPtr__inputDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MouseLookSensitivityYProcessor>.NativeClassPtr, "_inputDirector");
			MouseLookSensitivityYProcessor.NativeMethodInfoPtr_Initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLookSensitivityYProcessor>.NativeClassPtr, 100693405);
			MouseLookSensitivityYProcessor.NativeMethodInfoPtr_Process_Public_Virtual_Single_Single_InputControl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLookSensitivityYProcessor>.NativeClassPtr, 100693406);
			MouseLookSensitivityYProcessor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLookSensitivityYProcessor>.NativeClassPtr, 100693407);
		}

		// Token: 0x0600F46D RID: 62573 RVA: 0x003F3778 File Offset: 0x003F1978
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312956, XrefRangeEnd = 312962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseLookSensitivityYProcessor.NativeMethodInfoPtr_Initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F46E RID: 62574 RVA: 0x003F37A0 File Offset: 0x003F19A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312962, XrefRangeEnd = 312977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float Process(float value, InputControl control)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(control);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MouseLookSensitivityYProcessor.NativeMethodInfoPtr_Process_Public_Virtual_Single_Single_InputControl_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F46F RID: 62575 RVA: 0x003F3808 File Offset: 0x003F1A08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312977, XrefRangeEnd = 312980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseLookSensitivityYProcessor() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseLookSensitivityYProcessor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseLookSensitivityYProcessor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F470 RID: 62576 RVA: 0x00083404 File Offset: 0x00081604
		public MouseLookSensitivityYProcessor(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004EB2 RID: 20146
		// (get) Token: 0x0600F471 RID: 62577 RVA: 0x003F3844 File Offset: 0x003F1A44
		// (set) Token: 0x0600F472 RID: 62578 RVA: 0x0008340D File Offset: 0x0008160D
		public unsafe InputDirector _inputDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseLookSensitivityYProcessor.NativeFieldInfoPtr__inputDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MouseLookSensitivityYProcessor.NativeFieldInfoPtr__inputDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009EAE RID: 40622
		private static readonly IntPtr NativeFieldInfoPtr__inputDirector;

		// Token: 0x04009EAF RID: 40623
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Static_Void_0;

		// Token: 0x04009EB0 RID: 40624
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Single_Single_InputControl_0;

		// Token: 0x04009EB1 RID: 40625
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
