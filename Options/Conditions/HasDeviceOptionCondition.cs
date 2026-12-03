using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using UnityEngine.InputSystem;

namespace Il2CppMonomiPark.SlimeRancher.Options.Conditions
{
	// Token: 0x02000B45 RID: 2885
	public class HasDeviceOptionCondition : OptionConditionAsset
	{
		// Token: 0x0600EC9F RID: 60575 RVA: 0x003DA17C File Offset: 0x003D837C
		// Note: this type is marked as 'beforefieldinit'.
		static HasDeviceOptionCondition()
		{
			Il2CppClassPointerStore<HasDeviceOptionCondition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options.Conditions", "HasDeviceOptionCondition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<HasDeviceOptionCondition>.NativeClassPtr);
			HasDeviceOptionCondition.NativeFieldInfoPtr__operation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HasDeviceOptionCondition>.NativeClassPtr, "_operation");
			HasDeviceOptionCondition.NativeFieldInfoPtr__device = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HasDeviceOptionCondition>.NativeClassPtr, "_device");
			HasDeviceOptionCondition.NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HasDeviceOptionCondition>.NativeClassPtr, 100692481);
			HasDeviceOptionCondition.NativeMethodInfoPtr_EvaluateFor_Private_Boolean_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HasDeviceOptionCondition>.NativeClassPtr, 100692482);
			HasDeviceOptionCondition.NativeMethodInfoPtr_EvaluateFor_Private_Boolean_Il2CppReferenceArray_1_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HasDeviceOptionCondition>.NativeClassPtr, 100692483);
			HasDeviceOptionCondition.NativeMethodInfoPtr_IsValid_Private_Static_Boolean_InputDevice_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HasDeviceOptionCondition>.NativeClassPtr, 100692484);
			HasDeviceOptionCondition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HasDeviceOptionCondition>.NativeClassPtr, 100692485);
		}

		// Token: 0x0600ECA0 RID: 60576 RVA: 0x003DA238 File Offset: 0x003D8438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305885, XrefRangeEnd = 305886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsSatisfied()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), HasDeviceOptionCondition.NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600ECA1 RID: 60577 RVA: 0x003DA280 File Offset: 0x003D8480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305886, XrefRangeEnd = 305888, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EvaluateFor(InputDevice device)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HasDeviceOptionCondition.NativeMethodInfoPtr_EvaluateFor_Private_Boolean_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600ECA2 RID: 60578 RVA: 0x003DA2D0 File Offset: 0x003D84D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305888, XrefRangeEnd = 305898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EvaluateFor([Optional] Il2CppReferenceArray<InputDevice> devices)
		{
			if (devices == null)
			{
				devices = new Il2CppReferenceArray<InputDevice>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(devices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HasDeviceOptionCondition.NativeMethodInfoPtr_EvaluateFor_Private_Boolean_Il2CppReferenceArray_1_InputDevice_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600ECA3 RID: 60579 RVA: 0x003DA32C File Offset: 0x003D852C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305898, XrefRangeEnd = 305900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsValid(InputDevice device)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(device);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HasDeviceOptionCondition.NativeMethodInfoPtr_IsValid_Private_Static_Boolean_InputDevice_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600ECA4 RID: 60580 RVA: 0x003DA370 File Offset: 0x003D8570
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HasDeviceOptionCondition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HasDeviceOptionCondition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HasDeviceOptionCondition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600ECA5 RID: 60581 RVA: 0x0007F41D File Offset: 0x0007D61D
		public bool EvaluateFor(params InputDevice[] devices)
		{
			return this.EvaluateFor(new Il2CppReferenceArray<InputDevice>(devices));
		}

		// Token: 0x0600ECA6 RID: 60582 RVA: 0x0007F42B File Offset: 0x0007D62B
		public HasDeviceOptionCondition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C2B RID: 19499
		// (get) Token: 0x0600ECA7 RID: 60583 RVA: 0x003DA3AC File Offset: 0x003D85AC
		// (set) Token: 0x0600ECA8 RID: 60584 RVA: 0x0007F434 File Offset: 0x0007D634
		public unsafe CompositeQueryComponent.BoolOperation _operation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HasDeviceOptionCondition.NativeFieldInfoPtr__operation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HasDeviceOptionCondition.NativeFieldInfoPtr__operation)) = value;
			}
		}

		// Token: 0x17004C2C RID: 19500
		// (get) Token: 0x0600ECA9 RID: 60585 RVA: 0x003DA3D4 File Offset: 0x003D85D4
		// (set) Token: 0x0600ECAA RID: 60586 RVA: 0x0007F44F File Offset: 0x0007D64F
		public unsafe OptionDeviceType _device
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HasDeviceOptionCondition.NativeFieldInfoPtr__device);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(HasDeviceOptionCondition.NativeFieldInfoPtr__device)) = value;
			}
		}

		// Token: 0x040099A0 RID: 39328
		private static readonly IntPtr NativeFieldInfoPtr__operation;

		// Token: 0x040099A1 RID: 39329
		private static readonly IntPtr NativeFieldInfoPtr__device;

		// Token: 0x040099A2 RID: 39330
		private static readonly IntPtr NativeMethodInfoPtr_IsSatisfied_Public_Virtual_Boolean_0;

		// Token: 0x040099A3 RID: 39331
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateFor_Private_Boolean_InputDevice_0;

		// Token: 0x040099A4 RID: 39332
		private static readonly IntPtr NativeMethodInfoPtr_EvaluateFor_Private_Boolean_Il2CppReferenceArray_1_InputDevice_0;

		// Token: 0x040099A5 RID: 39333
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Private_Static_Boolean_InputDevice_0;

		// Token: 0x040099A6 RID: 39334
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
