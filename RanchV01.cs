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
	// Token: 0x02000AD4 RID: 2772
	public class RanchV01 : PersistedDataSet
	{
		// Token: 0x0600E49C RID: 58524 RVA: 0x003BF668 File Offset: 0x003BD868
		// Note: this type is marked as 'beforefieldinit'.
		static RanchV01()
		{
			Il2CppClassPointerStore<RanchV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "RanchV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchV01>.NativeClassPtr);
			RanchV01.NativeFieldInfoPtr_Plots = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, "Plots");
			RanchV01.NativeFieldInfoPtr_AccessDoorStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, "AccessDoorStates");
			RanchV01.NativeFieldInfoPtr_Palettes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, "Palettes");
			RanchV01.NativeFieldInfoPtr_RanchFastForward = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, "RanchFastForward");
			RanchV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, 100690689);
			RanchV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, 100690690);
			RanchV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, 100690691);
			RanchV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, 100690692);
			RanchV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, 100690693);
			RanchV01.NativeMethodInfoPtr_Load_Public_Static_RanchV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, 100690694);
			RanchV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchV01_RanchV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, 100690695);
		}

		// Token: 0x1700492E RID: 18734
		// (get) Token: 0x0600E49D RID: 58525 RVA: 0x003BF774 File Offset: 0x003BD974
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285990, XrefRangeEnd = 285992, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700492F RID: 18735
		// (get) Token: 0x0600E49E RID: 58526 RVA: 0x003BF7B8 File Offset: 0x003BD9B8
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E49F RID: 58527 RVA: 0x003BF800 File Offset: 0x003BDA00
		[CallerCount(450)]
		[CachedScanResults(RefRangeStart = 105168, RefRangeEnd = 105618, XrefRangeStart = 105168, XrefRangeEnd = 105618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4A0 RID: 58528 RVA: 0x003BF83C File Offset: 0x003BDA3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285992, XrefRangeEnd = 286091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4A1 RID: 58529 RVA: 0x003BF88C File Offset: 0x003BDA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 286091, XrefRangeEnd = 286186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4A2 RID: 58530 RVA: 0x003BF8DC File Offset: 0x003BDADC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 286191, RefRangeEnd = 286192, XrefRangeStart = 286186, XrefRangeEnd = 286191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RanchV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.NativeMethodInfoPtr_Load_Public_Static_RanchV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RanchV01>(intPtr3) : null;
		}

		// Token: 0x0600E4A3 RID: 58531 RVA: 0x003BF920 File Offset: 0x003BDB20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 286269, RefRangeEnd = 286270, XrefRangeStart = 286192, XrefRangeEnd = 286269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(RanchV01 expected, RanchV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchV01_RanchV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E4A4 RID: 58532 RVA: 0x0007B13F File Offset: 0x0007933F
		public RanchV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700492A RID: 18730
		// (get) Token: 0x0600E4A5 RID: 58533 RVA: 0x003BF968 File Offset: 0x003BDB68
		// (set) Token: 0x0600E4A6 RID: 58534 RVA: 0x0007B148 File Offset: 0x00079348
		public unsafe List<LandPlotV01> Plots
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV01.NativeFieldInfoPtr_Plots);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<LandPlotV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV01.NativeFieldInfoPtr_Plots), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700492B RID: 18731
		// (get) Token: 0x0600E4A7 RID: 58535 RVA: 0x003BF998 File Offset: 0x003BDB98
		// (set) Token: 0x0600E4A8 RID: 58536 RVA: 0x0007B167 File Offset: 0x00079367
		public unsafe Dictionary<string, AccessDoor.State> AccessDoorStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV01.NativeFieldInfoPtr_AccessDoorStates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, AccessDoor.State>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV01.NativeFieldInfoPtr_AccessDoorStates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700492C RID: 18732
		// (get) Token: 0x0600E4A9 RID: 58537 RVA: 0x003BF9C8 File Offset: 0x003BDBC8
		// (set) Token: 0x0600E4AA RID: 58538 RVA: 0x0007B186 File Offset: 0x00079386
		public unsafe Dictionary<int, int> Palettes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV01.NativeFieldInfoPtr_Palettes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV01.NativeFieldInfoPtr_Palettes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700492D RID: 18733
		// (get) Token: 0x0600E4AB RID: 58539 RVA: 0x003BF9F8 File Offset: 0x003BDBF8
		// (set) Token: 0x0600E4AC RID: 58540 RVA: 0x0007B1A5 File Offset: 0x000793A5
		public unsafe Dictionary<string, double> RanchFastForward
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV01.NativeFieldInfoPtr_RanchFastForward);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchV01.NativeFieldInfoPtr_RanchFastForward), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009483 RID: 38019
		private static readonly IntPtr NativeFieldInfoPtr_Plots;

		// Token: 0x04009484 RID: 38020
		private static readonly IntPtr NativeFieldInfoPtr_AccessDoorStates;

		// Token: 0x04009485 RID: 38021
		private static readonly IntPtr NativeFieldInfoPtr_Palettes;

		// Token: 0x04009486 RID: 38022
		private static readonly IntPtr NativeFieldInfoPtr_RanchFastForward;

		// Token: 0x04009487 RID: 38023
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009488 RID: 38024
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009489 RID: 38025
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400948A RID: 38026
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x0400948B RID: 38027
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x0400948C RID: 38028
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_RanchV01_BinaryReader_0;

		// Token: 0x0400948D RID: 38029
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RanchV01_RanchV01_0;

		// Token: 0x020016EF RID: 5871
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RanchV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601840F RID: 99343 RVA: 0x005B35D0 File Offset: 0x005B17D0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr);
				RanchV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9");
				RanchV01.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__9_0");
				RanchV01.__c.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__9_1");
				RanchV01.__c.NativeFieldInfoPtr___9__9_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__9_2");
				RanchV01.__c.NativeFieldInfoPtr___9__9_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__9_3");
				RanchV01.__c.NativeFieldInfoPtr___9__9_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__9_4");
				RanchV01.__c.NativeFieldInfoPtr___9__9_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__9_5");
				RanchV01.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__10_0");
				RanchV01.__c.NativeFieldInfoPtr___9__10_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__10_1");
				RanchV01.__c.NativeFieldInfoPtr___9__10_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__10_2");
				RanchV01.__c.NativeFieldInfoPtr___9__10_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__10_3");
				RanchV01.__c.NativeFieldInfoPtr___9__10_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__10_4");
				RanchV01.__c.NativeFieldInfoPtr___9__10_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__10_5");
				RanchV01.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__12_0");
				RanchV01.__c.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__12_1");
				RanchV01.__c.NativeFieldInfoPtr___9__12_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__12_2");
				RanchV01.__c.NativeFieldInfoPtr___9__12_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, "<>9__12_3");
				RanchV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690697);
				RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_0_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690698);
				RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_1_Internal_State_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690699);
				RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690700);
				RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_3_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690701);
				RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_4_Internal_String_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690702);
				RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_5_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690703);
				RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_0_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690704);
				RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_1_Internal_Void_BinaryWriter_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690705);
				RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_2_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690706);
				RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_3_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690707);
				RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_4_Internal_Void_BinaryWriter_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690708);
				RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_5_Internal_Void_BinaryWriter_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690709);
				RanchV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_LandPlotV01_LandPlotV01_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690710);
				RanchV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_1_Internal_Void_State_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690711);
				RanchV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_2_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690712);
				RanchV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_3_Internal_Void_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr, 100690713);
			}

			// Token: 0x06018410 RID: 99344 RVA: 0x005B38A4 File Offset: 0x005B1AA4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018411 RID: 99345 RVA: 0x005B38E0 File Offset: 0x005B1AE0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__9_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_0_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018412 RID: 99346 RVA: 0x005B3928 File Offset: 0x005B1B28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AccessDoor.State _LoadData_b__9_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_1_Internal_State_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018413 RID: 99347 RVA: 0x005B3978 File Offset: 0x005B1B78
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__9_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018414 RID: 99348 RVA: 0x005B39C8 File Offset: 0x005B1BC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__9_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_3_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018415 RID: 99349 RVA: 0x005B3A18 File Offset: 0x005B1C18
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _LoadData_b__9_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_4_Internal_String_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06018416 RID: 99350 RVA: 0x005B3A60 File Offset: 0x005B1C60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__9_5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__LoadData_b__9_5_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018417 RID: 99351 RVA: 0x005B3AB0 File Offset: 0x005B1CB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_0(BinaryWriter w, string k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(k);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_0_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018418 RID: 99352 RVA: 0x005B3B04 File Offset: 0x005B1D04
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_1(BinaryWriter w, AccessDoor.State v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_1_Internal_Void_BinaryWriter_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018419 RID: 99353 RVA: 0x005B3B54 File Offset: 0x005B1D54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_2(BinaryWriter w, int k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref k;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_2_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601841A RID: 99354 RVA: 0x005B3BA4 File Offset: 0x005B1DA4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_3(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_3_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601841B RID: 99355 RVA: 0x005B3BF4 File Offset: 0x005B1DF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_4(BinaryWriter w, string k)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(k);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_4_Internal_Void_BinaryWriter_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601841C RID: 99356 RVA: 0x005B3C48 File Offset: 0x005B1E48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285988, XrefRangeEnd = 285989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__10_5(BinaryWriter w, double v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__WriteData_b__10_5_Internal_Void_BinaryWriter_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601841D RID: 99357 RVA: 0x005B3C98 File Offset: 0x005B1E98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285989, XrefRangeEnd = 285990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__12_0(LandPlotV01 e, LandPlotV01 a, string m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(m);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_LandPlotV01_LandPlotV01_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601841E RID: 99358 RVA: 0x005B3D00 File Offset: 0x005B1F00
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__12_1(AccessDoor.State e, AccessDoor.State a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_1_Internal_Void_State_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601841F RID: 99359 RVA: 0x005B3D4C File Offset: 0x005B1F4C
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__12_2(int e, int a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_2_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018420 RID: 99360 RVA: 0x005B3D98 File Offset: 0x005B1F98
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__12_3(double e, double a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref e;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref a;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchV01.__c.NativeMethodInfoPtr__AssertAreEqual_b__12_3_Internal_Void_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018421 RID: 99361 RVA: 0x000CC7E0 File Offset: 0x000CA9E0
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C36 RID: 31798
			// (get) Token: 0x06018422 RID: 99362 RVA: 0x005B3DE4 File Offset: 0x005B1FE4
			// (set) Token: 0x06018423 RID: 99363 RVA: 0x000CC7E9 File Offset: 0x000CA9E9
			public unsafe static RanchV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C37 RID: 31799
			// (get) Token: 0x06018424 RID: 99364 RVA: 0x005B3E0C File Offset: 0x005B200C
			// (set) Token: 0x06018425 RID: 99365 RVA: 0x000CC7FB File Offset: 0x000CA9FB
			public unsafe static Func<BinaryReader, string> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C38 RID: 31800
			// (get) Token: 0x06018426 RID: 99366 RVA: 0x005B3E34 File Offset: 0x005B2034
			// (set) Token: 0x06018427 RID: 99367 RVA: 0x000CC80D File Offset: 0x000CAA0D
			public unsafe static Func<BinaryReader, AccessDoor.State> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, AccessDoor.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C39 RID: 31801
			// (get) Token: 0x06018428 RID: 99368 RVA: 0x005B3E5C File Offset: 0x005B205C
			// (set) Token: 0x06018429 RID: 99369 RVA: 0x000CC81F File Offset: 0x000CAA1F
			public unsafe static Func<BinaryReader, int> __9__9_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__9_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__9_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C3A RID: 31802
			// (get) Token: 0x0601842A RID: 99370 RVA: 0x005B3E84 File Offset: 0x005B2084
			// (set) Token: 0x0601842B RID: 99371 RVA: 0x000CC831 File Offset: 0x000CAA31
			public unsafe static Func<BinaryReader, int> __9__9_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__9_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__9_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C3B RID: 31803
			// (get) Token: 0x0601842C RID: 99372 RVA: 0x005B3EAC File Offset: 0x005B20AC
			// (set) Token: 0x0601842D RID: 99373 RVA: 0x000CC843 File Offset: 0x000CAA43
			public unsafe static Func<BinaryReader, string> __9__9_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__9_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__9_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C3C RID: 31804
			// (get) Token: 0x0601842E RID: 99374 RVA: 0x005B3ED4 File Offset: 0x005B20D4
			// (set) Token: 0x0601842F RID: 99375 RVA: 0x000CC855 File Offset: 0x000CAA55
			public unsafe static Func<BinaryReader, double> __9__9_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__9_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__9_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C3D RID: 31805
			// (get) Token: 0x06018430 RID: 99376 RVA: 0x005B3EFC File Offset: 0x005B20FC
			// (set) Token: 0x06018431 RID: 99377 RVA: 0x000CC867 File Offset: 0x000CAA67
			public unsafe static Action<BinaryWriter, string> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C3E RID: 31806
			// (get) Token: 0x06018432 RID: 99378 RVA: 0x005B3F24 File Offset: 0x005B2124
			// (set) Token: 0x06018433 RID: 99379 RVA: 0x000CC879 File Offset: 0x000CAA79
			public unsafe static Action<BinaryWriter, AccessDoor.State> __9__10_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__10_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, AccessDoor.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__10_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C3F RID: 31807
			// (get) Token: 0x06018434 RID: 99380 RVA: 0x005B3F4C File Offset: 0x005B214C
			// (set) Token: 0x06018435 RID: 99381 RVA: 0x000CC88B File Offset: 0x000CAA8B
			public unsafe static Action<BinaryWriter, int> __9__10_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__10_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__10_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C40 RID: 31808
			// (get) Token: 0x06018436 RID: 99382 RVA: 0x005B3F74 File Offset: 0x005B2174
			// (set) Token: 0x06018437 RID: 99383 RVA: 0x000CC89D File Offset: 0x000CAA9D
			public unsafe static Action<BinaryWriter, int> __9__10_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__10_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__10_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C41 RID: 31809
			// (get) Token: 0x06018438 RID: 99384 RVA: 0x005B3F9C File Offset: 0x005B219C
			// (set) Token: 0x06018439 RID: 99385 RVA: 0x000CC8AF File Offset: 0x000CAAAF
			public unsafe static Action<BinaryWriter, string> __9__10_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__10_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__10_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C42 RID: 31810
			// (get) Token: 0x0601843A RID: 99386 RVA: 0x005B3FC4 File Offset: 0x005B21C4
			// (set) Token: 0x0601843B RID: 99387 RVA: 0x000CC8C1 File Offset: 0x000CAAC1
			public unsafe static Action<BinaryWriter, double> __9__10_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__10_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__10_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C43 RID: 31811
			// (get) Token: 0x0601843C RID: 99388 RVA: 0x005B3FEC File Offset: 0x005B21EC
			// (set) Token: 0x0601843D RID: 99389 RVA: 0x000CC8D3 File Offset: 0x000CAAD3
			public unsafe static Action<LandPlotV01, LandPlotV01, string> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<LandPlotV01, LandPlotV01, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C44 RID: 31812
			// (get) Token: 0x0601843E RID: 99390 RVA: 0x005B4014 File Offset: 0x005B2214
			// (set) Token: 0x0601843F RID: 99391 RVA: 0x000CC8E5 File Offset: 0x000CAAE5
			public unsafe static Action<AccessDoor.State, AccessDoor.State> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<AccessDoor.State, AccessDoor.State>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C45 RID: 31813
			// (get) Token: 0x06018440 RID: 99392 RVA: 0x005B403C File Offset: 0x005B223C
			// (set) Token: 0x06018441 RID: 99393 RVA: 0x000CC8F7 File Offset: 0x000CAAF7
			public unsafe static Action<int, int> __9__12_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__12_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__12_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C46 RID: 31814
			// (get) Token: 0x06018442 RID: 99394 RVA: 0x005B4064 File Offset: 0x005B2264
			// (set) Token: 0x06018443 RID: 99395 RVA: 0x000CC909 File Offset: 0x000CAB09
			public unsafe static Action<double, double> __9__12_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchV01.__c.NativeFieldInfoPtr___9__12_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchV01.__c.NativeFieldInfoPtr___9__12_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FAF9 RID: 64249
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FAFA RID: 64250
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x0400FAFB RID: 64251
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x0400FAFC RID: 64252
			private static readonly IntPtr NativeFieldInfoPtr___9__9_2;

			// Token: 0x0400FAFD RID: 64253
			private static readonly IntPtr NativeFieldInfoPtr___9__9_3;

			// Token: 0x0400FAFE RID: 64254
			private static readonly IntPtr NativeFieldInfoPtr___9__9_4;

			// Token: 0x0400FAFF RID: 64255
			private static readonly IntPtr NativeFieldInfoPtr___9__9_5;

			// Token: 0x0400FB00 RID: 64256
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400FB01 RID: 64257
			private static readonly IntPtr NativeFieldInfoPtr___9__10_1;

			// Token: 0x0400FB02 RID: 64258
			private static readonly IntPtr NativeFieldInfoPtr___9__10_2;

			// Token: 0x0400FB03 RID: 64259
			private static readonly IntPtr NativeFieldInfoPtr___9__10_3;

			// Token: 0x0400FB04 RID: 64260
			private static readonly IntPtr NativeFieldInfoPtr___9__10_4;

			// Token: 0x0400FB05 RID: 64261
			private static readonly IntPtr NativeFieldInfoPtr___9__10_5;

			// Token: 0x0400FB06 RID: 64262
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400FB07 RID: 64263
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x0400FB08 RID: 64264
			private static readonly IntPtr NativeFieldInfoPtr___9__12_2;

			// Token: 0x0400FB09 RID: 64265
			private static readonly IntPtr NativeFieldInfoPtr___9__12_3;

			// Token: 0x0400FB0A RID: 64266
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB0B RID: 64267
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_0_Internal_String_BinaryReader_0;

			// Token: 0x0400FB0C RID: 64268
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_1_Internal_State_BinaryReader_0;

			// Token: 0x0400FB0D RID: 64269
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FB0E RID: 64270
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_3_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FB0F RID: 64271
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_4_Internal_String_BinaryReader_0;

			// Token: 0x0400FB10 RID: 64272
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_5_Internal_Double_BinaryReader_0;

			// Token: 0x0400FB11 RID: 64273
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_0_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FB12 RID: 64274
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_1_Internal_Void_BinaryWriter_State_0;

			// Token: 0x0400FB13 RID: 64275
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_2_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FB14 RID: 64276
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_3_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FB15 RID: 64277
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_4_Internal_Void_BinaryWriter_String_0;

			// Token: 0x0400FB16 RID: 64278
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_5_Internal_Void_BinaryWriter_Double_0;

			// Token: 0x0400FB17 RID: 64279
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__12_0_Internal_Void_LandPlotV01_LandPlotV01_String_0;

			// Token: 0x0400FB18 RID: 64280
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__12_1_Internal_Void_State_State_0;

			// Token: 0x0400FB19 RID: 64281
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__12_2_Internal_Void_Int32_Int32_0;

			// Token: 0x0400FB1A RID: 64282
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__12_3_Internal_Void_Double_Double_0;
		}
	}
}
