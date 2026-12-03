using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000086 RID: 134
	public class ResourceCollector : SRBehaviour
	{
		// Token: 0x06000BAD RID: 2989 RVA: 0x00103F58 File Offset: 0x00102158
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceCollector()
		{
			Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ResourceCollector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr);
			ResourceCollector.NativeFieldInfoPtr_CollectionArea = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "CollectionArea");
			ResourceCollector.NativeFieldInfoPtr_CollectPeriod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "CollectPeriod");
			ResourceCollector.NativeFieldInfoPtr_CollectAnim = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "CollectAnim");
			ResourceCollector.NativeFieldInfoPtr_CollectFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "CollectFX");
			ResourceCollector.NativeFieldInfoPtr_CollectPt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "CollectPt");
			ResourceCollector.NativeFieldInfoPtr_DropContentsOnDestroy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "DropContentsOnDestroy");
			ResourceCollector.NativeFieldInfoPtr_SiloActivator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "SiloActivator");
			ResourceCollector.NativeFieldInfoPtr__storage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "_storage");
			ResourceCollector.NativeFieldInfoPtr__vacAudio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "_vacAudio");
			ResourceCollector.NativeFieldInfoPtr__timeDir = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "_timeDir");
			ResourceCollector.NativeFieldInfoPtr__region = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "_region");
			ResourceCollector.NativeFieldInfoPtr__joints = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "_joints");
			ResourceCollector.NativeFieldInfoPtr__endCollectAt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "_endCollectAt");
			ResourceCollector.NativeFieldInfoPtr__forceCollectUntil = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "_forceCollectUntil");
			ResourceCollector.NativeFieldInfoPtr_COLLECT_DIST = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "COLLECT_DIST");
			ResourceCollector.NativeFieldInfoPtr_COLLECT_DIST_SQR = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "COLLECT_DIST_SQR");
			ResourceCollector.NativeFieldInfoPtr_COLLECT_SPEED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "COLLECT_SPEED");
			ResourceCollector.NativeFieldInfoPtr_MIN_COLLECT_TIME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "MIN_COLLECT_TIME");
			ResourceCollector.NativeFieldInfoPtr_MAX_COLLECT_TIME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "MAX_COLLECT_TIME");
			ResourceCollector.NativeFieldInfoPtr__animCycloneActiveId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "_animCycloneActiveId");
			ResourceCollector.NativeFieldInfoPtr__model = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "_model");
			ResourceCollector.NativeFieldInfoPtr__isActive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "_isActive");
			ResourceCollector.NativeMethodInfoPtr_OnUserDestroyed_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, 100664690);
			ResourceCollector.NativeMethodInfoPtr_OnDestroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, 100664691);
			ResourceCollector.NativeMethodInfoPtr_DropContent_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, 100664692);
			ResourceCollector.NativeMethodInfoPtr_Awake_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, 100664693);
			ResourceCollector.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, 100664694);
			ResourceCollector.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, 100664695);
			ResourceCollector.NativeMethodInfoPtr_FixedUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, 100664696);
			ResourceCollector.NativeMethodInfoPtr_StartCollection_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, 100664697);
			ResourceCollector.NativeMethodInfoPtr_DoCollection_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, 100664698);
			ResourceCollector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, 100664699);
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00104208 File Offset: 0x00102408
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44230, XrefRangeEnd = 44231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnUserDestroyed()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.NativeMethodInfoPtr_OnUserDestroyed_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0010423C File Offset: 0x0010243C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44231, XrefRangeEnd = 44249, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.NativeMethodInfoPtr_OnDestroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x00104270 File Offset: 0x00102470
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 44270, RefRangeEnd = 44271, XrefRangeStart = 44249, XrefRangeEnd = 44270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DropContent()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.NativeMethodInfoPtr_DropContent_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x001042A4 File Offset: 0x001024A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44271, XrefRangeEnd = 44302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.NativeMethodInfoPtr_Awake_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x001042D8 File Offset: 0x001024D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44302, XrefRangeEnd = 44307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void InitModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0010431C File Offset: 0x0010251C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44307, XrefRangeEnd = 44308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void SetModel(GadgetModel model)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(model);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00104360 File Offset: 0x00102560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44308, XrefRangeEnd = 44449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.NativeMethodInfoPtr_FixedUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x00104394 File Offset: 0x00102594
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44449, XrefRangeEnd = 44459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void StartCollection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.NativeMethodInfoPtr_StartCollection_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x001043C8 File Offset: 0x001025C8
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 44539, RefRangeEnd = 44543, XrefRangeStart = 44459, XrefRangeEnd = 44539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoCollection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.NativeMethodInfoPtr_DoCollection_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x001043FC File Offset: 0x001025FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 44543, XrefRangeEnd = 44551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceCollector() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x00007C31 File Offset: 0x00005E31
		public ResourceCollector(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x00104438 File Offset: 0x00102638
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x00007C3A File Offset: 0x00005E3A
		public unsafe TrackCollisions CollectionArea
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_CollectionArea);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TrackCollisions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_CollectionArea), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x00104468 File Offset: 0x00102668
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x00007C59 File Offset: 0x00005E59
		public unsafe float CollectPeriod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_CollectPeriod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_CollectPeriod)) = value;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x00104490 File Offset: 0x00102690
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x00007C74 File Offset: 0x00005E74
		public unsafe Animator CollectAnim
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_CollectAnim);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_CollectAnim), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x001044C0 File Offset: 0x001026C0
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x00007C93 File Offset: 0x00005E93
		public unsafe GameObject CollectFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_CollectFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_CollectFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x001044F0 File Offset: 0x001026F0
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x00007CB2 File Offset: 0x00005EB2
		public unsafe Transform CollectPt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_CollectPt);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_CollectPt), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x00104520 File Offset: 0x00102720
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x00007CD1 File Offset: 0x00005ED1
		public unsafe bool DropContentsOnDestroy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_DropContentsOnDestroy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_DropContentsOnDestroy)) = value;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00104548 File Offset: 0x00102748
		// (set) Token: 0x06000BC6 RID: 3014 RVA: 0x00007CEC File Offset: 0x00005EEC
		public unsafe SiloActivator SiloActivator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_SiloActivator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SiloActivator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr_SiloActivator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00104578 File Offset: 0x00102778
		// (set) Token: 0x06000BC8 RID: 3016 RVA: 0x00007D0B File Offset: 0x00005F0B
		public unsafe SiloStorage _storage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__storage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SiloStorage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__storage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x001045A8 File Offset: 0x001027A8
		// (set) Token: 0x06000BCA RID: 3018 RVA: 0x00007D2A File Offset: 0x00005F2A
		public unsafe SECTR_AudioSource _vacAudio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__vacAudio);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SECTR_AudioSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__vacAudio), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x001045D8 File Offset: 0x001027D8
		// (set) Token: 0x06000BCC RID: 3020 RVA: 0x00007D49 File Offset: 0x00005F49
		public unsafe TimeDirector _timeDir
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__timeDir);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeDirector>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__timeDir), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x00104608 File Offset: 0x00102808
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x00007D68 File Offset: 0x00005F68
		public unsafe RegionMember _region
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__region);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RegionMember>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__region), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x00104638 File Offset: 0x00102838
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x00007D87 File Offset: 0x00005F87
		public unsafe List<ResourceCollector.JointReference> _joints
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__joints);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ResourceCollector.JointReference>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__joints), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x00104668 File Offset: 0x00102868
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x00007DA6 File Offset: 0x00005FA6
		public unsafe double _endCollectAt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__endCollectAt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__endCollectAt)) = value;
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x00104690 File Offset: 0x00102890
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x00007DC1 File Offset: 0x00005FC1
		public unsafe double _forceCollectUntil
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__forceCollectUntil);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__forceCollectUntil)) = value;
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x001046B8 File Offset: 0x001028B8
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x00007DDC File Offset: 0x00005FDC
		public unsafe static float COLLECT_DIST
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCollector.NativeFieldInfoPtr_COLLECT_DIST, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCollector.NativeFieldInfoPtr_COLLECT_DIST, (void*)(&value));
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000BD7 RID: 3031 RVA: 0x001046D4 File Offset: 0x001028D4
		// (set) Token: 0x06000BD8 RID: 3032 RVA: 0x00007DEA File Offset: 0x00005FEA
		public unsafe static float COLLECT_DIST_SQR
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCollector.NativeFieldInfoPtr_COLLECT_DIST_SQR, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCollector.NativeFieldInfoPtr_COLLECT_DIST_SQR, (void*)(&value));
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06000BD9 RID: 3033 RVA: 0x001046F0 File Offset: 0x001028F0
		// (set) Token: 0x06000BDA RID: 3034 RVA: 0x00007DF8 File Offset: 0x00005FF8
		public unsafe static float COLLECT_SPEED
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCollector.NativeFieldInfoPtr_COLLECT_SPEED, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCollector.NativeFieldInfoPtr_COLLECT_SPEED, (void*)(&value));
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06000BDB RID: 3035 RVA: 0x0010470C File Offset: 0x0010290C
		// (set) Token: 0x06000BDC RID: 3036 RVA: 0x00007E06 File Offset: 0x00006006
		public unsafe static float MIN_COLLECT_TIME
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCollector.NativeFieldInfoPtr_MIN_COLLECT_TIME, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCollector.NativeFieldInfoPtr_MIN_COLLECT_TIME, (void*)(&value));
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00104728 File Offset: 0x00102928
		// (set) Token: 0x06000BDE RID: 3038 RVA: 0x00007E14 File Offset: 0x00006014
		public unsafe static float MAX_COLLECT_TIME
		{
			get
			{
				float result;
				IL2CPP.il2cpp_field_static_get_value(ResourceCollector.NativeFieldInfoPtr_MAX_COLLECT_TIME, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceCollector.NativeFieldInfoPtr_MAX_COLLECT_TIME, (void*)(&value));
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x00104744 File Offset: 0x00102944
		// (set) Token: 0x06000BE0 RID: 3040 RVA: 0x00007E22 File Offset: 0x00006022
		public unsafe int _animCycloneActiveId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__animCycloneActiveId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__animCycloneActiveId)) = value;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x0010476C File Offset: 0x0010296C
		// (set) Token: 0x06000BE2 RID: 3042 RVA: 0x00007E3D File Offset: 0x0000603D
		public unsafe GadgetModel _model
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__model);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetModel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__model), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x0010479C File Offset: 0x0010299C
		// (set) Token: 0x06000BE4 RID: 3044 RVA: 0x00007E5C File Offset: 0x0000605C
		public unsafe bool _isActive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__isActive);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.NativeFieldInfoPtr__isActive)) = value;
			}
		}

		// Token: 0x04000771 RID: 1905
		private static readonly IntPtr NativeFieldInfoPtr_CollectionArea;

		// Token: 0x04000772 RID: 1906
		private static readonly IntPtr NativeFieldInfoPtr_CollectPeriod;

		// Token: 0x04000773 RID: 1907
		private static readonly IntPtr NativeFieldInfoPtr_CollectAnim;

		// Token: 0x04000774 RID: 1908
		private static readonly IntPtr NativeFieldInfoPtr_CollectFX;

		// Token: 0x04000775 RID: 1909
		private static readonly IntPtr NativeFieldInfoPtr_CollectPt;

		// Token: 0x04000776 RID: 1910
		private static readonly IntPtr NativeFieldInfoPtr_DropContentsOnDestroy;

		// Token: 0x04000777 RID: 1911
		private static readonly IntPtr NativeFieldInfoPtr_SiloActivator;

		// Token: 0x04000778 RID: 1912
		private static readonly IntPtr NativeFieldInfoPtr__storage;

		// Token: 0x04000779 RID: 1913
		private static readonly IntPtr NativeFieldInfoPtr__vacAudio;

		// Token: 0x0400077A RID: 1914
		private static readonly IntPtr NativeFieldInfoPtr__timeDir;

		// Token: 0x0400077B RID: 1915
		private static readonly IntPtr NativeFieldInfoPtr__region;

		// Token: 0x0400077C RID: 1916
		private static readonly IntPtr NativeFieldInfoPtr__joints;

		// Token: 0x0400077D RID: 1917
		private static readonly IntPtr NativeFieldInfoPtr__endCollectAt;

		// Token: 0x0400077E RID: 1918
		private static readonly IntPtr NativeFieldInfoPtr__forceCollectUntil;

		// Token: 0x0400077F RID: 1919
		private static readonly IntPtr NativeFieldInfoPtr_COLLECT_DIST;

		// Token: 0x04000780 RID: 1920
		private static readonly IntPtr NativeFieldInfoPtr_COLLECT_DIST_SQR;

		// Token: 0x04000781 RID: 1921
		private static readonly IntPtr NativeFieldInfoPtr_COLLECT_SPEED;

		// Token: 0x04000782 RID: 1922
		private static readonly IntPtr NativeFieldInfoPtr_MIN_COLLECT_TIME;

		// Token: 0x04000783 RID: 1923
		private static readonly IntPtr NativeFieldInfoPtr_MAX_COLLECT_TIME;

		// Token: 0x04000784 RID: 1924
		private static readonly IntPtr NativeFieldInfoPtr__animCycloneActiveId;

		// Token: 0x04000785 RID: 1925
		private static readonly IntPtr NativeFieldInfoPtr__model;

		// Token: 0x04000786 RID: 1926
		private static readonly IntPtr NativeFieldInfoPtr__isActive;

		// Token: 0x04000787 RID: 1927
		private static readonly IntPtr NativeMethodInfoPtr_OnUserDestroyed_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000788 RID: 1928
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Void_0;

		// Token: 0x04000789 RID: 1929
		private static readonly IntPtr NativeMethodInfoPtr_DropContent_Private_Void_0;

		// Token: 0x0400078A RID: 1930
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Void_0;

		// Token: 0x0400078B RID: 1931
		private static readonly IntPtr NativeMethodInfoPtr_InitModel_Public_Virtual_Final_New_Void_GadgetModel_0;

		// Token: 0x0400078C RID: 1932
		private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Virtual_Final_New_Void_GadgetModel_0;

		// Token: 0x0400078D RID: 1933
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Public_Void_0;

		// Token: 0x0400078E RID: 1934
		private static readonly IntPtr NativeMethodInfoPtr_StartCollection_Public_Void_0;

		// Token: 0x0400078F RID: 1935
		private static readonly IntPtr NativeMethodInfoPtr_DoCollection_Private_Void_0;

		// Token: 0x04000790 RID: 1936
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F47 RID: 3911
		public class JointReference : Il2CppSystem.Object
		{
			// Token: 0x06013F87 RID: 81799 RVA: 0x004E3038 File Offset: 0x004E1238
			// Note: this type is marked as 'beforefieldinit'.
			static JointReference()
			{
				Il2CppClassPointerStore<ResourceCollector.JointReference>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceCollector>.NativeClassPtr, "JointReference");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceCollector.JointReference>.NativeClassPtr);
				ResourceCollector.JointReference.NativeFieldInfoPtr_Actor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector.JointReference>.NativeClassPtr, "Actor");
				ResourceCollector.JointReference.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector.JointReference>.NativeClassPtr, "ID");
				ResourceCollector.JointReference.NativeFieldInfoPtr_Vacuumable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector.JointReference>.NativeClassPtr, "Vacuumable");
				ResourceCollector.JointReference.NativeFieldInfoPtr_Joint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceCollector.JointReference>.NativeClassPtr, "Joint");
				ResourceCollector.JointReference.NativeMethodInfoPtr_Destroy_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector.JointReference>.NativeClassPtr, 100664700);
				ResourceCollector.JointReference.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceCollector.JointReference>.NativeClassPtr, 100664701);
			}

			// Token: 0x06013F88 RID: 81800 RVA: 0x004E30DC File Offset: 0x004E12DC
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 44227, RefRangeEnd = 44230, XrefRangeStart = 44212, XrefRangeEnd = 44227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void Destroy()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.JointReference.NativeMethodInfoPtr_Destroy_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F89 RID: 81801 RVA: 0x004E3110 File Offset: 0x004E1310
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe JointReference() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceCollector.JointReference>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceCollector.JointReference.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F8A RID: 81802 RVA: 0x000ABF53 File Offset: 0x000AA153
			public JointReference(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006752 RID: 26450
			// (get) Token: 0x06013F8B RID: 81803 RVA: 0x004E314C File Offset: 0x004E134C
			// (set) Token: 0x06013F8C RID: 81804 RVA: 0x000ABF5C File Offset: 0x000AA15C
			public unsafe Identifiable Actor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.JointReference.NativeFieldInfoPtr_Actor);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Identifiable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.JointReference.NativeFieldInfoPtr_Actor), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006753 RID: 26451
			// (get) Token: 0x06013F8D RID: 81805 RVA: 0x004E317C File Offset: 0x004E137C
			// (set) Token: 0x06013F8E RID: 81806 RVA: 0x000ABF7B File Offset: 0x000AA17B
			public unsafe IdentifiableType ID
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.JointReference.NativeFieldInfoPtr_ID);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.JointReference.NativeFieldInfoPtr_ID), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006754 RID: 26452
			// (get) Token: 0x06013F8F RID: 81807 RVA: 0x004E31AC File Offset: 0x004E13AC
			// (set) Token: 0x06013F90 RID: 81808 RVA: 0x000ABF9A File Offset: 0x000AA19A
			public unsafe Vacuumable Vacuumable
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.JointReference.NativeFieldInfoPtr_Vacuumable);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vacuumable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.JointReference.NativeFieldInfoPtr_Vacuumable), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006755 RID: 26453
			// (get) Token: 0x06013F91 RID: 81809 RVA: 0x004E31DC File Offset: 0x004E13DC
			// (set) Token: 0x06013F92 RID: 81810 RVA: 0x000ABFB9 File Offset: 0x000AA1B9
			public unsafe SpringJoint Joint
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.JointReference.NativeFieldInfoPtr_Joint);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SpringJoint>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceCollector.JointReference.NativeFieldInfoPtr_Joint), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CE68 RID: 52840
			private static readonly IntPtr NativeFieldInfoPtr_Actor;

			// Token: 0x0400CE69 RID: 52841
			private static readonly IntPtr NativeFieldInfoPtr_ID;

			// Token: 0x0400CE6A RID: 52842
			private static readonly IntPtr NativeFieldInfoPtr_Vacuumable;

			// Token: 0x0400CE6B RID: 52843
			private static readonly IntPtr NativeFieldInfoPtr_Joint;

			// Token: 0x0400CE6C RID: 52844
			private static readonly IntPtr NativeMethodInfoPtr_Destroy_Public_Void_0;

			// Token: 0x0400CE6D RID: 52845
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
