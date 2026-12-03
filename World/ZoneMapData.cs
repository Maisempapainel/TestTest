using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Weather;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000458 RID: 1112
	public class ZoneMapData : ScriptableObject
	{
		// Token: 0x0600606E RID: 24686 RVA: 0x00210934 File Offset: 0x0020EB34
		// Note: this type is marked as 'beforefieldinit'.
		static ZoneMapData()
		{
			Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "ZoneMapData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr);
			ZoneMapData.NativeFieldInfoPtr__primaryZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr, "_primaryZone");
			ZoneMapData.NativeFieldInfoPtr__weatherZone = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr, "_weatherZone");
			ZoneMapData.NativeFieldInfoPtr__excludedWeatherPatterns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr, "_excludedWeatherPatterns");
			ZoneMapData.NativeFieldInfoPtr__unlockedOnMapByDefault = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr, "_unlockedOnMapByDefault");
			ZoneMapData.NativeMethodInfoPtr_get_PrimaryZone_Public_get_ZoneDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr, 100675730);
			ZoneMapData.NativeMethodInfoPtr_get_WeatherZone_Public_get_ZoneDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr, 100675731);
			ZoneMapData.NativeMethodInfoPtr_get_ExcludedWeatherPatterns_Public_get_List_1_WeatherPatternDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr, 100675732);
			ZoneMapData.NativeMethodInfoPtr_get_UnlockedOnMapByDefault_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr, 100675733);
			ZoneMapData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr, 100675734);
		}

		// Token: 0x17001F03 RID: 7939
		// (get) Token: 0x0600606F RID: 24687 RVA: 0x00210A18 File Offset: 0x0020EC18
		public unsafe ZoneDefinition PrimaryZone
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneMapData.NativeMethodInfoPtr_get_PrimaryZone_Public_get_ZoneDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ZoneDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x17001F04 RID: 7940
		// (get) Token: 0x06006070 RID: 24688 RVA: 0x00210A58 File Offset: 0x0020EC58
		public unsafe ZoneDefinition WeatherZone
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneMapData.NativeMethodInfoPtr_get_WeatherZone_Public_get_ZoneDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ZoneDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x17001F05 RID: 7941
		// (get) Token: 0x06006071 RID: 24689 RVA: 0x00210A98 File Offset: 0x0020EC98
		public unsafe List<WeatherPatternDefinition> ExcludedWeatherPatterns
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneMapData.NativeMethodInfoPtr_get_ExcludedWeatherPatterns_Public_get_List_1_WeatherPatternDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<WeatherPatternDefinition>>(intPtr3) : null;
			}
		}

		// Token: 0x17001F06 RID: 7942
		// (get) Token: 0x06006072 RID: 24690 RVA: 0x00210AD8 File Offset: 0x0020ECD8
		public unsafe bool UnlockedOnMapByDefault
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneMapData.NativeMethodInfoPtr_get_UnlockedOnMapByDefault_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06006073 RID: 24691 RVA: 0x00210B14 File Offset: 0x0020ED14
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ZoneMapData() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ZoneMapData>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ZoneMapData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06006074 RID: 24692 RVA: 0x0003491C File Offset: 0x00032B1C
		public ZoneMapData(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001EFF RID: 7935
		// (get) Token: 0x06006075 RID: 24693 RVA: 0x00210B50 File Offset: 0x0020ED50
		// (set) Token: 0x06006076 RID: 24694 RVA: 0x00034925 File Offset: 0x00032B25
		public unsafe ZoneDefinition _primaryZone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneMapData.NativeFieldInfoPtr__primaryZone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneMapData.NativeFieldInfoPtr__primaryZone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F00 RID: 7936
		// (get) Token: 0x06006077 RID: 24695 RVA: 0x00210B80 File Offset: 0x0020ED80
		// (set) Token: 0x06006078 RID: 24696 RVA: 0x00034944 File Offset: 0x00032B44
		public unsafe ZoneDefinition _weatherZone
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneMapData.NativeFieldInfoPtr__weatherZone);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ZoneDefinition>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneMapData.NativeFieldInfoPtr__weatherZone), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F01 RID: 7937
		// (get) Token: 0x06006079 RID: 24697 RVA: 0x00210BB0 File Offset: 0x0020EDB0
		// (set) Token: 0x0600607A RID: 24698 RVA: 0x00034963 File Offset: 0x00032B63
		public unsafe List<WeatherPatternDefinition> _excludedWeatherPatterns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneMapData.NativeFieldInfoPtr__excludedWeatherPatterns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<WeatherPatternDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneMapData.NativeFieldInfoPtr__excludedWeatherPatterns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001F02 RID: 7938
		// (get) Token: 0x0600607B RID: 24699 RVA: 0x00210BE0 File Offset: 0x0020EDE0
		// (set) Token: 0x0600607C RID: 24700 RVA: 0x00034982 File Offset: 0x00032B82
		public unsafe bool _unlockedOnMapByDefault
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneMapData.NativeFieldInfoPtr__unlockedOnMapByDefault);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ZoneMapData.NativeFieldInfoPtr__unlockedOnMapByDefault)) = value;
			}
		}

		// Token: 0x04003EF8 RID: 16120
		private static readonly IntPtr NativeFieldInfoPtr__primaryZone;

		// Token: 0x04003EF9 RID: 16121
		private static readonly IntPtr NativeFieldInfoPtr__weatherZone;

		// Token: 0x04003EFA RID: 16122
		private static readonly IntPtr NativeFieldInfoPtr__excludedWeatherPatterns;

		// Token: 0x04003EFB RID: 16123
		private static readonly IntPtr NativeFieldInfoPtr__unlockedOnMapByDefault;

		// Token: 0x04003EFC RID: 16124
		private static readonly IntPtr NativeMethodInfoPtr_get_PrimaryZone_Public_get_ZoneDefinition_0;

		// Token: 0x04003EFD RID: 16125
		private static readonly IntPtr NativeMethodInfoPtr_get_WeatherZone_Public_get_ZoneDefinition_0;

		// Token: 0x04003EFE RID: 16126
		private static readonly IntPtr NativeMethodInfoPtr_get_ExcludedWeatherPatterns_Public_get_List_1_WeatherPatternDefinition_0;

		// Token: 0x04003EFF RID: 16127
		private static readonly IntPtr NativeMethodInfoPtr_get_UnlockedOnMapByDefault_Public_get_Boolean_0;

		// Token: 0x04003F00 RID: 16128
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
