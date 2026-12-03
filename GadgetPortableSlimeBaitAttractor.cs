using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200007F RID: 127
	public class GadgetPortableSlimeBaitAttractor : Attractor
	{
		// Token: 0x06000AEA RID: 2794 RVA: 0x00101D60 File Offset: 0x000FFF60
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetPortableSlimeBaitAttractor()
		{
			Il2CppClassPointerStore<GadgetPortableSlimeBaitAttractor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GadgetPortableSlimeBaitAttractor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetPortableSlimeBaitAttractor>.NativeClassPtr);
			GadgetPortableSlimeBaitAttractor.NativeFieldInfoPtr_bait = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPortableSlimeBaitAttractor>.NativeClassPtr, "bait");
			GadgetPortableSlimeBaitAttractor.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitAttractor>.NativeClassPtr, 100664640);
			GadgetPortableSlimeBaitAttractor.NativeMethodInfoPtr_AweFactor_Public_Virtual_Single_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitAttractor>.NativeClassPtr, 100664641);
			GadgetPortableSlimeBaitAttractor.NativeMethodInfoPtr_CauseMoveTowards_Public_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitAttractor>.NativeClassPtr, 100664642);
			GadgetPortableSlimeBaitAttractor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitAttractor>.NativeClassPtr, 100664643);
		}

		// Token: 0x06000AEB RID: 2795 RVA: 0x00101DF4 File Offset: 0x000FFFF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43628, XrefRangeEnd = 43653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPortableSlimeBaitAttractor.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AEC RID: 2796 RVA: 0x00101E28 File Offset: 0x00100028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43653, XrefRangeEnd = 43665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override float AweFactor(GameObject slime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slime);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetPortableSlimeBaitAttractor.NativeMethodInfoPtr_AweFactor_Public_Virtual_Single_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AED RID: 2797 RVA: 0x00101E80 File Offset: 0x00100080
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CauseMoveTowards()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetPortableSlimeBaitAttractor.NativeMethodInfoPtr_CauseMoveTowards_Public_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AEE RID: 2798 RVA: 0x00101EC8 File Offset: 0x001000C8
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 43666, RefRangeEnd = 43680, XrefRangeStart = 43665, XrefRangeEnd = 43666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetPortableSlimeBaitAttractor() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetPortableSlimeBaitAttractor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPortableSlimeBaitAttractor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AEF RID: 2799 RVA: 0x000074B3 File Offset: 0x000056B3
		public GadgetPortableSlimeBaitAttractor(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00101F04 File Offset: 0x00100104
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x000074BC File Offset: 0x000056BC
		public unsafe IdentifiableType bait
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPortableSlimeBaitAttractor.NativeFieldInfoPtr_bait);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPortableSlimeBaitAttractor.NativeFieldInfoPtr_bait), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006FE RID: 1790
		private static readonly IntPtr NativeFieldInfoPtr_bait;

		// Token: 0x040006FF RID: 1791
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04000700 RID: 1792
		private static readonly IntPtr NativeMethodInfoPtr_AweFactor_Public_Virtual_Single_GameObject_0;

		// Token: 0x04000701 RID: 1793
		private static readonly IntPtr NativeMethodInfoPtr_CauseMoveTowards_Public_Virtual_Boolean_0;

		// Token: 0x04000702 RID: 1794
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
