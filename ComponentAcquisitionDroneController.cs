using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppMonomiPark.SlimeRancher.Splines;
using Il2CppMonomiPark.SlimeRancher.UI;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Text;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BDC RID: 3036
	public class ComponentAcquisitionDroneController : MonoBehaviour
	{
		// Token: 0x0600F73A RID: 63290 RVA: 0x003FC540 File Offset: 0x003FA740
		// Note: this type is marked as 'beforefieldinit'.
		static ComponentAcquisitionDroneController()
		{
			Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "ComponentAcquisitionDroneController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr);
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__audioMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_audioMetadata");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__phasePointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_phasePointSource");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__pulsingPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_pulsingPointSource");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__renderers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_renderers");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__pulsingVFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_pulsingVFX");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__awarded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_awarded");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__moveMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_moveMetadata");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__droneWaitTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_droneWaitTime");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__numberOfWaitPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_numberOfWaitPoints");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__shouldLoopInsteadOfPingPong = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_shouldLoopInsteadOfPingPong");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__splines = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_splines");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__isInitialized = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_isInitialized");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__isMoving = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_isMoving");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__evenlyDistributedPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_evenlyDistributedPoints");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__waitPoints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_waitPoints");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__currentWaitPointIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_currentWaitPointIndex");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__isDestinationWaitPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_isDestinationWaitPoint");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__startPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_startPoint");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__destinationPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_destinationPoint");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__destinationPointIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_destinationPointIndex");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__arriveRadiusSqr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_arriveRadiusSqr");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__arriveVelocityMagSqr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_arriveVelocityMagSqr");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_model");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__droneRigidbody = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_droneRigidbody");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__regionMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_regionMember");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__animator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_animator");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__moveHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_moveHash");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__flourishHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_flourishHash");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__phaseValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_phaseValue");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__materials = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_materials");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__phaseTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_phaseTimer");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__uiInteractable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_uiInteractable");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__audioPointSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_audioPointSource");
			ComponentAcquisitionDroneController.NativeFieldInfoPtr__stringBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "_stringBuilder");
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693700);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_Init_Public_Void_ComponentAcqDroneModel_ExplorerDroneMoveMetadata_Single_Int32_Boolean_Boolean_List_1_Spline_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693701);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_RandomizeWaitPoints_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693702);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_SetAwarded_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693703);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_FixedUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693704);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693705);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_DroneMovementUpdate_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693706);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_DroneWaitingUpdate_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693707);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_GetNextPathAndBeginMoving_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693708);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_OnSplineEndReached_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693709);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_OnDestinationArrival_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693710);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693711);
			ComponentAcquisitionDroneController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, 100693712);
		}

		// Token: 0x0600F73B RID: 63291 RVA: 0x003FC91C File Offset: 0x003FAB1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 314844, XrefRangeEnd = 314894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F73C RID: 63292 RVA: 0x003FC950 File Offset: 0x003FAB50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 314997, RefRangeEnd = 314999, XrefRangeStart = 314894, XrefRangeEnd = 314997, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(ComponentAcqDroneModel model, ExplorerDroneMoveMetadata moveMetadata, float droneWaitTime, int numberOfRandomPointsToWaitAt, bool shouldLoop, bool shouldDisableHibernation, List<Spline> splines)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveMetadata);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref droneWaitTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref numberOfRandomPointsToWaitAt;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shouldLoop;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shouldDisableHibernation;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(splines);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_Init_Public_Void_ComponentAcqDroneModel_ExplorerDroneMoveMetadata_Single_Int32_Boolean_Boolean_List_1_Spline_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F73D RID: 63293 RVA: 0x003FC9F0 File Offset: 0x003FABF0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 315173, RefRangeEnd = 315177, XrefRangeStart = 314999, XrefRangeEnd = 315173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RandomizeWaitPoints(bool reverseOrder = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref reverseOrder;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_RandomizeWaitPoints_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F73E RID: 63294 RVA: 0x003FCA30 File Offset: 0x003FAC30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315192, RefRangeEnd = 315193, XrefRangeStart = 315177, XrefRangeEnd = 315192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAwarded(bool newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_SetAwarded_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F73F RID: 63295 RVA: 0x003FCA70 File Offset: 0x003FAC70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315193, XrefRangeEnd = 315211, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_FixedUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F740 RID: 63296 RVA: 0x003FCAA4 File Offset: 0x003FACA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315211, XrefRangeEnd = 315230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F741 RID: 63297 RVA: 0x003FCAD8 File Offset: 0x003FACD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315237, RefRangeEnd = 315238, XrefRangeStart = 315230, XrefRangeEnd = 315237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DroneMovementUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_DroneMovementUpdate_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F742 RID: 63298 RVA: 0x003FCB18 File Offset: 0x003FAD18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315238, XrefRangeEnd = 315239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DroneWaitingUpdate(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_DroneWaitingUpdate_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F743 RID: 63299 RVA: 0x003FCB58 File Offset: 0x003FAD58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 315285, RefRangeEnd = 315287, XrefRangeStart = 315239, XrefRangeEnd = 315285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetNextPathAndBeginMoving()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_GetNextPathAndBeginMoving_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F744 RID: 63300 RVA: 0x003FCB8C File Offset: 0x003FAD8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 315316, RefRangeEnd = 315318, XrefRangeStart = 315287, XrefRangeEnd = 315316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSplineEndReached()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_OnSplineEndReached_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F745 RID: 63301 RVA: 0x003FCBC0 File Offset: 0x003FADC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 315352, RefRangeEnd = 315353, XrefRangeStart = 315318, XrefRangeEnd = 315352, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestinationArrival()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_OnDestinationArrival_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F746 RID: 63302 RVA: 0x003FCBF4 File Offset: 0x003FADF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315353, XrefRangeEnd = 315368, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetDebugHUDText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600F747 RID: 63303 RVA: 0x003FCC2C File Offset: 0x003FAE2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 315368, XrefRangeEnd = 315416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComponentAcquisitionDroneController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F748 RID: 63304 RVA: 0x00084B6E File Offset: 0x00082D6E
		public ComponentAcquisitionDroneController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004F9F RID: 20383
		// (get) Token: 0x0600F749 RID: 63305 RVA: 0x003FCC68 File Offset: 0x003FAE68
		// (set) Token: 0x0600F74A RID: 63306 RVA: 0x00084B77 File Offset: 0x00082D77
		public unsafe GhostDroneAudioMetadata _audioMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__audioMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GhostDroneAudioMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__audioMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FA0 RID: 20384
		// (get) Token: 0x0600F74B RID: 63307 RVA: 0x003FCC98 File Offset: 0x003FAE98
		// (set) Token: 0x0600F74C RID: 63308 RVA: 0x00084B96 File Offset: 0x00082D96
		public unsafe SECTR_PointSource _phasePointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__phasePointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__phasePointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FA1 RID: 20385
		// (get) Token: 0x0600F74D RID: 63309 RVA: 0x003FCCC8 File Offset: 0x003FAEC8
		// (set) Token: 0x0600F74E RID: 63310 RVA: 0x00084BB5 File Offset: 0x00082DB5
		public unsafe SECTR_PointSource _pulsingPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__pulsingPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__pulsingPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FA2 RID: 20386
		// (get) Token: 0x0600F74F RID: 63311 RVA: 0x003FCCF8 File Offset: 0x003FAEF8
		// (set) Token: 0x0600F750 RID: 63312 RVA: 0x00084BD4 File Offset: 0x00082DD4
		public unsafe List<Renderer> _renderers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__renderers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Renderer>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__renderers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FA3 RID: 20387
		// (get) Token: 0x0600F751 RID: 63313 RVA: 0x003FCD28 File Offset: 0x003FAF28
		// (set) Token: 0x0600F752 RID: 63314 RVA: 0x00084BF3 File Offset: 0x00082DF3
		public unsafe List<ParticleSystem> _pulsingVFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__pulsingVFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ParticleSystem>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__pulsingVFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FA4 RID: 20388
		// (get) Token: 0x0600F753 RID: 63315 RVA: 0x003FCD58 File Offset: 0x003FAF58
		// (set) Token: 0x0600F754 RID: 63316 RVA: 0x00084C12 File Offset: 0x00082E12
		public unsafe bool _awarded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__awarded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__awarded)) = value;
			}
		}

		// Token: 0x17004FA5 RID: 20389
		// (get) Token: 0x0600F755 RID: 63317 RVA: 0x003FCD80 File Offset: 0x003FAF80
		// (set) Token: 0x0600F756 RID: 63318 RVA: 0x00084C2D File Offset: 0x00082E2D
		public unsafe ExplorerDroneMoveMetadata _moveMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__moveMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExplorerDroneMoveMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__moveMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FA6 RID: 20390
		// (get) Token: 0x0600F757 RID: 63319 RVA: 0x003FCDB0 File Offset: 0x003FAFB0
		// (set) Token: 0x0600F758 RID: 63320 RVA: 0x00084C4C File Offset: 0x00082E4C
		public unsafe float _droneWaitTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__droneWaitTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__droneWaitTime)) = value;
			}
		}

		// Token: 0x17004FA7 RID: 20391
		// (get) Token: 0x0600F759 RID: 63321 RVA: 0x003FCDD8 File Offset: 0x003FAFD8
		// (set) Token: 0x0600F75A RID: 63322 RVA: 0x00084C67 File Offset: 0x00082E67
		public unsafe int _numberOfWaitPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__numberOfWaitPoints);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__numberOfWaitPoints)) = value;
			}
		}

		// Token: 0x17004FA8 RID: 20392
		// (get) Token: 0x0600F75B RID: 63323 RVA: 0x003FCE00 File Offset: 0x003FB000
		// (set) Token: 0x0600F75C RID: 63324 RVA: 0x00084C82 File Offset: 0x00082E82
		public unsafe bool _shouldLoopInsteadOfPingPong
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__shouldLoopInsteadOfPingPong);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__shouldLoopInsteadOfPingPong)) = value;
			}
		}

		// Token: 0x17004FA9 RID: 20393
		// (get) Token: 0x0600F75D RID: 63325 RVA: 0x003FCE28 File Offset: 0x003FB028
		// (set) Token: 0x0600F75E RID: 63326 RVA: 0x00084C9D File Offset: 0x00082E9D
		public unsafe List<Spline> _splines
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__splines);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Spline>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__splines), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FAA RID: 20394
		// (get) Token: 0x0600F75F RID: 63327 RVA: 0x003FCE58 File Offset: 0x003FB058
		// (set) Token: 0x0600F760 RID: 63328 RVA: 0x00084CBC File Offset: 0x00082EBC
		public unsafe bool _isInitialized
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__isInitialized);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__isInitialized)) = value;
			}
		}

		// Token: 0x17004FAB RID: 20395
		// (get) Token: 0x0600F761 RID: 63329 RVA: 0x003FCE80 File Offset: 0x003FB080
		// (set) Token: 0x0600F762 RID: 63330 RVA: 0x00084CD7 File Offset: 0x00082ED7
		public unsafe bool _isMoving
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__isMoving);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__isMoving)) = value;
			}
		}

		// Token: 0x17004FAC RID: 20396
		// (get) Token: 0x0600F763 RID: 63331 RVA: 0x003FCEA8 File Offset: 0x003FB0A8
		// (set) Token: 0x0600F764 RID: 63332 RVA: 0x00084CF2 File Offset: 0x00082EF2
		public unsafe List<BezierCurve.Point> _evenlyDistributedPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__evenlyDistributedPoints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BezierCurve.Point>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__evenlyDistributedPoints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FAD RID: 20397
		// (get) Token: 0x0600F765 RID: 63333 RVA: 0x003FCED8 File Offset: 0x003FB0D8
		// (set) Token: 0x0600F766 RID: 63334 RVA: 0x00084D11 File Offset: 0x00082F11
		public unsafe List<BezierCurve.Point> _waitPoints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__waitPoints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BezierCurve.Point>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__waitPoints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FAE RID: 20398
		// (get) Token: 0x0600F767 RID: 63335 RVA: 0x003FCF08 File Offset: 0x003FB108
		// (set) Token: 0x0600F768 RID: 63336 RVA: 0x00084D30 File Offset: 0x00082F30
		public unsafe int _currentWaitPointIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__currentWaitPointIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__currentWaitPointIndex)) = value;
			}
		}

		// Token: 0x17004FAF RID: 20399
		// (get) Token: 0x0600F769 RID: 63337 RVA: 0x003FCF30 File Offset: 0x003FB130
		// (set) Token: 0x0600F76A RID: 63338 RVA: 0x00084D4B File Offset: 0x00082F4B
		public unsafe bool _isDestinationWaitPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__isDestinationWaitPoint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__isDestinationWaitPoint)) = value;
			}
		}

		// Token: 0x17004FB0 RID: 20400
		// (get) Token: 0x0600F76B RID: 63339 RVA: 0x003FCF58 File Offset: 0x003FB158
		// (set) Token: 0x0600F76C RID: 63340 RVA: 0x00084D66 File Offset: 0x00082F66
		public unsafe BezierCurve.Point _startPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__startPoint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__startPoint)) = value;
			}
		}

		// Token: 0x17004FB1 RID: 20401
		// (get) Token: 0x0600F76D RID: 63341 RVA: 0x003FCF80 File Offset: 0x003FB180
		// (set) Token: 0x0600F76E RID: 63342 RVA: 0x00084D81 File Offset: 0x00082F81
		public unsafe BezierCurve.Point _destinationPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__destinationPoint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__destinationPoint)) = value;
			}
		}

		// Token: 0x17004FB2 RID: 20402
		// (get) Token: 0x0600F76F RID: 63343 RVA: 0x003FCFA8 File Offset: 0x003FB1A8
		// (set) Token: 0x0600F770 RID: 63344 RVA: 0x00084D9C File Offset: 0x00082F9C
		public unsafe int _destinationPointIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__destinationPointIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__destinationPointIndex)) = value;
			}
		}

		// Token: 0x17004FB3 RID: 20403
		// (get) Token: 0x0600F771 RID: 63345 RVA: 0x003FCFD0 File Offset: 0x003FB1D0
		// (set) Token: 0x0600F772 RID: 63346 RVA: 0x00084DB7 File Offset: 0x00082FB7
		public unsafe float _arriveRadiusSqr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__arriveRadiusSqr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__arriveRadiusSqr)) = value;
			}
		}

		// Token: 0x17004FB4 RID: 20404
		// (get) Token: 0x0600F773 RID: 63347 RVA: 0x003FCFF8 File Offset: 0x003FB1F8
		// (set) Token: 0x0600F774 RID: 63348 RVA: 0x00084DD2 File Offset: 0x00082FD2
		public unsafe float _arriveVelocityMagSqr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__arriveVelocityMagSqr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__arriveVelocityMagSqr)) = value;
			}
		}

		// Token: 0x17004FB5 RID: 20405
		// (get) Token: 0x0600F775 RID: 63349 RVA: 0x003FD020 File Offset: 0x003FB220
		// (set) Token: 0x0600F776 RID: 63350 RVA: 0x00084DED File Offset: 0x00082FED
		public unsafe ComponentAcqDroneModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentAcqDroneModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FB6 RID: 20406
		// (get) Token: 0x0600F777 RID: 63351 RVA: 0x003FD050 File Offset: 0x003FB250
		// (set) Token: 0x0600F778 RID: 63352 RVA: 0x00084E0C File Offset: 0x0008300C
		public unsafe Rigidbody _droneRigidbody
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__droneRigidbody);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Rigidbody>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__droneRigidbody), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FB7 RID: 20407
		// (get) Token: 0x0600F779 RID: 63353 RVA: 0x003FD080 File Offset: 0x003FB280
		// (set) Token: 0x0600F77A RID: 63354 RVA: 0x00084E2B File Offset: 0x0008302B
		public unsafe RegionMember _regionMember
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__regionMember);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegionMember>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__regionMember), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FB8 RID: 20408
		// (get) Token: 0x0600F77B RID: 63355 RVA: 0x003FD0B0 File Offset: 0x003FB2B0
		// (set) Token: 0x0600F77C RID: 63356 RVA: 0x00084E4A File Offset: 0x0008304A
		public unsafe Animator _animator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__animator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__animator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FB9 RID: 20409
		// (get) Token: 0x0600F77D RID: 63357 RVA: 0x003FD0E0 File Offset: 0x003FB2E0
		// (set) Token: 0x0600F77E RID: 63358 RVA: 0x00084E69 File Offset: 0x00083069
		public unsafe int _moveHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__moveHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__moveHash)) = value;
			}
		}

		// Token: 0x17004FBA RID: 20410
		// (get) Token: 0x0600F77F RID: 63359 RVA: 0x003FD108 File Offset: 0x003FB308
		// (set) Token: 0x0600F780 RID: 63360 RVA: 0x00084E84 File Offset: 0x00083084
		public unsafe int _flourishHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__flourishHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__flourishHash)) = value;
			}
		}

		// Token: 0x17004FBB RID: 20411
		// (get) Token: 0x0600F781 RID: 63361 RVA: 0x003FD130 File Offset: 0x003FB330
		// (set) Token: 0x0600F782 RID: 63362 RVA: 0x00084E9F File Offset: 0x0008309F
		public unsafe int _phaseValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__phaseValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__phaseValue)) = value;
			}
		}

		// Token: 0x17004FBC RID: 20412
		// (get) Token: 0x0600F783 RID: 63363 RVA: 0x003FD158 File Offset: 0x003FB358
		// (set) Token: 0x0600F784 RID: 63364 RVA: 0x00084EBA File Offset: 0x000830BA
		public unsafe List<Material> _materials
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__materials);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__materials), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FBD RID: 20413
		// (get) Token: 0x0600F785 RID: 63365 RVA: 0x003FD188 File Offset: 0x003FB388
		// (set) Token: 0x0600F786 RID: 63366 RVA: 0x00084ED9 File Offset: 0x000830D9
		public unsafe float _phaseTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__phaseTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__phaseTimer)) = value;
			}
		}

		// Token: 0x17004FBE RID: 20414
		// (get) Token: 0x0600F787 RID: 63367 RVA: 0x003FD1B0 File Offset: 0x003FB3B0
		// (set) Token: 0x0600F788 RID: 63368 RVA: 0x00084EF4 File Offset: 0x000830F4
		public unsafe ComponentAcquisitionDroneUIInteractable _uiInteractable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__uiInteractable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentAcquisitionDroneUIInteractable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__uiInteractable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FBF RID: 20415
		// (get) Token: 0x0600F789 RID: 63369 RVA: 0x003FD1E0 File Offset: 0x003FB3E0
		// (set) Token: 0x0600F78A RID: 63370 RVA: 0x00084F13 File Offset: 0x00083113
		public unsafe SECTR_PointSource _audioPointSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__audioPointSource);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_PointSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__audioPointSource), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004FC0 RID: 20416
		// (get) Token: 0x0600F78B RID: 63371 RVA: 0x003FD210 File Offset: 0x003FB410
		// (set) Token: 0x0600F78C RID: 63372 RVA: 0x00084F32 File Offset: 0x00083132
		public unsafe StringBuilder _stringBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__stringBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComponentAcquisitionDroneController.NativeFieldInfoPtr__stringBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A077 RID: 41079
		private static readonly IntPtr NativeFieldInfoPtr__audioMetadata;

		// Token: 0x0400A078 RID: 41080
		private static readonly IntPtr NativeFieldInfoPtr__phasePointSource;

		// Token: 0x0400A079 RID: 41081
		private static readonly IntPtr NativeFieldInfoPtr__pulsingPointSource;

		// Token: 0x0400A07A RID: 41082
		private static readonly IntPtr NativeFieldInfoPtr__renderers;

		// Token: 0x0400A07B RID: 41083
		private static readonly IntPtr NativeFieldInfoPtr__pulsingVFX;

		// Token: 0x0400A07C RID: 41084
		private static readonly IntPtr NativeFieldInfoPtr__awarded;

		// Token: 0x0400A07D RID: 41085
		private static readonly IntPtr NativeFieldInfoPtr__moveMetadata;

		// Token: 0x0400A07E RID: 41086
		private static readonly IntPtr NativeFieldInfoPtr__droneWaitTime;

		// Token: 0x0400A07F RID: 41087
		private static readonly IntPtr NativeFieldInfoPtr__numberOfWaitPoints;

		// Token: 0x0400A080 RID: 41088
		private static readonly IntPtr NativeFieldInfoPtr__shouldLoopInsteadOfPingPong;

		// Token: 0x0400A081 RID: 41089
		private static readonly IntPtr NativeFieldInfoPtr__splines;

		// Token: 0x0400A082 RID: 41090
		private static readonly IntPtr NativeFieldInfoPtr__isInitialized;

		// Token: 0x0400A083 RID: 41091
		private static readonly IntPtr NativeFieldInfoPtr__isMoving;

		// Token: 0x0400A084 RID: 41092
		private static readonly IntPtr NativeFieldInfoPtr__evenlyDistributedPoints;

		// Token: 0x0400A085 RID: 41093
		private static readonly IntPtr NativeFieldInfoPtr__waitPoints;

		// Token: 0x0400A086 RID: 41094
		private static readonly IntPtr NativeFieldInfoPtr__currentWaitPointIndex;

		// Token: 0x0400A087 RID: 41095
		private static readonly IntPtr NativeFieldInfoPtr__isDestinationWaitPoint;

		// Token: 0x0400A088 RID: 41096
		private static readonly IntPtr NativeFieldInfoPtr__startPoint;

		// Token: 0x0400A089 RID: 41097
		private static readonly IntPtr NativeFieldInfoPtr__destinationPoint;

		// Token: 0x0400A08A RID: 41098
		private static readonly IntPtr NativeFieldInfoPtr__destinationPointIndex;

		// Token: 0x0400A08B RID: 41099
		private static readonly IntPtr NativeFieldInfoPtr__arriveRadiusSqr;

		// Token: 0x0400A08C RID: 41100
		private static readonly IntPtr NativeFieldInfoPtr__arriveVelocityMagSqr;

		// Token: 0x0400A08D RID: 41101
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x0400A08E RID: 41102
		private static readonly IntPtr NativeFieldInfoPtr__droneRigidbody;

		// Token: 0x0400A08F RID: 41103
		private static readonly IntPtr NativeFieldInfoPtr__regionMember;

		// Token: 0x0400A090 RID: 41104
		private static readonly IntPtr NativeFieldInfoPtr__animator;

		// Token: 0x0400A091 RID: 41105
		private static readonly IntPtr NativeFieldInfoPtr__moveHash;

		// Token: 0x0400A092 RID: 41106
		private static readonly IntPtr NativeFieldInfoPtr__flourishHash;

		// Token: 0x0400A093 RID: 41107
		private static readonly IntPtr NativeFieldInfoPtr__phaseValue;

		// Token: 0x0400A094 RID: 41108
		private static readonly IntPtr NativeFieldInfoPtr__materials;

		// Token: 0x0400A095 RID: 41109
		private static readonly IntPtr NativeFieldInfoPtr__phaseTimer;

		// Token: 0x0400A096 RID: 41110
		private static readonly IntPtr NativeFieldInfoPtr__uiInteractable;

		// Token: 0x0400A097 RID: 41111
		private static readonly IntPtr NativeFieldInfoPtr__audioPointSource;

		// Token: 0x0400A098 RID: 41112
		private static readonly IntPtr NativeFieldInfoPtr__stringBuilder;

		// Token: 0x0400A099 RID: 41113
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A09A RID: 41114
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_ComponentAcqDroneModel_ExplorerDroneMoveMetadata_Single_Int32_Boolean_Boolean_List_1_Spline_0;

		// Token: 0x0400A09B RID: 41115
		private static readonly IntPtr NativeMethodInfoPtr_RandomizeWaitPoints_Private_Void_Boolean_0;

		// Token: 0x0400A09C RID: 41116
		private static readonly IntPtr NativeMethodInfoPtr_SetAwarded_Public_Void_Boolean_0;

		// Token: 0x0400A09D RID: 41117
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Private_Void_0;

		// Token: 0x0400A09E RID: 41118
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400A09F RID: 41119
		private static readonly IntPtr NativeMethodInfoPtr_DroneMovementUpdate_Private_Void_Single_0;

		// Token: 0x0400A0A0 RID: 41120
		private static readonly IntPtr NativeMethodInfoPtr_DroneWaitingUpdate_Private_Void_Single_0;

		// Token: 0x0400A0A1 RID: 41121
		private static readonly IntPtr NativeMethodInfoPtr_GetNextPathAndBeginMoving_Private_Void_0;

		// Token: 0x0400A0A2 RID: 41122
		private static readonly IntPtr NativeMethodInfoPtr_OnSplineEndReached_Private_Void_0;

		// Token: 0x0400A0A3 RID: 41123
		private static readonly IntPtr NativeMethodInfoPtr_OnDestinationArrival_Private_Void_0;

		// Token: 0x0400A0A4 RID: 41124
		private static readonly IntPtr NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0;

		// Token: 0x0400A0A5 RID: 41125
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001776 RID: 6006
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.ComponentAcquisitionDroneController+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060192B1 RID: 103089 RVA: 0x005E16CC File Offset: 0x005DF8CC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<ComponentAcquisitionDroneController.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ComponentAcquisitionDroneController>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComponentAcquisitionDroneController.__c>.NativeClassPtr);
				ComponentAcquisitionDroneController.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController.__c>.NativeClassPtr, "<>9");
				ComponentAcquisitionDroneController.__c.NativeFieldInfoPtr___9__35_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComponentAcquisitionDroneController.__c>.NativeClassPtr, "<>9__35_0");
				ComponentAcquisitionDroneController.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController.__c>.NativeClassPtr, 100693714);
				ComponentAcquisitionDroneController.__c.NativeMethodInfoPtr__RandomizeWaitPoints_b__35_0_Internal_Single_ValueTuple_2_Int32_Point_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComponentAcquisitionDroneController.__c>.NativeClassPtr, 100693715);
			}

			// Token: 0x060192B2 RID: 103090 RVA: 0x005E1748 File Offset: 0x005DF948
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComponentAcquisitionDroneController.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192B3 RID: 103091 RVA: 0x005E1784 File Offset: 0x005DF984
			[CallerCount(0)]
			public unsafe float _RandomizeWaitPoints_b__35_0(ValueTuple<int, BezierCurve.Point> x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(x));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComponentAcquisitionDroneController.__c.NativeMethodInfoPtr__RandomizeWaitPoints_b__35_0_Internal_Single_ValueTuple_2_Int32_Point_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060192B4 RID: 103092 RVA: 0x000D283F File Offset: 0x000D0A3F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080D1 RID: 32977
			// (get) Token: 0x060192B5 RID: 103093 RVA: 0x005E17D8 File Offset: 0x005DF9D8
			// (set) Token: 0x060192B6 RID: 103094 RVA: 0x000D2848 File Offset: 0x000D0A48
			public unsafe static ComponentAcquisitionDroneController.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComponentAcquisitionDroneController.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ComponentAcquisitionDroneController.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComponentAcquisitionDroneController.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080D2 RID: 32978
			// (get) Token: 0x060192B7 RID: 103095 RVA: 0x005E1800 File Offset: 0x005DFA00
			// (set) Token: 0x060192B8 RID: 103096 RVA: 0x000D285A File Offset: 0x000D0A5A
			public unsafe static Func<ValueTuple<int, BezierCurve.Point>, float> __9__35_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ComponentAcquisitionDroneController.__c.NativeFieldInfoPtr___9__35_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ValueTuple<int, BezierCurve.Point>, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ComponentAcquisitionDroneController.__c.NativeFieldInfoPtr___9__35_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0401043A RID: 66618
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401043B RID: 66619
			private static readonly IntPtr NativeFieldInfoPtr___9__35_0;

			// Token: 0x0401043C RID: 66620
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401043D RID: 66621
			private static readonly IntPtr NativeMethodInfoPtr__RandomizeWaitPoints_b__35_0_Internal_Single_ValueTuple_2_Int32_Point_0;
		}
	}
}
