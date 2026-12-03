using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BF9 RID: 3065
	public class DroneTaskSink : Object
	{
		// Token: 0x0600F9F4 RID: 63988 RVA: 0x00404AB8 File Offset: 0x00402CB8
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTaskSink()
		{
			Il2CppClassPointerStore<DroneTaskSink>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneTaskSink");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTaskSink>.NativeClassPtr);
			DroneTaskSink.NativeFieldInfoPtr__programs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskSink>.NativeClassPtr, "_programs");
			DroneTaskSink.NativeFieldInfoPtr_SinkType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskSink>.NativeClassPtr, "SinkType");
			DroneTaskSink.NativeMethodInfoPtr_get_Programs_Public_get_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskSink>.NativeClassPtr, 100693967);
			DroneTaskSink.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskSink>.NativeClassPtr, 100693968);
			DroneTaskSink.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskSinkType_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskSink>.NativeClassPtr, 100693969);
		}

		// Token: 0x1700508D RID: 20621
		// (get) Token: 0x0600F9F5 RID: 63989 RVA: 0x00404B4C File Offset: 0x00402D4C
		public unsafe Il2CppReferenceArray<IRanchDroneSinkProgram> Programs
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskSink.NativeMethodInfoPtr_get_Programs_Public_get_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IRanchDroneSinkProgram>>(intPtr3) : null;
			}
		}

		// Token: 0x0600F9F6 RID: 63990 RVA: 0x00404B8C File Offset: 0x00402D8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 317864, RefRangeEnd = 317866, XrefRangeStart = 317863, XrefRangeEnd = 317864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskSink() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskSink>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskSink.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F9F7 RID: 63991 RVA: 0x00404BC8 File Offset: 0x00402DC8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 149505, RefRangeEnd = 149511, XrefRangeStart = 149505, XrefRangeEnd = 149511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskSink(DroneTaskSinkType type, Il2CppReferenceArray<IRanchDroneSinkProgram> programs) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskSink>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(programs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskSink.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskSinkType_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F9F8 RID: 63992 RVA: 0x00086534 File Offset: 0x00084734
		public DroneTaskSink(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700508B RID: 20619
		// (get) Token: 0x0600F9F9 RID: 63993 RVA: 0x00404C24 File Offset: 0x00402E24
		// (set) Token: 0x0600F9FA RID: 63994 RVA: 0x0008653D File Offset: 0x0008473D
		public unsafe Il2CppReferenceArray<IRanchDroneSinkProgram> _programs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskSink.NativeFieldInfoPtr__programs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IRanchDroneSinkProgram>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskSink.NativeFieldInfoPtr__programs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700508C RID: 20620
		// (get) Token: 0x0600F9FB RID: 63995 RVA: 0x00404C54 File Offset: 0x00402E54
		// (set) Token: 0x0600F9FC RID: 63996 RVA: 0x0008655C File Offset: 0x0008475C
		public unsafe DroneTaskSinkType SinkType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskSink.NativeFieldInfoPtr_SinkType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskSink.NativeFieldInfoPtr_SinkType)) = value;
			}
		}

		// Token: 0x0400A236 RID: 41526
		private static readonly IntPtr NativeFieldInfoPtr__programs;

		// Token: 0x0400A237 RID: 41527
		private static readonly IntPtr NativeFieldInfoPtr_SinkType;

		// Token: 0x0400A238 RID: 41528
		private static readonly IntPtr NativeMethodInfoPtr_get_Programs_Public_get_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0;

		// Token: 0x0400A239 RID: 41529
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400A23A RID: 41530
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneTaskSinkType_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0;
	}
}
