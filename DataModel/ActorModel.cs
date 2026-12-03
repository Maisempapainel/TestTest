using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.UnitPropertySystem;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D02 RID: 3330
	public class ActorModel : IdentifiableModel
	{
		// Token: 0x06011242 RID: 70210 RVA: 0x00454A58 File Offset: 0x00452C58
		// Note: this type is marked as 'beforefieldinit'.
		static ActorModel()
		{
			Il2CppClassPointerStore<ActorModel>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "ActorModel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorModel>.NativeClassPtr);
			ActorModel.NativeFieldInfoPtr_transform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, "transform");
			ActorModel.NativeFieldInfoPtr_lastRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, "lastRotation");
			ActorModel.NativeFieldInfoPtr_propertyTracker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, "propertyTracker");
			ActorModel.NativeFieldInfoPtr_statusEffects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, "statusEffects");
			ActorModel.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, "LastSlimeEmotionsUpdateTime");
			ActorModel.NativeFieldInfoPtr_destroyTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, "destroyTime");
			ActorModel.NativeFieldInfoPtr_unstableBurstTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, "unstableBurstTime");
			ActorModel.NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696796);
			ActorModel.NativeMethodInfoPtr__ctor_Protected_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696797);
			ActorModel.NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696798);
			ActorModel.NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696799);
			ActorModel.NativeMethodInfoPtr_Init_Public_Virtual_New_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696800);
			ActorModel.NativeMethodInfoPtr_OnGameobjectCreated_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696801);
			ActorModel.NativeMethodInfoPtr_OnGameobjectDestroyed_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696802);
			ActorModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696803);
			ActorModel.NativeMethodInfoPtr_GetAmmoMetadata_Public_Virtual_New_AmmoMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696804);
			ActorModel.NativeMethodInfoPtr_CopyPositionAndRotation_Public_Void_Transform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696805);
			ActorModel.NativeMethodInfoPtr_UpdateToTime_Public_Virtual_New_Void_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696806);
			ActorModel.NativeMethodInfoPtr_ApplyStatusEffect_Public_Virtual_Final_New_Boolean_StatusEffectDefinition_Double_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696807);
			ActorModel.NativeMethodInfoPtr_HasStatusEffect_Public_Virtual_Final_New_Boolean_StatusEffectDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696808);
			ActorModel.NativeMethodInfoPtr_ClearStatusEffect_Public_Virtual_Final_New_Void_StatusEffectDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696809);
			ActorModel.NativeMethodInfoPtr_GetStatusEffectExpirationTime_Public_Virtual_Final_New_Double_StatusEffectDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696810);
			ActorModel.NativeMethodInfoPtr_PushShared_Public_Void_IEnumerable_1_ValueTuple_2_StatusEffectDefinition_Double_Double_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696811);
			ActorModel.NativeMethodInfoPtr_PullShared_Public_Void_byref_List_1_ValueTuple_2_StatusEffectDefinition_Double_byref_Double_byref_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, 100696812);
		}

		// Token: 0x170058ED RID: 22765
		// (get) Token: 0x06011243 RID: 70211 RVA: 0x00454C68 File Offset: 0x00452E68
		public unsafe override Transform Transform
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorModel.NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr3) : null;
			}
		}

		// Token: 0x06011244 RID: 70212 RVA: 0x00454CB4 File Offset: 0x00452EB4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 342275, RefRangeEnd = 342285, XrefRangeStart = 342260, XrefRangeEnd = 342275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorModel(ActorId actorId, IdentifiableType ident, SceneGroup sceneGroup, Vector3 position, Quaternion rotation) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorModel>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref actorId;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ident);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.NativeMethodInfoPtr__ctor_Protected_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011245 RID: 70213 RVA: 0x00454D3C File Offset: 0x00452F3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342285, XrefRangeEnd = 342289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Vector3 GetPos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorModel.NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011246 RID: 70214 RVA: 0x00454D84 File Offset: 0x00452F84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342289, XrefRangeEnd = 342293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual Quaternion GetRot()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorModel.NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011247 RID: 70215 RVA: 0x00454DCC File Offset: 0x00452FCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342312, RefRangeEnd = 342313, XrefRangeStart = 342293, XrefRangeEnd = 342312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Init(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorModel.NativeMethodInfoPtr_Init_Public_Virtual_New_Void_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011248 RID: 70216 RVA: 0x00454E1C File Offset: 0x0045301C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342313, XrefRangeEnd = 342364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnGameobjectCreated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorModel.NativeMethodInfoPtr_OnGameobjectCreated_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011249 RID: 70217 RVA: 0x00454E58 File Offset: 0x00453058
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342364, XrefRangeEnd = 342403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnGameobjectDestroyed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorModel.NativeMethodInfoPtr_OnGameobjectDestroyed_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601124A RID: 70218 RVA: 0x00454E94 File Offset: 0x00453094
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 342414, RefRangeEnd = 342417, XrefRangeStart = 342403, XrefRangeEnd = 342414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants(GameObject gameObj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601124B RID: 70219 RVA: 0x00454ED8 File Offset: 0x004530D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342418, RefRangeEnd = 342419, XrefRangeStart = 342417, XrefRangeEnd = 342418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual AmmoSlot.AmmoMetadata GetAmmoMetadata()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr;
			IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorModel.NativeMethodInfoPtr_GetAmmoMetadata_Public_Virtual_New_AmmoMetadata_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
			Il2CppException.RaiseExceptionIfNecessary(intPtr);
			return new AmmoSlot.AmmoMetadata(pointer);
		}

		// Token: 0x0601124C RID: 70220 RVA: 0x00454F1C File Offset: 0x0045311C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342421, RefRangeEnd = 342422, XrefRangeStart = 342419, XrefRangeEnd = 342421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyPositionAndRotation(Transform transform)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(transform);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.NativeMethodInfoPtr_CopyPositionAndRotation_Public_Void_Transform_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601124D RID: 70221 RVA: 0x00454F60 File Offset: 0x00453160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342422, XrefRangeEnd = 342468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UpdateToTime(double time, bool isCurrentTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref time;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isCurrentTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorModel.NativeMethodInfoPtr_UpdateToTime_Public_Virtual_New_Void_Double_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601124E RID: 70222 RVA: 0x00454FB8 File Offset: 0x004531B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342476, RefRangeEnd = 342477, XrefRangeStart = 342468, XrefRangeEnd = 342476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool ApplyStatusEffect(StatusEffectDefinition statusEffectDefinition, double expirationTime, bool allowRefresh)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(statusEffectDefinition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref expirationTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowRefresh;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.NativeMethodInfoPtr_ApplyStatusEffect_Public_Virtual_Final_New_Boolean_StatusEffectDefinition_Double_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601124F RID: 70223 RVA: 0x00455024 File Offset: 0x00453224
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 342481, RefRangeEnd = 342484, XrefRangeStart = 342477, XrefRangeEnd = 342481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool HasStatusEffect(StatusEffectDefinition statusEffectDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(statusEffectDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.NativeMethodInfoPtr_HasStatusEffect_Public_Virtual_Final_New_Boolean_StatusEffectDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011250 RID: 70224 RVA: 0x00455074 File Offset: 0x00453274
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342492, RefRangeEnd = 342493, XrefRangeStart = 342484, XrefRangeEnd = 342492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ClearStatusEffect(StatusEffectDefinition statusEffectDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(statusEffectDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.NativeMethodInfoPtr_ClearStatusEffect_Public_Virtual_Final_New_Void_StatusEffectDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011251 RID: 70225 RVA: 0x004550B8 File Offset: 0x004532B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342497, RefRangeEnd = 342499, XrefRangeStart = 342493, XrefRangeEnd = 342497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual double GetStatusEffectExpirationTime(StatusEffectDefinition statusEffectDefinition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(statusEffectDefinition);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.NativeMethodInfoPtr_GetStatusEffectExpirationTime_Public_Virtual_Final_New_Double_StatusEffectDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06011252 RID: 70226 RVA: 0x00455108 File Offset: 0x00453308
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342525, RefRangeEnd = 342526, XrefRangeStart = 342499, XrefRangeEnd = 342525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PushShared(IEnumerable<ValueTuple<StatusEffectDefinition, double>> statusEffects, double lastSlimeEmotionsUpdateTime, double destroyTime, double unstableBurstTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(statusEffects);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lastSlimeEmotionsUpdateTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref destroyTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref unstableBurstTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.NativeMethodInfoPtr_PushShared_Public_Void_IEnumerable_1_ValueTuple_2_StatusEffectDefinition_Double_Double_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06011253 RID: 70227 RVA: 0x00455174 File Offset: 0x00453374
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 342551, RefRangeEnd = 342552, XrefRangeStart = 342526, XrefRangeEnd = 342551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PullShared(out List<ValueTuple<StatusEffectDefinition, double>> statusEffects, out double lastSlimeEmotionsUpdateTime, out double destroyTime, out double unstableBurstTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			ref IntPtr ptr2 = ref *ptr;
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lastSlimeEmotionsUpdateTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &destroyTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &unstableBurstTime;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ActorModel.NativeMethodInfoPtr_PullShared_Public_Void_byref_List_1_ValueTuple_2_StatusEffectDefinition_Double_byref_Double_byref_Double_byref_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			statusEffects = ((intPtr4 == 0) ? null : new List<ValueTuple<StatusEffectDefinition, double>>(intPtr4));
		}

		// Token: 0x06011254 RID: 70228 RVA: 0x000935AD File Offset: 0x000917AD
		public ActorModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170058E6 RID: 22758
		// (get) Token: 0x06011255 RID: 70229 RVA: 0x004551F0 File Offset: 0x004533F0
		// (set) Token: 0x06011256 RID: 70230 RVA: 0x000935B6 File Offset: 0x000917B6
		public unsafe Transform transform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_transform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_transform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170058E7 RID: 22759
		// (get) Token: 0x06011257 RID: 70231 RVA: 0x00455220 File Offset: 0x00453420
		// (set) Token: 0x06011258 RID: 70232 RVA: 0x000935D5 File Offset: 0x000917D5
		public unsafe Quaternion lastRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_lastRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_lastRotation)) = value;
			}
		}

		// Token: 0x170058E8 RID: 22760
		// (get) Token: 0x06011259 RID: 70233 RVA: 0x00455248 File Offset: 0x00453448
		// (set) Token: 0x0601125A RID: 70234 RVA: 0x000935F0 File Offset: 0x000917F0
		public unsafe UnitPropertyTracker propertyTracker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_propertyTracker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnitPropertyTracker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_propertyTracker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170058E9 RID: 22761
		// (get) Token: 0x0601125B RID: 70235 RVA: 0x00455278 File Offset: 0x00453478
		// (set) Token: 0x0601125C RID: 70236 RVA: 0x0009360F File Offset: 0x0009180F
		public unsafe Dictionary<StatusEffectDefinition, StatusEffect> statusEffects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_statusEffects);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<StatusEffectDefinition, StatusEffect>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_statusEffects), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170058EA RID: 22762
		// (get) Token: 0x0601125D RID: 70237 RVA: 0x004552A8 File Offset: 0x004534A8
		// (set) Token: 0x0601125E RID: 70238 RVA: 0x0009362E File Offset: 0x0009182E
		public unsafe double LastSlimeEmotionsUpdateTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime)) = value;
			}
		}

		// Token: 0x170058EB RID: 22763
		// (get) Token: 0x0601125F RID: 70239 RVA: 0x004552D0 File Offset: 0x004534D0
		// (set) Token: 0x06011260 RID: 70240 RVA: 0x00093649 File Offset: 0x00091849
		public unsafe double destroyTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_destroyTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_destroyTime)) = value;
			}
		}

		// Token: 0x170058EC RID: 22764
		// (get) Token: 0x06011261 RID: 70241 RVA: 0x004552F8 File Offset: 0x004534F8
		// (set) Token: 0x06011262 RID: 70242 RVA: 0x00093664 File Offset: 0x00091864
		public unsafe double unstableBurstTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_unstableBurstTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.NativeFieldInfoPtr_unstableBurstTime)) = value;
			}
		}

		// Token: 0x0400B1DC RID: 45532
		private static readonly IntPtr NativeFieldInfoPtr_transform;

		// Token: 0x0400B1DD RID: 45533
		private static readonly IntPtr NativeFieldInfoPtr_lastRotation;

		// Token: 0x0400B1DE RID: 45534
		private static readonly IntPtr NativeFieldInfoPtr_propertyTracker;

		// Token: 0x0400B1DF RID: 45535
		private static readonly IntPtr NativeFieldInfoPtr_statusEffects;

		// Token: 0x0400B1E0 RID: 45536
		private static readonly IntPtr NativeFieldInfoPtr_LastSlimeEmotionsUpdateTime;

		// Token: 0x0400B1E1 RID: 45537
		private static readonly IntPtr NativeFieldInfoPtr_destroyTime;

		// Token: 0x0400B1E2 RID: 45538
		private static readonly IntPtr NativeFieldInfoPtr_unstableBurstTime;

		// Token: 0x0400B1E3 RID: 45539
		private static readonly IntPtr NativeMethodInfoPtr_get_Transform_Public_Virtual_get_Transform_0;

		// Token: 0x0400B1E4 RID: 45540
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ActorId_IdentifiableType_SceneGroup_Vector3_Quaternion_0;

		// Token: 0x0400B1E5 RID: 45541
		private static readonly IntPtr NativeMethodInfoPtr_GetPos_Public_Virtual_New_Vector3_0;

		// Token: 0x0400B1E6 RID: 45542
		private static readonly IntPtr NativeMethodInfoPtr_GetRot_Public_Virtual_New_Quaternion_0;

		// Token: 0x0400B1E7 RID: 45543
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_New_Void_GameObject_0;

		// Token: 0x0400B1E8 RID: 45544
		private static readonly IntPtr NativeMethodInfoPtr_OnGameobjectCreated_Protected_Virtual_New_Void_0;

		// Token: 0x0400B1E9 RID: 45545
		private static readonly IntPtr NativeMethodInfoPtr_OnGameobjectDestroyed_Protected_Virtual_New_Void_0;

		// Token: 0x0400B1EA RID: 45546
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_GameObject_0;

		// Token: 0x0400B1EB RID: 45547
		private static readonly IntPtr NativeMethodInfoPtr_GetAmmoMetadata_Public_Virtual_New_AmmoMetadata_0;

		// Token: 0x0400B1EC RID: 45548
		private static readonly IntPtr NativeMethodInfoPtr_CopyPositionAndRotation_Public_Void_Transform_0;

		// Token: 0x0400B1ED RID: 45549
		private static readonly IntPtr NativeMethodInfoPtr_UpdateToTime_Public_Virtual_New_Void_Double_Boolean_0;

		// Token: 0x0400B1EE RID: 45550
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStatusEffect_Public_Virtual_Final_New_Boolean_StatusEffectDefinition_Double_Boolean_0;

		// Token: 0x0400B1EF RID: 45551
		private static readonly IntPtr NativeMethodInfoPtr_HasStatusEffect_Public_Virtual_Final_New_Boolean_StatusEffectDefinition_0;

		// Token: 0x0400B1F0 RID: 45552
		private static readonly IntPtr NativeMethodInfoPtr_ClearStatusEffect_Public_Virtual_Final_New_Void_StatusEffectDefinition_0;

		// Token: 0x0400B1F1 RID: 45553
		private static readonly IntPtr NativeMethodInfoPtr_GetStatusEffectExpirationTime_Public_Virtual_Final_New_Double_StatusEffectDefinition_0;

		// Token: 0x0400B1F2 RID: 45554
		private static readonly IntPtr NativeMethodInfoPtr_PushShared_Public_Void_IEnumerable_1_ValueTuple_2_StatusEffectDefinition_Double_Double_Double_Double_0;

		// Token: 0x0400B1F3 RID: 45555
		private static readonly IntPtr NativeMethodInfoPtr_PullShared_Public_Void_byref_List_1_ValueTuple_2_StatusEffectDefinition_Double_byref_Double_byref_Double_byref_Double_0;

		// Token: 0x02001849 RID: 6217
		public class Participant : Il2CppObjectBase
		{
			// Token: 0x06019A16 RID: 104982 RVA: 0x000D61A3 File Offset: 0x000D43A3
			// Note: this type is marked as 'beforefieldinit'.
			static Participant()
			{
				Il2CppClassPointerStore<ActorModel.Participant>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, "Participant");
				ActorModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_ActorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel.Participant>.NativeClassPtr, 100696813);
				ActorModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_ActorModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel.Participant>.NativeClassPtr, 100696814);
			}

			// Token: 0x06019A17 RID: 104983 RVA: 0x005F7150 File Offset: 0x005F5350
			[CallerCount(0)]
			public unsafe virtual void InitModel(ActorModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorModel.Participant.NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_ActorModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A18 RID: 104984 RVA: 0x005F71A0 File Offset: 0x005F53A0
			[CallerCount(0)]
			public unsafe virtual void SetModel(ActorModel model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ActorModel.Participant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_ActorModel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A19 RID: 104985 RVA: 0x000D61E1 File Offset: 0x000D43E1
			public Participant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040108EA RID: 67818
			private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Abstract_Virtual_New_Void_ActorModel_0;

			// Token: 0x040108EB RID: 67819
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_ActorModel_0;
		}

		// Token: 0x0200184A RID: 6218
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ActorModel+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019A1A RID: 104986 RVA: 0x005F71F0 File Offset: 0x005F53F0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr);
				ActorModel.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr, "<>9");
				ActorModel.__c.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr, "<>9__14_0");
				ActorModel.__c.NativeFieldInfoPtr___9__15_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr, "<>9__15_0");
				ActorModel.__c.NativeFieldInfoPtr___9__25_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr, "<>9__25_0");
				ActorModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr, 100696816);
				ActorModel.__c.NativeMethodInfoPtr__OnGameobjectCreated_b__14_0_Internal_Boolean_StatusEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr, 100696817);
				ActorModel.__c.NativeMethodInfoPtr__OnGameobjectDestroyed_b__15_0_Internal_Boolean_StatusEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr, 100696818);
				ActorModel.__c.NativeMethodInfoPtr__PullShared_b__25_0_Internal_ValueTuple_2_StatusEffectDefinition_Double_StatusEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr, 100696819);
			}

			// Token: 0x06019A1B RID: 104987 RVA: 0x005F72BC File Offset: 0x005F54BC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorModel.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A1C RID: 104988 RVA: 0x005F72F8 File Offset: 0x005F54F8
			[CallerCount(0)]
			public unsafe bool _OnGameobjectCreated_b__14_0(StatusEffect effect)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(effect);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.__c.NativeMethodInfoPtr__OnGameobjectCreated_b__14_0_Internal_Boolean_StatusEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019A1D RID: 104989 RVA: 0x005F7348 File Offset: 0x005F5548
			[CallerCount(0)]
			public unsafe bool _OnGameobjectDestroyed_b__15_0(StatusEffect effect)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(effect);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.__c.NativeMethodInfoPtr__OnGameobjectDestroyed_b__15_0_Internal_Boolean_StatusEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019A1E RID: 104990 RVA: 0x005F7398 File Offset: 0x005F5598
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342246, XrefRangeEnd = 342250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ValueTuple<StatusEffectDefinition, double> _PullShared_b__25_0(StatusEffect effect)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(effect);
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(ActorModel.__c.NativeMethodInfoPtr__PullShared_b__25_0_Internal_ValueTuple_2_StatusEffectDefinition_Double_StatusEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new ValueTuple<StatusEffectDefinition, double>(pointer);
			}

			// Token: 0x06019A1F RID: 104991 RVA: 0x000D61EA File Offset: 0x000D43EA
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082C1 RID: 33473
			// (get) Token: 0x06019A20 RID: 104992 RVA: 0x005F73E0 File Offset: 0x005F55E0
			// (set) Token: 0x06019A21 RID: 104993 RVA: 0x000D61F3 File Offset: 0x000D43F3
			public unsafe static ActorModel.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorModel.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActorModel.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorModel.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082C2 RID: 33474
			// (get) Token: 0x06019A22 RID: 104994 RVA: 0x005F7408 File Offset: 0x005F5608
			// (set) Token: 0x06019A23 RID: 104995 RVA: 0x000D6205 File Offset: 0x000D4405
			public unsafe static Func<StatusEffect, bool> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorModel.__c.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<StatusEffect, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorModel.__c.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082C3 RID: 33475
			// (get) Token: 0x06019A24 RID: 104996 RVA: 0x005F7430 File Offset: 0x005F5630
			// (set) Token: 0x06019A25 RID: 104997 RVA: 0x000D6217 File Offset: 0x000D4417
			public unsafe static Func<StatusEffect, bool> __9__15_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorModel.__c.NativeFieldInfoPtr___9__15_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<StatusEffect, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorModel.__c.NativeFieldInfoPtr___9__15_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082C4 RID: 33476
			// (get) Token: 0x06019A26 RID: 104998 RVA: 0x005F7458 File Offset: 0x005F5658
			// (set) Token: 0x06019A27 RID: 104999 RVA: 0x000D6229 File Offset: 0x000D4429
			public unsafe static Func<StatusEffect, ValueTuple<StatusEffectDefinition, double>> __9__25_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ActorModel.__c.NativeFieldInfoPtr___9__25_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<StatusEffect, ValueTuple<StatusEffectDefinition, double>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ActorModel.__c.NativeFieldInfoPtr___9__25_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040108EC RID: 67820
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040108ED RID: 67821
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x040108EE RID: 67822
			private static readonly IntPtr NativeFieldInfoPtr___9__15_0;

			// Token: 0x040108EF RID: 67823
			private static readonly IntPtr NativeFieldInfoPtr___9__25_0;

			// Token: 0x040108F0 RID: 67824
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040108F1 RID: 67825
			private static readonly IntPtr NativeMethodInfoPtr__OnGameobjectCreated_b__14_0_Internal_Boolean_StatusEffect_0;

			// Token: 0x040108F2 RID: 67826
			private static readonly IntPtr NativeMethodInfoPtr__OnGameobjectDestroyed_b__15_0_Internal_Boolean_StatusEffect_0;

			// Token: 0x040108F3 RID: 67827
			private static readonly IntPtr NativeMethodInfoPtr__PullShared_b__25_0_Internal_ValueTuple_2_StatusEffectDefinition_Double_StatusEffect_0;
		}

		// Token: 0x0200184B RID: 6219
		[ObfuscatedName("MonomiPark.SlimeRancher.DataModel.ActorModel+<>c__DisplayClass13_0")]
		public sealed class __c__DisplayClass13_0 : Il2CppSystem.Object
		{
			// Token: 0x06019A28 RID: 105000 RVA: 0x005F7480 File Offset: 0x005F5680
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass13_0()
			{
				Il2CppClassPointerStore<ActorModel.__c__DisplayClass13_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ActorModel>.NativeClassPtr, "<>c__DisplayClass13_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorModel.__c__DisplayClass13_0>.NativeClassPtr);
				ActorModel.__c__DisplayClass13_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel.__c__DisplayClass13_0>.NativeClassPtr, "<>4__this");
				ActorModel.__c__DisplayClass13_0.NativeFieldInfoPtr_gameObj = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorModel.__c__DisplayClass13_0>.NativeClassPtr, "gameObj");
				ActorModel.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel.__c__DisplayClass13_0>.NativeClassPtr, 100696820);
				ActorModel.__c__DisplayClass13_0.NativeMethodInfoPtr__Init_b__0_Internal_Void_Metadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorModel.__c__DisplayClass13_0>.NativeClassPtr, 100696821);
			}

			// Token: 0x06019A29 RID: 105001 RVA: 0x005F74FC File Offset: 0x005F56FC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass13_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorModel.__c__DisplayClass13_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.__c__DisplayClass13_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A2A RID: 105002 RVA: 0x005F7538 File Offset: 0x005F5738
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 342250, XrefRangeEnd = 342260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _Init_b__0(Destroyer.Metadata metadata)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(metadata);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorModel.__c__DisplayClass13_0.NativeMethodInfoPtr__Init_b__0_Internal_Void_Metadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A2B RID: 105003 RVA: 0x000D623B File Offset: 0x000D443B
			public __c__DisplayClass13_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170082C5 RID: 33477
			// (get) Token: 0x06019A2C RID: 105004 RVA: 0x005F757C File Offset: 0x005F577C
			// (set) Token: 0x06019A2D RID: 105005 RVA: 0x000D6244 File Offset: 0x000D4444
			public unsafe ActorModel __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.__c__DisplayClass13_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ActorModel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.__c__DisplayClass13_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170082C6 RID: 33478
			// (get) Token: 0x06019A2E RID: 105006 RVA: 0x005F75AC File Offset: 0x005F57AC
			// (set) Token: 0x06019A2F RID: 105007 RVA: 0x000D6263 File Offset: 0x000D4463
			public unsafe GameObject gameObj
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.__c__DisplayClass13_0.NativeFieldInfoPtr_gameObj);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorModel.__c__DisplayClass13_0.NativeFieldInfoPtr_gameObj), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040108F4 RID: 67828
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x040108F5 RID: 67829
			private static readonly IntPtr NativeFieldInfoPtr_gameObj;

			// Token: 0x040108F6 RID: 67830
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040108F7 RID: 67831
			private static readonly IntPtr NativeMethodInfoPtr__Init_b__0_Internal_Void_Metadata_0;
		}
	}
}
