using System;
using Il2CppDG.Tweening.Core;
using Il2CppDG.Tweening.Plugins.Options;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.Modifiables;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.Audio;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppMonomiPark.UnitPropertySystem;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000241 RID: 577
	public class ResourceNode : RegisteredBehaviourType<ResourceNode>
	{
		// Token: 0x06003622 RID: 13858 RVA: 0x00186168 File Offset: 0x00184368
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceNode()
		{
			Il2CppClassPointerStore<ResourceNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ResourceNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr);
			ResourceNode.NativeFieldInfoPtr__harvestFx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_harvestFx");
			ResourceNode.NativeFieldInfoPtr__harvestFXOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_harvestFXOffset");
			ResourceNode.NativeFieldInfoPtr__timeToHarvest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_timeToHarvest");
			ResourceNode.NativeFieldInfoPtr__wiggleAmplitude = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_wiggleAmplitude");
			ResourceNode.NativeFieldInfoPtr__readyMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_readyMesh");
			ResourceNode.NativeFieldInfoPtr__emptyMesh = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_emptyMesh");
			ResourceNode.NativeFieldInfoPtr__despawnFx = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_despawnFx");
			ResourceNode.NativeFieldInfoPtr__resourceSpawnPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_resourceSpawnPoint");
			ResourceNode.NativeFieldInfoPtr__resourceSpawnRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_resourceSpawnRadius");
			ResourceNode.NativeFieldInfoPtr__resourceSpawnDelaySeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_resourceSpawnDelaySeconds");
			ResourceNode.NativeFieldInfoPtr__audioPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_audioPlayer");
			ResourceNode.NativeFieldInfoPtr_OnReadyAudioClipDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "OnReadyAudioClipDef");
			ResourceNode.NativeFieldInfoPtr_OnHarvestingAudioClipDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "OnHarvestingAudioClipDef");
			ResourceNode.NativeFieldInfoPtr_OnEmptyAudioClipDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "OnEmptyAudioClipDef");
			ResourceNode.NativeFieldInfoPtr__breakMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_breakMode");
			ResourceNode.NativeFieldInfoPtr__isHarvestableProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_isHarvestableProperty");
			ResourceNode.NativeFieldInfoPtr__isHarvestable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_isHarvestable");
			ResourceNode.NativeFieldInfoPtr__harvestAtTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_harvestAtTime");
			ResourceNode.NativeFieldInfoPtr__region = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_region");
			ResourceNode.NativeFieldInfoPtr__vacuumable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_vacuumable");
			ResourceNode.NativeFieldInfoPtr__defaultPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_defaultPosition");
			ResourceNode.NativeFieldInfoPtr__animator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_animator");
			ResourceNode.NativeFieldInfoPtr__debugHighlight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_debugHighlight");
			ResourceNode.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_model");
			ResourceNode.NativeFieldInfoPtr__despawnTween = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "_despawnTween");
			ResourceNode.NativeMethodInfoPtr_get_IsHarvestable_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669294);
			ResourceNode.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669295);
			ResourceNode.NativeMethodInfoPtr_Start_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669296);
			ResourceNode.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ResourceNodeSpawnerModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669297);
			ResourceNode.NativeMethodInfoPtr_GetResources_Public_List_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669298);
			ResourceNode.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669299);
			ResourceNode.NativeMethodInfoPtr_InitProperties_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669300);
			ResourceNode.NativeMethodInfoPtr_SpawnResources_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669301);
			ResourceNode.NativeMethodInfoPtr_SpawnSingleResource_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669302);
			ResourceNode.NativeMethodInfoPtr_SpawnResourcesAsync_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669303);
			ResourceNode.NativeMethodInfoPtr_SetStateEmpty_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669304);
			ResourceNode.NativeMethodInfoPtr_SetStateHarvesting_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669305);
			ResourceNode.NativeMethodInfoPtr_SetStateReady_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669306);
			ResourceNode.NativeMethodInfoPtr_UpdateInstance_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669307);
			ResourceNode.NativeMethodInfoPtr_UpdateForState_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669308);
			ResourceNode.NativeMethodInfoPtr_Despawn_Public_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669309);
			ResourceNode.NativeMethodInfoPtr_ParentDestroyed_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669310);
			ResourceNode.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669311);
			ResourceNode.NativeMethodInfoPtr_SendResourceNodeHarvestedEvent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669312);
			ResourceNode.NativeMethodInfoPtr_ResetStaticState_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669313);
			ResourceNode.NativeMethodInfoPtr_get_UpdateFunctions_Protected_Virtual_get_RegisteredUpdateFunctions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669314);
			ResourceNode.NativeMethodInfoPtr_GetUpdateAllAction_Protected_Virtual_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669315);
			ResourceNode.NativeMethodInfoPtr_UpdateAllInstances_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669316);
			ResourceNode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669317);
			ResourceNode.NativeMethodInfoPtr__InitProperties_b__33_0_Private_Void_ModifiableFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, 100669318);
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x06003623 RID: 13859 RVA: 0x00186580 File Offset: 0x00184780
		public unsafe bool IsHarvestable
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 91107, RefRangeEnd = 91108, XrefRangeStart = 91103, XrefRangeEnd = 91107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_get_IsHarvestable_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x001865BC File Offset: 0x001847BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91108, XrefRangeEnd = 91131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x001865F0 File Offset: 0x001847F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91131, XrefRangeEnd = 91132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_Start_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x00186624 File Offset: 0x00184824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91132, XrefRangeEnd = 91137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(ResourceNodeSpawnerModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ResourceNodeSpawnerModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x00186668 File Offset: 0x00184868
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 91137, RefRangeEnd = 91139, XrefRangeStart = 91137, XrefRangeEnd = 91137, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe List<IdentifiableType> GetResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_GetResources_Public_List_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<IdentifiableType>>(intPtr3) : null;
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x001866A8 File Offset: 0x001848A8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 91140, RefRangeEnd = 91143, XrefRangeStart = 91139, XrefRangeEnd = 91140, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_IsEmpty_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x001866E4 File Offset: 0x001848E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 91154, RefRangeEnd = 91156, XrefRangeStart = 91143, XrefRangeEnd = 91154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitProperties()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_InitProperties_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x00186718 File Offset: 0x00184918
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91156, XrefRangeEnd = 91167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnResources()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_SpawnResources_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x0018674C File Offset: 0x0018494C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 91184, RefRangeEnd = 91185, XrefRangeStart = 91167, XrefRangeEnd = 91184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnSingleResource()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_SpawnSingleResource_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x00186780 File Offset: 0x00184980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91185, XrefRangeEnd = 91190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator SpawnResourcesAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_SpawnResourcesAsync_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x001867C0 File Offset: 0x001849C0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 91222, RefRangeEnd = 91227, XrefRangeStart = 91190, XrefRangeEnd = 91222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateEmpty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_SetStateEmpty_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x001867F4 File Offset: 0x001849F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91227, XrefRangeEnd = 91245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateHarvesting()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_SetStateHarvesting_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x00186828 File Offset: 0x00184A28
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 91279, RefRangeEnd = 91281, XrefRangeStart = 91245, XrefRangeEnd = 91279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStateReady()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_SetStateReady_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x0018685C File Offset: 0x00184A5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91281, XrefRangeEnd = 91283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateInstance()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_UpdateInstance_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x00186890 File Offset: 0x00184A90
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 91305, RefRangeEnd = 91307, XrefRangeStart = 91283, XrefRangeEnd = 91305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateForState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_UpdateForState_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x001868C4 File Offset: 0x00184AC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91307, XrefRangeEnd = 91336, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Despawn(Action onDespawnComplete)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(onDespawnComplete);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_Despawn_Public_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x00186908 File Offset: 0x00184B08
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ParentDestroyed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_ParentDestroyed_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x0018693C File Offset: 0x00184B3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91336, XrefRangeEnd = 91340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceNode.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003635 RID: 13877 RVA: 0x00186978 File Offset: 0x00184B78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 91359, RefRangeEnd = 91361, XrefRangeStart = 91340, XrefRangeEnd = 91359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendResourceNodeHarvestedEvent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_SendResourceNodeHarvestedEvent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003636 RID: 13878 RVA: 0x001869AC File Offset: 0x00184BAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91361, XrefRangeEnd = 91364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResetStaticState()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_ResetStaticState_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x06003637 RID: 13879 RVA: 0x001869D4 File Offset: 0x00184BD4
		public unsafe override RegisteredUpdateFunctions UpdateFunctions
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceNode.NativeMethodInfoPtr_get_UpdateFunctions_Protected_Virtual_get_RegisteredUpdateFunctions_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003638 RID: 13880 RVA: 0x00186A1C File Offset: 0x00184C1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91364, XrefRangeEnd = 91375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Action GetUpdateAllAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ResourceNode.NativeMethodInfoPtr_GetUpdateAllAction_Protected_Virtual_Action_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
		}

		// Token: 0x06003639 RID: 13881 RVA: 0x00186A68 File Offset: 0x00184C68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91375, XrefRangeEnd = 91382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateAllInstances()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr_UpdateAllInstances_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600363A RID: 13882 RVA: 0x00186A90 File Offset: 0x00184C90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91382, XrefRangeEnd = 91390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceNode() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600363B RID: 13883 RVA: 0x00186ACC File Offset: 0x00184CCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91390, XrefRangeEnd = 91393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _InitProperties_b__33_0(ModifiableFloat property)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.NativeMethodInfoPtr__InitProperties_b__33_0_Private_Void_ModifiableFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600363C RID: 13884 RVA: 0x0001EEC8 File Offset: 0x0001D0C8
		public ResourceNode(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x0600363D RID: 13885 RVA: 0x00186B10 File Offset: 0x00184D10
		// (set) Token: 0x0600363E RID: 13886 RVA: 0x0001EED1 File Offset: 0x0001D0D1
		public unsafe GameObject _harvestFx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__harvestFx);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__harvestFx), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x0600363F RID: 13887 RVA: 0x00186B40 File Offset: 0x00184D40
		// (set) Token: 0x06003640 RID: 13888 RVA: 0x0001EEF0 File Offset: 0x0001D0F0
		public unsafe Vector3 _harvestFXOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__harvestFXOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__harvestFXOffset)) = value;
			}
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06003641 RID: 13889 RVA: 0x00186B68 File Offset: 0x00184D68
		// (set) Token: 0x06003642 RID: 13890 RVA: 0x0001EF0B File Offset: 0x0001D10B
		public unsafe float _timeToHarvest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__timeToHarvest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__timeToHarvest)) = value;
			}
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06003643 RID: 13891 RVA: 0x00186B90 File Offset: 0x00184D90
		// (set) Token: 0x06003644 RID: 13892 RVA: 0x0001EF26 File Offset: 0x0001D126
		public unsafe float _wiggleAmplitude
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__wiggleAmplitude);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__wiggleAmplitude)) = value;
			}
		}

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x06003645 RID: 13893 RVA: 0x00186BB8 File Offset: 0x00184DB8
		// (set) Token: 0x06003646 RID: 13894 RVA: 0x0001EF41 File Offset: 0x0001D141
		public unsafe GameObject _readyMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__readyMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__readyMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x06003647 RID: 13895 RVA: 0x00186BE8 File Offset: 0x00184DE8
		// (set) Token: 0x06003648 RID: 13896 RVA: 0x0001EF60 File Offset: 0x0001D160
		public unsafe GameObject _emptyMesh
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__emptyMesh);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__emptyMesh), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011AA RID: 4522
		// (get) Token: 0x06003649 RID: 13897 RVA: 0x00186C18 File Offset: 0x00184E18
		// (set) Token: 0x0600364A RID: 13898 RVA: 0x0001EF7F File Offset: 0x0001D17F
		public unsafe GameObject _despawnFx
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__despawnFx);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__despawnFx), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x0600364B RID: 13899 RVA: 0x00186C48 File Offset: 0x00184E48
		// (set) Token: 0x0600364C RID: 13900 RVA: 0x0001EF9E File Offset: 0x0001D19E
		public unsafe Transform _resourceSpawnPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__resourceSpawnPoint);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__resourceSpawnPoint), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x0600364D RID: 13901 RVA: 0x00186C78 File Offset: 0x00184E78
		// (set) Token: 0x0600364E RID: 13902 RVA: 0x0001EFBD File Offset: 0x0001D1BD
		public unsafe float _resourceSpawnRadius
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__resourceSpawnRadius);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__resourceSpawnRadius)) = value;
			}
		}

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x0600364F RID: 13903 RVA: 0x00186CA0 File Offset: 0x00184EA0
		// (set) Token: 0x06003650 RID: 13904 RVA: 0x0001EFD8 File Offset: 0x0001D1D8
		public unsafe float _resourceSpawnDelaySeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__resourceSpawnDelaySeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__resourceSpawnDelaySeconds)) = value;
			}
		}

		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x06003651 RID: 13905 RVA: 0x00186CC8 File Offset: 0x00184EC8
		// (set) Token: 0x06003652 RID: 13906 RVA: 0x0001EFF3 File Offset: 0x0001D1F3
		public unsafe IAudioPlayer _audioPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__audioPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IAudioPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__audioPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011AF RID: 4527
		// (get) Token: 0x06003653 RID: 13907 RVA: 0x00186CF8 File Offset: 0x00184EF8
		// (set) Token: 0x06003654 RID: 13908 RVA: 0x0001F012 File Offset: 0x0001D212
		public unsafe AudioClipDefinition OnReadyAudioClipDef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr_OnReadyAudioClipDef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClipDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr_OnReadyAudioClipDef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06003655 RID: 13909 RVA: 0x00186D28 File Offset: 0x00184F28
		// (set) Token: 0x06003656 RID: 13910 RVA: 0x0001F031 File Offset: 0x0001D231
		public unsafe AudioClipDefinition OnHarvestingAudioClipDef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr_OnHarvestingAudioClipDef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClipDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr_OnHarvestingAudioClipDef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x06003657 RID: 13911 RVA: 0x00186D58 File Offset: 0x00184F58
		// (set) Token: 0x06003658 RID: 13912 RVA: 0x0001F050 File Offset: 0x0001D250
		public unsafe AudioClipDefinition OnEmptyAudioClipDef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr_OnEmptyAudioClipDef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AudioClipDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr_OnEmptyAudioClipDef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x06003659 RID: 13913 RVA: 0x00186D88 File Offset: 0x00184F88
		// (set) Token: 0x0600365A RID: 13914 RVA: 0x0001F06F File Offset: 0x0001D26F
		public unsafe bool _breakMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__breakMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__breakMode)) = value;
			}
		}

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x0600365B RID: 13915 RVA: 0x00186DB0 File Offset: 0x00184FB0
		// (set) Token: 0x0600365C RID: 13916 RVA: 0x0001F08A File Offset: 0x0001D28A
		public unsafe PropertyDefinition _isHarvestableProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__isHarvestableProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__isHarvestableProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x0600365D RID: 13917 RVA: 0x00186DE0 File Offset: 0x00184FE0
		// (set) Token: 0x0600365E RID: 13918 RVA: 0x0001F0A9 File Offset: 0x0001D2A9
		public unsafe NullableBoolProperty _isHarvestable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__isHarvestable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NullableBoolProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__isHarvestable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x0600365F RID: 13919 RVA: 0x00186E10 File Offset: 0x00185010
		// (set) Token: 0x06003660 RID: 13920 RVA: 0x0001F0C8 File Offset: 0x0001D2C8
		public unsafe double _harvestAtTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__harvestAtTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__harvestAtTime)) = value;
			}
		}

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x06003661 RID: 13921 RVA: 0x00186E38 File Offset: 0x00185038
		// (set) Token: 0x06003662 RID: 13922 RVA: 0x0001F0E3 File Offset: 0x0001D2E3
		public unsafe Region _region
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__region);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Region>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__region), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06003663 RID: 13923 RVA: 0x00186E68 File Offset: 0x00185068
		// (set) Token: 0x06003664 RID: 13924 RVA: 0x0001F102 File Offset: 0x0001D302
		public unsafe Vacuumable _vacuumable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__vacuumable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vacuumable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__vacuumable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x06003665 RID: 13925 RVA: 0x00186E98 File Offset: 0x00185098
		// (set) Token: 0x06003666 RID: 13926 RVA: 0x0001F121 File Offset: 0x0001D321
		public unsafe Vector3 _defaultPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__defaultPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__defaultPosition)) = value;
			}
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06003667 RID: 13927 RVA: 0x00186EC0 File Offset: 0x001850C0
		// (set) Token: 0x06003668 RID: 13928 RVA: 0x0001F13C File Offset: 0x0001D33C
		public unsafe Animator _animator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__animator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__animator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x06003669 RID: 13929 RVA: 0x00186EF0 File Offset: 0x001850F0
		// (set) Token: 0x0600366A RID: 13930 RVA: 0x0001F15B File Offset: 0x0001D35B
		public unsafe bool _debugHighlight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__debugHighlight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__debugHighlight)) = value;
			}
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x0600366B RID: 13931 RVA: 0x00186F18 File Offset: 0x00185118
		// (set) Token: 0x0600366C RID: 13932 RVA: 0x0001F176 File Offset: 0x0001D376
		public unsafe ResourceNodeSpawnerModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNodeSpawnerModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x0600366D RID: 13933 RVA: 0x00186F48 File Offset: 0x00185148
		// (set) Token: 0x0600366E RID: 13934 RVA: 0x0001F195 File Offset: 0x0001D395
		public unsafe TweenerCore<Vector3, Vector3, VectorOptions> _despawnTween
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__despawnTween);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TweenerCore<Vector3, Vector3, VectorOptions>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.NativeFieldInfoPtr__despawnTween), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040021ED RID: 8685
		private static readonly IntPtr NativeFieldInfoPtr__harvestFx;

		// Token: 0x040021EE RID: 8686
		private static readonly IntPtr NativeFieldInfoPtr__harvestFXOffset;

		// Token: 0x040021EF RID: 8687
		private static readonly IntPtr NativeFieldInfoPtr__timeToHarvest;

		// Token: 0x040021F0 RID: 8688
		private static readonly IntPtr NativeFieldInfoPtr__wiggleAmplitude;

		// Token: 0x040021F1 RID: 8689
		private static readonly IntPtr NativeFieldInfoPtr__readyMesh;

		// Token: 0x040021F2 RID: 8690
		private static readonly IntPtr NativeFieldInfoPtr__emptyMesh;

		// Token: 0x040021F3 RID: 8691
		private static readonly IntPtr NativeFieldInfoPtr__despawnFx;

		// Token: 0x040021F4 RID: 8692
		private static readonly IntPtr NativeFieldInfoPtr__resourceSpawnPoint;

		// Token: 0x040021F5 RID: 8693
		private static readonly IntPtr NativeFieldInfoPtr__resourceSpawnRadius;

		// Token: 0x040021F6 RID: 8694
		private static readonly IntPtr NativeFieldInfoPtr__resourceSpawnDelaySeconds;

		// Token: 0x040021F7 RID: 8695
		private static readonly IntPtr NativeFieldInfoPtr__audioPlayer;

		// Token: 0x040021F8 RID: 8696
		private static readonly IntPtr NativeFieldInfoPtr_OnReadyAudioClipDef;

		// Token: 0x040021F9 RID: 8697
		private static readonly IntPtr NativeFieldInfoPtr_OnHarvestingAudioClipDef;

		// Token: 0x040021FA RID: 8698
		private static readonly IntPtr NativeFieldInfoPtr_OnEmptyAudioClipDef;

		// Token: 0x040021FB RID: 8699
		private static readonly IntPtr NativeFieldInfoPtr__breakMode;

		// Token: 0x040021FC RID: 8700
		private static readonly IntPtr NativeFieldInfoPtr__isHarvestableProperty;

		// Token: 0x040021FD RID: 8701
		private static readonly IntPtr NativeFieldInfoPtr__isHarvestable;

		// Token: 0x040021FE RID: 8702
		private static readonly IntPtr NativeFieldInfoPtr__harvestAtTime;

		// Token: 0x040021FF RID: 8703
		private static readonly IntPtr NativeFieldInfoPtr__region;

		// Token: 0x04002200 RID: 8704
		private static readonly IntPtr NativeFieldInfoPtr__vacuumable;

		// Token: 0x04002201 RID: 8705
		private static readonly IntPtr NativeFieldInfoPtr__defaultPosition;

		// Token: 0x04002202 RID: 8706
		private static readonly IntPtr NativeFieldInfoPtr__animator;

		// Token: 0x04002203 RID: 8707
		private static readonly IntPtr NativeFieldInfoPtr__debugHighlight;

		// Token: 0x04002204 RID: 8708
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04002205 RID: 8709
		private static readonly IntPtr NativeFieldInfoPtr__despawnTween;

		// Token: 0x04002206 RID: 8710
		private static readonly IntPtr NativeMethodInfoPtr_get_IsHarvestable_Public_get_Boolean_0;

		// Token: 0x04002207 RID: 8711
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04002208 RID: 8712
		private static readonly IntPtr NativeMethodInfoPtr_Start_Public_Void_0;

		// Token: 0x04002209 RID: 8713
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ResourceNodeSpawnerModel_0;

		// Token: 0x0400220A RID: 8714
		private static readonly IntPtr NativeMethodInfoPtr_GetResources_Public_List_1_IdentifiableType_0;

		// Token: 0x0400220B RID: 8715
		private static readonly IntPtr NativeMethodInfoPtr_IsEmpty_Public_Boolean_0;

		// Token: 0x0400220C RID: 8716
		private static readonly IntPtr NativeMethodInfoPtr_InitProperties_Private_Void_0;

		// Token: 0x0400220D RID: 8717
		private static readonly IntPtr NativeMethodInfoPtr_SpawnResources_Public_Void_0;

		// Token: 0x0400220E RID: 8718
		private static readonly IntPtr NativeMethodInfoPtr_SpawnSingleResource_Public_Void_0;

		// Token: 0x0400220F RID: 8719
		private static readonly IntPtr NativeMethodInfoPtr_SpawnResourcesAsync_Private_IEnumerator_0;

		// Token: 0x04002210 RID: 8720
		private static readonly IntPtr NativeMethodInfoPtr_SetStateEmpty_Private_Void_0;

		// Token: 0x04002211 RID: 8721
		private static readonly IntPtr NativeMethodInfoPtr_SetStateHarvesting_Private_Void_0;

		// Token: 0x04002212 RID: 8722
		private static readonly IntPtr NativeMethodInfoPtr_SetStateReady_Private_Void_0;

		// Token: 0x04002213 RID: 8723
		private static readonly IntPtr NativeMethodInfoPtr_UpdateInstance_Private_Void_0;

		// Token: 0x04002214 RID: 8724
		private static readonly IntPtr NativeMethodInfoPtr_UpdateForState_Private_Void_0;

		// Token: 0x04002215 RID: 8725
		private static readonly IntPtr NativeMethodInfoPtr_Despawn_Public_Void_Action_0;

		// Token: 0x04002216 RID: 8726
		private static readonly IntPtr NativeMethodInfoPtr_ParentDestroyed_Public_Void_0;

		// Token: 0x04002217 RID: 8727
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0;

		// Token: 0x04002218 RID: 8728
		private static readonly IntPtr NativeMethodInfoPtr_SendResourceNodeHarvestedEvent_Private_Void_0;

		// Token: 0x04002219 RID: 8729
		private static readonly IntPtr NativeMethodInfoPtr_ResetStaticState_Private_Static_Void_0;

		// Token: 0x0400221A RID: 8730
		private static readonly IntPtr NativeMethodInfoPtr_get_UpdateFunctions_Protected_Virtual_get_RegisteredUpdateFunctions_0;

		// Token: 0x0400221B RID: 8731
		private static readonly IntPtr NativeMethodInfoPtr_GetUpdateAllAction_Protected_Virtual_Action_0;

		// Token: 0x0400221C RID: 8732
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAllInstances_Private_Static_Void_0;

		// Token: 0x0400221D RID: 8733
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400221E RID: 8734
		private static readonly IntPtr NativeMethodInfoPtr__InitProperties_b__33_0_Private_Void_ModifiableFloat_0;

		// Token: 0x020010A3 RID: 4259
		[OriginalName("Assembly-CSharp.dll", "", "NodeState")]
		public enum NodeState
		{
			// Token: 0x0400D5FF RID: 54783
			NONE,
			// Token: 0x0400D600 RID: 54784
			READY,
			// Token: 0x0400D601 RID: 54785
			HARVESTING,
			// Token: 0x0400D602 RID: 54786
			HARVESTED,
			// Token: 0x0400D603 RID: 54787
			DESPAWNING
		}

		// Token: 0x020010A4 RID: 4260
		[ObfuscatedName("ResourceNode+<>c__DisplayClass42_0")]
		public sealed class __c__DisplayClass42_0 : Il2CppSystem.Object
		{
			// Token: 0x06014B34 RID: 84788 RVA: 0x005062B0 File Offset: 0x005044B0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass42_0()
			{
				Il2CppClassPointerStore<ResourceNode.__c__DisplayClass42_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "<>c__DisplayClass42_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNode.__c__DisplayClass42_0>.NativeClassPtr);
				ResourceNode.__c__DisplayClass42_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode.__c__DisplayClass42_0>.NativeClassPtr, "<>4__this");
				ResourceNode.__c__DisplayClass42_0.NativeFieldInfoPtr_onDespawnComplete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode.__c__DisplayClass42_0>.NativeClassPtr, "onDespawnComplete");
				ResourceNode.__c__DisplayClass42_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode.__c__DisplayClass42_0>.NativeClassPtr, 100669319);
				ResourceNode.__c__DisplayClass42_0.NativeMethodInfoPtr__Despawn_b__0_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode.__c__DisplayClass42_0>.NativeClassPtr, 100669320);
				ResourceNode.__c__DisplayClass42_0.NativeMethodInfoPtr__Despawn_b__1_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode.__c__DisplayClass42_0>.NativeClassPtr, 100669321);
			}

			// Token: 0x06014B35 RID: 84789 RVA: 0x00506340 File Offset: 0x00504540
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass42_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNode.__c__DisplayClass42_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.__c__DisplayClass42_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B36 RID: 84790 RVA: 0x0050637C File Offset: 0x0050457C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91050, XrefRangeEnd = 91064, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Despawn_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.__c__DisplayClass42_0.NativeMethodInfoPtr__Despawn_b__0_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B37 RID: 84791 RVA: 0x005063B0 File Offset: 0x005045B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91064, XrefRangeEnd = 91065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Despawn_b__1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode.__c__DisplayClass42_0.NativeMethodInfoPtr__Despawn_b__1_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B38 RID: 84792 RVA: 0x000B1908 File Offset: 0x000AFB08
			public __c__DisplayClass42_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006A8F RID: 27279
			// (get) Token: 0x06014B39 RID: 84793 RVA: 0x005063E4 File Offset: 0x005045E4
			// (set) Token: 0x06014B3A RID: 84794 RVA: 0x000B1911 File Offset: 0x000AFB11
			public unsafe ResourceNode __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.__c__DisplayClass42_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.__c__DisplayClass42_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006A90 RID: 27280
			// (get) Token: 0x06014B3B RID: 84795 RVA: 0x00506414 File Offset: 0x00504614
			// (set) Token: 0x06014B3C RID: 84796 RVA: 0x000B1930 File Offset: 0x000AFB30
			public unsafe Action onDespawnComplete
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.__c__DisplayClass42_0.NativeFieldInfoPtr_onDespawnComplete);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode.__c__DisplayClass42_0.NativeFieldInfoPtr_onDespawnComplete), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400D604 RID: 54788
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400D605 RID: 54789
			private static readonly IntPtr NativeFieldInfoPtr_onDespawnComplete;

			// Token: 0x0400D606 RID: 54790
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400D607 RID: 54791
			private static readonly IntPtr NativeMethodInfoPtr__Despawn_b__0_Internal_Void_0;

			// Token: 0x0400D608 RID: 54792
			private static readonly IntPtr NativeMethodInfoPtr__Despawn_b__1_Internal_Void_0;
		}

		// Token: 0x020010A5 RID: 4261
		[ObfuscatedName("ResourceNode+<SpawnResourcesAsync>d__36")]
		public sealed class _SpawnResourcesAsync_d__36 : Il2CppSystem.Object
		{
			// Token: 0x06014B3D RID: 84797 RVA: 0x00506444 File Offset: 0x00504644
			// Note: this type is marked as 'beforefieldinit'.
			static _SpawnResourcesAsync_d__36()
			{
				Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceNode>.NativeClassPtr, "<SpawnResourcesAsync>d__36");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr);
				ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, "<>1__state");
				ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, "<>2__current");
				ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, "<>4__this");
				ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, "<>7__wrap1");
				ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, 100669322);
				ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, 100669323);
				ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, 100669324);
				ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, 100669325);
				ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, 100669326);
				ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, 100669327);
				ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr, 100669328);
			}

			// Token: 0x06014B3E RID: 84798 RVA: 0x0050654C File Offset: 0x0050474C
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _SpawnResourcesAsync_d__36(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceNode._SpawnResourcesAsync_d__36>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B3F RID: 84799 RVA: 0x00506594 File Offset: 0x00504794
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91065, XrefRangeEnd = 91070, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014B40 RID: 84800 RVA: 0x005065C8 File Offset: 0x005047C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91070, XrefRangeEnd = 91095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06014B41 RID: 84801 RVA: 0x00506604 File Offset: 0x00504804
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91095, XrefRangeEnd = 91098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17006A95 RID: 27285
			// (get) Token: 0x06014B42 RID: 84802 RVA: 0x00506638 File Offset: 0x00504838
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06014B43 RID: 84803 RVA: 0x00506678 File Offset: 0x00504878
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91098, XrefRangeEnd = 91103, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17006A96 RID: 27286
			// (get) Token: 0x06014B44 RID: 84804 RVA: 0x005066AC File Offset: 0x005048AC
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceNode._SpawnResourcesAsync_d__36.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06014B45 RID: 84805 RVA: 0x000B194F File Offset: 0x000AFB4F
			public _SpawnResourcesAsync_d__36(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006A91 RID: 27281
			// (get) Token: 0x06014B46 RID: 84806 RVA: 0x005066EC File Offset: 0x005048EC
			// (set) Token: 0x06014B47 RID: 84807 RVA: 0x000B1958 File Offset: 0x000AFB58
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17006A92 RID: 27282
			// (get) Token: 0x06014B48 RID: 84808 RVA: 0x00506714 File Offset: 0x00504914
			// (set) Token: 0x06014B49 RID: 84809 RVA: 0x000B1973 File Offset: 0x000AFB73
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006A93 RID: 27283
			// (get) Token: 0x06014B4A RID: 84810 RVA: 0x00506744 File Offset: 0x00504944
			// (set) Token: 0x06014B4B RID: 84811 RVA: 0x000B1992 File Offset: 0x000AFB92
			public unsafe ResourceNode __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceNode>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006A94 RID: 27284
			// (get) Token: 0x06014B4C RID: 84812 RVA: 0x00506774 File Offset: 0x00504974
			// (set) Token: 0x06014B4D RID: 84813 RVA: 0x000B19B1 File Offset: 0x000AFBB1
			public List<IdentifiableType>.Enumerator __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___7__wrap1);
					return new List<IdentifiableType>.Enumerator(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<List<IdentifiableType>.Enumerator>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceNode._SpawnResourcesAsync_d__36.NativeFieldInfoPtr___7__wrap1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<List<IdentifiableType>.Enumerator>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400D609 RID: 54793
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400D60A RID: 54794
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400D60B RID: 54795
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400D60C RID: 54796
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0400D60D RID: 54797
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400D60E RID: 54798
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400D60F RID: 54799
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400D610 RID: 54800
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x0400D611 RID: 54801
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400D612 RID: 54802
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400D613 RID: 54803
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
