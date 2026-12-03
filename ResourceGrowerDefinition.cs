using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200023F RID: 575
	public class ResourceGrowerDefinition : ResourceSpawnerDefinition
	{
		// Token: 0x060035EC RID: 13804 RVA: 0x001857D4 File Offset: 0x001839D4
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceGrowerDefinition()
		{
			Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "ResourceGrowerDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr);
			ResourceGrowerDefinition.NativeFieldInfoPtr__primaryResourceType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_primaryResourceType");
			ResourceGrowerDefinition.NativeFieldInfoPtr__prefab = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_prefab");
			ResourceGrowerDefinition.NativeFieldInfoPtr__minSpawnIntervalGameHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_minSpawnIntervalGameHours");
			ResourceGrowerDefinition.NativeFieldInfoPtr__maxSpawnIntervalGameHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_maxSpawnIntervalGameHours");
			ResourceGrowerDefinition.NativeFieldInfoPtr__maxActiveSpawns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_maxActiveSpawns");
			ResourceGrowerDefinition.NativeFieldInfoPtr__maxTotalLifetimeSpawns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_maxTotalLifetimeSpawns");
			ResourceGrowerDefinition.NativeFieldInfoPtr__maxWaterStored = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_maxWaterStored");
			ResourceGrowerDefinition.NativeFieldInfoPtr__wateredTimeFactor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_wateredTimeFactor");
			ResourceGrowerDefinition.NativeFieldInfoPtr__minBonusRipeness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_minBonusRipeness");
			ResourceGrowerDefinition.NativeFieldInfoPtr__maxBonusRipeness = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_maxBonusRipeness");
			ResourceGrowerDefinition.NativeFieldInfoPtr__scaleInResourceTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_scaleInResourceTime");
			ResourceGrowerDefinition.NativeFieldInfoPtr__fastForwardMinHours = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_fastForwardMinHours");
			ResourceGrowerDefinition.NativeFieldInfoPtr__minSpawnTimeStep = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_minSpawnTimeStep");
			ResourceGrowerDefinition.NativeFieldInfoPtr__spawnStartTimeOfDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_spawnStartTimeOfDay");
			ResourceGrowerDefinition.NativeFieldInfoPtr__spawnEndTimeOfDay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_spawnEndTimeOfDay");
			ResourceGrowerDefinition.NativeFieldInfoPtr__waterUsedPerHour = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, "_waterUsedPerHour");
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_Prefab_Public_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669276);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_PrimaryResourceType_Public_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669277);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_MaxActiveSpawns_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669278);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_MaxTotalLifetimeSpawns_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669279);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_MinSpawnIntervalGameHours_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669280);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_MaxSpawnIntervalGameHours_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669281);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_WaterUsedPerHour_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669282);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_MaxWaterStored_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669283);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_WateredTimeFactor_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669284);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_MinBonusRipeness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669285);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_MaxBonusRipeness_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669286);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_ScaleInResourceTime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669287);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_FastForwardMinHours_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669288);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_MinSpawnTimeStep_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669289);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_SpawnStartTimeOfDay_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669290);
			ResourceGrowerDefinition.NativeMethodInfoPtr_get_SpawnEndTimeOfDay_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669291);
			ResourceGrowerDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr, 100669292);
		}

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x060035ED RID: 13805 RVA: 0x00185A98 File Offset: 0x00183C98
		public unsafe GameObject Prefab
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 30008, RefRangeEnd = 30009, XrefRangeStart = 30008, XrefRangeEnd = 30009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_Prefab_Public_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x060035EE RID: 13806 RVA: 0x00185AD8 File Offset: 0x00183CD8
		public unsafe IdentifiableType PrimaryResourceType
		{
			[CallerCount(23)]
			[CachedScanResults(RefRangeStart = 46139, RefRangeEnd = 46162, XrefRangeStart = 46139, XrefRangeEnd = 46162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_PrimaryResourceType_Public_get_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}
		}

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x060035EF RID: 13807 RVA: 0x00185B18 File Offset: 0x00183D18
		public unsafe int MaxActiveSpawns
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 91030, RefRangeEnd = 91034, XrefRangeStart = 91030, XrefRangeEnd = 91030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_MaxActiveSpawns_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x060035F0 RID: 13808 RVA: 0x00185B54 File Offset: 0x00183D54
		public unsafe int MaxTotalLifetimeSpawns
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 91034, RefRangeEnd = 91044, XrefRangeStart = 91034, XrefRangeEnd = 91034, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_MaxTotalLifetimeSpawns_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x060035F1 RID: 13809 RVA: 0x00185B90 File Offset: 0x00183D90
		public unsafe float MinSpawnIntervalGameHours
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_MinSpawnIntervalGameHours_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x060035F2 RID: 13810 RVA: 0x00185BCC File Offset: 0x00183DCC
		public unsafe float MaxSpawnIntervalGameHours
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_MaxSpawnIntervalGameHours_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x060035F3 RID: 13811 RVA: 0x00185C08 File Offset: 0x00183E08
		public unsafe float WaterUsedPerHour
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_WaterUsedPerHour_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x060035F4 RID: 13812 RVA: 0x00185C44 File Offset: 0x00183E44
		public unsafe float MaxWaterStored
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_MaxWaterStored_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x060035F5 RID: 13813 RVA: 0x00185C80 File Offset: 0x00183E80
		public unsafe float WateredTimeFactor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_WateredTimeFactor_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700119D RID: 4509
		// (get) Token: 0x060035F6 RID: 13814 RVA: 0x00185CBC File Offset: 0x00183EBC
		public unsafe float MinBonusRipeness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_MinBonusRipeness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700119E RID: 4510
		// (get) Token: 0x060035F7 RID: 13815 RVA: 0x00185CF8 File Offset: 0x00183EF8
		public unsafe float MaxBonusRipeness
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_MaxBonusRipeness_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x060035F8 RID: 13816 RVA: 0x00185D34 File Offset: 0x00183F34
		public unsafe float ScaleInResourceTime
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_ScaleInResourceTime_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170011A0 RID: 4512
		// (get) Token: 0x060035F9 RID: 13817 RVA: 0x00185D70 File Offset: 0x00183F70
		public unsafe float FastForwardMinHours
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_FastForwardMinHours_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x060035FA RID: 13818 RVA: 0x00185DAC File Offset: 0x00183FAC
		public unsafe float MinSpawnTimeStep
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_MinSpawnTimeStep_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x060035FB RID: 13819 RVA: 0x00185DE8 File Offset: 0x00183FE8
		public unsafe float SpawnStartTimeOfDay
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29954, RefRangeEnd = 29955, XrefRangeStart = 29954, XrefRangeEnd = 29955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_SpawnStartTimeOfDay_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x060035FC RID: 13820 RVA: 0x00185E24 File Offset: 0x00184024
		public unsafe float SpawnEndTimeOfDay
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 91044, RefRangeEnd = 91046, XrefRangeStart = 91044, XrefRangeEnd = 91044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr_get_SpawnEndTimeOfDay_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x00185E60 File Offset: 0x00184060
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 91046, XrefRangeEnd = 91047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceGrowerDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceGrowerDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceGrowerDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x0001ECC5 File Offset: 0x0001CEC5
		public ResourceGrowerDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x060035FF RID: 13823 RVA: 0x00185E9C File Offset: 0x0018409C
		// (set) Token: 0x06003600 RID: 13824 RVA: 0x0001ECCE File Offset: 0x0001CECE
		public unsafe IdentifiableType _primaryResourceType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__primaryResourceType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__primaryResourceType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x06003601 RID: 13825 RVA: 0x00185ECC File Offset: 0x001840CC
		// (set) Token: 0x06003602 RID: 13826 RVA: 0x0001ECED File Offset: 0x0001CEED
		public unsafe GameObject _prefab
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__prefab);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__prefab), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06003603 RID: 13827 RVA: 0x00185EFC File Offset: 0x001840FC
		// (set) Token: 0x06003604 RID: 13828 RVA: 0x0001ED0C File Offset: 0x0001CF0C
		public unsafe float _minSpawnIntervalGameHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__minSpawnIntervalGameHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__minSpawnIntervalGameHours)) = value;
			}
		}

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06003605 RID: 13829 RVA: 0x00185F24 File Offset: 0x00184124
		// (set) Token: 0x06003606 RID: 13830 RVA: 0x0001ED27 File Offset: 0x0001CF27
		public unsafe float _maxSpawnIntervalGameHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__maxSpawnIntervalGameHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__maxSpawnIntervalGameHours)) = value;
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06003607 RID: 13831 RVA: 0x00185F4C File Offset: 0x0018414C
		// (set) Token: 0x06003608 RID: 13832 RVA: 0x0001ED42 File Offset: 0x0001CF42
		public unsafe int _maxActiveSpawns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__maxActiveSpawns);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__maxActiveSpawns)) = value;
			}
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06003609 RID: 13833 RVA: 0x00185F74 File Offset: 0x00184174
		// (set) Token: 0x0600360A RID: 13834 RVA: 0x0001ED5D File Offset: 0x0001CF5D
		public unsafe int _maxTotalLifetimeSpawns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__maxTotalLifetimeSpawns);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__maxTotalLifetimeSpawns)) = value;
			}
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x0600360B RID: 13835 RVA: 0x00185F9C File Offset: 0x0018419C
		// (set) Token: 0x0600360C RID: 13836 RVA: 0x0001ED78 File Offset: 0x0001CF78
		public unsafe float _maxWaterStored
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__maxWaterStored);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__maxWaterStored)) = value;
			}
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x0600360D RID: 13837 RVA: 0x00185FC4 File Offset: 0x001841C4
		// (set) Token: 0x0600360E RID: 13838 RVA: 0x0001ED93 File Offset: 0x0001CF93
		public unsafe float _wateredTimeFactor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__wateredTimeFactor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__wateredTimeFactor)) = value;
			}
		}

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x0600360F RID: 13839 RVA: 0x00185FEC File Offset: 0x001841EC
		// (set) Token: 0x06003610 RID: 13840 RVA: 0x0001EDAE File Offset: 0x0001CFAE
		public unsafe float _minBonusRipeness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__minBonusRipeness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__minBonusRipeness)) = value;
			}
		}

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06003611 RID: 13841 RVA: 0x00186014 File Offset: 0x00184214
		// (set) Token: 0x06003612 RID: 13842 RVA: 0x0001EDC9 File Offset: 0x0001CFC9
		public unsafe float _maxBonusRipeness
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__maxBonusRipeness);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__maxBonusRipeness)) = value;
			}
		}

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06003613 RID: 13843 RVA: 0x0018603C File Offset: 0x0018423C
		// (set) Token: 0x06003614 RID: 13844 RVA: 0x0001EDE4 File Offset: 0x0001CFE4
		public unsafe float _scaleInResourceTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__scaleInResourceTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__scaleInResourceTime)) = value;
			}
		}

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06003615 RID: 13845 RVA: 0x00186064 File Offset: 0x00184264
		// (set) Token: 0x06003616 RID: 13846 RVA: 0x0001EDFF File Offset: 0x0001CFFF
		public unsafe float _fastForwardMinHours
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__fastForwardMinHours);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__fastForwardMinHours)) = value;
			}
		}

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06003617 RID: 13847 RVA: 0x0018608C File Offset: 0x0018428C
		// (set) Token: 0x06003618 RID: 13848 RVA: 0x0001EE1A File Offset: 0x0001D01A
		public unsafe float _minSpawnTimeStep
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__minSpawnTimeStep);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__minSpawnTimeStep)) = value;
			}
		}

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x06003619 RID: 13849 RVA: 0x001860B4 File Offset: 0x001842B4
		// (set) Token: 0x0600361A RID: 13850 RVA: 0x0001EE35 File Offset: 0x0001D035
		public unsafe float _spawnStartTimeOfDay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__spawnStartTimeOfDay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__spawnStartTimeOfDay)) = value;
			}
		}

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x0600361B RID: 13851 RVA: 0x001860DC File Offset: 0x001842DC
		// (set) Token: 0x0600361C RID: 13852 RVA: 0x0001EE50 File Offset: 0x0001D050
		public unsafe float _spawnEndTimeOfDay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__spawnEndTimeOfDay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__spawnEndTimeOfDay)) = value;
			}
		}

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x0600361D RID: 13853 RVA: 0x00186104 File Offset: 0x00184304
		// (set) Token: 0x0600361E RID: 13854 RVA: 0x0001EE6B File Offset: 0x0001D06B
		public unsafe float _waterUsedPerHour
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__waterUsedPerHour);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceGrowerDefinition.NativeFieldInfoPtr__waterUsedPerHour)) = value;
			}
		}

		// Token: 0x040021CB RID: 8651
		private static readonly IntPtr NativeFieldInfoPtr__primaryResourceType;

		// Token: 0x040021CC RID: 8652
		private static readonly IntPtr NativeFieldInfoPtr__prefab;

		// Token: 0x040021CD RID: 8653
		private static readonly IntPtr NativeFieldInfoPtr__minSpawnIntervalGameHours;

		// Token: 0x040021CE RID: 8654
		private static readonly IntPtr NativeFieldInfoPtr__maxSpawnIntervalGameHours;

		// Token: 0x040021CF RID: 8655
		private static readonly IntPtr NativeFieldInfoPtr__maxActiveSpawns;

		// Token: 0x040021D0 RID: 8656
		private static readonly IntPtr NativeFieldInfoPtr__maxTotalLifetimeSpawns;

		// Token: 0x040021D1 RID: 8657
		private static readonly IntPtr NativeFieldInfoPtr__maxWaterStored;

		// Token: 0x040021D2 RID: 8658
		private static readonly IntPtr NativeFieldInfoPtr__wateredTimeFactor;

		// Token: 0x040021D3 RID: 8659
		private static readonly IntPtr NativeFieldInfoPtr__minBonusRipeness;

		// Token: 0x040021D4 RID: 8660
		private static readonly IntPtr NativeFieldInfoPtr__maxBonusRipeness;

		// Token: 0x040021D5 RID: 8661
		private static readonly IntPtr NativeFieldInfoPtr__scaleInResourceTime;

		// Token: 0x040021D6 RID: 8662
		private static readonly IntPtr NativeFieldInfoPtr__fastForwardMinHours;

		// Token: 0x040021D7 RID: 8663
		private static readonly IntPtr NativeFieldInfoPtr__minSpawnTimeStep;

		// Token: 0x040021D8 RID: 8664
		private static readonly IntPtr NativeFieldInfoPtr__spawnStartTimeOfDay;

		// Token: 0x040021D9 RID: 8665
		private static readonly IntPtr NativeFieldInfoPtr__spawnEndTimeOfDay;

		// Token: 0x040021DA RID: 8666
		private static readonly IntPtr NativeFieldInfoPtr__waterUsedPerHour;

		// Token: 0x040021DB RID: 8667
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefab_Public_get_GameObject_0;

		// Token: 0x040021DC RID: 8668
		private static readonly IntPtr NativeMethodInfoPtr_get_PrimaryResourceType_Public_get_IdentifiableType_0;

		// Token: 0x040021DD RID: 8669
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxActiveSpawns_Public_get_Int32_0;

		// Token: 0x040021DE RID: 8670
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxTotalLifetimeSpawns_Public_get_Int32_0;

		// Token: 0x040021DF RID: 8671
		private static readonly IntPtr NativeMethodInfoPtr_get_MinSpawnIntervalGameHours_Public_get_Single_0;

		// Token: 0x040021E0 RID: 8672
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxSpawnIntervalGameHours_Public_get_Single_0;

		// Token: 0x040021E1 RID: 8673
		private static readonly IntPtr NativeMethodInfoPtr_get_WaterUsedPerHour_Public_get_Single_0;

		// Token: 0x040021E2 RID: 8674
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxWaterStored_Public_get_Single_0;

		// Token: 0x040021E3 RID: 8675
		private static readonly IntPtr NativeMethodInfoPtr_get_WateredTimeFactor_Public_get_Single_0;

		// Token: 0x040021E4 RID: 8676
		private static readonly IntPtr NativeMethodInfoPtr_get_MinBonusRipeness_Public_get_Single_0;

		// Token: 0x040021E5 RID: 8677
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxBonusRipeness_Public_get_Single_0;

		// Token: 0x040021E6 RID: 8678
		private static readonly IntPtr NativeMethodInfoPtr_get_ScaleInResourceTime_Public_get_Single_0;

		// Token: 0x040021E7 RID: 8679
		private static readonly IntPtr NativeMethodInfoPtr_get_FastForwardMinHours_Public_get_Single_0;

		// Token: 0x040021E8 RID: 8680
		private static readonly IntPtr NativeMethodInfoPtr_get_MinSpawnTimeStep_Public_get_Single_0;

		// Token: 0x040021E9 RID: 8681
		private static readonly IntPtr NativeMethodInfoPtr_get_SpawnStartTimeOfDay_Public_get_Single_0;

		// Token: 0x040021EA RID: 8682
		private static readonly IntPtr NativeMethodInfoPtr_get_SpawnEndTimeOfDay_Public_get_Single_0;

		// Token: 0x040021EB RID: 8683
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
