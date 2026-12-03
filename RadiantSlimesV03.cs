using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;

namespace Il2CppMonomiPark.SlimeRancher.Persist
{
	// Token: 0x02000AD2 RID: 2770
	public class RadiantSlimesV03 : VersionedPersistedDataSet<RadiantSlimesV02>
	{
		// Token: 0x0600E46D RID: 58477 RVA: 0x003BED24 File Offset: 0x003BCF24
		// Note: this type is marked as 'beforefieldinit'.
		static RadiantSlimesV03()
		{
			Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Persist", "RadiantSlimesV03");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr);
			RadiantSlimesV03.NativeFieldInfoPtr_LastTimeRadiantCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, "LastTimeRadiantCollected");
			RadiantSlimesV03.NativeFieldInfoPtr_RadiantsCollected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, "RadiantsCollected");
			RadiantSlimesV03.NativeFieldInfoPtr_LostRadiantIdQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, "LostRadiantIdQueue");
			RadiantSlimesV03.NativeFieldInfoPtr_LostRadiantTimeQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, "LostRadiantTimeQueue");
			RadiantSlimesV03.NativeFieldInfoPtr_RadiantShuffleBags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, "RadiantShuffleBags");
			RadiantSlimesV03.NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, "ApplySanctuaryUnlockedRadiantBoost");
			RadiantSlimesV03.NativeFieldInfoPtr_LastTimeLostRadiantRespawned = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, "LastTimeLostRadiantRespawned");
			RadiantSlimesV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, 100690658);
			RadiantSlimesV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, 100690659);
			RadiantSlimesV03.NativeMethodInfoPtr_Load_Public_Static_RadiantSlimesV03_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, 100690660);
			RadiantSlimesV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, 100690661);
			RadiantSlimesV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, 100690662);
			RadiantSlimesV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantSlimesV03_RadiantSlimesV03_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, 100690663);
			RadiantSlimesV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RadiantSlimesV02_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, 100690664);
			RadiantSlimesV03.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, 100690665);
		}

		// Token: 0x1700491F RID: 18719
		// (get) Token: 0x0600E46E RID: 58478 RVA: 0x003BEE80 File Offset: 0x003BD080
		public unsafe override string Identifier
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285602, XrefRangeEnd = 285604, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV03.NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17004920 RID: 18720
		// (get) Token: 0x0600E46F RID: 58479 RVA: 0x003BEEC4 File Offset: 0x003BD0C4
		public unsafe override uint Version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV03.NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600E470 RID: 58480 RVA: 0x003BEF0C File Offset: 0x003BD10C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 285639, RefRangeEnd = 285640, XrefRangeStart = 285604, XrefRangeEnd = 285639, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RadiantSlimesV03 Load(BinaryReader reader)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.NativeMethodInfoPtr_Load_Public_Static_RadiantSlimesV03_BinaryReader_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadiantSlimesV03>(intPtr3) : null;
		}

		// Token: 0x0600E471 RID: 58481 RVA: 0x003BEF50 File Offset: 0x003BD150
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285640, XrefRangeEnd = 285735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LoadData(BinaryReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV03.NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E472 RID: 58482 RVA: 0x003BEFA0 File Offset: 0x003BD1A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285735, XrefRangeEnd = 285831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void WriteData(BinaryWriter writer)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(writer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV03.NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E473 RID: 58483 RVA: 0x003BEFF0 File Offset: 0x003BD1F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 285876, RefRangeEnd = 285877, XrefRangeStart = 285831, XrefRangeEnd = 285876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AssertAreEqual(RadiantSlimesV03 expected, RadiantSlimesV03 actual)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(expected);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actual);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantSlimesV03_RadiantSlimesV03_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E474 RID: 58484 RVA: 0x003BF038 File Offset: 0x003BD238
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 285877, XrefRangeEnd = 285881, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpgradeFrom(RadiantSlimesV02 legacyData)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(legacyData);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RadiantSlimesV03.NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RadiantSlimesV02_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E475 RID: 58485 RVA: 0x003BF088 File Offset: 0x003BD288
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 285912, RefRangeEnd = 285913, XrefRangeStart = 285881, XrefRangeEnd = 285912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RadiantSlimesV03() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600E476 RID: 58486 RVA: 0x0007AF97 File Offset: 0x00079197
		public RadiantSlimesV03(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004918 RID: 18712
		// (get) Token: 0x0600E477 RID: 58487 RVA: 0x003BF0C4 File Offset: 0x003BD2C4
		// (set) Token: 0x0600E478 RID: 58488 RVA: 0x0007AFA0 File Offset: 0x000791A0
		public unsafe double LastTimeRadiantCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_LastTimeRadiantCollected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_LastTimeRadiantCollected)) = value;
			}
		}

		// Token: 0x17004919 RID: 18713
		// (get) Token: 0x0600E479 RID: 58489 RVA: 0x003BF0EC File Offset: 0x003BD2EC
		// (set) Token: 0x0600E47A RID: 58490 RVA: 0x0007AFBB File Offset: 0x000791BB
		public unsafe Dictionary<int, int> RadiantsCollected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_RadiantsCollected);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_RadiantsCollected), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700491A RID: 18714
		// (get) Token: 0x0600E47B RID: 58491 RVA: 0x003BF11C File Offset: 0x003BD31C
		// (set) Token: 0x0600E47C RID: 58492 RVA: 0x0007AFDA File Offset: 0x000791DA
		public unsafe List<int> LostRadiantIdQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_LostRadiantIdQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_LostRadiantIdQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700491B RID: 18715
		// (get) Token: 0x0600E47D RID: 58493 RVA: 0x003BF14C File Offset: 0x003BD34C
		// (set) Token: 0x0600E47E RID: 58494 RVA: 0x0007AFF9 File Offset: 0x000791F9
		public unsafe List<double> LostRadiantTimeQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_LostRadiantTimeQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<double>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_LostRadiantTimeQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700491C RID: 18716
		// (get) Token: 0x0600E47F RID: 58495 RVA: 0x003BF17C File Offset: 0x003BD37C
		// (set) Token: 0x0600E480 RID: 58496 RVA: 0x0007B018 File Offset: 0x00079218
		public unsafe Dictionary<int, RadiantShuffleBagV01> RadiantShuffleBags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_RadiantShuffleBags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, RadiantShuffleBagV01>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_RadiantShuffleBags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700491D RID: 18717
		// (get) Token: 0x0600E481 RID: 58497 RVA: 0x003BF1AC File Offset: 0x003BD3AC
		// (set) Token: 0x0600E482 RID: 58498 RVA: 0x0007B037 File Offset: 0x00079237
		public unsafe bool ApplySanctuaryUnlockedRadiantBoost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost)) = value;
			}
		}

		// Token: 0x1700491E RID: 18718
		// (get) Token: 0x0600E483 RID: 58499 RVA: 0x003BF1D4 File Offset: 0x003BD3D4
		// (set) Token: 0x0600E484 RID: 58500 RVA: 0x0007B052 File Offset: 0x00079252
		public unsafe double LastTimeLostRadiantRespawned
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_LastTimeLostRadiantRespawned);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.NativeFieldInfoPtr_LastTimeLostRadiantRespawned)) = value;
			}
		}

		// Token: 0x04009466 RID: 37990
		private static readonly IntPtr NativeFieldInfoPtr_LastTimeRadiantCollected;

		// Token: 0x04009467 RID: 37991
		private static readonly IntPtr NativeFieldInfoPtr_RadiantsCollected;

		// Token: 0x04009468 RID: 37992
		private static readonly IntPtr NativeFieldInfoPtr_LostRadiantIdQueue;

		// Token: 0x04009469 RID: 37993
		private static readonly IntPtr NativeFieldInfoPtr_LostRadiantTimeQueue;

		// Token: 0x0400946A RID: 37994
		private static readonly IntPtr NativeFieldInfoPtr_RadiantShuffleBags;

		// Token: 0x0400946B RID: 37995
		private static readonly IntPtr NativeFieldInfoPtr_ApplySanctuaryUnlockedRadiantBoost;

		// Token: 0x0400946C RID: 37996
		private static readonly IntPtr NativeFieldInfoPtr_LastTimeLostRadiantRespawned;

		// Token: 0x0400946D RID: 37997
		private static readonly IntPtr NativeMethodInfoPtr_get_Identifier_Public_Virtual_get_String_0;

		// Token: 0x0400946E RID: 37998
		private static readonly IntPtr NativeMethodInfoPtr_get_Version_Public_Virtual_get_UInt32_0;

		// Token: 0x0400946F RID: 37999
		private static readonly IntPtr NativeMethodInfoPtr_Load_Public_Static_RadiantSlimesV03_BinaryReader_0;

		// Token: 0x04009470 RID: 38000
		private static readonly IntPtr NativeMethodInfoPtr_LoadData_Protected_Virtual_Void_BinaryReader_0;

		// Token: 0x04009471 RID: 38001
		private static readonly IntPtr NativeMethodInfoPtr_WriteData_Protected_Virtual_Void_BinaryWriter_0;

		// Token: 0x04009472 RID: 38002
		private static readonly IntPtr NativeMethodInfoPtr_AssertAreEqual_Public_Static_Void_RadiantSlimesV03_RadiantSlimesV03_0;

		// Token: 0x04009473 RID: 38003
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeFrom_Protected_Virtual_Void_RadiantSlimesV02_0;

		// Token: 0x04009474 RID: 38004
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020016ED RID: 5869
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RadiantSlimesV03+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x060183E0 RID: 99296 RVA: 0x005B2C7C File Offset: 0x005B0E7C
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr);
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__12_0");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__12_1");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__12_2");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__12_3");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__12_4");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__13_0");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__13_1");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__13_2");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__13_3");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__13_4");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__13_5");
				RadiantSlimesV03.__c.NativeFieldInfoPtr___9__14_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, "<>9__14_0");
				RadiantSlimesV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690667);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__LoadData_b__12_0_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690668);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__LoadData_b__12_1_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690669);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__LoadData_b__12_2_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690670);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__LoadData_b__12_3_Internal_Double_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690671);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__LoadData_b__12_4_Internal_Int32_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690672);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_0_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690673);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_1_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690674);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_2_Internal_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690675);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_3_Internal_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690676);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_4_Internal_Void_BinaryWriter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690677);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_5_Internal_Void_BinaryWriter_RadiantShuffleBagV01_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690678);
				RadiantSlimesV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__14_0_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr, 100690679);
			}

			// Token: 0x060183E1 RID: 99297 RVA: 0x005B2EB0 File Offset: 0x005B10B0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesV03.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183E2 RID: 99298 RVA: 0x005B2EEC File Offset: 0x005B10EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__12_0(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__LoadData_b__12_0_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183E3 RID: 99299 RVA: 0x005B2F3C File Offset: 0x005B113C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__12_1(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__LoadData_b__12_1_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183E4 RID: 99300 RVA: 0x005B2F8C File Offset: 0x005B118C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__12_2(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__LoadData_b__12_2_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183E5 RID: 99301 RVA: 0x005B2FDC File Offset: 0x005B11DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe double _LoadData_b__12_3(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__LoadData_b__12_3_Internal_Double_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183E6 RID: 99302 RVA: 0x005B302C File Offset: 0x005B122C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe int _LoadData_b__12_4(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__LoadData_b__12_4_Internal_Int32_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183E7 RID: 99303 RVA: 0x005B307C File Offset: 0x005B127C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__13_0(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_0_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183E8 RID: 99304 RVA: 0x005B30CC File Offset: 0x005B12CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__13_1(BinaryWriter w, int v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref v;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_1_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183E9 RID: 99305 RVA: 0x005B311C File Offset: 0x005B131C
			[CallerCount(0)]
			public unsafe int _WriteData_b__13_2(int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_2_Internal_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183EA RID: 99306 RVA: 0x005B3168 File Offset: 0x005B1368
			[CallerCount(0)]
			public unsafe double _WriteData_b__13_3(double i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_3_Internal_Double_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060183EB RID: 99307 RVA: 0x005B31B4 File Offset: 0x005B13B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__13_4(BinaryWriter w, int i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_4_Internal_Void_BinaryWriter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183EC RID: 99308 RVA: 0x005B3204 File Offset: 0x005B1404
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _WriteData_b__13_5(BinaryWriter w, RadiantShuffleBagV01 bag)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(w);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bag);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__WriteData_b__13_5_Internal_Void_BinaryWriter_RadiantShuffleBagV01_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183ED RID: 99309 RVA: 0x005B3258 File Offset: 0x005B1458
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _AssertAreEqual_b__14_0(int a, int b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref a;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c.NativeMethodInfoPtr__AssertAreEqual_b__14_0_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060183EE RID: 99310 RVA: 0x000CC6C5 File Offset: 0x000CA8C5
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C28 RID: 31784
			// (get) Token: 0x060183EF RID: 99311 RVA: 0x005B32A4 File Offset: 0x005B14A4
			// (set) Token: 0x060183F0 RID: 99312 RVA: 0x000CC6CE File Offset: 0x000CA8CE
			public unsafe static RadiantSlimesV03.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RadiantSlimesV03.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C29 RID: 31785
			// (get) Token: 0x060183F1 RID: 99313 RVA: 0x005B32CC File Offset: 0x005B14CC
			// (set) Token: 0x060183F2 RID: 99314 RVA: 0x000CC6E0 File Offset: 0x000CA8E0
			public unsafe static Func<BinaryReader, int> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C2A RID: 31786
			// (get) Token: 0x060183F3 RID: 99315 RVA: 0x005B32F4 File Offset: 0x005B14F4
			// (set) Token: 0x060183F4 RID: 99316 RVA: 0x000CC6F2 File Offset: 0x000CA8F2
			public unsafe static Func<BinaryReader, int> __9__12_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C2B RID: 31787
			// (get) Token: 0x060183F5 RID: 99317 RVA: 0x005B331C File Offset: 0x005B151C
			// (set) Token: 0x060183F6 RID: 99318 RVA: 0x000CC704 File Offset: 0x000CA904
			public unsafe static Func<BinaryReader, int> __9__12_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C2C RID: 31788
			// (get) Token: 0x060183F7 RID: 99319 RVA: 0x005B3344 File Offset: 0x005B1544
			// (set) Token: 0x060183F8 RID: 99320 RVA: 0x000CC716 File Offset: 0x000CA916
			public unsafe static Func<BinaryReader, double> __9__12_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C2D RID: 31789
			// (get) Token: 0x060183F9 RID: 99321 RVA: 0x005B336C File Offset: 0x005B156C
			// (set) Token: 0x060183FA RID: 99322 RVA: 0x000CC728 File Offset: 0x000CA928
			public unsafe static Func<BinaryReader, int> __9__12_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<BinaryReader, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__12_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C2E RID: 31790
			// (get) Token: 0x060183FB RID: 99323 RVA: 0x005B3394 File Offset: 0x005B1594
			// (set) Token: 0x060183FC RID: 99324 RVA: 0x000CC73A File Offset: 0x000CA93A
			public unsafe static Action<BinaryWriter, int> __9__13_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C2F RID: 31791
			// (get) Token: 0x060183FD RID: 99325 RVA: 0x005B33BC File Offset: 0x005B15BC
			// (set) Token: 0x060183FE RID: 99326 RVA: 0x000CC74C File Offset: 0x000CA94C
			public unsafe static Action<BinaryWriter, int> __9__13_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C30 RID: 31792
			// (get) Token: 0x060183FF RID: 99327 RVA: 0x005B33E4 File Offset: 0x005B15E4
			// (set) Token: 0x06018400 RID: 99328 RVA: 0x000CC75E File Offset: 0x000CA95E
			public unsafe static Func<int, int> __9__13_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C31 RID: 31793
			// (get) Token: 0x06018401 RID: 99329 RVA: 0x005B340C File Offset: 0x005B160C
			// (set) Token: 0x06018402 RID: 99330 RVA: 0x000CC770 File Offset: 0x000CA970
			public unsafe static Func<double, double> __9__13_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<double, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C32 RID: 31794
			// (get) Token: 0x06018403 RID: 99331 RVA: 0x005B3434 File Offset: 0x005B1634
			// (set) Token: 0x06018404 RID: 99332 RVA: 0x000CC782 File Offset: 0x000CA982
			public unsafe static Action<BinaryWriter, int> __9__13_4
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_4, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_4, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C33 RID: 31795
			// (get) Token: 0x06018405 RID: 99333 RVA: 0x005B345C File Offset: 0x005B165C
			// (set) Token: 0x06018406 RID: 99334 RVA: 0x000CC794 File Offset: 0x000CA994
			public unsafe static Action<BinaryWriter, RadiantShuffleBagV01> __9__13_5
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_5, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BinaryWriter, RadiantShuffleBagV01>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__13_5, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007C34 RID: 31796
			// (get) Token: 0x06018407 RID: 99335 RVA: 0x005B3484 File Offset: 0x005B1684
			// (set) Token: 0x06018408 RID: 99336 RVA: 0x000CC7A6 File Offset: 0x000CA9A6
			public unsafe static Action<int, int> __9__14_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__14_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<int, int>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RadiantSlimesV03.__c.NativeFieldInfoPtr___9__14_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FADC RID: 64220
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400FADD RID: 64221
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0400FADE RID: 64222
			private static readonly IntPtr NativeFieldInfoPtr___9__12_1;

			// Token: 0x0400FADF RID: 64223
			private static readonly IntPtr NativeFieldInfoPtr___9__12_2;

			// Token: 0x0400FAE0 RID: 64224
			private static readonly IntPtr NativeFieldInfoPtr___9__12_3;

			// Token: 0x0400FAE1 RID: 64225
			private static readonly IntPtr NativeFieldInfoPtr___9__12_4;

			// Token: 0x0400FAE2 RID: 64226
			private static readonly IntPtr NativeFieldInfoPtr___9__13_0;

			// Token: 0x0400FAE3 RID: 64227
			private static readonly IntPtr NativeFieldInfoPtr___9__13_1;

			// Token: 0x0400FAE4 RID: 64228
			private static readonly IntPtr NativeFieldInfoPtr___9__13_2;

			// Token: 0x0400FAE5 RID: 64229
			private static readonly IntPtr NativeFieldInfoPtr___9__13_3;

			// Token: 0x0400FAE6 RID: 64230
			private static readonly IntPtr NativeFieldInfoPtr___9__13_4;

			// Token: 0x0400FAE7 RID: 64231
			private static readonly IntPtr NativeFieldInfoPtr___9__13_5;

			// Token: 0x0400FAE8 RID: 64232
			private static readonly IntPtr NativeFieldInfoPtr___9__14_0;

			// Token: 0x0400FAE9 RID: 64233
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FAEA RID: 64234
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__12_0_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FAEB RID: 64235
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__12_1_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FAEC RID: 64236
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__12_2_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FAED RID: 64237
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__12_3_Internal_Double_BinaryReader_0;

			// Token: 0x0400FAEE RID: 64238
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__12_4_Internal_Int32_BinaryReader_0;

			// Token: 0x0400FAEF RID: 64239
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__13_0_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FAF0 RID: 64240
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__13_1_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FAF1 RID: 64241
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__13_2_Internal_Int32_Int32_0;

			// Token: 0x0400FAF2 RID: 64242
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__13_3_Internal_Double_Double_0;

			// Token: 0x0400FAF3 RID: 64243
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__13_4_Internal_Void_BinaryWriter_Int32_0;

			// Token: 0x0400FAF4 RID: 64244
			private static readonly IntPtr NativeMethodInfoPtr__WriteData_b__13_5_Internal_Void_BinaryWriter_RadiantShuffleBagV01_0;

			// Token: 0x0400FAF5 RID: 64245
			private static readonly IntPtr NativeMethodInfoPtr__AssertAreEqual_b__14_0_Internal_Void_Int32_Int32_0;
		}

		// Token: 0x020016EE RID: 5870
		[ObfuscatedName("MonomiPark.SlimeRancher.Persist.RadiantSlimesV03+<>c__DisplayClass12_0")]
		public sealed class __c__DisplayClass12_0 : Object
		{
			// Token: 0x06018409 RID: 99337 RVA: 0x005B34AC File Offset: 0x005B16AC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass12_0()
			{
				Il2CppClassPointerStore<RadiantSlimesV03.__c__DisplayClass12_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RadiantSlimesV03>.NativeClassPtr, "<>c__DisplayClass12_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RadiantSlimesV03.__c__DisplayClass12_0>.NativeClassPtr);
				RadiantSlimesV03.__c__DisplayClass12_0.NativeFieldInfoPtr_reader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RadiantSlimesV03.__c__DisplayClass12_0>.NativeClassPtr, "reader");
				RadiantSlimesV03.__c__DisplayClass12_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c__DisplayClass12_0>.NativeClassPtr, 100690680);
				RadiantSlimesV03.__c__DisplayClass12_0.NativeMethodInfoPtr__LoadData_b__5_Internal_RadiantShuffleBagV01_BinaryReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RadiantSlimesV03.__c__DisplayClass12_0>.NativeClassPtr, 100690681);
			}

			// Token: 0x0601840A RID: 99338 RVA: 0x005B3514 File Offset: 0x005B1714
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass12_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RadiantSlimesV03.__c__DisplayClass12_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c__DisplayClass12_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601840B RID: 99339 RVA: 0x005B3550 File Offset: 0x005B1750
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe RadiantShuffleBagV01 _LoadData_b__5(BinaryReader r)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(r);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RadiantSlimesV03.__c__DisplayClass12_0.NativeMethodInfoPtr__LoadData_b__5_Internal_RadiantShuffleBagV01_BinaryReader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RadiantShuffleBagV01>(intPtr3) : null;
			}

			// Token: 0x0601840C RID: 99340 RVA: 0x000CC7B8 File Offset: 0x000CA9B8
			public __c__DisplayClass12_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007C35 RID: 31797
			// (get) Token: 0x0601840D RID: 99341 RVA: 0x005B35A0 File Offset: 0x005B17A0
			// (set) Token: 0x0601840E RID: 99342 RVA: 0x000CC7C1 File Offset: 0x000CA9C1
			public unsafe BinaryReader reader
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.__c__DisplayClass12_0.NativeFieldInfoPtr_reader);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryReader>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RadiantSlimesV03.__c__DisplayClass12_0.NativeFieldInfoPtr_reader), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400FAF6 RID: 64246
			private static readonly IntPtr NativeFieldInfoPtr_reader;

			// Token: 0x0400FAF7 RID: 64247
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400FAF8 RID: 64248
			private static readonly IntPtr NativeMethodInfoPtr__LoadData_b__5_Internal_RadiantShuffleBagV01_BinaryReader_0;
		}
	}
}
