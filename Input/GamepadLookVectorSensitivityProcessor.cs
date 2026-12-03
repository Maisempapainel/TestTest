using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000B93 RID: 2963
	public class GamepadLookVectorSensitivityProcessor : InputProcessor<Vector2>
	{
		// Token: 0x0600F25D RID: 62045 RVA: 0x003EC024 File Offset: 0x003EA224
		// Note: this type is marked as 'beforefieldinit'.
		static GamepadLookVectorSensitivityProcessor()
		{
			Il2CppClassPointerStore<GamepadLookVectorSensitivityProcessor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "GamepadLookVectorSensitivityProcessor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GamepadLookVectorSensitivityProcessor>.NativeClassPtr);
			GamepadLookVectorSensitivityProcessor.NativeFieldInfoPtr__inputDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GamepadLookVectorSensitivityProcessor>.NativeClassPtr, "_inputDirector");
			GamepadLookVectorSensitivityProcessor.NativeMethodInfoPtr_Initialize_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadLookVectorSensitivityProcessor>.NativeClassPtr, 100693081);
			GamepadLookVectorSensitivityProcessor.NativeMethodInfoPtr_Process_Public_Virtual_Vector2_Vector2_InputControl_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadLookVectorSensitivityProcessor>.NativeClassPtr, 100693082);
			GamepadLookVectorSensitivityProcessor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GamepadLookVectorSensitivityProcessor>.NativeClassPtr, 100693083);
		}

		// Token: 0x0600F25E RID: 62046 RVA: 0x003EC0A4 File Offset: 0x003EA2A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310311, XrefRangeEnd = 310317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Initialize()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadLookVectorSensitivityProcessor.NativeMethodInfoPtr_Initialize_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F25F RID: 62047 RVA: 0x003EC0CC File Offset: 0x003EA2CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 310317, XrefRangeEnd = 310339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Vector2 Process(Vector2 value, InputControl control)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref value;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(control);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GamepadLookVectorSensitivityProcessor.NativeMethodInfoPtr_Process_Public_Virtual_Vector2_Vector2_InputControl_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F260 RID: 62048 RVA: 0x003EC134 File Offset: 0x003EA334
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 310342, RefRangeEnd = 310343, XrefRangeStart = 310339, XrefRangeEnd = 310342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GamepadLookVectorSensitivityProcessor() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GamepadLookVectorSensitivityProcessor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GamepadLookVectorSensitivityProcessor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F261 RID: 62049 RVA: 0x00082580 File Offset: 0x00080780
		public GamepadLookVectorSensitivityProcessor(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004E1B RID: 19995
		// (get) Token: 0x0600F262 RID: 62050 RVA: 0x003EC170 File Offset: 0x003EA370
		// (set) Token: 0x0600F263 RID: 62051 RVA: 0x00082589 File Offset: 0x00080789
		public unsafe InputDirector _inputDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadLookVectorSensitivityProcessor.NativeFieldInfoPtr__inputDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InputDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GamepadLookVectorSensitivityProcessor.NativeFieldInfoPtr__inputDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009D3F RID: 40255
		private static readonly IntPtr NativeFieldInfoPtr__inputDirector;

		// Token: 0x04009D40 RID: 40256
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Static_Void_0;

		// Token: 0x04009D41 RID: 40257
		private static readonly IntPtr NativeMethodInfoPtr_Process_Public_Virtual_Vector2_Vector2_InputControl_0;

		// Token: 0x04009D42 RID: 40258
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
