using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BF3 RID: 3059
	public class DroneStationOutputPortVisualController : MonoBehaviour
	{
		// Token: 0x0600F964 RID: 63844 RVA: 0x0040344C File Offset: 0x0040164C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneStationOutputPortVisualController()
		{
			Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneStationOutputPortVisualController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr);
			DroneStationOutputPortVisualController.NativeFieldInfoPtr__droneStation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, "_droneStation");
			DroneStationOutputPortVisualController.NativeFieldInfoPtr__transitionTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, "_transitionTime");
			DroneStationOutputPortVisualController.NativeFieldInfoPtr__transitionCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, "_transitionCurve");
			DroneStationOutputPortVisualController.NativeFieldInfoPtr__renderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, "_renderer");
			DroneStationOutputPortVisualController.NativeFieldInfoPtr_COLOR_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, "COLOR_ID");
			DroneStationOutputPortVisualController.NativeFieldInfoPtr__isExtracting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, "_isExtracting");
			DroneStationOutputPortVisualController.NativeFieldInfoPtr__transitionTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, "_transitionTimer");
			DroneStationOutputPortVisualController.NativeFieldInfoPtr__currentTransitionValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, "_currentTransitionValue");
			DroneStationOutputPortVisualController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, 100693940);
			DroneStationOutputPortVisualController.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, 100693941);
			DroneStationOutputPortVisualController.NativeMethodInfoPtr_OnDroneExtractionStateChanged_Private_Void_Boolean_IdentifiableType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, 100693942);
			DroneStationOutputPortVisualController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, 100693943);
			DroneStationOutputPortVisualController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr, 100693944);
		}

		// Token: 0x0600F965 RID: 63845 RVA: 0x00403580 File Offset: 0x00401780
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317705, XrefRangeEnd = 317720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationOutputPortVisualController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F966 RID: 63846 RVA: 0x004035B4 File Offset: 0x004017B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317720, XrefRangeEnd = 317728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationOutputPortVisualController.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F967 RID: 63847 RVA: 0x004035E8 File Offset: 0x004017E8
		[CallerCount(0)]
		public unsafe void OnDroneExtractionStateChanged(bool extracting, IdentifiableType type, int count)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref extracting;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref count;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationOutputPortVisualController.NativeMethodInfoPtr_OnDroneExtractionStateChanged_Private_Void_Boolean_IdentifiableType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F968 RID: 63848 RVA: 0x00403648 File Offset: 0x00401848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317728, XrefRangeEnd = 317740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationOutputPortVisualController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F969 RID: 63849 RVA: 0x0040367C File Offset: 0x0040187C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317740, XrefRangeEnd = 317743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneStationOutputPortVisualController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneStationOutputPortVisualController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneStationOutputPortVisualController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F96A RID: 63850 RVA: 0x00085EAE File Offset: 0x000840AE
		public DroneStationOutputPortVisualController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005050 RID: 20560
		// (get) Token: 0x0600F96B RID: 63851 RVA: 0x004036B8 File Offset: 0x004018B8
		// (set) Token: 0x0600F96C RID: 63852 RVA: 0x00085EB7 File Offset: 0x000840B7
		public unsafe DroneStation _droneStation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__droneStation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneStation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__droneStation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005051 RID: 20561
		// (get) Token: 0x0600F96D RID: 63853 RVA: 0x004036E8 File Offset: 0x004018E8
		// (set) Token: 0x0600F96E RID: 63854 RVA: 0x00085ED6 File Offset: 0x000840D6
		public unsafe float _transitionTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__transitionTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__transitionTime)) = value;
			}
		}

		// Token: 0x17005052 RID: 20562
		// (get) Token: 0x0600F96F RID: 63855 RVA: 0x00403710 File Offset: 0x00401910
		// (set) Token: 0x0600F970 RID: 63856 RVA: 0x00085EF1 File Offset: 0x000840F1
		public unsafe AnimationCurve _transitionCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__transitionCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__transitionCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005053 RID: 20563
		// (get) Token: 0x0600F971 RID: 63857 RVA: 0x00403740 File Offset: 0x00401940
		// (set) Token: 0x0600F972 RID: 63858 RVA: 0x00085F10 File Offset: 0x00084110
		public unsafe Renderer _renderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__renderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__renderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005054 RID: 20564
		// (get) Token: 0x0600F973 RID: 63859 RVA: 0x00403770 File Offset: 0x00401970
		// (set) Token: 0x0600F974 RID: 63860 RVA: 0x00085F2F File Offset: 0x0008412F
		public unsafe static int COLOR_ID
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(DroneStationOutputPortVisualController.NativeFieldInfoPtr_COLOR_ID, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneStationOutputPortVisualController.NativeFieldInfoPtr_COLOR_ID, (void*)(&value));
			}
		}

		// Token: 0x17005055 RID: 20565
		// (get) Token: 0x0600F975 RID: 63861 RVA: 0x0040378C File Offset: 0x0040198C
		// (set) Token: 0x0600F976 RID: 63862 RVA: 0x00085F3D File Offset: 0x0008413D
		public unsafe bool _isExtracting
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__isExtracting);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__isExtracting)) = value;
			}
		}

		// Token: 0x17005056 RID: 20566
		// (get) Token: 0x0600F977 RID: 63863 RVA: 0x004037B4 File Offset: 0x004019B4
		// (set) Token: 0x0600F978 RID: 63864 RVA: 0x00085F58 File Offset: 0x00084158
		public unsafe float _transitionTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__transitionTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__transitionTimer)) = value;
			}
		}

		// Token: 0x17005057 RID: 20567
		// (get) Token: 0x0600F979 RID: 63865 RVA: 0x004037DC File Offset: 0x004019DC
		// (set) Token: 0x0600F97A RID: 63866 RVA: 0x00085F73 File Offset: 0x00084173
		public unsafe float _currentTransitionValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__currentTransitionValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneStationOutputPortVisualController.NativeFieldInfoPtr__currentTransitionValue)) = value;
			}
		}

		// Token: 0x0400A1DF RID: 41439
		private static readonly IntPtr NativeFieldInfoPtr__droneStation;

		// Token: 0x0400A1E0 RID: 41440
		private static readonly IntPtr NativeFieldInfoPtr__transitionTime;

		// Token: 0x0400A1E1 RID: 41441
		private static readonly IntPtr NativeFieldInfoPtr__transitionCurve;

		// Token: 0x0400A1E2 RID: 41442
		private static readonly IntPtr NativeFieldInfoPtr__renderer;

		// Token: 0x0400A1E3 RID: 41443
		private static readonly IntPtr NativeFieldInfoPtr_COLOR_ID;

		// Token: 0x0400A1E4 RID: 41444
		private static readonly IntPtr NativeFieldInfoPtr__isExtracting;

		// Token: 0x0400A1E5 RID: 41445
		private static readonly IntPtr NativeFieldInfoPtr__transitionTimer;

		// Token: 0x0400A1E6 RID: 41446
		private static readonly IntPtr NativeFieldInfoPtr__currentTransitionValue;

		// Token: 0x0400A1E7 RID: 41447
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A1E8 RID: 41448
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400A1E9 RID: 41449
		private static readonly IntPtr NativeMethodInfoPtr_OnDroneExtractionStateChanged_Private_Void_Boolean_IdentifiableType_Int32_0;

		// Token: 0x0400A1EA RID: 41450
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400A1EB RID: 41451
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
