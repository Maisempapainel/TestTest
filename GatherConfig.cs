using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C06 RID: 3078
	public class GatherConfig : Il2CppSystem.Object
	{
		// Token: 0x0600FBB0 RID: 64432 RVA: 0x0040A340 File Offset: 0x00408540
		// Note: this type is marked as 'beforefieldinit'.
		static GatherConfig()
		{
			Il2CppClassPointerStore<GatherConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "GatherConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GatherConfig>.NativeClassPtr);
			GatherConfig.NativeFieldInfoPtr_DEFAULT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GatherConfig>.NativeClassPtr, "DEFAULT");
			GatherConfig.NativeFieldInfoPtr_GATHER_ATTEMPTS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GatherConfig>.NativeClassPtr, "GATHER_ATTEMPTS");
			GatherConfig.NativeFieldInfoPtr_fallbackOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GatherConfig>.NativeClassPtr, "fallbackOffset");
			GatherConfig.NativeFieldInfoPtr_distanceHorizontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GatherConfig>.NativeClassPtr, "distanceHorizontal");
			GatherConfig.NativeFieldInfoPtr_distanceVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GatherConfig>.NativeClassPtr, "distanceVertical");
			GatherConfig.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GatherConfig>.NativeClassPtr, 100694159);
		}

		// Token: 0x0600FBB1 RID: 64433 RVA: 0x0040A3E8 File Offset: 0x004085E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 319770, XrefRangeEnd = 319773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GatherConfig() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GatherConfig>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GatherConfig.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FBB2 RID: 64434 RVA: 0x00087509 File Offset: 0x00085709
		public GatherConfig(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700513F RID: 20799
		// (get) Token: 0x0600FBB3 RID: 64435 RVA: 0x0040A424 File Offset: 0x00408624
		// (set) Token: 0x0600FBB4 RID: 64436 RVA: 0x00087512 File Offset: 0x00085712
		public unsafe static GatherConfig DEFAULT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(GatherConfig.NativeFieldInfoPtr_DEFAULT, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GatherConfig>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GatherConfig.NativeFieldInfoPtr_DEFAULT, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005140 RID: 20800
		// (get) Token: 0x0600FBB5 RID: 64437 RVA: 0x0040A44C File Offset: 0x0040864C
		// (set) Token: 0x0600FBB6 RID: 64438 RVA: 0x00087524 File Offset: 0x00085724
		public unsafe static int GATHER_ATTEMPTS
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(GatherConfig.NativeFieldInfoPtr_GATHER_ATTEMPTS, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(GatherConfig.NativeFieldInfoPtr_GATHER_ATTEMPTS, (void*)(&value));
			}
		}

		// Token: 0x17005141 RID: 20801
		// (get) Token: 0x0600FBB7 RID: 64439 RVA: 0x0040A468 File Offset: 0x00408668
		// (set) Token: 0x0600FBB8 RID: 64440 RVA: 0x00087532 File Offset: 0x00085732
		public unsafe Vector3 fallbackOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GatherConfig.NativeFieldInfoPtr_fallbackOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GatherConfig.NativeFieldInfoPtr_fallbackOffset)) = value;
			}
		}

		// Token: 0x17005142 RID: 20802
		// (get) Token: 0x0600FBB9 RID: 64441 RVA: 0x0040A490 File Offset: 0x00408690
		// (set) Token: 0x0600FBBA RID: 64442 RVA: 0x0008754D File Offset: 0x0008574D
		public unsafe float distanceHorizontal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GatherConfig.NativeFieldInfoPtr_distanceHorizontal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GatherConfig.NativeFieldInfoPtr_distanceHorizontal)) = value;
			}
		}

		// Token: 0x17005143 RID: 20803
		// (get) Token: 0x0600FBBB RID: 64443 RVA: 0x0040A4B8 File Offset: 0x004086B8
		// (set) Token: 0x0600FBBC RID: 64444 RVA: 0x00087568 File Offset: 0x00085768
		public unsafe float distanceVertical
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GatherConfig.NativeFieldInfoPtr_distanceVertical);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GatherConfig.NativeFieldInfoPtr_distanceVertical)) = value;
			}
		}

		// Token: 0x0400A36A RID: 41834
		private static readonly IntPtr NativeFieldInfoPtr_DEFAULT;

		// Token: 0x0400A36B RID: 41835
		private static readonly IntPtr NativeFieldInfoPtr_GATHER_ATTEMPTS;

		// Token: 0x0400A36C RID: 41836
		private static readonly IntPtr NativeFieldInfoPtr_fallbackOffset;

		// Token: 0x0400A36D RID: 41837
		private static readonly IntPtr NativeFieldInfoPtr_distanceHorizontal;

		// Token: 0x0400A36E RID: 41838
		private static readonly IntPtr NativeFieldInfoPtr_distanceVertical;

		// Token: 0x0400A36F RID: 41839
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
