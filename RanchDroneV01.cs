using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AD3 RID: 2771
	public class RanchDroneV01 : PersistedDataSet
	{
		// Token: 0x0600E485 RID: 58501 RVA: 0x003BF1FC File Offset: 0x003BD3FC
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneV01()
		{
			Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "RanchDroneV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr);
			RanchDroneV01.NativeFieldInfoPtr_TypeId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, "TypeId");
			RanchDroneV01.NativeFieldInfoPtr_ActorId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, "ActorId");
			RanchDroneV01.NativeFieldInfoPtr_StationId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, "StationId");
			RanchDroneV01.NativeFieldInfoPtr_Pos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, "Pos");
			RanchDroneV01.NativeFieldInfoPtr_Rot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, "Rot");
			RanchDroneV01.NativeFieldInfoPtr_SceneGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, "SceneGroup");
			RanchDroneV01.NativeFieldInfoPtr_Ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, "Ammo");
			RanchDroneV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, 100690682);
			RanchDroneV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, 100690683);
			RanchDroneV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, 100690684);
			RanchDroneV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, 100690685);
			RanchDroneV01.NativeMethodInfoPtr_Load_Public_Static_RanchDroneV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, 100690686);
			RanchDroneV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchDroneV01_RanchDroneV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, 100690687);
			RanchDroneV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr, 100690688);
		}

		// Token: 0x17004928 RID: 18728
		// (get) Token: 0x0600E486 RID: 58502 RVA: 0x003BF344 File Offset: 0x003BD544
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285913, XrefRangeEnd = 285915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004929 RID: 18729
		// (get) Token: 0x0600E487 RID: 58503 RVA: 0x003BF388 File Offset: 0x003BD588
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E488 RID: 58504 RVA: 0x003BF3D0 File Offset: 0x003BD5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285915, XrefRangeEnd = 285931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E489 RID: 58505 RVA: 0x003BF420 File Offset: 0x003BD620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285931, XrefRangeEnd = 285937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E48A RID: 58506 RVA: 0x003BF470 File Offset: 0x003BD670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285937, XrefRangeEnd = 285958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchDroneV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneV01.NativeMethodInfoPtr_Load_Public_Static_RanchDroneV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchDroneV01>(intPtr3) : null;
		}

		// Token: 0x0600E48B RID: 58507 RVA: 0x003BF4B4 File Offset: 0x003BD6B4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 285968, RefRangeEnd = 285970, XrefRangeStart = 285958, XrefRangeEnd = 285968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(RanchDroneV01 expected, RanchDroneV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchDroneV01_RanchDroneV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E48C RID: 58508 RVA: 0x003BF4FC File Offset: 0x003BD6FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 285987, RefRangeEnd = 285988, XrefRangeStart = 285970, XrefRangeEnd = 285987, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E48D RID: 58509 RVA: 0x0007B06D File Offset: 0x0007926D
		public RanchDroneV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004921 RID: 18721
		// (get) Token: 0x0600E48E RID: 58510 RVA: 0x003BF538 File Offset: 0x003BD738
		// (set) Token: 0x0600E48F RID: 58511 RVA: 0x0007B076 File Offset: 0x00079276
		public unsafe int TypeId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_TypeId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_TypeId)) = value;
			}
		}

		// Token: 0x17004922 RID: 18722
		// (get) Token: 0x0600E490 RID: 58512 RVA: 0x003BF560 File Offset: 0x003BD760
		// (set) Token: 0x0600E491 RID: 58513 RVA: 0x0007B091 File Offset: 0x00079291
		public unsafe long ActorId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_ActorId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_ActorId)) = value;
			}
		}

		// Token: 0x17004923 RID: 18723
		// (get) Token: 0x0600E492 RID: 58514 RVA: 0x003BF588 File Offset: 0x003BD788
		// (set) Token: 0x0600E493 RID: 58515 RVA: 0x0007B0AC File Offset: 0x000792AC
		public unsafe long StationId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_StationId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_StationId)) = value;
			}
		}

		// Token: 0x17004924 RID: 18724
		// (get) Token: 0x0600E494 RID: 58516 RVA: 0x003BF5B0 File Offset: 0x003BD7B0
		// (set) Token: 0x0600E495 RID: 58517 RVA: 0x0007B0C7 File Offset: 0x000792C7
		public unsafe Vector3V01 Pos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_Pos);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_Pos), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004925 RID: 18725
		// (get) Token: 0x0600E496 RID: 58518 RVA: 0x003BF5E0 File Offset: 0x003BD7E0
		// (set) Token: 0x0600E497 RID: 58519 RVA: 0x0007B0E6 File Offset: 0x000792E6
		public unsafe Vector3V01 Rot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_Rot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Vector3V01>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_Rot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004926 RID: 18726
		// (get) Token: 0x0600E498 RID: 58520 RVA: 0x003BF610 File Offset: 0x003BD810
		// (set) Token: 0x0600E499 RID: 58521 RVA: 0x0007B105 File Offset: 0x00079305
		public unsafe int SceneGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_SceneGroup);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_SceneGroup)) = value;
			}
		}

		// Token: 0x17004927 RID: 18727
		// (get) Token: 0x0600E49A RID: 58522 RVA: 0x003BF638 File Offset: 0x003BD838
		// (set) Token: 0x0600E49B RID: 58523 RVA: 0x0007B120 File Offset: 0x00079320
		public unsafe List<AmmoDataV02> Ammo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_Ammo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<AmmoDataV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneV01.NativeFieldInfoPtr_Ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009475 RID: 38005
		private static readonly IntPtr NativeFieldInfoPtr_TypeId;

		// Token: 0x04009476 RID: 38006
		private static readonly IntPtr NativeFieldInfoPtr_ActorId;

		// Token: 0x04009477 RID: 38007
		private static readonly IntPtr NativeFieldInfoPtr_StationId;

		// Token: 0x04009478 RID: 38008
		private static readonly IntPtr NativeFieldInfoPtr_Pos;

		// Token: 0x04009479 RID: 38009
		private static readonly IntPtr NativeFieldInfoPtr_Rot;

		// Token: 0x0400947A RID: 38010
		private static readonly IntPtr NativeFieldInfoPtr_SceneGroup;

		// Token: 0x0400947B RID: 38011
		private static readonly IntPtr NativeFieldInfoPtr_Ammo;

		// Token: 0x0400947C RID: 38012
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400947D RID: 38013
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400947E RID: 38014
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400947F RID: 38015
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009480 RID: 38016
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_RanchDroneV01_BinaryReader_0;

		// Token: 0x04009481 RID: 38017
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchDroneV01_RanchDroneV01_0;

		// Token: 0x04009482 RID: 38018
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
