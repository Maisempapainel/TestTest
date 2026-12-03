using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A82 RID: 2690
	public class EndGameRewardsDataV01 : PersistedDataSet
	{
		// Token: 0x0600DAA9 RID: 55977 RVA: 0x003A11F8 File Offset: 0x0039F3F8
		// Note: this type is marked as 'beforefieldinit'.
		static EndGameRewardsDataV01()
		{
			Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "EndGameRewardsDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr);
			EndGameRewardsDataV01.NativeFieldInfoPtr_RewardProgressList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, "RewardProgressList");
			EndGameRewardsDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, 100689609);
			EndGameRewardsDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, 100689610);
			EndGameRewardsDataV01.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, 100689611);
			EndGameRewardsDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, 100689612);
			EndGameRewardsDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, 100689613);
			EndGameRewardsDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_EndGameRewardsDataV01_EndGameRewardsDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, 100689614);
			EndGameRewardsDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, 100689615);
		}

		// Token: 0x1700454E RID: 17742
		// (get) Token: 0x0600DAAA RID: 55978 RVA: 0x003A12C8 File Offset: 0x0039F4C8
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263333, XrefRangeEnd = 263335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EndGameRewardsDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700454F RID: 17743
		// (get) Token: 0x0600DAAB RID: 55979 RVA: 0x003A130C File Offset: 0x0039F50C
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EndGameRewardsDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DAAC RID: 55980 RVA: 0x003A1354 File Offset: 0x0039F554
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 263337, RefRangeEnd = 263345, XrefRangeStart = 263335, XrefRangeEnd = 263337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataV01.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAAD RID: 55981 RVA: 0x003A1388 File Offset: 0x0039F588
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263345, XrefRangeEnd = 263365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader inReader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(inReader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EndGameRewardsDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAAE RID: 55982 RVA: 0x003A13D8 File Offset: 0x0039F5D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263365, XrefRangeEnd = 263380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), EndGameRewardsDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAAF RID: 55983 RVA: 0x003A1428 File Offset: 0x0039F628
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 263390, RefRangeEnd = 263397, XrefRangeStart = 263380, XrefRangeEnd = 263390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(EndGameRewardsDataV01 first, EndGameRewardsDataV01 second)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_EndGameRewardsDataV01_EndGameRewardsDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAB0 RID: 55984 RVA: 0x003A1470 File Offset: 0x0039F670
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 263405, RefRangeEnd = 263419, XrefRangeStart = 263397, XrefRangeEnd = 263405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EndGameRewardsDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DAB1 RID: 55985 RVA: 0x00074B38 File Offset: 0x00072D38
		public EndGameRewardsDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700454D RID: 17741
		// (get) Token: 0x0600DAB2 RID: 55986 RVA: 0x003A14AC File Offset: 0x0039F6AC
		// (set) Token: 0x0600DAB3 RID: 55987 RVA: 0x00074B41 File Offset: 0x00072D41
		public unsafe List<EndGameRewardsDataV01.RewardProgress> RewardProgressList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataV01.NativeFieldInfoPtr_RewardProgressList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<EndGameRewardsDataV01.RewardProgress>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataV01.NativeFieldInfoPtr_RewardProgressList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008E81 RID: 36481
		private static readonly IntPtr NativeFieldInfoPtr_RewardProgressList;

		// Token: 0x04008E82 RID: 36482
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04008E83 RID: 36483
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04008E84 RID: 36484
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04008E85 RID: 36485
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E86 RID: 36486
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E87 RID: 36487
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_EndGameRewardsDataV01_EndGameRewardsDataV01_0;

		// Token: 0x04008E88 RID: 36488
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200168E RID: 5774
		public class RewardProgress : Object
		{
			// Token: 0x06017F4F RID: 98127 RVA: 0x005A4700 File Offset: 0x005A2900
			// Note: this type is marked as 'beforefieldinit'.
			static RewardProgress()
			{
				Il2CppClassPointerStore<EndGameRewardsDataV01.RewardProgress>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, "RewardProgress");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardsDataV01.RewardProgress>.NativeClassPtr);
				EndGameRewardsDataV01.RewardProgress.NativeFieldInfoPtr_Identifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataV01.RewardProgress>.NativeClassPtr, "Identifier");
				EndGameRewardsDataV01.RewardProgress.NativeFieldInfoPtr_ItemCountByPersistId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataV01.RewardProgress>.NativeClassPtr, "ItemCountByPersistId");
				EndGameRewardsDataV01.RewardProgress.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01.RewardProgress>.NativeClassPtr, 100689616);
				EndGameRewardsDataV01.RewardProgress.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RewardProgress_RewardProgress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01.RewardProgress>.NativeClassPtr, 100689617);
			}

			// Token: 0x06017F50 RID: 98128 RVA: 0x005A477C File Offset: 0x005A297C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 263251, RefRangeEnd = 263252, XrefRangeStart = 263242, XrefRangeEnd = 263251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RewardProgress(string identifier) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataV01.RewardProgress>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(identifier);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataV01.RewardProgress.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F51 RID: 98129 RVA: 0x005A47C8 File Offset: 0x005A29C8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 263297, RefRangeEnd = 263298, XrefRangeStart = 263252, XrefRangeEnd = 263297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void AssertAreEqual(EndGameRewardsDataV01.RewardProgress first, EndGameRewardsDataV01.RewardProgress second)
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(first);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(second);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataV01.RewardProgress.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RewardProgress_RewardProgress_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F52 RID: 98130 RVA: 0x000CAA05 File Offset: 0x000C8C05
			public RewardProgress(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007ADC RID: 31452
			// (get) Token: 0x06017F53 RID: 98131 RVA: 0x005A4810 File Offset: 0x005A2A10
			// (set) Token: 0x06017F54 RID: 98132 RVA: 0x000CAA0E File Offset: 0x000C8C0E
			public unsafe string Identifier
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataV01.RewardProgress.NativeFieldInfoPtr_Identifier);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataV01.RewardProgress.NativeFieldInfoPtr_Identifier), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17007ADD RID: 31453
			// (get) Token: 0x06017F55 RID: 98133 RVA: 0x005A4838 File Offset: 0x005A2A38
			// (set) Token: 0x06017F56 RID: 98134 RVA: 0x000CAA2D File Offset: 0x000C8C2D
			public unsafe Dictionary<int, int> ItemCountByPersistId
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataV01.RewardProgress.NativeFieldInfoPtr_ItemCountByPersistId);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataV01.RewardProgress.NativeFieldInfoPtr_ItemCountByPersistId), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F820 RID: 63520
			private static readonly IntPtr NativeFieldInfoPtr_Identifier;

			// Token: 0x0400F821 RID: 63521
			private static readonly IntPtr NativeFieldInfoPtr_ItemCountByPersistId;

			// Token: 0x0400F822 RID: 63522
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;

			// Token: 0x0400F823 RID: 63523
			private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RewardProgress_RewardProgress_0;
		}

		// Token: 0x0200168F RID: 5775
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.EndGameRewardsDataV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017F57 RID: 98135 RVA: 0x005A4868 File Offset: 0x005A2A68
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<EndGameRewardsDataV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardsDataV01.__c>.NativeClassPtr);
				EndGameRewardsDataV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataV01.__c>.NativeClassPtr, "<>9");
				EndGameRewardsDataV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataV01.__c>.NativeClassPtr, "<>9__7_0");
				EndGameRewardsDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01.__c>.NativeClassPtr, 100689619);
				EndGameRewardsDataV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_RewardProgress_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01.__c>.NativeClassPtr, 100689620);
			}

			// Token: 0x06017F58 RID: 98136 RVA: 0x005A48E4 File Offset: 0x005A2AE4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F59 RID: 98137 RVA: 0x005A4920 File Offset: 0x005A2B20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263298, XrefRangeEnd = 263313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EndGameRewardsDataV01.RewardProgress _LoadData_b__7_0(BinaryReader reader)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataV01.__c.NativeMethodInfoPtr__LoadData_b__7_0_Internal_RewardProgress_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataV01.RewardProgress>(intPtr3) : null;
			}

			// Token: 0x06017F5A RID: 98138 RVA: 0x000CAA4C File Offset: 0x000C8C4C
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007ADE RID: 31454
			// (get) Token: 0x06017F5B RID: 98139 RVA: 0x005A4970 File Offset: 0x005A2B70
			// (set) Token: 0x06017F5C RID: 98140 RVA: 0x000CAA55 File Offset: 0x000C8C55
			public unsafe static EndGameRewardsDataV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EndGameRewardsDataV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<EndGameRewardsDataV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EndGameRewardsDataV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ADF RID: 31455
			// (get) Token: 0x06017F5D RID: 98141 RVA: 0x005A4998 File Offset: 0x005A2B98
			// (set) Token: 0x06017F5E RID: 98142 RVA: 0x000CAA67 File Offset: 0x000C8C67
			public unsafe static Func<BinaryReader, EndGameRewardsDataV01.RewardProgress> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(EndGameRewardsDataV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, EndGameRewardsDataV01.RewardProgress>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(EndGameRewardsDataV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F824 RID: 63524
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F825 RID: 63525
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400F826 RID: 63526
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F827 RID: 63527
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__7_0_Internal_RewardProgress_BinaryReader_0;
		}

		// Token: 0x02001690 RID: 5776
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.EndGameRewardsDataV01+<>c__DisplayClass8_0")]
		public sealed class __c__DisplayClass8_0 : Object
		{
			// Token: 0x06017F5F RID: 98143 RVA: 0x005A49C0 File Offset: 0x005A2BC0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass8_0()
			{
				Il2CppClassPointerStore<EndGameRewardsDataV01.__c__DisplayClass8_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<EndGameRewardsDataV01>.NativeClassPtr, "<>c__DisplayClass8_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EndGameRewardsDataV01.__c__DisplayClass8_0>.NativeClassPtr);
				EndGameRewardsDataV01.__c__DisplayClass8_0.NativeFieldInfoPtr_writer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<EndGameRewardsDataV01.__c__DisplayClass8_0>.NativeClassPtr, "writer");
				EndGameRewardsDataV01.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01.__c__DisplayClass8_0>.NativeClassPtr, 100689621);
				EndGameRewardsDataV01.__c__DisplayClass8_0.NativeMethodInfoPtr__WriteData_b__0_Internal_Void_RewardProgress_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EndGameRewardsDataV01.__c__DisplayClass8_0>.NativeClassPtr, 100689622);
			}

			// Token: 0x06017F60 RID: 98144 RVA: 0x005A4A28 File Offset: 0x005A2C28
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass8_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EndGameRewardsDataV01.__c__DisplayClass8_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataV01.__c__DisplayClass8_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F61 RID: 98145 RVA: 0x005A4A64 File Offset: 0x005A2C64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 263313, XrefRangeEnd = 263333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__0(EndGameRewardsDataV01.RewardProgress entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EndGameRewardsDataV01.__c__DisplayClass8_0.NativeMethodInfoPtr__WriteData_b__0_Internal_Void_RewardProgress_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F62 RID: 98146 RVA: 0x000CAA79 File Offset: 0x000C8C79
			public __c__DisplayClass8_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007AE0 RID: 31456
			// (get) Token: 0x06017F63 RID: 98147 RVA: 0x005A4AA8 File Offset: 0x005A2CA8
			// (set) Token: 0x06017F64 RID: 98148 RVA: 0x000CAA82 File Offset: 0x000C8C82
			public unsafe BinaryWriter writer
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataV01.__c__DisplayClass8_0.NativeFieldInfoPtr_writer);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryWriter>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(EndGameRewardsDataV01.__c__DisplayClass8_0.NativeFieldInfoPtr_writer), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F828 RID: 63528
			private static readonly IntPtr NativeFieldInfoPtr_writer;

			// Token: 0x0400F829 RID: 63529
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F82A RID: 63530
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__0_Internal_Void_RewardProgress_0;
		}
	}
}
