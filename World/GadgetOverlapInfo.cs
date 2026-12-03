using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000435 RID: 1077
	public sealed class GadgetOverlapInfo : ValueType
	{
		// Token: 0x06005DD9 RID: 24025 RVA: 0x002092D0 File Offset: 0x002074D0
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetOverlapInfo()
		{
			Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "GadgetOverlapInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr);
			GadgetOverlapInfo.NativeFieldInfoPtr_DEFAULT_COLLIDERS_ARRAY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr, "DEFAULT_COLLIDERS_ARRAY");
			GadgetOverlapInfo.NativeFieldInfoPtr_GlobalShared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr, "GlobalShared");
			GadgetOverlapInfo.NativeFieldInfoPtr_Colliders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr, "Colliders");
			GadgetOverlapInfo.NativeFieldInfoPtr_NumColliders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr, "NumColliders");
			GadgetOverlapInfo.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr, 100675467);
		}

		// Token: 0x06005DDA RID: 24026 RVA: 0x00209364 File Offset: 0x00207564
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 140545, XrefRangeEnd = 140546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetOverlapInfo(Il2CppReferenceArray<Collider> colliders) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(colliders);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetOverlapInfo.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Collider_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005DDB RID: 24027 RVA: 0x0003303E File Offset: 0x0003123E
		public GadgetOverlapInfo(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x06005DDC RID: 24028 RVA: 0x00033047 File Offset: 0x00031247
		public GadgetOverlapInfo() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr))
		{
		}

		// Token: 0x17001E1C RID: 7708
		// (get) Token: 0x06005DDD RID: 24029 RVA: 0x002093B4 File Offset: 0x002075B4
		// (set) Token: 0x06005DDE RID: 24030 RVA: 0x00033059 File Offset: 0x00031259
		public unsafe static Il2CppReferenceArray<Collider> DEFAULT_COLLIDERS_ARRAY
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GadgetOverlapInfo.NativeFieldInfoPtr_DEFAULT_COLLIDERS_ARRAY, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Collider>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetOverlapInfo.NativeFieldInfoPtr_DEFAULT_COLLIDERS_ARRAY, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E1D RID: 7709
		// (get) Token: 0x06005DDF RID: 24031 RVA: 0x002093DC File Offset: 0x002075DC
		// (set) Token: 0x06005DE0 RID: 24032 RVA: 0x0003306B File Offset: 0x0003126B
		public unsafe static GadgetOverlapInfo GlobalShared
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(GadgetOverlapInfo.NativeFieldInfoPtr_GlobalShared, intPtr);
				return new GadgetOverlapInfo(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<GadgetOverlapInfo>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GadgetOverlapInfo.NativeFieldInfoPtr_GlobalShared, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x17001E1E RID: 7710
		// (get) Token: 0x06005DE1 RID: 24033 RVA: 0x00209418 File Offset: 0x00207618
		// (set) Token: 0x06005DE2 RID: 24034 RVA: 0x00033082 File Offset: 0x00031282
		public unsafe Il2CppReferenceArray<Collider> Colliders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOverlapInfo.NativeFieldInfoPtr_Colliders);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Collider>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOverlapInfo.NativeFieldInfoPtr_Colliders), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E1F RID: 7711
		// (get) Token: 0x06005DE3 RID: 24035 RVA: 0x00209448 File Offset: 0x00207648
		// (set) Token: 0x06005DE4 RID: 24036 RVA: 0x000330A1 File Offset: 0x000312A1
		public unsafe int NumColliders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOverlapInfo.NativeFieldInfoPtr_NumColliders);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetOverlapInfo.NativeFieldInfoPtr_NumColliders)) = value;
			}
		}

		// Token: 0x04003D72 RID: 15730
		private static readonly IntPtr NativeFieldInfoPtr_DEFAULT_COLLIDERS_ARRAY;

		// Token: 0x04003D73 RID: 15731
		private static readonly IntPtr NativeFieldInfoPtr_GlobalShared;

		// Token: 0x04003D74 RID: 15732
		private static readonly IntPtr NativeFieldInfoPtr_Colliders;

		// Token: 0x04003D75 RID: 15733
		private static readonly IntPtr NativeFieldInfoPtr_NumColliders;

		// Token: 0x04003D76 RID: 15734
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_Collider_0;
	}
}
