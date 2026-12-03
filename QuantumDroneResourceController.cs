using System;
using Il2Cpp;
using Il2CppDG.Tweening;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.SceneManagement;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C1A RID: 3098
	public class QuantumDroneResourceController : MonoBehaviour
	{
		// Token: 0x0600FD4C RID: 64844 RVA: 0x0040FB94 File Offset: 0x0040DD94
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDroneResourceController()
		{
			Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDroneResourceController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr);
			QuantumDroneResourceController.NativeFieldInfoPtr__effectTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectTransform");
			QuantumDroneResourceController.NativeFieldInfoPtr__effectCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectCurve");
			QuantumDroneResourceController.NativeFieldInfoPtr__effectScaleUpCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectScaleUpCurve");
			QuantumDroneResourceController.NativeFieldInfoPtr__resourceMeshFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_resourceMeshFilter");
			QuantumDroneResourceController.NativeFieldInfoPtr__parentTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_parentTransform");
			QuantumDroneResourceController.NativeFieldInfoPtr__effectLocalScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectLocalScale");
			QuantumDroneResourceController.NativeFieldInfoPtr__effectMaterialInstance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectMaterialInstance");
			QuantumDroneResourceController.NativeFieldInfoPtr__effectMeshFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectMeshFilter");
			QuantumDroneResourceController.NativeFieldInfoPtr__shouldReverseAnimation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_shouldReverseAnimation");
			QuantumDroneResourceController.NativeFieldInfoPtr__effectTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectTimer");
			QuantumDroneResourceController.NativeFieldInfoPtr__effectDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectDuration");
			QuantumDroneResourceController.NativeFieldInfoPtr__targetScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_targetScale");
			QuantumDroneResourceController.NativeFieldInfoPtr__effectAnimationValueID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectAnimationValueID");
			QuantumDroneResourceController.NativeFieldInfoPtr__effectSpherePivotOffsetID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectSpherePivotOffsetID");
			QuantumDroneResourceController.NativeFieldInfoPtr__effectSphereScaleID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_effectSphereScaleID");
			QuantumDroneResourceController.NativeFieldInfoPtr__shouldMoveAfterEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_shouldMoveAfterEffect");
			QuantumDroneResourceController.NativeFieldInfoPtr__endPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_endPos");
			QuantumDroneResourceController.NativeFieldInfoPtr__movementTimer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_movementTimer");
			QuantumDroneResourceController.NativeFieldInfoPtr__movementDuration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_movementDuration");
			QuantumDroneResourceController.NativeFieldInfoPtr__moveSeq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_moveSeq");
			QuantumDroneResourceController.NativeFieldInfoPtr__rotSeq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_rotSeq");
			QuantumDroneResourceController.NativeFieldInfoPtr__scaleSeq = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_scaleSeq");
			QuantumDroneResourceController.NativeFieldInfoPtr__objectToSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_objectToSpawn");
			QuantumDroneResourceController.NativeFieldInfoPtr__spawnSceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_spawnSceneGroup");
			QuantumDroneResourceController.NativeFieldInfoPtr__spawnObjectTValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_spawnObjectTValue");
			QuantumDroneResourceController.NativeFieldInfoPtr__spherePivotOffsetScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_spherePivotOffsetScale");
			QuantumDroneResourceController.NativeFieldInfoPtr__dematerializeCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_dematerializeCue");
			QuantumDroneResourceController.NativeFieldInfoPtr__warpCue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_warpCue");
			QuantumDroneResourceController.NativeFieldInfoPtr__quantumResourceState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, "_quantumResourceState");
			QuantumDroneResourceController.NativeMethodInfoPtr_Init_Public_Void_MeshFilter_Transform_Vector3_Vector3_Single_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694369);
			QuantumDroneResourceController.NativeMethodInfoPtr_StartDynamicGatherAnimation_Public_Void_Single_Single_SECTR_AudioCue_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694370);
			QuantumDroneResourceController.NativeMethodInfoPtr_StartDumpingAnimation_Public_Void_Single_GameObject_SceneGroup_Single_SECTR_AudioCue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694371);
			QuantumDroneResourceController.NativeMethodInfoPtr_StartEffectAnimation_Private_Void_Single_Boolean_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694372);
			QuantumDroneResourceController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694373);
			QuantumDroneResourceController.NativeMethodInfoPtr_UpdateEffectAnimation_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694374);
			QuantumDroneResourceController.NativeMethodInfoPtr_MoveToDrone_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694375);
			QuantumDroneResourceController.NativeMethodInfoPtr_UpdateMoveToDrone_Private_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694376);
			QuantumDroneResourceController.NativeMethodInfoPtr_SpawnObject_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694377);
			QuantumDroneResourceController.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694378);
			QuantumDroneResourceController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr, 100694379);
		}

		// Token: 0x0600FD4D RID: 64845 RVA: 0x0040FEE4 File Offset: 0x0040E0E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320707, RefRangeEnd = 320708, XrefRangeStart = 320667, XrefRangeEnd = 320707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(MeshFilter resourceMeshFilter, Transform parentTransform, Vector3 effectLocalScale, Vector3 spherePivotOffset, float sphereScale, Vector3 endPos)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(resourceMeshFilter);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parentTransform);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref effectLocalScale;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spherePivotOffset;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sphereScale;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endPos;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr_Init_Public_Void_MeshFilter_Transform_Vector3_Vector3_Single_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD4E RID: 64846 RVA: 0x0040FF70 File Offset: 0x0040E170
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320715, RefRangeEnd = 320716, XrefRangeStart = 320708, XrefRangeEnd = 320715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartDynamicGatherAnimation(float effectDuration, float movementDuration, SECTR_AudioCue dematerializeAudioCue, SECTR_AudioCue warpAudioCue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref effectDuration;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref movementDuration;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dematerializeAudioCue);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(warpAudioCue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr_StartDynamicGatherAnimation_Public_Void_Single_Single_SECTR_AudioCue_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD4F RID: 64847 RVA: 0x0040FFE4 File Offset: 0x0040E1E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320716, XrefRangeEnd = 320724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartDumpingAnimation(float effectDuration, GameObject objectToSpawn, SceneGroup spawnSceneGroup, float spawnObjectTValue, SECTR_AudioCue dematerializeAudioCue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref effectDuration;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(objectToSpawn);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(spawnSceneGroup);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spawnObjectTValue;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dematerializeAudioCue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr_StartDumpingAnimation_Public_Void_Single_GameObject_SceneGroup_Single_SECTR_AudioCue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD50 RID: 64848 RVA: 0x00410068 File Offset: 0x0040E268
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 320740, RefRangeEnd = 320742, XrefRangeStart = 320724, XrefRangeEnd = 320740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartEffectAnimation(float effectDuration, bool reverseAnimation = false, bool shouldMoveAfterEffect = true, float movementDuration = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref effectDuration;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref reverseAnimation;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref shouldMoveAfterEffect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref movementDuration;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr_StartEffectAnimation_Private_Void_Single_Boolean_Boolean_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD51 RID: 64849 RVA: 0x004100D0 File Offset: 0x0040E2D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320742, XrefRangeEnd = 320750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD52 RID: 64850 RVA: 0x00410104 File Offset: 0x0040E304
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320776, RefRangeEnd = 320777, XrefRangeStart = 320750, XrefRangeEnd = 320776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateEffectAnimation(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr_UpdateEffectAnimation_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD53 RID: 64851 RVA: 0x00410144 File Offset: 0x0040E344
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320814, RefRangeEnd = 320815, XrefRangeStart = 320777, XrefRangeEnd = 320814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MoveToDrone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr_MoveToDrone_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD54 RID: 64852 RVA: 0x00410178 File Offset: 0x0040E378
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320815, XrefRangeEnd = 320820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateMoveToDrone(float deltaTime)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref deltaTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr_UpdateMoveToDrone_Private_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD55 RID: 64853 RVA: 0x004101B8 File Offset: 0x0040E3B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 320840, RefRangeEnd = 320841, XrefRangeStart = 320820, XrefRangeEnd = 320840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnObject()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr_SpawnObject_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD56 RID: 64854 RVA: 0x004101EC File Offset: 0x0040E3EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320841, XrefRangeEnd = 320844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD57 RID: 64855 RVA: 0x00410220 File Offset: 0x0040E420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320844, XrefRangeEnd = 320860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDroneResourceController() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneResourceController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneResourceController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD58 RID: 64856 RVA: 0x000880BD File Offset: 0x000862BD
		public QuantumDroneResourceController(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170051D7 RID: 20951
		// (get) Token: 0x0600FD59 RID: 64857 RVA: 0x0041025C File Offset: 0x0040E45C
		// (set) Token: 0x0600FD5A RID: 64858 RVA: 0x000880C6 File Offset: 0x000862C6
		public unsafe Transform _effectTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051D8 RID: 20952
		// (get) Token: 0x0600FD5B RID: 64859 RVA: 0x0041028C File Offset: 0x0040E48C
		// (set) Token: 0x0600FD5C RID: 64860 RVA: 0x000880E5 File Offset: 0x000862E5
		public unsafe AnimationCurve _effectCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051D9 RID: 20953
		// (get) Token: 0x0600FD5D RID: 64861 RVA: 0x004102BC File Offset: 0x0040E4BC
		// (set) Token: 0x0600FD5E RID: 64862 RVA: 0x00088104 File Offset: 0x00086304
		public unsafe AnimationCurve _effectScaleUpCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectScaleUpCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectScaleUpCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051DA RID: 20954
		// (get) Token: 0x0600FD5F RID: 64863 RVA: 0x004102EC File Offset: 0x0040E4EC
		// (set) Token: 0x0600FD60 RID: 64864 RVA: 0x00088123 File Offset: 0x00086323
		public unsafe MeshFilter _resourceMeshFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__resourceMeshFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__resourceMeshFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051DB RID: 20955
		// (get) Token: 0x0600FD61 RID: 64865 RVA: 0x0041031C File Offset: 0x0040E51C
		// (set) Token: 0x0600FD62 RID: 64866 RVA: 0x00088142 File Offset: 0x00086342
		public unsafe Transform _parentTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__parentTransform);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__parentTransform), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051DC RID: 20956
		// (get) Token: 0x0600FD63 RID: 64867 RVA: 0x0041034C File Offset: 0x0040E54C
		// (set) Token: 0x0600FD64 RID: 64868 RVA: 0x00088161 File Offset: 0x00086361
		public unsafe Vector3 _effectLocalScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectLocalScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectLocalScale)) = value;
			}
		}

		// Token: 0x170051DD RID: 20957
		// (get) Token: 0x0600FD65 RID: 64869 RVA: 0x00410374 File Offset: 0x0040E574
		// (set) Token: 0x0600FD66 RID: 64870 RVA: 0x0008817C File Offset: 0x0008637C
		public unsafe Material _effectMaterialInstance
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectMaterialInstance);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectMaterialInstance), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051DE RID: 20958
		// (get) Token: 0x0600FD67 RID: 64871 RVA: 0x004103A4 File Offset: 0x0040E5A4
		// (set) Token: 0x0600FD68 RID: 64872 RVA: 0x0008819B File Offset: 0x0008639B
		public unsafe MeshFilter _effectMeshFilter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectMeshFilter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeshFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectMeshFilter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051DF RID: 20959
		// (get) Token: 0x0600FD69 RID: 64873 RVA: 0x004103D4 File Offset: 0x0040E5D4
		// (set) Token: 0x0600FD6A RID: 64874 RVA: 0x000881BA File Offset: 0x000863BA
		public unsafe bool _shouldReverseAnimation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__shouldReverseAnimation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__shouldReverseAnimation)) = value;
			}
		}

		// Token: 0x170051E0 RID: 20960
		// (get) Token: 0x0600FD6B RID: 64875 RVA: 0x004103FC File Offset: 0x0040E5FC
		// (set) Token: 0x0600FD6C RID: 64876 RVA: 0x000881D5 File Offset: 0x000863D5
		public unsafe float _effectTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectTimer)) = value;
			}
		}

		// Token: 0x170051E1 RID: 20961
		// (get) Token: 0x0600FD6D RID: 64877 RVA: 0x00410424 File Offset: 0x0040E624
		// (set) Token: 0x0600FD6E RID: 64878 RVA: 0x000881F0 File Offset: 0x000863F0
		public unsafe float _effectDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectDuration)) = value;
			}
		}

		// Token: 0x170051E2 RID: 20962
		// (get) Token: 0x0600FD6F RID: 64879 RVA: 0x0041044C File Offset: 0x0040E64C
		// (set) Token: 0x0600FD70 RID: 64880 RVA: 0x0008820B File Offset: 0x0008640B
		public unsafe Vector3 _targetScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__targetScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__targetScale)) = value;
			}
		}

		// Token: 0x170051E3 RID: 20963
		// (get) Token: 0x0600FD71 RID: 64881 RVA: 0x00410474 File Offset: 0x0040E674
		// (set) Token: 0x0600FD72 RID: 64882 RVA: 0x00088226 File Offset: 0x00086426
		public unsafe int _effectAnimationValueID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectAnimationValueID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectAnimationValueID)) = value;
			}
		}

		// Token: 0x170051E4 RID: 20964
		// (get) Token: 0x0600FD73 RID: 64883 RVA: 0x0041049C File Offset: 0x0040E69C
		// (set) Token: 0x0600FD74 RID: 64884 RVA: 0x00088241 File Offset: 0x00086441
		public unsafe int _effectSpherePivotOffsetID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectSpherePivotOffsetID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectSpherePivotOffsetID)) = value;
			}
		}

		// Token: 0x170051E5 RID: 20965
		// (get) Token: 0x0600FD75 RID: 64885 RVA: 0x004104C4 File Offset: 0x0040E6C4
		// (set) Token: 0x0600FD76 RID: 64886 RVA: 0x0008825C File Offset: 0x0008645C
		public unsafe int _effectSphereScaleID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectSphereScaleID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__effectSphereScaleID)) = value;
			}
		}

		// Token: 0x170051E6 RID: 20966
		// (get) Token: 0x0600FD77 RID: 64887 RVA: 0x004104EC File Offset: 0x0040E6EC
		// (set) Token: 0x0600FD78 RID: 64888 RVA: 0x00088277 File Offset: 0x00086477
		public unsafe bool _shouldMoveAfterEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__shouldMoveAfterEffect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__shouldMoveAfterEffect)) = value;
			}
		}

		// Token: 0x170051E7 RID: 20967
		// (get) Token: 0x0600FD79 RID: 64889 RVA: 0x00410514 File Offset: 0x0040E714
		// (set) Token: 0x0600FD7A RID: 64890 RVA: 0x00088292 File Offset: 0x00086492
		public unsafe Vector3 _endPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__endPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__endPos)) = value;
			}
		}

		// Token: 0x170051E8 RID: 20968
		// (get) Token: 0x0600FD7B RID: 64891 RVA: 0x0041053C File Offset: 0x0040E73C
		// (set) Token: 0x0600FD7C RID: 64892 RVA: 0x000882AD File Offset: 0x000864AD
		public unsafe float _movementTimer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__movementTimer);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__movementTimer)) = value;
			}
		}

		// Token: 0x170051E9 RID: 20969
		// (get) Token: 0x0600FD7D RID: 64893 RVA: 0x00410564 File Offset: 0x0040E764
		// (set) Token: 0x0600FD7E RID: 64894 RVA: 0x000882C8 File Offset: 0x000864C8
		public unsafe float _movementDuration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__movementDuration);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__movementDuration)) = value;
			}
		}

		// Token: 0x170051EA RID: 20970
		// (get) Token: 0x0600FD7F RID: 64895 RVA: 0x0041058C File Offset: 0x0040E78C
		// (set) Token: 0x0600FD80 RID: 64896 RVA: 0x000882E3 File Offset: 0x000864E3
		public unsafe Tweener _moveSeq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__moveSeq);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Tweener>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__moveSeq), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051EB RID: 20971
		// (get) Token: 0x0600FD81 RID: 64897 RVA: 0x004105BC File Offset: 0x0040E7BC
		// (set) Token: 0x0600FD82 RID: 64898 RVA: 0x00088302 File Offset: 0x00086502
		public unsafe Tweener _rotSeq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__rotSeq);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Tweener>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__rotSeq), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051EC RID: 20972
		// (get) Token: 0x0600FD83 RID: 64899 RVA: 0x004105EC File Offset: 0x0040E7EC
		// (set) Token: 0x0600FD84 RID: 64900 RVA: 0x00088321 File Offset: 0x00086521
		public unsafe Sequence _scaleSeq
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__scaleSeq);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sequence>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__scaleSeq), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051ED RID: 20973
		// (get) Token: 0x0600FD85 RID: 64901 RVA: 0x0041061C File Offset: 0x0040E81C
		// (set) Token: 0x0600FD86 RID: 64902 RVA: 0x00088340 File Offset: 0x00086540
		public unsafe GameObject _objectToSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__objectToSpawn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__objectToSpawn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051EE RID: 20974
		// (get) Token: 0x0600FD87 RID: 64903 RVA: 0x0041064C File Offset: 0x0040E84C
		// (set) Token: 0x0600FD88 RID: 64904 RVA: 0x0008835F File Offset: 0x0008655F
		public unsafe SceneGroup _spawnSceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__spawnSceneGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SceneGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__spawnSceneGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051EF RID: 20975
		// (get) Token: 0x0600FD89 RID: 64905 RVA: 0x0041067C File Offset: 0x0040E87C
		// (set) Token: 0x0600FD8A RID: 64906 RVA: 0x0008837E File Offset: 0x0008657E
		public unsafe float _spawnObjectTValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__spawnObjectTValue);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__spawnObjectTValue)) = value;
			}
		}

		// Token: 0x170051F0 RID: 20976
		// (get) Token: 0x0600FD8B RID: 64907 RVA: 0x004106A4 File Offset: 0x0040E8A4
		// (set) Token: 0x0600FD8C RID: 64908 RVA: 0x00088399 File Offset: 0x00086599
		public unsafe Vector3 _spherePivotOffsetScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__spherePivotOffsetScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__spherePivotOffsetScale)) = value;
			}
		}

		// Token: 0x170051F1 RID: 20977
		// (get) Token: 0x0600FD8D RID: 64909 RVA: 0x004106CC File Offset: 0x0040E8CC
		// (set) Token: 0x0600FD8E RID: 64910 RVA: 0x000883B4 File Offset: 0x000865B4
		public unsafe SECTR_AudioCue _dematerializeCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__dematerializeCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__dematerializeCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051F2 RID: 20978
		// (get) Token: 0x0600FD8F RID: 64911 RVA: 0x004106FC File Offset: 0x0040E8FC
		// (set) Token: 0x0600FD90 RID: 64912 RVA: 0x000883D3 File Offset: 0x000865D3
		public unsafe SECTR_AudioCue _warpCue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__warpCue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioCue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__warpCue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051F3 RID: 20979
		// (get) Token: 0x0600FD91 RID: 64913 RVA: 0x0041072C File Offset: 0x0040E92C
		// (set) Token: 0x0600FD92 RID: 64914 RVA: 0x000883F2 File Offset: 0x000865F2
		public unsafe QuantumDroneResourceController.QuantumResourceState _quantumResourceState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__quantumResourceState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneResourceController.NativeFieldInfoPtr__quantumResourceState)) = value;
			}
		}

		// Token: 0x0400A47C RID: 42108
		private static readonly IntPtr NativeFieldInfoPtr__effectTransform;

		// Token: 0x0400A47D RID: 42109
		private static readonly IntPtr NativeFieldInfoPtr__effectCurve;

		// Token: 0x0400A47E RID: 42110
		private static readonly IntPtr NativeFieldInfoPtr__effectScaleUpCurve;

		// Token: 0x0400A47F RID: 42111
		private static readonly IntPtr NativeFieldInfoPtr__resourceMeshFilter;

		// Token: 0x0400A480 RID: 42112
		private static readonly IntPtr NativeFieldInfoPtr__parentTransform;

		// Token: 0x0400A481 RID: 42113
		private static readonly IntPtr NativeFieldInfoPtr__effectLocalScale;

		// Token: 0x0400A482 RID: 42114
		private static readonly IntPtr NativeFieldInfoPtr__effectMaterialInstance;

		// Token: 0x0400A483 RID: 42115
		private static readonly IntPtr NativeFieldInfoPtr__effectMeshFilter;

		// Token: 0x0400A484 RID: 42116
		private static readonly IntPtr NativeFieldInfoPtr__shouldReverseAnimation;

		// Token: 0x0400A485 RID: 42117
		private static readonly IntPtr NativeFieldInfoPtr__effectTimer;

		// Token: 0x0400A486 RID: 42118
		private static readonly IntPtr NativeFieldInfoPtr__effectDuration;

		// Token: 0x0400A487 RID: 42119
		private static readonly IntPtr NativeFieldInfoPtr__targetScale;

		// Token: 0x0400A488 RID: 42120
		private static readonly IntPtr NativeFieldInfoPtr__effectAnimationValueID;

		// Token: 0x0400A489 RID: 42121
		private static readonly IntPtr NativeFieldInfoPtr__effectSpherePivotOffsetID;

		// Token: 0x0400A48A RID: 42122
		private static readonly IntPtr NativeFieldInfoPtr__effectSphereScaleID;

		// Token: 0x0400A48B RID: 42123
		private static readonly IntPtr NativeFieldInfoPtr__shouldMoveAfterEffect;

		// Token: 0x0400A48C RID: 42124
		private static readonly IntPtr NativeFieldInfoPtr__endPos;

		// Token: 0x0400A48D RID: 42125
		private static readonly IntPtr NativeFieldInfoPtr__movementTimer;

		// Token: 0x0400A48E RID: 42126
		private static readonly IntPtr NativeFieldInfoPtr__movementDuration;

		// Token: 0x0400A48F RID: 42127
		private static readonly IntPtr NativeFieldInfoPtr__moveSeq;

		// Token: 0x0400A490 RID: 42128
		private static readonly IntPtr NativeFieldInfoPtr__rotSeq;

		// Token: 0x0400A491 RID: 42129
		private static readonly IntPtr NativeFieldInfoPtr__scaleSeq;

		// Token: 0x0400A492 RID: 42130
		private static readonly IntPtr NativeFieldInfoPtr__objectToSpawn;

		// Token: 0x0400A493 RID: 42131
		private static readonly IntPtr NativeFieldInfoPtr__spawnSceneGroup;

		// Token: 0x0400A494 RID: 42132
		private static readonly IntPtr NativeFieldInfoPtr__spawnObjectTValue;

		// Token: 0x0400A495 RID: 42133
		private static readonly IntPtr NativeFieldInfoPtr__spherePivotOffsetScale;

		// Token: 0x0400A496 RID: 42134
		private static readonly IntPtr NativeFieldInfoPtr__dematerializeCue;

		// Token: 0x0400A497 RID: 42135
		private static readonly IntPtr NativeFieldInfoPtr__warpCue;

		// Token: 0x0400A498 RID: 42136
		private static readonly IntPtr NativeFieldInfoPtr__quantumResourceState;

		// Token: 0x0400A499 RID: 42137
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Void_MeshFilter_Transform_Vector3_Vector3_Single_Vector3_0;

		// Token: 0x0400A49A RID: 42138
		private static readonly IntPtr NativeMethodInfoPtr_StartDynamicGatherAnimation_Public_Void_Single_Single_SECTR_AudioCue_SECTR_AudioCue_0;

		// Token: 0x0400A49B RID: 42139
		private static readonly IntPtr NativeMethodInfoPtr_StartDumpingAnimation_Public_Void_Single_GameObject_SceneGroup_Single_SECTR_AudioCue_0;

		// Token: 0x0400A49C RID: 42140
		private static readonly IntPtr NativeMethodInfoPtr_StartEffectAnimation_Private_Void_Single_Boolean_Boolean_Single_0;

		// Token: 0x0400A49D RID: 42141
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400A49E RID: 42142
		private static readonly IntPtr NativeMethodInfoPtr_UpdateEffectAnimation_Private_Void_Single_0;

		// Token: 0x0400A49F RID: 42143
		private static readonly IntPtr NativeMethodInfoPtr_MoveToDrone_Private_Void_0;

		// Token: 0x0400A4A0 RID: 42144
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMoveToDrone_Private_Void_Single_0;

		// Token: 0x0400A4A1 RID: 42145
		private static readonly IntPtr NativeMethodInfoPtr_SpawnObject_Private_Void_0;

		// Token: 0x0400A4A2 RID: 42146
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x0400A4A3 RID: 42147
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020017A4 RID: 6052
		[OriginalName("Assembly-CSharp.dll", "", "QuantumResourceState")]
		public enum QuantumResourceState
		{
			// Token: 0x04010531 RID: 66865
			TRANSFORMING,
			// Token: 0x04010532 RID: 66866
			MOVING
		}
	}
}
