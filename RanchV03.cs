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
	// Token: 0x02000AD6 RID: 2774
	public class RanchV03 : VersionedPersistedDataSet<RanchV02>
	{
		// Token: 0x0600E4C0 RID: 58560 RVA: 0x003BFEAC File Offset: 0x003BE0AC
		// Note: this type is marked as 'beforefieldinit'.
		static RanchV03()
		{
			Il2CppClassPointerStore<RanchV03>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "RanchV03");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchV03>.NativeClassPtr);
			RanchV03.NativeFieldInfoPtr_Plots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, "Plots");
			RanchV03.NativeFieldInfoPtr_AccessDoorStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, "AccessDoorStates");
			RanchV03.NativeFieldInfoPtr_Palettes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, "Palettes");
			RanchV03.NativeFieldInfoPtr_RanchFastForward = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, "RanchFastForward");
			RanchV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, 100690742);
			RanchV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, 100690743);
			RanchV03.NativeMethodInfoPtr_Upgrade_Public_Static_RanchV03_RanchV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, 100690744);
			RanchV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, 100690745);
			RanchV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, 100690746);
			RanchV03.NativeMethodInfoPtr_Load_Public_Static_RanchV03_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, 100690747);
			RanchV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchV03_RanchV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, 100690748);
			RanchV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RanchV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, 100690749);
			RanchV03.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, 100690750);
		}

		// Token: 0x1700493A RID: 18746
		// (get) Token: 0x0600E4C1 RID: 58561 RVA: 0x003BFFE0 File Offset: 0x003BE1E0
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286633, XrefRangeEnd = 286635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700493B RID: 18747
		// (get) Token: 0x0600E4C2 RID: 58562 RVA: 0x003C0024 File Offset: 0x003BE224
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E4C3 RID: 58563 RVA: 0x003C006C File Offset: 0x003BE26C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 286639, RefRangeEnd = 286640, XrefRangeStart = 286635, XrefRangeEnd = 286639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchV03 Upgrade(RanchV02 legacyData)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.NativeMethodInfoPtr_Upgrade_Public_Static_RanchV03_RanchV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchV03>(intPtr3) : null;
		}

		// Token: 0x0600E4C4 RID: 58564 RVA: 0x003C00B0 File Offset: 0x003BE2B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286640, XrefRangeEnd = 286738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4C5 RID: 58565 RVA: 0x003C0100 File Offset: 0x003BE300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286738, XrefRangeEnd = 286832, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4C6 RID: 58566 RVA: 0x003C0150 File Offset: 0x003BE350
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 286837, RefRangeEnd = 286839, XrefRangeStart = 286832, XrefRangeEnd = 286837, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchV03 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.NativeMethodInfoPtr_Load_Public_Static_RanchV03_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchV03>(intPtr3) : null;
		}

		// Token: 0x0600E4C7 RID: 58567 RVA: 0x003C0194 File Offset: 0x003BE394
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 286916, RefRangeEnd = 286918, XrefRangeStart = 286839, XrefRangeEnd = 286916, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(RanchV03 expected, RanchV03 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchV03_RanchV03_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4C8 RID: 58568 RVA: 0x003C01DC File Offset: 0x003BE3DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286918, XrefRangeEnd = 286929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(RanchV02 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RanchV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4C9 RID: 58569 RVA: 0x003C022C File Offset: 0x003BE42C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 286960, RefRangeEnd = 286964, XrefRangeStart = 286929, XrefRangeEnd = 286960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchV03() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchV03>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4CA RID: 58570 RVA: 0x0007B249 File Offset: 0x00079449
		public RanchV03(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004936 RID: 18742
		// (get) Token: 0x0600E4CB RID: 58571 RVA: 0x003C0268 File Offset: 0x003BE468
		// (set) Token: 0x0600E4CC RID: 58572 RVA: 0x0007B252 File Offset: 0x00079452
		public unsafe List<LandPlotV02> Plots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV03.NativeFieldInfoPtr_Plots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LandPlotV02>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV03.NativeFieldInfoPtr_Plots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004937 RID: 18743
		// (get) Token: 0x0600E4CD RID: 58573 RVA: 0x003C0298 File Offset: 0x003BE498
		// (set) Token: 0x0600E4CE RID: 58574 RVA: 0x0007B271 File Offset: 0x00079471
		public unsafe Dictionary<string, AccessDoor.State> AccessDoorStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV03.NativeFieldInfoPtr_AccessDoorStates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, AccessDoor.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV03.NativeFieldInfoPtr_AccessDoorStates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004938 RID: 18744
		// (get) Token: 0x0600E4CF RID: 58575 RVA: 0x003C02C8 File Offset: 0x003BE4C8
		// (set) Token: 0x0600E4D0 RID: 58576 RVA: 0x0007B290 File Offset: 0x00079490
		public unsafe Dictionary<string, string> Palettes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV03.NativeFieldInfoPtr_Palettes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV03.NativeFieldInfoPtr_Palettes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004939 RID: 18745
		// (get) Token: 0x0600E4D1 RID: 58577 RVA: 0x003C02F8 File Offset: 0x003BE4F8
		// (set) Token: 0x0600E4D2 RID: 58578 RVA: 0x0007B2AF File Offset: 0x000794AF
		public unsafe Dictionary<string, double> RanchFastForward
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV03.NativeFieldInfoPtr_RanchFastForward);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV03.NativeFieldInfoPtr_RanchFastForward), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400949B RID: 38043
		private static readonly IntPtr NativeFieldInfoPtr_Plots;

		// Token: 0x0400949C RID: 38044
		private static readonly IntPtr NativeFieldInfoPtr_AccessDoorStates;

		// Token: 0x0400949D RID: 38045
		private static readonly IntPtr NativeFieldInfoPtr_Palettes;

		// Token: 0x0400949E RID: 38046
		private static readonly IntPtr NativeFieldInfoPtr_RanchFastForward;

		// Token: 0x0400949F RID: 38047
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040094A0 RID: 38048
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040094A1 RID: 38049
		private static readonly IntPtr NativeMethodInfoPtr_Upgrade_Public_Static_RanchV03_RanchV02_0;

		// Token: 0x040094A2 RID: 38050
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040094A3 RID: 38051
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040094A4 RID: 38052
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_RanchV03_BinaryReader_0;

		// Token: 0x040094A5 RID: 38053
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchV03_RanchV03_0;

		// Token: 0x040094A6 RID: 38054
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RanchV02_0;

		// Token: 0x040094A7 RID: 38055
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016F1 RID: 5873
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RanchV03+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601847C RID: 99452 RVA: 0x005B4BE8 File Offset: 0x005B2DE8
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchV03>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr);
				RanchV03.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9");
				RanchV03.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__9_0");
				RanchV03.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__9_1");
				RanchV03.__c.NativeFieldInfoPtr___9__9_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__9_2");
				RanchV03.__c.NativeFieldInfoPtr___9__9_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__9_3");
				RanchV03.__c.NativeFieldInfoPtr___9__9_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__9_4");
				RanchV03.__c.NativeFieldInfoPtr___9__9_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__9_5");
				RanchV03.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__10_0");
				RanchV03.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__10_1");
				RanchV03.__c.NativeFieldInfoPtr___9__10_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__10_2");
				RanchV03.__c.NativeFieldInfoPtr___9__10_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__10_3");
				RanchV03.__c.NativeFieldInfoPtr___9__10_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__10_4");
				RanchV03.__c.NativeFieldInfoPtr___9__10_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__10_5");
				RanchV03.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__12_0");
				RanchV03.__c.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__12_1");
				RanchV03.__c.NativeFieldInfoPtr___9__12_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__12_2");
				RanchV03.__c.NativeFieldInfoPtr___9__12_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, "<>9__12_3");
				RanchV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690752);
				RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_0_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690753);
				RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_1_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690754);
				RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_2_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690755);
				RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_3_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690756);
				RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_4_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690757);
				RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_5_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690758);
				RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_0_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690759);
				RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_1_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690760);
				RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_2_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690761);
				RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_3_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690762);
				RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_4_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690763);
				RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_5_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690764);
				RanchV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_LandPlotV02_LandPlotV02_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690765);
				RanchV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_1_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690766);
				RanchV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_2_Internal_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690767);
				RanchV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr, 100690768);
			}

			// Token: 0x0601847D RID: 99453 RVA: 0x005B4EBC File Offset: 0x005B30BC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchV03.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601847E RID: 99454 RVA: 0x005B4EF8 File Offset: 0x005B30F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__9_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_0_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x0601847F RID: 99455 RVA: 0x005B4F40 File Offset: 0x005B3140
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AccessDoor.State _LoadData_b__9_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_1_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018480 RID: 99456 RVA: 0x005B4F90 File Offset: 0x005B3190
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__9_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_2_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018481 RID: 99457 RVA: 0x005B4FD8 File Offset: 0x005B31D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__9_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_3_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018482 RID: 99458 RVA: 0x005B5020 File Offset: 0x005B3220
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__9_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_4_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018483 RID: 99459 RVA: 0x005B5068 File Offset: 0x005B3268
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__9_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__LoadData_b__9_5_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018484 RID: 99460 RVA: 0x005B50B8 File Offset: 0x005B32B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_0(BinaryWriter w, string k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(k);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_0_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018485 RID: 99461 RVA: 0x005B510C File Offset: 0x005B330C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_1(BinaryWriter w, AccessDoor.State v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_1_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018486 RID: 99462 RVA: 0x005B515C File Offset: 0x005B335C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_2(BinaryWriter w, string k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(k);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_2_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018487 RID: 99463 RVA: 0x005B51B0 File Offset: 0x005B33B0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_3(BinaryWriter w, string v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(v);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_3_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018488 RID: 99464 RVA: 0x005B5204 File Offset: 0x005B3404
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_4(BinaryWriter w, string k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(k);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_4_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018489 RID: 99465 RVA: 0x005B5258 File Offset: 0x005B3458
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_5(BinaryWriter w, double v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__WriteData_b__10_5_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601848A RID: 99466 RVA: 0x005B52A8 File Offset: 0x005B34A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__12_0(LandPlotV02 e, LandPlotV02 a, string _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_LandPlotV02_LandPlotV02_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601848B RID: 99467 RVA: 0x005B5310 File Offset: 0x005B3510
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__12_1(AccessDoor.State e, AccessDoor.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_1_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601848C RID: 99468 RVA: 0x005B535C File Offset: 0x005B355C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__12_2(string e, string a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(a);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_2_Internal_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601848D RID: 99469 RVA: 0x005B53B0 File Offset: 0x005B35B0
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__12_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601848E RID: 99470 RVA: 0x000CCA68 File Offset: 0x000CAC68
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C59 RID: 31833
			// (get) Token: 0x0601848F RID: 99471 RVA: 0x005B53FC File Offset: 0x005B35FC
			// (set) Token: 0x06018490 RID: 99472 RVA: 0x000CCA71 File Offset: 0x000CAC71
			public unsafe static RanchV03.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV03.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C5A RID: 31834
			// (get) Token: 0x06018491 RID: 99473 RVA: 0x005B5424 File Offset: 0x005B3624
			// (set) Token: 0x06018492 RID: 99474 RVA: 0x000CCA83 File Offset: 0x000CAC83
			public unsafe static Func<BinaryReader, string> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C5B RID: 31835
			// (get) Token: 0x06018493 RID: 99475 RVA: 0x005B544C File Offset: 0x005B364C
			// (set) Token: 0x06018494 RID: 99476 RVA: 0x000CCA95 File Offset: 0x000CAC95
			public unsafe static Func<BinaryReader, AccessDoor.State> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, AccessDoor.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C5C RID: 31836
			// (get) Token: 0x06018495 RID: 99477 RVA: 0x005B5474 File Offset: 0x005B3674
			// (set) Token: 0x06018496 RID: 99478 RVA: 0x000CCAA7 File Offset: 0x000CACA7
			public unsafe static Func<BinaryReader, string> __9__9_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__9_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__9_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C5D RID: 31837
			// (get) Token: 0x06018497 RID: 99479 RVA: 0x005B549C File Offset: 0x005B369C
			// (set) Token: 0x06018498 RID: 99480 RVA: 0x000CCAB9 File Offset: 0x000CACB9
			public unsafe static Func<BinaryReader, string> __9__9_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__9_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__9_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C5E RID: 31838
			// (get) Token: 0x06018499 RID: 99481 RVA: 0x005B54C4 File Offset: 0x005B36C4
			// (set) Token: 0x0601849A RID: 99482 RVA: 0x000CCACB File Offset: 0x000CACCB
			public unsafe static Func<BinaryReader, string> __9__9_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__9_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__9_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C5F RID: 31839
			// (get) Token: 0x0601849B RID: 99483 RVA: 0x005B54EC File Offset: 0x005B36EC
			// (set) Token: 0x0601849C RID: 99484 RVA: 0x000CCADD File Offset: 0x000CACDD
			public unsafe static Func<BinaryReader, double> __9__9_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__9_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__9_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C60 RID: 31840
			// (get) Token: 0x0601849D RID: 99485 RVA: 0x005B5514 File Offset: 0x005B3714
			// (set) Token: 0x0601849E RID: 99486 RVA: 0x000CCAEF File Offset: 0x000CACEF
			public unsafe static Action<BinaryWriter, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C61 RID: 31841
			// (get) Token: 0x0601849F RID: 99487 RVA: 0x005B553C File Offset: 0x005B373C
			// (set) Token: 0x060184A0 RID: 99488 RVA: 0x000CCB01 File Offset: 0x000CAD01
			public unsafe static Action<BinaryWriter, AccessDoor.State> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, AccessDoor.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C62 RID: 31842
			// (get) Token: 0x060184A1 RID: 99489 RVA: 0x005B5564 File Offset: 0x005B3764
			// (set) Token: 0x060184A2 RID: 99490 RVA: 0x000CCB13 File Offset: 0x000CAD13
			public unsafe static Action<BinaryWriter, string> __9__10_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__10_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__10_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C63 RID: 31843
			// (get) Token: 0x060184A3 RID: 99491 RVA: 0x005B558C File Offset: 0x005B378C
			// (set) Token: 0x060184A4 RID: 99492 RVA: 0x000CCB25 File Offset: 0x000CAD25
			public unsafe static Action<BinaryWriter, string> __9__10_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__10_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__10_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C64 RID: 31844
			// (get) Token: 0x060184A5 RID: 99493 RVA: 0x005B55B4 File Offset: 0x005B37B4
			// (set) Token: 0x060184A6 RID: 99494 RVA: 0x000CCB37 File Offset: 0x000CAD37
			public unsafe static Action<BinaryWriter, string> __9__10_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__10_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__10_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C65 RID: 31845
			// (get) Token: 0x060184A7 RID: 99495 RVA: 0x005B55DC File Offset: 0x005B37DC
			// (set) Token: 0x060184A8 RID: 99496 RVA: 0x000CCB49 File Offset: 0x000CAD49
			public unsafe static Action<BinaryWriter, double> __9__10_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__10_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__10_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C66 RID: 31846
			// (get) Token: 0x060184A9 RID: 99497 RVA: 0x005B5604 File Offset: 0x005B3804
			// (set) Token: 0x060184AA RID: 99498 RVA: 0x000CCB5B File Offset: 0x000CAD5B
			public unsafe static Action<LandPlotV02, LandPlotV02, string> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<LandPlotV02, LandPlotV02, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C67 RID: 31847
			// (get) Token: 0x060184AB RID: 99499 RVA: 0x005B562C File Offset: 0x005B382C
			// (set) Token: 0x060184AC RID: 99500 RVA: 0x000CCB6D File Offset: 0x000CAD6D
			public unsafe static Action<AccessDoor.State, AccessDoor.State> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AccessDoor.State, AccessDoor.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C68 RID: 31848
			// (get) Token: 0x060184AD RID: 99501 RVA: 0x005B5654 File Offset: 0x005B3854
			// (set) Token: 0x060184AE RID: 99502 RVA: 0x000CCB7F File Offset: 0x000CAD7F
			public unsafe static Action<string, string> __9__12_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__12_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<string, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__12_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C69 RID: 31849
			// (get) Token: 0x060184AF RID: 99503 RVA: 0x005B567C File Offset: 0x005B387C
			// (set) Token: 0x060184B0 RID: 99504 RVA: 0x000CCB91 File Offset: 0x000CAD91
			public unsafe static Action<double, double> __9__12_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV03.__c.NativeFieldInfoPtr___9__12_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV03.__c.NativeFieldInfoPtr___9__12_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB3F RID: 64319
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB40 RID: 64320
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x0400FB41 RID: 64321
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x0400FB42 RID: 64322
			private static readonly IntPtr NativeFieldInfoPtr___9__9_2;

			// Token: 0x0400FB43 RID: 64323
			private static readonly IntPtr NativeFieldInfoPtr___9__9_3;

			// Token: 0x0400FB44 RID: 64324
			private static readonly IntPtr NativeFieldInfoPtr___9__9_4;

			// Token: 0x0400FB45 RID: 64325
			private static readonly IntPtr NativeFieldInfoPtr___9__9_5;

			// Token: 0x0400FB46 RID: 64326
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400FB47 RID: 64327
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x0400FB48 RID: 64328
			private static readonly IntPtr NativeFieldInfoPtr___9__10_2;

			// Token: 0x0400FB49 RID: 64329
			private static readonly IntPtr NativeFieldInfoPtr___9__10_3;

			// Token: 0x0400FB4A RID: 64330
			private static readonly IntPtr NativeFieldInfoPtr___9__10_4;

			// Token: 0x0400FB4B RID: 64331
			private static readonly IntPtr NativeFieldInfoPtr___9__10_5;

			// Token: 0x0400FB4C RID: 64332
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400FB4D RID: 64333
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x0400FB4E RID: 64334
			private static readonly IntPtr NativeFieldInfoPtr___9__12_2;

			// Token: 0x0400FB4F RID: 64335
			private static readonly IntPtr NativeFieldInfoPtr___9__12_3;

			// Token: 0x0400FB50 RID: 64336
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB51 RID: 64337
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_0_Internal_String_BinaryReader_0;

			// Token: 0x0400FB52 RID: 64338
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_1_Internal_State_BinaryReader_0;

			// Token: 0x0400FB53 RID: 64339
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_2_Internal_String_BinaryReader_0;

			// Token: 0x0400FB54 RID: 64340
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_3_Internal_String_BinaryReader_0;

			// Token: 0x0400FB55 RID: 64341
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_4_Internal_String_BinaryReader_0;

			// Token: 0x0400FB56 RID: 64342
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_5_Internal_Double_BinaryReader_0;

			// Token: 0x0400FB57 RID: 64343
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_0_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FB58 RID: 64344
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_1_Internal_Void_BinaryWriter_State_0;

			// Token: 0x0400FB59 RID: 64345
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_2_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FB5A RID: 64346
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_3_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FB5B RID: 64347
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_4_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FB5C RID: 64348
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_5_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FB5D RID: 64349
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_LandPlotV02_LandPlotV02_String_0;

			// Token: 0x0400FB5E RID: 64350
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__12_1_Internal_Void_State_State_0;

			// Token: 0x0400FB5F RID: 64351
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__12_2_Internal_Void_String_String_0;

			// Token: 0x0400FB60 RID: 64352
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__12_3_Internal_Void_Double_Double_0;
		}
	}
}
