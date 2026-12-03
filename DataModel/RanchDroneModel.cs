using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D34 RID: 3380
	public class RanchDroneModel : IdentifiableModel
	{
		// Token: 0x060117A5 RID: 71589 RVA: 0x0046A408 File Offset: 0x00468608
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneModel()
		{
			Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "RanchDroneModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr);
			RanchDroneModel.NativeFieldInfoPtr_StationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, "StationId");
			RanchDroneModel.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, "Ammo");
			RanchDroneModel.NativeFieldInfoPtr__transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, "_transform");
			RanchDroneModel.NativeFieldInfoPtr_lastRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, "lastRotation");
			RanchDroneModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, 100697715);
			RanchDroneModel.NativeMethodInfoPtr_Init_Public_Void_GameObject_DroneTaskConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, 100697716);
			RanchDroneModel.NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_ActorId_byref_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, 100697717);
			RanchDroneModel.NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, 100697718);
			RanchDroneModel.NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, 100697719);
			RanchDroneModel.NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, 100697720);
			RanchDroneModel.NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, 100697721);
			RanchDroneModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, 100697722);
		}

		// Token: 0x060117A6 RID: 71590 RVA: 0x0046A528 File Offset: 0x00468728
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 350734, RefRangeEnd = 350736, XrefRangeStart = 350728, XrefRangeEnd = 350734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneModel(ActorId ranchDroneId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 pos, Quaternion rot, ActorId stationId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref ranchDroneId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stationId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117A7 RID: 71591 RVA: 0x0046A5C0 File Offset: 0x004687C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350767, RefRangeEnd = 350768, XrefRangeStart = 350736, XrefRangeEnd = 350767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(GameObject obj, DroneTaskConfig taskConfig)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneModel.NativeMethodInfoPtr_Init_Public_Void_GameObject_DroneTaskConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117A8 RID: 71592 RVA: 0x0046A614 File Offset: 0x00468814
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350773, RefRangeEnd = 350774, XrefRangeStart = 350768, XrefRangeEnd = 350773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out ActorId actorId, out Vector3 position, out SceneGroup sceneGroup, out Vector3 rotation, out ActorId stationId, out Il2CppReferenceArray<AmmoSlot> slots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stationId;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RanchDroneModel.NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_ActorId_byref_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			sceneGroup = ((intPtr5 == 0) ? null : new SceneGroup(intPtr5));
			IntPtr intPtr6 = intPtr2;
			slots = ((intPtr6 == 0) ? null : new Il2CppReferenceArray<AmmoSlot>(intPtr6));
		}

		// Token: 0x060117A9 RID: 71593 RVA: 0x0046A6C4 File Offset: 0x004688C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350776, RefRangeEnd = 350777, XrefRangeStart = 350774, XrefRangeEnd = 350776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Push(Il2CppReferenceArray<AmmoSlot> slots)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(slots);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneModel.NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005A47 RID: 23111
		// (get) Token: 0x060117AA RID: 71594 RVA: 0x0046A708 File Offset: 0x00468908
		public unsafe override Transform Transform
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneModel.NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x060117AB RID: 71595 RVA: 0x0046A754 File Offset: 0x00468954
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350777, XrefRangeEnd = 350781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Vector3 GetPos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneModel.NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060117AC RID: 71596 RVA: 0x0046A79C File Offset: 0x0046899C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350781, XrefRangeEnd = 350785, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Quaternion GetRot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneModel.NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060117AD RID: 71597 RVA: 0x0046A7E4 File Offset: 0x004689E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 350796, RefRangeEnd = 350797, XrefRangeStart = 350785, XrefRangeEnd = 350796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants(GameObject container, DroneStationGadgetModel stationGadgetModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(container);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationGadgetModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060117AE RID: 71598 RVA: 0x000959F5 File Offset: 0x00093BF5
		public RanchDroneModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005A43 RID: 23107
		// (get) Token: 0x060117AF RID: 71599 RVA: 0x0046A838 File Offset: 0x00468A38
		// (set) Token: 0x060117B0 RID: 71600 RVA: 0x000959FE File Offset: 0x00093BFE
		public unsafe ActorId StationId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.NativeFieldInfoPtr_StationId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.NativeFieldInfoPtr_StationId)) = value;
			}
		}

		// Token: 0x17005A44 RID: 23108
		// (get) Token: 0x060117B1 RID: 71601 RVA: 0x0046A860 File Offset: 0x00468A60
		// (set) Token: 0x060117B2 RID: 71602 RVA: 0x00095A19 File Offset: 0x00093C19
		public unsafe AmmoModel Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A45 RID: 23109
		// (get) Token: 0x060117B3 RID: 71603 RVA: 0x0046A890 File Offset: 0x00468A90
		// (set) Token: 0x060117B4 RID: 71604 RVA: 0x00095A38 File Offset: 0x00093C38
		public unsafe Transform _transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.NativeFieldInfoPtr__transform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.NativeFieldInfoPtr__transform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005A46 RID: 23110
		// (get) Token: 0x060117B5 RID: 71605 RVA: 0x0046A8C0 File Offset: 0x00468AC0
		// (set) Token: 0x060117B6 RID: 71606 RVA: 0x00095A57 File Offset: 0x00093C57
		public unsafe Quaternion lastRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.NativeFieldInfoPtr_lastRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.NativeFieldInfoPtr_lastRotation)) = value;
			}
		}

		// Token: 0x0400B5AF RID: 46511
		private static readonly IntPtr NativeFieldInfoPtr_StationId;

		// Token: 0x0400B5B0 RID: 46512
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x0400B5B1 RID: 46513
		private static readonly IntPtr NativeFieldInfoPtr__transform;

		// Token: 0x0400B5B2 RID: 46514
		private static readonly IntPtr NativeFieldInfoPtr_lastRotation;

		// Token: 0x0400B5B3 RID: 46515
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_ActorId_0;

		// Token: 0x0400B5B4 RID: 46516
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_GameObject_DroneTaskConfig_0;

		// Token: 0x0400B5B5 RID: 46517
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_ActorId_byref_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x0400B5B6 RID: 46518
		private static readonly IntPtr NativeMethodInfoPtr_Push_Public_Void_Il2CppReferenceArray_1_AmmoSlot_0;

		// Token: 0x0400B5B7 RID: 46519
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0;

		// Token: 0x0400B5B8 RID: 46520
		private static readonly IntPtr NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0;

		// Token: 0x0400B5B9 RID: 46521
		private static readonly IntPtr NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0;

		// Token: 0x0400B5BA RID: 46522
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_DroneStationGadgetModel_0;

		// Token: 0x02001899 RID: 6297
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019C87 RID: 105607 RVA: 0x000D74B7 File Offset: 0x000D56B7
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<RanchDroneModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, "Participant");
				RanchDroneModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RanchDroneModel_DroneTaskConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel.Participant>.NativeClassPtr, 100697723);
				RanchDroneModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RanchDroneModel_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel.Participant>.NativeClassPtr, 100697724);
			}

			// Token: 0x06019C88 RID: 105608 RVA: 0x005FE864 File Offset: 0x005FCA64
			[CallerCount(0)]
			public unsafe virtual void InitModel(RanchDroneModel model, DroneTaskConfig taskConfig)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RanchDroneModel_DroneTaskConfig_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C89 RID: 105609 RVA: 0x005FE8C4 File Offset: 0x005FCAC4
			[CallerCount(0)]
			public unsafe virtual void SetModel(RanchDroneModel model, DroneStationGadgetModel stationModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RanchDroneModel_DroneStationGadgetModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C8A RID: 105610 RVA: 0x000D74F5 File Offset: 0x000D56F5
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010A3E RID: 68158
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_RanchDroneModel_DroneTaskConfig_0;

			// Token: 0x04010A3F RID: 68159
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_RanchDroneModel_DroneStationGadgetModel_0;
		}

		// Token: 0x0200189A RID: 6298
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.RanchDroneModel+<>c__DisplayClass6_0")]
		public sealed class __c__DisplayClass6_0 : Il2CppSystem.Object
		{
			// Token: 0x06019C8B RID: 105611 RVA: 0x005FE924 File Offset: 0x005FCB24
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass6_0()
			{
				Il2CppClassPointerStore<RanchDroneModel.__c__DisplayClass6_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneModel>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneModel.__c__DisplayClass6_0>.NativeClassPtr);
				RanchDroneModel.__c__DisplayClass6_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneModel.__c__DisplayClass6_0>.NativeClassPtr, "<>4__this");
				RanchDroneModel.__c__DisplayClass6_0.NativeFieldInfoPtr_obj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneModel.__c__DisplayClass6_0>.NativeClassPtr, "obj");
				RanchDroneModel.__c__DisplayClass6_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel.__c__DisplayClass6_0>.NativeClassPtr, 100697725);
				RanchDroneModel.__c__DisplayClass6_0.NativeMethodInfoPtr__Init_b__0_Internal_Void_Metadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneModel.__c__DisplayClass6_0>.NativeClassPtr, 100697726);
			}

			// Token: 0x06019C8C RID: 105612 RVA: 0x005FE9A0 File Offset: 0x005FCBA0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass6_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneModel.__c__DisplayClass6_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneModel.__c__DisplayClass6_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C8D RID: 105613 RVA: 0x005FE9DC File Offset: 0x005FCBDC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 350718, XrefRangeEnd = 350728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Init_b__0(Destroyer.Metadata metadata)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(metadata);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneModel.__c__DisplayClass6_0.NativeMethodInfoPtr__Init_b__0_Internal_Void_Metadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019C8E RID: 105614 RVA: 0x000D74FE File Offset: 0x000D56FE
			public __c__DisplayClass6_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008338 RID: 33592
			// (get) Token: 0x06019C8F RID: 105615 RVA: 0x005FEA20 File Offset: 0x005FCC20
			// (set) Token: 0x06019C90 RID: 105616 RVA: 0x000D7507 File Offset: 0x000D5707
			public unsafe RanchDroneModel __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.__c__DisplayClass6_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.__c__DisplayClass6_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008339 RID: 33593
			// (get) Token: 0x06019C91 RID: 105617 RVA: 0x005FEA50 File Offset: 0x005FCC50
			// (set) Token: 0x06019C92 RID: 105618 RVA: 0x000D7526 File Offset: 0x000D5726
			public unsafe GameObject obj
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.__c__DisplayClass6_0.NativeFieldInfoPtr_obj);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneModel.__c__DisplayClass6_0.NativeFieldInfoPtr_obj), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010A40 RID: 68160
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010A41 RID: 68161
			private static readonly IntPtr NativeFieldInfoPtr_obj;

			// Token: 0x04010A42 RID: 68162
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010A43 RID: 68163
			private static readonly IntPtr NativeMethodInfoPtr__Init_b__0_Internal_Void_Metadata_0;
		}
	}
}
