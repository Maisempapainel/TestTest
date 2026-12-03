using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C19 RID: 3097
	public class QuantumDronePhaseAudioTrigger : MonoBehaviour
	{
		// Token: 0x0600FD36 RID: 64822 RVA: 0x0040F7D0 File Offset: 0x0040D9D0
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDronePhaseAudioTrigger()
		{
			Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDronePhaseAudioTrigger");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr);
			QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__audioController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, "_audioController");
			QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__backupSphereCastTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, "_backupSphereCastTime");
			QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__backupSphereCastRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, "_backupSphereCastRadius");
			QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__numberColliders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, "_numberColliders");
			QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__audioPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, "_audioPointSource");
			QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__backupSphereCastTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, "_backupSphereCastTimer");
			QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__local_AudioTriggers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, "_local_AudioTriggers");
			QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, 100694363);
			QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, 100694364);
			QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, 100694365);
			QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, 100694366);
			QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, 100694367);
			QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr, 100694368);
		}

		// Token: 0x0600FD37 RID: 64823 RVA: 0x0040F904 File Offset: 0x0040DB04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320643, XrefRangeEnd = 320650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD38 RID: 64824 RVA: 0x0040F938 File Offset: 0x0040DB38
		[CallerCount(0)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD39 RID: 64825 RVA: 0x0040F96C File Offset: 0x0040DB6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320650, XrefRangeEnd = 320652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD3A RID: 64826 RVA: 0x0040F9B0 File Offset: 0x0040DBB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320652, XrefRangeEnd = 320653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerExit(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD3B RID: 64827 RVA: 0x0040F9F4 File Offset: 0x0040DBF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320653, XrefRangeEnd = 320662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD3C RID: 64828 RVA: 0x0040FA28 File Offset: 0x0040DC28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320662, XrefRangeEnd = 320667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDronePhaseAudioTrigger() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDronePhaseAudioTrigger>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDronePhaseAudioTrigger.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD3D RID: 64829 RVA: 0x00087FEB File Offset: 0x000861EB
		public QuantumDronePhaseAudioTrigger(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170051D0 RID: 20944
		// (get) Token: 0x0600FD3E RID: 64830 RVA: 0x0040FA64 File Offset: 0x0040DC64
		// (set) Token: 0x0600FD3F RID: 64831 RVA: 0x00087FF4 File Offset: 0x000861F4
		public unsafe QuantumDroneAudioController _audioController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__audioController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneAudioController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__audioController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051D1 RID: 20945
		// (get) Token: 0x0600FD40 RID: 64832 RVA: 0x0040FA94 File Offset: 0x0040DC94
		// (set) Token: 0x0600FD41 RID: 64833 RVA: 0x00088013 File Offset: 0x00086213
		public unsafe float _backupSphereCastTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__backupSphereCastTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__backupSphereCastTime)) = value;
			}
		}

		// Token: 0x170051D2 RID: 20946
		// (get) Token: 0x0600FD42 RID: 64834 RVA: 0x0040FABC File Offset: 0x0040DCBC
		// (set) Token: 0x0600FD43 RID: 64835 RVA: 0x0008802E File Offset: 0x0008622E
		public unsafe float _backupSphereCastRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__backupSphereCastRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__backupSphereCastRadius)) = value;
			}
		}

		// Token: 0x170051D3 RID: 20947
		// (get) Token: 0x0600FD44 RID: 64836 RVA: 0x0040FAE4 File Offset: 0x0040DCE4
		// (set) Token: 0x0600FD45 RID: 64837 RVA: 0x00088049 File Offset: 0x00086249
		public unsafe int _numberColliders
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__numberColliders);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__numberColliders)) = value;
			}
		}

		// Token: 0x170051D4 RID: 20948
		// (get) Token: 0x0600FD46 RID: 64838 RVA: 0x0040FB0C File Offset: 0x0040DD0C
		// (set) Token: 0x0600FD47 RID: 64839 RVA: 0x00088064 File Offset: 0x00086264
		public unsafe SECTR_PointSource _audioPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__audioPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__audioPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051D5 RID: 20949
		// (get) Token: 0x0600FD48 RID: 64840 RVA: 0x0040FB3C File Offset: 0x0040DD3C
		// (set) Token: 0x0600FD49 RID: 64841 RVA: 0x00088083 File Offset: 0x00086283
		public unsafe float _backupSphereCastTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__backupSphereCastTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__backupSphereCastTimer)) = value;
			}
		}

		// Token: 0x170051D6 RID: 20950
		// (get) Token: 0x0600FD4A RID: 64842 RVA: 0x0040FB64 File Offset: 0x0040DD64
		// (set) Token: 0x0600FD4B RID: 64843 RVA: 0x0008809E File Offset: 0x0008629E
		public unsafe Il2CppStructArray<RaycastHit> _local_AudioTriggers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__local_AudioTriggers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RaycastHit>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDronePhaseAudioTrigger.NativeFieldInfoPtr__local_AudioTriggers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A46F RID: 42095
		private static readonly IntPtr NativeFieldInfoPtr__audioController;

		// Token: 0x0400A470 RID: 42096
		private static readonly IntPtr NativeFieldInfoPtr__backupSphereCastTime;

		// Token: 0x0400A471 RID: 42097
		private static readonly IntPtr NativeFieldInfoPtr__backupSphereCastRadius;

		// Token: 0x0400A472 RID: 42098
		private static readonly IntPtr NativeFieldInfoPtr__numberColliders;

		// Token: 0x0400A473 RID: 42099
		private static readonly IntPtr NativeFieldInfoPtr__audioPointSource;

		// Token: 0x0400A474 RID: 42100
		private static readonly IntPtr NativeFieldInfoPtr__backupSphereCastTimer;

		// Token: 0x0400A475 RID: 42101
		private static readonly IntPtr NativeFieldInfoPtr__local_AudioTriggers;

		// Token: 0x0400A476 RID: 42102
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A477 RID: 42103
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400A478 RID: 42104
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0;

		// Token: 0x0400A479 RID: 42105
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerExit_Private_Void_Collider_0;

		// Token: 0x0400A47A RID: 42106
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x0400A47B RID: 42107
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
