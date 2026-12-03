using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Event;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using Il2CppMonomiPark.SlimeRancher.Splines;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BDB RID: 3035
	public class ComponentAcqDroneSpawner : IdHandler
	{
		// Token: 0x0600F711 RID: 63249 RVA: 0x003FBDB0 File Offset: 0x003F9FB0
		// Note: this type is marked as 'beforefieldinit'.
		static ComponentAcqDroneSpawner()
		{
			Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ComponentAcqDroneSpawner");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr);
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__sceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_sceneGroup");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__ident = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_ident");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__moveMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_moveMetadata");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__droneWaitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_droneWaitTime");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__numberOfRandomPointsToWaitAt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_numberOfRandomPointsToWaitAt");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__shouldLoopInsteadOfPingPong = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_shouldLoopInsteadOfPingPong");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__shouldDisableHibernation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_shouldDisableHibernation");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__eventDirector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_eventDirector");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__spawnQuery = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_spawnQuery");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__splines = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_splines");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_model");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__query = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_query");
			ComponentAcqDroneSpawner.NativeFieldInfoPtr__treasurePod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, "_treasurePod");
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693687);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693688);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_HandleSpawnQueryComplete_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693689);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_OnSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693690);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693691);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_InitDrone_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693692);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693693);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_InstantiateDroneModel_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693694);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693695);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_InitialDynamicObjectModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693696);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_InitialDynamicObjectModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693697);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr_SpawnDrone_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693698);
			ComponentAcqDroneSpawner.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr, 100693699);
		}

		// Token: 0x0600F712 RID: 63250 RVA: 0x003FBFE8 File Offset: 0x003FA1E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314645, XrefRangeEnd = 314649, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F713 RID: 63251 RVA: 0x003FC01C File Offset: 0x003FA21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314649, XrefRangeEnd = 314694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F714 RID: 63252 RVA: 0x003FC050 File Offset: 0x003FA250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314694, XrefRangeEnd = 314695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleSpawnQueryComplete(bool isSatisfied)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref isSatisfied;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_HandleSpawnQueryComplete_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F715 RID: 63253 RVA: 0x003FC090 File Offset: 0x003FA290
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314695, XrefRangeEnd = 314703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSceneGroupLoaded(SceneGroup scenegroup, Action<SceneLoadErrorData> onfail)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(scenegroup);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onfail);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_OnSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F716 RID: 63254 RVA: 0x003FC0E4 File Offset: 0x003FA2E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314703, XrefRangeEnd = 314709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F717 RID: 63255 RVA: 0x003FC118 File Offset: 0x003FA318
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 314761, RefRangeEnd = 314763, XrefRangeStart = 314709, XrefRangeEnd = 314761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitDrone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_InitDrone_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F718 RID: 63256 RVA: 0x003FC14C File Offset: 0x003FA34C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314763, XrefRangeEnd = 314792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F719 RID: 63257 RVA: 0x003FC180 File Offset: 0x003FA380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314792, XrefRangeEnd = 314814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InstantiateDroneModel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_InstantiateDroneModel_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F71A RID: 63258 RVA: 0x003FC1B4 File Offset: 0x003FA3B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314814, XrefRangeEnd = 314816, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string IdPrefix()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ComponentAcqDroneSpawner.NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600F71B RID: 63259 RVA: 0x003FC1F8 File Offset: 0x003FA3F8
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(InitialDynamicObjectModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_InitialDynamicObjectModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F71C RID: 63260 RVA: 0x003FC23C File Offset: 0x003FA43C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(InitialDynamicObjectModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_InitialDynamicObjectModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F71D RID: 63261 RVA: 0x003FC280 File Offset: 0x003FA480
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 314839, RefRangeEnd = 314843, XrefRangeStart = 314816, XrefRangeEnd = 314839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnDrone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr_SpawnDrone_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F71E RID: 63262 RVA: 0x003FC2B4 File Offset: 0x003FA4B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314843, XrefRangeEnd = 314844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComponentAcqDroneSpawner() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComponentAcqDroneSpawner>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcqDroneSpawner.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F71F RID: 63263 RVA: 0x000849E2 File Offset: 0x00082BE2
		public ComponentAcqDroneSpawner(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004F92 RID: 20370
		// (get) Token: 0x0600F720 RID: 63264 RVA: 0x003FC2F0 File Offset: 0x003FA4F0
		// (set) Token: 0x0600F721 RID: 63265 RVA: 0x000849EB File Offset: 0x00082BEB
		public unsafe SceneGroup _sceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__sceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__sceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F93 RID: 20371
		// (get) Token: 0x0600F722 RID: 63266 RVA: 0x003FC320 File Offset: 0x003FA520
		// (set) Token: 0x0600F723 RID: 63267 RVA: 0x00084A0A File Offset: 0x00082C0A
		public unsafe IdentifiableType _ident
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__ident);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__ident), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F94 RID: 20372
		// (get) Token: 0x0600F724 RID: 63268 RVA: 0x003FC350 File Offset: 0x003FA550
		// (set) Token: 0x0600F725 RID: 63269 RVA: 0x00084A29 File Offset: 0x00082C29
		public unsafe ExplorerDroneMoveMetadata _moveMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__moveMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneMoveMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__moveMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F95 RID: 20373
		// (get) Token: 0x0600F726 RID: 63270 RVA: 0x003FC380 File Offset: 0x003FA580
		// (set) Token: 0x0600F727 RID: 63271 RVA: 0x00084A48 File Offset: 0x00082C48
		public unsafe float _droneWaitTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__droneWaitTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__droneWaitTime)) = value;
			}
		}

		// Token: 0x17004F96 RID: 20374
		// (get) Token: 0x0600F728 RID: 63272 RVA: 0x003FC3A8 File Offset: 0x003FA5A8
		// (set) Token: 0x0600F729 RID: 63273 RVA: 0x00084A63 File Offset: 0x00082C63
		public unsafe int _numberOfRandomPointsToWaitAt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__numberOfRandomPointsToWaitAt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__numberOfRandomPointsToWaitAt)) = value;
			}
		}

		// Token: 0x17004F97 RID: 20375
		// (get) Token: 0x0600F72A RID: 63274 RVA: 0x003FC3D0 File Offset: 0x003FA5D0
		// (set) Token: 0x0600F72B RID: 63275 RVA: 0x00084A7E File Offset: 0x00082C7E
		public unsafe bool _shouldLoopInsteadOfPingPong
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__shouldLoopInsteadOfPingPong);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__shouldLoopInsteadOfPingPong)) = value;
			}
		}

		// Token: 0x17004F98 RID: 20376
		// (get) Token: 0x0600F72C RID: 63276 RVA: 0x003FC3F8 File Offset: 0x003FA5F8
		// (set) Token: 0x0600F72D RID: 63277 RVA: 0x00084A99 File Offset: 0x00082C99
		public unsafe bool _shouldDisableHibernation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__shouldDisableHibernation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__shouldDisableHibernation)) = value;
			}
		}

		// Token: 0x17004F99 RID: 20377
		// (get) Token: 0x0600F72E RID: 63278 RVA: 0x003FC420 File Offset: 0x003FA620
		// (set) Token: 0x0600F72F RID: 63279 RVA: 0x00084AB4 File Offset: 0x00082CB4
		public unsafe EventDirector _eventDirector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__eventDirector);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<EventDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__eventDirector), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F9A RID: 20378
		// (get) Token: 0x0600F730 RID: 63280 RVA: 0x003FC450 File Offset: 0x003FA650
		// (set) Token: 0x0600F731 RID: 63281 RVA: 0x00084AD3 File Offset: 0x00082CD3
		public unsafe CompositeQueryComponent _spawnQuery
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__spawnQuery);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CompositeQueryComponent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__spawnQuery), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F9B RID: 20379
		// (get) Token: 0x0600F732 RID: 63282 RVA: 0x003FC480 File Offset: 0x003FA680
		// (set) Token: 0x0600F733 RID: 63283 RVA: 0x00084AF2 File Offset: 0x00082CF2
		public unsafe List<Spline> _splines
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__splines);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Spline>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__splines), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F9C RID: 20380
		// (get) Token: 0x0600F734 RID: 63284 RVA: 0x003FC4B0 File Offset: 0x003FA6B0
		// (set) Token: 0x0600F735 RID: 63285 RVA: 0x00084B11 File Offset: 0x00082D11
		public unsafe InitialDynamicObjectModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<InitialDynamicObjectModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F9D RID: 20381
		// (get) Token: 0x0600F736 RID: 63286 RVA: 0x003FC4E0 File Offset: 0x003FA6E0
		// (set) Token: 0x0600F737 RID: 63287 RVA: 0x00084B30 File Offset: 0x00082D30
		public unsafe Query _query
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__query);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Query>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__query), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004F9E RID: 20382
		// (get) Token: 0x0600F738 RID: 63288 RVA: 0x003FC510 File Offset: 0x003FA710
		// (set) Token: 0x0600F739 RID: 63289 RVA: 0x00084B4F File Offset: 0x00082D4F
		public unsafe TreasurePod _treasurePod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__treasurePod);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TreasurePod>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcqDroneSpawner.NativeFieldInfoPtr__treasurePod), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A05D RID: 41053
		private static readonly IntPtr NativeFieldInfoPtr__sceneGroup;

		// Token: 0x0400A05E RID: 41054
		private static readonly IntPtr NativeFieldInfoPtr__ident;

		// Token: 0x0400A05F RID: 41055
		private static readonly IntPtr NativeFieldInfoPtr__moveMetadata;

		// Token: 0x0400A060 RID: 41056
		private static readonly IntPtr NativeFieldInfoPtr__droneWaitTime;

		// Token: 0x0400A061 RID: 41057
		private static readonly IntPtr NativeFieldInfoPtr__numberOfRandomPointsToWaitAt;

		// Token: 0x0400A062 RID: 41058
		private static readonly IntPtr NativeFieldInfoPtr__shouldLoopInsteadOfPingPong;

		// Token: 0x0400A063 RID: 41059
		private static readonly IntPtr NativeFieldInfoPtr__shouldDisableHibernation;

		// Token: 0x0400A064 RID: 41060
		private static readonly IntPtr NativeFieldInfoPtr__eventDirector;

		// Token: 0x0400A065 RID: 41061
		private static readonly IntPtr NativeFieldInfoPtr__spawnQuery;

		// Token: 0x0400A066 RID: 41062
		private static readonly IntPtr NativeFieldInfoPtr__splines;

		// Token: 0x0400A067 RID: 41063
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x0400A068 RID: 41064
		private static readonly IntPtr NativeFieldInfoPtr__query;

		// Token: 0x0400A069 RID: 41065
		private static readonly IntPtr NativeFieldInfoPtr__treasurePod;

		// Token: 0x0400A06A RID: 41066
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A06B RID: 41067
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400A06C RID: 41068
		private static readonly IntPtr NativeMethodInfoPtr_HandleSpawnQueryComplete_Private_Void_Boolean_0;

		// Token: 0x0400A06D RID: 41069
		private static readonly IntPtr NativeMethodInfoPtr_OnSceneGroupLoaded_Private_Void_SceneGroup_Action_1_SceneLoadErrorData_0;

		// Token: 0x0400A06E RID: 41070
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x0400A06F RID: 41071
		private static readonly IntPtr NativeMethodInfoPtr_InitDrone_Private_Void_0;

		// Token: 0x0400A070 RID: 41072
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x0400A071 RID: 41073
		private static readonly IntPtr NativeMethodInfoPtr_InstantiateDroneModel_Public_Void_0;

		// Token: 0x0400A072 RID: 41074
		private static readonly IntPtr NativeMethodInfoPtr_IdPrefix_Protected_Virtual_String_0;

		// Token: 0x0400A073 RID: 41075
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_InitialDynamicObjectModel_0;

		// Token: 0x0400A074 RID: 41076
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_InitialDynamicObjectModel_0;

		// Token: 0x0400A075 RID: 41077
		private static readonly IntPtr NativeMethodInfoPtr_SpawnDrone_Public_Void_0;

		// Token: 0x0400A076 RID: 41078
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
