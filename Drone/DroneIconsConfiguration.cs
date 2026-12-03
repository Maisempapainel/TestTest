using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone
{
	// Token: 0x02000880 RID: 2176
	public class DroneIconsConfiguration : ScriptableObject
	{
		// Token: 0x0600B00F RID: 45071 RVA: 0x00318670 File Offset: 0x00316870
		// Note: this type is marked as 'beforefieldinit'.
		static DroneIconsConfiguration()
		{
			Il2CppClassPointerStore<DroneIconsConfiguration>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone", "DroneIconsConfiguration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneIconsConfiguration>.NativeClassPtr);
			DroneIconsConfiguration.NativeFieldInfoPtr__fuelLevels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneIconsConfiguration>.NativeClassPtr, "_fuelLevels");
			DroneIconsConfiguration.NativeMethodInfoPtr_get_FuelLevels_Public_get_IReadOnlyList_1_FuelLevelIcon_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneIconsConfiguration>.NativeClassPtr, 100684953);
			DroneIconsConfiguration.NativeMethodInfoPtr_PickFuelLevelSprite_Public_Sprite_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneIconsConfiguration>.NativeClassPtr, 100684954);
			DroneIconsConfiguration.NativeMethodInfoPtr_PickEnergyModeSprite_Public_Sprite_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneIconsConfiguration>.NativeClassPtr, 100684955);
			DroneIconsConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneIconsConfiguration>.NativeClassPtr, 100684956);
		}

		// Token: 0x1700373F RID: 14143
		// (get) Token: 0x0600B010 RID: 45072 RVA: 0x00318704 File Offset: 0x00316904
		public unsafe IReadOnlyList<DroneIconsConfiguration.FuelLevelIcon> FuelLevels
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneIconsConfiguration.NativeMethodInfoPtr_get_FuelLevels_Public_get_IReadOnlyList_1_FuelLevelIcon_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<DroneIconsConfiguration.FuelLevelIcon>>(intPtr3) : null;
			}
		}

		// Token: 0x0600B011 RID: 45073 RVA: 0x00318744 File Offset: 0x00316944
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 224697, RefRangeEnd = 224704, XrefRangeStart = 224695, XrefRangeEnd = 224697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Sprite PickFuelLevelSprite(float fuelLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref fuelLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneIconsConfiguration.NativeMethodInfoPtr_PickFuelLevelSprite_Public_Sprite_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
		}

		// Token: 0x0600B012 RID: 45074 RVA: 0x00318790 File Offset: 0x00316990
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 224705, RefRangeEnd = 224706, XrefRangeStart = 224704, XrefRangeEnd = 224705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Sprite PickEnergyModeSprite(EnergyMode energyMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref energyMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneIconsConfiguration.NativeMethodInfoPtr_PickEnergyModeSprite_Public_Sprite_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
		}

		// Token: 0x0600B013 RID: 45075 RVA: 0x003187DC File Offset: 0x003169DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 224706, XrefRangeEnd = 224714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneIconsConfiguration() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneIconsConfiguration>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneIconsConfiguration.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B014 RID: 45076 RVA: 0x0005DDCF File Offset: 0x0005BFCF
		public DroneIconsConfiguration(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700373E RID: 14142
		// (get) Token: 0x0600B015 RID: 45077 RVA: 0x00318818 File Offset: 0x00316A18
		// (set) Token: 0x0600B016 RID: 45078 RVA: 0x0005DDD8 File Offset: 0x0005BFD8
		public unsafe Il2CppReferenceArray<DroneIconsConfiguration.FuelLevelIcon> _fuelLevels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneIconsConfiguration.NativeFieldInfoPtr__fuelLevels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DroneIconsConfiguration.FuelLevelIcon>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneIconsConfiguration.NativeFieldInfoPtr__fuelLevels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400734D RID: 29517
		private static readonly IntPtr NativeFieldInfoPtr__fuelLevels;

		// Token: 0x0400734E RID: 29518
		private static readonly IntPtr NativeMethodInfoPtr_get_FuelLevels_Public_get_IReadOnlyList_1_FuelLevelIcon_0;

		// Token: 0x0400734F RID: 29519
		private static readonly IntPtr NativeMethodInfoPtr_PickFuelLevelSprite_Public_Sprite_Single_0;

		// Token: 0x04007350 RID: 29520
		private static readonly IntPtr NativeMethodInfoPtr_PickEnergyModeSprite_Public_Sprite_EnergyMode_0;

		// Token: 0x04007351 RID: 29521
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001596 RID: 5526
		[Serializable]
		public sealed class FuelLevelIcon : ValueType
		{
			// Token: 0x06017668 RID: 95848 RVA: 0x00589CCC File Offset: 0x00587ECC
			// Note: this type is marked as 'beforefieldinit'.
			static FuelLevelIcon()
			{
				Il2CppClassPointerStore<DroneIconsConfiguration.FuelLevelIcon>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneIconsConfiguration>.NativeClassPtr, "FuelLevelIcon");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneIconsConfiguration.FuelLevelIcon>.NativeClassPtr);
				DroneIconsConfiguration.FuelLevelIcon.NativeFieldInfoPtr_StartAtValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneIconsConfiguration.FuelLevelIcon>.NativeClassPtr, "StartAtValue");
				DroneIconsConfiguration.FuelLevelIcon.NativeFieldInfoPtr_EnergyMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneIconsConfiguration.FuelLevelIcon>.NativeClassPtr, "EnergyMode");
				DroneIconsConfiguration.FuelLevelIcon.NativeFieldInfoPtr_LevelIcon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneIconsConfiguration.FuelLevelIcon>.NativeClassPtr, "LevelIcon");
			}

			// Token: 0x06017669 RID: 95849 RVA: 0x000C67AA File Offset: 0x000C49AA
			public FuelLevelIcon(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0601766A RID: 95850 RVA: 0x000C67B3 File Offset: 0x000C49B3
			public FuelLevelIcon() : base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneIconsConfiguration.FuelLevelIcon>.NativeClassPtr))
			{
			}

			// Token: 0x17007854 RID: 30804
			// (get) Token: 0x0601766B RID: 95851 RVA: 0x00589D34 File Offset: 0x00587F34
			// (set) Token: 0x0601766C RID: 95852 RVA: 0x000C67C5 File Offset: 0x000C49C5
			public unsafe int StartAtValue
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneIconsConfiguration.FuelLevelIcon.NativeFieldInfoPtr_StartAtValue);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneIconsConfiguration.FuelLevelIcon.NativeFieldInfoPtr_StartAtValue)) = value;
				}
			}

			// Token: 0x17007855 RID: 30805
			// (get) Token: 0x0601766D RID: 95853 RVA: 0x00589D5C File Offset: 0x00587F5C
			// (set) Token: 0x0601766E RID: 95854 RVA: 0x000C67E0 File Offset: 0x000C49E0
			public unsafe EnergyMode EnergyMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneIconsConfiguration.FuelLevelIcon.NativeFieldInfoPtr_EnergyMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneIconsConfiguration.FuelLevelIcon.NativeFieldInfoPtr_EnergyMode)) = value;
				}
			}

			// Token: 0x17007856 RID: 30806
			// (get) Token: 0x0601766F RID: 95855 RVA: 0x00589D84 File Offset: 0x00587F84
			// (set) Token: 0x06017670 RID: 95856 RVA: 0x000C67FB File Offset: 0x000C49FB
			public unsafe Sprite LevelIcon
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneIconsConfiguration.FuelLevelIcon.NativeFieldInfoPtr_LevelIcon);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneIconsConfiguration.FuelLevelIcon.NativeFieldInfoPtr_LevelIcon), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400F258 RID: 62040
			private static readonly IntPtr NativeFieldInfoPtr_StartAtValue;

			// Token: 0x0400F259 RID: 62041
			private static readonly IntPtr NativeFieldInfoPtr_EnergyMode;

			// Token: 0x0400F25A RID: 62042
			private static readonly IntPtr NativeFieldInfoPtr_LevelIcon;
		}
	}
}
