using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AA0 RID: 2720
	public class LandPlotV02 : VersionedPersistedDataSet<LandPlotV01>
	{
		// Token: 0x0600DE8A RID: 56970 RVA: 0x003AD01C File Offset: 0x003AB21C
		// Note: this type is marked as 'beforefieldinit'.
		static LandPlotV02()
		{
			Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "LandPlotV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr);
			LandPlotV02.NativeFieldInfoPtr_FeederNextTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "FeederNextTime");
			LandPlotV02.NativeFieldInfoPtr_FeederPendingCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "FeederPendingCount");
			LandPlotV02.NativeFieldInfoPtr_FeederCycleSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "FeederCycleSpeed");
			LandPlotV02.NativeFieldInfoPtr_CollectorNextTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "CollectorNextTime");
			LandPlotV02.NativeFieldInfoPtr_AttachedDeathTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "AttachedDeathTime");
			LandPlotV02.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "TypeId");
			LandPlotV02.NativeFieldInfoPtr_ResourceGrowerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "ResourceGrowerId");
			LandPlotV02.NativeFieldInfoPtr_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "ID");
			LandPlotV02.NativeFieldInfoPtr_Upgrades = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "Upgrades");
			LandPlotV02.NativeFieldInfoPtr_SiloAmmo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "SiloAmmo");
			LandPlotV02.NativeFieldInfoPtr_SiloActivatorIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "SiloActivatorIndices");
			LandPlotV02.NativeFieldInfoPtr_AshUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "AshUnits");
			LandPlotV02.NativeFieldInfoPtr_TrackedActors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "TrackedActors");
			LandPlotV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, 100689917);
			LandPlotV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, 100689918);
			LandPlotV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, 100689919);
			LandPlotV02.NativeMethodInfoPtr__ctor_Public_Void_LandPlotV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, 100689920);
			LandPlotV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, 100689921);
			LandPlotV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, 100689922);
			LandPlotV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_LandPlotV02_LandPlotV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, 100689923);
			LandPlotV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_LandPlotV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, 100689924);
		}

		// Token: 0x170046E2 RID: 18146
		// (get) Token: 0x0600DE8B RID: 56971 RVA: 0x003AD1F0 File Offset: 0x003AB3F0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269171, XrefRangeEnd = 269173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170046E3 RID: 18147
		// (get) Token: 0x0600DE8C RID: 56972 RVA: 0x003AD234 File Offset: 0x003AB434
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DE8D RID: 56973 RVA: 0x003AD27C File Offset: 0x003AB47C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 269195, RefRangeEnd = 269196, XrefRangeStart = 269173, XrefRangeEnd = 269195, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LandPlotV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE8E RID: 56974 RVA: 0x003AD2B8 File Offset: 0x003AB4B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 269218, RefRangeEnd = 269219, XrefRangeStart = 269196, XrefRangeEnd = 269218, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LandPlotV02(LandPlotV01 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.NativeMethodInfoPtr__ctor_Public_Void_LandPlotV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE8F RID: 56975 RVA: 0x003AD304 File Offset: 0x003AB504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269219, XrefRangeEnd = 269291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE90 RID: 56976 RVA: 0x003AD354 File Offset: 0x003AB554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269291, XrefRangeEnd = 269361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE91 RID: 56977 RVA: 0x003AD3A4 File Offset: 0x003AB5A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 269396, RefRangeEnd = 269398, XrefRangeStart = 269361, XrefRangeEnd = 269396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(LandPlotV02 expected, LandPlotV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_LandPlotV02_LandPlotV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE92 RID: 56978 RVA: 0x003AD3EC File Offset: 0x003AB5EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269398, XrefRangeEnd = 269447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(LandPlotV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LandPlotV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_LandPlotV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DE93 RID: 56979 RVA: 0x00077354 File Offset: 0x00075554
		public LandPlotV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046D5 RID: 18133
		// (get) Token: 0x0600DE94 RID: 56980 RVA: 0x003AD43C File Offset: 0x003AB63C
		// (set) Token: 0x0600DE95 RID: 56981 RVA: 0x0007735D File Offset: 0x0007555D
		public unsafe double FeederNextTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_FeederNextTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_FeederNextTime)) = value;
			}
		}

		// Token: 0x170046D6 RID: 18134
		// (get) Token: 0x0600DE96 RID: 56982 RVA: 0x003AD464 File Offset: 0x003AB664
		// (set) Token: 0x0600DE97 RID: 56983 RVA: 0x00077378 File Offset: 0x00075578
		public unsafe int FeederPendingCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_FeederPendingCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_FeederPendingCount)) = value;
			}
		}

		// Token: 0x170046D7 RID: 18135
		// (get) Token: 0x0600DE98 RID: 56984 RVA: 0x003AD48C File Offset: 0x003AB68C
		// (set) Token: 0x0600DE99 RID: 56985 RVA: 0x00077393 File Offset: 0x00075593
		public unsafe SlimeFeeder.FeedSpeed FeederCycleSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_FeederCycleSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_FeederCycleSpeed)) = value;
			}
		}

		// Token: 0x170046D8 RID: 18136
		// (get) Token: 0x0600DE9A RID: 56986 RVA: 0x003AD4B4 File Offset: 0x003AB6B4
		// (set) Token: 0x0600DE9B RID: 56987 RVA: 0x000773AE File Offset: 0x000755AE
		public unsafe double CollectorNextTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_CollectorNextTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_CollectorNextTime)) = value;
			}
		}

		// Token: 0x170046D9 RID: 18137
		// (get) Token: 0x0600DE9C RID: 56988 RVA: 0x003AD4DC File Offset: 0x003AB6DC
		// (set) Token: 0x0600DE9D RID: 56989 RVA: 0x000773C9 File Offset: 0x000755C9
		public unsafe double AttachedDeathTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_AttachedDeathTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_AttachedDeathTime)) = value;
			}
		}

		// Token: 0x170046DA RID: 18138
		// (get) Token: 0x0600DE9E RID: 56990 RVA: 0x003AD504 File Offset: 0x003AB704
		// (set) Token: 0x0600DE9F RID: 56991 RVA: 0x000773E4 File Offset: 0x000755E4
		public unsafe LandPlot.Id TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x170046DB RID: 18139
		// (get) Token: 0x0600DEA0 RID: 56992 RVA: 0x003AD52C File Offset: 0x003AB72C
		// (set) Token: 0x0600DEA1 RID: 56993 RVA: 0x000773FF File Offset: 0x000755FF
		public unsafe int ResourceGrowerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_ResourceGrowerId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_ResourceGrowerId)) = value;
			}
		}

		// Token: 0x170046DC RID: 18140
		// (get) Token: 0x0600DEA2 RID: 56994 RVA: 0x003AD554 File Offset: 0x003AB754
		// (set) Token: 0x0600DEA3 RID: 56995 RVA: 0x0007741A File Offset: 0x0007561A
		public unsafe string ID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_ID);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_ID), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170046DD RID: 18141
		// (get) Token: 0x0600DEA4 RID: 56996 RVA: 0x003AD57C File Offset: 0x003AB77C
		// (set) Token: 0x0600DEA5 RID: 56997 RVA: 0x00077439 File Offset: 0x00075639
		public unsafe List<LandPlot.Upgrade> Upgrades
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_Upgrades);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LandPlot.Upgrade>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_Upgrades), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046DE RID: 18142
		// (get) Token: 0x0600DEA6 RID: 56998 RVA: 0x003AD5AC File Offset: 0x003AB7AC
		// (set) Token: 0x0600DEA7 RID: 56999 RVA: 0x00077458 File Offset: 0x00075658
		public unsafe Dictionary<string, List<AmmoDataV02>> SiloAmmo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_SiloAmmo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, List<AmmoDataV02>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_SiloAmmo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046DF RID: 18143
		// (get) Token: 0x0600DEA8 RID: 57000 RVA: 0x003AD5DC File Offset: 0x003AB7DC
		// (set) Token: 0x0600DEA9 RID: 57001 RVA: 0x00077477 File Offset: 0x00075677
		public unsafe List<int> SiloActivatorIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_SiloActivatorIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_SiloActivatorIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046E0 RID: 18144
		// (get) Token: 0x0600DEAA RID: 57002 RVA: 0x003AD60C File Offset: 0x003AB80C
		// (set) Token: 0x0600DEAB RID: 57003 RVA: 0x00077496 File Offset: 0x00075696
		public unsafe float AshUnits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_AshUnits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_AshUnits)) = value;
			}
		}

		// Token: 0x170046E1 RID: 18145
		// (get) Token: 0x0600DEAC RID: 57004 RVA: 0x003AD634 File Offset: 0x003AB834
		// (set) Token: 0x0600DEAD RID: 57005 RVA: 0x000774B1 File Offset: 0x000756B1
		public unsafe TrackedActorsV01 TrackedActors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_TrackedActors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TrackedActorsV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.NativeFieldInfoPtr_TrackedActors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040090DB RID: 37083
		private static readonly IntPtr NativeFieldInfoPtr_FeederNextTime;

		// Token: 0x040090DC RID: 37084
		private static readonly IntPtr NativeFieldInfoPtr_FeederPendingCount;

		// Token: 0x040090DD RID: 37085
		private static readonly IntPtr NativeFieldInfoPtr_FeederCycleSpeed;

		// Token: 0x040090DE RID: 37086
		private static readonly IntPtr NativeFieldInfoPtr_CollectorNextTime;

		// Token: 0x040090DF RID: 37087
		private static readonly IntPtr NativeFieldInfoPtr_AttachedDeathTime;

		// Token: 0x040090E0 RID: 37088
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x040090E1 RID: 37089
		private static readonly IntPtr NativeFieldInfoPtr_ResourceGrowerId;

		// Token: 0x040090E2 RID: 37090
		private static readonly IntPtr NativeFieldInfoPtr_ID;

		// Token: 0x040090E3 RID: 37091
		private static readonly IntPtr NativeFieldInfoPtr_Upgrades;

		// Token: 0x040090E4 RID: 37092
		private static readonly IntPtr NativeFieldInfoPtr_SiloAmmo;

		// Token: 0x040090E5 RID: 37093
		private static readonly IntPtr NativeFieldInfoPtr_SiloActivatorIndices;

		// Token: 0x040090E6 RID: 37094
		private static readonly IntPtr NativeFieldInfoPtr_AshUnits;

		// Token: 0x040090E7 RID: 37095
		private static readonly IntPtr NativeFieldInfoPtr_TrackedActors;

		// Token: 0x040090E8 RID: 37096
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040090E9 RID: 37097
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040090EA RID: 37098
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040090EB RID: 37099
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_LandPlotV01_0;

		// Token: 0x040090EC RID: 37100
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040090ED RID: 37101
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040090EE RID: 37102
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_LandPlotV02_LandPlotV02_0;

		// Token: 0x040090EF RID: 37103
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_LandPlotV01_0;

		// Token: 0x020016A0 RID: 5792
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.LandPlotV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017FE9 RID: 98281 RVA: 0x005A5EA0 File Offset: 0x005A40A0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr);
				LandPlotV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, "<>9");
				LandPlotV02.__c.NativeFieldInfoPtr___9__19_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, "<>9__19_0");
				LandPlotV02.__c.NativeFieldInfoPtr___9__19_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, "<>9__19_1");
				LandPlotV02.__c.NativeFieldInfoPtr___9__19_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, "<>9__19_3");
				LandPlotV02.__c.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, "<>9__20_0");
				LandPlotV02.__c.NativeFieldInfoPtr___9__20_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, "<>9__20_1");
				LandPlotV02.__c.NativeFieldInfoPtr___9__20_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, "<>9__20_2");
				LandPlotV02.__c.NativeFieldInfoPtr___9__20_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, "<>9__20_3");
				LandPlotV02.__c.NativeFieldInfoPtr___9__21_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, "<>9__21_0");
				LandPlotV02.__c.NativeFieldInfoPtr___9__22_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, "<>9__22_0");
				LandPlotV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, 100689926);
				LandPlotV02.__c.NativeMethodInfoPtr__LoadData_b__19_0_Internal_Upgrade_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, 100689927);
				LandPlotV02.__c.NativeMethodInfoPtr__LoadData_b__19_1_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, 100689928);
				LandPlotV02.__c.NativeMethodInfoPtr__LoadData_b__19_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, 100689929);
				LandPlotV02.__c.NativeMethodInfoPtr__WriteData_b__20_0_Internal_Int32_Upgrade_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, 100689930);
				LandPlotV02.__c.NativeMethodInfoPtr__WriteData_b__20_1_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, 100689931);
				LandPlotV02.__c.NativeMethodInfoPtr__WriteData_b__20_2_Internal_Void_BinaryWriter_List_1_AmmoDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, 100689932);
				LandPlotV02.__c.NativeMethodInfoPtr__WriteData_b__20_3_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, 100689933);
				LandPlotV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__21_0_Internal_Void_List_1_AmmoDataV02_List_1_AmmoDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, 100689934);
				LandPlotV02.__c.NativeMethodInfoPtr__UpgradeFrom_b__22_0_Internal_AmmoDataV02_AmmoDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr, 100689935);
			}

			// Token: 0x06017FEA RID: 98282 RVA: 0x005A605C File Offset: 0x005A425C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlotV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FEB RID: 98283 RVA: 0x005A6098 File Offset: 0x005A4298
			[CallerCount(0)]
			public unsafe LandPlot.Upgrade _LoadData_b__19_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c.NativeMethodInfoPtr__LoadData_b__19_0_Internal_Upgrade_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017FEC RID: 98284 RVA: 0x005A60E4 File Offset: 0x005A42E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__19_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c.NativeMethodInfoPtr__LoadData_b__19_1_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06017FED RID: 98285 RVA: 0x005A612C File Offset: 0x005A432C
			[CallerCount(0)]
			public unsafe int _LoadData_b__19_3(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c.NativeMethodInfoPtr__LoadData_b__19_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017FEE RID: 98286 RVA: 0x005A6178 File Offset: 0x005A4378
			[CallerCount(0)]
			public unsafe int _WriteData_b__20_0(LandPlot.Upgrade v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c.NativeMethodInfoPtr__WriteData_b__20_0_Internal_Int32_Upgrade_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017FEF RID: 98287 RVA: 0x005A61C4 File Offset: 0x005A43C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__20_1(BinaryWriter w, string key)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c.NativeMethodInfoPtr__WriteData_b__20_1_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FF0 RID: 98288 RVA: 0x005A6218 File Offset: 0x005A4418
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269027, XrefRangeEnd = 269030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__20_2(BinaryWriter w, List<AmmoDataV02> val)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(val);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c.NativeMethodInfoPtr__WriteData_b__20_2_Internal_Void_BinaryWriter_List_1_AmmoDataV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FF1 RID: 98289 RVA: 0x005A626C File Offset: 0x005A446C
			[CallerCount(0)]
			public unsafe int _WriteData_b__20_3(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c.NativeMethodInfoPtr__WriteData_b__20_3_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017FF2 RID: 98290 RVA: 0x005A62B8 File Offset: 0x005A44B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269030, XrefRangeEnd = 269031, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__21_0(List<AmmoDataV02> e, List<AmmoDataV02> a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__21_0_Internal_Void_List_1_AmmoDataV02_List_1_AmmoDataV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017FF3 RID: 98291 RVA: 0x005A630C File Offset: 0x005A450C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269031, XrefRangeEnd = 269035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AmmoDataV02 _UpgradeFrom_b__22_0(AmmoDataV01 ammoDataV01)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ammoDataV01);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c.NativeMethodInfoPtr__UpgradeFrom_b__22_0_Internal_AmmoDataV02_AmmoDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AmmoDataV02>(intPtr3) : null;
			}

			// Token: 0x06017FF4 RID: 98292 RVA: 0x000CAF1A File Offset: 0x000C911A
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B07 RID: 31495
			// (get) Token: 0x06017FF5 RID: 98293 RVA: 0x005A635C File Offset: 0x005A455C
			// (set) Token: 0x06017FF6 RID: 98294 RVA: 0x000CAF23 File Offset: 0x000C9123
			public unsafe static LandPlotV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LandPlotV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B08 RID: 31496
			// (get) Token: 0x06017FF7 RID: 98295 RVA: 0x005A6384 File Offset: 0x005A4584
			// (set) Token: 0x06017FF8 RID: 98296 RVA: 0x000CAF35 File Offset: 0x000C9135
			public unsafe static Func<int, LandPlot.Upgrade> __9__19_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV02.__c.NativeFieldInfoPtr___9__19_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, LandPlot.Upgrade>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV02.__c.NativeFieldInfoPtr___9__19_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B09 RID: 31497
			// (get) Token: 0x06017FF9 RID: 98297 RVA: 0x005A63AC File Offset: 0x005A45AC
			// (set) Token: 0x06017FFA RID: 98298 RVA: 0x000CAF47 File Offset: 0x000C9147
			public unsafe static Func<BinaryReader, string> __9__19_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV02.__c.NativeFieldInfoPtr___9__19_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV02.__c.NativeFieldInfoPtr___9__19_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B0A RID: 31498
			// (get) Token: 0x06017FFB RID: 98299 RVA: 0x005A63D4 File Offset: 0x005A45D4
			// (set) Token: 0x06017FFC RID: 98300 RVA: 0x000CAF59 File Offset: 0x000C9159
			public unsafe static Func<int, int> __9__19_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV02.__c.NativeFieldInfoPtr___9__19_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV02.__c.NativeFieldInfoPtr___9__19_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B0B RID: 31499
			// (get) Token: 0x06017FFD RID: 98301 RVA: 0x005A63FC File Offset: 0x005A45FC
			// (set) Token: 0x06017FFE RID: 98302 RVA: 0x000CAF6B File Offset: 0x000C916B
			public unsafe static Func<LandPlot.Upgrade, int> __9__20_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV02.__c.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LandPlot.Upgrade, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV02.__c.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B0C RID: 31500
			// (get) Token: 0x06017FFF RID: 98303 RVA: 0x005A6424 File Offset: 0x005A4624
			// (set) Token: 0x06018000 RID: 98304 RVA: 0x000CAF7D File Offset: 0x000C917D
			public unsafe static Action<BinaryWriter, string> __9__20_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV02.__c.NativeFieldInfoPtr___9__20_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV02.__c.NativeFieldInfoPtr___9__20_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B0D RID: 31501
			// (get) Token: 0x06018001 RID: 98305 RVA: 0x005A644C File Offset: 0x005A464C
			// (set) Token: 0x06018002 RID: 98306 RVA: 0x000CAF8F File Offset: 0x000C918F
			public unsafe static Action<BinaryWriter, List<AmmoDataV02>> __9__20_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV02.__c.NativeFieldInfoPtr___9__20_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, List<AmmoDataV02>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV02.__c.NativeFieldInfoPtr___9__20_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B0E RID: 31502
			// (get) Token: 0x06018003 RID: 98307 RVA: 0x005A6474 File Offset: 0x005A4674
			// (set) Token: 0x06018004 RID: 98308 RVA: 0x000CAFA1 File Offset: 0x000C91A1
			public unsafe static Func<int, int> __9__20_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV02.__c.NativeFieldInfoPtr___9__20_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV02.__c.NativeFieldInfoPtr___9__20_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B0F RID: 31503
			// (get) Token: 0x06018005 RID: 98309 RVA: 0x005A649C File Offset: 0x005A469C
			// (set) Token: 0x06018006 RID: 98310 RVA: 0x000CAFB3 File Offset: 0x000C91B3
			public unsafe static Action<List<AmmoDataV02>, List<AmmoDataV02>> __9__21_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV02.__c.NativeFieldInfoPtr___9__21_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<List<AmmoDataV02>, List<AmmoDataV02>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV02.__c.NativeFieldInfoPtr___9__21_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B10 RID: 31504
			// (get) Token: 0x06018007 RID: 98311 RVA: 0x005A64C4 File Offset: 0x005A46C4
			// (set) Token: 0x06018008 RID: 98312 RVA: 0x000CAFC5 File Offset: 0x000C91C5
			public unsafe static Func<AmmoDataV01, AmmoDataV02> __9__22_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LandPlotV02.__c.NativeFieldInfoPtr___9__22_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<AmmoDataV01, AmmoDataV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LandPlotV02.__c.NativeFieldInfoPtr___9__22_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F869 RID: 63593
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F86A RID: 63594
			private static readonly IntPtr NativeFieldInfoPtr___9__19_0;

			// Token: 0x0400F86B RID: 63595
			private static readonly IntPtr NativeFieldInfoPtr___9__19_1;

			// Token: 0x0400F86C RID: 63596
			private static readonly IntPtr NativeFieldInfoPtr___9__19_3;

			// Token: 0x0400F86D RID: 63597
			private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

			// Token: 0x0400F86E RID: 63598
			private static readonly IntPtr NativeFieldInfoPtr___9__20_1;

			// Token: 0x0400F86F RID: 63599
			private static readonly IntPtr NativeFieldInfoPtr___9__20_2;

			// Token: 0x0400F870 RID: 63600
			private static readonly IntPtr NativeFieldInfoPtr___9__20_3;

			// Token: 0x0400F871 RID: 63601
			private static readonly IntPtr NativeFieldInfoPtr___9__21_0;

			// Token: 0x0400F872 RID: 63602
			private static readonly IntPtr NativeFieldInfoPtr___9__22_0;

			// Token: 0x0400F873 RID: 63603
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F874 RID: 63604
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__19_0_Internal_Upgrade_Int32_0;

			// Token: 0x0400F875 RID: 63605
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__19_1_Internal_String_BinaryReader_0;

			// Token: 0x0400F876 RID: 63606
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__19_3_Internal_Int32_Int32_0;

			// Token: 0x0400F877 RID: 63607
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__20_0_Internal_Int32_Upgrade_0;

			// Token: 0x0400F878 RID: 63608
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__20_1_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400F879 RID: 63609
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__20_2_Internal_Void_BinaryWriter_List_1_AmmoDataV02_0;

			// Token: 0x0400F87A RID: 63610
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__20_3_Internal_Int32_Int32_0;

			// Token: 0x0400F87B RID: 63611
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__21_0_Internal_Void_List_1_AmmoDataV02_List_1_AmmoDataV02_0;

			// Token: 0x0400F87C RID: 63612
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeFrom_b__22_0_Internal_AmmoDataV02_AmmoDataV01_0;
		}

		// Token: 0x020016A1 RID: 5793
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.LandPlotV02+<>c__DisplayClass19_0")]
		public sealed class __c__DisplayClass19_0 : Object
		{
			// Token: 0x06018009 RID: 98313 RVA: 0x005A64EC File Offset: 0x005A46EC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass19_0()
			{
				Il2CppClassPointerStore<LandPlotV02.__c__DisplayClass19_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LandPlotV02>.NativeClassPtr, "<>c__DisplayClass19_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LandPlotV02.__c__DisplayClass19_0>.NativeClassPtr);
				LandPlotV02.__c__DisplayClass19_0.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LandPlotV02.__c__DisplayClass19_0>.NativeClassPtr, "reader");
				LandPlotV02.__c__DisplayClass19_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c__DisplayClass19_0>.NativeClassPtr, 100689936);
				LandPlotV02.__c__DisplayClass19_0.NativeMethodInfoPtr__LoadData_b__2_Internal_List_1_AmmoDataV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LandPlotV02.__c__DisplayClass19_0>.NativeClassPtr, 100689937);
			}

			// Token: 0x0601800A RID: 98314 RVA: 0x005A6554 File Offset: 0x005A4754
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass19_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LandPlotV02.__c__DisplayClass19_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c__DisplayClass19_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601800B RID: 98315 RVA: 0x005A6590 File Offset: 0x005A4790
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269035, XrefRangeEnd = 269171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe List<AmmoDataV02> _LoadData_b__2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LandPlotV02.__c__DisplayClass19_0.NativeMethodInfoPtr__LoadData_b__2_Internal_List_1_AmmoDataV02_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV02>>(intPtr3) : null;
			}

			// Token: 0x0601800C RID: 98316 RVA: 0x000CAFD7 File Offset: 0x000C91D7
			public __c__DisplayClass19_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B11 RID: 31505
			// (get) Token: 0x0601800D RID: 98317 RVA: 0x005A65E0 File Offset: 0x005A47E0
			// (set) Token: 0x0601800E RID: 98318 RVA: 0x000CAFE0 File Offset: 0x000C91E0
			public unsafe BinaryReader reader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.__c__DisplayClass19_0.NativeFieldInfoPtr_reader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LandPlotV02.__c__DisplayClass19_0.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F87D RID: 63613
			private static readonly IntPtr NativeFieldInfoPtr_reader;

			// Token: 0x0400F87E RID: 63614
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F87F RID: 63615
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__2_Internal_List_1_AmmoDataV02_BinaryReader_0;
		}
	}
}
