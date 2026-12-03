using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Input
{
	// Token: 0x02000BA3 RID: 2979
	[Serializable]
	[StructLayout(LayoutKind.Explicit)]
	public struct InputEventData
	{
		// Token: 0x0600F391 RID: 62353 RVA: 0x003F073C File Offset: 0x003EE93C
		// Note: this type is marked as 'beforefieldinit'.
		static InputEventData()
		{
			Il2CppClassPointerStore<InputEventData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Input", "InputEventData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InputEventData>.NativeClassPtr);
			InputEventData.NativeFieldInfoPtr_Source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventData>.NativeClassPtr, "Source");
			InputEventData.NativeFieldInfoPtr__vecValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InputEventData>.NativeClassPtr, "_vecValue");
			InputEventData.NativeMethodInfoPtr_get_Value_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventData>.NativeClassPtr, 100693266);
			InputEventData.NativeMethodInfoPtr_set_Value_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventData>.NativeClassPtr, 100693267);
			InputEventData.NativeMethodInfoPtr_get_VectorValue_Public_get_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventData>.NativeClassPtr, 100693268);
			InputEventData.NativeMethodInfoPtr_set_VectorValue_Public_set_Void_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventData>.NativeClassPtr, 100693269);
			InputEventData.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InputEventData>.NativeClassPtr, 100693270);
		}

		// Token: 0x17004E76 RID: 20086
		// (get) Token: 0x0600F392 RID: 62354 RVA: 0x003F07F8 File Offset: 0x003EE9F8
		// (set) Token: 0x0600F393 RID: 62355 RVA: 0x003F0828 File Offset: 0x003EEA28
		public unsafe float Value
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 311586, RefRangeEnd = 311591, XrefRangeStart = 311586, XrefRangeEnd = 311586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventData.NativeMethodInfoPtr_get_Value_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 311591, RefRangeEnd = 311594, XrefRangeStart = 311591, XrefRangeEnd = 311591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventData.NativeMethodInfoPtr_set_Value_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17004E77 RID: 20087
		// (get) Token: 0x0600F394 RID: 62356 RVA: 0x003F085C File Offset: 0x003EEA5C
		// (set) Token: 0x0600F395 RID: 62357 RVA: 0x003F088C File Offset: 0x003EEA8C
		public unsafe Vector2 VectorValue
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventData.NativeMethodInfoPtr_get_VectorValue_Public_get_Vector2_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 311594, RefRangeEnd = 311598, XrefRangeStart = 311594, XrefRangeEnd = 311594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventData.NativeMethodInfoPtr_set_VectorValue_Public_set_Void_Vector2_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600F396 RID: 62358 RVA: 0x003F08C0 File Offset: 0x003EEAC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 311598, XrefRangeEnd = 311607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InputEventData.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600F397 RID: 62359 RVA: 0x00082E1A File Offset: 0x0008101A
		public Il2CppSystem.Object BoxIl2CppObject()
		{
			return new Il2CppSystem.Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InputEventData>.NativeClassPtr, ref this));
		}

		// Token: 0x04009E19 RID: 40473
		private static readonly IntPtr NativeFieldInfoPtr_Source;

		// Token: 0x04009E1A RID: 40474
		private static readonly IntPtr NativeFieldInfoPtr__vecValue;

		// Token: 0x04009E1B RID: 40475
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Single_0;

		// Token: 0x04009E1C RID: 40476
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Public_set_Void_Single_0;

		// Token: 0x04009E1D RID: 40477
		private static readonly IntPtr NativeMethodInfoPtr_get_VectorValue_Public_get_Vector2_0;

		// Token: 0x04009E1E RID: 40478
		private static readonly IntPtr NativeMethodInfoPtr_set_VectorValue_Public_set_Void_Vector2_0;

		// Token: 0x04009E1F RID: 40479
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04009E20 RID: 40480
		[FieldOffset(0)]
		public InputEventSource Source;

		// Token: 0x04009E21 RID: 40481
		[FieldOffset(4)]
		public Vector2 _vecValue;
	}
}
