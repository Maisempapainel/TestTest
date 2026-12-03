using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BE5 RID: 3045
	public class DroneEnergyLevelConfig : ScriptableObject
	{
		// Token: 0x0600F855 RID: 63573 RVA: 0x003FFC94 File Offset: 0x003FDE94
		// Note: this type is marked as 'beforefieldinit'.
		static DroneEnergyLevelConfig()
		{
			Il2CppClassPointerStore<DroneEnergyLevelConfig>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneEnergyLevelConfig");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneEnergyLevelConfig>.NativeClassPtr);
			DroneEnergyLevelConfig.NativeFieldInfoPtr_EnergyModeThresholdsSorted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneEnergyLevelConfig>.NativeClassPtr, "EnergyModeThresholdsSorted");
			DroneEnergyLevelConfig.NativeMethodInfoPtr_GetEnergyMode_Public_EnergyMode_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneEnergyLevelConfig>.NativeClassPtr, 100693821);
			DroneEnergyLevelConfig.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneEnergyLevelConfig>.NativeClassPtr, 100693822);
		}

		// Token: 0x0600F856 RID: 63574 RVA: 0x003FFD00 File Offset: 0x003FDF00
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 316634, RefRangeEnd = 316638, XrefRangeStart = 316630, XrefRangeEnd = 316634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnergyMode GetEnergyMode(float energyLevel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref energyLevel;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneEnergyLevelConfig.NativeMethodInfoPtr_GetEnergyMode_Public_EnergyMode_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F857 RID: 63575 RVA: 0x003FFD4C File Offset: 0x003FDF4C
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneEnergyLevelConfig() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneEnergyLevelConfig>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneEnergyLevelConfig.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F858 RID: 63576 RVA: 0x000855AE File Offset: 0x000837AE
		public DroneEnergyLevelConfig(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004FFF RID: 20479
		// (get) Token: 0x0600F859 RID: 63577 RVA: 0x003FFD88 File Offset: 0x003FDF88
		// (set) Token: 0x0600F85A RID: 63578 RVA: 0x000855B7 File Offset: 0x000837B7
		public unsafe List<DroneEnergyLevelConfig.EnergyModeEntry> EnergyModeThresholdsSorted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneEnergyLevelConfig.NativeFieldInfoPtr_EnergyModeThresholdsSorted);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneEnergyLevelConfig.EnergyModeEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneEnergyLevelConfig.NativeFieldInfoPtr_EnergyModeThresholdsSorted), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A130 RID: 41264
		private static readonly IntPtr NativeFieldInfoPtr_EnergyModeThresholdsSorted;

		// Token: 0x0400A131 RID: 41265
		private static readonly IntPtr NativeMethodInfoPtr_GetEnergyMode_Public_EnergyMode_Single_0;

		// Token: 0x0400A132 RID: 41266
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200177D RID: 6013
		[Serializable]
		public class EnergyModeEntry : Il2CppSystem.Object
		{
			// Token: 0x060192F2 RID: 103154 RVA: 0x005E2394 File Offset: 0x005E0594
			// Note: this type is marked as 'beforefieldinit'.
			static EnergyModeEntry()
			{
				Il2CppClassPointerStore<DroneEnergyLevelConfig.EnergyModeEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneEnergyLevelConfig>.NativeClassPtr, "EnergyModeEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneEnergyLevelConfig.EnergyModeEntry>.NativeClassPtr);
				DroneEnergyLevelConfig.EnergyModeEntry.NativeFieldInfoPtr_EnergyMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneEnergyLevelConfig.EnergyModeEntry>.NativeClassPtr, "EnergyMode");
				DroneEnergyLevelConfig.EnergyModeEntry.NativeFieldInfoPtr_Threshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneEnergyLevelConfig.EnergyModeEntry>.NativeClassPtr, "Threshold");
				DroneEnergyLevelConfig.EnergyModeEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneEnergyLevelConfig.EnergyModeEntry>.NativeClassPtr, 100693823);
			}

			// Token: 0x060192F3 RID: 103155 RVA: 0x005E23FC File Offset: 0x005E05FC
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EnergyModeEntry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneEnergyLevelConfig.EnergyModeEntry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneEnergyLevelConfig.EnergyModeEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192F4 RID: 103156 RVA: 0x000D29F8 File Offset: 0x000D0BF8
			public EnergyModeEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080E1 RID: 32993
			// (get) Token: 0x060192F5 RID: 103157 RVA: 0x005E2438 File Offset: 0x005E0638
			// (set) Token: 0x060192F6 RID: 103158 RVA: 0x000D2A01 File Offset: 0x000D0C01
			public unsafe EnergyMode EnergyMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneEnergyLevelConfig.EnergyModeEntry.NativeFieldInfoPtr_EnergyMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneEnergyLevelConfig.EnergyModeEntry.NativeFieldInfoPtr_EnergyMode)) = value;
				}
			}

			// Token: 0x170080E2 RID: 32994
			// (get) Token: 0x060192F7 RID: 103159 RVA: 0x005E2460 File Offset: 0x005E0660
			// (set) Token: 0x060192F8 RID: 103160 RVA: 0x000D2A1C File Offset: 0x000D0C1C
			public unsafe float Threshold
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneEnergyLevelConfig.EnergyModeEntry.NativeFieldInfoPtr_Threshold);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneEnergyLevelConfig.EnergyModeEntry.NativeFieldInfoPtr_Threshold)) = value;
				}
			}

			// Token: 0x04010461 RID: 66657
			private static readonly IntPtr NativeFieldInfoPtr_EnergyMode;

			// Token: 0x04010462 RID: 66658
			private static readonly IntPtr NativeFieldInfoPtr_Threshold;

			// Token: 0x04010463 RID: 66659
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
