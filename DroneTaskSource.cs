using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BFB RID: 3067
	public class DroneTaskSource : Object
	{
		// Token: 0x0600F9FD RID: 63997 RVA: 0x00404C7C File Offset: 0x00402E7C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTaskSource()
		{
			Il2CppClassPointerStore<DroneTaskSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneTaskSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTaskSource>.NativeClassPtr);
			DroneTaskSource.NativeFieldInfoPtr__programs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskSource>.NativeClassPtr, "_programs");
			DroneTaskSource.NativeFieldInfoPtr_SourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskSource>.NativeClassPtr, "SourceType");
			DroneTaskSource.NativeMethodInfoPtr_get_Programs_Public_get_Il2CppReferenceArray_1_IRanchDroneSourceProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskSource>.NativeClassPtr, 100693970);
			DroneTaskSource.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskSource>.NativeClassPtr, 100693971);
			DroneTaskSource.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskSourceType_Il2CppReferenceArray_1_IRanchDroneSourceProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskSource>.NativeClassPtr, 100693972);
		}

		// Token: 0x17005090 RID: 20624
		// (get) Token: 0x0600F9FE RID: 63998 RVA: 0x00404D10 File Offset: 0x00402F10
		public unsafe Il2CppReferenceArray<IRanchDroneSourceProgram> Programs
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskSource.NativeMethodInfoPtr_get_Programs_Public_get_Il2CppReferenceArray_1_IRanchDroneSourceProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IRanchDroneSourceProgram>>(intPtr3) : null;
			}
		}

		// Token: 0x0600F9FF RID: 63999 RVA: 0x00404D50 File Offset: 0x00402F50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 317864, RefRangeEnd = 317866, XrefRangeStart = 317864, XrefRangeEnd = 317866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskSource() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskSource>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskSource.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA00 RID: 64000 RVA: 0x00404D8C File Offset: 0x00402F8C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 149505, RefRangeEnd = 149511, XrefRangeStart = 149505, XrefRangeEnd = 149511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskSource(DroneTaskSourceType type, Il2CppReferenceArray<IRanchDroneSourceProgram> programs) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskSource>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(programs);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskSource.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskSourceType_Il2CppReferenceArray_1_IRanchDroneSourceProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA01 RID: 64001 RVA: 0x00086577 File Offset: 0x00084777
		public DroneTaskSource(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700508E RID: 20622
		// (get) Token: 0x0600FA02 RID: 64002 RVA: 0x00404DE8 File Offset: 0x00402FE8
		// (set) Token: 0x0600FA03 RID: 64003 RVA: 0x00086580 File Offset: 0x00084780
		public unsafe Il2CppReferenceArray<IRanchDroneSourceProgram> _programs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskSource.NativeFieldInfoPtr__programs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IRanchDroneSourceProgram>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskSource.NativeFieldInfoPtr__programs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700508F RID: 20623
		// (get) Token: 0x0600FA04 RID: 64004 RVA: 0x00404E18 File Offset: 0x00403018
		// (set) Token: 0x0600FA05 RID: 64005 RVA: 0x0008659F File Offset: 0x0008479F
		public unsafe DroneTaskSourceType SourceType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskSource.NativeFieldInfoPtr_SourceType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskSource.NativeFieldInfoPtr_SourceType)) = value;
			}
		}

		// Token: 0x0400A247 RID: 41543
		private static readonly IntPtr NativeFieldInfoPtr__programs;

		// Token: 0x0400A248 RID: 41544
		private static readonly IntPtr NativeFieldInfoPtr_SourceType;

		// Token: 0x0400A249 RID: 41545
		private static readonly IntPtr NativeMethodInfoPtr_get_Programs_Public_get_Il2CppReferenceArray_1_IRanchDroneSourceProgram_0;

		// Token: 0x0400A24A RID: 41546
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400A24B RID: 41547
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneTaskSourceType_Il2CppReferenceArray_1_IRanchDroneSourceProgram_0;
	}
}
