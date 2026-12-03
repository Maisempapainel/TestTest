using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000D8 RID: 216
	public class CorralRegion : SRBehaviour
	{
		// Token: 0x060013ED RID: 5101 RVA: 0x0011D2F8 File Offset: 0x0011B4F8
		// Note: this type is marked as 'beforefieldinit'.
		static CorralRegion()
		{
			Il2CppClassPointerStore<CorralRegion>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "CorralRegion");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CorralRegion>.NativeClassPtr);
			CorralRegion.NativeFieldInfoPtr__allCorrals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CorralRegion>.NativeClassPtr, "_allCorrals");
			CorralRegion.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorralRegion>.NativeClassPtr, 100665543);
			CorralRegion.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorralRegion>.NativeClassPtr, 100665544);
			CorralRegion.NativeMethodInfoPtr_IsWithin_Public_Static_Boolean_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorralRegion>.NativeClassPtr, 100665545);
			CorralRegion.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CorralRegion>.NativeClassPtr, 100665546);
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x0011D38C File Offset: 0x0011B58C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53816, XrefRangeEnd = 53826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorralRegion.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0011D3C0 File Offset: 0x0011B5C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 53826, XrefRangeEnd = 53844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorralRegion.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0011D3F4 File Offset: 0x0011B5F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 53866, RefRangeEnd = 53869, XrefRangeStart = 53844, XrefRangeEnd = 53866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsWithin(Vector3 pos)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref pos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorralRegion.NativeMethodInfoPtr_IsWithin_Public_Static_Boolean_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x0011D434 File Offset: 0x0011B634
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CorralRegion() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CorralRegion>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CorralRegion.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x0000C649 File Offset: 0x0000A849
		public CorralRegion(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x0011D470 File Offset: 0x0011B670
		// (set) Token: 0x060013F4 RID: 5108 RVA: 0x0000C652 File Offset: 0x0000A852
		public unsafe static List<CorralRegion> _allCorrals
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CorralRegion.NativeFieldInfoPtr__allCorrals, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CorralRegion>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CorralRegion.NativeFieldInfoPtr__allCorrals, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C98 RID: 3224
		private static readonly IntPtr NativeFieldInfoPtr__allCorrals;

		// Token: 0x04000C99 RID: 3225
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04000C9A RID: 3226
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04000C9B RID: 3227
		private static readonly IntPtr NativeMethodInfoPtr_IsWithin_Public_Static_Boolean_Vector3_0;

		// Token: 0x04000C9C RID: 3228
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
