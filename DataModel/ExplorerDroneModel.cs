using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D15 RID: 3349
	public class ExplorerDroneModel : IdentifiableModel
	{
		// Token: 0x060113C3 RID: 70595 RVA: 0x0045A8F4 File Offset: 0x00458AF4
		// Note: this type is marked as 'beforefieldinit'.
		static ExplorerDroneModel()
		{
			Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ExplorerDroneModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr);
			ExplorerDroneModel.NativeFieldInfoPtr_StationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, "StationId");
			ExplorerDroneModel.NativeFieldInfoPtr__transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, "_transform");
			ExplorerDroneModel.NativeFieldInfoPtr_lastRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, "lastRotation");
			ExplorerDroneModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, 100697063);
			ExplorerDroneModel.NativeMethodInfoPtr_InitDrone_Public_Void_GameObject_DroneTaskConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, 100697064);
			ExplorerDroneModel.NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, 100697065);
			ExplorerDroneModel.NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, 100697066);
			ExplorerDroneModel.NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, 100697067);
			ExplorerDroneModel.NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, 100697068);
			ExplorerDroneModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, 100697069);
		}

		// Token: 0x060113C4 RID: 70596 RVA: 0x0045A9EC File Offset: 0x00458BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344918, XrefRangeEnd = 344921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExplorerDroneModel(ActorId explorerDroneId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 pos, Quaternion rot, ActorId stationId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref explorerDroneId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pos;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rot;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stationId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneModel.NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113C5 RID: 70597 RVA: 0x0045AA84 File Offset: 0x00458C84
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344952, RefRangeEnd = 344953, XrefRangeStart = 344921, XrefRangeEnd = 344952, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitDrone(GameObject obj, DroneTaskConfig taskConfig)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneModel.NativeMethodInfoPtr_InitDrone_Public_Void_GameObject_DroneTaskConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113C6 RID: 70598 RVA: 0x0045AAD8 File Offset: 0x00458CD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344953, XrefRangeEnd = 344956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Pull(out ActorId actorId, out Vector3 position, out SceneGroup sceneGroup, out Vector3 rotation, out ActorId stationId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &stationId;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneModel.NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			sceneGroup = ((intPtr4 == 0) ? null : new SceneGroup(intPtr4));
		}

		// Token: 0x17005949 RID: 22857
		// (get) Token: 0x060113C7 RID: 70599 RVA: 0x0045AB64 File Offset: 0x00458D64
		public unsafe override Transform Transform
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 30008, RefRangeEnd = 30009, XrefRangeStart = 30008, XrefRangeEnd = 30009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDroneModel.NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x060113C8 RID: 70600 RVA: 0x0045ABB0 File Offset: 0x00458DB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344956, XrefRangeEnd = 344960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Vector3 GetPos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDroneModel.NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113C9 RID: 70601 RVA: 0x0045ABF8 File Offset: 0x00458DF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344960, XrefRangeEnd = 344964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Quaternion GetRot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDroneModel.NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113CA RID: 70602 RVA: 0x0045AC40 File Offset: 0x00458E40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 344975, RefRangeEnd = 344976, XrefRangeStart = 344964, XrefRangeEnd = 344975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants(GameObject container, DroneStationGadgetModel stationGadgetModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(container);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationGadgetModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_DroneStationGadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113CB RID: 70603 RVA: 0x00094028 File Offset: 0x00092228
		public ExplorerDroneModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005946 RID: 22854
		// (get) Token: 0x060113CC RID: 70604 RVA: 0x0045AC94 File Offset: 0x00458E94
		// (set) Token: 0x060113CD RID: 70605 RVA: 0x00094031 File Offset: 0x00092231
		public unsafe ActorId StationId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneModel.NativeFieldInfoPtr_StationId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneModel.NativeFieldInfoPtr_StationId)) = value;
			}
		}

		// Token: 0x17005947 RID: 22855
		// (get) Token: 0x060113CE RID: 70606 RVA: 0x0045ACBC File Offset: 0x00458EBC
		// (set) Token: 0x060113CF RID: 70607 RVA: 0x0009404C File Offset: 0x0009224C
		public unsafe Transform _transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneModel.NativeFieldInfoPtr__transform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneModel.NativeFieldInfoPtr__transform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005948 RID: 22856
		// (get) Token: 0x060113D0 RID: 70608 RVA: 0x0045ACEC File Offset: 0x00458EEC
		// (set) Token: 0x060113D1 RID: 70609 RVA: 0x0009406B File Offset: 0x0009226B
		public unsafe Quaternion lastRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneModel.NativeFieldInfoPtr_lastRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneModel.NativeFieldInfoPtr_lastRotation)) = value;
			}
		}

		// Token: 0x0400B2E6 RID: 45798
		private static readonly IntPtr NativeFieldInfoPtr_StationId;

		// Token: 0x0400B2E7 RID: 45799
		private static readonly IntPtr NativeFieldInfoPtr__transform;

		// Token: 0x0400B2E8 RID: 45800
		private static readonly IntPtr NativeFieldInfoPtr_lastRotation;

		// Token: 0x0400B2E9 RID: 45801
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_ActorId_0;

		// Token: 0x0400B2EA RID: 45802
		private static readonly IntPtr NativeMethodInfoPtr_InitDrone_Public_Void_GameObject_DroneTaskConfig_0;

		// Token: 0x0400B2EB RID: 45803
		private static readonly IntPtr NativeMethodInfoPtr_Pull_Public_Void_byref_ActorId_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_ActorId_0;

		// Token: 0x0400B2EC RID: 45804
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0;

		// Token: 0x0400B2ED RID: 45805
		private static readonly IntPtr NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0;

		// Token: 0x0400B2EE RID: 45806
		private static readonly IntPtr NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0;

		// Token: 0x0400B2EF RID: 45807
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_DroneStationGadgetModel_0;

		// Token: 0x02001865 RID: 6245
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019AF6 RID: 105206 RVA: 0x000D68EC File Offset: 0x000D4AEC
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<ExplorerDroneModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, "Participant");
				ExplorerDroneModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_ExplorerDroneModel_DroneTaskConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel.Participant>.NativeClassPtr, 100697070);
				ExplorerDroneModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_ExplorerDroneModel_DroneStationGadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel.Participant>.NativeClassPtr, 100697071);
			}

			// Token: 0x06019AF7 RID: 105207 RVA: 0x005F9B74 File Offset: 0x005F7D74
			[CallerCount(0)]
			public unsafe virtual void InitModel(ExplorerDroneModel model, DroneTaskConfig taskConfig)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDroneModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_ExplorerDroneModel_DroneTaskConfig_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AF8 RID: 105208 RVA: 0x005F9BD4 File Offset: 0x005F7DD4
			[CallerCount(0)]
			public unsafe virtual void SetModel(ExplorerDroneModel model, DroneStationGadgetModel stationModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExplorerDroneModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_ExplorerDroneModel_DroneStationGadgetModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AF9 RID: 105209 RVA: 0x000D692A File Offset: 0x000D4B2A
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010961 RID: 67937
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_ExplorerDroneModel_DroneTaskConfig_0;

			// Token: 0x04010962 RID: 67938
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_ExplorerDroneModel_DroneStationGadgetModel_0;
		}

		// Token: 0x02001866 RID: 6246
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ExplorerDroneModel+<>c__DisplayClass5_0")]
		public sealed class __c__DisplayClass5_0 : Il2CppSystem.Object
		{
			// Token: 0x06019AFA RID: 105210 RVA: 0x005F9C34 File Offset: 0x005F7E34
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass5_0()
			{
				Il2CppClassPointerStore<ExplorerDroneModel.__c__DisplayClass5_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExplorerDroneModel>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExplorerDroneModel.__c__DisplayClass5_0>.NativeClassPtr);
				ExplorerDroneModel.__c__DisplayClass5_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneModel.__c__DisplayClass5_0>.NativeClassPtr, "<>4__this");
				ExplorerDroneModel.__c__DisplayClass5_0.NativeFieldInfoPtr_obj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExplorerDroneModel.__c__DisplayClass5_0>.NativeClassPtr, "obj");
				ExplorerDroneModel.__c__DisplayClass5_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel.__c__DisplayClass5_0>.NativeClassPtr, 100697072);
				ExplorerDroneModel.__c__DisplayClass5_0.NativeMethodInfoPtr__InitDrone_b__0_Internal_Void_Metadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExplorerDroneModel.__c__DisplayClass5_0>.NativeClassPtr, 100697073);
			}

			// Token: 0x06019AFB RID: 105211 RVA: 0x005F9CB0 File Offset: 0x005F7EB0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass5_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExplorerDroneModel.__c__DisplayClass5_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneModel.__c__DisplayClass5_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AFC RID: 105212 RVA: 0x005F9CEC File Offset: 0x005F7EEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 344908, XrefRangeEnd = 344918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _InitDrone_b__0(Destroyer.Metadata metadata)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(metadata);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExplorerDroneModel.__c__DisplayClass5_0.NativeMethodInfoPtr__InitDrone_b__0_Internal_Void_Metadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019AFD RID: 105213 RVA: 0x000D6933 File Offset: 0x000D4B33
			public __c__DisplayClass5_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082EC RID: 33516
			// (get) Token: 0x06019AFE RID: 105214 RVA: 0x005F9D30 File Offset: 0x005F7F30
			// (set) Token: 0x06019AFF RID: 105215 RVA: 0x000D693C File Offset: 0x000D4B3C
			public unsafe ExplorerDroneModel __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneModel.__c__DisplayClass5_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneModel.__c__DisplayClass5_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082ED RID: 33517
			// (get) Token: 0x06019B00 RID: 105216 RVA: 0x005F9D60 File Offset: 0x005F7F60
			// (set) Token: 0x06019B01 RID: 105217 RVA: 0x000D695B File Offset: 0x000D4B5B
			public unsafe GameObject obj
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneModel.__c__DisplayClass5_0.NativeFieldInfoPtr_obj);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExplorerDroneModel.__c__DisplayClass5_0.NativeFieldInfoPtr_obj), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010963 RID: 67939
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010964 RID: 67940
			private static readonly IntPtr NativeFieldInfoPtr_obj;

			// Token: 0x04010965 RID: 67941
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010966 RID: 67942
			private static readonly IntPtr NativeMethodInfoPtr__InitDrone_b__0_Internal_Void_Metadata_0;
		}
	}
}
