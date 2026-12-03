using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BE7 RID: 3047
	public class DroneFuelEnergyMap : ScriptableObject
	{
		// Token: 0x0600F878 RID: 63608 RVA: 0x00400258 File Offset: 0x003FE458
		// Note: this type is marked as 'beforefieldinit'.
		static DroneFuelEnergyMap()
		{
			Il2CppClassPointerStore<DroneFuelEnergyMap>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneFuelEnergyMap");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFuelEnergyMap>.NativeClassPtr);
			DroneFuelEnergyMap.NativeFieldInfoPtr_FuelTypeGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelEnergyMap>.NativeClassPtr, "FuelTypeGroup");
			DroneFuelEnergyMap.NativeFieldInfoPtr_DefaultEnergyCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelEnergyMap>.NativeClassPtr, "DefaultEnergyCurve");
			DroneFuelEnergyMap.NativeFieldInfoPtr_Map = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelEnergyMap>.NativeClassPtr, "Map");
			DroneFuelEnergyMap.NativeMethodInfoPtr_FuelToEnergy_Public_Single_IdentifiableType_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelEnergyMap>.NativeClassPtr, 100693830);
			DroneFuelEnergyMap.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelEnergyMap>.NativeClassPtr, 100693831);
		}

		// Token: 0x0600F879 RID: 63609 RVA: 0x004002EC File Offset: 0x003FE4EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316747, XrefRangeEnd = 316763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float FuelToEnergy(IdentifiableType fuelType, float currentEnergy)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(fuelType);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentEnergy;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelEnergyMap.NativeMethodInfoPtr_FuelToEnergy_Public_Single_IdentifiableType_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600F87A RID: 63610 RVA: 0x00400348 File Offset: 0x003FE548
		[CallerCount(96)]
		[CachedScanResults(RefRangeStart = 6817, RefRangeEnd = 6913, XrefRangeStart = 6817, XrefRangeEnd = 6913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneFuelEnergyMap() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFuelEnergyMap>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelEnergyMap.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F87B RID: 63611 RVA: 0x00085723 File Offset: 0x00083923
		public DroneFuelEnergyMap(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700500B RID: 20491
		// (get) Token: 0x0600F87C RID: 63612 RVA: 0x00400384 File Offset: 0x003FE584
		// (set) Token: 0x0600F87D RID: 63613 RVA: 0x0008572C File Offset: 0x0008392C
		public unsafe IdentifiableTypeGroup FuelTypeGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.NativeFieldInfoPtr_FuelTypeGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.NativeFieldInfoPtr_FuelTypeGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700500C RID: 20492
		// (get) Token: 0x0600F87E RID: 63614 RVA: 0x004003B4 File Offset: 0x003FE5B4
		// (set) Token: 0x0600F87F RID: 63615 RVA: 0x0008574B File Offset: 0x0008394B
		public unsafe AnimationCurve DefaultEnergyCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.NativeFieldInfoPtr_DefaultEnergyCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.NativeFieldInfoPtr_DefaultEnergyCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700500D RID: 20493
		// (get) Token: 0x0600F880 RID: 63616 RVA: 0x004003E4 File Offset: 0x003FE5E4
		// (set) Token: 0x0600F881 RID: 63617 RVA: 0x0008576A File Offset: 0x0008396A
		public unsafe List<DroneFuelEnergyMap.FuelEnergyEntry> Map
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.NativeFieldInfoPtr_Map);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneFuelEnergyMap.FuelEnergyEntry>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.NativeFieldInfoPtr_Map), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A143 RID: 41283
		private static readonly IntPtr NativeFieldInfoPtr_FuelTypeGroup;

		// Token: 0x0400A144 RID: 41284
		private static readonly IntPtr NativeFieldInfoPtr_DefaultEnergyCurve;

		// Token: 0x0400A145 RID: 41285
		private static readonly IntPtr NativeFieldInfoPtr_Map;

		// Token: 0x0400A146 RID: 41286
		private static readonly IntPtr NativeMethodInfoPtr_FuelToEnergy_Public_Single_IdentifiableType_Single_0;

		// Token: 0x0400A147 RID: 41287
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200177E RID: 6014
		[Serializable]
		public class FuelEnergyEntry : Il2CppSystem.Object
		{
			// Token: 0x060192F9 RID: 103161 RVA: 0x005E2488 File Offset: 0x005E0688
			// Note: this type is marked as 'beforefieldinit'.
			static FuelEnergyEntry()
			{
				Il2CppClassPointerStore<DroneFuelEnergyMap.FuelEnergyEntry>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFuelEnergyMap>.NativeClassPtr, "FuelEnergyEntry");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFuelEnergyMap.FuelEnergyEntry>.NativeClassPtr);
				DroneFuelEnergyMap.FuelEnergyEntry.NativeFieldInfoPtr_FuelType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelEnergyMap.FuelEnergyEntry>.NativeClassPtr, "FuelType");
				DroneFuelEnergyMap.FuelEnergyEntry.NativeFieldInfoPtr_EnergyCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelEnergyMap.FuelEnergyEntry>.NativeClassPtr, "EnergyCurve");
				DroneFuelEnergyMap.FuelEnergyEntry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelEnergyMap.FuelEnergyEntry>.NativeClassPtr, 100693832);
			}

			// Token: 0x060192FA RID: 103162 RVA: 0x005E24F0 File Offset: 0x005E06F0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe FuelEnergyEntry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFuelEnergyMap.FuelEnergyEntry>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelEnergyMap.FuelEnergyEntry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060192FB RID: 103163 RVA: 0x000D2A37 File Offset: 0x000D0C37
			public FuelEnergyEntry(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080E3 RID: 32995
			// (get) Token: 0x060192FC RID: 103164 RVA: 0x005E252C File Offset: 0x005E072C
			// (set) Token: 0x060192FD RID: 103165 RVA: 0x000D2A40 File Offset: 0x000D0C40
			public unsafe IdentifiableType FuelType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.FuelEnergyEntry.NativeFieldInfoPtr_FuelType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.FuelEnergyEntry.NativeFieldInfoPtr_FuelType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080E4 RID: 32996
			// (get) Token: 0x060192FE RID: 103166 RVA: 0x005E255C File Offset: 0x005E075C
			// (set) Token: 0x060192FF RID: 103167 RVA: 0x000D2A5F File Offset: 0x000D0C5F
			public unsafe AnimationCurve EnergyCurve
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.FuelEnergyEntry.NativeFieldInfoPtr_EnergyCurve);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.FuelEnergyEntry.NativeFieldInfoPtr_EnergyCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010464 RID: 66660
			private static readonly IntPtr NativeFieldInfoPtr_FuelType;

			// Token: 0x04010465 RID: 66661
			private static readonly IntPtr NativeFieldInfoPtr_EnergyCurve;

			// Token: 0x04010466 RID: 66662
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200177F RID: 6015
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.DroneFuelEnergyMap+<>c__DisplayClass4_0")]
		public sealed class __c__DisplayClass4_0 : Il2CppSystem.Object
		{
			// Token: 0x06019300 RID: 103168 RVA: 0x005E258C File Offset: 0x005E078C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass4_0()
			{
				Il2CppClassPointerStore<DroneFuelEnergyMap.__c__DisplayClass4_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFuelEnergyMap>.NativeClassPtr, "<>c__DisplayClass4_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFuelEnergyMap.__c__DisplayClass4_0>.NativeClassPtr);
				DroneFuelEnergyMap.__c__DisplayClass4_0.NativeFieldInfoPtr_fuelType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFuelEnergyMap.__c__DisplayClass4_0>.NativeClassPtr, "fuelType");
				DroneFuelEnergyMap.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelEnergyMap.__c__DisplayClass4_0>.NativeClassPtr, 100693833);
				DroneFuelEnergyMap.__c__DisplayClass4_0.NativeMethodInfoPtr__FuelToEnergy_b__0_Internal_Boolean_FuelEnergyEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFuelEnergyMap.__c__DisplayClass4_0>.NativeClassPtr, 100693834);
			}

			// Token: 0x06019301 RID: 103169 RVA: 0x005E25F4 File Offset: 0x005E07F4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass4_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFuelEnergyMap.__c__DisplayClass4_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelEnergyMap.__c__DisplayClass4_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019302 RID: 103170 RVA: 0x005E2630 File Offset: 0x005E0830
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 316742, XrefRangeEnd = 316747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FuelToEnergy_b__0(DroneFuelEnergyMap.FuelEnergyEntry entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFuelEnergyMap.__c__DisplayClass4_0.NativeMethodInfoPtr__FuelToEnergy_b__0_Internal_Boolean_FuelEnergyEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019303 RID: 103171 RVA: 0x000D2A7E File Offset: 0x000D0C7E
			public __c__DisplayClass4_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080E5 RID: 32997
			// (get) Token: 0x06019304 RID: 103172 RVA: 0x005E2680 File Offset: 0x005E0880
			// (set) Token: 0x06019305 RID: 103173 RVA: 0x000D2A87 File Offset: 0x000D0C87
			public unsafe IdentifiableType fuelType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.__c__DisplayClass4_0.NativeFieldInfoPtr_fuelType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFuelEnergyMap.__c__DisplayClass4_0.NativeFieldInfoPtr_fuelType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010467 RID: 66663
			private static readonly IntPtr NativeFieldInfoPtr_fuelType;

			// Token: 0x04010468 RID: 66664
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010469 RID: 66665
			private static readonly IntPtr NativeMethodInfoPtr__FuelToEnergy_b__0_Internal_Boolean_FuelEnergyEntry_0;
		}
	}
}
