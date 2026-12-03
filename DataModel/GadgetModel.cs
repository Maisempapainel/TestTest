using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Map;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.UI.Map;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D16 RID: 3350
	public class GadgetModel : IdentifiableModel
	{
		// Token: 0x060113D2 RID: 70610 RVA: 0x0045AD14 File Offset: 0x00458F14
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetModel()
		{
			Il2CppClassPointerStore<GadgetModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "GadgetModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr);
			GadgetModel.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "transform");
			GadgetModel.NativeFieldInfoPtr_waitForChargeupTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "waitForChargeupTime");
			GadgetModel.NativeFieldInfoPtr_BehaviorEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "BehaviorEndTime");
			GadgetModel.NativeFieldInfoPtr_GadgetBehaviorRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "GadgetBehaviorRotation");
			GadgetModel.NativeFieldInfoPtr__gameObjectListeners = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "_gameObjectListeners");
			GadgetModel.NativeFieldInfoPtr_eulerRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "eulerRotation");
			GadgetModel.NativeFieldInfoPtr__isPrePlaced = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "_isPrePlaced");
			GadgetModel.NativeFieldInfoPtr_OnDestroyed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "OnDestroyed");
			GadgetModel.NativeFieldInfoPtr__stackedGadgetsIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "_stackedGadgetsIds");
			GadgetModel.NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697074);
			GadgetModel.NativeMethodInfoPtr_add_OnDestroyed_Public_add_Void_DestroyedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697075);
			GadgetModel.NativeMethodInfoPtr_remove_OnDestroyed_Public_rem_Void_DestroyedDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697076);
			GadgetModel.NativeMethodInfoPtr_get_StackedGadgetIdSet_Public_get_IReadOnlyCollection_1_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697077);
			GadgetModel.NativeMethodInfoPtr_get_IsPrePlaced_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697078);
			GadgetModel.NativeMethodInfoPtr__ctor_Protected_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697079);
			GadgetModel.NativeMethodInfoPtr_SetupMapMarker_Public_Void_MapDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697080);
			GadgetModel.NativeMethodInfoPtr_Init_Public_Virtual_New_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697081);
			GadgetModel.NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697082);
			GadgetModel.NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697083);
			GadgetModel.NativeMethodInfoPtr_SetTransform_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697084);
			GadgetModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697085);
			GadgetModel.NativeMethodInfoPtr_AddStackedGadget_Public_Boolean_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697086);
			GadgetModel.NativeMethodInfoPtr_RemoveStackedGadget_Public_Boolean_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697087);
			GadgetModel.NativeMethodInfoPtr_RemoveStackedGadget_Public_Boolean_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697088);
			GadgetModel.NativeMethodInfoPtr_PushBase_Public_Void_ActorId_Double_Double_Double_Vector3_SceneGroup_Vector3_List_1_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697089);
			GadgetModel.NativeMethodInfoPtr_PullBase_Public_Void_byref_ActorId_byref_Double_byref_Double_byref_Double_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_List_1_Int64_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697090);
			GadgetModel.NativeMethodInfoPtr_OnUserDestroyed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697091);
			GadgetModel.NativeMethodInfoPtr_DestroysLinkedPairOnRemoval_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697092);
			GadgetModel.NativeMethodInfoPtr_DestroysOnRemoval_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697093);
			GadgetModel.NativeMethodInfoPtr_DestroyGadget_Public_Virtual_New_Void_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697094);
			GadgetModel.NativeMethodInfoPtr_DestroyAttachedWithPair_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697095);
			GadgetModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor_Private_Virtual_Final_New_IMapMarkerDescriptor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697096);
			GadgetModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_IsMapMarkerActive_Private_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697097);
			GadgetModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_MapPosition_Private_Virtual_Final_New_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697098);
			GadgetModel.NativeMethodInfoPtr_AddGameObjectListener_Public_Void_IGameObjectListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697099);
			GadgetModel.NativeMethodInfoPtr_RemoveGameObjectListener_Public_Void_IGameObjectListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, 100697100);
		}

		// Token: 0x17005953 RID: 22867
		// (get) Token: 0x060113D3 RID: 70611 RVA: 0x0045B014 File Offset: 0x00459214
		public unsafe override Transform Transform
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x060113D4 RID: 70612 RVA: 0x0045B060 File Offset: 0x00459260
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 344980, RefRangeEnd = 344985, XrefRangeStart = 344976, XrefRangeEnd = 344980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_OnDestroyed(GadgetModel.DestroyedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_add_OnDestroyed_Public_add_Void_DestroyedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113D5 RID: 70613 RVA: 0x0045B0A4 File Offset: 0x004592A4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 344989, RefRangeEnd = 344996, XrefRangeStart = 344985, XrefRangeEnd = 344989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_OnDestroyed(GadgetModel.DestroyedDelegate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_remove_OnDestroyed_Public_rem_Void_DestroyedDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17005954 RID: 22868
		// (get) Token: 0x060113D6 RID: 70614 RVA: 0x0045B0E8 File Offset: 0x004592E8
		public unsafe IReadOnlyCollection<ActorId> StackedGadgetIdSet
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_get_StackedGadgetIdSet_Public_get_IReadOnlyCollection_1_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyCollection<ActorId>>(intPtr3) : null;
			}
		}

		// Token: 0x17005955 RID: 22869
		// (get) Token: 0x060113D7 RID: 70615 RVA: 0x0045B128 File Offset: 0x00459328
		public unsafe bool IsPrePlaced
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_get_IsPrePlaced_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060113D8 RID: 70616 RVA: 0x0045B164 File Offset: 0x00459364
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 345013, RefRangeEnd = 345025, XrefRangeStart = 344996, XrefRangeEnd = 345013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, bool isPrePlaced) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr__ctor_Protected_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113D9 RID: 70617 RVA: 0x0045B1EC File Offset: 0x004593EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345049, RefRangeEnd = 345050, XrefRangeStart = 345025, XrefRangeEnd = 345049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupMapMarker(MapDirector director)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(director);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_SetupMapMarker_Public_Void_MapDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113DA RID: 70618 RVA: 0x0045B230 File Offset: 0x00459430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345050, XrefRangeEnd = 345089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Init(GameObject gadgetObject)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.NativeMethodInfoPtr_Init_Public_Virtual_New_Void_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113DB RID: 70619 RVA: 0x0045B280 File Offset: 0x00459480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345089, XrefRangeEnd = 345093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Vector3 GetPos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113DC RID: 70620 RVA: 0x0045B2C8 File Offset: 0x004594C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345093, XrefRangeEnd = 345098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Quaternion GetRot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113DD RID: 70621 RVA: 0x0045B310 File Offset: 0x00459510
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTransform(Transform transform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_SetTransform_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113DE RID: 70622 RVA: 0x0045B354 File Offset: 0x00459554
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345109, RefRangeEnd = 345110, XrefRangeStart = 345098, XrefRangeEnd = 345109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants(GameObject container)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(container);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113DF RID: 70623 RVA: 0x0045B398 File Offset: 0x00459598
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 345114, RefRangeEnd = 345116, XrefRangeStart = 345110, XrefRangeEnd = 345114, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddStackedGadget(GadgetModel gadgetModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_AddStackedGadget_Public_Boolean_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113E0 RID: 70624 RVA: 0x0045B3E8 File Offset: 0x004595E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 345120, RefRangeEnd = 345122, XrefRangeStart = 345116, XrefRangeEnd = 345120, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RemoveStackedGadget(ActorId otherActorId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref otherActorId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_RemoveStackedGadget_Public_Boolean_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113E1 RID: 70625 RVA: 0x0045B434 File Offset: 0x00459634
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 345125, RefRangeEnd = 345127, XrefRangeStart = 345122, XrefRangeEnd = 345125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RemoveStackedGadget(GadgetModel gadgetModel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetModel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_RemoveStackedGadget_Public_Boolean_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113E2 RID: 70626 RVA: 0x0045B484 File Offset: 0x00459684
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345151, RefRangeEnd = 345152, XrefRangeStart = 345127, XrefRangeEnd = 345151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushBase(ActorId actorId, double waitForChargeupTime, double behaviorEndTime, double gadgetBehaviorRotation, Vector3 rotation, SceneGroup sceneGroup, Vector3 position, List<long> stackedGadgetIds, bool isPrePlaced)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref waitForChargeupTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref behaviorEndTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gadgetBehaviorRotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stackedGadgetIds);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isPrePlaced;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_PushBase_Public_Void_ActorId_Double_Double_Double_Vector3_SceneGroup_Vector3_List_1_Int64_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113E3 RID: 70627 RVA: 0x0045B540 File Offset: 0x00459740
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345183, RefRangeEnd = 345184, XrefRangeStart = 345152, XrefRangeEnd = 345183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PullBase(out ActorId actorId, out double waitForChargeupTime, out double behaviorEndTime, out double gadgetBehaviorRotation, out Vector3 rotation, out SceneGroup sceneGroup, out Vector3 position, out List<long> stackedGadgetIds, out bool isPrePlaced)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr))];
			*ptr = &actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &waitForChargeupTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &behaviorEndTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &gadgetBehaviorRotation;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rotation;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &isPrePlaced;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_PullBase_Public_Void_byref_ActorId_byref_Double_byref_Double_byref_Double_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_List_1_Int64_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			sceneGroup = ((intPtr5 == 0) ? null : new SceneGroup(intPtr5));
			IntPtr intPtr6 = intPtr2;
			stackedGadgetIds = ((intPtr6 == 0) ? null : new List<long>(intPtr6));
		}

		// Token: 0x060113E4 RID: 70628 RVA: 0x0045B620 File Offset: 0x00459820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 345184, XrefRangeEnd = 345199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnUserDestroyed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_OnUserDestroyed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113E5 RID: 70629 RVA: 0x0045B654 File Offset: 0x00459854
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 345202, RefRangeEnd = 345209, XrefRangeStart = 345199, XrefRangeEnd = 345202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DestroysLinkedPairOnRemoval()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_DestroysLinkedPairOnRemoval_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113E6 RID: 70630 RVA: 0x0045B690 File Offset: 0x00459890
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 345211, RefRangeEnd = 345216, XrefRangeStart = 345209, XrefRangeEnd = 345211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool DestroysOnRemoval()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_DestroysOnRemoval_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060113E7 RID: 70631 RVA: 0x0045B6CC File Offset: 0x004598CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345246, RefRangeEnd = 345247, XrefRangeStart = 345216, XrefRangeEnd = 345246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void DestroyGadget(GameObject destroyFX, bool userDestroyed = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destroyFX);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref userDestroyed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.NativeMethodInfoPtr_DestroyGadget_Public_Virtual_New_Void_GameObject_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113E8 RID: 70632 RVA: 0x0045B728 File Offset: 0x00459928
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 345258, RefRangeEnd = 345260, XrefRangeStart = 345247, XrefRangeEnd = 345258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyAttachedWithPair(GameObject destroyFX)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destroyFX);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_DestroyAttachedWithPair_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113E9 RID: 70633 RVA: 0x0045B76C File Offset: 0x0045996C
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IMapMarkerDescriptor MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor_Private_Virtual_Final_New_IMapMarkerDescriptor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMapMarkerDescriptor>(intPtr3) : null;
		}

		// Token: 0x17005956 RID: 22870
		// (get) Token: 0x060113EA RID: 70634 RVA: 0x0045B7AC File Offset: 0x004599AC
		public unsafe virtual bool IsMapMarkerActive
		{
			[CallerCount(22)]
			[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_IsMapMarkerActive_Private_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17005957 RID: 22871
		// (get) Token: 0x060113EB RID: 70635 RVA: 0x0045B7E8 File Offset: 0x004599E8
		public unsafe virtual Vector3 MapPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_MapPosition_Private_Virtual_Final_New_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060113EC RID: 70636 RVA: 0x0045B824 File Offset: 0x00459A24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 345274, RefRangeEnd = 345275, XrefRangeStart = 345260, XrefRangeEnd = 345274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddGameObjectListener(GadgetModel.IGameObjectListener listener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_AddGameObjectListener_Public_Void_IGameObjectListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113ED RID: 70637 RVA: 0x0045B868 File Offset: 0x00459A68
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 345279, RefRangeEnd = 345281, XrefRangeStart = 345275, XrefRangeEnd = 345279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveGameObjectListener(GadgetModel.IGameObjectListener listener)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(listener);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.NativeMethodInfoPtr_RemoveGameObjectListener_Public_Void_IGameObjectListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060113EE RID: 70638 RVA: 0x00094086 File Offset: 0x00092286
		public GadgetModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700594A RID: 22858
		// (get) Token: 0x060113EF RID: 70639 RVA: 0x0045B8AC File Offset: 0x00459AAC
		// (set) Token: 0x060113F0 RID: 70640 RVA: 0x0009408F File Offset: 0x0009228F
		public unsafe Transform transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_transform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700594B RID: 22859
		// (get) Token: 0x060113F1 RID: 70641 RVA: 0x0045B8DC File Offset: 0x00459ADC
		// (set) Token: 0x060113F2 RID: 70642 RVA: 0x000940AE File Offset: 0x000922AE
		public unsafe double waitForChargeupTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_waitForChargeupTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_waitForChargeupTime)) = value;
			}
		}

		// Token: 0x1700594C RID: 22860
		// (get) Token: 0x060113F3 RID: 70643 RVA: 0x0045B904 File Offset: 0x00459B04
		// (set) Token: 0x060113F4 RID: 70644 RVA: 0x000940C9 File Offset: 0x000922C9
		public unsafe double BehaviorEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_BehaviorEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_BehaviorEndTime)) = value;
			}
		}

		// Token: 0x1700594D RID: 22861
		// (get) Token: 0x060113F5 RID: 70645 RVA: 0x0045B92C File Offset: 0x00459B2C
		// (set) Token: 0x060113F6 RID: 70646 RVA: 0x000940E4 File Offset: 0x000922E4
		public unsafe double GadgetBehaviorRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_GadgetBehaviorRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_GadgetBehaviorRotation)) = value;
			}
		}

		// Token: 0x1700594E RID: 22862
		// (get) Token: 0x060113F7 RID: 70647 RVA: 0x0045B954 File Offset: 0x00459B54
		// (set) Token: 0x060113F8 RID: 70648 RVA: 0x000940FF File Offset: 0x000922FF
		public unsafe List<GadgetModel.IGameObjectListener> _gameObjectListeners
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr__gameObjectListeners);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<GadgetModel.IGameObjectListener>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr__gameObjectListeners), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700594F RID: 22863
		// (get) Token: 0x060113F9 RID: 70649 RVA: 0x0045B984 File Offset: 0x00459B84
		// (set) Token: 0x060113FA RID: 70650 RVA: 0x0009411E File Offset: 0x0009231E
		public unsafe Vector3 eulerRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_eulerRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_eulerRotation)) = value;
			}
		}

		// Token: 0x17005950 RID: 22864
		// (get) Token: 0x060113FB RID: 70651 RVA: 0x0045B9AC File Offset: 0x00459BAC
		// (set) Token: 0x060113FC RID: 70652 RVA: 0x00094139 File Offset: 0x00092339
		public unsafe bool _isPrePlaced
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr__isPrePlaced);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr__isPrePlaced)) = value;
			}
		}

		// Token: 0x17005951 RID: 22865
		// (get) Token: 0x060113FD RID: 70653 RVA: 0x0045B9D4 File Offset: 0x00459BD4
		// (set) Token: 0x060113FE RID: 70654 RVA: 0x00094154 File Offset: 0x00092354
		public unsafe GadgetModel.DestroyedDelegate OnDestroyed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_OnDestroyed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetModel.DestroyedDelegate>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr_OnDestroyed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005952 RID: 22866
		// (get) Token: 0x060113FF RID: 70655 RVA: 0x0045BA04 File Offset: 0x00459C04
		// (set) Token: 0x06011400 RID: 70656 RVA: 0x00094173 File Offset: 0x00092373
		public unsafe HashSet<ActorId> _stackedGadgetsIds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr__stackedGadgetsIds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<ActorId>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetModel.NativeFieldInfoPtr__stackedGadgetsIds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B2F0 RID: 45808
		private static readonly IntPtr NativeFieldInfoPtr_transform;

		// Token: 0x0400B2F1 RID: 45809
		private static readonly IntPtr NativeFieldInfoPtr_waitForChargeupTime;

		// Token: 0x0400B2F2 RID: 45810
		private static readonly IntPtr NativeFieldInfoPtr_BehaviorEndTime;

		// Token: 0x0400B2F3 RID: 45811
		private static readonly IntPtr NativeFieldInfoPtr_GadgetBehaviorRotation;

		// Token: 0x0400B2F4 RID: 45812
		private static readonly IntPtr NativeFieldInfoPtr__gameObjectListeners;

		// Token: 0x0400B2F5 RID: 45813
		private static readonly IntPtr NativeFieldInfoPtr_eulerRotation;

		// Token: 0x0400B2F6 RID: 45814
		private static readonly IntPtr NativeFieldInfoPtr__isPrePlaced;

		// Token: 0x0400B2F7 RID: 45815
		private static readonly IntPtr NativeFieldInfoPtr_OnDestroyed;

		// Token: 0x0400B2F8 RID: 45816
		private static readonly IntPtr NativeFieldInfoPtr__stackedGadgetsIds;

		// Token: 0x0400B2F9 RID: 45817
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0;

		// Token: 0x0400B2FA RID: 45818
		private static readonly IntPtr NativeMethodInfoPtr_add_OnDestroyed_Public_add_Void_DestroyedDelegate_0;

		// Token: 0x0400B2FB RID: 45819
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnDestroyed_Public_rem_Void_DestroyedDelegate_0;

		// Token: 0x0400B2FC RID: 45820
		private static readonly IntPtr NativeMethodInfoPtr_get_StackedGadgetIdSet_Public_get_IReadOnlyCollection_1_ActorId_0;

		// Token: 0x0400B2FD RID: 45821
		private static readonly IntPtr NativeMethodInfoPtr_get_IsPrePlaced_Public_get_Boolean_0;

		// Token: 0x0400B2FE RID: 45822
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Boolean_0;

		// Token: 0x0400B2FF RID: 45823
		private static readonly IntPtr NativeMethodInfoPtr_SetupMapMarker_Public_Void_MapDirector_0;

		// Token: 0x0400B300 RID: 45824
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_New_Void_GameObject_0;

		// Token: 0x0400B301 RID: 45825
		private static readonly IntPtr NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0;

		// Token: 0x0400B302 RID: 45826
		private static readonly IntPtr NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0;

		// Token: 0x0400B303 RID: 45827
		private static readonly IntPtr NativeMethodInfoPtr_SetTransform_Public_Void_Transform_0;

		// Token: 0x0400B304 RID: 45828
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_0;

		// Token: 0x0400B305 RID: 45829
		private static readonly IntPtr NativeMethodInfoPtr_AddStackedGadget_Public_Boolean_GadgetModel_0;

		// Token: 0x0400B306 RID: 45830
		private static readonly IntPtr NativeMethodInfoPtr_RemoveStackedGadget_Public_Boolean_ActorId_0;

		// Token: 0x0400B307 RID: 45831
		private static readonly IntPtr NativeMethodInfoPtr_RemoveStackedGadget_Public_Boolean_GadgetModel_0;

		// Token: 0x0400B308 RID: 45832
		private static readonly IntPtr NativeMethodInfoPtr_PushBase_Public_Void_ActorId_Double_Double_Double_Vector3_SceneGroup_Vector3_List_1_Int64_Boolean_0;

		// Token: 0x0400B309 RID: 45833
		private static readonly IntPtr NativeMethodInfoPtr_PullBase_Public_Void_byref_ActorId_byref_Double_byref_Double_byref_Double_byref_Vector3_byref_SceneGroup_byref_Vector3_byref_List_1_Int64_byref_Boolean_0;

		// Token: 0x0400B30A RID: 45834
		private static readonly IntPtr NativeMethodInfoPtr_OnUserDestroyed_Public_Void_0;

		// Token: 0x0400B30B RID: 45835
		private static readonly IntPtr NativeMethodInfoPtr_DestroysLinkedPairOnRemoval_Public_Boolean_0;

		// Token: 0x0400B30C RID: 45836
		private static readonly IntPtr NativeMethodInfoPtr_DestroysOnRemoval_Public_Boolean_0;

		// Token: 0x0400B30D RID: 45837
		private static readonly IntPtr NativeMethodInfoPtr_DestroyGadget_Public_Virtual_New_Void_GameObject_Boolean_0;

		// Token: 0x0400B30E RID: 45838
		private static readonly IntPtr NativeMethodInfoPtr_DestroyAttachedWithPair_Public_Void_GameObject_0;

		// Token: 0x0400B30F RID: 45839
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Map_IMapMarkerDescriptorProvider_GetMapMarkerDescriptor_Private_Virtual_Final_New_IMapMarkerDescriptor_0;

		// Token: 0x0400B310 RID: 45840
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_IsMapMarkerActive_Private_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400B311 RID: 45841
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Map_IMapMarkerSource_get_MapPosition_Private_Virtual_Final_New_get_Vector3_0;

		// Token: 0x0400B312 RID: 45842
		private static readonly IntPtr NativeMethodInfoPtr_AddGameObjectListener_Public_Void_IGameObjectListener_0;

		// Token: 0x0400B313 RID: 45843
		private static readonly IntPtr NativeMethodInfoPtr_RemoveGameObjectListener_Public_Void_IGameObjectListener_0;

		// Token: 0x02001867 RID: 6247
		public class IGameObjectListener : Il2CppObjectBase
		{
			// Token: 0x06019B02 RID: 105218 RVA: 0x000D697A File Offset: 0x000D4B7A
			// Note: this type is marked as 'beforefieldinit'.
			static IGameObjectListener()
			{
				Il2CppClassPointerStore<GadgetModel.IGameObjectListener>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "IGameObjectListener");
				GadgetModel.IGameObjectListener.NativeMethodInfoPtr_OnGadgetGameModelSet_Public_Abstract_Virtual_New_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.IGameObjectListener>.NativeClassPtr, 100697101);
			}

			// Token: 0x06019B03 RID: 105219 RVA: 0x005F9D90 File Offset: 0x005F7F90
			[CallerCount(0)]
			public unsafe virtual void OnGadgetGameModelSet(GameObject gadgetGameObject)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetGameObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.IGameObjectListener.NativeMethodInfoPtr_OnGadgetGameModelSet_Public_Abstract_Virtual_New_Void_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B04 RID: 105220 RVA: 0x000D69A4 File Offset: 0x000D4BA4
			public IGameObjectListener(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010967 RID: 67943
			private static readonly IntPtr NativeMethodInfoPtr_OnGadgetGameModelSet_Public_Abstract_Virtual_New_Void_GameObject_0;
		}

		// Token: 0x02001868 RID: 6248
		public class LinkDestroyer : Il2CppObjectBase
		{
			// Token: 0x06019B05 RID: 105221 RVA: 0x000D69AD File Offset: 0x000D4BAD
			// Note: this type is marked as 'beforefieldinit'.
			static LinkDestroyer()
			{
				Il2CppClassPointerStore<GadgetModel.LinkDestroyer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "LinkDestroyer");
				GadgetModel.LinkDestroyer.NativeMethodInfoPtr_ShouldDestroyPair_Public_Abstract_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.LinkDestroyer>.NativeClassPtr, 100697102);
				GadgetModel.LinkDestroyer.NativeMethodInfoPtr_GetLinkedGadget_Public_Abstract_Virtual_New_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.LinkDestroyer>.NativeClassPtr, 100697103);
			}

			// Token: 0x06019B06 RID: 105222 RVA: 0x005F9DE0 File Offset: 0x005F7FE0
			[CallerCount(0)]
			public unsafe virtual bool ShouldDestroyPair()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.LinkDestroyer.NativeMethodInfoPtr_ShouldDestroyPair_Public_Abstract_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B07 RID: 105223 RVA: 0x005F9E28 File Offset: 0x005F8028
			[CallerCount(0)]
			public unsafe virtual GadgetModel GetLinkedGadget()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.LinkDestroyer.NativeMethodInfoPtr_GetLinkedGadget_Public_Abstract_Virtual_New_GadgetModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GadgetModel>(intPtr3) : null;
			}

			// Token: 0x06019B08 RID: 105224 RVA: 0x000D69EB File Offset: 0x000D4BEB
			public LinkDestroyer(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010968 RID: 67944
			private static readonly IntPtr NativeMethodInfoPtr_ShouldDestroyPair_Public_Abstract_Virtual_New_Boolean_0;

			// Token: 0x04010969 RID: 67945
			private static readonly IntPtr NativeMethodInfoPtr_GetLinkedGadget_Public_Abstract_Virtual_New_GadgetModel_0;
		}

		// Token: 0x02001869 RID: 6249
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019B09 RID: 105225 RVA: 0x000D69F4 File Offset: 0x000D4BF4
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<GadgetModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "Participant");
				GadgetModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.Participant>.NativeClassPtr, 100697104);
				GadgetModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.Participant>.NativeClassPtr, 100697105);
			}

			// Token: 0x06019B0A RID: 105226 RVA: 0x005F9E74 File Offset: 0x005F8074
			[CallerCount(0)]
			public unsafe virtual void InitModel(GadgetModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GadgetModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B0B RID: 105227 RVA: 0x005F9EC4 File Offset: 0x005F80C4
			[CallerCount(0)]
			public unsafe virtual void SetModel(GadgetModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GadgetModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B0C RID: 105228 RVA: 0x000D6A32 File Offset: 0x000D4C32
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0401096A RID: 67946
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_GadgetModel_0;

			// Token: 0x0401096B RID: 67947
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_GadgetModel_0;
		}

		// Token: 0x0200186A RID: 6250
		public class DestructionParticipant : Il2CppObjectBase
		{
			// Token: 0x06019B0D RID: 105229 RVA: 0x000D6A3B File Offset: 0x000D4C3B
			// Note: this type is marked as 'beforefieldinit'.
			static DestructionParticipant()
			{
				Il2CppClassPointerStore<GadgetModel.DestructionParticipant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "DestructionParticipant");
				GadgetModel.DestructionParticipant.NativeMethodInfoPtr_OnUserDestroyed_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.DestructionParticipant>.NativeClassPtr, 100697106);
			}

			// Token: 0x06019B0E RID: 105230 RVA: 0x005F9F14 File Offset: 0x005F8114
			[CallerCount(0)]
			public unsafe virtual void OnUserDestroyed()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GadgetModel.DestructionParticipant.NativeMethodInfoPtr_OnUserDestroyed_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B0F RID: 105231 RVA: 0x000D6A65 File Offset: 0x000D4C65
			public DestructionParticipant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0401096C RID: 67948
			private static readonly IntPtr NativeMethodInfoPtr_OnUserDestroyed_Public_Abstract_Virtual_New_Void_0;
		}

		// Token: 0x0200186B RID: 6251
		public sealed class DestroyedDelegate : MulticastDelegate
		{
			// Token: 0x06019B10 RID: 105232 RVA: 0x005F9F50 File Offset: 0x005F8150
			// Note: this type is marked as 'beforefieldinit'.
			static DestroyedDelegate()
			{
				Il2CppClassPointerStore<GadgetModel.DestroyedDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "DestroyedDelegate");
				GadgetModel.DestroyedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.DestroyedDelegate>.NativeClassPtr, 100697107);
				GadgetModel.DestroyedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.DestroyedDelegate>.NativeClassPtr, 100697108);
				GadgetModel.DestroyedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GadgetModel_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.DestroyedDelegate>.NativeClassPtr, 100697109);
				GadgetModel.DestroyedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.DestroyedDelegate>.NativeClassPtr, 100697110);
			}

			// Token: 0x06019B11 RID: 105233 RVA: 0x005F9FC4 File Offset: 0x005F81C4
			[CallerCount(980)]
			[CachedScanResults(RefRangeStart = 6988, RefRangeEnd = 7968, XrefRangeStart = 6988, XrefRangeEnd = 7968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DestroyedDelegate(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetModel.DestroyedDelegate>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.DestroyedDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B12 RID: 105234 RVA: 0x005FA020 File Offset: 0x005F8220
			[CallerCount(0)]
			public unsafe void Invoke(GadgetModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.DestroyedDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B13 RID: 105235 RVA: 0x005FA064 File Offset: 0x005F8264
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(GadgetModel model, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.DestroyedDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GadgetModel_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06019B14 RID: 105236 RVA: 0x005FA0D8 File Offset: 0x005F82D8
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.DestroyedDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B15 RID: 105237 RVA: 0x000D6A6E File Offset: 0x000D4C6E
			public DestroyedDelegate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06019B16 RID: 105238 RVA: 0x000D6A77 File Offset: 0x000D4C77
			public static implicit operator GadgetModel.DestroyedDelegate(Action<GadgetModel> A_0)
			{
				return DelegateSupport.ConvertDelegate<GadgetModel.DestroyedDelegate>(A_0);
			}

			// Token: 0x06019B17 RID: 105239 RVA: 0x000D6A7F File Offset: 0x000D4C7F
			public static GadgetModel.DestroyedDelegate operator +(GadgetModel.DestroyedDelegate A_0, GadgetModel.DestroyedDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<GadgetModel.DestroyedDelegate>();
			}

			// Token: 0x06019B18 RID: 105240 RVA: 0x000D6A8D File Offset: 0x000D4C8D
			public static GadgetModel.DestroyedDelegate operator -(GadgetModel.DestroyedDelegate A_0, GadgetModel.DestroyedDelegate A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<GadgetModel.DestroyedDelegate>();
				}
				return result;
			}

			// Token: 0x0401096D RID: 67949
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0401096E RID: 67950
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_GadgetModel_0;

			// Token: 0x0401096F RID: 67951
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_GadgetModel_AsyncCallback_Object_0;

			// Token: 0x04010970 RID: 67952
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200186C RID: 6252
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.GadgetModel+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019B19 RID: 105241 RVA: 0x005FA11C File Offset: 0x005F831C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<GadgetModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetModel.__c>.NativeClassPtr);
				GadgetModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel.__c>.NativeClassPtr, "<>9");
				GadgetModel.__c.NativeFieldInfoPtr___9__32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel.__c>.NativeClassPtr, "<>9__32_0");
				GadgetModel.__c.NativeFieldInfoPtr___9__33_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetModel.__c>.NativeClassPtr, "<>9__33_0");
				GadgetModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.__c>.NativeClassPtr, 100697112);
				GadgetModel.__c.NativeMethodInfoPtr__PushBase_b__32_0_Internal_ActorId_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.__c>.NativeClassPtr, 100697113);
				GadgetModel.__c.NativeMethodInfoPtr__PullBase_b__33_0_Internal_Int64_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetModel.__c>.NativeClassPtr, 100697114);
			}

			// Token: 0x06019B1A RID: 105242 RVA: 0x005FA1C0 File Offset: 0x005F83C0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019B1B RID: 105243 RVA: 0x005FA1FC File Offset: 0x005F83FC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ActorId _PushBase_b__32_0(long v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.__c.NativeMethodInfoPtr__PushBase_b__32_0_Internal_ActorId_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B1C RID: 105244 RVA: 0x005FA248 File Offset: 0x005F8448
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe long _PullBase_b__33_0(ActorId v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetModel.__c.NativeMethodInfoPtr__PullBase_b__33_0_Internal_Int64_ActorId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019B1D RID: 105245 RVA: 0x000D6A9E File Offset: 0x000D4C9E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082EE RID: 33518
			// (get) Token: 0x06019B1E RID: 105246 RVA: 0x005FA294 File Offset: 0x005F8494
			// (set) Token: 0x06019B1F RID: 105247 RVA: 0x000D6AA7 File Offset: 0x000D4CA7
			public unsafe static GadgetModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082EF RID: 33519
			// (get) Token: 0x06019B20 RID: 105248 RVA: 0x005FA2BC File Offset: 0x005F84BC
			// (set) Token: 0x06019B21 RID: 105249 RVA: 0x000D6AB9 File Offset: 0x000D4CB9
			public unsafe static Func<long, ActorId> __9__32_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetModel.__c.NativeFieldInfoPtr___9__32_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<long, ActorId>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetModel.__c.NativeFieldInfoPtr___9__32_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082F0 RID: 33520
			// (get) Token: 0x06019B22 RID: 105250 RVA: 0x005FA2E4 File Offset: 0x005F84E4
			// (set) Token: 0x06019B23 RID: 105251 RVA: 0x000D6ACB File Offset: 0x000D4CCB
			public unsafe static Func<ActorId, long> __9__33_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(GadgetModel.__c.NativeFieldInfoPtr___9__33_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ActorId, long>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(GadgetModel.__c.NativeFieldInfoPtr___9__33_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010971 RID: 67953
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010972 RID: 67954
			private static readonly IntPtr NativeFieldInfoPtr___9__32_0;

			// Token: 0x04010973 RID: 67955
			private static readonly IntPtr NativeFieldInfoPtr___9__33_0;

			// Token: 0x04010974 RID: 67956
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010975 RID: 67957
			private static readonly IntPtr NativeMethodInfoPtr__PushBase_b__32_0_Internal_ActorId_Int64_0;

			// Token: 0x04010976 RID: 67958
			private static readonly IntPtr NativeMethodInfoPtr__PullBase_b__33_0_Internal_Int64_ActorId_0;
		}
	}
}
