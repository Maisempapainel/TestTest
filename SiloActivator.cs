using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000EB RID: 235
	public class SiloActivator : MonoBehaviour
	{
		// Token: 0x06001529 RID: 5417 RVA: 0x00120E88 File Offset: 0x0011F088
		// Note: this type is marked as 'beforefieldinit'.
		static SiloActivator()
		{
			Il2CppClassPointerStore<SiloActivator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "SiloActivator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SiloActivator>.NativeClassPtr);
			SiloActivator.NativeFieldInfoPtr__isPlayerActivated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SiloActivator>.NativeClassPtr, "_isPlayerActivated");
			SiloActivator.NativeMethodInfoPtr_get_IsPlayerActivated_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloActivator>.NativeClassPtr, 100665661);
			SiloActivator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SiloActivator>.NativeClassPtr, 100665662);
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x00120EF4 File Offset: 0x0011F0F4
		public unsafe bool IsPlayerActivated
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloActivator.NativeMethodInfoPtr_get_IsPlayerActivated_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600152B RID: 5419 RVA: 0x00120F30 File Offset: 0x0011F130
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 55088, RefRangeEnd = 55089, XrefRangeStart = 55087, XrefRangeEnd = 55088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SiloActivator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SiloActivator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SiloActivator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600152C RID: 5420 RVA: 0x0000D0D8 File Offset: 0x0000B2D8
		public SiloActivator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x00120F6C File Offset: 0x0011F16C
		// (set) Token: 0x0600152E RID: 5422 RVA: 0x0000D0E1 File Offset: 0x0000B2E1
		public unsafe bool _isPlayerActivated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloActivator.NativeFieldInfoPtr__isPlayerActivated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SiloActivator.NativeFieldInfoPtr__isPlayerActivated)) = value;
			}
		}

		// Token: 0x04000D54 RID: 3412
		private static readonly IntPtr NativeFieldInfoPtr__isPlayerActivated;

		// Token: 0x04000D55 RID: 3413
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPlayerActivated_Public_get_Boolean_0;

		// Token: 0x04000D56 RID: 3414
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
