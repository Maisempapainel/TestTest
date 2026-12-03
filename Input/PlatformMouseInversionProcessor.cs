using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BB1 RID: 2993
	public class PlatformMouseInversionProcessor : InputProcessor<float>
	{
		// Token: 0x0600F473 RID: 62579 RVA: 0x003F3874 File Offset: 0x003F1A74
		// Note: this type is marked as 'beforefieldinit'.
		static PlatformMouseInversionProcessor()
		{
			Il2CppClassPointerStore<PlatformMouseInversionProcessor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "PlatformMouseInversionProcessor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlatformMouseInversionProcessor>.NativeClassPtr);
			PlatformMouseInversionProcessor.NativeMethodInfoPtr_Initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformMouseInversionProcessor>.NativeClassPtr, 100693408);
			PlatformMouseInversionProcessor.NativeMethodInfoPtr_Process_Public_Virtual_Single_Single_InputControl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformMouseInversionProcessor>.NativeClassPtr, 100693409);
			PlatformMouseInversionProcessor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlatformMouseInversionProcessor>.NativeClassPtr, 100693410);
		}

		// Token: 0x0600F474 RID: 62580 RVA: 0x003F38E0 File Offset: 0x003F1AE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312980, XrefRangeEnd = 312986, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformMouseInversionProcessor.NativeMethodInfoPtr_Initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F475 RID: 62581 RVA: 0x003F3908 File Offset: 0x003F1B08
		[CallerCount(0)]
		public unsafe override float Process(float value, InputControl control)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(control);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlatformMouseInversionProcessor.NativeMethodInfoPtr_Process_Public_Virtual_Single_Single_InputControl_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F476 RID: 62582 RVA: 0x003F3970 File Offset: 0x003F1B70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312986, XrefRangeEnd = 312989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlatformMouseInversionProcessor() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlatformMouseInversionProcessor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlatformMouseInversionProcessor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F477 RID: 62583 RVA: 0x0008342C File Offset: 0x0008162C
		public PlatformMouseInversionProcessor(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04009EB2 RID: 40626
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Static_Void_0;

		// Token: 0x04009EB3 RID: 40627
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Single_Single_InputControl_0;

		// Token: 0x04009EB4 RID: 40628
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
