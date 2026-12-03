using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BF5 RID: 3061
	public class DroneTask : Object
	{
		// Token: 0x0600F9A2 RID: 63906 RVA: 0x00403E0C File Offset: 0x0040200C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTask()
		{
			Il2CppClassPointerStore<DroneTask>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneTask");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTask>.NativeClassPtr);
			DroneTask.NativeFieldInfoPtr__target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTask>.NativeClassPtr, "_target");
			DroneTask.NativeFieldInfoPtr__source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTask>.NativeClassPtr, "_source");
			DroneTask.NativeFieldInfoPtr__sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTask>.NativeClassPtr, "_sink");
			DroneTask.NativeMethodInfoPtr_get_Target_Public_get_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTask>.NativeClassPtr, 100693954);
			DroneTask.NativeMethodInfoPtr_get_Source_Public_get_DroneTaskSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTask>.NativeClassPtr, 100693955);
			DroneTask.NativeMethodInfoPtr_get_Sink_Public_get_DroneTaskSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTask>.NativeClassPtr, 100693956);
			DroneTask.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskTarget_DroneTaskSource_DroneTaskSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTask>.NativeClassPtr, 100693957);
			DroneTask.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTask>.NativeClassPtr, 100693958);
			DroneTask.NativeMethodInfoPtr_IsValid_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTask>.NativeClassPtr, 100693959);
		}

		// Token: 0x1700506A RID: 20586
		// (get) Token: 0x0600F9A3 RID: 63907 RVA: 0x00403EF0 File Offset: 0x004020F0
		public unsafe DroneTaskTarget Target
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTask.NativeMethodInfoPtr_get_Target_Public_get_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr3) : null;
			}
		}

		// Token: 0x1700506B RID: 20587
		// (get) Token: 0x0600F9A4 RID: 63908 RVA: 0x00403F30 File Offset: 0x00402130
		public unsafe DroneTaskSource Source
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTask.NativeMethodInfoPtr_get_Source_Public_get_DroneTaskSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskSource>(intPtr3) : null;
			}
		}

		// Token: 0x1700506C RID: 20588
		// (get) Token: 0x0600F9A5 RID: 63909 RVA: 0x00403F70 File Offset: 0x00402170
		public unsafe DroneTaskSink Sink
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTask.NativeMethodInfoPtr_get_Sink_Public_get_DroneTaskSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneTaskSink>(intPtr3) : null;
			}
		}

		// Token: 0x0600F9A6 RID: 63910 RVA: 0x00403FB0 File Offset: 0x004021B0
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 204467, RefRangeEnd = 204482, XrefRangeStart = 204467, XrefRangeEnd = 204482, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTask(DroneTaskTarget target, DroneTaskSource source, DroneTaskSink sink) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTask>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTask.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskTarget_DroneTaskSource_DroneTaskSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F9A7 RID: 63911 RVA: 0x00404020 File Offset: 0x00402220
		[CallerCount(445)]
		[CachedScanResults(RefRangeStart = 39416, RefRangeEnd = 39861, XrefRangeStart = 39416, XrefRangeEnd = 39861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTask(DroneTaskTarget target) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTask>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTask.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F9A8 RID: 63912 RVA: 0x0040406C File Offset: 0x0040226C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 317807, RefRangeEnd = 317808, XrefRangeStart = 317807, XrefRangeEnd = 317807, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValid()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTask.NativeMethodInfoPtr_IsValid_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F9A9 RID: 63913 RVA: 0x00086132 File Offset: 0x00084332
		public DroneTask(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005067 RID: 20583
		// (get) Token: 0x0600F9AA RID: 63914 RVA: 0x004040A8 File Offset: 0x004022A8
		// (set) Token: 0x0600F9AB RID: 63915 RVA: 0x0008613B File Offset: 0x0008433B
		public unsafe DroneTaskTarget _target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTask.NativeFieldInfoPtr__target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTask.NativeFieldInfoPtr__target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005068 RID: 20584
		// (get) Token: 0x0600F9AC RID: 63916 RVA: 0x004040D8 File Offset: 0x004022D8
		// (set) Token: 0x0600F9AD RID: 63917 RVA: 0x0008615A File Offset: 0x0008435A
		public unsafe DroneTaskSource _source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTask.NativeFieldInfoPtr__source);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTask.NativeFieldInfoPtr__source), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005069 RID: 20585
		// (get) Token: 0x0600F9AE RID: 63918 RVA: 0x00404108 File Offset: 0x00402308
		// (set) Token: 0x0600F9AF RID: 63919 RVA: 0x00086179 File Offset: 0x00084379
		public unsafe DroneTaskSink _sink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTask.NativeFieldInfoPtr__sink);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskSink>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTask.NativeFieldInfoPtr__sink), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A202 RID: 41474
		private static readonly IntPtr NativeFieldInfoPtr__target;

		// Token: 0x0400A203 RID: 41475
		private static readonly IntPtr NativeFieldInfoPtr__source;

		// Token: 0x0400A204 RID: 41476
		private static readonly IntPtr NativeFieldInfoPtr__sink;

		// Token: 0x0400A205 RID: 41477
		private static readonly IntPtr NativeMethodInfoPtr_get_Target_Public_get_DroneTaskTarget_0;

		// Token: 0x0400A206 RID: 41478
		private static readonly IntPtr NativeMethodInfoPtr_get_Source_Public_get_DroneTaskSource_0;

		// Token: 0x0400A207 RID: 41479
		private static readonly IntPtr NativeMethodInfoPtr_get_Sink_Public_get_DroneTaskSink_0;

		// Token: 0x0400A208 RID: 41480
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneTaskTarget_DroneTaskSource_DroneTaskSink_0;

		// Token: 0x0400A209 RID: 41481
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneTaskTarget_0;

		// Token: 0x0400A20A RID: 41482
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Boolean_0;
	}
}
