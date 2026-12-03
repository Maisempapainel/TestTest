using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000DB RID: 219
	public class FeederRegion : SRBehaviour
	{
		// Token: 0x06001403 RID: 5123 RVA: 0x0011D724 File Offset: 0x0011B924
		// Note: this type is marked as 'beforefieldinit'.
		static FeederRegion()
		{
			Il2CppClassPointerStore<FeederRegion>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "FeederRegion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FeederRegion>.NativeClassPtr);
			FeederRegion.NativeFieldInfoPtr_GROWTH_FACTOR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FeederRegion>.NativeClassPtr, "GROWTH_FACTOR");
			FeederRegion.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeederRegion>.NativeClassPtr, 100665552);
			FeederRegion.NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeederRegion>.NativeClassPtr, 100665553);
			FeederRegion.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FeederRegion>.NativeClassPtr, 100665554);
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x0011D7A4 File Offset: 0x0011B9A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53923, XrefRangeEnd = 53935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FeederRegion.NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x0011D7E8 File Offset: 0x0011B9E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53935, XrefRangeEnd = 53947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerExit(Collider collider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collider);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FeederRegion.NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x0011D82C File Offset: 0x0011BA2C
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FeederRegion() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FeederRegion>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FeederRegion.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0000C6D3 File Offset: 0x0000A8D3
		public FeederRegion(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0011D868 File Offset: 0x0011BA68
		// (set) Token: 0x06001409 RID: 5129 RVA: 0x0000C6DC File Offset: 0x0000A8DC
		public unsafe static float GROWTH_FACTOR
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(FeederRegion.NativeFieldInfoPtr_GROWTH_FACTOR, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FeederRegion.NativeFieldInfoPtr_GROWTH_FACTOR, (void*)(&value));
			}
		}

		// Token: 0x04000CA4 RID: 3236
		private static readonly IntPtr NativeFieldInfoPtr_GROWTH_FACTOR;

		// Token: 0x04000CA5 RID: 3237
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Public_Void_Collider_0;

		// Token: 0x04000CA6 RID: 3238
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerExit_Public_Void_Collider_0;

		// Token: 0x04000CA7 RID: 3239
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
