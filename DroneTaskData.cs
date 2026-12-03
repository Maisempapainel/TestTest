using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BF7 RID: 3063
	public class DroneTaskData : Object
	{
		// Token: 0x0600F9E8 RID: 63976 RVA: 0x004048E8 File Offset: 0x00402AE8
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTaskData()
		{
			Il2CppClassPointerStore<DroneTaskData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneTaskData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTaskData>.NativeClassPtr);
			DroneTaskData.NativeFieldInfoPtr_TargetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskData>.NativeClassPtr, "TargetType");
			DroneTaskData.NativeFieldInfoPtr_TargetIdentType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskData>.NativeClassPtr, "TargetIdentType");
			DroneTaskData.NativeFieldInfoPtr_SourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskData>.NativeClassPtr, "SourceType");
			DroneTaskData.NativeFieldInfoPtr_SinkType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskData>.NativeClassPtr, "SinkType");
			DroneTaskData.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskData>.NativeClassPtr, 100693965);
			DroneTaskData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskData>.NativeClassPtr, 100693966);
		}

		// Token: 0x0600F9E9 RID: 63977 RVA: 0x00404990 File Offset: 0x00402B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317825, XrefRangeEnd = 317863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneTaskData.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600F9EA RID: 63978 RVA: 0x004049D4 File Offset: 0x00402BD4
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskData() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F9EB RID: 63979 RVA: 0x000864BB File Offset: 0x000846BB
		public DroneTaskData(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005087 RID: 20615
		// (get) Token: 0x0600F9EC RID: 63980 RVA: 0x00404A10 File Offset: 0x00402C10
		// (set) Token: 0x0600F9ED RID: 63981 RVA: 0x000864C4 File Offset: 0x000846C4
		public unsafe DroneTaskTargetType TargetType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskData.NativeFieldInfoPtr_TargetType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskData.NativeFieldInfoPtr_TargetType)) = value;
			}
		}

		// Token: 0x17005088 RID: 20616
		// (get) Token: 0x0600F9EE RID: 63982 RVA: 0x00404A38 File Offset: 0x00402C38
		// (set) Token: 0x0600F9EF RID: 63983 RVA: 0x000864DF File Offset: 0x000846DF
		public unsafe IdentifiableType TargetIdentType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskData.NativeFieldInfoPtr_TargetIdentType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskData.NativeFieldInfoPtr_TargetIdentType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005089 RID: 20617
		// (get) Token: 0x0600F9F0 RID: 63984 RVA: 0x00404A68 File Offset: 0x00402C68
		// (set) Token: 0x0600F9F1 RID: 63985 RVA: 0x000864FE File Offset: 0x000846FE
		public unsafe DroneTaskSourceType SourceType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskData.NativeFieldInfoPtr_SourceType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskData.NativeFieldInfoPtr_SourceType)) = value;
			}
		}

		// Token: 0x1700508A RID: 20618
		// (get) Token: 0x0600F9F2 RID: 63986 RVA: 0x00404A90 File Offset: 0x00402C90
		// (set) Token: 0x0600F9F3 RID: 63987 RVA: 0x00086519 File Offset: 0x00084719
		public unsafe DroneTaskSinkType SinkType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskData.NativeFieldInfoPtr_SinkType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskData.NativeFieldInfoPtr_SinkType)) = value;
			}
		}

		// Token: 0x0400A227 RID: 41511
		private static readonly IntPtr NativeFieldInfoPtr_TargetType;

		// Token: 0x0400A228 RID: 41512
		private static readonly IntPtr NativeFieldInfoPtr_TargetIdentType;

		// Token: 0x0400A229 RID: 41513
		private static readonly IntPtr NativeFieldInfoPtr_SourceType;

		// Token: 0x0400A22A RID: 41514
		private static readonly IntPtr NativeFieldInfoPtr_SinkType;

		// Token: 0x0400A22B RID: 41515
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400A22C RID: 41516
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
