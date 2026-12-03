using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AB1 RID: 2737
	public class PlacedGadgetV02 : VersionedPersistedDataSet<PlacedGadgetV01>
	{
		// Token: 0x0600DF95 RID: 57237 RVA: 0x003B1370 File Offset: 0x003AF570
		// Note: this type is marked as 'beforefieldinit'.
		static PlacedGadgetV02()
		{
			Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlacedGadgetV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr);
			PlacedGadgetV02.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "TypeId");
			PlacedGadgetV02.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "ActorId");
			PlacedGadgetV02.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "Ammo");
			PlacedGadgetV02.NativeFieldInfoPtr_WaitForChargeupTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "WaitForChargeupTime");
			PlacedGadgetV02.NativeFieldInfoPtr_GadgetBehaviorRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "GadgetBehaviorRotation");
			PlacedGadgetV02.NativeFieldInfoPtr_LastSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "LastSpawnTime");
			PlacedGadgetV02.NativeFieldInfoPtr_BaitTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "BaitTypeId");
			PlacedGadgetV02.NativeFieldInfoPtr_GordoTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "GordoTypeId");
			PlacedGadgetV02.NativeFieldInfoPtr_GordoEatenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "GordoEatenCount");
			PlacedGadgetV02.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "SceneGroup");
			PlacedGadgetV02.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "Fashions");
			PlacedGadgetV02.NativeFieldInfoPtr_LegacyDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "LegacyDrone");
			PlacedGadgetV02.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "Pos");
			PlacedGadgetV02.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "Rot");
			PlacedGadgetV02.NativeFieldInfoPtr__legacySiteRotationMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "_legacySiteRotationMap");
			PlacedGadgetV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, 100690127);
			PlacedGadgetV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, 100690128);
			PlacedGadgetV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, 100690129);
			PlacedGadgetV02.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, 100690130);
			PlacedGadgetV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, 100690131);
			PlacedGadgetV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, 100690132);
			PlacedGadgetV02.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, 100690133);
			PlacedGadgetV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV02_PlacedGadgetV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, 100690134);
			PlacedGadgetV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, 100690135);
			PlacedGadgetV02.NativeMethodInfoPtr_UpdateRotationBasedOnSiteId_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, 100690136);
		}

		// Token: 0x1700472B RID: 18219
		// (get) Token: 0x0600DF96 RID: 57238 RVA: 0x003B1594 File Offset: 0x003AF794
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271857, XrefRangeEnd = 271859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700472C RID: 18220
		// (get) Token: 0x0600DF97 RID: 57239 RVA: 0x003B15D8 File Offset: 0x003AF7D8
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DF98 RID: 57240 RVA: 0x003B1620 File Offset: 0x003AF820
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 274569, RefRangeEnd = 274570, XrefRangeStart = 271859, XrefRangeEnd = 274569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF99 RID: 57241 RVA: 0x003B165C File Offset: 0x003AF85C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 277282, RefRangeEnd = 277283, XrefRangeStart = 274570, XrefRangeEnd = 277282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV02(PlacedGadgetV01 legacyGadget, string legacySiteId) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyGadget);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(legacySiteId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV02.NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF9A RID: 57242 RVA: 0x003B16BC File Offset: 0x003AF8BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277283, XrefRangeEnd = 277315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF9B RID: 57243 RVA: 0x003B170C File Offset: 0x003AF90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277315, XrefRangeEnd = 277342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF9C RID: 57244 RVA: 0x003B175C File Offset: 0x003AF95C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 277347, RefRangeEnd = 277348, XrefRangeStart = 277342, XrefRangeEnd = 277347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlacedGadgetV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV02.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV02>(intPtr3) : null;
		}

		// Token: 0x0600DF9D RID: 57245 RVA: 0x003B17A0 File Offset: 0x003AF9A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 277365, RefRangeEnd = 277366, XrefRangeStart = 277348, XrefRangeEnd = 277365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlacedGadgetV02 expected, PlacedGadgetV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV02_PlacedGadgetV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF9E RID: 57246 RVA: 0x003B17E8 File Offset: 0x003AF9E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 277366, XrefRangeEnd = 277375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(PlacedGadgetV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF9F RID: 57247 RVA: 0x003B1838 File Offset: 0x003AFA38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 277385, RefRangeEnd = 277386, XrefRangeStart = 277375, XrefRangeEnd = 277385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateRotationBasedOnSiteId(string siteId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(siteId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV02.NativeMethodInfoPtr_UpdateRotationBasedOnSiteId_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DFA0 RID: 57248 RVA: 0x00077942 File Offset: 0x00075B42
		public PlacedGadgetV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700471C RID: 18204
		// (get) Token: 0x0600DFA1 RID: 57249 RVA: 0x003B187C File Offset: 0x003AFA7C
		// (set) Token: 0x0600DFA2 RID: 57250 RVA: 0x0007794B File Offset: 0x00075B4B
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x1700471D RID: 18205
		// (get) Token: 0x0600DFA3 RID: 57251 RVA: 0x003B18A4 File Offset: 0x003AFAA4
		// (set) Token: 0x0600DFA4 RID: 57252 RVA: 0x00077966 File Offset: 0x00075B66
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x1700471E RID: 18206
		// (get) Token: 0x0600DFA5 RID: 57253 RVA: 0x003B18CC File Offset: 0x003AFACC
		// (set) Token: 0x0600DFA6 RID: 57254 RVA: 0x00077981 File Offset: 0x00075B81
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700471F RID: 18207
		// (get) Token: 0x0600DFA7 RID: 57255 RVA: 0x003B18FC File Offset: 0x003AFAFC
		// (set) Token: 0x0600DFA8 RID: 57256 RVA: 0x000779A0 File Offset: 0x00075BA0
		public unsafe double WaitForChargeupTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_WaitForChargeupTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_WaitForChargeupTime)) = value;
			}
		}

		// Token: 0x17004720 RID: 18208
		// (get) Token: 0x0600DFA9 RID: 57257 RVA: 0x003B1924 File Offset: 0x003AFB24
		// (set) Token: 0x0600DFAA RID: 57258 RVA: 0x000779BB File Offset: 0x00075BBB
		public unsafe double GadgetBehaviorRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_GadgetBehaviorRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_GadgetBehaviorRotation)) = value;
			}
		}

		// Token: 0x17004721 RID: 18209
		// (get) Token: 0x0600DFAB RID: 57259 RVA: 0x003B194C File Offset: 0x003AFB4C
		// (set) Token: 0x0600DFAC RID: 57260 RVA: 0x000779D6 File Offset: 0x00075BD6
		public unsafe double LastSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_LastSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_LastSpawnTime)) = value;
			}
		}

		// Token: 0x17004722 RID: 18210
		// (get) Token: 0x0600DFAD RID: 57261 RVA: 0x003B1974 File Offset: 0x003AFB74
		// (set) Token: 0x0600DFAE RID: 57262 RVA: 0x000779F1 File Offset: 0x00075BF1
		public unsafe int BaitTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_BaitTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_BaitTypeId)) = value;
			}
		}

		// Token: 0x17004723 RID: 18211
		// (get) Token: 0x0600DFAF RID: 57263 RVA: 0x003B199C File Offset: 0x003AFB9C
		// (set) Token: 0x0600DFB0 RID: 57264 RVA: 0x00077A0C File Offset: 0x00075C0C
		public unsafe int GordoTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_GordoTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_GordoTypeId)) = value;
			}
		}

		// Token: 0x17004724 RID: 18212
		// (get) Token: 0x0600DFB1 RID: 57265 RVA: 0x003B19C4 File Offset: 0x003AFBC4
		// (set) Token: 0x0600DFB2 RID: 57266 RVA: 0x00077A27 File Offset: 0x00075C27
		public unsafe int GordoEatenCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_GordoEatenCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_GordoEatenCount)) = value;
			}
		}

		// Token: 0x17004725 RID: 18213
		// (get) Token: 0x0600DFB3 RID: 57267 RVA: 0x003B19EC File Offset: 0x003AFBEC
		// (set) Token: 0x0600DFB4 RID: 57268 RVA: 0x00077A42 File Offset: 0x00075C42
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004726 RID: 18214
		// (get) Token: 0x0600DFB5 RID: 57269 RVA: 0x003B1A14 File Offset: 0x003AFC14
		// (set) Token: 0x0600DFB6 RID: 57270 RVA: 0x00077A5D File Offset: 0x00075C5D
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004727 RID: 18215
		// (get) Token: 0x0600DFB7 RID: 57271 RVA: 0x003B1A44 File Offset: 0x003AFC44
		// (set) Token: 0x0600DFB8 RID: 57272 RVA: 0x00077A7C File Offset: 0x00075C7C
		public unsafe LegacyDroneGadgetV01 LegacyDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_LegacyDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LegacyDroneGadgetV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_LegacyDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004728 RID: 18216
		// (get) Token: 0x0600DFB9 RID: 57273 RVA: 0x003B1A74 File Offset: 0x003AFC74
		// (set) Token: 0x0600DFBA RID: 57274 RVA: 0x00077A9B File Offset: 0x00075C9B
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004729 RID: 18217
		// (get) Token: 0x0600DFBB RID: 57275 RVA: 0x003B1AA4 File Offset: 0x003AFCA4
		// (set) Token: 0x0600DFBC RID: 57276 RVA: 0x00077ABA File Offset: 0x00075CBA
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700472A RID: 18218
		// (get) Token: 0x0600DFBD RID: 57277 RVA: 0x003B1AD4 File Offset: 0x003AFCD4
		// (set) Token: 0x0600DFBE RID: 57278 RVA: 0x00077AD9 File Offset: 0x00075CD9
		public unsafe Dictionary<string, Vector3> _legacySiteRotationMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr__legacySiteRotationMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, Vector3>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV02.NativeFieldInfoPtr__legacySiteRotationMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009194 RID: 37268
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04009195 RID: 37269
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04009196 RID: 37270
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x04009197 RID: 37271
		private static readonly IntPtr NativeFieldInfoPtr_WaitForChargeupTime;

		// Token: 0x04009198 RID: 37272
		private static readonly IntPtr NativeFieldInfoPtr_GadgetBehaviorRotation;

		// Token: 0x04009199 RID: 37273
		private static readonly IntPtr NativeFieldInfoPtr_LastSpawnTime;

		// Token: 0x0400919A RID: 37274
		private static readonly IntPtr NativeFieldInfoPtr_BaitTypeId;

		// Token: 0x0400919B RID: 37275
		private static readonly IntPtr NativeFieldInfoPtr_GordoTypeId;

		// Token: 0x0400919C RID: 37276
		private static readonly IntPtr NativeFieldInfoPtr_GordoEatenCount;

		// Token: 0x0400919D RID: 37277
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x0400919E RID: 37278
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x0400919F RID: 37279
		private static readonly IntPtr NativeFieldInfoPtr_LegacyDrone;

		// Token: 0x040091A0 RID: 37280
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x040091A1 RID: 37281
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x040091A2 RID: 37282
		private static readonly IntPtr NativeFieldInfoPtr__legacySiteRotationMap;

		// Token: 0x040091A3 RID: 37283
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040091A4 RID: 37284
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040091A5 RID: 37285
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040091A6 RID: 37286
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_PlacedGadgetV01_String_0;

		// Token: 0x040091A7 RID: 37287
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040091A8 RID: 37288
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040091A9 RID: 37289
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV02_BinaryReader_0;

		// Token: 0x040091AA RID: 37290
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV02_PlacedGadgetV02_0;

		// Token: 0x040091AB RID: 37291
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_PlacedGadgetV01_0;

		// Token: 0x040091AC RID: 37292
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRotationBasedOnSiteId_Private_Void_String_0;

		// Token: 0x020016CC RID: 5836
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlacedGadgetV02+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x060180D1 RID: 98513 RVA: 0x005A91D4 File Offset: 0x005A73D4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlacedGadgetV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlacedGadgetV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV02.__c>.NativeClassPtr);
				PlacedGadgetV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02.__c>.NativeClassPtr, "<>9");
				PlacedGadgetV02.__c.NativeFieldInfoPtr___9__20_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02.__c>.NativeClassPtr, "<>9__20_0");
				PlacedGadgetV02.__c.NativeFieldInfoPtr___9__21_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV02.__c>.NativeClassPtr, "<>9__21_0");
				PlacedGadgetV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02.__c>.NativeClassPtr, 100690138);
				PlacedGadgetV02.__c.NativeMethodInfoPtr__LoadData_b__20_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02.__c>.NativeClassPtr, 100690139);
				PlacedGadgetV02.__c.NativeMethodInfoPtr__WriteData_b__21_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV02.__c>.NativeClassPtr, 100690140);
			}

			// Token: 0x060180D2 RID: 98514 RVA: 0x005A9278 File Offset: 0x005A7478
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060180D3 RID: 98515 RVA: 0x005A92B4 File Offset: 0x005A74B4
			[CallerCount(0)]
			public unsafe int _LoadData_b__20_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV02.__c.NativeMethodInfoPtr__LoadData_b__20_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180D4 RID: 98516 RVA: 0x005A9300 File Offset: 0x005A7500
			[CallerCount(0)]
			public unsafe int _WriteData_b__21_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV02.__c.NativeMethodInfoPtr__WriteData_b__21_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180D5 RID: 98517 RVA: 0x000CB4A8 File Offset: 0x000C96A8
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B39 RID: 31545
			// (get) Token: 0x060180D6 RID: 98518 RVA: 0x005A934C File Offset: 0x005A754C
			// (set) Token: 0x060180D7 RID: 98519 RVA: 0x000CB4B1 File Offset: 0x000C96B1
			public unsafe static PlacedGadgetV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B3A RID: 31546
			// (get) Token: 0x060180D8 RID: 98520 RVA: 0x005A9374 File Offset: 0x005A7574
			// (set) Token: 0x060180D9 RID: 98521 RVA: 0x000CB4C3 File Offset: 0x000C96C3
			public unsafe static Func<int, int> __9__20_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV02.__c.NativeFieldInfoPtr___9__20_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV02.__c.NativeFieldInfoPtr___9__20_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B3B RID: 31547
			// (get) Token: 0x060180DA RID: 98522 RVA: 0x005A939C File Offset: 0x005A759C
			// (set) Token: 0x060180DB RID: 98523 RVA: 0x000CB4D5 File Offset: 0x000C96D5
			public unsafe static Func<int, int> __9__21_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV02.__c.NativeFieldInfoPtr___9__21_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV02.__c.NativeFieldInfoPtr___9__21_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8F0 RID: 63728
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F8F1 RID: 63729
			private static readonly IntPtr NativeFieldInfoPtr___9__20_0;

			// Token: 0x0400F8F2 RID: 63730
			private static readonly IntPtr NativeFieldInfoPtr___9__21_0;

			// Token: 0x0400F8F3 RID: 63731
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8F4 RID: 63732
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__20_0_Internal_Int32_Int32_0;

			// Token: 0x0400F8F5 RID: 63733
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__21_0_Internal_Int32_Int32_0;
		}
	}
}
