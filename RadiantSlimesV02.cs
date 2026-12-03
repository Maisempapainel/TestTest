using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AD1 RID: 2769
	public class RadiantSlimesV02 : VersionedPersistedDataSet<RadiantSlimesV01>
	{
		// Token: 0x0600E457 RID: 58455 RVA: 0x003BE888 File Offset: 0x003BCA88
		// Note: this type is marked as 'beforefieldinit'.
		static RadiantSlimesV02()
		{
			Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "RadiantSlimesV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr);
			RadiantSlimesV02.NativeFieldInfoPtr_LastTimeRadiantCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, "LastTimeRadiantCollected");
			RadiantSlimesV02.NativeFieldInfoPtr_RadiantsCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, "RadiantsCollected");
			RadiantSlimesV02.NativeFieldInfoPtr_LostRadiantIdQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, "LostRadiantIdQueue");
			RadiantSlimesV02.NativeFieldInfoPtr_LostRadiantTimeQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, "LostRadiantTimeQueue");
			RadiantSlimesV02.NativeFieldInfoPtr_RadiantShuffleBags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, "RadiantShuffleBags");
			RadiantSlimesV02.NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, "ApplySanctuaryUnlockedRadiantBoost");
			RadiantSlimesV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, 100690633);
			RadiantSlimesV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, 100690634);
			RadiantSlimesV02.NativeMethodInfoPtr_Load_Public_Static_RadiantSlimesV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, 100690635);
			RadiantSlimesV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, 100690636);
			RadiantSlimesV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, 100690637);
			RadiantSlimesV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantSlimesV02_RadiantSlimesV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, 100690638);
			RadiantSlimesV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RadiantSlimesV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, 100690639);
			RadiantSlimesV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, 100690640);
		}

		// Token: 0x17004916 RID: 18710
		// (get) Token: 0x0600E458 RID: 58456 RVA: 0x003BE9D0 File Offset: 0x003BCBD0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285285, XrefRangeEnd = 285287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004917 RID: 18711
		// (get) Token: 0x0600E459 RID: 58457 RVA: 0x003BEA14 File Offset: 0x003BCC14
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E45A RID: 58458 RVA: 0x003BEA5C File Offset: 0x003BCC5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 285322, RefRangeEnd = 285323, XrefRangeStart = 285287, XrefRangeEnd = 285322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RadiantSlimesV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.NativeMethodInfoPtr_Load_Public_Static_RadiantSlimesV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadiantSlimesV02>(intPtr3) : null;
		}

		// Token: 0x0600E45B RID: 58459 RVA: 0x003BEAA0 File Offset: 0x003BCCA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285323, XrefRangeEnd = 285418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E45C RID: 58460 RVA: 0x003BEAF0 File Offset: 0x003BCCF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285418, XrefRangeEnd = 285514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E45D RID: 58461 RVA: 0x003BEB40 File Offset: 0x003BCD40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 285565, RefRangeEnd = 285566, XrefRangeStart = 285514, XrefRangeEnd = 285565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(RadiantSlimesV02 expected, RadiantSlimesV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantSlimesV02_RadiantSlimesV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E45E RID: 58462 RVA: 0x003BEB88 File Offset: 0x003BCD88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285566, XrefRangeEnd = 285570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(RadiantSlimesV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RadiantSlimesV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E45F RID: 58463 RVA: 0x003BEBD8 File Offset: 0x003BCDD8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 285601, RefRangeEnd = 285602, XrefRangeStart = 285570, XrefRangeEnd = 285601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantSlimesV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E460 RID: 58464 RVA: 0x0007AEDC File Offset: 0x000790DC
		public RadiantSlimesV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004910 RID: 18704
		// (get) Token: 0x0600E461 RID: 58465 RVA: 0x003BEC14 File Offset: 0x003BCE14
		// (set) Token: 0x0600E462 RID: 58466 RVA: 0x0007AEE5 File Offset: 0x000790E5
		public unsafe double LastTimeRadiantCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_LastTimeRadiantCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_LastTimeRadiantCollected)) = value;
			}
		}

		// Token: 0x17004911 RID: 18705
		// (get) Token: 0x0600E463 RID: 58467 RVA: 0x003BEC3C File Offset: 0x003BCE3C
		// (set) Token: 0x0600E464 RID: 58468 RVA: 0x0007AF00 File Offset: 0x00079100
		public unsafe Dictionary<int, int> RadiantsCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_RadiantsCollected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_RadiantsCollected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004912 RID: 18706
		// (get) Token: 0x0600E465 RID: 58469 RVA: 0x003BEC6C File Offset: 0x003BCE6C
		// (set) Token: 0x0600E466 RID: 58470 RVA: 0x0007AF1F File Offset: 0x0007911F
		public unsafe List<int> LostRadiantIdQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_LostRadiantIdQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_LostRadiantIdQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004913 RID: 18707
		// (get) Token: 0x0600E467 RID: 58471 RVA: 0x003BEC9C File Offset: 0x003BCE9C
		// (set) Token: 0x0600E468 RID: 58472 RVA: 0x0007AF3E File Offset: 0x0007913E
		public unsafe List<double> LostRadiantTimeQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_LostRadiantTimeQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_LostRadiantTimeQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004914 RID: 18708
		// (get) Token: 0x0600E469 RID: 58473 RVA: 0x003BECCC File Offset: 0x003BCECC
		// (set) Token: 0x0600E46A RID: 58474 RVA: 0x0007AF5D File Offset: 0x0007915D
		public unsafe Dictionary<int, RadiantShuffleBagV01> RadiantShuffleBags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_RadiantShuffleBags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, RadiantShuffleBagV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_RadiantShuffleBags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004915 RID: 18709
		// (get) Token: 0x0600E46B RID: 58475 RVA: 0x003BECFC File Offset: 0x003BCEFC
		// (set) Token: 0x0600E46C RID: 58476 RVA: 0x0007AF7C File Offset: 0x0007917C
		public unsafe bool ApplySanctuaryUnlockedRadiantBoost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost)) = value;
			}
		}

		// Token: 0x04009458 RID: 37976
		private static readonly IntPtr NativeFieldInfoPtr_LastTimeRadiantCollected;

		// Token: 0x04009459 RID: 37977
		private static readonly IntPtr NativeFieldInfoPtr_RadiantsCollected;

		// Token: 0x0400945A RID: 37978
		private static readonly IntPtr NativeFieldInfoPtr_LostRadiantIdQueue;

		// Token: 0x0400945B RID: 37979
		private static readonly IntPtr NativeFieldInfoPtr_LostRadiantTimeQueue;

		// Token: 0x0400945C RID: 37980
		private static readonly IntPtr NativeFieldInfoPtr_RadiantShuffleBags;

		// Token: 0x0400945D RID: 37981
		private static readonly IntPtr NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost;

		// Token: 0x0400945E RID: 37982
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400945F RID: 37983
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009460 RID: 37984
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_RadiantSlimesV02_BinaryReader_0;

		// Token: 0x04009461 RID: 37985
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009462 RID: 37986
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009463 RID: 37987
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantSlimesV02_RadiantSlimesV02_0;

		// Token: 0x04009464 RID: 37988
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RadiantSlimesV01_0;

		// Token: 0x04009465 RID: 37989
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016EB RID: 5867
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RadiantSlimesV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060183AE RID: 99246 RVA: 0x005B2284 File Offset: 0x005B0484
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr);
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__11_0");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__11_1");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__11_2");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__11_3");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__11_4");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__12_0");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__12_1");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__12_2");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__12_3");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__12_4");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__12_5");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__13_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__13_0");
				RadiantSlimesV02.__c.NativeFieldInfoPtr___9__13_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, "<>9__13_1");
				RadiantSlimesV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690642);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__LoadData_b__11_0_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690643);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__LoadData_b__11_1_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690644);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__LoadData_b__11_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690645);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__LoadData_b__11_3_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690646);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__LoadData_b__11_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690647);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_0_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690648);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_1_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690649);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690650);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_3_Internal_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690651);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690652);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_5_Internal_Void_BinaryWriter_RadiantShuffleBagV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690653);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_0_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690654);
				RadiantSlimesV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_1_Internal_Void_RadiantShuffleBagV01_RadiantShuffleBagV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr, 100690655);
			}

			// Token: 0x060183AF RID: 99247 RVA: 0x005B24E0 File Offset: 0x005B06E0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183B0 RID: 99248 RVA: 0x005B251C File Offset: 0x005B071C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__11_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__LoadData_b__11_0_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183B1 RID: 99249 RVA: 0x005B256C File Offset: 0x005B076C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__11_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__LoadData_b__11_1_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183B2 RID: 99250 RVA: 0x005B25BC File Offset: 0x005B07BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__11_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__LoadData_b__11_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183B3 RID: 99251 RVA: 0x005B260C File Offset: 0x005B080C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__11_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__LoadData_b__11_3_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183B4 RID: 99252 RVA: 0x005B265C File Offset: 0x005B085C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__11_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__LoadData_b__11_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183B5 RID: 99253 RVA: 0x005B26AC File Offset: 0x005B08AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__12_0(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_0_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183B6 RID: 99254 RVA: 0x005B26FC File Offset: 0x005B08FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__12_1(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_1_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183B7 RID: 99255 RVA: 0x005B274C File Offset: 0x005B094C
			[CallerCount(0)]
			public unsafe int _WriteData_b__12_2(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183B8 RID: 99256 RVA: 0x005B2798 File Offset: 0x005B0998
			[CallerCount(0)]
			public unsafe double _WriteData_b__12_3(double i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_3_Internal_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183B9 RID: 99257 RVA: 0x005B27E4 File Offset: 0x005B09E4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__12_4(BinaryWriter w, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183BA RID: 99258 RVA: 0x005B2834 File Offset: 0x005B0A34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285274, XrefRangeEnd = 285276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__12_5(BinaryWriter w, RadiantShuffleBagV01 bag)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__WriteData_b__12_5_Internal_Void_BinaryWriter_RadiantShuffleBagV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183BB RID: 99259 RVA: 0x005B2888 File Offset: 0x005B0A88
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__13_0(int a, int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref a;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_0_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183BC RID: 99260 RVA: 0x005B28D4 File Offset: 0x005B0AD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285276, XrefRangeEnd = 285280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__13_1(RadiantShuffleBagV01 eBag, RadiantShuffleBagV01 aBag)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eBag);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(aBag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_1_Internal_Void_RadiantShuffleBagV01_RadiantShuffleBagV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183BD RID: 99261 RVA: 0x000CC598 File Offset: 0x000CA798
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C19 RID: 31769
			// (get) Token: 0x060183BE RID: 99262 RVA: 0x005B2928 File Offset: 0x005B0B28
			// (set) Token: 0x060183BF RID: 99263 RVA: 0x000CC5A1 File Offset: 0x000CA7A1
			public unsafe static RadiantSlimesV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RadiantSlimesV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C1A RID: 31770
			// (get) Token: 0x060183C0 RID: 99264 RVA: 0x005B2950 File Offset: 0x005B0B50
			// (set) Token: 0x060183C1 RID: 99265 RVA: 0x000CC5B3 File Offset: 0x000CA7B3
			public unsafe static Func<BinaryReader, int> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C1B RID: 31771
			// (get) Token: 0x060183C2 RID: 99266 RVA: 0x005B2978 File Offset: 0x005B0B78
			// (set) Token: 0x060183C3 RID: 99267 RVA: 0x000CC5C5 File Offset: 0x000CA7C5
			public unsafe static Func<BinaryReader, int> __9__11_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C1C RID: 31772
			// (get) Token: 0x060183C4 RID: 99268 RVA: 0x005B29A0 File Offset: 0x005B0BA0
			// (set) Token: 0x060183C5 RID: 99269 RVA: 0x000CC5D7 File Offset: 0x000CA7D7
			public unsafe static Func<BinaryReader, int> __9__11_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C1D RID: 31773
			// (get) Token: 0x060183C6 RID: 99270 RVA: 0x005B29C8 File Offset: 0x005B0BC8
			// (set) Token: 0x060183C7 RID: 99271 RVA: 0x000CC5E9 File Offset: 0x000CA7E9
			public unsafe static Func<BinaryReader, double> __9__11_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C1E RID: 31774
			// (get) Token: 0x060183C8 RID: 99272 RVA: 0x005B29F0 File Offset: 0x005B0BF0
			// (set) Token: 0x060183C9 RID: 99273 RVA: 0x000CC5FB File Offset: 0x000CA7FB
			public unsafe static Func<BinaryReader, int> __9__11_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__11_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C1F RID: 31775
			// (get) Token: 0x060183CA RID: 99274 RVA: 0x005B2A18 File Offset: 0x005B0C18
			// (set) Token: 0x060183CB RID: 99275 RVA: 0x000CC60D File Offset: 0x000CA80D
			public unsafe static Action<BinaryWriter, int> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C20 RID: 31776
			// (get) Token: 0x060183CC RID: 99276 RVA: 0x005B2A40 File Offset: 0x005B0C40
			// (set) Token: 0x060183CD RID: 99277 RVA: 0x000CC61F File Offset: 0x000CA81F
			public unsafe static Action<BinaryWriter, int> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C21 RID: 31777
			// (get) Token: 0x060183CE RID: 99278 RVA: 0x005B2A68 File Offset: 0x005B0C68
			// (set) Token: 0x060183CF RID: 99279 RVA: 0x000CC631 File Offset: 0x000CA831
			public unsafe static Func<int, int> __9__12_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C22 RID: 31778
			// (get) Token: 0x060183D0 RID: 99280 RVA: 0x005B2A90 File Offset: 0x005B0C90
			// (set) Token: 0x060183D1 RID: 99281 RVA: 0x000CC643 File Offset: 0x000CA843
			public unsafe static Func<double, double> __9__12_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C23 RID: 31779
			// (get) Token: 0x060183D2 RID: 99282 RVA: 0x005B2AB8 File Offset: 0x005B0CB8
			// (set) Token: 0x060183D3 RID: 99283 RVA: 0x000CC655 File Offset: 0x000CA855
			public unsafe static Action<BinaryWriter, int> __9__12_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C24 RID: 31780
			// (get) Token: 0x060183D4 RID: 99284 RVA: 0x005B2AE0 File Offset: 0x005B0CE0
			// (set) Token: 0x060183D5 RID: 99285 RVA: 0x000CC667 File Offset: 0x000CA867
			public unsafe static Action<BinaryWriter, RadiantShuffleBagV01> __9__12_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, RadiantShuffleBagV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__12_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C25 RID: 31781
			// (get) Token: 0x060183D6 RID: 99286 RVA: 0x005B2B08 File Offset: 0x005B0D08
			// (set) Token: 0x060183D7 RID: 99287 RVA: 0x000CC679 File Offset: 0x000CA879
			public unsafe static Action<int, int> __9__13_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__13_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__13_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C26 RID: 31782
			// (get) Token: 0x060183D8 RID: 99288 RVA: 0x005B2B30 File Offset: 0x005B0D30
			// (set) Token: 0x060183D9 RID: 99289 RVA: 0x000CC68B File Offset: 0x000CA88B
			public unsafe static Action<RadiantShuffleBagV01, RadiantShuffleBagV01> __9__13_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__13_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<RadiantShuffleBagV01, RadiantShuffleBagV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV02.__c.NativeFieldInfoPtr___9__13_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FABD RID: 64189
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FABE RID: 64190
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x0400FABF RID: 64191
			private static readonly IntPtr NativeFieldInfoPtr___9__11_1;

			// Token: 0x0400FAC0 RID: 64192
			private static readonly IntPtr NativeFieldInfoPtr___9__11_2;

			// Token: 0x0400FAC1 RID: 64193
			private static readonly IntPtr NativeFieldInfoPtr___9__11_3;

			// Token: 0x0400FAC2 RID: 64194
			private static readonly IntPtr NativeFieldInfoPtr___9__11_4;

			// Token: 0x0400FAC3 RID: 64195
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400FAC4 RID: 64196
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x0400FAC5 RID: 64197
			private static readonly IntPtr NativeFieldInfoPtr___9__12_2;

			// Token: 0x0400FAC6 RID: 64198
			private static readonly IntPtr NativeFieldInfoPtr___9__12_3;

			// Token: 0x0400FAC7 RID: 64199
			private static readonly IntPtr NativeFieldInfoPtr___9__12_4;

			// Token: 0x0400FAC8 RID: 64200
			private static readonly IntPtr NativeFieldInfoPtr___9__12_5;

			// Token: 0x0400FAC9 RID: 64201
			private static readonly IntPtr NativeFieldInfoPtr___9__13_0;

			// Token: 0x0400FACA RID: 64202
			private static readonly IntPtr NativeFieldInfoPtr___9__13_1;

			// Token: 0x0400FACB RID: 64203
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FACC RID: 64204
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__11_0_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FACD RID: 64205
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__11_1_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FACE RID: 64206
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__11_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FACF RID: 64207
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__11_3_Internal_Double_BinaryReader_0;

			// Token: 0x0400FAD0 RID: 64208
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__11_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FAD1 RID: 64209
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_0_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FAD2 RID: 64210
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_1_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FAD3 RID: 64211
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_2_Internal_Int32_Int32_0;

			// Token: 0x0400FAD4 RID: 64212
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_3_Internal_Double_Double_0;

			// Token: 0x0400FAD5 RID: 64213
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FAD6 RID: 64214
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__12_5_Internal_Void_BinaryWriter_RadiantShuffleBagV01_0;

			// Token: 0x0400FAD7 RID: 64215
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__13_0_Internal_Void_Int32_Int32_0;

			// Token: 0x0400FAD8 RID: 64216
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__13_1_Internal_Void_RadiantShuffleBagV01_RadiantShuffleBagV01_0;
		}

		// Token: 0x020016EC RID: 5868
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RadiantSlimesV02+<>c__DisplayClass11_0")]
		public sealed class __c__DisplayClass11_0 : Object
		{
			// Token: 0x060183DA RID: 99290 RVA: 0x005B2B58 File Offset: 0x005B0D58
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass11_0()
			{
				Il2CppClassPointerStore<RadiantSlimesV02.__c__DisplayClass11_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadiantSlimesV02>.NativeClassPtr, "<>c__DisplayClass11_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesV02.__c__DisplayClass11_0>.NativeClassPtr);
				RadiantSlimesV02.__c__DisplayClass11_0.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV02.__c__DisplayClass11_0>.NativeClassPtr, "reader");
				RadiantSlimesV02.__c__DisplayClass11_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c__DisplayClass11_0>.NativeClassPtr, 100690656);
				RadiantSlimesV02.__c__DisplayClass11_0.NativeMethodInfoPtr__LoadData_b__5_Internal_RadiantShuffleBagV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV02.__c__DisplayClass11_0>.NativeClassPtr, 100690657);
			}

			// Token: 0x060183DB RID: 99291 RVA: 0x005B2BC0 File Offset: 0x005B0DC0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass11_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesV02.__c__DisplayClass11_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c__DisplayClass11_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183DC RID: 99292 RVA: 0x005B2BFC File Offset: 0x005B0DFC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285280, XrefRangeEnd = 285285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RadiantShuffleBagV01 _LoadData_b__5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV02.__c__DisplayClass11_0.NativeMethodInfoPtr__LoadData_b__5_Internal_RadiantShuffleBagV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadiantShuffleBagV01>(intPtr3) : null;
			}

			// Token: 0x060183DD RID: 99293 RVA: 0x000CC69D File Offset: 0x000CA89D
			public __c__DisplayClass11_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C27 RID: 31783
			// (get) Token: 0x060183DE RID: 99294 RVA: 0x005B2C4C File Offset: 0x005B0E4C
			// (set) Token: 0x060183DF RID: 99295 RVA: 0x000CC6A6 File Offset: 0x000CA8A6
			public unsafe BinaryReader reader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.__c__DisplayClass11_0.NativeFieldInfoPtr_reader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV02.__c__DisplayClass11_0.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FAD9 RID: 64217
			private static readonly IntPtr NativeFieldInfoPtr_reader;

			// Token: 0x0400FADA RID: 64218
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FADB RID: 64219
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__5_Internal_RadiantShuffleBagV01_BinaryReader_0;
		}
	}
}
