using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone.Productivity;
using Il2CppMonomiPark.SlimeRancher.Economy;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C30 RID: 3120
	public class RanchDroneSinkProgramPlortMarket : RanchDroneSinkProgramBase<ScorePlort>
	{
		// Token: 0x060100E6 RID: 65766 RVA: 0x0041B080 File Offset: 0x00419280
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSinkProgramPlortMarket()
		{
			Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSinkProgramPlortMarket");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr);
			RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__econDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "_econDir");
			RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__eventStore = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "_eventStore");
			RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__sceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "_sceneGroup");
			RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__sprinkleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "_sprinkleType");
			RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__sprinkleCurrencyDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "_sprinkleCurrencyDef");
			RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "_orientation");
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_IdentifiableTypeGroup_IdentifiableType_CurrencyDefinition_RanchDroneMove_PlortEconomyDirector_IEventStore_SceneGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694762);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694763);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694764);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694765);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694766);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694767);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694768);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694769);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694770);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694771);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_ScorePlort_IdentifiableType_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694772);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_ScorePlort_IEnumerable_1_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694773);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694774);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694775);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694776);
			RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr__Prioritize_b__18_1_Private_Single_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, 100694777);
		}

		// Token: 0x060100E7 RID: 65767 RVA: 0x0041B268 File Offset: 0x00419468
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323566, XrefRangeEnd = 323592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSinkProgramPlortMarket(RanchDrone drone, TimeDirector timeDir, RanchMetadata metadata, IdentifiableTypeGroup plortTypeGroup, IdentifiableType sprinkleType, CurrencyDefinition sprinkleCurrencyDef, RanchDroneMove moveController, PlortEconomyDirector econDir, IEventStore eventStore, SceneGroup sceneGroup) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(metadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(plortTypeGroup);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprinkleType);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprinkleCurrencyDef);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(econDir);
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(eventStore);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sceneGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_IdentifiableTypeGroup_IdentifiableType_CurrencyDefinition_RanchDroneMove_PlortEconomyDirector_IEventStore_SceneGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100E8 RID: 65768 RVA: 0x0041B360 File Offset: 0x00419560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323592, XrefRangeEnd = 323600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Deselected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100E9 RID: 65769 RVA: 0x0041B39C File Offset: 0x0041959C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnFirstAction()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100EA RID: 65770 RVA: 0x0041B3D8 File Offset: 0x004195D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnComplete()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100EB RID: 65771 RVA: 0x0041B414 File Offset: 0x00419614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100EC RID: 65772 RVA: 0x0041B450 File Offset: 0x00419650
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323600, XrefRangeEnd = 323604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool CanCancel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100ED RID: 65773 RVA: 0x0041B498 File Offset: 0x00419698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323604, XrefRangeEnd = 323631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool OnAction_Deposit(bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100EE RID: 65774 RVA: 0x0041B4EC File Offset: 0x004196EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323631, XrefRangeEnd = 323634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100EF RID: 65775 RVA: 0x0041B544 File Offset: 0x00419744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323634, XrefRangeEnd = 323637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool HasAvailableSpace(IdentifiableType id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100F0 RID: 65776 RVA: 0x0041B59C File Offset: 0x0041979C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323637, XrefRangeEnd = 323663, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IRanchDroneSinkProgram.FastForwardResponse FastForward(IdentifiableType id, bool overflow, double endTime, int maxFastForward)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxFastForward;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneSinkProgram.FastForwardResponse>(intPtr3) : null;
		}

		// Token: 0x060100F1 RID: 65777 RVA: 0x0041B624 File Offset: 0x00419824
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323663, XrefRangeEnd = 323670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<ScorePlort> GetSinks(IdentifiableType id, bool overflow)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overflow;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_ScorePlort_IdentifiableType_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ScorePlort>>(intPtr3) : null;
		}

		// Token: 0x060100F2 RID: 65778 RVA: 0x0041B690 File Offset: 0x00419890
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323670, XrefRangeEnd = 323704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<ScorePlort> Prioritize(IEnumerable<ScorePlort> sinks)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sinks);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_ScorePlort_IEnumerable_1_ScorePlort_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<ScorePlort>>(intPtr3) : null;
		}

		// Token: 0x060100F3 RID: 65779 RVA: 0x0041B6EC File Offset: 0x004198EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override GameObject GetTargetGameObject(ScorePlort sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_ScorePlort_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
		}

		// Token: 0x060100F4 RID: 65780 RVA: 0x0041B748 File Offset: 0x00419948
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323704, XrefRangeEnd = 323711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<Orientation> GetTargetOrientations(ScorePlort sink)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sink);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_ScorePlort_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Orientation>>(intPtr3) : null;
		}

		// Token: 0x060100F5 RID: 65781 RVA: 0x0041B7A4 File Offset: 0x004199A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323711, XrefRangeEnd = 323713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnPathGenerationFailed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060100F6 RID: 65782 RVA: 0x0041B7E0 File Offset: 0x004199E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float _Prioritize_b__18_1(ScorePlort m)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket.NativeMethodInfoPtr__Prioritize_b__18_1_Private_Single_ScorePlort_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060100F7 RID: 65783 RVA: 0x0008A33D File Offset: 0x0008853D
		public RanchDroneSinkProgramPlortMarket(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700533D RID: 21309
		// (get) Token: 0x060100F8 RID: 65784 RVA: 0x0041B830 File Offset: 0x00419A30
		// (set) Token: 0x060100F9 RID: 65785 RVA: 0x0008A346 File Offset: 0x00088546
		public unsafe PlortEconomyDirector _econDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__econDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlortEconomyDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__econDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700533E RID: 21310
		// (get) Token: 0x060100FA RID: 65786 RVA: 0x0041B860 File Offset: 0x00419A60
		// (set) Token: 0x060100FB RID: 65787 RVA: 0x0008A365 File Offset: 0x00088565
		public unsafe IEventStore _eventStore
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__eventStore);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEventStore>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__eventStore), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700533F RID: 21311
		// (get) Token: 0x060100FC RID: 65788 RVA: 0x0041B890 File Offset: 0x00419A90
		// (set) Token: 0x060100FD RID: 65789 RVA: 0x0008A384 File Offset: 0x00088584
		public unsafe SceneGroup _sceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__sceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__sceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005340 RID: 21312
		// (get) Token: 0x060100FE RID: 65790 RVA: 0x0041B8C0 File Offset: 0x00419AC0
		// (set) Token: 0x060100FF RID: 65791 RVA: 0x0008A3A3 File Offset: 0x000885A3
		public unsafe IdentifiableType _sprinkleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__sprinkleType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__sprinkleType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005341 RID: 21313
		// (get) Token: 0x06010100 RID: 65792 RVA: 0x0041B8F0 File Offset: 0x00419AF0
		// (set) Token: 0x06010101 RID: 65793 RVA: 0x0008A3C2 File Offset: 0x000885C2
		public unsafe CurrencyDefinition _sprinkleCurrencyDef
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__sprinkleCurrencyDef);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CurrencyDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__sprinkleCurrencyDef), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005342 RID: 21314
		// (get) Token: 0x06010102 RID: 65794 RVA: 0x0041B920 File Offset: 0x00419B20
		// (set) Token: 0x06010103 RID: 65795 RVA: 0x0008A3E1 File Offset: 0x000885E1
		public unsafe CatcherOrientation _orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__orientation);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CatcherOrientation>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.NativeFieldInfoPtr__orientation), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A6BA RID: 42682
		private static readonly IntPtr NativeFieldInfoPtr__econDir;

		// Token: 0x0400A6BB RID: 42683
		private static readonly IntPtr NativeFieldInfoPtr__eventStore;

		// Token: 0x0400A6BC RID: 42684
		private static readonly IntPtr NativeFieldInfoPtr__sceneGroup;

		// Token: 0x0400A6BD RID: 42685
		private static readonly IntPtr NativeFieldInfoPtr__sprinkleType;

		// Token: 0x0400A6BE RID: 42686
		private static readonly IntPtr NativeFieldInfoPtr__sprinkleCurrencyDef;

		// Token: 0x0400A6BF RID: 42687
		private static readonly IntPtr NativeFieldInfoPtr__orientation;

		// Token: 0x0400A6C0 RID: 42688
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_IdentifiableTypeGroup_IdentifiableType_CurrencyDefinition_RanchDroneMove_PlortEconomyDirector_IEventStore_SceneGroup_0;

		// Token: 0x0400A6C1 RID: 42689
		private static readonly IntPtr NativeMethodInfoPtr_Deselected_Public_Virtual_Void_0;

		// Token: 0x0400A6C2 RID: 42690
		private static readonly IntPtr NativeMethodInfoPtr_OnFirstAction_Protected_Virtual_Void_0;

		// Token: 0x0400A6C3 RID: 42691
		private static readonly IntPtr NativeMethodInfoPtr_OnComplete_Protected_Virtual_Void_0;

		// Token: 0x0400A6C4 RID: 42692
		private static readonly IntPtr NativeMethodInfoPtr_OnCancel_Protected_Virtual_Void_0;

		// Token: 0x0400A6C5 RID: 42693
		private static readonly IntPtr NativeMethodInfoPtr_CanCancel_Protected_Virtual_Boolean_0;

		// Token: 0x0400A6C6 RID: 42694
		private static readonly IntPtr NativeMethodInfoPtr_OnAction_Deposit_Protected_Virtual_Boolean_Boolean_0;

		// Token: 0x0400A6C7 RID: 42695
		private static readonly IntPtr NativeMethodInfoPtr_GetAvailableSpace_Public_Virtual_Int32_IdentifiableType_0;

		// Token: 0x0400A6C8 RID: 42696
		private static readonly IntPtr NativeMethodInfoPtr_HasAvailableSpace_Public_Virtual_Boolean_IdentifiableType_0;

		// Token: 0x0400A6C9 RID: 42697
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Public_Virtual_FastForwardResponse_IdentifiableType_Boolean_Double_Int32_0;

		// Token: 0x0400A6CA RID: 42698
		private static readonly IntPtr NativeMethodInfoPtr_GetSinks_Protected_Virtual_IEnumerable_1_ScorePlort_IdentifiableType_Boolean_0;

		// Token: 0x0400A6CB RID: 42699
		private static readonly IntPtr NativeMethodInfoPtr_Prioritize_Protected_Virtual_IEnumerable_1_ScorePlort_IEnumerable_1_ScorePlort_0;

		// Token: 0x0400A6CC RID: 42700
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetGameObject_Protected_Virtual_GameObject_ScorePlort_0;

		// Token: 0x0400A6CD RID: 42701
		private static readonly IntPtr NativeMethodInfoPtr_GetTargetOrientations_Protected_Virtual_IEnumerable_1_Orientation_ScorePlort_0;

		// Token: 0x0400A6CE RID: 42702
		private static readonly IntPtr NativeMethodInfoPtr_OnPathGenerationFailed_Protected_Virtual_Void_0;

		// Token: 0x0400A6CF RID: 42703
		private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__18_1_Private_Single_ScorePlort_0;

		// Token: 0x020017CA RID: 6090
		public class Comparer : SRComparer<ScorePlort>
		{
			// Token: 0x06019565 RID: 103781 RVA: 0x000D3CC6 File Offset: 0x000D1EC6
			// Note: this type is marked as 'beforefieldinit'.
			static Comparer()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.Comparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "Comparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.Comparer>.NativeClassPtr);
				RanchDroneSinkProgramPlortMarket.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.Comparer>.NativeClassPtr, 100694778);
			}

			// Token: 0x06019566 RID: 103782 RVA: 0x005E93E0 File Offset: 0x005E75E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323497, XrefRangeEnd = 323500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Comparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.Comparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket.Comparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019567 RID: 103783 RVA: 0x000D3CFA File Offset: 0x000D1EFA
			public Comparer(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x040105FF RID: 67071
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020017CB RID: 6091
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramPlortMarket+<>c")]
		[Serializable]
		public new sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019568 RID: 103784 RVA: 0x005E941C File Offset: 0x005E761C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c>.NativeClassPtr);
				RanchDroneSinkProgramPlortMarket.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c>.NativeClassPtr, "<>9");
				RanchDroneSinkProgramPlortMarket.__c.NativeFieldInfoPtr___9__18_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c>.NativeClassPtr, "<>9__18_0");
				RanchDroneSinkProgramPlortMarket.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c>.NativeClassPtr, 100694780);
				RanchDroneSinkProgramPlortMarket.__c.NativeMethodInfoPtr__Prioritize_b__18_0_Internal_ScorePlort_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c>.NativeClassPtr, 100694781);
			}

			// Token: 0x06019569 RID: 103785 RVA: 0x005E9498 File Offset: 0x005E7698
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601956A RID: 103786 RVA: 0x005E94D4 File Offset: 0x005E76D4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ScorePlort _Prioritize_b__18_0(ScorePlort d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket.__c.NativeMethodInfoPtr__Prioritize_b__18_0_Internal_ScorePlort_ScorePlort_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScorePlort>(intPtr3) : null;
			}

			// Token: 0x0601956B RID: 103787 RVA: 0x000D3D03 File Offset: 0x000D1F03
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700817B RID: 33147
			// (get) Token: 0x0601956C RID: 103788 RVA: 0x005E9524 File Offset: 0x005E7724
			// (set) Token: 0x0601956D RID: 103789 RVA: 0x000D3D0C File Offset: 0x000D1F0C
			public unsafe static RanchDroneSinkProgramPlortMarket.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramPlortMarket.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramPlortMarket.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramPlortMarket.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700817C RID: 33148
			// (get) Token: 0x0601956E RID: 103790 RVA: 0x005E954C File Offset: 0x005E774C
			// (set) Token: 0x0601956F RID: 103791 RVA: 0x000D3D1E File Offset: 0x000D1F1E
			public unsafe static Func<ScorePlort, ScorePlort> __9__18_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneSinkProgramPlortMarket.__c.NativeFieldInfoPtr___9__18_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ScorePlort, ScorePlort>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneSinkProgramPlortMarket.__c.NativeFieldInfoPtr___9__18_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010600 RID: 67072
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010601 RID: 67073
			private static readonly IntPtr NativeFieldInfoPtr___9__18_0;

			// Token: 0x04010602 RID: 67074
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010603 RID: 67075
			private static readonly IntPtr NativeMethodInfoPtr__Prioritize_b__18_0_Internal_ScorePlort_ScorePlort_0;
		}

		// Token: 0x020017CC RID: 6092
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramPlortMarket+<>c__DisplayClass6_0")]
		public sealed class __c__DisplayClass6_0 : Il2CppSystem.Object
		{
			// Token: 0x06019570 RID: 103792 RVA: 0x005E9574 File Offset: 0x005E7774
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass6_0()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0>.NativeClassPtr);
				RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0.NativeFieldInfoPtr_plortTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0>.NativeClassPtr, "plortTypeGroup");
				RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0.NativeFieldInfoPtr_sprinkleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0>.NativeClassPtr, "sprinkleType");
				RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0>.NativeClassPtr, 100694782);
				RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0>.NativeClassPtr, 100694783);
			}

			// Token: 0x06019571 RID: 103793 RVA: 0x005E95F0 File Offset: 0x005E77F0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass6_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019572 RID: 103794 RVA: 0x005E962C File Offset: 0x005E782C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323500, XrefRangeEnd = 323501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019573 RID: 103795 RVA: 0x000D3D30 File Offset: 0x000D1F30
			public __c__DisplayClass6_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700817D RID: 33149
			// (get) Token: 0x06019574 RID: 103796 RVA: 0x005E967C File Offset: 0x005E787C
			// (set) Token: 0x06019575 RID: 103797 RVA: 0x000D3D39 File Offset: 0x000D1F39
			public unsafe IdentifiableTypeGroup plortTypeGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0.NativeFieldInfoPtr_plortTypeGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0.NativeFieldInfoPtr_plortTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700817E RID: 33150
			// (get) Token: 0x06019576 RID: 103798 RVA: 0x005E96AC File Offset: 0x005E78AC
			// (set) Token: 0x06019577 RID: 103799 RVA: 0x000D3D58 File Offset: 0x000D1F58
			public unsafe IdentifiableType sprinkleType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0.NativeFieldInfoPtr_sprinkleType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket.__c__DisplayClass6_0.NativeFieldInfoPtr_sprinkleType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010604 RID: 67076
			private static readonly IntPtr NativeFieldInfoPtr_plortTypeGroup;

			// Token: 0x04010605 RID: 67077
			private static readonly IntPtr NativeFieldInfoPtr_sprinkleType;

			// Token: 0x04010606 RID: 67078
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010607 RID: 67079
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}

		// Token: 0x020017CD RID: 6093
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramPlortMarket+<GetSinks>d__16")]
		public sealed class _GetSinks_d__16 : Il2CppSystem.Object
		{
			// Token: 0x06019578 RID: 103800 RVA: 0x005E96DC File Offset: 0x005E78DC
			// Note: this type is marked as 'beforefieldinit'.
			static _GetSinks_d__16()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "<GetSinks>d__16");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr);
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, "<>1__state");
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, "<>2__current");
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, "<>l__initialThreadId");
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, "<>4__this");
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, "id");
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___3__id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, "<>3__id");
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, "<>7__wrap1");
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, 100694784);
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, 100694785);
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, 100694786);
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, 100694787);
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_ScorePlort__get_Current_Private_Virtual_Final_New_get_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, 100694788);
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, 100694789);
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, 100694790);
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_ScorePlort__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ScorePlort_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, 100694791);
				RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr, 100694792);
			}

			// Token: 0x06019579 RID: 103801 RVA: 0x005E9848 File Offset: 0x005E7A48
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetSinks_d__16(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetSinks_d__16>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601957A RID: 103802 RVA: 0x005E9890 File Offset: 0x005E7A90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323501, XrefRangeEnd = 323506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601957B RID: 103803 RVA: 0x005E98C4 File Offset: 0x005E7AC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323506, XrefRangeEnd = 323530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601957C RID: 103804 RVA: 0x005E9900 File Offset: 0x005E7B00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323530, XrefRangeEnd = 323533, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17008186 RID: 33158
			// (get) Token: 0x0601957D RID: 103805 RVA: 0x005E9934 File Offset: 0x005E7B34
			public unsafe ScorePlort Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_ScorePlort__get_Current_Private_Virtual_Final_New_get_ScorePlort_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScorePlort>(intPtr3) : null;
				}
			}

			// Token: 0x0601957E RID: 103806 RVA: 0x005E9974 File Offset: 0x005E7B74
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323533, XrefRangeEnd = 323538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17008187 RID: 33159
			// (get) Token: 0x0601957F RID: 103807 RVA: 0x005E99A8 File Offset: 0x005E7BA8
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06019580 RID: 103808 RVA: 0x005E99E8 File Offset: 0x005E7BE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323538, XrefRangeEnd = 323547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<ScorePlort> System_Collections_Generic_IEnumerable_ScorePlort__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_ScorePlort__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ScorePlort_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<ScorePlort>>(intPtr3) : null;
			}

			// Token: 0x06019581 RID: 103809 RVA: 0x005E9A28 File Offset: 0x005E7C28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06019582 RID: 103810 RVA: 0x000D3D77 File Offset: 0x000D1F77
			public _GetSinks_d__16(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700817F RID: 33151
			// (get) Token: 0x06019583 RID: 103811 RVA: 0x005E9A68 File Offset: 0x005E7C68
			// (set) Token: 0x06019584 RID: 103812 RVA: 0x000D3D80 File Offset: 0x000D1F80
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17008180 RID: 33152
			// (get) Token: 0x06019585 RID: 103813 RVA: 0x005E9A90 File Offset: 0x005E7C90
			// (set) Token: 0x06019586 RID: 103814 RVA: 0x000D3D9B File Offset: 0x000D1F9B
			public unsafe ScorePlort __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScorePlort>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008181 RID: 33153
			// (get) Token: 0x06019587 RID: 103815 RVA: 0x005E9AC0 File Offset: 0x005E7CC0
			// (set) Token: 0x06019588 RID: 103816 RVA: 0x000D3DBA File Offset: 0x000D1FBA
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x17008182 RID: 33154
			// (get) Token: 0x06019589 RID: 103817 RVA: 0x005E9AE8 File Offset: 0x005E7CE8
			// (set) Token: 0x0601958A RID: 103818 RVA: 0x000D3DD5 File Offset: 0x000D1FD5
			public unsafe RanchDroneSinkProgramPlortMarket __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramPlortMarket>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008183 RID: 33155
			// (get) Token: 0x0601958B RID: 103819 RVA: 0x005E9B18 File Offset: 0x005E7D18
			// (set) Token: 0x0601958C RID: 103820 RVA: 0x000D3DF4 File Offset: 0x000D1FF4
			public unsafe IdentifiableType id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr_id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr_id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008184 RID: 33156
			// (get) Token: 0x0601958D RID: 103821 RVA: 0x005E9B48 File Offset: 0x005E7D48
			// (set) Token: 0x0601958E RID: 103822 RVA: 0x000D3E13 File Offset: 0x000D2013
			public unsafe IdentifiableType __3__id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___3__id);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___3__id), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008185 RID: 33157
			// (get) Token: 0x0601958F RID: 103823 RVA: 0x005E9B78 File Offset: 0x005E7D78
			// (set) Token: 0x06019590 RID: 103824 RVA: 0x000D3E32 File Offset: 0x000D2032
			public unsafe IEnumerator<ScorePlort> __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<ScorePlort>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetSinks_d__16.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010608 RID: 67080
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04010609 RID: 67081
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0401060A RID: 67082
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x0401060B RID: 67083
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0401060C RID: 67084
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x0401060D RID: 67085
			private static readonly IntPtr NativeFieldInfoPtr___3__id;

			// Token: 0x0401060E RID: 67086
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x0401060F RID: 67087
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04010610 RID: 67088
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010611 RID: 67089
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04010612 RID: 67090
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x04010613 RID: 67091
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_ScorePlort__get_Current_Private_Virtual_Final_New_get_ScorePlort_0;

			// Token: 0x04010614 RID: 67092
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010615 RID: 67093
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04010616 RID: 67094
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_ScorePlort__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_ScorePlort_0;

			// Token: 0x04010617 RID: 67095
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x020017CE RID: 6094
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSinkProgramPlortMarket+<GetTargetOrientations>d__20")]
		public sealed class _GetTargetOrientations_d__20 : Il2CppSystem.Object
		{
			// Token: 0x06019591 RID: 103825 RVA: 0x005E9BA8 File Offset: 0x005E7DA8
			// Note: this type is marked as 'beforefieldinit'.
			static _GetTargetOrientations_d__20()
			{
				Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket>.NativeClassPtr, "<GetTargetOrientations>d__20");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr);
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, "<>1__state");
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, "<>2__current");
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___l__initialThreadId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, "<>l__initialThreadId");
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, "<>4__this");
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr_sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, "sink");
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___3__sink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, "<>3__sink");
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, 100694793);
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, 100694794);
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, 100694795);
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, 100694796);
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, 100694797);
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, 100694798);
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, 100694799);
				RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr, 100694800);
			}

			// Token: 0x06019592 RID: 103826 RVA: 0x005E9CEC File Offset: 0x005E7EEC
			[CallerCount(75)]
			[CachedScanResults(RefRangeStart = 28709, RefRangeEnd = 28784, XrefRangeStart = 28709, XrefRangeEnd = 28784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetTargetOrientations_d__20(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019593 RID: 103827 RVA: 0x005E9D34 File Offset: 0x005E7F34
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019594 RID: 103828 RVA: 0x005E9D68 File Offset: 0x005E7F68
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323547, XrefRangeEnd = 323552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700818E RID: 33166
			// (get) Token: 0x06019595 RID: 103829 RVA: 0x005E9DA4 File Offset: 0x005E7FA4
			public unsafe Orientation Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr3) : null;
				}
			}

			// Token: 0x06019596 RID: 103830 RVA: 0x005E9DE4 File Offset: 0x005E7FE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323552, XrefRangeEnd = 323557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700818F RID: 33167
			// (get) Token: 0x06019597 RID: 103831 RVA: 0x005E9E18 File Offset: 0x005E8018
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06019598 RID: 103832 RVA: 0x005E9E58 File Offset: 0x005E8058
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 323557, XrefRangeEnd = 323566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<Orientation> System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<Orientation>>(intPtr3) : null;
			}

			// Token: 0x06019599 RID: 103833 RVA: 0x005E9E98 File Offset: 0x005E8098
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x0601959A RID: 103834 RVA: 0x000D3E51 File Offset: 0x000D2051
			public _GetTargetOrientations_d__20(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008188 RID: 33160
			// (get) Token: 0x0601959B RID: 103835 RVA: 0x005E9ED8 File Offset: 0x005E80D8
			// (set) Token: 0x0601959C RID: 103836 RVA: 0x000D3E5A File Offset: 0x000D205A
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x17008189 RID: 33161
			// (get) Token: 0x0601959D RID: 103837 RVA: 0x005E9F00 File Offset: 0x005E8100
			// (set) Token: 0x0601959E RID: 103838 RVA: 0x000D3E75 File Offset: 0x000D2075
			public unsafe Orientation __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Orientation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700818A RID: 33162
			// (get) Token: 0x0601959F RID: 103839 RVA: 0x005E9F30 File Offset: 0x005E8130
			// (set) Token: 0x060195A0 RID: 103840 RVA: 0x000D3E94 File Offset: 0x000D2094
			public unsafe int __l__initialThreadId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___l__initialThreadId);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___l__initialThreadId)) = value;
				}
			}

			// Token: 0x1700818B RID: 33163
			// (get) Token: 0x060195A1 RID: 103841 RVA: 0x005E9F58 File Offset: 0x005E8158
			// (set) Token: 0x060195A2 RID: 103842 RVA: 0x000D3EAF File Offset: 0x000D20AF
			public unsafe RanchDroneSinkProgramPlortMarket __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneSinkProgramPlortMarket>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700818C RID: 33164
			// (get) Token: 0x060195A3 RID: 103843 RVA: 0x005E9F88 File Offset: 0x005E8188
			// (set) Token: 0x060195A4 RID: 103844 RVA: 0x000D3ECE File Offset: 0x000D20CE
			public unsafe ScorePlort sink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr_sink);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScorePlort>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr_sink), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700818D RID: 33165
			// (get) Token: 0x060195A5 RID: 103845 RVA: 0x005E9FB8 File Offset: 0x005E81B8
			// (set) Token: 0x060195A6 RID: 103846 RVA: 0x000D3EED File Offset: 0x000D20ED
			public unsafe ScorePlort __3__sink
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___3__sink);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ScorePlort>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSinkProgramPlortMarket._GetTargetOrientations_d__20.NativeFieldInfoPtr___3__sink), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010618 RID: 67096
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04010619 RID: 67097
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0401061A RID: 67098
			private static readonly IntPtr NativeFieldInfoPtr___l__initialThreadId;

			// Token: 0x0401061B RID: 67099
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0401061C RID: 67100
			private static readonly IntPtr NativeFieldInfoPtr_sink;

			// Token: 0x0401061D RID: 67101
			private static readonly IntPtr NativeFieldInfoPtr___3__sink;

			// Token: 0x0401061E RID: 67102
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0401061F RID: 67103
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010620 RID: 67104
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04010621 RID: 67105
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_MonomiPark_SlimeRancher_Drone_Orientation__get_Current_Private_Virtual_Final_New_get_Orientation_0;

			// Token: 0x04010622 RID: 67106
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010623 RID: 67107
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04010624 RID: 67108
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_MonomiPark_SlimeRancher_Drone_Orientation__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_Orientation_0;

			// Token: 0x04010625 RID: 67109
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}
	}
}
