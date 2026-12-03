using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World.Teleportation
{
	// Token: 0x0200045E RID: 1118
	public class TeleportNetwork : MonoBehaviour
	{
		// Token: 0x060060AA RID: 24746 RVA: 0x00211478 File Offset: 0x0020F678
		// Note: this type is marked as 'beforefieldinit'.
		static TeleportNetwork()
		{
			Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World.Teleportation", "TeleportNetwork");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr);
			TeleportNetwork.NativeFieldInfoPtr__networkDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, "_networkDefinition");
			TeleportNetwork.NativeFieldInfoPtr__nodeIdToTeleporterNodeDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, "_nodeIdToTeleporterNodeDict");
			TeleportNetwork.NativeFieldInfoPtr__sourceNodeIdToTeleporterModelLookup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, "_sourceNodeIdToTeleporterModelLookup");
			TeleportNetwork.NativeFieldInfoPtr__gadgetDefinitionToTeleportersDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, "_gadgetDefinitionToTeleportersDict");
			TeleportNetwork.NativeFieldInfoPtr__wakeUpDestinations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, "_wakeUpDestinations");
			TeleportNetwork.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675752);
			TeleportNetwork.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675753);
			TeleportNetwork.NativeMethodInfoPtr_RegisterTeleporterNode_Public_Void_TeleporterNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675754);
			TeleportNetwork.NativeMethodInfoPtr_DeregisterTeleporterNode_Public_Void_TeleporterNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675755);
			TeleportNetwork.NativeMethodInfoPtr_RegisterWakeUpDestination_Public_Void_WakeUpDestination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675756);
			TeleportNetwork.NativeMethodInfoPtr_DeregisterWakeUpDestination_Public_Void_WakeUpDestination_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675757);
			TeleportNetwork.NativeMethodInfoPtr_TeleportToDestination_Public_Void_TeleportablePlayer_TeleportDestinationDefinition_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675758);
			TeleportNetwork.NativeMethodInfoPtr_Teleport_Public_Void_TeleportablePlayer_TeleporterNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675759);
			TeleportNetwork.NativeMethodInfoPtr_TeleportImpl_Private_Void_TeleportablePlayer_TeleporterModel_TeleporterNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675760);
			TeleportNetwork.NativeMethodInfoPtr_TeleportToDestinationImpl_Private_Void_TeleportablePlayer_String_SceneGroup_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675761);
			TeleportNetwork.NativeMethodInfoPtr_Teleport_ResetPlayer_Public_Void_TeleportablePlayer_LoadStep_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675762);
			TeleportNetwork.NativeMethodInfoPtr_Teleport_Death_Public_Void_TeleportablePlayer_Single_LoadStep_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675763);
			TeleportNetwork.NativeMethodInfoPtr_GetDefaultWakeUpPosition_Public_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675764);
			TeleportNetwork.NativeMethodInfoPtr_CompleteInSceneDeath_Private_Void_TeleportablePlayer_Vector3_Vector3_SceneGroup_Single_LoadStep_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675765);
			TeleportNetwork.NativeMethodInfoPtr_CompleteInSceneTeleport_Public_Void_SceneGroup_Vector3_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675766);
			TeleportNetwork.NativeMethodInfoPtr_GetTeleportersForGadgetDefinition_Public_List_1_TeleporterModel_GadgetDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675767);
			TeleportNetwork.NativeMethodInfoPtr_GetLinkedGadgetTeleporterNode_Public_TeleporterNode_GadgetDefinition_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675768);
			TeleportNetwork.NativeMethodInfoPtr_RegisterGadgetTeleporter_Public_Void_GadgetDefinition_TeleporterModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675769);
			TeleportNetwork.NativeMethodInfoPtr_DeregisterGadgetTeleporter_Public_Void_GadgetDefinition_TeleporterModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675770);
			TeleportNetwork.NativeMethodInfoPtr_GetWakeUpDestination_Private_WakeUpDestinationInfo_RegionMember_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675771);
			TeleportNetwork.NativeMethodInfoPtr_GetDefaultWakeUpDestination_Private_WakeUpDestinationInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675772);
			TeleportNetwork.NativeMethodInfoPtr_GetDestination_Private_TeleporterNodeModel_TeleporterModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675773);
			TeleportNetwork.NativeMethodInfoPtr_CompleteInSceneTeleport_Private_Void_TeleportablePlayer_TeleporterNode_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675774);
			TeleportNetwork.NativeMethodInfoPtr_PickDestination_Protected_Virtual_New_TeleporterNodeModel_TeleporterModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675775);
			TeleportNetwork.NativeMethodInfoPtr_GetGadgetTeleporterNodeId_Public_Static_String_GadgetDefinition_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675776);
			TeleportNetwork.NativeMethodInfoPtr_GetGadgetTeleporterId_Public_Static_String_GadgetDefinition_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675777);
			TeleportNetwork.NativeMethodInfoPtr_OnLinkRegistered_Private_Void_TeleporterModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675778);
			TeleportNetwork.NativeMethodInfoPtr_TryGetTeleporterLocationForNodeSource_Public_Boolean_TeleporterNodeDefinition_byref_Vector3_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675779);
			TeleportNetwork.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, 100675780);
		}

		// Token: 0x060060AB RID: 24747 RVA: 0x00211750 File Offset: 0x0020F950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142314, XrefRangeEnd = 142351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060AC RID: 24748 RVA: 0x00211784 File Offset: 0x0020F984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142351, XrefRangeEnd = 142361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060AD RID: 24749 RVA: 0x002117B8 File Offset: 0x0020F9B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142371, RefRangeEnd = 142372, XrefRangeStart = 142361, XrefRangeEnd = 142371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterTeleporterNode(TeleporterNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_RegisterTeleporterNode_Public_Void_TeleporterNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060AE RID: 24750 RVA: 0x002117FC File Offset: 0x0020F9FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142378, RefRangeEnd = 142379, XrefRangeStart = 142372, XrefRangeEnd = 142378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterTeleporterNode(TeleporterNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_DeregisterTeleporterNode_Public_Void_TeleporterNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060AF RID: 24751 RVA: 0x00211840 File Offset: 0x0020FA40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142394, RefRangeEnd = 142395, XrefRangeStart = 142379, XrefRangeEnd = 142394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterWakeUpDestination(WakeUpDestination destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_RegisterWakeUpDestination_Public_Void_WakeUpDestination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060B0 RID: 24752 RVA: 0x00211884 File Offset: 0x0020FA84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142395, XrefRangeEnd = 142403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterWakeUpDestination(WakeUpDestination destination)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(destination);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_DeregisterWakeUpDestination_Public_Void_WakeUpDestination_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060B1 RID: 24753 RVA: 0x002118C8 File Offset: 0x0020FAC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142405, RefRangeEnd = 142406, XrefRangeStart = 142403, XrefRangeEnd = 142405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TeleportToDestination(TeleportablePlayer player, TeleportDestinationDefinition destination, bool forceSceneTransition = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceSceneTransition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_TeleportToDestination_Public_Void_TeleportablePlayer_TeleportDestinationDefinition_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060B2 RID: 24754 RVA: 0x0021192C File Offset: 0x0020FB2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142406, XrefRangeEnd = 142424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Teleport(TeleportablePlayer player, TeleporterNode source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_Teleport_Public_Void_TeleportablePlayer_TeleporterNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060B3 RID: 24755 RVA: 0x00211980 File Offset: 0x0020FB80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142424, XrefRangeEnd = 142442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TeleportImpl(TeleportablePlayer player, TeleporterModel model, TeleporterNode optionalSource)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(optionalSource);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_TeleportImpl_Private_Void_TeleportablePlayer_TeleporterModel_TeleporterNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060B4 RID: 24756 RVA: 0x002119E8 File Offset: 0x0020FBE8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 142499, RefRangeEnd = 142502, XrefRangeStart = 142442, XrefRangeEnd = 142499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TeleportToDestinationImpl(TeleportablePlayer player, string destinationNodeId, SceneGroup destinationSceneGroup, bool forceSceneTransition, bool isBoatRide = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(destinationNodeId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destinationSceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref forceSceneTransition;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isBoatRide;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_TeleportToDestinationImpl_Private_Void_TeleportablePlayer_String_SceneGroup_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060B5 RID: 24757 RVA: 0x00211A6C File Offset: 0x0020FC6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142523, RefRangeEnd = 142525, XrefRangeStart = 142502, XrefRangeEnd = 142523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Teleport_ResetPlayer(TeleportablePlayer player, SceneLoader.LoadStep onComplete = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onComplete);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_Teleport_ResetPlayer_Public_Void_TeleportablePlayer_LoadStep_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060B6 RID: 24758 RVA: 0x00211AC0 File Offset: 0x0020FCC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142546, RefRangeEnd = 142547, XrefRangeStart = 142525, XrefRangeEnd = 142546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Teleport_Death(TeleportablePlayer player, float minDelayTime, SceneLoader.LoadStep onBeforeLoadingScreenClose = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minDelayTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onBeforeLoadingScreenClose);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_Teleport_Death_Public_Void_TeleportablePlayer_Single_LoadStep_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060B7 RID: 24759 RVA: 0x00211B24 File Offset: 0x0020FD24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142548, RefRangeEnd = 142549, XrefRangeStart = 142547, XrefRangeEnd = 142548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 GetDefaultWakeUpPosition()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_GetDefaultWakeUpPosition_Public_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060060B8 RID: 24760 RVA: 0x00211B60 File Offset: 0x0020FD60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142549, XrefRangeEnd = 142582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteInSceneDeath(TeleportablePlayer player, Vector3 position, Vector3 rotation, SceneGroup sceneGroup, float minDelayTime, SceneLoader.LoadStep onBeforeLoadingScreenClose = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(player);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref minDelayTime;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onBeforeLoadingScreenClose);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_CompleteInSceneDeath_Private_Void_TeleportablePlayer_Vector3_Vector3_SceneGroup_Single_LoadStep_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060B9 RID: 24761 RVA: 0x00211BF4 File Offset: 0x0020FDF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142595, RefRangeEnd = 142596, XrefRangeStart = 142582, XrefRangeEnd = 142595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteInSceneTeleport(SceneGroup sceneGroup, Vector3 position, Vector3 rotation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_CompleteInSceneTeleport_Public_Void_SceneGroup_Vector3_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060BA RID: 24762 RVA: 0x00211C54 File Offset: 0x0020FE54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142599, RefRangeEnd = 142601, XrefRangeStart = 142596, XrefRangeEnd = 142599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<TeleporterModel> GetTeleportersForGadgetDefinition(GadgetDefinition definition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_GetTeleportersForGadgetDefinition_Public_List_1_TeleporterModel_GadgetDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TeleporterModel>>(intPtr3) : null;
		}

		// Token: 0x060060BB RID: 24763 RVA: 0x00211CA4 File Offset: 0x0020FEA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142601, XrefRangeEnd = 142623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleporterNode GetLinkedGadgetTeleporterNode(GadgetDefinition definition, string nodeId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(nodeId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_GetLinkedGadgetTeleporterNode_Public_TeleporterNode_GadgetDefinition_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterNode>(intPtr3) : null;
		}

		// Token: 0x060060BC RID: 24764 RVA: 0x00211D08 File Offset: 0x0020FF08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142645, RefRangeEnd = 142646, XrefRangeStart = 142623, XrefRangeEnd = 142645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterGadgetTeleporter(GadgetDefinition gadgetDefinition, TeleporterModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_RegisterGadgetTeleporter_Public_Void_GadgetDefinition_TeleporterModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060BD RID: 24765 RVA: 0x00211D5C File Offset: 0x0020FF5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142656, RefRangeEnd = 142657, XrefRangeStart = 142646, XrefRangeEnd = 142656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeregisterGadgetTeleporter(GadgetDefinition gadgetDefinition, TeleporterModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_DeregisterGadgetTeleporter_Public_Void_GadgetDefinition_TeleporterModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060BE RID: 24766 RVA: 0x00211DB0 File Offset: 0x0020FFB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142657, XrefRangeEnd = 142662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleportNetwork.WakeUpDestinationInfo GetWakeUpDestination(RegionMember member)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(member);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_GetWakeUpDestination_Private_WakeUpDestinationInfo_RegionMember_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleportNetwork.WakeUpDestinationInfo>(intPtr3) : null;
		}

		// Token: 0x060060BF RID: 24767 RVA: 0x00211E00 File Offset: 0x00210000
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 142668, RefRangeEnd = 142672, XrefRangeStart = 142662, XrefRangeEnd = 142668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleportNetwork.WakeUpDestinationInfo GetDefaultWakeUpDestination()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_GetDefaultWakeUpDestination_Private_WakeUpDestinationInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleportNetwork.WakeUpDestinationInfo>(intPtr3) : null;
		}

		// Token: 0x060060C0 RID: 24768 RVA: 0x00211E40 File Offset: 0x00210040
		[CallerCount(0)]
		public unsafe TeleporterNodeModel GetDestination(TeleporterModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_GetDestination_Private_TeleporterNodeModel_TeleporterModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterNodeModel>(intPtr3) : null;
		}

		// Token: 0x060060C1 RID: 24769 RVA: 0x00211E90 File Offset: 0x00210090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142672, XrefRangeEnd = 142680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CompleteInSceneTeleport(TeleportablePlayer toTeleport, TeleporterNode destination, SceneGroup sceneGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(toTeleport);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(destination);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_CompleteInSceneTeleport_Private_Void_TeleportablePlayer_TeleporterNode_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060C2 RID: 24770 RVA: 0x00211EF8 File Offset: 0x002100F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142680, XrefRangeEnd = 142689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual TeleporterNodeModel PickDestination(TeleporterModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TeleportNetwork.NativeMethodInfoPtr_PickDestination_Protected_Virtual_New_TeleporterNodeModel_TeleporterModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TeleporterNodeModel>(intPtr3) : null;
		}

		// Token: 0x060060C3 RID: 24771 RVA: 0x00211F54 File Offset: 0x00210154
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142694, RefRangeEnd = 142695, XrefRangeStart = 142689, XrefRangeEnd = 142694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetGadgetTeleporterNodeId(GadgetDefinition gadgetDefinition, ActorId actorId)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actorId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_GetGadgetTeleporterNodeId_Public_Static_String_GadgetDefinition_ActorId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060060C4 RID: 24772 RVA: 0x00211FA0 File Offset: 0x002101A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 142700, RefRangeEnd = 142703, XrefRangeStart = 142695, XrefRangeEnd = 142700, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetGadgetTeleporterId(GadgetDefinition gadgetDefinition, ActorId actorId)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gadgetDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref actorId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_GetGadgetTeleporterId_Public_Static_String_GadgetDefinition_ActorId_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060060C5 RID: 24773 RVA: 0x00211FEC File Offset: 0x002101EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 142735, RefRangeEnd = 142738, XrefRangeStart = 142703, XrefRangeEnd = 142735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnLinkRegistered(TeleporterModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_OnLinkRegistered_Private_Void_TeleporterModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060C6 RID: 24774 RVA: 0x00212030 File Offset: 0x00210230
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142746, RefRangeEnd = 142747, XrefRangeStart = 142738, XrefRangeEnd = 142746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetTeleporterLocationForNodeSource(TeleporterNodeDefinition nodeDefinition, out Vector3 position, out Vector3 eulerRotation)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(nodeDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &eulerRotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr_TryGetTeleporterLocationForNodeSource_Public_Boolean_TeleporterNodeDefinition_byref_Vector3_byref_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060060C7 RID: 24775 RVA: 0x0021209C File Offset: 0x0021029C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142747, XrefRangeEnd = 142780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TeleportNetwork() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060060C8 RID: 24776 RVA: 0x00034AFC File Offset: 0x00032CFC
		public TeleportNetwork(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001F14 RID: 7956
		// (get) Token: 0x060060C9 RID: 24777 RVA: 0x002120D8 File Offset: 0x002102D8
		// (set) Token: 0x060060CA RID: 24778 RVA: 0x00034B05 File Offset: 0x00032D05
		public unsafe StaticTeleportNetworkDefinition _networkDefinition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.NativeFieldInfoPtr__networkDefinition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StaticTeleportNetworkDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.NativeFieldInfoPtr__networkDefinition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F15 RID: 7957
		// (get) Token: 0x060060CB RID: 24779 RVA: 0x00212108 File Offset: 0x00210308
		// (set) Token: 0x060060CC RID: 24780 RVA: 0x00034B24 File Offset: 0x00032D24
		public unsafe Dictionary<string, TeleporterNode> _nodeIdToTeleporterNodeDict
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.NativeFieldInfoPtr__nodeIdToTeleporterNodeDict);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TeleporterNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.NativeFieldInfoPtr__nodeIdToTeleporterNodeDict), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F16 RID: 7958
		// (get) Token: 0x060060CD RID: 24781 RVA: 0x00212138 File Offset: 0x00210338
		// (set) Token: 0x060060CE RID: 24782 RVA: 0x00034B43 File Offset: 0x00032D43
		public unsafe Dictionary<string, TeleporterModel> _sourceNodeIdToTeleporterModelLookup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.NativeFieldInfoPtr__sourceNodeIdToTeleporterModelLookup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, TeleporterModel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.NativeFieldInfoPtr__sourceNodeIdToTeleporterModelLookup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F17 RID: 7959
		// (get) Token: 0x060060CF RID: 24783 RVA: 0x00212168 File Offset: 0x00210368
		// (set) Token: 0x060060D0 RID: 24784 RVA: 0x00034B62 File Offset: 0x00032D62
		public unsafe Dictionary<GadgetDefinition, List<TeleporterModel>> _gadgetDefinitionToTeleportersDict
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.NativeFieldInfoPtr__gadgetDefinitionToTeleportersDict);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<GadgetDefinition, List<TeleporterModel>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.NativeFieldInfoPtr__gadgetDefinitionToTeleportersDict), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F18 RID: 7960
		// (get) Token: 0x060060D1 RID: 24785 RVA: 0x00212198 File Offset: 0x00210398
		// (set) Token: 0x060060D2 RID: 24786 RVA: 0x00034B81 File Offset: 0x00032D81
		public unsafe Dictionary<SceneGroup, TeleportNetwork.WakeUpDestinationInfo> _wakeUpDestinations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.NativeFieldInfoPtr__wakeUpDestinations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<SceneGroup, TeleportNetwork.WakeUpDestinationInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.NativeFieldInfoPtr__wakeUpDestinations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04003F1A RID: 16154
		private static readonly IntPtr NativeFieldInfoPtr__networkDefinition;

		// Token: 0x04003F1B RID: 16155
		private static readonly IntPtr NativeFieldInfoPtr__nodeIdToTeleporterNodeDict;

		// Token: 0x04003F1C RID: 16156
		private static readonly IntPtr NativeFieldInfoPtr__sourceNodeIdToTeleporterModelLookup;

		// Token: 0x04003F1D RID: 16157
		private static readonly IntPtr NativeFieldInfoPtr__gadgetDefinitionToTeleportersDict;

		// Token: 0x04003F1E RID: 16158
		private static readonly IntPtr NativeFieldInfoPtr__wakeUpDestinations;

		// Token: 0x04003F1F RID: 16159
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04003F20 RID: 16160
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04003F21 RID: 16161
		private static readonly IntPtr NativeMethodInfoPtr_RegisterTeleporterNode_Public_Void_TeleporterNode_0;

		// Token: 0x04003F22 RID: 16162
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterTeleporterNode_Public_Void_TeleporterNode_0;

		// Token: 0x04003F23 RID: 16163
		private static readonly IntPtr NativeMethodInfoPtr_RegisterWakeUpDestination_Public_Void_WakeUpDestination_0;

		// Token: 0x04003F24 RID: 16164
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterWakeUpDestination_Public_Void_WakeUpDestination_0;

		// Token: 0x04003F25 RID: 16165
		private static readonly IntPtr NativeMethodInfoPtr_TeleportToDestination_Public_Void_TeleportablePlayer_TeleportDestinationDefinition_Boolean_0;

		// Token: 0x04003F26 RID: 16166
		private static readonly IntPtr NativeMethodInfoPtr_Teleport_Public_Void_TeleportablePlayer_TeleporterNode_0;

		// Token: 0x04003F27 RID: 16167
		private static readonly IntPtr NativeMethodInfoPtr_TeleportImpl_Private_Void_TeleportablePlayer_TeleporterModel_TeleporterNode_0;

		// Token: 0x04003F28 RID: 16168
		private static readonly IntPtr NativeMethodInfoPtr_TeleportToDestinationImpl_Private_Void_TeleportablePlayer_String_SceneGroup_Boolean_Boolean_0;

		// Token: 0x04003F29 RID: 16169
		private static readonly IntPtr NativeMethodInfoPtr_Teleport_ResetPlayer_Public_Void_TeleportablePlayer_LoadStep_0;

		// Token: 0x04003F2A RID: 16170
		private static readonly IntPtr NativeMethodInfoPtr_Teleport_Death_Public_Void_TeleportablePlayer_Single_LoadStep_0;

		// Token: 0x04003F2B RID: 16171
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultWakeUpPosition_Public_Vector3_0;

		// Token: 0x04003F2C RID: 16172
		private static readonly IntPtr NativeMethodInfoPtr_CompleteInSceneDeath_Private_Void_TeleportablePlayer_Vector3_Vector3_SceneGroup_Single_LoadStep_0;

		// Token: 0x04003F2D RID: 16173
		private static readonly IntPtr NativeMethodInfoPtr_CompleteInSceneTeleport_Public_Void_SceneGroup_Vector3_Vector3_0;

		// Token: 0x04003F2E RID: 16174
		private static readonly IntPtr NativeMethodInfoPtr_GetTeleportersForGadgetDefinition_Public_List_1_TeleporterModel_GadgetDefinition_0;

		// Token: 0x04003F2F RID: 16175
		private static readonly IntPtr NativeMethodInfoPtr_GetLinkedGadgetTeleporterNode_Public_TeleporterNode_GadgetDefinition_String_0;

		// Token: 0x04003F30 RID: 16176
		private static readonly IntPtr NativeMethodInfoPtr_RegisterGadgetTeleporter_Public_Void_GadgetDefinition_TeleporterModel_0;

		// Token: 0x04003F31 RID: 16177
		private static readonly IntPtr NativeMethodInfoPtr_DeregisterGadgetTeleporter_Public_Void_GadgetDefinition_TeleporterModel_0;

		// Token: 0x04003F32 RID: 16178
		private static readonly IntPtr NativeMethodInfoPtr_GetWakeUpDestination_Private_WakeUpDestinationInfo_RegionMember_0;

		// Token: 0x04003F33 RID: 16179
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultWakeUpDestination_Private_WakeUpDestinationInfo_0;

		// Token: 0x04003F34 RID: 16180
		private static readonly IntPtr NativeMethodInfoPtr_GetDestination_Private_TeleporterNodeModel_TeleporterModel_0;

		// Token: 0x04003F35 RID: 16181
		private static readonly IntPtr NativeMethodInfoPtr_CompleteInSceneTeleport_Private_Void_TeleportablePlayer_TeleporterNode_SceneGroup_0;

		// Token: 0x04003F36 RID: 16182
		private static readonly IntPtr NativeMethodInfoPtr_PickDestination_Protected_Virtual_New_TeleporterNodeModel_TeleporterModel_0;

		// Token: 0x04003F37 RID: 16183
		private static readonly IntPtr NativeMethodInfoPtr_GetGadgetTeleporterNodeId_Public_Static_String_GadgetDefinition_ActorId_0;

		// Token: 0x04003F38 RID: 16184
		private static readonly IntPtr NativeMethodInfoPtr_GetGadgetTeleporterId_Public_Static_String_GadgetDefinition_ActorId_0;

		// Token: 0x04003F39 RID: 16185
		private static readonly IntPtr NativeMethodInfoPtr_OnLinkRegistered_Private_Void_TeleporterModel_0;

		// Token: 0x04003F3A RID: 16186
		private static readonly IntPtr NativeMethodInfoPtr_TryGetTeleporterLocationForNodeSource_Public_Boolean_TeleporterNodeDefinition_byref_Vector3_byref_Vector3_0;

		// Token: 0x04003F3B RID: 16187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001372 RID: 4978
		public class WakeUpDestinationInfo : Il2CppSystem.Object
		{
			// Token: 0x060165B1 RID: 91569 RVA: 0x00558AC0 File Offset: 0x00556CC0
			// Note: this type is marked as 'beforefieldinit'.
			static WakeUpDestinationInfo()
			{
				Il2CppClassPointerStore<TeleportNetwork.WakeUpDestinationInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, "WakeUpDestinationInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleportNetwork.WakeUpDestinationInfo>.NativeClassPtr);
				TeleportNetwork.WakeUpDestinationInfo.NativeFieldInfoPtr__Position_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork.WakeUpDestinationInfo>.NativeClassPtr, "<Position>k__BackingField");
				TeleportNetwork.WakeUpDestinationInfo.NativeFieldInfoPtr__Rotation_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork.WakeUpDestinationInfo>.NativeClassPtr, "<Rotation>k__BackingField");
				TeleportNetwork.WakeUpDestinationInfo.NativeMethodInfoPtr_get_Position_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.WakeUpDestinationInfo>.NativeClassPtr, 100675781);
				TeleportNetwork.WakeUpDestinationInfo.NativeMethodInfoPtr_set_Position_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.WakeUpDestinationInfo>.NativeClassPtr, 100675782);
				TeleportNetwork.WakeUpDestinationInfo.NativeMethodInfoPtr_get_Rotation_Public_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.WakeUpDestinationInfo>.NativeClassPtr, 100675783);
				TeleportNetwork.WakeUpDestinationInfo.NativeMethodInfoPtr_set_Rotation_Public_set_Void_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.WakeUpDestinationInfo>.NativeClassPtr, 100675784);
				TeleportNetwork.WakeUpDestinationInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.WakeUpDestinationInfo>.NativeClassPtr, 100675785);
			}

			// Token: 0x170073F6 RID: 29686
			// (get) Token: 0x060165B2 RID: 91570 RVA: 0x00558B78 File Offset: 0x00556D78
			// (set) Token: 0x060165B3 RID: 91571 RVA: 0x00558BB4 File Offset: 0x00556DB4
			public unsafe Vector3 Position
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.WakeUpDestinationInfo.NativeMethodInfoPtr_get_Position_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.WakeUpDestinationInfo.NativeMethodInfoPtr_set_Position_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x170073F7 RID: 29687
			// (get) Token: 0x060165B4 RID: 91572 RVA: 0x00558BF4 File Offset: 0x00556DF4
			// (set) Token: 0x060165B5 RID: 91573 RVA: 0x00558C30 File Offset: 0x00556E30
			public unsafe Vector3 Rotation
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.WakeUpDestinationInfo.NativeMethodInfoPtr_get_Rotation_Public_get_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(0)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.WakeUpDestinationInfo.NativeMethodInfoPtr_set_Rotation_Public_set_Void_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060165B6 RID: 91574 RVA: 0x00558C70 File Offset: 0x00556E70
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe WakeUpDestinationInfo() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleportNetwork.WakeUpDestinationInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.WakeUpDestinationInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165B7 RID: 91575 RVA: 0x000BDFF3 File Offset: 0x000BC1F3
			public WakeUpDestinationInfo(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073F4 RID: 29684
			// (get) Token: 0x060165B8 RID: 91576 RVA: 0x00558CAC File Offset: 0x00556EAC
			// (set) Token: 0x060165B9 RID: 91577 RVA: 0x000BDFFC File Offset: 0x000BC1FC
			public unsafe Vector3 _Position_k__BackingField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.WakeUpDestinationInfo.NativeFieldInfoPtr__Position_k__BackingField);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.WakeUpDestinationInfo.NativeFieldInfoPtr__Position_k__BackingField)) = value;
				}
			}

			// Token: 0x170073F5 RID: 29685
			// (get) Token: 0x060165BA RID: 91578 RVA: 0x00558CD4 File Offset: 0x00556ED4
			// (set) Token: 0x060165BB RID: 91579 RVA: 0x000BE017 File Offset: 0x000BC217
			public unsafe Vector3 _Rotation_k__BackingField
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.WakeUpDestinationInfo.NativeFieldInfoPtr__Rotation_k__BackingField);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.WakeUpDestinationInfo.NativeFieldInfoPtr__Rotation_k__BackingField)) = value;
				}
			}

			// Token: 0x0400E8AF RID: 59567
			private static readonly IntPtr NativeFieldInfoPtr__Position_k__BackingField;

			// Token: 0x0400E8B0 RID: 59568
			private static readonly IntPtr NativeFieldInfoPtr__Rotation_k__BackingField;

			// Token: 0x0400E8B1 RID: 59569
			private static readonly IntPtr NativeMethodInfoPtr_get_Position_Public_get_Vector3_0;

			// Token: 0x0400E8B2 RID: 59570
			private static readonly IntPtr NativeMethodInfoPtr_set_Position_Public_set_Void_Vector3_0;

			// Token: 0x0400E8B3 RID: 59571
			private static readonly IntPtr NativeMethodInfoPtr_get_Rotation_Public_get_Vector3_0;

			// Token: 0x0400E8B4 RID: 59572
			private static readonly IntPtr NativeMethodInfoPtr_set_Rotation_Public_set_Void_Vector3_0;

			// Token: 0x0400E8B5 RID: 59573
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02001373 RID: 4979
		[ObfuscatedName("MonomiPark.SlimeRancher.World.Teleportation.TeleportNetwork+<>c__DisplayClass15_0")]
		public sealed class __c__DisplayClass15_0 : Il2CppSystem.Object
		{
			// Token: 0x060165BC RID: 91580 RVA: 0x00558CFC File Offset: 0x00556EFC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass15_0()
			{
				Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass15_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, "<>c__DisplayClass15_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass15_0>.NativeClassPtr);
				TeleportNetwork.__c__DisplayClass15_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass15_0>.NativeClassPtr, "<>4__this");
				TeleportNetwork.__c__DisplayClass15_0.NativeFieldInfoPtr_destinationNodeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass15_0>.NativeClassPtr, "destinationNodeId");
				TeleportNetwork.__c__DisplayClass15_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass15_0>.NativeClassPtr, 100675786);
				TeleportNetwork.__c__DisplayClass15_0.NativeMethodInfoPtr__TeleportToDestinationImpl_b__0_Internal_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass15_0>.NativeClassPtr, 100675787);
				TeleportNetwork.__c__DisplayClass15_0.NativeMethodInfoPtr__TeleportToDestinationImpl_b__1_Internal_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass15_0>.NativeClassPtr, 100675788);
				TeleportNetwork.__c__DisplayClass15_0.NativeMethodInfoPtr__TeleportToDestinationImpl_b__2_Internal_Void_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass15_0>.NativeClassPtr, 100675789);
				TeleportNetwork.__c__DisplayClass15_0.NativeMethodInfoPtr__TeleportToDestinationImpl_b__3_Internal_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass15_0>.NativeClassPtr, 100675790);
			}

			// Token: 0x060165BD RID: 91581 RVA: 0x00558DB4 File Offset: 0x00556FB4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass15_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass15_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.__c__DisplayClass15_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165BE RID: 91582 RVA: 0x00558DF0 File Offset: 0x00556FF0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142277, XrefRangeEnd = 142287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3 _TeleportToDestinationImpl_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.__c__DisplayClass15_0.NativeMethodInfoPtr__TeleportToDestinationImpl_b__0_Internal_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060165BF RID: 91583 RVA: 0x00558E2C File Offset: 0x0055702C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142287, XrefRangeEnd = 142297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Vector3 _TeleportToDestinationImpl_b__1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.__c__DisplayClass15_0.NativeMethodInfoPtr__TeleportToDestinationImpl_b__1_Internal_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060165C0 RID: 91584 RVA: 0x00558E68 File Offset: 0x00557068
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142297, XrefRangeEnd = 142302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _TeleportToDestinationImpl_b__2(Action<SceneLoadErrorData> onFail)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onFail);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.__c__DisplayClass15_0.NativeMethodInfoPtr__TeleportToDestinationImpl_b__2_Internal_Void_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165C1 RID: 91585 RVA: 0x00558EAC File Offset: 0x005570AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142302, XrefRangeEnd = 142307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _TeleportToDestinationImpl_b__3(SceneGroup sceneGroup, Action<SceneLoadErrorData> onFail)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onFail);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.__c__DisplayClass15_0.NativeMethodInfoPtr__TeleportToDestinationImpl_b__3_Internal_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165C2 RID: 91586 RVA: 0x000BE032 File Offset: 0x000BC232
			public __c__DisplayClass15_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073F8 RID: 29688
			// (get) Token: 0x060165C3 RID: 91587 RVA: 0x00558F00 File Offset: 0x00557100
			// (set) Token: 0x060165C4 RID: 91588 RVA: 0x000BE03B File Offset: 0x000BC23B
			public unsafe TeleportNetwork __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass15_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleportNetwork>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass15_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073F9 RID: 29689
			// (get) Token: 0x060165C5 RID: 91589 RVA: 0x00558F30 File Offset: 0x00557130
			// (set) Token: 0x060165C6 RID: 91590 RVA: 0x000BE05A File Offset: 0x000BC25A
			public unsafe string destinationNodeId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass15_0.NativeFieldInfoPtr_destinationNodeId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass15_0.NativeFieldInfoPtr_destinationNodeId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400E8B6 RID: 59574
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400E8B7 RID: 59575
			private static readonly IntPtr NativeFieldInfoPtr_destinationNodeId;

			// Token: 0x0400E8B8 RID: 59576
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E8B9 RID: 59577
			private static readonly IntPtr NativeMethodInfoPtr__TeleportToDestinationImpl_b__0_Internal_Vector3_0;

			// Token: 0x0400E8BA RID: 59578
			private static readonly IntPtr NativeMethodInfoPtr__TeleportToDestinationImpl_b__1_Internal_Vector3_0;

			// Token: 0x0400E8BB RID: 59579
			private static readonly IntPtr NativeMethodInfoPtr__TeleportToDestinationImpl_b__2_Internal_Void_Action_1_SceneLoadErrorData_0;

			// Token: 0x0400E8BC RID: 59580
			private static readonly IntPtr NativeMethodInfoPtr__TeleportToDestinationImpl_b__3_Internal_Void_SceneGroup_Action_1_SceneLoadErrorData_0;
		}

		// Token: 0x02001374 RID: 4980
		[ObfuscatedName("MonomiPark.SlimeRancher.World.Teleportation.TeleportNetwork+<>c__DisplayClass19_0")]
		public sealed class __c__DisplayClass19_0 : Il2CppSystem.Object
		{
			// Token: 0x060165C7 RID: 91591 RVA: 0x00558F58 File Offset: 0x00557158
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass19_0()
			{
				Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, "<>c__DisplayClass19_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr);
				TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_player = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr, "player");
				TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr, "position");
				TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_sceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr, "sceneGroup");
				TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_rotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr, "rotation");
				TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_onBeforeLoadingScreenClose = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr, "onBeforeLoadingScreenClose");
				TeleportNetwork.__c__DisplayClass19_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr, 100675791);
				TeleportNetwork.__c__DisplayClass19_0.NativeMethodInfoPtr__CompleteInSceneDeath_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr, 100675792);
				TeleportNetwork.__c__DisplayClass19_0.NativeMethodInfoPtr__CompleteInSceneDeath_b__1_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr, 100675793);
			}

			// Token: 0x060165C8 RID: 91592 RVA: 0x00559024 File Offset: 0x00557224
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass19_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass19_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.__c__DisplayClass19_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165C9 RID: 91593 RVA: 0x00559060 File Offset: 0x00557260
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142307, XrefRangeEnd = 142311, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _CompleteInSceneDeath_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.__c__DisplayClass19_0.NativeMethodInfoPtr__CompleteInSceneDeath_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165CA RID: 91594 RVA: 0x00559094 File Offset: 0x00557294
			[CallerCount(0)]
			public unsafe void _CompleteInSceneDeath_b__1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.__c__DisplayClass19_0.NativeMethodInfoPtr__CompleteInSceneDeath_b__1_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165CB RID: 91595 RVA: 0x000BE079 File Offset: 0x000BC279
			public __c__DisplayClass19_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073FA RID: 29690
			// (get) Token: 0x060165CC RID: 91596 RVA: 0x005590C8 File Offset: 0x005572C8
			// (set) Token: 0x060165CD RID: 91597 RVA: 0x000BE082 File Offset: 0x000BC282
			public unsafe TeleportablePlayer player
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_player);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TeleportablePlayer>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_player), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073FB RID: 29691
			// (get) Token: 0x060165CE RID: 91598 RVA: 0x005590F8 File Offset: 0x005572F8
			// (set) Token: 0x060165CF RID: 91599 RVA: 0x000BE0A1 File Offset: 0x000BC2A1
			public unsafe Vector3 position
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_position);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_position)) = value;
				}
			}

			// Token: 0x170073FC RID: 29692
			// (get) Token: 0x060165D0 RID: 91600 RVA: 0x00559120 File Offset: 0x00557320
			// (set) Token: 0x060165D1 RID: 91601 RVA: 0x000BE0BC File Offset: 0x000BC2BC
			public unsafe SceneGroup sceneGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_sceneGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_sceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073FD RID: 29693
			// (get) Token: 0x060165D2 RID: 91602 RVA: 0x00559150 File Offset: 0x00557350
			// (set) Token: 0x060165D3 RID: 91603 RVA: 0x000BE0DB File Offset: 0x000BC2DB
			public unsafe Vector3 rotation
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_rotation);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_rotation)) = value;
				}
			}

			// Token: 0x170073FE RID: 29694
			// (get) Token: 0x060165D4 RID: 91604 RVA: 0x00559178 File Offset: 0x00557378
			// (set) Token: 0x060165D5 RID: 91605 RVA: 0x000BE0F6 File Offset: 0x000BC2F6
			public unsafe SceneLoader.LoadStep onBeforeLoadingScreenClose
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_onBeforeLoadingScreenClose);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneLoader.LoadStep>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass19_0.NativeFieldInfoPtr_onBeforeLoadingScreenClose), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E8BD RID: 59581
			private static readonly IntPtr NativeFieldInfoPtr_player;

			// Token: 0x0400E8BE RID: 59582
			private static readonly IntPtr NativeFieldInfoPtr_position;

			// Token: 0x0400E8BF RID: 59583
			private static readonly IntPtr NativeFieldInfoPtr_sceneGroup;

			// Token: 0x0400E8C0 RID: 59584
			private static readonly IntPtr NativeFieldInfoPtr_rotation;

			// Token: 0x0400E8C1 RID: 59585
			private static readonly IntPtr NativeFieldInfoPtr_onBeforeLoadingScreenClose;

			// Token: 0x0400E8C2 RID: 59586
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E8C3 RID: 59587
			private static readonly IntPtr NativeMethodInfoPtr__CompleteInSceneDeath_b__0_Internal_Void_0;

			// Token: 0x0400E8C4 RID: 59588
			private static readonly IntPtr NativeMethodInfoPtr__CompleteInSceneDeath_b__1_Internal_Void_0;
		}

		// Token: 0x02001375 RID: 4981
		[ObfuscatedName("MonomiPark.SlimeRancher.World.Teleportation.TeleportNetwork+<>c__DisplayClass22_0")]
		public sealed class __c__DisplayClass22_0 : Il2CppSystem.Object
		{
			// Token: 0x060165D6 RID: 91606 RVA: 0x005591A8 File Offset: 0x005573A8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass22_0()
			{
				Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass22_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TeleportNetwork>.NativeClassPtr, "<>c__DisplayClass22_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass22_0>.NativeClassPtr);
				TeleportNetwork.__c__DisplayClass22_0.NativeFieldInfoPtr_nodeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass22_0>.NativeClassPtr, "nodeId");
				TeleportNetwork.__c__DisplayClass22_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass22_0>.NativeClassPtr, 100675794);
				TeleportNetwork.__c__DisplayClass22_0.NativeMethodInfoPtr__GetLinkedGadgetTeleporterNode_b__0_Internal_Boolean_TeleporterModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass22_0>.NativeClassPtr, 100675795);
			}

			// Token: 0x060165D7 RID: 91607 RVA: 0x00559210 File Offset: 0x00557410
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass22_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TeleportNetwork.__c__DisplayClass22_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.__c__DisplayClass22_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165D8 RID: 91608 RVA: 0x0055924C File Offset: 0x0055744C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142311, XrefRangeEnd = 142314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetLinkedGadgetTeleporterNode_b__0(TeleporterModel teleporterModel)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(teleporterModel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TeleportNetwork.__c__DisplayClass22_0.NativeMethodInfoPtr__GetLinkedGadgetTeleporterNode_b__0_Internal_Boolean_TeleporterModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060165D9 RID: 91609 RVA: 0x000BE115 File Offset: 0x000BC315
			public __c__DisplayClass22_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073FF RID: 29695
			// (get) Token: 0x060165DA RID: 91610 RVA: 0x0055929C File Offset: 0x0055749C
			// (set) Token: 0x060165DB RID: 91611 RVA: 0x000BE11E File Offset: 0x000BC31E
			public unsafe string nodeId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass22_0.NativeFieldInfoPtr_nodeId);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TeleportNetwork.__c__DisplayClass22_0.NativeFieldInfoPtr_nodeId), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400E8C5 RID: 59589
			private static readonly IntPtr NativeFieldInfoPtr_nodeId;

			// Token: 0x0400E8C6 RID: 59590
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400E8C7 RID: 59591
			private static readonly IntPtr NativeMethodInfoPtr__GetLinkedGadgetTeleporterNode_b__0_Internal_Boolean_TeleporterModel_0;
		}
	}
}
