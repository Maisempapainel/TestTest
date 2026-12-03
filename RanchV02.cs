using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.World;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AD5 RID: 2773
	public class RanchV02 : VersionedPersistedDataSet<RanchV01>
	{
		// Token: 0x0600E4AD RID: 58541 RVA: 0x003BFA28 File Offset: 0x003BDC28
		// Note: this type is marked as 'beforefieldinit'.
		static RanchV02()
		{
			Il2CppClassPointerStore<RanchV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "RanchV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchV02>.NativeClassPtr);
			RanchV02.NativeFieldInfoPtr_Plots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, "Plots");
			RanchV02.NativeFieldInfoPtr_AccessDoorStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, "AccessDoorStates");
			RanchV02.NativeFieldInfoPtr_Palettes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, "Palettes");
			RanchV02.NativeFieldInfoPtr_RanchFastForward = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, "RanchFastForward");
			RanchV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, 100690714);
			RanchV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, 100690715);
			RanchV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, 100690716);
			RanchV02.NativeMethodInfoPtr__ctor_Public_Void_RanchV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, 100690717);
			RanchV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, 100690718);
			RanchV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, 100690719);
			RanchV02.NativeMethodInfoPtr_Load_Public_Static_RanchV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, 100690720);
			RanchV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchV02_RanchV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, 100690721);
			RanchV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RanchV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, 100690722);
		}

		// Token: 0x17004934 RID: 18740
		// (get) Token: 0x0600E4AE RID: 58542 RVA: 0x003BFB5C File Offset: 0x003BDD5C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286275, XrefRangeEnd = 286277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004935 RID: 18741
		// (get) Token: 0x0600E4AF RID: 58543 RVA: 0x003BFBA0 File Offset: 0x003BDDA0
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E4B0 RID: 58544 RVA: 0x003BFBE8 File Offset: 0x003BDDE8
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 286287, RefRangeEnd = 286295, XrefRangeStart = 286277, XrefRangeEnd = 286287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4B1 RID: 58545 RVA: 0x003BFC24 File Offset: 0x003BDE24
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 286305, RefRangeEnd = 286306, XrefRangeStart = 286295, XrefRangeEnd = 286305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchV02(RanchV01 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.NativeMethodInfoPtr__ctor_Public_Void_RanchV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4B2 RID: 58546 RVA: 0x003BFC70 File Offset: 0x003BDE70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286306, XrefRangeEnd = 286405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4B3 RID: 58547 RVA: 0x003BFCC0 File Offset: 0x003BDEC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286405, XrefRangeEnd = 286500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4B4 RID: 58548 RVA: 0x003BFD10 File Offset: 0x003BDF10
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 286514, RefRangeEnd = 286522, XrefRangeStart = 286500, XrefRangeEnd = 286514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.NativeMethodInfoPtr_Load_Public_Static_RanchV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchV02>(intPtr3) : null;
		}

		// Token: 0x0600E4B5 RID: 58549 RVA: 0x003BFD54 File Offset: 0x003BDF54
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 286599, RefRangeEnd = 286607, XrefRangeStart = 286522, XrefRangeEnd = 286599, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(RanchV02 expected, RanchV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchV02_RanchV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4B6 RID: 58550 RVA: 0x003BFD9C File Offset: 0x003BDF9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286607, XrefRangeEnd = 286633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(RanchV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RanchV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4B7 RID: 58551 RVA: 0x0007B1C4 File Offset: 0x000793C4
		public RanchV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004930 RID: 18736
		// (get) Token: 0x0600E4B8 RID: 58552 RVA: 0x003BFDEC File Offset: 0x003BDFEC
		// (set) Token: 0x0600E4B9 RID: 58553 RVA: 0x0007B1CD File Offset: 0x000793CD
		public unsafe List<LandPlotV02> Plots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV02.NativeFieldInfoPtr_Plots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LandPlotV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV02.NativeFieldInfoPtr_Plots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004931 RID: 18737
		// (get) Token: 0x0600E4BA RID: 58554 RVA: 0x003BFE1C File Offset: 0x003BE01C
		// (set) Token: 0x0600E4BB RID: 58555 RVA: 0x0007B1EC File Offset: 0x000793EC
		public unsafe Dictionary<string, AccessDoor.State> AccessDoorStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV02.NativeFieldInfoPtr_AccessDoorStates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, AccessDoor.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV02.NativeFieldInfoPtr_AccessDoorStates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004932 RID: 18738
		// (get) Token: 0x0600E4BC RID: 58556 RVA: 0x003BFE4C File Offset: 0x003BE04C
		// (set) Token: 0x0600E4BD RID: 58557 RVA: 0x0007B20B File Offset: 0x0007940B
		public unsafe Dictionary<int, int> Palettes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV02.NativeFieldInfoPtr_Palettes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV02.NativeFieldInfoPtr_Palettes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004933 RID: 18739
		// (get) Token: 0x0600E4BE RID: 58558 RVA: 0x003BFE7C File Offset: 0x003BE07C
		// (set) Token: 0x0600E4BF RID: 58559 RVA: 0x0007B22A File Offset: 0x0007942A
		public unsafe Dictionary<string, double> RanchFastForward
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV02.NativeFieldInfoPtr_RanchFastForward);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV02.NativeFieldInfoPtr_RanchFastForward), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400948E RID: 38030
		private static readonly IntPtr NativeFieldInfoPtr_Plots;

		// Token: 0x0400948F RID: 38031
		private static readonly IntPtr NativeFieldInfoPtr_AccessDoorStates;

		// Token: 0x04009490 RID: 38032
		private static readonly IntPtr NativeFieldInfoPtr_Palettes;

		// Token: 0x04009491 RID: 38033
		private static readonly IntPtr NativeFieldInfoPtr_RanchFastForward;

		// Token: 0x04009492 RID: 38034
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009493 RID: 38035
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009494 RID: 38036
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009495 RID: 38037
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchV01_0;

		// Token: 0x04009496 RID: 38038
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009497 RID: 38039
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009498 RID: 38040
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_RanchV02_BinaryReader_0;

		// Token: 0x04009499 RID: 38041
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchV02_RanchV02_0;

		// Token: 0x0400949A RID: 38042
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RanchV01_0;

		// Token: 0x020016F0 RID: 5872
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RanchV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018444 RID: 99396 RVA: 0x005B408C File Offset: 0x005B228C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr);
				RanchV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9");
				RanchV02.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__10_0");
				RanchV02.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__10_1");
				RanchV02.__c.NativeFieldInfoPtr___9__10_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__10_2");
				RanchV02.__c.NativeFieldInfoPtr___9__10_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__10_3");
				RanchV02.__c.NativeFieldInfoPtr___9__10_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__10_4");
				RanchV02.__c.NativeFieldInfoPtr___9__10_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__10_5");
				RanchV02.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__11_0");
				RanchV02.__c.NativeFieldInfoPtr___9__11_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__11_1");
				RanchV02.__c.NativeFieldInfoPtr___9__11_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__11_2");
				RanchV02.__c.NativeFieldInfoPtr___9__11_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__11_3");
				RanchV02.__c.NativeFieldInfoPtr___9__11_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__11_4");
				RanchV02.__c.NativeFieldInfoPtr___9__11_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__11_5");
				RanchV02.__c.NativeFieldInfoPtr___9__13_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__13_0");
				RanchV02.__c.NativeFieldInfoPtr___9__13_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__13_1");
				RanchV02.__c.NativeFieldInfoPtr___9__13_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__13_2");
				RanchV02.__c.NativeFieldInfoPtr___9__13_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__13_3");
				RanchV02.__c.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, "<>9__14_0");
				RanchV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690724);
				RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_0_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690725);
				RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_1_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690726);
				RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690727);
				RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690728);
				RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_4_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690729);
				RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_5_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690730);
				RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_0_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690731);
				RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_1_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690732);
				RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690733);
				RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690734);
				RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_4_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690735);
				RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_5_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690736);
				RanchV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_0_Internal_Void_LandPlotV02_LandPlotV02_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690737);
				RanchV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_1_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690738);
				RanchV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_2_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690739);
				RanchV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690740);
				RanchV02.__c.NativeMethodInfoPtr__UpgradeFrom_b__14_0_Internal_LandPlotV02_LandPlotV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr, 100690741);
			}

			// Token: 0x06018445 RID: 99397 RVA: 0x005B4388 File Offset: 0x005B2588
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018446 RID: 99398 RVA: 0x005B43C4 File Offset: 0x005B25C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__10_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_0_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018447 RID: 99399 RVA: 0x005B440C File Offset: 0x005B260C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AccessDoor.State _LoadData_b__10_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_1_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018448 RID: 99400 RVA: 0x005B445C File Offset: 0x005B265C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__10_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018449 RID: 99401 RVA: 0x005B44AC File Offset: 0x005B26AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__10_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601844A RID: 99402 RVA: 0x005B44FC File Offset: 0x005B26FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__10_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_4_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601844B RID: 99403 RVA: 0x005B4544 File Offset: 0x005B2744
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__10_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__LoadData_b__10_5_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601844C RID: 99404 RVA: 0x005B4594 File Offset: 0x005B2794
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__11_0(BinaryWriter w, string k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(k);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_0_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601844D RID: 99405 RVA: 0x005B45E8 File Offset: 0x005B27E8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__11_1(BinaryWriter w, AccessDoor.State v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_1_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601844E RID: 99406 RVA: 0x005B4638 File Offset: 0x005B2838
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__11_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601844F RID: 99407 RVA: 0x005B4688 File Offset: 0x005B2888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__11_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018450 RID: 99408 RVA: 0x005B46D8 File Offset: 0x005B28D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__11_4(BinaryWriter w, string k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(k);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_4_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018451 RID: 99409 RVA: 0x005B472C File Offset: 0x005B292C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__11_5(BinaryWriter w, double v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__WriteData_b__11_5_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018452 RID: 99410 RVA: 0x005B477C File Offset: 0x005B297C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286270, XrefRangeEnd = 286271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__13_0(LandPlotV02 e, LandPlotV02 a, string m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_0_Internal_Void_LandPlotV02_LandPlotV02_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018453 RID: 99411 RVA: 0x005B47E4 File Offset: 0x005B29E4
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__13_1(AccessDoor.State e, AccessDoor.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_1_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018454 RID: 99412 RVA: 0x005B4830 File Offset: 0x005B2A30
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__13_2(int e, int a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_2_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018455 RID: 99413 RVA: 0x005B487C File Offset: 0x005B2A7C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__13_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__AssertAreEqual_b__13_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018456 RID: 99414 RVA: 0x005B48C8 File Offset: 0x005B2AC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286271, XrefRangeEnd = 286275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LandPlotV02 _UpgradeFrom_b__14_0(LandPlotV01 plot)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(plot);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV02.__c.NativeMethodInfoPtr__UpgradeFrom_b__14_0_Internal_LandPlotV02_LandPlotV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LandPlotV02>(intPtr3) : null;
			}

			// Token: 0x06018457 RID: 99415 RVA: 0x000CC91B File Offset: 0x000CAB1B
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C47 RID: 31815
			// (get) Token: 0x06018458 RID: 99416 RVA: 0x005B4918 File Offset: 0x005B2B18
			// (set) Token: 0x06018459 RID: 99417 RVA: 0x000CC924 File Offset: 0x000CAB24
			public unsafe static RanchV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C48 RID: 31816
			// (get) Token: 0x0601845A RID: 99418 RVA: 0x005B4940 File Offset: 0x005B2B40
			// (set) Token: 0x0601845B RID: 99419 RVA: 0x000CC936 File Offset: 0x000CAB36
			public unsafe static Func<BinaryReader, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C49 RID: 31817
			// (get) Token: 0x0601845C RID: 99420 RVA: 0x005B4968 File Offset: 0x005B2B68
			// (set) Token: 0x0601845D RID: 99421 RVA: 0x000CC948 File Offset: 0x000CAB48
			public unsafe static Func<BinaryReader, AccessDoor.State> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, AccessDoor.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C4A RID: 31818
			// (get) Token: 0x0601845E RID: 99422 RVA: 0x005B4990 File Offset: 0x005B2B90
			// (set) Token: 0x0601845F RID: 99423 RVA: 0x000CC95A File Offset: 0x000CAB5A
			public unsafe static Func<BinaryReader, int> __9__10_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__10_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__10_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C4B RID: 31819
			// (get) Token: 0x06018460 RID: 99424 RVA: 0x005B49B8 File Offset: 0x005B2BB8
			// (set) Token: 0x06018461 RID: 99425 RVA: 0x000CC96C File Offset: 0x000CAB6C
			public unsafe static Func<BinaryReader, int> __9__10_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__10_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__10_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C4C RID: 31820
			// (get) Token: 0x06018462 RID: 99426 RVA: 0x005B49E0 File Offset: 0x005B2BE0
			// (set) Token: 0x06018463 RID: 99427 RVA: 0x000CC97E File Offset: 0x000CAB7E
			public unsafe static Func<BinaryReader, string> __9__10_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__10_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__10_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C4D RID: 31821
			// (get) Token: 0x06018464 RID: 99428 RVA: 0x005B4A08 File Offset: 0x005B2C08
			// (set) Token: 0x06018465 RID: 99429 RVA: 0x000CC990 File Offset: 0x000CAB90
			public unsafe static Func<BinaryReader, double> __9__10_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__10_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__10_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C4E RID: 31822
			// (get) Token: 0x06018466 RID: 99430 RVA: 0x005B4A30 File Offset: 0x005B2C30
			// (set) Token: 0x06018467 RID: 99431 RVA: 0x000CC9A2 File Offset: 0x000CABA2
			public unsafe static Action<BinaryWriter, string> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C4F RID: 31823
			// (get) Token: 0x06018468 RID: 99432 RVA: 0x005B4A58 File Offset: 0x005B2C58
			// (set) Token: 0x06018469 RID: 99433 RVA: 0x000CC9B4 File Offset: 0x000CABB4
			public unsafe static Action<BinaryWriter, AccessDoor.State> __9__11_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__11_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, AccessDoor.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__11_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C50 RID: 31824
			// (get) Token: 0x0601846A RID: 99434 RVA: 0x005B4A80 File Offset: 0x005B2C80
			// (set) Token: 0x0601846B RID: 99435 RVA: 0x000CC9C6 File Offset: 0x000CABC6
			public unsafe static Action<BinaryWriter, int> __9__11_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__11_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__11_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C51 RID: 31825
			// (get) Token: 0x0601846C RID: 99436 RVA: 0x005B4AA8 File Offset: 0x005B2CA8
			// (set) Token: 0x0601846D RID: 99437 RVA: 0x000CC9D8 File Offset: 0x000CABD8
			public unsafe static Action<BinaryWriter, int> __9__11_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__11_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__11_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C52 RID: 31826
			// (get) Token: 0x0601846E RID: 99438 RVA: 0x005B4AD0 File Offset: 0x005B2CD0
			// (set) Token: 0x0601846F RID: 99439 RVA: 0x000CC9EA File Offset: 0x000CABEA
			public unsafe static Action<BinaryWriter, string> __9__11_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__11_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__11_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C53 RID: 31827
			// (get) Token: 0x06018470 RID: 99440 RVA: 0x005B4AF8 File Offset: 0x005B2CF8
			// (set) Token: 0x06018471 RID: 99441 RVA: 0x000CC9FC File Offset: 0x000CABFC
			public unsafe static Action<BinaryWriter, double> __9__11_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__11_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__11_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C54 RID: 31828
			// (get) Token: 0x06018472 RID: 99442 RVA: 0x005B4B20 File Offset: 0x005B2D20
			// (set) Token: 0x06018473 RID: 99443 RVA: 0x000CCA0E File Offset: 0x000CAC0E
			public unsafe static Action<LandPlotV02, LandPlotV02, string> __9__13_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__13_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<LandPlotV02, LandPlotV02, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__13_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C55 RID: 31829
			// (get) Token: 0x06018474 RID: 99444 RVA: 0x005B4B48 File Offset: 0x005B2D48
			// (set) Token: 0x06018475 RID: 99445 RVA: 0x000CCA20 File Offset: 0x000CAC20
			public unsafe static Action<AccessDoor.State, AccessDoor.State> __9__13_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__13_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AccessDoor.State, AccessDoor.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__13_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C56 RID: 31830
			// (get) Token: 0x06018476 RID: 99446 RVA: 0x005B4B70 File Offset: 0x005B2D70
			// (set) Token: 0x06018477 RID: 99447 RVA: 0x000CCA32 File Offset: 0x000CAC32
			public unsafe static Action<int, int> __9__13_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__13_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__13_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C57 RID: 31831
			// (get) Token: 0x06018478 RID: 99448 RVA: 0x005B4B98 File Offset: 0x005B2D98
			// (set) Token: 0x06018479 RID: 99449 RVA: 0x000CCA44 File Offset: 0x000CAC44
			public unsafe static Action<double, double> __9__13_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__13_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__13_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C58 RID: 31832
			// (get) Token: 0x0601847A RID: 99450 RVA: 0x005B4BC0 File Offset: 0x005B2DC0
			// (set) Token: 0x0601847B RID: 99451 RVA: 0x000CCA56 File Offset: 0x000CAC56
			public unsafe static Func<LandPlotV01, LandPlotV02> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV02.__c.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<LandPlotV01, LandPlotV02>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV02.__c.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB1B RID: 64283
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB1C RID: 64284
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400FB1D RID: 64285
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x0400FB1E RID: 64286
			private static readonly IntPtr NativeFieldInfoPtr___9__10_2;

			// Token: 0x0400FB1F RID: 64287
			private static readonly IntPtr NativeFieldInfoPtr___9__10_3;

			// Token: 0x0400FB20 RID: 64288
			private static readonly IntPtr NativeFieldInfoPtr___9__10_4;

			// Token: 0x0400FB21 RID: 64289
			private static readonly IntPtr NativeFieldInfoPtr___9__10_5;

			// Token: 0x0400FB22 RID: 64290
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x0400FB23 RID: 64291
			private static readonly IntPtr NativeFieldInfoPtr___9__11_1;

			// Token: 0x0400FB24 RID: 64292
			private static readonly IntPtr NativeFieldInfoPtr___9__11_2;

			// Token: 0x0400FB25 RID: 64293
			private static readonly IntPtr NativeFieldInfoPtr___9__11_3;

			// Token: 0x0400FB26 RID: 64294
			private static readonly IntPtr NativeFieldInfoPtr___9__11_4;

			// Token: 0x0400FB27 RID: 64295
			private static readonly IntPtr NativeFieldInfoPtr___9__11_5;

			// Token: 0x0400FB28 RID: 64296
			private static readonly IntPtr NativeFieldInfoPtr___9__13_0;

			// Token: 0x0400FB29 RID: 64297
			private static readonly IntPtr NativeFieldInfoPtr___9__13_1;

			// Token: 0x0400FB2A RID: 64298
			private static readonly IntPtr NativeFieldInfoPtr___9__13_2;

			// Token: 0x0400FB2B RID: 64299
			private static readonly IntPtr NativeFieldInfoPtr___9__13_3;

			// Token: 0x0400FB2C RID: 64300
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x0400FB2D RID: 64301
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB2E RID: 64302
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__10_0_Internal_String_BinaryReader_0;

			// Token: 0x0400FB2F RID: 64303
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__10_1_Internal_State_BinaryReader_0;

			// Token: 0x0400FB30 RID: 64304
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__10_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FB31 RID: 64305
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__10_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FB32 RID: 64306
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__10_4_Internal_String_BinaryReader_0;

			// Token: 0x0400FB33 RID: 64307
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__10_5_Internal_Double_BinaryReader_0;

			// Token: 0x0400FB34 RID: 64308
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__11_0_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FB35 RID: 64309
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__11_1_Internal_Void_BinaryWriter_State_0;

			// Token: 0x0400FB36 RID: 64310
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__11_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FB37 RID: 64311
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__11_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FB38 RID: 64312
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__11_4_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FB39 RID: 64313
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__11_5_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FB3A RID: 64314
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__13_0_Internal_Void_LandPlotV02_LandPlotV02_String_0;

			// Token: 0x0400FB3B RID: 64315
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__13_1_Internal_Void_State_State_0;

			// Token: 0x0400FB3C RID: 64316
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__13_2_Internal_Void_Int32_Int32_0;

			// Token: 0x0400FB3D RID: 64317
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__13_3_Internal_Void_Double_Double_0;

			// Token: 0x0400FB3E RID: 64318
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeFrom_b__14_0_Internal_LandPlotV02_LandPlotV01_0;
		}
	}
}
