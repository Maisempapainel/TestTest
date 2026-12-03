using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Audio.Music;
using Il2CppMonomiPark.SlimeRancher.Event.Query;
using Il2CppMonomiPark.SlimeRancher.Pedia;
using Il2CppMonomiPark.SlimeRancher.World.SDF;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000456 RID: 1110
	public class ZoneDefinition : ScriptableObject
	{
		// Token: 0x06006039 RID: 24633 RVA: 0x0020FF58 File Offset: 0x0020E158
		// Note: this type is marked as 'beforefieldinit'.
		static ZoneDefinition()
		{
			Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "ZoneDefinition");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr);
			ZoneDefinition.NativeFieldInfoPtr__nameKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_nameKey");
			ZoneDefinition.NativeFieldInfoPtr__localizedName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_localizedName");
			ZoneDefinition.NativeFieldInfoPtr__crates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_crates");
			ZoneDefinition.NativeFieldInfoPtr__minCrates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_minCrates");
			ZoneDefinition.NativeFieldInfoPtr__maxCrates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_maxCrates");
			ZoneDefinition.NativeFieldInfoPtr__minAuxItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_minAuxItems");
			ZoneDefinition.NativeFieldInfoPtr__maxAuxItems = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_maxAuxItems");
			ZoneDefinition.NativeFieldInfoPtr__pediaEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_pediaEntry");
			ZoneDefinition.NativeFieldInfoPtr__richPresenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_richPresenceId");
			ZoneDefinition.NativeFieldInfoPtr__zoneMusic = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_zoneMusic");
			ZoneDefinition.NativeFieldInfoPtr__zoneMusicFirstTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_zoneMusicFirstTime");
			ZoneDefinition.NativeFieldInfoPtr__useSDFMusicBounds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_useSDFMusicBounds");
			ZoneDefinition.NativeFieldInfoPtr__musicSDF = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_musicSDF");
			ZoneDefinition.NativeFieldInfoPtr__isRanchZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_isRanchZone");
			ZoneDefinition.NativeFieldInfoPtr__referenceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "_referenceId");
			ZoneDefinition.NativeMethodInfoPtr_get_Icon_Public_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675710);
			ZoneDefinition.NativeMethodInfoPtr_get_DebugNameKey_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675711);
			ZoneDefinition.NativeMethodInfoPtr_get_Name_Public_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675712);
			ZoneDefinition.NativeMethodInfoPtr_get_MinCrates_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675713);
			ZoneDefinition.NativeMethodInfoPtr_get_MaxCrates_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675714);
			ZoneDefinition.NativeMethodInfoPtr_get_MinAuxItems_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675715);
			ZoneDefinition.NativeMethodInfoPtr_get_MaxAuxItems_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675716);
			ZoneDefinition.NativeMethodInfoPtr_get_PediaEntry_Public_get_PediaEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675717);
			ZoneDefinition.NativeMethodInfoPtr_get_RichPresenceId_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675718);
			ZoneDefinition.NativeMethodInfoPtr_get_ZoneMusic_Public_get_TimeMusicDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675719);
			ZoneDefinition.NativeMethodInfoPtr_get_ZoneMusicFirstTime_Public_get_TimeMusicDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675720);
			ZoneDefinition.NativeMethodInfoPtr_get_UseSDFMusicBounds_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675721);
			ZoneDefinition.NativeMethodInfoPtr_get_MusicSDF_Public_get_SDF_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675722);
			ZoneDefinition.NativeMethodInfoPtr_get_IsRanchZone_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675723);
			ZoneDefinition.NativeMethodInfoPtr_SpawnCrate_Public_Void_DirectedCrateSpawner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675724);
			ZoneDefinition.NativeMethodInfoPtr_DestroyCrates_Public_Void_CellDirector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675725);
			ZoneDefinition.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675726);
			ZoneDefinition.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, 100675727);
		}

		// Token: 0x17001EF0 RID: 7920
		// (get) Token: 0x0600603A RID: 24634 RVA: 0x0021021C File Offset: 0x0020E41C
		public unsafe Sprite Icon
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 142068, RefRangeEnd = 142072, XrefRangeStart = 142067, XrefRangeEnd = 142068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_Icon_Public_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x17001EF1 RID: 7921
		// (get) Token: 0x0600603B RID: 24635 RVA: 0x0021025C File Offset: 0x0020E45C
		public unsafe string DebugNameKey
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_DebugNameKey_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001EF2 RID: 7922
		// (get) Token: 0x0600603C RID: 24636 RVA: 0x00210294 File Offset: 0x0020E494
		public unsafe LocalizedString Name
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_Name_Public_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17001EF3 RID: 7923
		// (get) Token: 0x0600603D RID: 24637 RVA: 0x002102D4 File Offset: 0x0020E4D4
		public unsafe int MinCrates
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 88436, RefRangeEnd = 88437, XrefRangeStart = 88436, XrefRangeEnd = 88437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_MinCrates_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001EF4 RID: 7924
		// (get) Token: 0x0600603E RID: 24638 RVA: 0x00210310 File Offset: 0x0020E510
		public unsafe int MaxCrates
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 99565, RefRangeEnd = 99566, XrefRangeStart = 99565, XrefRangeEnd = 99566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_MaxCrates_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001EF5 RID: 7925
		// (get) Token: 0x0600603F RID: 24639 RVA: 0x0021034C File Offset: 0x0020E54C
		public unsafe int MinAuxItems
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_MinAuxItems_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001EF6 RID: 7926
		// (get) Token: 0x06006040 RID: 24640 RVA: 0x00210388 File Offset: 0x0020E588
		public unsafe int MaxAuxItems
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_MaxAuxItems_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001EF7 RID: 7927
		// (get) Token: 0x06006041 RID: 24641 RVA: 0x002103C4 File Offset: 0x0020E5C4
		public unsafe PediaEntry PediaEntry
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 30008, RefRangeEnd = 30009, XrefRangeStart = 30008, XrefRangeEnd = 30009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_PediaEntry_Public_get_PediaEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PediaEntry>(intPtr3) : null;
			}
		}

		// Token: 0x17001EF8 RID: 7928
		// (get) Token: 0x06006042 RID: 24642 RVA: 0x00210404 File Offset: 0x0020E604
		public unsafe string RichPresenceId
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_RichPresenceId_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17001EF9 RID: 7929
		// (get) Token: 0x06006043 RID: 24643 RVA: 0x0021043C File Offset: 0x0020E63C
		public unsafe TimeMusicDefinition ZoneMusic
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 35547, RefRangeEnd = 35549, XrefRangeStart = 35547, XrefRangeEnd = 35549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_ZoneMusic_Public_get_TimeMusicDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeMusicDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x17001EFA RID: 7930
		// (get) Token: 0x06006044 RID: 24644 RVA: 0x0021047C File Offset: 0x0020E67C
		public unsafe TimeMusicDefinition ZoneMusicFirstTime
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 38553, RefRangeEnd = 38554, XrefRangeStart = 38553, XrefRangeEnd = 38554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_ZoneMusicFirstTime_Public_get_TimeMusicDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeMusicDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x17001EFB RID: 7931
		// (get) Token: 0x06006045 RID: 24645 RVA: 0x002104BC File Offset: 0x0020E6BC
		public unsafe bool UseSDFMusicBounds
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_UseSDFMusicBounds_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001EFC RID: 7932
		// (get) Token: 0x06006046 RID: 24646 RVA: 0x002104F8 File Offset: 0x0020E6F8
		public unsafe SDF MusicSDF
		{
			[CallerCount(17)]
			[CachedScanResults(RefRangeStart = 46212, RefRangeEnd = 46229, XrefRangeStart = 46212, XrefRangeEnd = 46229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_MusicSDF_Public_get_SDF_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr3) : null;
			}
		}

		// Token: 0x17001EFD RID: 7933
		// (get) Token: 0x06006047 RID: 24647 RVA: 0x00210538 File Offset: 0x0020E738
		public unsafe bool IsRanchZone
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_IsRanchZone_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006048 RID: 24648 RVA: 0x00210574 File Offset: 0x0020E774
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 142089, RefRangeEnd = 142090, XrefRangeStart = 142072, XrefRangeEnd = 142089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SpawnCrate(DirectedCrateSpawner spawner)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(spawner);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_SpawnCrate_Public_Void_DirectedCrateSpawner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006049 RID: 24649 RVA: 0x002105B8 File Offset: 0x0020E7B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 142092, RefRangeEnd = 142094, XrefRangeStart = 142090, XrefRangeEnd = 142092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyCrates(CellDirector cellDirector)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(cellDirector);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_DestroyCrates_Public_Void_CellDirector_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17001EFE RID: 7934
		// (get) Token: 0x0600604A RID: 24650 RVA: 0x002105FC File Offset: 0x0020E7FC
		public unsafe virtual string ReferenceId
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 142098, RefRangeEnd = 142100, XrefRangeStart = 142094, XrefRangeEnd = 142098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600604B RID: 24651 RVA: 0x00210634 File Offset: 0x0020E834
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142100, XrefRangeEnd = 142101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600604C RID: 24652 RVA: 0x00034718 File Offset: 0x00032918
		public ZoneDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001EE1 RID: 7905
		// (get) Token: 0x0600604D RID: 24653 RVA: 0x00210670 File Offset: 0x0020E870
		// (set) Token: 0x0600604E RID: 24654 RVA: 0x00034721 File Offset: 0x00032921
		public unsafe string _nameKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__nameKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__nameKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001EE2 RID: 7906
		// (get) Token: 0x0600604F RID: 24655 RVA: 0x00210698 File Offset: 0x0020E898
		// (set) Token: 0x06006050 RID: 24656 RVA: 0x00034740 File Offset: 0x00032940
		public unsafe LocalizedString _localizedName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__localizedName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__localizedName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EE3 RID: 7907
		// (get) Token: 0x06006051 RID: 24657 RVA: 0x002106C8 File Offset: 0x0020E8C8
		// (set) Token: 0x06006052 RID: 24658 RVA: 0x0003475F File Offset: 0x0003295F
		public unsafe Il2CppReferenceArray<ZoneDefinition.SpawnableCrate> _crates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__crates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ZoneDefinition.SpawnableCrate>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__crates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EE4 RID: 7908
		// (get) Token: 0x06006053 RID: 24659 RVA: 0x002106F8 File Offset: 0x0020E8F8
		// (set) Token: 0x06006054 RID: 24660 RVA: 0x0003477E File Offset: 0x0003297E
		public unsafe int _minCrates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__minCrates);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__minCrates)) = value;
			}
		}

		// Token: 0x17001EE5 RID: 7909
		// (get) Token: 0x06006055 RID: 24661 RVA: 0x00210720 File Offset: 0x0020E920
		// (set) Token: 0x06006056 RID: 24662 RVA: 0x00034799 File Offset: 0x00032999
		public unsafe int _maxCrates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__maxCrates);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__maxCrates)) = value;
			}
		}

		// Token: 0x17001EE6 RID: 7910
		// (get) Token: 0x06006057 RID: 24663 RVA: 0x00210748 File Offset: 0x0020E948
		// (set) Token: 0x06006058 RID: 24664 RVA: 0x000347B4 File Offset: 0x000329B4
		public unsafe int _minAuxItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__minAuxItems);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__minAuxItems)) = value;
			}
		}

		// Token: 0x17001EE7 RID: 7911
		// (get) Token: 0x06006059 RID: 24665 RVA: 0x00210770 File Offset: 0x0020E970
		// (set) Token: 0x0600605A RID: 24666 RVA: 0x000347CF File Offset: 0x000329CF
		public unsafe int _maxAuxItems
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__maxAuxItems);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__maxAuxItems)) = value;
			}
		}

		// Token: 0x17001EE8 RID: 7912
		// (get) Token: 0x0600605B RID: 24667 RVA: 0x00210798 File Offset: 0x0020E998
		// (set) Token: 0x0600605C RID: 24668 RVA: 0x000347EA File Offset: 0x000329EA
		public unsafe PediaEntry _pediaEntry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__pediaEntry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PediaEntry>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__pediaEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EE9 RID: 7913
		// (get) Token: 0x0600605D RID: 24669 RVA: 0x002107C8 File Offset: 0x0020E9C8
		// (set) Token: 0x0600605E RID: 24670 RVA: 0x00034809 File Offset: 0x00032A09
		public unsafe string _richPresenceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__richPresenceId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__richPresenceId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001EEA RID: 7914
		// (get) Token: 0x0600605F RID: 24671 RVA: 0x002107F0 File Offset: 0x0020E9F0
		// (set) Token: 0x06006060 RID: 24672 RVA: 0x00034828 File Offset: 0x00032A28
		public unsafe TimeMusicDefinition _zoneMusic
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__zoneMusic);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeMusicDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__zoneMusic), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EEB RID: 7915
		// (get) Token: 0x06006061 RID: 24673 RVA: 0x00210820 File Offset: 0x0020EA20
		// (set) Token: 0x06006062 RID: 24674 RVA: 0x00034847 File Offset: 0x00032A47
		public unsafe TimeMusicDefinition _zoneMusicFirstTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__zoneMusicFirstTime);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeMusicDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__zoneMusicFirstTime), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EEC RID: 7916
		// (get) Token: 0x06006063 RID: 24675 RVA: 0x00210850 File Offset: 0x0020EA50
		// (set) Token: 0x06006064 RID: 24676 RVA: 0x00034866 File Offset: 0x00032A66
		public unsafe bool _useSDFMusicBounds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__useSDFMusicBounds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__useSDFMusicBounds)) = value;
			}
		}

		// Token: 0x17001EED RID: 7917
		// (get) Token: 0x06006065 RID: 24677 RVA: 0x00210878 File Offset: 0x0020EA78
		// (set) Token: 0x06006066 RID: 24678 RVA: 0x00034881 File Offset: 0x00032A81
		public unsafe SDF _musicSDF
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__musicSDF);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SDF>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__musicSDF), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001EEE RID: 7918
		// (get) Token: 0x06006067 RID: 24679 RVA: 0x002108A8 File Offset: 0x0020EAA8
		// (set) Token: 0x06006068 RID: 24680 RVA: 0x000348A0 File Offset: 0x00032AA0
		public unsafe bool _isRanchZone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__isRanchZone);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__isRanchZone)) = value;
			}
		}

		// Token: 0x17001EEF RID: 7919
		// (get) Token: 0x06006069 RID: 24681 RVA: 0x002108D0 File Offset: 0x0020EAD0
		// (set) Token: 0x0600606A RID: 24682 RVA: 0x000348BB File Offset: 0x00032ABB
		public unsafe string _referenceId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__referenceId);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.NativeFieldInfoPtr__referenceId), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003ED6 RID: 16086
		private static readonly IntPtr NativeFieldInfoPtr__nameKey;

		// Token: 0x04003ED7 RID: 16087
		private static readonly IntPtr NativeFieldInfoPtr__localizedName;

		// Token: 0x04003ED8 RID: 16088
		private static readonly IntPtr NativeFieldInfoPtr__crates;

		// Token: 0x04003ED9 RID: 16089
		private static readonly IntPtr NativeFieldInfoPtr__minCrates;

		// Token: 0x04003EDA RID: 16090
		private static readonly IntPtr NativeFieldInfoPtr__maxCrates;

		// Token: 0x04003EDB RID: 16091
		private static readonly IntPtr NativeFieldInfoPtr__minAuxItems;

		// Token: 0x04003EDC RID: 16092
		private static readonly IntPtr NativeFieldInfoPtr__maxAuxItems;

		// Token: 0x04003EDD RID: 16093
		private static readonly IntPtr NativeFieldInfoPtr__pediaEntry;

		// Token: 0x04003EDE RID: 16094
		private static readonly IntPtr NativeFieldInfoPtr__richPresenceId;

		// Token: 0x04003EDF RID: 16095
		private static readonly IntPtr NativeFieldInfoPtr__zoneMusic;

		// Token: 0x04003EE0 RID: 16096
		private static readonly IntPtr NativeFieldInfoPtr__zoneMusicFirstTime;

		// Token: 0x04003EE1 RID: 16097
		private static readonly IntPtr NativeFieldInfoPtr__useSDFMusicBounds;

		// Token: 0x04003EE2 RID: 16098
		private static readonly IntPtr NativeFieldInfoPtr__musicSDF;

		// Token: 0x04003EE3 RID: 16099
		private static readonly IntPtr NativeFieldInfoPtr__isRanchZone;

		// Token: 0x04003EE4 RID: 16100
		private static readonly IntPtr NativeFieldInfoPtr__referenceId;

		// Token: 0x04003EE5 RID: 16101
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_get_Sprite_0;

		// Token: 0x04003EE6 RID: 16102
		private static readonly IntPtr NativeMethodInfoPtr_get_DebugNameKey_Public_get_String_0;

		// Token: 0x04003EE7 RID: 16103
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_LocalizedString_0;

		// Token: 0x04003EE8 RID: 16104
		private static readonly IntPtr NativeMethodInfoPtr_get_MinCrates_Public_get_Int32_0;

		// Token: 0x04003EE9 RID: 16105
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxCrates_Public_get_Int32_0;

		// Token: 0x04003EEA RID: 16106
		private static readonly IntPtr NativeMethodInfoPtr_get_MinAuxItems_Public_get_Int32_0;

		// Token: 0x04003EEB RID: 16107
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxAuxItems_Public_get_Int32_0;

		// Token: 0x04003EEC RID: 16108
		private static readonly IntPtr NativeMethodInfoPtr_get_PediaEntry_Public_get_PediaEntry_0;

		// Token: 0x04003EED RID: 16109
		private static readonly IntPtr NativeMethodInfoPtr_get_RichPresenceId_Public_get_String_0;

		// Token: 0x04003EEE RID: 16110
		private static readonly IntPtr NativeMethodInfoPtr_get_ZoneMusic_Public_get_TimeMusicDefinition_0;

		// Token: 0x04003EEF RID: 16111
		private static readonly IntPtr NativeMethodInfoPtr_get_ZoneMusicFirstTime_Public_get_TimeMusicDefinition_0;

		// Token: 0x04003EF0 RID: 16112
		private static readonly IntPtr NativeMethodInfoPtr_get_UseSDFMusicBounds_Public_get_Boolean_0;

		// Token: 0x04003EF1 RID: 16113
		private static readonly IntPtr NativeMethodInfoPtr_get_MusicSDF_Public_get_SDF_0;

		// Token: 0x04003EF2 RID: 16114
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRanchZone_Public_get_Boolean_0;

		// Token: 0x04003EF3 RID: 16115
		private static readonly IntPtr NativeMethodInfoPtr_SpawnCrate_Public_Void_DirectedCrateSpawner_0;

		// Token: 0x04003EF4 RID: 16116
		private static readonly IntPtr NativeMethodInfoPtr_DestroyCrates_Public_Void_CellDirector_0;

		// Token: 0x04003EF5 RID: 16117
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04003EF6 RID: 16118
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001370 RID: 4976
		[Serializable]
		public class SpawnableCrate : Il2CppSystem.Object
		{
			// Token: 0x060165A2 RID: 91554 RVA: 0x0055885C File Offset: 0x00556A5C
			// Note: this type is marked as 'beforefieldinit'.
			static SpawnableCrate()
			{
				Il2CppClassPointerStore<ZoneDefinition.SpawnableCrate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ZoneDefinition>.NativeClassPtr, "SpawnableCrate");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneDefinition.SpawnableCrate>.NativeClassPtr);
				ZoneDefinition.SpawnableCrate.NativeFieldInfoPtr_Type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition.SpawnableCrate>.NativeClassPtr, "Type");
				ZoneDefinition.SpawnableCrate.NativeFieldInfoPtr_Weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition.SpawnableCrate>.NativeClassPtr, "Weight");
				ZoneDefinition.SpawnableCrate.NativeFieldInfoPtr_Condition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneDefinition.SpawnableCrate>.NativeClassPtr, "Condition");
				ZoneDefinition.SpawnableCrate.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneDefinition.SpawnableCrate>.NativeClassPtr, 100675728);
			}

			// Token: 0x060165A3 RID: 91555 RVA: 0x005588D8 File Offset: 0x00556AD8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 142066, XrefRangeEnd = 142067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SpawnableCrate() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneDefinition.SpawnableCrate>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneDefinition.SpawnableCrate.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060165A4 RID: 91556 RVA: 0x000BDF69 File Offset: 0x000BC169
			public SpawnableCrate(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170073F0 RID: 29680
			// (get) Token: 0x060165A5 RID: 91557 RVA: 0x00558914 File Offset: 0x00556B14
			// (set) Token: 0x060165A6 RID: 91558 RVA: 0x000BDF72 File Offset: 0x000BC172
			public unsafe IdentifiableType Type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.SpawnableCrate.NativeFieldInfoPtr_Type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.SpawnableCrate.NativeFieldInfoPtr_Type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170073F1 RID: 29681
			// (get) Token: 0x060165A7 RID: 91559 RVA: 0x00558944 File Offset: 0x00556B44
			// (set) Token: 0x060165A8 RID: 91560 RVA: 0x000BDF91 File Offset: 0x000BC191
			public unsafe float Weight
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.SpawnableCrate.NativeFieldInfoPtr_Weight);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.SpawnableCrate.NativeFieldInfoPtr_Weight)) = value;
				}
			}

			// Token: 0x170073F2 RID: 29682
			// (get) Token: 0x060165A9 RID: 91561 RVA: 0x0055896C File Offset: 0x00556B6C
			// (set) Token: 0x060165AA RID: 91562 RVA: 0x000BDFAC File Offset: 0x000BC1AC
			public unsafe Query Condition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.SpawnableCrate.NativeFieldInfoPtr_Condition);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Query>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneDefinition.SpawnableCrate.NativeFieldInfoPtr_Condition), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400E8A8 RID: 59560
			private static readonly IntPtr NativeFieldInfoPtr_Type;

			// Token: 0x0400E8A9 RID: 59561
			private static readonly IntPtr NativeFieldInfoPtr_Weight;

			// Token: 0x0400E8AA RID: 59562
			private static readonly IntPtr NativeFieldInfoPtr_Condition;

			// Token: 0x0400E8AB RID: 59563
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
