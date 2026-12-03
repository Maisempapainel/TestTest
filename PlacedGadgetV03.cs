using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AB2 RID: 2738
	public class PlacedGadgetV03 : VersionedPersistedDataSet<PlacedGadgetV02>
	{
		// Token: 0x0600DFBF RID: 57279 RVA: 0x003B1B04 File Offset: 0x003AFD04
		// Note: this type is marked as 'beforefieldinit'.
		static PlacedGadgetV03()
		{
			Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlacedGadgetV03");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr);
			PlacedGadgetV03.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "TypeId");
			PlacedGadgetV03.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "ActorId");
			PlacedGadgetV03.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "Ammo");
			PlacedGadgetV03.NativeFieldInfoPtr_WaitForChargeupTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "WaitForChargeupTime");
			PlacedGadgetV03.NativeFieldInfoPtr_BehaviorEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "BehaviorEndTime");
			PlacedGadgetV03.NativeFieldInfoPtr_GadgetBehaviorRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "GadgetBehaviorRotation");
			PlacedGadgetV03.NativeFieldInfoPtr_LastSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "LastSpawnTime");
			PlacedGadgetV03.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "SceneGroup");
			PlacedGadgetV03.NativeFieldInfoPtr_LegacyDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "LegacyDrone");
			PlacedGadgetV03.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "Pos");
			PlacedGadgetV03.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "Rot");
			PlacedGadgetV03.NativeFieldInfoPtr_BaitTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "BaitTypeId");
			PlacedGadgetV03.NativeFieldInfoPtr_GordoTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "GordoTypeId");
			PlacedGadgetV03.NativeFieldInfoPtr_GordoEatenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "GordoEatenCount");
			PlacedGadgetV03.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "Fashions");
			PlacedGadgetV03.NativeFieldInfoPtr_RelatedDisruptionAreas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "RelatedDisruptionAreas");
			PlacedGadgetV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, 100690141);
			PlacedGadgetV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, 100690142);
			PlacedGadgetV03.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, 100690143);
			PlacedGadgetV03.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, 100690144);
			PlacedGadgetV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, 100690145);
			PlacedGadgetV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, 100690146);
			PlacedGadgetV03.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV03_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, 100690147);
			PlacedGadgetV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV03_PlacedGadgetV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, 100690148);
			PlacedGadgetV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, 100690149);
		}

		// Token: 0x1700473D RID: 18237
		// (get) Token: 0x0600DFC0 RID: 57280 RVA: 0x003B1D28 File Offset: 0x003AFF28
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277386, XrefRangeEnd = 277388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700473E RID: 18238
		// (get) Token: 0x0600DFC1 RID: 57281 RVA: 0x003B1D6C File Offset: 0x003AFF6C
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DFC2 RID: 57282 RVA: 0x003B1DB4 File Offset: 0x003AFFB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277388, XrefRangeEnd = 277410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV03() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV03.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFC3 RID: 57283 RVA: 0x003B1DF0 File Offset: 0x003AFFF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 277432, RefRangeEnd = 277433, XrefRangeStart = 277410, XrefRangeEnd = 277432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV03(PlacedGadgetV02 legacyGadget) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyGadget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV03.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV02_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFC4 RID: 57284 RVA: 0x003B1E3C File Offset: 0x003B003C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277433, XrefRangeEnd = 277481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFC5 RID: 57285 RVA: 0x003B1E8C File Offset: 0x003B008C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277481, XrefRangeEnd = 277523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFC6 RID: 57286 RVA: 0x003B1EDC File Offset: 0x003B00DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277523, XrefRangeEnd = 277548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlacedGadgetV03 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV03.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV03_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV03>(intPtr3) : null;
		}

		// Token: 0x0600DFC7 RID: 57287 RVA: 0x003B1F20 File Offset: 0x003B0120
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277548, XrefRangeEnd = 277568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlacedGadgetV03 expected, PlacedGadgetV03 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV03_PlacedGadgetV03_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFC8 RID: 57288 RVA: 0x003B1F68 File Offset: 0x003B0168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277568, XrefRangeEnd = 277581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlacedGadgetV02 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFC9 RID: 57289 RVA: 0x00077AF8 File Offset: 0x00075CF8
		public PlacedGadgetV03(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700472D RID: 18221
		// (get) Token: 0x0600DFCA RID: 57290 RVA: 0x003B1FB8 File Offset: 0x003B01B8
		// (set) Token: 0x0600DFCB RID: 57291 RVA: 0x00077B01 File Offset: 0x00075D01
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x1700472E RID: 18222
		// (get) Token: 0x0600DFCC RID: 57292 RVA: 0x003B1FE0 File Offset: 0x003B01E0
		// (set) Token: 0x0600DFCD RID: 57293 RVA: 0x00077B1C File Offset: 0x00075D1C
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x1700472F RID: 18223
		// (get) Token: 0x0600DFCE RID: 57294 RVA: 0x003B2008 File Offset: 0x003B0208
		// (set) Token: 0x0600DFCF RID: 57295 RVA: 0x00077B37 File Offset: 0x00075D37
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004730 RID: 18224
		// (get) Token: 0x0600DFD0 RID: 57296 RVA: 0x003B2038 File Offset: 0x003B0238
		// (set) Token: 0x0600DFD1 RID: 57297 RVA: 0x00077B56 File Offset: 0x00075D56
		public unsafe double WaitForChargeupTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_WaitForChargeupTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_WaitForChargeupTime)) = value;
			}
		}

		// Token: 0x17004731 RID: 18225
		// (get) Token: 0x0600DFD2 RID: 57298 RVA: 0x003B2060 File Offset: 0x003B0260
		// (set) Token: 0x0600DFD3 RID: 57299 RVA: 0x00077B71 File Offset: 0x00075D71
		public unsafe double BehaviorEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_BehaviorEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_BehaviorEndTime)) = value;
			}
		}

		// Token: 0x17004732 RID: 18226
		// (get) Token: 0x0600DFD4 RID: 57300 RVA: 0x003B2088 File Offset: 0x003B0288
		// (set) Token: 0x0600DFD5 RID: 57301 RVA: 0x00077B8C File Offset: 0x00075D8C
		public unsafe double GadgetBehaviorRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_GadgetBehaviorRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_GadgetBehaviorRotation)) = value;
			}
		}

		// Token: 0x17004733 RID: 18227
		// (get) Token: 0x0600DFD6 RID: 57302 RVA: 0x003B20B0 File Offset: 0x003B02B0
		// (set) Token: 0x0600DFD7 RID: 57303 RVA: 0x00077BA7 File Offset: 0x00075DA7
		public unsafe double LastSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_LastSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_LastSpawnTime)) = value;
			}
		}

		// Token: 0x17004734 RID: 18228
		// (get) Token: 0x0600DFD8 RID: 57304 RVA: 0x003B20D8 File Offset: 0x003B02D8
		// (set) Token: 0x0600DFD9 RID: 57305 RVA: 0x00077BC2 File Offset: 0x00075DC2
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004735 RID: 18229
		// (get) Token: 0x0600DFDA RID: 57306 RVA: 0x003B2100 File Offset: 0x003B0300
		// (set) Token: 0x0600DFDB RID: 57307 RVA: 0x00077BDD File Offset: 0x00075DDD
		public unsafe LegacyDroneGadgetV01 LegacyDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_LegacyDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LegacyDroneGadgetV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_LegacyDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004736 RID: 18230
		// (get) Token: 0x0600DFDC RID: 57308 RVA: 0x003B2130 File Offset: 0x003B0330
		// (set) Token: 0x0600DFDD RID: 57309 RVA: 0x00077BFC File Offset: 0x00075DFC
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004737 RID: 18231
		// (get) Token: 0x0600DFDE RID: 57310 RVA: 0x003B2160 File Offset: 0x003B0360
		// (set) Token: 0x0600DFDF RID: 57311 RVA: 0x00077C1B File Offset: 0x00075E1B
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004738 RID: 18232
		// (get) Token: 0x0600DFE0 RID: 57312 RVA: 0x003B2190 File Offset: 0x003B0390
		// (set) Token: 0x0600DFE1 RID: 57313 RVA: 0x00077C3A File Offset: 0x00075E3A
		public unsafe int BaitTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_BaitTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_BaitTypeId)) = value;
			}
		}

		// Token: 0x17004739 RID: 18233
		// (get) Token: 0x0600DFE2 RID: 57314 RVA: 0x003B21B8 File Offset: 0x003B03B8
		// (set) Token: 0x0600DFE3 RID: 57315 RVA: 0x00077C55 File Offset: 0x00075E55
		public unsafe int GordoTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_GordoTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_GordoTypeId)) = value;
			}
		}

		// Token: 0x1700473A RID: 18234
		// (get) Token: 0x0600DFE4 RID: 57316 RVA: 0x003B21E0 File Offset: 0x003B03E0
		// (set) Token: 0x0600DFE5 RID: 57317 RVA: 0x00077C70 File Offset: 0x00075E70
		public unsafe int GordoEatenCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_GordoEatenCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_GordoEatenCount)) = value;
			}
		}

		// Token: 0x1700473B RID: 18235
		// (get) Token: 0x0600DFE6 RID: 57318 RVA: 0x003B2208 File Offset: 0x003B0408
		// (set) Token: 0x0600DFE7 RID: 57319 RVA: 0x00077C8B File Offset: 0x00075E8B
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700473C RID: 18236
		// (get) Token: 0x0600DFE8 RID: 57320 RVA: 0x003B2238 File Offset: 0x003B0438
		// (set) Token: 0x0600DFE9 RID: 57321 RVA: 0x00077CAA File Offset: 0x00075EAA
		public unsafe List<int> RelatedDisruptionAreas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_RelatedDisruptionAreas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV03.NativeFieldInfoPtr_RelatedDisruptionAreas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040091AD RID: 37293
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x040091AE RID: 37294
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x040091AF RID: 37295
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x040091B0 RID: 37296
		private static readonly IntPtr NativeFieldInfoPtr_WaitForChargeupTime;

		// Token: 0x040091B1 RID: 37297
		private static readonly IntPtr NativeFieldInfoPtr_BehaviorEndTime;

		// Token: 0x040091B2 RID: 37298
		private static readonly IntPtr NativeFieldInfoPtr_GadgetBehaviorRotation;

		// Token: 0x040091B3 RID: 37299
		private static readonly IntPtr NativeFieldInfoPtr_LastSpawnTime;

		// Token: 0x040091B4 RID: 37300
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x040091B5 RID: 37301
		private static readonly IntPtr NativeFieldInfoPtr_LegacyDrone;

		// Token: 0x040091B6 RID: 37302
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x040091B7 RID: 37303
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x040091B8 RID: 37304
		private static readonly IntPtr NativeFieldInfoPtr_BaitTypeId;

		// Token: 0x040091B9 RID: 37305
		private static readonly IntPtr NativeFieldInfoPtr_GordoTypeId;

		// Token: 0x040091BA RID: 37306
		private static readonly IntPtr NativeFieldInfoPtr_GordoEatenCount;

		// Token: 0x040091BB RID: 37307
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x040091BC RID: 37308
		private static readonly IntPtr NativeFieldInfoPtr_RelatedDisruptionAreas;

		// Token: 0x040091BD RID: 37309
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040091BE RID: 37310
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040091BF RID: 37311
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040091C0 RID: 37312
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV02_0;

		// Token: 0x040091C1 RID: 37313
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040091C2 RID: 37314
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040091C3 RID: 37315
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV03_BinaryReader_0;

		// Token: 0x040091C4 RID: 37316
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV03_PlacedGadgetV03_0;

		// Token: 0x040091C5 RID: 37317
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV02_0;

		// Token: 0x020016CD RID: 5837
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlacedGadgetV03+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060180DC RID: 98524 RVA: 0x005A93C4 File Offset: 0x005A75C4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlacedGadgetV03>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr);
				PlacedGadgetV03.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr, "<>9");
				PlacedGadgetV03.__c.NativeFieldInfoPtr___9__22_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr, "<>9__22_0");
				PlacedGadgetV03.__c.NativeFieldInfoPtr___9__22_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr, "<>9__22_1");
				PlacedGadgetV03.__c.NativeFieldInfoPtr___9__23_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr, "<>9__23_0");
				PlacedGadgetV03.__c.NativeFieldInfoPtr___9__23_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr, "<>9__23_1");
				PlacedGadgetV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr, 100690151);
				PlacedGadgetV03.__c.NativeMethodInfoPtr__LoadData_b__22_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr, 100690152);
				PlacedGadgetV03.__c.NativeMethodInfoPtr__LoadData_b__22_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr, 100690153);
				PlacedGadgetV03.__c.NativeMethodInfoPtr__WriteData_b__23_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr, 100690154);
				PlacedGadgetV03.__c.NativeMethodInfoPtr__WriteData_b__23_1_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr, 100690155);
			}

			// Token: 0x060180DD RID: 98525 RVA: 0x005A94B8 File Offset: 0x005A76B8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV03.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060180DE RID: 98526 RVA: 0x005A94F4 File Offset: 0x005A76F4
			[CallerCount(0)]
			public unsafe int _LoadData_b__22_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV03.__c.NativeMethodInfoPtr__LoadData_b__22_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180DF RID: 98527 RVA: 0x005A9540 File Offset: 0x005A7740
			[CallerCount(0)]
			public unsafe int _LoadData_b__22_1(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV03.__c.NativeMethodInfoPtr__LoadData_b__22_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180E0 RID: 98528 RVA: 0x005A958C File Offset: 0x005A778C
			[CallerCount(0)]
			public unsafe int _WriteData_b__23_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV03.__c.NativeMethodInfoPtr__WriteData_b__23_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180E1 RID: 98529 RVA: 0x005A95D8 File Offset: 0x005A77D8
			[CallerCount(0)]
			public unsafe int _WriteData_b__23_1(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV03.__c.NativeMethodInfoPtr__WriteData_b__23_1_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180E2 RID: 98530 RVA: 0x000CB4E7 File Offset: 0x000C96E7
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B3C RID: 31548
			// (get) Token: 0x060180E3 RID: 98531 RVA: 0x005A9624 File Offset: 0x005A7824
			// (set) Token: 0x060180E4 RID: 98532 RVA: 0x000CB4F0 File Offset: 0x000C96F0
			public unsafe static PlacedGadgetV03.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV03.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV03.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV03.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B3D RID: 31549
			// (get) Token: 0x060180E5 RID: 98533 RVA: 0x005A964C File Offset: 0x005A784C
			// (set) Token: 0x060180E6 RID: 98534 RVA: 0x000CB502 File Offset: 0x000C9702
			public unsafe static Func<int, int> __9__22_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV03.__c.NativeFieldInfoPtr___9__22_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV03.__c.NativeFieldInfoPtr___9__22_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B3E RID: 31550
			// (get) Token: 0x060180E7 RID: 98535 RVA: 0x005A9674 File Offset: 0x005A7874
			// (set) Token: 0x060180E8 RID: 98536 RVA: 0x000CB514 File Offset: 0x000C9714
			public unsafe static Func<int, int> __9__22_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV03.__c.NativeFieldInfoPtr___9__22_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV03.__c.NativeFieldInfoPtr___9__22_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B3F RID: 31551
			// (get) Token: 0x060180E9 RID: 98537 RVA: 0x005A969C File Offset: 0x005A789C
			// (set) Token: 0x060180EA RID: 98538 RVA: 0x000CB526 File Offset: 0x000C9726
			public unsafe static Func<int, int> __9__23_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV03.__c.NativeFieldInfoPtr___9__23_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV03.__c.NativeFieldInfoPtr___9__23_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B40 RID: 31552
			// (get) Token: 0x060180EB RID: 98539 RVA: 0x005A96C4 File Offset: 0x005A78C4
			// (set) Token: 0x060180EC RID: 98540 RVA: 0x000CB538 File Offset: 0x000C9738
			public unsafe static Func<int, int> __9__23_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV03.__c.NativeFieldInfoPtr___9__23_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV03.__c.NativeFieldInfoPtr___9__23_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8F6 RID: 63734
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F8F7 RID: 63735
			private static readonly IntPtr NativeFieldInfoPtr___9__22_0;

			// Token: 0x0400F8F8 RID: 63736
			private static readonly IntPtr NativeFieldInfoPtr___9__22_1;

			// Token: 0x0400F8F9 RID: 63737
			private static readonly IntPtr NativeFieldInfoPtr___9__23_0;

			// Token: 0x0400F8FA RID: 63738
			private static readonly IntPtr NativeFieldInfoPtr___9__23_1;

			// Token: 0x0400F8FB RID: 63739
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8FC RID: 63740
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__22_0_Internal_Int32_Int32_0;

			// Token: 0x0400F8FD RID: 63741
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__22_1_Internal_Int32_Int32_0;

			// Token: 0x0400F8FE RID: 63742
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__23_0_Internal_Int32_Int32_0;

			// Token: 0x0400F8FF RID: 63743
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__23_1_Internal_Int32_Int32_0;
		}
	}
}
