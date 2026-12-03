using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x020000E6 RID: 230
	public class PlortCollector : SRBehaviour
	{
		// Token: 0x060014B4 RID: 5300 RVA: 0x0011F9DC File Offset: 0x0011DBDC
		// Note: this type is marked as 'beforefieldinit'.
		static PlortCollector()
		{
			Il2CppClassPointerStore<PlortCollector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "PlortCollector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr);
			PlortCollector.NativeFieldInfoPtr_CollectionArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "CollectionArea");
			PlortCollector.NativeFieldInfoPtr_CollectPeriod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "CollectPeriod");
			PlortCollector.NativeFieldInfoPtr_CollectSpringiness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "CollectSpringiness");
			PlortCollector.NativeFieldInfoPtr_CollectAnim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "CollectAnim");
			PlortCollector.NativeFieldInfoPtr_CollectFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "CollectFX");
			PlortCollector.NativeFieldInfoPtr_CollectPt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "CollectPt");
			PlortCollector.NativeFieldInfoPtr__storage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "_storage");
			PlortCollector.NativeFieldInfoPtr__vacAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "_vacAudio");
			PlortCollector.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "_timeDir");
			PlortCollector.NativeFieldInfoPtr__region = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "_region");
			PlortCollector.NativeFieldInfoPtr__joints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "_joints");
			PlortCollector.NativeFieldInfoPtr__endCollectAt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "_endCollectAt");
			PlortCollector.NativeFieldInfoPtr__forceCollectUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "_forceCollectUntil");
			PlortCollector.NativeFieldInfoPtr_COLLECT_DIST = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "COLLECT_DIST");
			PlortCollector.NativeFieldInfoPtr_COLLECT_DIST_SQR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "COLLECT_DIST_SQR");
			PlortCollector.NativeFieldInfoPtr_COLLECT_SPEED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "COLLECT_SPEED");
			PlortCollector.NativeFieldInfoPtr_MIN_COLLECT_TIME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "MIN_COLLECT_TIME");
			PlortCollector.NativeFieldInfoPtr_MAX_COLLECT_TIME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "MAX_COLLECT_TIME");
			PlortCollector.NativeFieldInfoPtr__animCycloneActiveId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "_animCycloneActiveId");
			PlortCollector.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "_model");
			PlortCollector.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, 100665626);
			PlortCollector.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, 100665627);
			PlortCollector.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, 100665628);
			PlortCollector.NativeMethodInfoPtr_FixedUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, 100665629);
			PlortCollector.NativeMethodInfoPtr_StartCollection_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, 100665630);
			PlortCollector.NativeMethodInfoPtr_DoCollection_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, 100665631);
			PlortCollector.NativeMethodInfoPtr_FastForward_Public_Void_List_1_IdentifiableType_List_1_IdentifiableType_List_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, 100665632);
			PlortCollector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, 100665633);
		}

		// Token: 0x060014B5 RID: 5301 RVA: 0x0011FC3C File Offset: 0x0011DE3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54605, XrefRangeEnd = 54631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollector.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014B6 RID: 5302 RVA: 0x0011FC70 File Offset: 0x0011DE70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54631, XrefRangeEnd = 54636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(LandPlotModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollector.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014B7 RID: 5303 RVA: 0x0011FCB4 File Offset: 0x0011DEB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54636, XrefRangeEnd = 54637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(LandPlotModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollector.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014B8 RID: 5304 RVA: 0x0011FCF8 File Offset: 0x0011DEF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54637, XrefRangeEnd = 54736, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollector.NativeMethodInfoPtr_FixedUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014B9 RID: 5305 RVA: 0x0011FD2C File Offset: 0x0011DF2C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 54739, RefRangeEnd = 54740, XrefRangeStart = 54736, XrefRangeEnd = 54739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartCollection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollector.NativeMethodInfoPtr_StartCollection_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014BA RID: 5306 RVA: 0x0011FD60 File Offset: 0x0011DF60
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 54822, RefRangeEnd = 54824, XrefRangeStart = 54740, XrefRangeEnd = 54822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoCollection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollector.NativeMethodInfoPtr_DoCollection_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014BB RID: 5307 RVA: 0x0011FD94 File Offset: 0x0011DF94
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 54836, RefRangeEnd = 54839, XrefRangeStart = 54824, XrefRangeEnd = 54836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FastForward(List<IdentifiableType> produceIds, List<IdentifiableType> alreadyCollectedIds, List<IdentifiableType> notCollectedIds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(produceIds);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(alreadyCollectedIds);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(notCollectedIds);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollector.NativeMethodInfoPtr_FastForward_Public_Void_List_1_IdentifiableType_List_1_IdentifiableType_List_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014BC RID: 5308 RVA: 0x0011FDFC File Offset: 0x0011DFFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 54839, XrefRangeEnd = 54847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlortCollector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014BD RID: 5309 RVA: 0x0000CC81 File Offset: 0x0000AE81
		public PlortCollector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x0011FE38 File Offset: 0x0011E038
		// (set) Token: 0x060014BF RID: 5311 RVA: 0x0000CC8A File Offset: 0x0000AE8A
		public unsafe TrackCollisions CollectionArea
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectionArea);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TrackCollisions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectionArea), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x0011FE68 File Offset: 0x0011E068
		// (set) Token: 0x060014C1 RID: 5313 RVA: 0x0000CCA9 File Offset: 0x0000AEA9
		public unsafe float CollectPeriod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectPeriod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectPeriod)) = value;
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x0011FE90 File Offset: 0x0011E090
		// (set) Token: 0x060014C3 RID: 5315 RVA: 0x0000CCC4 File Offset: 0x0000AEC4
		public unsafe float CollectSpringiness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectSpringiness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectSpringiness)) = value;
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060014C4 RID: 5316 RVA: 0x0011FEB8 File Offset: 0x0011E0B8
		// (set) Token: 0x060014C5 RID: 5317 RVA: 0x0000CCDF File Offset: 0x0000AEDF
		public unsafe Animator CollectAnim
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectAnim);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectAnim), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060014C6 RID: 5318 RVA: 0x0011FEE8 File Offset: 0x0011E0E8
		// (set) Token: 0x060014C7 RID: 5319 RVA: 0x0000CCFE File Offset: 0x0000AEFE
		public unsafe GameObject CollectFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060014C8 RID: 5320 RVA: 0x0011FF18 File Offset: 0x0011E118
		// (set) Token: 0x060014C9 RID: 5321 RVA: 0x0000CD1D File Offset: 0x0000AF1D
		public unsafe Transform CollectPt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectPt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr_CollectPt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060014CA RID: 5322 RVA: 0x0011FF48 File Offset: 0x0011E148
		// (set) Token: 0x060014CB RID: 5323 RVA: 0x0000CD3C File Offset: 0x0000AF3C
		public unsafe SiloStorage _storage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__storage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SiloStorage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__storage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060014CC RID: 5324 RVA: 0x0011FF78 File Offset: 0x0011E178
		// (set) Token: 0x060014CD RID: 5325 RVA: 0x0000CD5B File Offset: 0x0000AF5B
		public unsafe SECTR_AudioSource _vacAudio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__vacAudio);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__vacAudio), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x060014CE RID: 5326 RVA: 0x0011FFA8 File Offset: 0x0011E1A8
		// (set) Token: 0x060014CF RID: 5327 RVA: 0x0000CD7A File Offset: 0x0000AF7A
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060014D0 RID: 5328 RVA: 0x0011FFD8 File Offset: 0x0011E1D8
		// (set) Token: 0x060014D1 RID: 5329 RVA: 0x0000CD99 File Offset: 0x0000AF99
		public unsafe Region _region
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__region);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Region>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__region), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x060014D2 RID: 5330 RVA: 0x00120008 File Offset: 0x0011E208
		// (set) Token: 0x060014D3 RID: 5331 RVA: 0x0000CDB8 File Offset: 0x0000AFB8
		public unsafe List<PlortCollector.JointReference> _joints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__joints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PlortCollector.JointReference>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__joints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x00120038 File Offset: 0x0011E238
		// (set) Token: 0x060014D5 RID: 5333 RVA: 0x0000CDD7 File Offset: 0x0000AFD7
		public unsafe double _endCollectAt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__endCollectAt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__endCollectAt)) = value;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x00120060 File Offset: 0x0011E260
		// (set) Token: 0x060014D7 RID: 5335 RVA: 0x0000CDF2 File Offset: 0x0000AFF2
		public unsafe double _forceCollectUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__forceCollectUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__forceCollectUntil)) = value;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x00120088 File Offset: 0x0011E288
		// (set) Token: 0x060014D9 RID: 5337 RVA: 0x0000CE0D File Offset: 0x0000B00D
		public unsafe static float COLLECT_DIST
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlortCollector.NativeFieldInfoPtr_COLLECT_DIST, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlortCollector.NativeFieldInfoPtr_COLLECT_DIST, (void*)(&value));
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x001200A4 File Offset: 0x0011E2A4
		// (set) Token: 0x060014DB RID: 5339 RVA: 0x0000CE1B File Offset: 0x0000B01B
		public unsafe static float COLLECT_DIST_SQR
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlortCollector.NativeFieldInfoPtr_COLLECT_DIST_SQR, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlortCollector.NativeFieldInfoPtr_COLLECT_DIST_SQR, (void*)(&value));
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060014DC RID: 5340 RVA: 0x001200C0 File Offset: 0x0011E2C0
		// (set) Token: 0x060014DD RID: 5341 RVA: 0x0000CE29 File Offset: 0x0000B029
		public unsafe static float COLLECT_SPEED
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlortCollector.NativeFieldInfoPtr_COLLECT_SPEED, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlortCollector.NativeFieldInfoPtr_COLLECT_SPEED, (void*)(&value));
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060014DE RID: 5342 RVA: 0x001200DC File Offset: 0x0011E2DC
		// (set) Token: 0x060014DF RID: 5343 RVA: 0x0000CE37 File Offset: 0x0000B037
		public unsafe static float MIN_COLLECT_TIME
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlortCollector.NativeFieldInfoPtr_MIN_COLLECT_TIME, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlortCollector.NativeFieldInfoPtr_MIN_COLLECT_TIME, (void*)(&value));
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x060014E0 RID: 5344 RVA: 0x001200F8 File Offset: 0x0011E2F8
		// (set) Token: 0x060014E1 RID: 5345 RVA: 0x0000CE45 File Offset: 0x0000B045
		public unsafe static float MAX_COLLECT_TIME
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(PlortCollector.NativeFieldInfoPtr_MAX_COLLECT_TIME, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PlortCollector.NativeFieldInfoPtr_MAX_COLLECT_TIME, (void*)(&value));
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x060014E2 RID: 5346 RVA: 0x00120114 File Offset: 0x0011E314
		// (set) Token: 0x060014E3 RID: 5347 RVA: 0x0000CE53 File Offset: 0x0000B053
		public unsafe int _animCycloneActiveId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__animCycloneActiveId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__animCycloneActiveId)) = value;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x0012013C File Offset: 0x0011E33C
		// (set) Token: 0x060014E5 RID: 5349 RVA: 0x0000CE6E File Offset: 0x0000B06E
		public unsafe LandPlotModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlotModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000D10 RID: 3344
		private static readonly IntPtr NativeFieldInfoPtr_CollectionArea;

		// Token: 0x04000D11 RID: 3345
		private static readonly IntPtr NativeFieldInfoPtr_CollectPeriod;

		// Token: 0x04000D12 RID: 3346
		private static readonly IntPtr NativeFieldInfoPtr_CollectSpringiness;

		// Token: 0x04000D13 RID: 3347
		private static readonly IntPtr NativeFieldInfoPtr_CollectAnim;

		// Token: 0x04000D14 RID: 3348
		private static readonly IntPtr NativeFieldInfoPtr_CollectFX;

		// Token: 0x04000D15 RID: 3349
		private static readonly IntPtr NativeFieldInfoPtr_CollectPt;

		// Token: 0x04000D16 RID: 3350
		private static readonly IntPtr NativeFieldInfoPtr__storage;

		// Token: 0x04000D17 RID: 3351
		private static readonly IntPtr NativeFieldInfoPtr__vacAudio;

		// Token: 0x04000D18 RID: 3352
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x04000D19 RID: 3353
		private static readonly IntPtr NativeFieldInfoPtr__region;

		// Token: 0x04000D1A RID: 3354
		private static readonly IntPtr NativeFieldInfoPtr__joints;

		// Token: 0x04000D1B RID: 3355
		private static readonly IntPtr NativeFieldInfoPtr__endCollectAt;

		// Token: 0x04000D1C RID: 3356
		private static readonly IntPtr NativeFieldInfoPtr__forceCollectUntil;

		// Token: 0x04000D1D RID: 3357
		private static readonly IntPtr NativeFieldInfoPtr_COLLECT_DIST;

		// Token: 0x04000D1E RID: 3358
		private static readonly IntPtr NativeFieldInfoPtr_COLLECT_DIST_SQR;

		// Token: 0x04000D1F RID: 3359
		private static readonly IntPtr NativeFieldInfoPtr_COLLECT_SPEED;

		// Token: 0x04000D20 RID: 3360
		private static readonly IntPtr NativeFieldInfoPtr_MIN_COLLECT_TIME;

		// Token: 0x04000D21 RID: 3361
		private static readonly IntPtr NativeFieldInfoPtr_MAX_COLLECT_TIME;

		// Token: 0x04000D22 RID: 3362
		private static readonly IntPtr NativeFieldInfoPtr__animCycloneActiveId;

		// Token: 0x04000D23 RID: 3363
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04000D24 RID: 3364
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x04000D25 RID: 3365
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_LandPlotModel_0;

		// Token: 0x04000D26 RID: 3366
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_LandPlotModel_0;

		// Token: 0x04000D27 RID: 3367
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Public_Void_0;

		// Token: 0x04000D28 RID: 3368
		private static readonly IntPtr NativeMethodInfoPtr_StartCollection_Public_Void_0;

		// Token: 0x04000D29 RID: 3369
		private static readonly IntPtr NativeMethodInfoPtr_DoCollection_Private_Void_0;

		// Token: 0x04000D2A RID: 3370
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Public_Void_List_1_IdentifiableType_List_1_IdentifiableType_List_1_IdentifiableType_0;

		// Token: 0x04000D2B RID: 3371
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F7E RID: 3966
		public class JointReference : Il2CppSystem.Object
		{
			// Token: 0x060141A0 RID: 82336 RVA: 0x004E9198 File Offset: 0x004E7398
			// Note: this type is marked as 'beforefieldinit'.
			static JointReference()
			{
				Il2CppClassPointerStore<PlortCollector.JointReference>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlortCollector>.NativeClassPtr, "JointReference");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlortCollector.JointReference>.NativeClassPtr);
				PlortCollector.JointReference.NativeFieldInfoPtr_AmmoMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector.JointReference>.NativeClassPtr, "AmmoMetadata");
				PlortCollector.JointReference.NativeFieldInfoPtr_Vacuumable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector.JointReference>.NativeClassPtr, "Vacuumable");
				PlortCollector.JointReference.NativeFieldInfoPtr_Joint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlortCollector.JointReference>.NativeClassPtr, "Joint");
				PlortCollector.JointReference.NativeMethodInfoPtr_Destroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollector.JointReference>.NativeClassPtr, 100665634);
				PlortCollector.JointReference.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlortCollector.JointReference>.NativeClassPtr, 100665635);
			}

			// Token: 0x060141A1 RID: 82337 RVA: 0x004E9228 File Offset: 0x004E7428
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54603, RefRangeEnd = 54605, XrefRangeStart = 54591, XrefRangeEnd = 54603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Destroy()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollector.JointReference.NativeMethodInfoPtr_Destroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060141A2 RID: 82338 RVA: 0x004E925C File Offset: 0x004E745C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe JointReference() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlortCollector.JointReference>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlortCollector.JointReference.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060141A3 RID: 82339 RVA: 0x000AD09D File Offset: 0x000AB29D
			public JointReference(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170067EC RID: 26604
			// (get) Token: 0x060141A4 RID: 82340 RVA: 0x004E9298 File Offset: 0x004E7498
			// (set) Token: 0x060141A5 RID: 82341 RVA: 0x000AD0A6 File Offset: 0x000AB2A6
			public AmmoSlot.AmmoMetadata AmmoMetadata
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.JointReference.NativeFieldInfoPtr_AmmoMetadata);
					return new AmmoSlot.AmmoMetadata(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AmmoSlot.AmmoMetadata>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.JointReference.NativeFieldInfoPtr_AmmoMetadata), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AmmoSlot.AmmoMetadata>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170067ED RID: 26605
			// (get) Token: 0x060141A6 RID: 82342 RVA: 0x004E92C8 File Offset: 0x004E74C8
			// (set) Token: 0x060141A7 RID: 82343 RVA: 0x000AD0D4 File Offset: 0x000AB2D4
			public unsafe Vacuumable Vacuumable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.JointReference.NativeFieldInfoPtr_Vacuumable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vacuumable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.JointReference.NativeFieldInfoPtr_Vacuumable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170067EE RID: 26606
			// (get) Token: 0x060141A8 RID: 82344 RVA: 0x004E92F8 File Offset: 0x004E74F8
			// (set) Token: 0x060141A9 RID: 82345 RVA: 0x000AD0F3 File Offset: 0x000AB2F3
			public unsafe SpringJoint Joint
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.JointReference.NativeFieldInfoPtr_Joint);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringJoint>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlortCollector.JointReference.NativeFieldInfoPtr_Joint), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CFB1 RID: 53169
			private static readonly IntPtr NativeFieldInfoPtr_AmmoMetadata;

			// Token: 0x0400CFB2 RID: 53170
			private static readonly IntPtr NativeFieldInfoPtr_Vacuumable;

			// Token: 0x0400CFB3 RID: 53171
			private static readonly IntPtr NativeFieldInfoPtr_Joint;

			// Token: 0x0400CFB4 RID: 53172
			private static readonly IntPtr NativeMethodInfoPtr_Destroy_Public_Void_0;

			// Token: 0x0400CFB5 RID: 53173
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
