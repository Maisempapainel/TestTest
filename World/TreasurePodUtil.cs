using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Player.Component;
using Il2CppMonomiPark.SlimeRancher.UI.Popup;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x0200044E RID: 1102
	public static class TreasurePodUtil : Il2CppSystem.Object
	{
		// Token: 0x06005FAB RID: 24491 RVA: 0x0020E350 File Offset: 0x0020C550
		// Note: this type is marked as 'beforefieldinit'.
		static TreasurePodUtil()
		{
			Il2CppClassPointerStore<TreasurePodUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "TreasurePodUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreasurePodUtil>.NativeClassPtr);
			TreasurePodUtil.NativeMethodInfoPtr_AwardPrizesDefault_Public_Static_IEnumerator_UpgradeComponent_GadgetDefinition_Il2CppReferenceArray_1_IdentifiableType_SlimeAppearance_SlimeDefinition_CellDirector_Single_Single_Transform_Vector3_Vector3_Queue_1_IdentifiableType_SECTR_AudioCue_GameObject_GameObject_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil>.NativeClassPtr, 100675638);
			TreasurePodUtil.NativeMethodInfoPtr_SpawnQueuedPrizeObjs_Public_Static_IEnumerator_Transform_Single_Vector3_Vector3_CellDirector_Queue_1_IdentifiableType_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil>.NativeClassPtr, 100675639);
		}

		// Token: 0x06005FAC RID: 24492 RVA: 0x0020E3A8 File Offset: 0x0020C5A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 141734, RefRangeEnd = 141735, XrefRangeStart = 141719, XrefRangeEnd = 141734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator AwardPrizesDefault(UpgradeComponent upgradeComponent, GadgetDefinition blueprint, Il2CppReferenceArray<IdentifiableType> spawnObjs, SlimeAppearance unlockedSlimeAppearance, SlimeDefinition unlockedSlimeAppearanceDef, CellDirector cellDirector, float openDelay, float itemGapDelay, Transform origin, Vector3 ejectOff, Vector3 ejectVel, Queue<IdentifiableType> modelSpawnQueue, SECTR_AudioCue spawnObjCue, GameObject afterOpenFX, GameObject coroutineOwner, bool suppressPediaUnlockNotification)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)16) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(upgradeComponent);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(blueprint);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawnObjs);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(unlockedSlimeAppearance);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(unlockedSlimeAppearanceDef);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cellDirector);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref openDelay;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref itemGapDelay;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(origin);
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ejectOff;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ejectVel;
			ptr[checked(unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(modelSpawnQueue);
			ptr[checked(unchecked((UIntPtr)12) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawnObjCue);
			ptr[checked(unchecked((UIntPtr)13) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(afterOpenFX);
			ptr[checked(unchecked((UIntPtr)14) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(coroutineOwner);
			ptr[checked(unchecked((UIntPtr)15) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref suppressPediaUnlockNotification;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil.NativeMethodInfoPtr_AwardPrizesDefault_Public_Static_IEnumerator_UpgradeComponent_GadgetDefinition_Il2CppReferenceArray_1_IdentifiableType_SlimeAppearance_SlimeDefinition_CellDirector_Single_Single_Transform_Vector3_Vector3_Queue_1_IdentifiableType_SECTR_AudioCue_GameObject_GameObject_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06005FAD RID: 24493 RVA: 0x0020E4F8 File Offset: 0x0020C6F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141735, XrefRangeEnd = 141743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator SpawnQueuedPrizeObjs(Transform origin, float itemGapDelay, Vector3 ejectOff, Vector3 ejectVel, CellDirector cellDirector, Queue<IdentifiableType> modelSpawnQueue, SECTR_AudioCue spawnObjCue)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(origin);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref itemGapDelay;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ejectOff;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ejectVel;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cellDirector);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(modelSpawnQueue);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawnObjCue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil.NativeMethodInfoPtr_SpawnQueuedPrizeObjs_Public_Static_IEnumerator_Transform_Single_Vector3_Vector3_CellDirector_Queue_1_IdentifiableType_SECTR_AudioCue_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06005FAE RID: 24494 RVA: 0x0003422B File Offset: 0x0003242B
		public TreasurePodUtil(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x04003E7F RID: 15999
		private static readonly IntPtr NativeMethodInfoPtr_AwardPrizesDefault_Public_Static_IEnumerator_UpgradeComponent_GadgetDefinition_Il2CppReferenceArray_1_IdentifiableType_SlimeAppearance_SlimeDefinition_CellDirector_Single_Single_Transform_Vector3_Vector3_Queue_1_IdentifiableType_SECTR_AudioCue_GameObject_GameObject_Boolean_0;

		// Token: 0x04003E80 RID: 16000
		private static readonly IntPtr NativeMethodInfoPtr_SpawnQueuedPrizeObjs_Public_Static_IEnumerator_Transform_Single_Vector3_Vector3_CellDirector_Queue_1_IdentifiableType_SECTR_AudioCue_0;

		// Token: 0x0200136A RID: 4970
		[ObfuscatedName("MonomiPark.SlimeRancher.World.TreasurePodUtil+<AwardPrizesDefault>d__0")]
		public sealed class _AwardPrizesDefault_d__0 : Il2CppSystem.Object
		{
			// Token: 0x06016535 RID: 91445 RVA: 0x005576F4 File Offset: 0x005558F4
			// Note: this type is marked as 'beforefieldinit'.
			static _AwardPrizesDefault_d__0()
			{
				Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreasurePodUtil>.NativeClassPtr, "<AwardPrizesDefault>d__0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr);
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "<>1__state");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "<>2__current");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_upgradeComponent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "upgradeComponent");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_blueprint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "blueprint");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_spawnObjs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "spawnObjs");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_unlockedSlimeAppearance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "unlockedSlimeAppearance");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_unlockedSlimeAppearanceDef = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "unlockedSlimeAppearanceDef");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_modelSpawnQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "modelSpawnQueue");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_openDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "openDelay");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_afterOpenFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "afterOpenFX");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_origin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "origin");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_suppressPediaUnlockNotification = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "suppressPediaUnlockNotification");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_itemGapDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "itemGapDelay");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_coroutineOwner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "coroutineOwner");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_ejectOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "ejectOff");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_ejectVel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "ejectVel");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_cellDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "cellDirector");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_spawnObjCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "spawnObjCue");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr__pediaDirector_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "<pediaDirector>5__2");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr__slimeAppearanceDirector_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "<slimeAppearanceDirector>5__3");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr__popupDir_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, "<popupDir>5__4");
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, 100675640);
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, 100675641);
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, 100675642);
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, 100675643);
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, 100675644);
				TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr, 100675645);
			}

			// Token: 0x06016536 RID: 91446 RVA: 0x0055793C File Offset: 0x00555B3C
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _AwardPrizesDefault_d__0(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreasurePodUtil._AwardPrizesDefault_d__0>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016537 RID: 91447 RVA: 0x00557984 File Offset: 0x00555B84
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016538 RID: 91448 RVA: 0x005579B8 File Offset: 0x00555BB8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141651, XrefRangeEnd = 141674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170073DD RID: 29661
			// (get) Token: 0x06016539 RID: 91449 RVA: 0x005579F4 File Offset: 0x00555BF4
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601653A RID: 91450 RVA: 0x00557A34 File Offset: 0x00555C34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141674, XrefRangeEnd = 141679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170073DE RID: 29662
			// (get) Token: 0x0601653B RID: 91451 RVA: 0x00557A68 File Offset: 0x00555C68
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._AwardPrizesDefault_d__0.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601653C RID: 91452 RVA: 0x000BDB10 File Offset: 0x000BBD10
			public _AwardPrizesDefault_d__0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073C8 RID: 29640
			// (get) Token: 0x0601653D RID: 91453 RVA: 0x00557AA8 File Offset: 0x00555CA8
			// (set) Token: 0x0601653E RID: 91454 RVA: 0x000BDB19 File Offset: 0x000BBD19
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170073C9 RID: 29641
			// (get) Token: 0x0601653F RID: 91455 RVA: 0x00557AD0 File Offset: 0x00555CD0
			// (set) Token: 0x06016540 RID: 91456 RVA: 0x000BDB34 File Offset: 0x000BBD34
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073CA RID: 29642
			// (get) Token: 0x06016541 RID: 91457 RVA: 0x00557B00 File Offset: 0x00555D00
			// (set) Token: 0x06016542 RID: 91458 RVA: 0x000BDB53 File Offset: 0x000BBD53
			public unsafe UpgradeComponent upgradeComponent
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_upgradeComponent);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UpgradeComponent>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_upgradeComponent), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073CB RID: 29643
			// (get) Token: 0x06016543 RID: 91459 RVA: 0x00557B30 File Offset: 0x00555D30
			// (set) Token: 0x06016544 RID: 91460 RVA: 0x000BDB72 File Offset: 0x000BBD72
			public unsafe GadgetDefinition blueprint
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_blueprint);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_blueprint), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073CC RID: 29644
			// (get) Token: 0x06016545 RID: 91461 RVA: 0x00557B60 File Offset: 0x00555D60
			// (set) Token: 0x06016546 RID: 91462 RVA: 0x000BDB91 File Offset: 0x000BBD91
			public unsafe Il2CppReferenceArray<IdentifiableType> spawnObjs
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_spawnObjs);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_spawnObjs), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073CD RID: 29645
			// (get) Token: 0x06016547 RID: 91463 RVA: 0x00557B90 File Offset: 0x00555D90
			// (set) Token: 0x06016548 RID: 91464 RVA: 0x000BDBB0 File Offset: 0x000BBDB0
			public unsafe SlimeAppearance unlockedSlimeAppearance
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_unlockedSlimeAppearance);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeAppearance>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_unlockedSlimeAppearance), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073CE RID: 29646
			// (get) Token: 0x06016549 RID: 91465 RVA: 0x00557BC0 File Offset: 0x00555DC0
			// (set) Token: 0x0601654A RID: 91466 RVA: 0x000BDBCF File Offset: 0x000BBDCF
			public unsafe SlimeDefinition unlockedSlimeAppearanceDef
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_unlockedSlimeAppearanceDef);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeDefinition>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_unlockedSlimeAppearanceDef), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073CF RID: 29647
			// (get) Token: 0x0601654B RID: 91467 RVA: 0x00557BF0 File Offset: 0x00555DF0
			// (set) Token: 0x0601654C RID: 91468 RVA: 0x000BDBEE File Offset: 0x000BBDEE
			public unsafe Queue<IdentifiableType> modelSpawnQueue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_modelSpawnQueue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_modelSpawnQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073D0 RID: 29648
			// (get) Token: 0x0601654D RID: 91469 RVA: 0x00557C20 File Offset: 0x00555E20
			// (set) Token: 0x0601654E RID: 91470 RVA: 0x000BDC0D File Offset: 0x000BBE0D
			public unsafe float openDelay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_openDelay);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_openDelay)) = value;
				}
			}

			// Token: 0x170073D1 RID: 29649
			// (get) Token: 0x0601654F RID: 91471 RVA: 0x00557C48 File Offset: 0x00555E48
			// (set) Token: 0x06016550 RID: 91472 RVA: 0x000BDC28 File Offset: 0x000BBE28
			public unsafe GameObject afterOpenFX
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_afterOpenFX);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_afterOpenFX), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073D2 RID: 29650
			// (get) Token: 0x06016551 RID: 91473 RVA: 0x00557C78 File Offset: 0x00555E78
			// (set) Token: 0x06016552 RID: 91474 RVA: 0x000BDC47 File Offset: 0x000BBE47
			public unsafe Transform origin
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_origin);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_origin), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073D3 RID: 29651
			// (get) Token: 0x06016553 RID: 91475 RVA: 0x00557CA8 File Offset: 0x00555EA8
			// (set) Token: 0x06016554 RID: 91476 RVA: 0x000BDC66 File Offset: 0x000BBE66
			public unsafe bool suppressPediaUnlockNotification
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_suppressPediaUnlockNotification);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_suppressPediaUnlockNotification)) = value;
				}
			}

			// Token: 0x170073D4 RID: 29652
			// (get) Token: 0x06016555 RID: 91477 RVA: 0x00557CD0 File Offset: 0x00555ED0
			// (set) Token: 0x06016556 RID: 91478 RVA: 0x000BDC81 File Offset: 0x000BBE81
			public unsafe float itemGapDelay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_itemGapDelay);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_itemGapDelay)) = value;
				}
			}

			// Token: 0x170073D5 RID: 29653
			// (get) Token: 0x06016557 RID: 91479 RVA: 0x00557CF8 File Offset: 0x00555EF8
			// (set) Token: 0x06016558 RID: 91480 RVA: 0x000BDC9C File Offset: 0x000BBE9C
			public unsafe GameObject coroutineOwner
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_coroutineOwner);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_coroutineOwner), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073D6 RID: 29654
			// (get) Token: 0x06016559 RID: 91481 RVA: 0x00557D28 File Offset: 0x00555F28
			// (set) Token: 0x0601655A RID: 91482 RVA: 0x000BDCBB File Offset: 0x000BBEBB
			public unsafe Vector3 ejectOff
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_ejectOff);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_ejectOff)) = value;
				}
			}

			// Token: 0x170073D7 RID: 29655
			// (get) Token: 0x0601655B RID: 91483 RVA: 0x00557D50 File Offset: 0x00555F50
			// (set) Token: 0x0601655C RID: 91484 RVA: 0x000BDCD6 File Offset: 0x000BBED6
			public unsafe Vector3 ejectVel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_ejectVel);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_ejectVel)) = value;
				}
			}

			// Token: 0x170073D8 RID: 29656
			// (get) Token: 0x0601655D RID: 91485 RVA: 0x00557D78 File Offset: 0x00555F78
			// (set) Token: 0x0601655E RID: 91486 RVA: 0x000BDCF1 File Offset: 0x000BBEF1
			public unsafe CellDirector cellDirector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_cellDirector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CellDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_cellDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073D9 RID: 29657
			// (get) Token: 0x0601655F RID: 91487 RVA: 0x00557DA8 File Offset: 0x00555FA8
			// (set) Token: 0x06016560 RID: 91488 RVA: 0x000BDD10 File Offset: 0x000BBF10
			public unsafe SECTR_AudioCue spawnObjCue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_spawnObjCue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr_spawnObjCue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073DA RID: 29658
			// (get) Token: 0x06016561 RID: 91489 RVA: 0x00557DD8 File Offset: 0x00555FD8
			// (set) Token: 0x06016562 RID: 91490 RVA: 0x000BDD2F File Offset: 0x000BBF2F
			public unsafe PediaDirector _pediaDirector_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr__pediaDirector_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr__pediaDirector_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073DB RID: 29659
			// (get) Token: 0x06016563 RID: 91491 RVA: 0x00557E08 File Offset: 0x00556008
			// (set) Token: 0x06016564 RID: 91492 RVA: 0x000BDD4E File Offset: 0x000BBF4E
			public unsafe SlimeAppearanceDirector _slimeAppearanceDirector_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr__slimeAppearanceDirector_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SlimeAppearanceDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr__slimeAppearanceDirector_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073DC RID: 29660
			// (get) Token: 0x06016565 RID: 91493 RVA: 0x00557E38 File Offset: 0x00556038
			// (set) Token: 0x06016566 RID: 91494 RVA: 0x000BDD6D File Offset: 0x000BBF6D
			public unsafe PopupDirector _popupDir_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr__popupDir_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PopupDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._AwardPrizesDefault_d__0.NativeFieldInfoPtr__popupDir_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E86E RID: 59502
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400E86F RID: 59503
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400E870 RID: 59504
			private static readonly IntPtr NativeFieldInfoPtr_upgradeComponent;

			// Token: 0x0400E871 RID: 59505
			private static readonly IntPtr NativeFieldInfoPtr_blueprint;

			// Token: 0x0400E872 RID: 59506
			private static readonly IntPtr NativeFieldInfoPtr_spawnObjs;

			// Token: 0x0400E873 RID: 59507
			private static readonly IntPtr NativeFieldInfoPtr_unlockedSlimeAppearance;

			// Token: 0x0400E874 RID: 59508
			private static readonly IntPtr NativeFieldInfoPtr_unlockedSlimeAppearanceDef;

			// Token: 0x0400E875 RID: 59509
			private static readonly IntPtr NativeFieldInfoPtr_modelSpawnQueue;

			// Token: 0x0400E876 RID: 59510
			private static readonly IntPtr NativeFieldInfoPtr_openDelay;

			// Token: 0x0400E877 RID: 59511
			private static readonly IntPtr NativeFieldInfoPtr_afterOpenFX;

			// Token: 0x0400E878 RID: 59512
			private static readonly IntPtr NativeFieldInfoPtr_origin;

			// Token: 0x0400E879 RID: 59513
			private static readonly IntPtr NativeFieldInfoPtr_suppressPediaUnlockNotification;

			// Token: 0x0400E87A RID: 59514
			private static readonly IntPtr NativeFieldInfoPtr_itemGapDelay;

			// Token: 0x0400E87B RID: 59515
			private static readonly IntPtr NativeFieldInfoPtr_coroutineOwner;

			// Token: 0x0400E87C RID: 59516
			private static readonly IntPtr NativeFieldInfoPtr_ejectOff;

			// Token: 0x0400E87D RID: 59517
			private static readonly IntPtr NativeFieldInfoPtr_ejectVel;

			// Token: 0x0400E87E RID: 59518
			private static readonly IntPtr NativeFieldInfoPtr_cellDirector;

			// Token: 0x0400E87F RID: 59519
			private static readonly IntPtr NativeFieldInfoPtr_spawnObjCue;

			// Token: 0x0400E880 RID: 59520
			private static readonly IntPtr NativeFieldInfoPtr__pediaDirector_5__2;

			// Token: 0x0400E881 RID: 59521
			private static readonly IntPtr NativeFieldInfoPtr__slimeAppearanceDirector_5__3;

			// Token: 0x0400E882 RID: 59522
			private static readonly IntPtr NativeFieldInfoPtr__popupDir_5__4;

			// Token: 0x0400E883 RID: 59523
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400E884 RID: 59524
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E885 RID: 59525
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400E886 RID: 59526
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400E887 RID: 59527
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E888 RID: 59528
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x0200136B RID: 4971
		[ObfuscatedName("MonomiPark.SlimeRancher.World.TreasurePodUtil+<SpawnQueuedPrizeObjs>d__1")]
		public sealed class _SpawnQueuedPrizeObjs_d__1 : Il2CppSystem.Object
		{
			// Token: 0x06016567 RID: 91495 RVA: 0x00557E68 File Offset: 0x00556068
			// Note: this type is marked as 'beforefieldinit'.
			static _SpawnQueuedPrizeObjs_d__1()
			{
				Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TreasurePodUtil>.NativeClassPtr, "<SpawnQueuedPrizeObjs>d__1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr);
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, "<>1__state");
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, "<>2__current");
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_itemGapDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, "itemGapDelay");
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_origin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, "origin");
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_ejectOff = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, "ejectOff");
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_modelSpawnQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, "modelSpawnQueue");
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_cellDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, "cellDirector");
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_ejectVel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, "ejectVel");
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_spawnObjCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, "spawnObjCue");
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr__ejectPos_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, "<ejectPos>5__2");
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, 100675646);
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, 100675647);
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, 100675648);
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, 100675649);
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, 100675650);
				TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr, 100675651);
			}

			// Token: 0x06016568 RID: 91496 RVA: 0x00557FD4 File Offset: 0x005561D4
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _SpawnQueuedPrizeObjs_d__1(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TreasurePodUtil._SpawnQueuedPrizeObjs_d__1>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06016569 RID: 91497 RVA: 0x0055801C File Offset: 0x0055621C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601656A RID: 91498 RVA: 0x00558050 File Offset: 0x00556250
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141679, XrefRangeEnd = 141714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170073E9 RID: 29673
			// (get) Token: 0x0601656B RID: 91499 RVA: 0x0055808C File Offset: 0x0055628C
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601656C RID: 91500 RVA: 0x005580CC File Offset: 0x005562CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141714, XrefRangeEnd = 141719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170073EA RID: 29674
			// (get) Token: 0x0601656D RID: 91501 RVA: 0x00558100 File Offset: 0x00556300
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601656E RID: 91502 RVA: 0x000BDD8C File Offset: 0x000BBF8C
			public _SpawnQueuedPrizeObjs_d__1(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073DF RID: 29663
			// (get) Token: 0x0601656F RID: 91503 RVA: 0x00558140 File Offset: 0x00556340
			// (set) Token: 0x06016570 RID: 91504 RVA: 0x000BDD95 File Offset: 0x000BBF95
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170073E0 RID: 29664
			// (get) Token: 0x06016571 RID: 91505 RVA: 0x00558168 File Offset: 0x00556368
			// (set) Token: 0x06016572 RID: 91506 RVA: 0x000BDDB0 File Offset: 0x000BBFB0
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073E1 RID: 29665
			// (get) Token: 0x06016573 RID: 91507 RVA: 0x00558198 File Offset: 0x00556398
			// (set) Token: 0x06016574 RID: 91508 RVA: 0x000BDDCF File Offset: 0x000BBFCF
			public unsafe float itemGapDelay
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_itemGapDelay);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_itemGapDelay)) = value;
				}
			}

			// Token: 0x170073E2 RID: 29666
			// (get) Token: 0x06016575 RID: 91509 RVA: 0x005581C0 File Offset: 0x005563C0
			// (set) Token: 0x06016576 RID: 91510 RVA: 0x000BDDEA File Offset: 0x000BBFEA
			public unsafe Transform origin
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_origin);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_origin), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073E3 RID: 29667
			// (get) Token: 0x06016577 RID: 91511 RVA: 0x005581F0 File Offset: 0x005563F0
			// (set) Token: 0x06016578 RID: 91512 RVA: 0x000BDE09 File Offset: 0x000BC009
			public unsafe Vector3 ejectOff
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_ejectOff);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_ejectOff)) = value;
				}
			}

			// Token: 0x170073E4 RID: 29668
			// (get) Token: 0x06016579 RID: 91513 RVA: 0x00558218 File Offset: 0x00556418
			// (set) Token: 0x0601657A RID: 91514 RVA: 0x000BDE24 File Offset: 0x000BC024
			public unsafe Queue<IdentifiableType> modelSpawnQueue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_modelSpawnQueue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_modelSpawnQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073E5 RID: 29669
			// (get) Token: 0x0601657B RID: 91515 RVA: 0x00558248 File Offset: 0x00556448
			// (set) Token: 0x0601657C RID: 91516 RVA: 0x000BDE43 File Offset: 0x000BC043
			public unsafe CellDirector cellDirector
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_cellDirector);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CellDirector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_cellDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073E6 RID: 29670
			// (get) Token: 0x0601657D RID: 91517 RVA: 0x00558278 File Offset: 0x00556478
			// (set) Token: 0x0601657E RID: 91518 RVA: 0x000BDE62 File Offset: 0x000BC062
			public unsafe Vector3 ejectVel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_ejectVel);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_ejectVel)) = value;
				}
			}

			// Token: 0x170073E7 RID: 29671
			// (get) Token: 0x0601657F RID: 91519 RVA: 0x005582A0 File Offset: 0x005564A0
			// (set) Token: 0x06016580 RID: 91520 RVA: 0x000BDE7D File Offset: 0x000BC07D
			public unsafe SECTR_AudioCue spawnObjCue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_spawnObjCue);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr_spawnObjCue), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073E8 RID: 29672
			// (get) Token: 0x06016581 RID: 91521 RVA: 0x005582D0 File Offset: 0x005564D0
			// (set) Token: 0x06016582 RID: 91522 RVA: 0x000BDE9C File Offset: 0x000BC09C
			public unsafe Vector3 _ejectPos_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr__ejectPos_5__2);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TreasurePodUtil._SpawnQueuedPrizeObjs_d__1.NativeFieldInfoPtr__ejectPos_5__2)) = value;
				}
			}

			// Token: 0x0400E889 RID: 59529
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400E88A RID: 59530
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400E88B RID: 59531
			private static readonly IntPtr NativeFieldInfoPtr_itemGapDelay;

			// Token: 0x0400E88C RID: 59532
			private static readonly IntPtr NativeFieldInfoPtr_origin;

			// Token: 0x0400E88D RID: 59533
			private static readonly IntPtr NativeFieldInfoPtr_ejectOff;

			// Token: 0x0400E88E RID: 59534
			private static readonly IntPtr NativeFieldInfoPtr_modelSpawnQueue;

			// Token: 0x0400E88F RID: 59535
			private static readonly IntPtr NativeFieldInfoPtr_cellDirector;

			// Token: 0x0400E890 RID: 59536
			private static readonly IntPtr NativeFieldInfoPtr_ejectVel;

			// Token: 0x0400E891 RID: 59537
			private static readonly IntPtr NativeFieldInfoPtr_spawnObjCue;

			// Token: 0x0400E892 RID: 59538
			private static readonly IntPtr NativeFieldInfoPtr__ejectPos_5__2;

			// Token: 0x0400E893 RID: 59539
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400E894 RID: 59540
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E895 RID: 59541
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400E896 RID: 59542
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400E897 RID: 59543
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400E898 RID: 59544
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
