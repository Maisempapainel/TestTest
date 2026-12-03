using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A76 RID: 2678
	public class CaretakerV02 : VersionedPersistedDataSet<CaretakerV01>
	{
		// Token: 0x0600D9E7 RID: 55783 RVA: 0x0039E7C8 File Offset: 0x0039C9C8
		// Note: this type is marked as 'beforefieldinit'.
		static CaretakerV02()
		{
			Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "CaretakerV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr);
			CaretakerV02.NativeFieldInfoPtr_IsFirstCaretakerSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, "IsFirstCaretakerSpawn");
			CaretakerV02.NativeFieldInfoPtr_IsSecondCaretakerSpawn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, "IsSecondCaretakerSpawn");
			CaretakerV02.NativeFieldInfoPtr_CurrentSpawnerId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, "CurrentSpawnerId");
			CaretakerV02.NativeFieldInfoPtr_CurrentPoseId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, "CurrentPoseId");
			CaretakerV02.NativeFieldInfoPtr_CurrPoseExpireTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, "CurrPoseExpireTime");
			CaretakerV02.NativeFieldInfoPtr_CurrCyclePoseSpawnCounts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, "CurrCyclePoseSpawnCounts");
			CaretakerV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, 100689497);
			CaretakerV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, 100689498);
			CaretakerV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, 100689499);
			CaretakerV02.NativeMethodInfoPtr__ctor_Public_Void_CaretakerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, 100689500);
			CaretakerV02.NativeMethodInfoPtr_Load_Public_Static_CaretakerV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, 100689501);
			CaretakerV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, 100689502);
			CaretakerV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, 100689503);
			CaretakerV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CaretakerV02_CaretakerV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, 100689504);
			CaretakerV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_CaretakerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, 100689505);
		}

		// Token: 0x17004511 RID: 17681
		// (get) Token: 0x0600D9E8 RID: 55784 RVA: 0x0039E924 File Offset: 0x0039CB24
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262259, XrefRangeEnd = 262261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004512 RID: 17682
		// (get) Token: 0x0600D9E9 RID: 55785 RVA: 0x0039E968 File Offset: 0x0039CB68
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600D9EA RID: 55786 RVA: 0x0039E9B0 File Offset: 0x0039CBB0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 262278, RefRangeEnd = 262281, XrefRangeStart = 262261, XrefRangeEnd = 262278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaretakerV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9EB RID: 55787 RVA: 0x0039E9EC File Offset: 0x0039CBEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 262298, RefRangeEnd = 262299, XrefRangeStart = 262281, XrefRangeEnd = 262298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CaretakerV02(CaretakerV01 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV02.NativeMethodInfoPtr__ctor_Public_Void_CaretakerV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9EC RID: 55788 RVA: 0x0039EA38 File Offset: 0x0039CC38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 262320, RefRangeEnd = 262321, XrefRangeStart = 262299, XrefRangeEnd = 262320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CaretakerV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV02.NativeMethodInfoPtr_Load_Public_Static_CaretakerV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CaretakerV02>(intPtr3) : null;
		}

		// Token: 0x0600D9ED RID: 55789 RVA: 0x0039EA7C File Offset: 0x0039CC7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262321, XrefRangeEnd = 262357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9EE RID: 55790 RVA: 0x0039EACC File Offset: 0x0039CCCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262357, XrefRangeEnd = 262389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9EF RID: 55791 RVA: 0x0039EB1C File Offset: 0x0039CD1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 262434, RefRangeEnd = 262435, XrefRangeStart = 262389, XrefRangeEnd = 262434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(CaretakerV02 expected, CaretakerV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CaretakerV02_CaretakerV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9F0 RID: 55792 RVA: 0x0039EB64 File Offset: 0x0039CD64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262435, XrefRangeEnd = 262445, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(CaretakerV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CaretakerV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_CaretakerV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600D9F1 RID: 55793 RVA: 0x000745B9 File Offset: 0x000727B9
		public CaretakerV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700450B RID: 17675
		// (get) Token: 0x0600D9F2 RID: 55794 RVA: 0x0039EBB4 File Offset: 0x0039CDB4
		// (set) Token: 0x0600D9F3 RID: 55795 RVA: 0x000745C2 File Offset: 0x000727C2
		public unsafe bool IsFirstCaretakerSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_IsFirstCaretakerSpawn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_IsFirstCaretakerSpawn)) = value;
			}
		}

		// Token: 0x1700450C RID: 17676
		// (get) Token: 0x0600D9F4 RID: 55796 RVA: 0x0039EBDC File Offset: 0x0039CDDC
		// (set) Token: 0x0600D9F5 RID: 55797 RVA: 0x000745DD File Offset: 0x000727DD
		public unsafe bool IsSecondCaretakerSpawn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_IsSecondCaretakerSpawn);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_IsSecondCaretakerSpawn)) = value;
			}
		}

		// Token: 0x1700450D RID: 17677
		// (get) Token: 0x0600D9F6 RID: 55798 RVA: 0x0039EC04 File Offset: 0x0039CE04
		// (set) Token: 0x0600D9F7 RID: 55799 RVA: 0x000745F8 File Offset: 0x000727F8
		public unsafe string CurrentSpawnerId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_CurrentSpawnerId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_CurrentSpawnerId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700450E RID: 17678
		// (get) Token: 0x0600D9F8 RID: 55800 RVA: 0x0039EC2C File Offset: 0x0039CE2C
		// (set) Token: 0x0600D9F9 RID: 55801 RVA: 0x00074617 File Offset: 0x00072817
		public unsafe string CurrentPoseId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_CurrentPoseId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_CurrentPoseId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700450F RID: 17679
		// (get) Token: 0x0600D9FA RID: 55802 RVA: 0x0039EC54 File Offset: 0x0039CE54
		// (set) Token: 0x0600D9FB RID: 55803 RVA: 0x00074636 File Offset: 0x00072836
		public unsafe double CurrPoseExpireTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_CurrPoseExpireTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_CurrPoseExpireTime)) = value;
			}
		}

		// Token: 0x17004510 RID: 17680
		// (get) Token: 0x0600D9FC RID: 55804 RVA: 0x0039EC7C File Offset: 0x0039CE7C
		// (set) Token: 0x0600D9FD RID: 55805 RVA: 0x00074651 File Offset: 0x00072851
		public unsafe Dictionary<string, int> CurrCyclePoseSpawnCounts
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_CurrCyclePoseSpawnCounts);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CaretakerV02.NativeFieldInfoPtr_CurrCyclePoseSpawnCounts), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008E04 RID: 36356
		private static readonly IntPtr NativeFieldInfoPtr_IsFirstCaretakerSpawn;

		// Token: 0x04008E05 RID: 36357
		private static readonly IntPtr NativeFieldInfoPtr_IsSecondCaretakerSpawn;

		// Token: 0x04008E06 RID: 36358
		private static readonly IntPtr NativeFieldInfoPtr_CurrentSpawnerId;

		// Token: 0x04008E07 RID: 36359
		private static readonly IntPtr NativeFieldInfoPtr_CurrentPoseId;

		// Token: 0x04008E08 RID: 36360
		private static readonly IntPtr NativeFieldInfoPtr_CurrPoseExpireTime;

		// Token: 0x04008E09 RID: 36361
		private static readonly IntPtr NativeFieldInfoPtr_CurrCyclePoseSpawnCounts;

		// Token: 0x04008E0A RID: 36362
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E0B RID: 36363
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E0C RID: 36364
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04008E0D RID: 36365
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CaretakerV01_0;

		// Token: 0x04008E0E RID: 36366
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_CaretakerV02_BinaryReader_0;

		// Token: 0x04008E0F RID: 36367
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E10 RID: 36368
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E11 RID: 36369
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_CaretakerV02_CaretakerV02_0;

		// Token: 0x04008E12 RID: 36370
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_CaretakerV01_0;

		// Token: 0x02001686 RID: 5766
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.CaretakerV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017EF9 RID: 98041 RVA: 0x005A35AC File Offset: 0x005A17AC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CaretakerV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr);
				CaretakerV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr, "<>9");
				CaretakerV02.__c.NativeFieldInfoPtr___9__13_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr, "<>9__13_0");
				CaretakerV02.__c.NativeFieldInfoPtr___9__13_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr, "<>9__13_1");
				CaretakerV02.__c.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr, "<>9__14_0");
				CaretakerV02.__c.NativeFieldInfoPtr___9__14_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr, "<>9__14_1");
				CaretakerV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr, 100689507);
				CaretakerV02.__c.NativeMethodInfoPtr__LoadData_b__13_0_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr, 100689508);
				CaretakerV02.__c.NativeMethodInfoPtr__LoadData_b__13_1_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr, 100689509);
				CaretakerV02.__c.NativeMethodInfoPtr__WriteData_b__14_0_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr, 100689510);
				CaretakerV02.__c.NativeMethodInfoPtr__WriteData_b__14_1_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr, 100689511);
			}

			// Token: 0x06017EFA RID: 98042 RVA: 0x005A36A0 File Offset: 0x005A18A0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CaretakerV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EFB RID: 98043 RVA: 0x005A36DC File Offset: 0x005A18DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262257, XrefRangeEnd = 262258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__13_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV02.__c.NativeMethodInfoPtr__LoadData_b__13_0_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06017EFC RID: 98044 RVA: 0x005A3724 File Offset: 0x005A1924
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__13_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV02.__c.NativeMethodInfoPtr__LoadData_b__13_1_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017EFD RID: 98045 RVA: 0x005A3774 File Offset: 0x005A1974
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262258, XrefRangeEnd = 262259, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__14_0(BinaryWriter w, string k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(k);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV02.__c.NativeMethodInfoPtr__WriteData_b__14_0_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EFE RID: 98046 RVA: 0x005A37C8 File Offset: 0x005A19C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__14_1(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CaretakerV02.__c.NativeMethodInfoPtr__WriteData_b__14_1_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017EFF RID: 98047 RVA: 0x000CA81F File Offset: 0x000C8A1F
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AC6 RID: 31430
			// (get) Token: 0x06017F00 RID: 98048 RVA: 0x005A3818 File Offset: 0x005A1A18
			// (set) Token: 0x06017F01 RID: 98049 RVA: 0x000CA828 File Offset: 0x000C8A28
			public unsafe static CaretakerV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CaretakerV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CaretakerV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CaretakerV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AC7 RID: 31431
			// (get) Token: 0x06017F02 RID: 98050 RVA: 0x005A3840 File Offset: 0x005A1A40
			// (set) Token: 0x06017F03 RID: 98051 RVA: 0x000CA83A File Offset: 0x000C8A3A
			public unsafe static Func<BinaryReader, string> __9__13_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CaretakerV02.__c.NativeFieldInfoPtr___9__13_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CaretakerV02.__c.NativeFieldInfoPtr___9__13_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AC8 RID: 31432
			// (get) Token: 0x06017F04 RID: 98052 RVA: 0x005A3868 File Offset: 0x005A1A68
			// (set) Token: 0x06017F05 RID: 98053 RVA: 0x000CA84C File Offset: 0x000C8A4C
			public unsafe static Func<BinaryReader, int> __9__13_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CaretakerV02.__c.NativeFieldInfoPtr___9__13_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CaretakerV02.__c.NativeFieldInfoPtr___9__13_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007AC9 RID: 31433
			// (get) Token: 0x06017F06 RID: 98054 RVA: 0x005A3890 File Offset: 0x005A1A90
			// (set) Token: 0x06017F07 RID: 98055 RVA: 0x000CA85E File Offset: 0x000C8A5E
			public unsafe static Action<BinaryWriter, string> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CaretakerV02.__c.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CaretakerV02.__c.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ACA RID: 31434
			// (get) Token: 0x06017F08 RID: 98056 RVA: 0x005A38B8 File Offset: 0x005A1AB8
			// (set) Token: 0x06017F09 RID: 98057 RVA: 0x000CA870 File Offset: 0x000C8A70
			public unsafe static Action<BinaryWriter, int> __9__14_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CaretakerV02.__c.NativeFieldInfoPtr___9__14_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CaretakerV02.__c.NativeFieldInfoPtr___9__14_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F7D3 RID: 63443
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F7D4 RID: 63444
			private static readonly IntPtr NativeFieldInfoPtr___9__13_0;

			// Token: 0x0400F7D5 RID: 63445
			private static readonly IntPtr NativeFieldInfoPtr___9__13_1;

			// Token: 0x0400F7D6 RID: 63446
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x0400F7D7 RID: 63447
			private static readonly IntPtr NativeFieldInfoPtr___9__14_1;

			// Token: 0x0400F7D8 RID: 63448
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F7D9 RID: 63449
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__13_0_Internal_String_BinaryReader_0;

			// Token: 0x0400F7DA RID: 63450
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__13_1_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F7DB RID: 63451
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__14_0_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400F7DC RID: 63452
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__14_1_Internal_Void_BinaryWriter_Int32_0;
		}
	}
}
