using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AB0 RID: 2736
	public class PlacedGadgetV01 : PersistedDataSet
	{
		// Token: 0x0600DF72 RID: 57202 RVA: 0x003B0D94 File Offset: 0x003AEF94
		// Note: this type is marked as 'beforefieldinit'.
		static PlacedGadgetV01()
		{
			Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "PlacedGadgetV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr);
			PlacedGadgetV01.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "TypeId");
			PlacedGadgetV01.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "ActorId");
			PlacedGadgetV01.NativeFieldInfoPtr_YRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "YRotation");
			PlacedGadgetV01.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "Ammo");
			PlacedGadgetV01.NativeFieldInfoPtr_WaitForChargeupTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "WaitForChargeupTime");
			PlacedGadgetV01.NativeFieldInfoPtr_LastSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "LastSpawnTime");
			PlacedGadgetV01.NativeFieldInfoPtr_BaitTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "BaitTypeId");
			PlacedGadgetV01.NativeFieldInfoPtr_GordoTypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "GordoTypeId");
			PlacedGadgetV01.NativeFieldInfoPtr_GordoEatenCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "GordoEatenCount");
			PlacedGadgetV01.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "SceneGroup");
			PlacedGadgetV01.NativeFieldInfoPtr_Fashions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "Fashions");
			PlacedGadgetV01.NativeFieldInfoPtr_LegacyDrone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "LegacyDrone");
			PlacedGadgetV01.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "Pos");
			PlacedGadgetV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, 100690116);
			PlacedGadgetV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, 100690117);
			PlacedGadgetV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, 100690118);
			PlacedGadgetV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, 100690119);
			PlacedGadgetV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, 100690120);
			PlacedGadgetV01.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, 100690121);
			PlacedGadgetV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV01_PlacedGadgetV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, 100690122);
		}

		// Token: 0x1700471A RID: 18202
		// (get) Token: 0x0600DF73 RID: 57203 RVA: 0x003B0F54 File Offset: 0x003AF154
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271745, XrefRangeEnd = 271747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700471B RID: 18203
		// (get) Token: 0x0600DF74 RID: 57204 RVA: 0x003B0F98 File Offset: 0x003AF198
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DF75 RID: 57205 RVA: 0x003B0FE0 File Offset: 0x003AF1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271747, XrefRangeEnd = 271762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PlacedGadgetV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF76 RID: 57206 RVA: 0x003B101C File Offset: 0x003AF21C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271762, XrefRangeEnd = 271792, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF77 RID: 57207 RVA: 0x003B106C File Offset: 0x003AF26C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 271792, XrefRangeEnd = 271818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PlacedGadgetV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF78 RID: 57208 RVA: 0x003B10BC File Offset: 0x003AF2BC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 271836, RefRangeEnd = 271839, XrefRangeStart = 271818, XrefRangeEnd = 271836, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PlacedGadgetV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV01.NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV01>(intPtr3) : null;
		}

		// Token: 0x0600DF79 RID: 57209 RVA: 0x003B1100 File Offset: 0x003AF300
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 271854, RefRangeEnd = 271857, XrefRangeStart = 271839, XrefRangeEnd = 271854, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(PlacedGadgetV01 expected, PlacedGadgetV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV01_PlacedGadgetV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DF7A RID: 57210 RVA: 0x000777CA File Offset: 0x000759CA
		public PlacedGadgetV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700470D RID: 18189
		// (get) Token: 0x0600DF7B RID: 57211 RVA: 0x003B1148 File Offset: 0x003AF348
		// (set) Token: 0x0600DF7C RID: 57212 RVA: 0x000777D3 File Offset: 0x000759D3
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x1700470E RID: 18190
		// (get) Token: 0x0600DF7D RID: 57213 RVA: 0x003B1170 File Offset: 0x003AF370
		// (set) Token: 0x0600DF7E RID: 57214 RVA: 0x000777EE File Offset: 0x000759EE
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x1700470F RID: 18191
		// (get) Token: 0x0600DF7F RID: 57215 RVA: 0x003B1198 File Offset: 0x003AF398
		// (set) Token: 0x0600DF80 RID: 57216 RVA: 0x00077809 File Offset: 0x00075A09
		public unsafe float YRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_YRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_YRotation)) = value;
			}
		}

		// Token: 0x17004710 RID: 18192
		// (get) Token: 0x0600DF81 RID: 57217 RVA: 0x003B11C0 File Offset: 0x003AF3C0
		// (set) Token: 0x0600DF82 RID: 57218 RVA: 0x00077824 File Offset: 0x00075A24
		public unsafe List<AmmoDataV01> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004711 RID: 18193
		// (get) Token: 0x0600DF83 RID: 57219 RVA: 0x003B11F0 File Offset: 0x003AF3F0
		// (set) Token: 0x0600DF84 RID: 57220 RVA: 0x00077843 File Offset: 0x00075A43
		public unsafe double WaitForChargeupTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_WaitForChargeupTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_WaitForChargeupTime)) = value;
			}
		}

		// Token: 0x17004712 RID: 18194
		// (get) Token: 0x0600DF85 RID: 57221 RVA: 0x003B1218 File Offset: 0x003AF418
		// (set) Token: 0x0600DF86 RID: 57222 RVA: 0x0007785E File Offset: 0x00075A5E
		public unsafe double LastSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_LastSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_LastSpawnTime)) = value;
			}
		}

		// Token: 0x17004713 RID: 18195
		// (get) Token: 0x0600DF87 RID: 57223 RVA: 0x003B1240 File Offset: 0x003AF440
		// (set) Token: 0x0600DF88 RID: 57224 RVA: 0x00077879 File Offset: 0x00075A79
		public unsafe int BaitTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_BaitTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_BaitTypeId)) = value;
			}
		}

		// Token: 0x17004714 RID: 18196
		// (get) Token: 0x0600DF89 RID: 57225 RVA: 0x003B1268 File Offset: 0x003AF468
		// (set) Token: 0x0600DF8A RID: 57226 RVA: 0x00077894 File Offset: 0x00075A94
		public unsafe int GordoTypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_GordoTypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_GordoTypeId)) = value;
			}
		}

		// Token: 0x17004715 RID: 18197
		// (get) Token: 0x0600DF8B RID: 57227 RVA: 0x003B1290 File Offset: 0x003AF490
		// (set) Token: 0x0600DF8C RID: 57228 RVA: 0x000778AF File Offset: 0x00075AAF
		public unsafe int GordoEatenCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_GordoEatenCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_GordoEatenCount)) = value;
			}
		}

		// Token: 0x17004716 RID: 18198
		// (get) Token: 0x0600DF8D RID: 57229 RVA: 0x003B12B8 File Offset: 0x003AF4B8
		// (set) Token: 0x0600DF8E RID: 57230 RVA: 0x000778CA File Offset: 0x00075ACA
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004717 RID: 18199
		// (get) Token: 0x0600DF8F RID: 57231 RVA: 0x003B12E0 File Offset: 0x003AF4E0
		// (set) Token: 0x0600DF90 RID: 57232 RVA: 0x000778E5 File Offset: 0x00075AE5
		public unsafe List<int> Fashions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_Fashions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_Fashions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004718 RID: 18200
		// (get) Token: 0x0600DF91 RID: 57233 RVA: 0x003B1310 File Offset: 0x003AF510
		// (set) Token: 0x0600DF92 RID: 57234 RVA: 0x00077904 File Offset: 0x00075B04
		public unsafe LegacyDroneGadgetV01 LegacyDrone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_LegacyDrone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LegacyDroneGadgetV01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_LegacyDrone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004719 RID: 18201
		// (get) Token: 0x0600DF93 RID: 57235 RVA: 0x003B1340 File Offset: 0x003AF540
		// (set) Token: 0x0600DF94 RID: 57236 RVA: 0x00077923 File Offset: 0x00075B23
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PlacedGadgetV01.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009180 RID: 37248
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04009181 RID: 37249
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04009182 RID: 37250
		private static readonly IntPtr NativeFieldInfoPtr_YRotation;

		// Token: 0x04009183 RID: 37251
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x04009184 RID: 37252
		private static readonly IntPtr NativeFieldInfoPtr_WaitForChargeupTime;

		// Token: 0x04009185 RID: 37253
		private static readonly IntPtr NativeFieldInfoPtr_LastSpawnTime;

		// Token: 0x04009186 RID: 37254
		private static readonly IntPtr NativeFieldInfoPtr_BaitTypeId;

		// Token: 0x04009187 RID: 37255
		private static readonly IntPtr NativeFieldInfoPtr_GordoTypeId;

		// Token: 0x04009188 RID: 37256
		private static readonly IntPtr NativeFieldInfoPtr_GordoEatenCount;

		// Token: 0x04009189 RID: 37257
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x0400918A RID: 37258
		private static readonly IntPtr NativeFieldInfoPtr_Fashions;

		// Token: 0x0400918B RID: 37259
		private static readonly IntPtr NativeFieldInfoPtr_LegacyDrone;

		// Token: 0x0400918C RID: 37260
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x0400918D RID: 37261
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400918E RID: 37262
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400918F RID: 37263
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009190 RID: 37264
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009191 RID: 37265
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009192 RID: 37266
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_PlacedGadgetV01_BinaryReader_0;

		// Token: 0x04009193 RID: 37267
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_PlacedGadgetV01_PlacedGadgetV01_0;

		// Token: 0x020016CB RID: 5835
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.PlacedGadgetV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060180C6 RID: 98502 RVA: 0x005A8FE4 File Offset: 0x005A71E4
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<PlacedGadgetV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PlacedGadgetV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PlacedGadgetV01.__c>.NativeClassPtr);
				PlacedGadgetV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01.__c>.NativeClassPtr, "<>9");
				PlacedGadgetV01.__c.NativeFieldInfoPtr___9__18_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01.__c>.NativeClassPtr, "<>9__18_0");
				PlacedGadgetV01.__c.NativeFieldInfoPtr___9__19_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PlacedGadgetV01.__c>.NativeClassPtr, "<>9__19_0");
				PlacedGadgetV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV01.__c>.NativeClassPtr, 100690124);
				PlacedGadgetV01.__c.NativeMethodInfoPtr__LoadData_b__18_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV01.__c>.NativeClassPtr, 100690125);
				PlacedGadgetV01.__c.NativeMethodInfoPtr__WriteData_b__19_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PlacedGadgetV01.__c>.NativeClassPtr, 100690126);
			}

			// Token: 0x060180C7 RID: 98503 RVA: 0x005A9088 File Offset: 0x005A7288
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PlacedGadgetV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060180C8 RID: 98504 RVA: 0x005A90C4 File Offset: 0x005A72C4
			[CallerCount(0)]
			public unsafe int _LoadData_b__18_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV01.__c.NativeMethodInfoPtr__LoadData_b__18_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180C9 RID: 98505 RVA: 0x005A9110 File Offset: 0x005A7310
			[CallerCount(0)]
			public unsafe int _WriteData_b__19_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PlacedGadgetV01.__c.NativeMethodInfoPtr__WriteData_b__19_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060180CA RID: 98506 RVA: 0x000CB469 File Offset: 0x000C9669
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B36 RID: 31542
			// (get) Token: 0x060180CB RID: 98507 RVA: 0x005A915C File Offset: 0x005A735C
			// (set) Token: 0x060180CC RID: 98508 RVA: 0x000CB472 File Offset: 0x000C9672
			public unsafe static PlacedGadgetV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlacedGadgetV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B37 RID: 31543
			// (get) Token: 0x060180CD RID: 98509 RVA: 0x005A9184 File Offset: 0x005A7384
			// (set) Token: 0x060180CE RID: 98510 RVA: 0x000CB484 File Offset: 0x000C9684
			public unsafe static Func<int, int> __9__18_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV01.__c.NativeFieldInfoPtr___9__18_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV01.__c.NativeFieldInfoPtr___9__18_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B38 RID: 31544
			// (get) Token: 0x060180CF RID: 98511 RVA: 0x005A91AC File Offset: 0x005A73AC
			// (set) Token: 0x060180D0 RID: 98512 RVA: 0x000CB496 File Offset: 0x000C9696
			public unsafe static Func<int, int> __9__19_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(PlacedGadgetV01.__c.NativeFieldInfoPtr___9__19_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(PlacedGadgetV01.__c.NativeFieldInfoPtr___9__19_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F8EA RID: 63722
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F8EB RID: 63723
			private static readonly IntPtr NativeFieldInfoPtr___9__18_0;

			// Token: 0x0400F8EC RID: 63724
			private static readonly IntPtr NativeFieldInfoPtr___9__19_0;

			// Token: 0x0400F8ED RID: 63725
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F8EE RID: 63726
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__18_0_Internal_Int32_Int32_0;

			// Token: 0x0400F8EF RID: 63727
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__19_0_Internal_Int32_Int32_0;
		}
	}
}
