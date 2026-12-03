using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AF0 RID: 2800
	public class UnstableDrainDataV01 : PersistedDataSet
	{
		// Token: 0x0600E63B RID: 58939 RVA: 0x003C5734 File Offset: 0x003C3934
		// Note: this type is marked as 'beforefieldinit'.
		static UnstableDrainDataV01()
		{
			Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "UnstableDrainDataV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr);
			UnstableDrainDataV01.NativeFieldInfoPtr_DRAIN_STATE_STRINGS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, "DRAIN_STATE_STRINGS");
			UnstableDrainDataV01.NativeFieldInfoPtr_DropQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, "DropQueue");
			UnstableDrainDataV01.NativeFieldInfoPtr_CurrState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, "CurrState");
			UnstableDrainDataV01.NativeFieldInfoPtr_HighPrioDropCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, "HighPrioDropCount");
			UnstableDrainDataV01.NativeFieldInfoPtr_LowPrioDropCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, "LowPrioDropCount");
			UnstableDrainDataV01.NativeFieldInfoPtr_DrainStartTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, "DrainStartTime");
			UnstableDrainDataV01.NativeFieldInfoPtr_NextDropTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, "NextDropTime");
			UnstableDrainDataV01.NativeFieldInfoPtr_SnoozeEndTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, "SnoozeEndTime");
			UnstableDrainDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, 100690978);
			UnstableDrainDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, 100690979);
			UnstableDrainDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, 100690980);
			UnstableDrainDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, 100690981);
			UnstableDrainDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_UnstableDrainDataV01_UnstableDrainDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, 100690982);
			UnstableDrainDataV01.NativeMethodInfoPtr_GetSample_Public_Static_UnstableDrainDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, 100690983);
			UnstableDrainDataV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, 100690984);
		}

		// Token: 0x170049BA RID: 18874
		// (get) Token: 0x0600E63C RID: 58940 RVA: 0x003C5890 File Offset: 0x003C3A90
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288340, XrefRangeEnd = 288342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnstableDrainDataV01.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170049BB RID: 18875
		// (get) Token: 0x0600E63D RID: 58941 RVA: 0x003C58D4 File Offset: 0x003C3AD4
		public unsafe override uint Version
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 40481, RefRangeEnd = 40483, XrefRangeStart = 40481, XrefRangeEnd = 40483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnstableDrainDataV01.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E63E RID: 58942 RVA: 0x003C591C File Offset: 0x003C3B1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288342, XrefRangeEnd = 288380, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnstableDrainDataV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E63F RID: 58943 RVA: 0x003C596C File Offset: 0x003C3B6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288380, XrefRangeEnd = 288434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnstableDrainDataV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E640 RID: 58944 RVA: 0x003C59BC File Offset: 0x003C3BBC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 288440, RefRangeEnd = 288448, XrefRangeStart = 288434, XrefRangeEnd = 288440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(UnstableDrainDataV01 expected, UnstableDrainDataV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainDataV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_UnstableDrainDataV01_UnstableDrainDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E641 RID: 58945 RVA: 0x003C5A04 File Offset: 0x003C3C04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288448, XrefRangeEnd = 288459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnstableDrainDataV01 GetSample()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainDataV01.NativeMethodInfoPtr_GetSample_Public_Static_UnstableDrainDataV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnstableDrainDataV01>(intPtr3) : null;
		}

		// Token: 0x0600E642 RID: 58946 RVA: 0x003C5A38 File Offset: 0x003C3C38
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 288467, RefRangeEnd = 288486, XrefRangeStart = 288459, XrefRangeEnd = 288467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnstableDrainDataV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainDataV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E643 RID: 58947 RVA: 0x0007BB6E File Offset: 0x00079D6E
		public UnstableDrainDataV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170049B2 RID: 18866
		// (get) Token: 0x0600E644 RID: 58948 RVA: 0x003C5A74 File Offset: 0x003C3C74
		// (set) Token: 0x0600E645 RID: 58949 RVA: 0x0007BB77 File Offset: 0x00079D77
		public unsafe static Dictionary<UnstableAmmoDrainController.DrainState, string> DRAIN_STATE_STRINGS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UnstableDrainDataV01.NativeFieldInfoPtr_DRAIN_STATE_STRINGS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<UnstableAmmoDrainController.DrainState, string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UnstableDrainDataV01.NativeFieldInfoPtr_DRAIN_STATE_STRINGS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049B3 RID: 18867
		// (get) Token: 0x0600E646 RID: 58950 RVA: 0x003C5A9C File Offset: 0x003C3C9C
		// (set) Token: 0x0600E647 RID: 58951 RVA: 0x0007BB89 File Offset: 0x00079D89
		public unsafe List<int> DropQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_DropQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_DropQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170049B4 RID: 18868
		// (get) Token: 0x0600E648 RID: 58952 RVA: 0x003C5ACC File Offset: 0x003C3CCC
		// (set) Token: 0x0600E649 RID: 58953 RVA: 0x0007BBA8 File Offset: 0x00079DA8
		public unsafe UnstableAmmoDrainController.DrainState CurrState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_CurrState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_CurrState)) = value;
			}
		}

		// Token: 0x170049B5 RID: 18869
		// (get) Token: 0x0600E64A RID: 58954 RVA: 0x003C5AF4 File Offset: 0x003C3CF4
		// (set) Token: 0x0600E64B RID: 58955 RVA: 0x0007BBC3 File Offset: 0x00079DC3
		public unsafe int HighPrioDropCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_HighPrioDropCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_HighPrioDropCount)) = value;
			}
		}

		// Token: 0x170049B6 RID: 18870
		// (get) Token: 0x0600E64C RID: 58956 RVA: 0x003C5B1C File Offset: 0x003C3D1C
		// (set) Token: 0x0600E64D RID: 58957 RVA: 0x0007BBDE File Offset: 0x00079DDE
		public unsafe int LowPrioDropCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_LowPrioDropCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_LowPrioDropCount)) = value;
			}
		}

		// Token: 0x170049B7 RID: 18871
		// (get) Token: 0x0600E64E RID: 58958 RVA: 0x003C5B44 File Offset: 0x003C3D44
		// (set) Token: 0x0600E64F RID: 58959 RVA: 0x0007BBF9 File Offset: 0x00079DF9
		public unsafe double DrainStartTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_DrainStartTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_DrainStartTime)) = value;
			}
		}

		// Token: 0x170049B8 RID: 18872
		// (get) Token: 0x0600E650 RID: 58960 RVA: 0x003C5B6C File Offset: 0x003C3D6C
		// (set) Token: 0x0600E651 RID: 58961 RVA: 0x0007BC14 File Offset: 0x00079E14
		public unsafe double NextDropTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_NextDropTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_NextDropTime)) = value;
			}
		}

		// Token: 0x170049B9 RID: 18873
		// (get) Token: 0x0600E652 RID: 58962 RVA: 0x003C5B94 File Offset: 0x003C3D94
		// (set) Token: 0x0600E653 RID: 58963 RVA: 0x0007BC2F File Offset: 0x00079E2F
		public unsafe double SnoozeEndTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_SnoozeEndTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.NativeFieldInfoPtr_SnoozeEndTime)) = value;
			}
		}

		// Token: 0x0400959A RID: 38298
		private static readonly IntPtr NativeFieldInfoPtr_DRAIN_STATE_STRINGS;

		// Token: 0x0400959B RID: 38299
		private static readonly IntPtr NativeFieldInfoPtr_DropQueue;

		// Token: 0x0400959C RID: 38300
		private static readonly IntPtr NativeFieldInfoPtr_CurrState;

		// Token: 0x0400959D RID: 38301
		private static readonly IntPtr NativeFieldInfoPtr_HighPrioDropCount;

		// Token: 0x0400959E RID: 38302
		private static readonly IntPtr NativeFieldInfoPtr_LowPrioDropCount;

		// Token: 0x0400959F RID: 38303
		private static readonly IntPtr NativeFieldInfoPtr_DrainStartTime;

		// Token: 0x040095A0 RID: 38304
		private static readonly IntPtr NativeFieldInfoPtr_NextDropTime;

		// Token: 0x040095A1 RID: 38305
		private static readonly IntPtr NativeFieldInfoPtr_SnoozeEndTime;

		// Token: 0x040095A2 RID: 38306
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x040095A3 RID: 38307
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x040095A4 RID: 38308
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x040095A5 RID: 38309
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x040095A6 RID: 38310
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_UnstableDrainDataV01_UnstableDrainDataV01_0;

		// Token: 0x040095A7 RID: 38311
		private static readonly IntPtr NativeMethodInfoPtr_GetSample_Public_Static_UnstableDrainDataV01_0;

		// Token: 0x040095A8 RID: 38312
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016FD RID: 5885
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.UnstableDrainDataV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601851B RID: 99611 RVA: 0x005B6908 File Offset: 0x005B4B08
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<UnstableDrainDataV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnstableDrainDataV01.__c>.NativeClassPtr);
				UnstableDrainDataV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01.__c>.NativeClassPtr, "<>9");
				UnstableDrainDataV01.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01.__c>.NativeClassPtr, "<>9__12_0");
				UnstableDrainDataV01.__c.NativeFieldInfoPtr___9__13_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01.__c>.NativeClassPtr, "<>9__13_0");
				UnstableDrainDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01.__c>.NativeClassPtr, 100690987);
				UnstableDrainDataV01.__c.NativeMethodInfoPtr__LoadData_b__12_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01.__c>.NativeClassPtr, 100690988);
				UnstableDrainDataV01.__c.NativeMethodInfoPtr__WriteData_b__13_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01.__c>.NativeClassPtr, 100690989);
			}

			// Token: 0x0601851C RID: 99612 RVA: 0x005B69AC File Offset: 0x005B4BAC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnstableDrainDataV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainDataV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601851D RID: 99613 RVA: 0x005B69E8 File Offset: 0x005B4BE8
			[CallerCount(0)]
			public unsafe int _LoadData_b__12_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainDataV01.__c.NativeMethodInfoPtr__LoadData_b__12_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601851E RID: 99614 RVA: 0x005B6A34 File Offset: 0x005B4C34
			[CallerCount(0)]
			public unsafe int _WriteData_b__13_0(int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainDataV01.__c.NativeMethodInfoPtr__WriteData_b__13_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601851F RID: 99615 RVA: 0x000CCE58 File Offset: 0x000CB058
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C86 RID: 31878
			// (get) Token: 0x06018520 RID: 99616 RVA: 0x005B6A80 File Offset: 0x005B4C80
			// (set) Token: 0x06018521 RID: 99617 RVA: 0x000CCE61 File Offset: 0x000CB061
			public unsafe static UnstableDrainDataV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UnstableDrainDataV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnstableDrainDataV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UnstableDrainDataV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C87 RID: 31879
			// (get) Token: 0x06018522 RID: 99618 RVA: 0x005B6AA8 File Offset: 0x005B4CA8
			// (set) Token: 0x06018523 RID: 99619 RVA: 0x000CCE73 File Offset: 0x000CB073
			public unsafe static Func<int, int> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UnstableDrainDataV01.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UnstableDrainDataV01.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C88 RID: 31880
			// (get) Token: 0x06018524 RID: 99620 RVA: 0x005B6AD0 File Offset: 0x005B4CD0
			// (set) Token: 0x06018525 RID: 99621 RVA: 0x000CCE85 File Offset: 0x000CB085
			public unsafe static Func<int, int> __9__13_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(UnstableDrainDataV01.__c.NativeFieldInfoPtr___9__13_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(UnstableDrainDataV01.__c.NativeFieldInfoPtr___9__13_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FB98 RID: 64408
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FB99 RID: 64409
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400FB9A RID: 64410
			private static readonly IntPtr NativeFieldInfoPtr___9__13_0;

			// Token: 0x0400FB9B RID: 64411
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FB9C RID: 64412
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__12_0_Internal_Int32_Int32_0;

			// Token: 0x0400FB9D RID: 64413
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__13_0_Internal_Int32_Int32_0;
		}

		// Token: 0x020016FE RID: 5886
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.UnstableDrainDataV01+<>c__DisplayClass12_0")]
		public sealed class __c__DisplayClass12_0 : Object
		{
			// Token: 0x06018526 RID: 99622 RVA: 0x005B6AF8 File Offset: 0x005B4CF8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass12_0()
			{
				Il2CppClassPointerStore<UnstableDrainDataV01.__c__DisplayClass12_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UnstableDrainDataV01>.NativeClassPtr, "<>c__DisplayClass12_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnstableDrainDataV01.__c__DisplayClass12_0>.NativeClassPtr);
				UnstableDrainDataV01.__c__DisplayClass12_0.NativeFieldInfoPtr_currStateStr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnstableDrainDataV01.__c__DisplayClass12_0>.NativeClassPtr, "currStateStr");
				UnstableDrainDataV01.__c__DisplayClass12_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01.__c__DisplayClass12_0>.NativeClassPtr, 100690990);
				UnstableDrainDataV01.__c__DisplayClass12_0.NativeMethodInfoPtr__LoadData_b__1_Internal_Boolean_KeyValuePair_2_DrainState_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnstableDrainDataV01.__c__DisplayClass12_0>.NativeClassPtr, 100690991);
			}

			// Token: 0x06018527 RID: 99623 RVA: 0x005B6B60 File Offset: 0x005B4D60
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass12_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnstableDrainDataV01.__c__DisplayClass12_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainDataV01.__c__DisplayClass12_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018528 RID: 99624 RVA: 0x005B6B9C File Offset: 0x005B4D9C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 288338, XrefRangeEnd = 288340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _LoadData_b__1(KeyValuePair<UnstableAmmoDrainController.DrainState, string> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(pair));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnstableDrainDataV01.__c__DisplayClass12_0.NativeMethodInfoPtr__LoadData_b__1_Internal_Boolean_KeyValuePair_2_DrainState_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06018529 RID: 99625 RVA: 0x000CCE97 File Offset: 0x000CB097
			public __c__DisplayClass12_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C89 RID: 31881
			// (get) Token: 0x0601852A RID: 99626 RVA: 0x005B6BF0 File Offset: 0x005B4DF0
			// (set) Token: 0x0601852B RID: 99627 RVA: 0x000CCEA0 File Offset: 0x000CB0A0
			public unsafe string currStateStr
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.__c__DisplayClass12_0.NativeFieldInfoPtr_currStateStr);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnstableDrainDataV01.__c__DisplayClass12_0.NativeFieldInfoPtr_currStateStr), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400FB9E RID: 64414
			private static readonly IntPtr NativeFieldInfoPtr_currStateStr;

			// Token: 0x0400FB9F RID: 64415
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FBA0 RID: 64416
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__1_Internal_Boolean_KeyValuePair_2_DrainState_String_0;
		}
	}
}
