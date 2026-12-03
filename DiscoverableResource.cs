using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BDE RID: 3038
	public class DiscoverableResource : SRBehaviour
	{
		// Token: 0x0600F796 RID: 63382 RVA: 0x003FD3C8 File Offset: 0x003FB5C8
		// Note: this type is marked as 'beforefieldinit'.
		static DiscoverableResource()
		{
			Il2CppClassPointerStore<DiscoverableResource>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DiscoverableResource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DiscoverableResource>.NativeClassPtr);
			DiscoverableResource.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResource>.NativeClassPtr, "Index");
			DiscoverableResource.NativeFieldInfoPtr_ParentSceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResource>.NativeClassPtr, "ParentSceneGroup");
			DiscoverableResource.NativeFieldInfoPtr_LocationVerticalOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DiscoverableResource>.NativeClassPtr, "LocationVerticalOffset");
			DiscoverableResource.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DiscoverableResource>.NativeClassPtr, 100693719);
		}

		// Token: 0x0600F797 RID: 63383 RVA: 0x003FD448 File Offset: 0x003FB648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315425, XrefRangeEnd = 315426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DiscoverableResource() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DiscoverableResource>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DiscoverableResource.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F798 RID: 63384 RVA: 0x00084F90 File Offset: 0x00083190
		public DiscoverableResource(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004FC3 RID: 20419
		// (get) Token: 0x0600F799 RID: 63385 RVA: 0x003FD484 File Offset: 0x003FB684
		// (set) Token: 0x0600F79A RID: 63386 RVA: 0x00084F99 File Offset: 0x00083199
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResource.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResource.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x17004FC4 RID: 20420
		// (get) Token: 0x0600F79B RID: 63387 RVA: 0x003FD4AC File Offset: 0x003FB6AC
		// (set) Token: 0x0600F79C RID: 63388 RVA: 0x00084FB4 File Offset: 0x000831B4
		public unsafe SceneGroup ParentSceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResource.NativeFieldInfoPtr_ParentSceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResource.NativeFieldInfoPtr_ParentSceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FC5 RID: 20421
		// (get) Token: 0x0600F79D RID: 63389 RVA: 0x003FD4DC File Offset: 0x003FB6DC
		// (set) Token: 0x0600F79E RID: 63390 RVA: 0x00084FD3 File Offset: 0x000831D3
		public unsafe float LocationVerticalOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResource.NativeFieldInfoPtr_LocationVerticalOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DiscoverableResource.NativeFieldInfoPtr_LocationVerticalOffset)) = value;
			}
		}

		// Token: 0x0400A0AB RID: 41131
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x0400A0AC RID: 41132
		private static readonly IntPtr NativeFieldInfoPtr_ParentSceneGroup;

		// Token: 0x0400A0AD RID: 41133
		private static readonly IntPtr NativeFieldInfoPtr_LocationVerticalOffset;

		// Token: 0x0400A0AE RID: 41134
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
