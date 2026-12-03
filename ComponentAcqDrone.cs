using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Splines;
using Il2CppMonomiPark.SlimeRancher.UI;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BDA RID: 3034
	public class ComponentAcqDrone : Identifiable
	{
		// Token: 0x0600F6F7 RID: 63223 RVA: 0x003FB878 File Offset: 0x003F9A78
		// Note: this type is marked as 'beforefieldinit'.
		static ComponentAcqDrone()
		{
			Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ComponentAcqDrone");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr);
			ComponentAcqDrone.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, "_model");
			ComponentAcqDrone.NativeFieldInfoPtr__componentAcquisitionDroneController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, "_componentAcquisitionDroneController");
			ComponentAcqDrone.NativeFieldInfoPtr__uiInteractable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, "_uiInteractable");
			ComponentAcqDrone.NativeFieldInfoPtr__animator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, "_animator");
			ComponentAcqDrone.NativeFieldInfoPtr__awardHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, "_awardHash");
			ComponentAcqDrone.NativeFieldInfoPtr__beforeDespawnDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, "_beforeDespawnDelay");
			ComponentAcqDrone.NativeFieldInfoPtr__audioPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, "_audioPointSource");
			ComponentAcqDrone.NativeFieldInfoPtr__audioMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, "_audioMetadata");
			ComponentAcqDrone.NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, 100693673);
			ComponentAcqDrone.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ComponentAcqDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, 100693674);
			ComponentAcqDrone.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ComponentAcqDroneModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, 100693675);
			ComponentAcqDrone.NativeMethodInfoPtr_DeSpawn_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, 100693676);
			ComponentAcqDrone.NativeMethodInfoPtr_GetSpawnerId_Public_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, 100693677);
			ComponentAcqDrone.NativeMethodInfoPtr_Init_Public_Void_ExplorerDroneMoveMetadata_Single_Int32_Boolean_Boolean_List_1_Spline_TreasurePod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, 100693678);
			ComponentAcqDrone.NativeMethodInfoPtr_Award_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, 100693679);
			ComponentAcqDrone.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, 100693680);
		}

		// Token: 0x0600F6F8 RID: 63224 RVA: 0x003FB9E8 File Offset: 0x003F9BE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314592, XrefRangeEnd = 314593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ActorId GetActorId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDrone.NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F6F9 RID: 63225 RVA: 0x003FBA30 File Offset: 0x003F9C30
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(ComponentAcqDroneModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ComponentAcqDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F6FA RID: 63226 RVA: 0x003FBA74 File Offset: 0x003F9C74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(ComponentAcqDroneModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ComponentAcqDroneModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F6FB RID: 63227 RVA: 0x003FBAB8 File Offset: 0x003F9CB8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 314605, RefRangeEnd = 314607, XrefRangeStart = 314593, XrefRangeEnd = 314605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeSpawn()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone.NativeMethodInfoPtr_DeSpawn_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F6FC RID: 63228 RVA: 0x003FBAEC File Offset: 0x003F9CEC
		[CallerCount(0)]
		public unsafe string GetSpawnerId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone.NativeMethodInfoPtr_GetSpawnerId_Public_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600F6FD RID: 63229 RVA: 0x003FBB24 File Offset: 0x003F9D24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314607, XrefRangeEnd = 314632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(ExplorerDroneMoveMetadata moveMetadata, float droneWaitTime, int numberOfRandomPointsToWaitAt, bool shouldLoop, bool shouldDisableHibernation, List<Spline> splines, TreasurePod treasurePod)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(moveMetadata);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref droneWaitTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numberOfRandomPointsToWaitAt;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shouldLoop;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shouldDisableHibernation;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(splines);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(treasurePod);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone.NativeMethodInfoPtr_Init_Public_Void_ExplorerDroneMoveMetadata_Single_Int32_Boolean_Boolean_List_1_Spline_TreasurePod_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F6FE RID: 63230 RVA: 0x003FBBC4 File Offset: 0x003F9DC4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 314637, RefRangeEnd = 314638, XrefRangeStart = 314632, XrefRangeEnd = 314637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator Award()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone.NativeMethodInfoPtr_Award_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600F6FF RID: 63231 RVA: 0x003FBC04 File Offset: 0x003F9E04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314638, XrefRangeEnd = 314645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComponentAcqDrone() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F700 RID: 63232 RVA: 0x000848E9 File Offset: 0x00082AE9
		public ComponentAcqDrone(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004F8A RID: 20362
		// (get) Token: 0x0600F701 RID: 63233 RVA: 0x003FBC40 File Offset: 0x003F9E40
		// (set) Token: 0x0600F702 RID: 63234 RVA: 0x000848F2 File Offset: 0x00082AF2
		public unsafe ComponentAcqDroneModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentAcqDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F8B RID: 20363
		// (get) Token: 0x0600F703 RID: 63235 RVA: 0x003FBC70 File Offset: 0x003F9E70
		// (set) Token: 0x0600F704 RID: 63236 RVA: 0x00084911 File Offset: 0x00082B11
		public unsafe ComponentAcquisitionDroneController _componentAcquisitionDroneController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__componentAcquisitionDroneController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentAcquisitionDroneController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__componentAcquisitionDroneController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F8C RID: 20364
		// (get) Token: 0x0600F705 RID: 63237 RVA: 0x003FBCA0 File Offset: 0x003F9EA0
		// (set) Token: 0x0600F706 RID: 63238 RVA: 0x00084930 File Offset: 0x00082B30
		public unsafe ComponentAcquisitionDroneUIInteractable _uiInteractable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__uiInteractable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentAcquisitionDroneUIInteractable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__uiInteractable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F8D RID: 20365
		// (get) Token: 0x0600F707 RID: 63239 RVA: 0x003FBCD0 File Offset: 0x003F9ED0
		// (set) Token: 0x0600F708 RID: 63240 RVA: 0x0008494F File Offset: 0x00082B4F
		public unsafe Animator _animator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__animator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__animator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F8E RID: 20366
		// (get) Token: 0x0600F709 RID: 63241 RVA: 0x003FBD00 File Offset: 0x003F9F00
		// (set) Token: 0x0600F70A RID: 63242 RVA: 0x0008496E File Offset: 0x00082B6E
		public unsafe int _awardHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__awardHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__awardHash)) = value;
			}
		}

		// Token: 0x17004F8F RID: 20367
		// (get) Token: 0x0600F70B RID: 63243 RVA: 0x003FBD28 File Offset: 0x003F9F28
		// (set) Token: 0x0600F70C RID: 63244 RVA: 0x00084989 File Offset: 0x00082B89
		public unsafe float _beforeDespawnDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__beforeDespawnDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__beforeDespawnDelay)) = value;
			}
		}

		// Token: 0x17004F90 RID: 20368
		// (get) Token: 0x0600F70D RID: 63245 RVA: 0x003FBD50 File Offset: 0x003F9F50
		// (set) Token: 0x0600F70E RID: 63246 RVA: 0x000849A4 File Offset: 0x00082BA4
		public unsafe SECTR_PointSource _audioPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__audioPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__audioPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F91 RID: 20369
		// (get) Token: 0x0600F70F RID: 63247 RVA: 0x003FBD80 File Offset: 0x003F9F80
		// (set) Token: 0x0600F710 RID: 63248 RVA: 0x000849C3 File Offset: 0x00082BC3
		public unsafe GhostDroneAudioMetadata _audioMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__audioMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GhostDroneAudioMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone.NativeFieldInfoPtr__audioMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A04D RID: 41037
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x0400A04E RID: 41038
		private static readonly IntPtr NativeFieldInfoPtr__componentAcquisitionDroneController;

		// Token: 0x0400A04F RID: 41039
		private static readonly IntPtr NativeFieldInfoPtr__uiInteractable;

		// Token: 0x0400A050 RID: 41040
		private static readonly IntPtr NativeFieldInfoPtr__animator;

		// Token: 0x0400A051 RID: 41041
		private static readonly IntPtr NativeFieldInfoPtr__awardHash;

		// Token: 0x0400A052 RID: 41042
		private static readonly IntPtr NativeFieldInfoPtr__beforeDespawnDelay;

		// Token: 0x0400A053 RID: 41043
		private static readonly IntPtr NativeFieldInfoPtr__audioPointSource;

		// Token: 0x0400A054 RID: 41044
		private static readonly IntPtr NativeFieldInfoPtr__audioMetadata;

		// Token: 0x0400A055 RID: 41045
		private static readonly IntPtr NativeMethodInfoPtr_GetActorId_Public_Virtual_ActorId_0;

		// Token: 0x0400A056 RID: 41046
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_ComponentAcqDroneModel_0;

		// Token: 0x0400A057 RID: 41047
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_ComponentAcqDroneModel_0;

		// Token: 0x0400A058 RID: 41048
		private static readonly IntPtr NativeMethodInfoPtr_DeSpawn_Public_Void_0;

		// Token: 0x0400A059 RID: 41049
		private static readonly IntPtr NativeMethodInfoPtr_GetSpawnerId_Public_String_0;

		// Token: 0x0400A05A RID: 41050
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_ExplorerDroneMoveMetadata_Single_Int32_Boolean_Boolean_List_1_Spline_TreasurePod_0;

		// Token: 0x0400A05B RID: 41051
		private static readonly IntPtr NativeMethodInfoPtr_Award_Public_IEnumerator_0;

		// Token: 0x0400A05C RID: 41052
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001775 RID: 6005
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.ComponentAcqDrone+<Award>d__14")]
		public sealed class _Award_d__14 : Il2CppSystem.Object
		{
			// Token: 0x060192A3 RID: 103075 RVA: 0x005E13F8 File Offset: 0x005DF5F8
			// Note: this type is marked as 'beforefieldinit'.
			static _Award_d__14()
			{
				Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ComponentAcqDrone>.NativeClassPtr, "<Award>d__14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr);
				ComponentAcqDrone._Award_d__14.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr, "<>1__state");
				ComponentAcqDrone._Award_d__14.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr, "<>2__current");
				ComponentAcqDrone._Award_d__14.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr, "<>4__this");
				ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr, 100693681);
				ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr, 100693682);
				ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr, 100693683);
				ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr, 100693684);
				ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr, 100693685);
				ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr, 100693686);
			}

			// Token: 0x060192A4 RID: 103076 RVA: 0x005E14D8 File Offset: 0x005DF6D8
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _Award_d__14(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComponentAcqDrone._Award_d__14>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192A5 RID: 103077 RVA: 0x005E1520 File Offset: 0x005DF720
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192A6 RID: 103078 RVA: 0x005E1554 File Offset: 0x005DF754
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314575, XrefRangeEnd = 314587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170080CF RID: 32975
			// (get) Token: 0x060192A7 RID: 103079 RVA: 0x005E1590 File Offset: 0x005DF790
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060192A8 RID: 103080 RVA: 0x005E15D0 File Offset: 0x005DF7D0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314587, XrefRangeEnd = 314592, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170080D0 RID: 32976
			// (get) Token: 0x060192A9 RID: 103081 RVA: 0x005E1604 File Offset: 0x005DF804
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDrone._Award_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060192AA RID: 103082 RVA: 0x000D27DD File Offset: 0x000D09DD
			public _Award_d__14(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080CC RID: 32972
			// (get) Token: 0x060192AB RID: 103083 RVA: 0x005E1644 File Offset: 0x005DF844
			// (set) Token: 0x060192AC RID: 103084 RVA: 0x000D27E6 File Offset: 0x000D09E6
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone._Award_d__14.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone._Award_d__14.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x170080CD RID: 32973
			// (get) Token: 0x060192AD RID: 103085 RVA: 0x005E166C File Offset: 0x005DF86C
			// (set) Token: 0x060192AE RID: 103086 RVA: 0x000D2801 File Offset: 0x000D0A01
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone._Award_d__14.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone._Award_d__14.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080CE RID: 32974
			// (get) Token: 0x060192AF RID: 103087 RVA: 0x005E169C File Offset: 0x005DF89C
			// (set) Token: 0x060192B0 RID: 103088 RVA: 0x000D2820 File Offset: 0x000D0A20
			public unsafe ComponentAcqDrone __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone._Award_d__14.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentAcqDrone>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDrone._Award_d__14.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010431 RID: 66609
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x04010432 RID: 66610
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x04010433 RID: 66611
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x04010434 RID: 66612
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04010435 RID: 66613
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010436 RID: 66614
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04010437 RID: 66615
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04010438 RID: 66616
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04010439 RID: 66617
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
