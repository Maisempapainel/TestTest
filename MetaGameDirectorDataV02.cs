using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AA3 RID: 2723
	public class MetaGameDirectorDataV02 : VersionedPersistedDataSet<MetaGameDirectorDataV01>
	{
		// Token: 0x0600DEC3 RID: 57027 RVA: 0x003ADBEC File Offset: 0x003ABDEC
		// Note: this type is marked as 'beforefieldinit'.
		static MetaGameDirectorDataV02()
		{
			Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "MetaGameDirectorDataV02");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr);
			MetaGameDirectorDataV02.NativeFieldInfoPtr_FirstTimeLoaded = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, "FirstTimeLoaded");
			MetaGameDirectorDataV02.NativeFieldInfoPtr_ProgressPerAchievement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, "ProgressPerAchievement");
			MetaGameDirectorDataV02.NativeFieldInfoPtr_MainQuestStatus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, "MainQuestStatus");
			MetaGameDirectorDataV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, 100689955);
			MetaGameDirectorDataV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, 100689956);
			MetaGameDirectorDataV02.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, 100689957);
			MetaGameDirectorDataV02.NativeMethodInfoPtr__ctor_Public_Void_MetaGameDirectorDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, 100689958);
			MetaGameDirectorDataV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, 100689959);
			MetaGameDirectorDataV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, 100689960);
			MetaGameDirectorDataV02.NativeMethodInfoPtr_Load_Public_Static_MetaGameDirectorDataV02_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, 100689961);
			MetaGameDirectorDataV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_MetaGameDirectorDataV02_MetaGameDirectorDataV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, 100689962);
			MetaGameDirectorDataV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_MetaGameDirectorDataV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, 100689963);
		}

		// Token: 0x170046ED RID: 18157
		// (get) Token: 0x0600DEC4 RID: 57028 RVA: 0x003ADD0C File Offset: 0x003ABF0C
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269509, XrefRangeEnd = 269511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaGameDirectorDataV02.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170046EE RID: 18158
		// (get) Token: 0x0600DEC5 RID: 57029 RVA: 0x003ADD50 File Offset: 0x003ABF50
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaGameDirectorDataV02.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600DEC6 RID: 57030 RVA: 0x003ADD98 File Offset: 0x003ABF98
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 269521, RefRangeEnd = 269528, XrefRangeStart = 269511, XrefRangeEnd = 269521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetaGameDirectorDataV02() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV02.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEC7 RID: 57031 RVA: 0x003ADDD4 File Offset: 0x003ABFD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269528, XrefRangeEnd = 269538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MetaGameDirectorDataV02(MetaGameDirectorDataV01 legacyData) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV02.NativeMethodInfoPtr__ctor_Public_Void_MetaGameDirectorDataV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEC8 RID: 57032 RVA: 0x003ADE20 File Offset: 0x003AC020
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269538, XrefRangeEnd = 269557, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaGameDirectorDataV02.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DEC9 RID: 57033 RVA: 0x003ADE70 File Offset: 0x003AC070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269557, XrefRangeEnd = 269576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaGameDirectorDataV02.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DECA RID: 57034 RVA: 0x003ADEC0 File Offset: 0x003AC0C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 269580, RefRangeEnd = 269582, XrefRangeStart = 269576, XrefRangeEnd = 269580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MetaGameDirectorDataV02 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV02.NativeMethodInfoPtr_Load_Public_Static_MetaGameDirectorDataV02_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<MetaGameDirectorDataV02>(intPtr3) : null;
		}

		// Token: 0x0600DECB RID: 57035 RVA: 0x003ADF04 File Offset: 0x003AC104
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 269583, RefRangeEnd = 269585, XrefRangeStart = 269582, XrefRangeEnd = 269583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(MetaGameDirectorDataV02 expected, MetaGameDirectorDataV02 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV02.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_MetaGameDirectorDataV02_MetaGameDirectorDataV02_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DECC RID: 57036 RVA: 0x003ADF4C File Offset: 0x003AC14C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 269585, XrefRangeEnd = 269586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(MetaGameDirectorDataV01 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MetaGameDirectorDataV02.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_MetaGameDirectorDataV01_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600DECD RID: 57037 RVA: 0x0007751C File Offset: 0x0007571C
		public MetaGameDirectorDataV02(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170046EA RID: 18154
		// (get) Token: 0x0600DECE RID: 57038 RVA: 0x003ADF9C File Offset: 0x003AC19C
		// (set) Token: 0x0600DECF RID: 57039 RVA: 0x00077525 File Offset: 0x00075725
		public unsafe bool FirstTimeLoaded
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorDataV02.NativeFieldInfoPtr_FirstTimeLoaded);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorDataV02.NativeFieldInfoPtr_FirstTimeLoaded)) = value;
			}
		}

		// Token: 0x170046EB RID: 18155
		// (get) Token: 0x0600DED0 RID: 57040 RVA: 0x003ADFC4 File Offset: 0x003AC1C4
		// (set) Token: 0x0600DED1 RID: 57041 RVA: 0x00077540 File Offset: 0x00075740
		public unsafe List<int> ProgressPerAchievement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorDataV02.NativeFieldInfoPtr_ProgressPerAchievement);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorDataV02.NativeFieldInfoPtr_ProgressPerAchievement), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170046EC RID: 18156
		// (get) Token: 0x0600DED2 RID: 57042 RVA: 0x003ADFF4 File Offset: 0x003AC1F4
		// (set) Token: 0x0600DED3 RID: 57043 RVA: 0x0007755F File Offset: 0x0007575F
		public unsafe MetaGameDirector.MainQuestStatus MainQuestStatus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorDataV02.NativeFieldInfoPtr_MainQuestStatus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MetaGameDirectorDataV02.NativeFieldInfoPtr_MainQuestStatus)) = value;
			}
		}

		// Token: 0x040090FF RID: 37119
		private static readonly IntPtr NativeFieldInfoPtr_FirstTimeLoaded;

		// Token: 0x04009100 RID: 37120
		private static readonly IntPtr NativeFieldInfoPtr_ProgressPerAchievement;

		// Token: 0x04009101 RID: 37121
		private static readonly IntPtr NativeFieldInfoPtr_MainQuestStatus;

		// Token: 0x04009102 RID: 37122
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x04009103 RID: 37123
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x04009104 RID: 37124
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04009105 RID: 37125
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_MetaGameDirectorDataV01_0;

		// Token: 0x04009106 RID: 37126
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009107 RID: 37127
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009108 RID: 37128
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_MetaGameDirectorDataV02_BinaryReader_0;

		// Token: 0x04009109 RID: 37129
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_MetaGameDirectorDataV02_MetaGameDirectorDataV02_0;

		// Token: 0x0400910A RID: 37130
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_MetaGameDirectorDataV01_0;

		// Token: 0x020016A3 RID: 5795
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.MetaGameDirectorDataV02+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x0601801A RID: 98330 RVA: 0x005A6800 File Offset: 0x005A4A00
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<MetaGameDirectorDataV02.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MetaGameDirectorDataV02>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MetaGameDirectorDataV02.__c>.NativeClassPtr);
				MetaGameDirectorDataV02.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV02.__c>.NativeClassPtr, "<>9");
				MetaGameDirectorDataV02.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV02.__c>.NativeClassPtr, "<>9__9_0");
				MetaGameDirectorDataV02.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MetaGameDirectorDataV02.__c>.NativeClassPtr, "<>9__10_0");
				MetaGameDirectorDataV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02.__c>.NativeClassPtr, 100689965);
				MetaGameDirectorDataV02.__c.NativeMethodInfoPtr__LoadData_b__9_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02.__c>.NativeClassPtr, 100689966);
				MetaGameDirectorDataV02.__c.NativeMethodInfoPtr__WriteData_b__10_0_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MetaGameDirectorDataV02.__c>.NativeClassPtr, 100689967);
			}

			// Token: 0x0601801B RID: 98331 RVA: 0x005A68A4 File Offset: 0x005A4AA4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MetaGameDirectorDataV02.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV02.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601801C RID: 98332 RVA: 0x005A68E0 File Offset: 0x005A4AE0
			[CallerCount(0)]
			public unsafe int _LoadData_b__9_0(int x)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref x;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV02.__c.NativeMethodInfoPtr__LoadData_b__9_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601801D RID: 98333 RVA: 0x005A692C File Offset: 0x005A4B2C
			[CallerCount(0)]
			public unsafe int _WriteData_b__10_0(int item)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref item;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MetaGameDirectorDataV02.__c.NativeMethodInfoPtr__WriteData_b__10_0_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601801E RID: 98334 RVA: 0x000CB03E File Offset: 0x000C923E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007B15 RID: 31509
			// (get) Token: 0x0601801F RID: 98335 RVA: 0x005A6978 File Offset: 0x005A4B78
			// (set) Token: 0x06018020 RID: 98336 RVA: 0x000CB047 File Offset: 0x000C9247
			public unsafe static MetaGameDirectorDataV02.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MetaGameDirectorDataV02.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MetaGameDirectorDataV02.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MetaGameDirectorDataV02.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B16 RID: 31510
			// (get) Token: 0x06018021 RID: 98337 RVA: 0x005A69A0 File Offset: 0x005A4BA0
			// (set) Token: 0x06018022 RID: 98338 RVA: 0x000CB059 File Offset: 0x000C9259
			public unsafe static Func<int, int> __9__9_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MetaGameDirectorDataV02.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MetaGameDirectorDataV02.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007B17 RID: 31511
			// (get) Token: 0x06018023 RID: 98339 RVA: 0x005A69C8 File Offset: 0x005A4BC8
			// (set) Token: 0x06018024 RID: 98340 RVA: 0x000CB06B File Offset: 0x000C926B
			public unsafe static Func<int, int> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MetaGameDirectorDataV02.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MetaGameDirectorDataV02.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F886 RID: 63622
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400F887 RID: 63623
			private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

			// Token: 0x0400F888 RID: 63624
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400F889 RID: 63625
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400F88A RID: 63626
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__9_0_Internal_Int32_Int32_0;

			// Token: 0x0400F88B RID: 63627
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__10_0_Internal_Int32_Int32_0;
		}
	}
}
