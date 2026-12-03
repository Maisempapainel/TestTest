using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BE2 RID: 3042
	public class DroneCustomPassController : MonoBehaviour
	{
		// Token: 0x0600F7EC RID: 63468 RVA: 0x003FE4F0 File Offset: 0x003FC6F0
		// Note: this type is marked as 'beforefieldinit'.
		static DroneCustomPassController()
		{
			Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneCustomPassController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr);
			DroneCustomPassController.NativeFieldInfoPtr__phaseThroughCustomPassVolume = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr, "_phaseThroughCustomPassVolume");
			DroneCustomPassController.NativeFieldInfoPtr__currSceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr, "_currSceneGroup");
			DroneCustomPassController.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr, 100693752);
			DroneCustomPassController.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr, 100693753);
			DroneCustomPassController.NativeMethodInfoPtr_OnSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr, 100693754);
			DroneCustomPassController.NativeMethodInfoPtr_OnDroneCountChanged_Private_Void_DroneType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr, 100693755);
			DroneCustomPassController.NativeMethodInfoPtr_UpdateCustomPassActive_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr, 100693756);
			DroneCustomPassController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr, 100693757);
			DroneCustomPassController.NativeMethodInfoPtr__UpdateCustomPassActive_b__6_0_Private_Boolean_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr, 100693758);
		}

		// Token: 0x0600F7ED RID: 63469 RVA: 0x003FE5D4 File Offset: 0x003FC7D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315692, XrefRangeEnd = 315709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCustomPassController.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7EE RID: 63470 RVA: 0x003FE608 File Offset: 0x003FC808
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315709, XrefRangeEnd = 315744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCustomPassController.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7EF RID: 63471 RVA: 0x003FE63C File Offset: 0x003FC83C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315744, XrefRangeEnd = 315795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSceneGroupLoaded(SceneGroup sceneGroup, Action<SceneLoadErrorData> onFail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFail);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCustomPassController.NativeMethodInfoPtr_OnSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7F0 RID: 63472 RVA: 0x003FE690 File Offset: 0x003FC890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315795, XrefRangeEnd = 315796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDroneCountChanged(DroneType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCustomPassController.NativeMethodInfoPtr_OnDroneCountChanged_Private_Void_DroneType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7F1 RID: 63473 RVA: 0x003FE6D0 File Offset: 0x003FC8D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 315820, RefRangeEnd = 315822, XrefRangeStart = 315796, XrefRangeEnd = 315820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateCustomPassActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCustomPassController.NativeMethodInfoPtr_UpdateCustomPassActive_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7F2 RID: 63474 RVA: 0x003FE704 File Offset: 0x003FC904
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneCustomPassController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneCustomPassController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCustomPassController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F7F3 RID: 63475 RVA: 0x003FE740 File Offset: 0x003FC940
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315822, XrefRangeEnd = 315827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool _UpdateCustomPassActive_b__6_0(DroneStationGadgetModel s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneCustomPassController.NativeMethodInfoPtr__UpdateCustomPassActive_b__6_0_Private_Boolean_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F7F4 RID: 63476 RVA: 0x00085244 File Offset: 0x00083444
		public DroneCustomPassController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004FE0 RID: 20448
		// (get) Token: 0x0600F7F5 RID: 63477 RVA: 0x003FE790 File Offset: 0x003FC990
		// (set) Token: 0x0600F7F6 RID: 63478 RVA: 0x0008524D File Offset: 0x0008344D
		public unsafe GameObject _phaseThroughCustomPassVolume
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCustomPassController.NativeFieldInfoPtr__phaseThroughCustomPassVolume);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCustomPassController.NativeFieldInfoPtr__phaseThroughCustomPassVolume), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FE1 RID: 20449
		// (get) Token: 0x0600F7F7 RID: 63479 RVA: 0x003FE7C0 File Offset: 0x003FC9C0
		// (set) Token: 0x0600F7F8 RID: 63480 RVA: 0x0008526C File Offset: 0x0008346C
		public unsafe SceneGroup _currSceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCustomPassController.NativeFieldInfoPtr__currSceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneCustomPassController.NativeFieldInfoPtr__currSceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A0E1 RID: 41185
		private static readonly IntPtr NativeFieldInfoPtr__phaseThroughCustomPassVolume;

		// Token: 0x0400A0E2 RID: 41186
		private static readonly IntPtr NativeFieldInfoPtr__currSceneGroup;

		// Token: 0x0400A0E3 RID: 41187
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400A0E4 RID: 41188
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400A0E5 RID: 41189
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0;

		// Token: 0x0400A0E6 RID: 41190
		private static readonly IntPtr NativeMethodInfoPtr_OnDroneCountChanged_Private_Void_DroneType_0;

		// Token: 0x0400A0E7 RID: 41191
		private static readonly IntPtr NativeMethodInfoPtr_UpdateCustomPassActive_Private_Void_0;

		// Token: 0x0400A0E8 RID: 41192
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400A0E9 RID: 41193
		private static readonly IntPtr NativeMethodInfoPtr__UpdateCustomPassActive_b__6_0_Private_Boolean_DroneStationGadgetModel_0;
	}
}
