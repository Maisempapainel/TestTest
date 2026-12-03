using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000080 RID: 128
	public class GadgetPortableSlimeBaitPlaySoundOnHit : SRBehaviour
	{
		// Token: 0x06000AF2 RID: 2802 RVA: 0x00101F34 File Offset: 0x00100134
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetPortableSlimeBaitPlaySoundOnHit()
		{
			Il2CppClassPointerStore<GadgetPortableSlimeBaitPlaySoundOnHit>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GadgetPortableSlimeBaitPlaySoundOnHit");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetPortableSlimeBaitPlaySoundOnHit>.NativeClassPtr);
			GadgetPortableSlimeBaitPlaySoundOnHit.NativeFieldInfoPtr_parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetPortableSlimeBaitPlaySoundOnHit>.NativeClassPtr, "parent");
			GadgetPortableSlimeBaitPlaySoundOnHit.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitPlaySoundOnHit>.NativeClassPtr, 100664644);
			GadgetPortableSlimeBaitPlaySoundOnHit.NativeMethodInfoPtr_OnCollisionEnter_Public_Void_Collision_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitPlaySoundOnHit>.NativeClassPtr, 100664645);
			GadgetPortableSlimeBaitPlaySoundOnHit.NativeMethodInfoPtr_OnControllerCollision_Public_Virtual_Final_New_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitPlaySoundOnHit>.NativeClassPtr, 100664646);
			GadgetPortableSlimeBaitPlaySoundOnHit.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetPortableSlimeBaitPlaySoundOnHit>.NativeClassPtr, 100664647);
		}

		// Token: 0x06000AF3 RID: 2803 RVA: 0x00101FC8 File Offset: 0x001001C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43680, XrefRangeEnd = 43684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPortableSlimeBaitPlaySoundOnHit.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AF4 RID: 2804 RVA: 0x00101FFC File Offset: 0x001001FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43684, XrefRangeEnd = 43689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCollisionEnter(Collision collision)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(collision);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPortableSlimeBaitPlaySoundOnHit.NativeMethodInfoPtr_OnCollisionEnter_Public_Void_Collision_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AF5 RID: 2805 RVA: 0x00102040 File Offset: 0x00100240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnControllerCollision(GameObject gameObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPortableSlimeBaitPlaySoundOnHit.NativeMethodInfoPtr_OnControllerCollision_Public_Virtual_Final_New_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AF6 RID: 2806 RVA: 0x00102084 File Offset: 0x00100284
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetPortableSlimeBaitPlaySoundOnHit() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetPortableSlimeBaitPlaySoundOnHit>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetPortableSlimeBaitPlaySoundOnHit.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AF7 RID: 2807 RVA: 0x000074DB File Offset: 0x000056DB
		public GadgetPortableSlimeBaitPlaySoundOnHit(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x001020C0 File Offset: 0x001002C0
		// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x000074E4 File Offset: 0x000056E4
		public unsafe GadgetPortableSlimeBait parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPortableSlimeBaitPlaySoundOnHit.NativeFieldInfoPtr_parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetPortableSlimeBait>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetPortableSlimeBaitPlaySoundOnHit.NativeFieldInfoPtr_parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000703 RID: 1795
		private static readonly IntPtr NativeFieldInfoPtr_parent;

		// Token: 0x04000704 RID: 1796
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04000705 RID: 1797
		private static readonly IntPtr NativeMethodInfoPtr_OnCollisionEnter_Public_Void_Collision_0;

		// Token: 0x04000706 RID: 1798
		private static readonly IntPtr NativeMethodInfoPtr_OnControllerCollision_Public_Virtual_Final_New_Void_GameObject_0;

		// Token: 0x04000707 RID: 1799
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
