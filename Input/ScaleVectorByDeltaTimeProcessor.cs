using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BB2 RID: 2994
	public class ScaleVectorByDeltaTimeProcessor : InputProcessor<Vector2>
	{
		// Token: 0x0600F478 RID: 62584 RVA: 0x003F39AC File Offset: 0x003F1BAC
		// Note: this type is marked as 'beforefieldinit'.
		static ScaleVectorByDeltaTimeProcessor()
		{
			Il2CppClassPointerStore<ScaleVectorByDeltaTimeProcessor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "ScaleVectorByDeltaTimeProcessor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ScaleVectorByDeltaTimeProcessor>.NativeClassPtr);
			ScaleVectorByDeltaTimeProcessor.NativeMethodInfoPtr_Initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScaleVectorByDeltaTimeProcessor>.NativeClassPtr, 100693411);
			ScaleVectorByDeltaTimeProcessor.NativeMethodInfoPtr_Process_Public_Virtual_Vector2_Vector2_InputControl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScaleVectorByDeltaTimeProcessor>.NativeClassPtr, 100693412);
			ScaleVectorByDeltaTimeProcessor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ScaleVectorByDeltaTimeProcessor>.NativeClassPtr, 100693413);
		}

		// Token: 0x0600F479 RID: 62585 RVA: 0x003F3A18 File Offset: 0x003F1C18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312989, XrefRangeEnd = 312995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScaleVectorByDeltaTimeProcessor.NativeMethodInfoPtr_Initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F47A RID: 62586 RVA: 0x003F3A40 File Offset: 0x003F1C40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 312995, XrefRangeEnd = 312998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Vector2 Process(Vector2 value, InputControl control)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(control);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ScaleVectorByDeltaTimeProcessor.NativeMethodInfoPtr_Process_Public_Virtual_Vector2_Vector2_InputControl_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F47B RID: 62587 RVA: 0x003F3AA8 File Offset: 0x003F1CA8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 313001, RefRangeEnd = 313002, XrefRangeStart = 312998, XrefRangeEnd = 313001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ScaleVectorByDeltaTimeProcessor() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ScaleVectorByDeltaTimeProcessor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ScaleVectorByDeltaTimeProcessor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F47C RID: 62588 RVA: 0x00083435 File Offset: 0x00081635
		public ScaleVectorByDeltaTimeProcessor(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04009EB5 RID: 40629
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Static_Void_0;

		// Token: 0x04009EB6 RID: 40630
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Vector2_Vector2_InputControl_0;

		// Token: 0x04009EB7 RID: 40631
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
