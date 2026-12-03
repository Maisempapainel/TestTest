using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000A79 RID: 2681
	public class DecoSpawnerV01 : PersistedDataSet
	{
		// Token: 0x0600DA2A RID: 55850 RVA: 0x0039F528 File Offset: 0x0039D728
		// Note: this type is marked as 'beforefieldinit'.
		static DecoSpawnerV01()
		{
			Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "DecoSpawnerV01");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr);
			DecoSpawnerV01.NativeFieldInfoPtr_NextDecoSpawnTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, "NextDecoSpawnTime");
			DecoSpawnerV01.NativeFieldInfoPtr_CurrDecoSpawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, "CurrDecoSpawned");
			DecoSpawnerV01.NativeFieldInfoPtr_CurrDecoExpireTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, "CurrDecoExpireTime");
			DecoSpawnerV01.NativeFieldInfoPtr_DecosSpawnedThisRound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, "DecosSpawnedThisRound");
			DecoSpawnerV01.NativeFieldInfoPtr_IsFirstTimeSpawning = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, "IsFirstTimeSpawning");
			DecoSpawnerV01.NativeMethodInfoPtr_Load_Public_Static_DecoSpawnerV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, 100689526);
			DecoSpawnerV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, 100689527);
			DecoSpawnerV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, 100689528);
			DecoSpawnerV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DecoSpawnerV01_DecoSpawnerV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, 100689529);
			DecoSpawnerV01.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, 100689530);
		}

		// Token: 0x0600DA2B RID: 55851 RVA: 0x0039F620 File Offset: 0x0039D820
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 262526, RefRangeEnd = 262529, XrefRangeStart = 262514, XrefRangeEnd = 262526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DecoSpawnerV01 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerV01.NativeMethodInfoPtr_Load_Public_Static_DecoSpawnerV01_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DecoSpawnerV01>(intPtr3) : null;
		}

		// Token: 0x0600DA2C RID: 55852 RVA: 0x0039F664 File Offset: 0x0039D864
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262529, XrefRangeEnd = 262548, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecoSpawnerV01.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA2D RID: 55853 RVA: 0x0039F6B4 File Offset: 0x0039D8B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 262548, XrefRangeEnd = 262567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DecoSpawnerV01.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA2E RID: 55854 RVA: 0x0039F704 File Offset: 0x0039D904
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 262580, RefRangeEnd = 262583, XrefRangeStart = 262567, XrefRangeEnd = 262580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(DecoSpawnerV01 expected, DecoSpawnerV01 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerV01.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DecoSpawnerV01_DecoSpawnerV01_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA2F RID: 55855 RVA: 0x0039F74C File Offset: 0x0039D94C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 262591, RefRangeEnd = 262601, XrefRangeStart = 262583, XrefRangeEnd = 262591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DecoSpawnerV01() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerV01.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DA30 RID: 55856 RVA: 0x000747ED File Offset: 0x000729ED
		public DecoSpawnerV01(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004524 RID: 17700
		// (get) Token: 0x0600DA31 RID: 55857 RVA: 0x0039F788 File Offset: 0x0039D988
		// (set) Token: 0x0600DA32 RID: 55858 RVA: 0x000747F6 File Offset: 0x000729F6
		public unsafe double NextDecoSpawnTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerV01.NativeFieldInfoPtr_NextDecoSpawnTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerV01.NativeFieldInfoPtr_NextDecoSpawnTime)) = value;
			}
		}

		// Token: 0x17004525 RID: 17701
		// (get) Token: 0x0600DA33 RID: 55859 RVA: 0x0039F7B0 File Offset: 0x0039D9B0
		// (set) Token: 0x0600DA34 RID: 55860 RVA: 0x00074811 File Offset: 0x00072A11
		public unsafe int CurrDecoSpawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerV01.NativeFieldInfoPtr_CurrDecoSpawned);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerV01.NativeFieldInfoPtr_CurrDecoSpawned)) = value;
			}
		}

		// Token: 0x17004526 RID: 17702
		// (get) Token: 0x0600DA35 RID: 55861 RVA: 0x0039F7D8 File Offset: 0x0039D9D8
		// (set) Token: 0x0600DA36 RID: 55862 RVA: 0x0007482C File Offset: 0x00072A2C
		public unsafe double CurrDecoExpireTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerV01.NativeFieldInfoPtr_CurrDecoExpireTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerV01.NativeFieldInfoPtr_CurrDecoExpireTime)) = value;
			}
		}

		// Token: 0x17004527 RID: 17703
		// (get) Token: 0x0600DA37 RID: 55863 RVA: 0x0039F800 File Offset: 0x0039DA00
		// (set) Token: 0x0600DA38 RID: 55864 RVA: 0x00074847 File Offset: 0x00072A47
		public unsafe List<int> DecosSpawnedThisRound
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerV01.NativeFieldInfoPtr_DecosSpawnedThisRound);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerV01.NativeFieldInfoPtr_DecosSpawnedThisRound), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004528 RID: 17704
		// (get) Token: 0x0600DA39 RID: 55865 RVA: 0x0039F830 File Offset: 0x0039DA30
		// (set) Token: 0x0600DA3A RID: 55866 RVA: 0x00074866 File Offset: 0x00072A66
		public unsafe bool IsFirstTimeSpawning
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerV01.NativeFieldInfoPtr_IsFirstTimeSpawning);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DecoSpawnerV01.NativeFieldInfoPtr_IsFirstTimeSpawning)) = value;
			}
		}

		// Token: 0x04008E2E RID: 36398
		private static readonly IntPtr NativeFieldInfoPtr_NextDecoSpawnTime;

		// Token: 0x04008E2F RID: 36399
		private static readonly IntPtr NativeFieldInfoPtr_CurrDecoSpawned;

		// Token: 0x04008E30 RID: 36400
		private static readonly IntPtr NativeFieldInfoPtr_CurrDecoExpireTime;

		// Token: 0x04008E31 RID: 36401
		private static readonly IntPtr NativeFieldInfoPtr_DecosSpawnedThisRound;

		// Token: 0x04008E32 RID: 36402
		private static readonly IntPtr NativeFieldInfoPtr_IsFirstTimeSpawning;

		// Token: 0x04008E33 RID: 36403
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_DecoSpawnerV01_BinaryReader_0;

		// Token: 0x04008E34 RID: 36404
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04008E35 RID: 36405
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04008E36 RID: 36406
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_DecoSpawnerV01_DecoSpawnerV01_0;

		// Token: 0x04008E37 RID: 36407
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001687 RID: 5767
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.DecoSpawnerV01+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06017F0A RID: 98058 RVA: 0x005A38E0 File Offset: 0x005A1AE0
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DecoSpawnerV01.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DecoSpawnerV01>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DecoSpawnerV01.__c>.NativeClassPtr);
				DecoSpawnerV01.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerV01.__c>.NativeClassPtr, "<>9");
				DecoSpawnerV01.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerV01.__c>.NativeClassPtr, "<>9__6_0");
				DecoSpawnerV01.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DecoSpawnerV01.__c>.NativeClassPtr, "<>9__7_0");
				DecoSpawnerV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerV01.__c>.NativeClassPtr, 100689532);
				DecoSpawnerV01.__c.NativeMethodInfoPtr__LoadData_b__6_0_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerV01.__c>.NativeClassPtr, 100689533);
				DecoSpawnerV01.__c.NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DecoSpawnerV01.__c>.NativeClassPtr, 100689534);
			}

			// Token: 0x06017F0B RID: 98059 RVA: 0x005A3984 File Offset: 0x005A1B84
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DecoSpawnerV01.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerV01.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06017F0C RID: 98060 RVA: 0x005A39C0 File Offset: 0x005A1BC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__6_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerV01.__c.NativeMethodInfoPtr__LoadData_b__6_0_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017F0D RID: 98061 RVA: 0x005A3A10 File Offset: 0x005A1C10
			[CallerCount(0)]
			public unsafe int _WriteData_b__7_0(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DecoSpawnerV01.__c.NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06017F0E RID: 98062 RVA: 0x000CA882 File Offset: 0x000C8A82
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007ACB RID: 31435
			// (get) Token: 0x06017F0F RID: 98063 RVA: 0x005A3A5C File Offset: 0x005A1C5C
			// (set) Token: 0x06017F10 RID: 98064 RVA: 0x000CA88B File Offset: 0x000C8A8B
			public unsafe static DecoSpawnerV01.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecoSpawnerV01.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DecoSpawnerV01.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecoSpawnerV01.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ACC RID: 31436
			// (get) Token: 0x06017F11 RID: 98065 RVA: 0x005A3A84 File Offset: 0x005A1C84
			// (set) Token: 0x06017F12 RID: 98066 RVA: 0x000CA89D File Offset: 0x000C8A9D
			public unsafe static Func<BinaryReader, int> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecoSpawnerV01.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecoSpawnerV01.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007ACD RID: 31437
			// (get) Token: 0x06017F13 RID: 98067 RVA: 0x005A3AAC File Offset: 0x005A1CAC
			// (set) Token: 0x06017F14 RID: 98068 RVA: 0x000CA8AF File Offset: 0x000C8AAF
			public unsafe static Func<int, int> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DecoSpawnerV01.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DecoSpawnerV01.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F7DD RID: 63453
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F7DE RID: 63454
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x0400F7DF RID: 63455
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x0400F7E0 RID: 63456
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F7E1 RID: 63457
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__6_0_Internal_Int32_BinaryReader_0;

			// Token: 0x0400F7E2 RID: 63458
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__7_0_Internal_Int32_Int32_0;
		}
	}
}
