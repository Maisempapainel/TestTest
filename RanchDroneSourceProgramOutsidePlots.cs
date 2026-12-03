using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C3D RID: 3133
	public class RanchDroneSourceProgramOutsidePlots : RanchDroneSourceProgramDynamic
	{
		// Token: 0x060101E8 RID: 66024 RVA: 0x0041FD14 File Offset: 0x0041DF14
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneSourceProgramOutsidePlots()
		{
			Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneSourceProgramOutsidePlots");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots>.NativeClassPtr);
			RanchDroneSourceProgramOutsidePlots.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IdentifiableTypeGroup_IdentifiableType_IEnumerable_1_GameObjectActorModelIdentifiableIndex_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots>.NativeClassPtr, 100695025);
			RanchDroneSourceProgramOutsidePlots.NativeMethodInfoPtr_SourcePredicate_Protected_Virtual_Boolean_LandPlotMetadata_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots>.NativeClassPtr, 100695026);
		}

		// Token: 0x060101E9 RID: 66025 RVA: 0x0041FD6C File Offset: 0x0041DF6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325367, XrefRangeEnd = 325383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneSourceProgramOutsidePlots(RanchDrone drone, TimeDirector timeDir, RanchMetadata ranchMetadata, RanchDroneMove moveController, DroneStationGadgetModel stationModel, IdentifiableTypeGroup plortGroup, IdentifiableType sprinkleType, IEnumerable<GameObjectActorModelIdentifiableIndex> cellObjIndices) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(timeDir);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ranchMetadata);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(moveController);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(stationModel);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(plortGroup);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprinkleType);
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cellObjIndices);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramOutsidePlots.NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IdentifiableTypeGroup_IdentifiableType_IEnumerable_1_GameObjectActorModelIdentifiableIndex_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060101EA RID: 66026 RVA: 0x0041FE3C File Offset: 0x0041E03C
		[CallerCount(0)]
		public unsafe override bool SourcePredicate(RanchMetadata.LandPlotMetadata metadata, GameObject source)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(metadata);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RanchDroneSourceProgramOutsidePlots.NativeMethodInfoPtr_SourcePredicate_Protected_Virtual_Boolean_LandPlotMetadata_GameObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060101EB RID: 66027 RVA: 0x0008A910 File Offset: 0x00088B10
		public RanchDroneSourceProgramOutsidePlots(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x0400A773 RID: 42867
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RanchDrone_TimeDirector_RanchMetadata_RanchDroneMove_DroneStationGadgetModel_IdentifiableTypeGroup_IdentifiableType_IEnumerable_1_GameObjectActorModelIdentifiableIndex_0;

		// Token: 0x0400A774 RID: 42868
		private static readonly IntPtr NativeMethodInfoPtr_SourcePredicate_Protected_Virtual_Boolean_LandPlotMetadata_GameObject_0;

		// Token: 0x020017ED RID: 6125
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneSourceProgramOutsidePlots+<>c__DisplayClass0_0")]
		public sealed class __c__DisplayClass0_0 : Il2CppSystem.Object
		{
			// Token: 0x060196D7 RID: 104151 RVA: 0x005EDAD0 File Offset: 0x005EBCD0
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass0_0()
			{
				Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots>.NativeClassPtr, "<>c__DisplayClass0_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0>.NativeClassPtr);
				RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0.NativeFieldInfoPtr_plortGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0>.NativeClassPtr, "plortGroup");
				RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0.NativeFieldInfoPtr_sprinkleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0>.NativeClassPtr, "sprinkleType");
				RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0>.NativeClassPtr, 100695027);
				RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0>.NativeClassPtr, 100695028);
			}

			// Token: 0x060196D8 RID: 104152 RVA: 0x005EDB4C File Offset: 0x005EBD4C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass0_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060196D9 RID: 104153 RVA: 0x005EDB88 File Offset: 0x005EBD88
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 325366, XrefRangeEnd = 325367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__0(DroneTaskTarget target)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0.NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060196DA RID: 104154 RVA: 0x000D47DC File Offset: 0x000D29DC
			public __c__DisplayClass0_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170081E4 RID: 33252
			// (get) Token: 0x060196DB RID: 104155 RVA: 0x005EDBD8 File Offset: 0x005EBDD8
			// (set) Token: 0x060196DC RID: 104156 RVA: 0x000D47E5 File Offset: 0x000D29E5
			public unsafe IdentifiableTypeGroup plortGroup
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0.NativeFieldInfoPtr_plortGroup);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0.NativeFieldInfoPtr_plortGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170081E5 RID: 33253
			// (get) Token: 0x060196DD RID: 104157 RVA: 0x005EDC08 File Offset: 0x005EBE08
			// (set) Token: 0x060196DE RID: 104158 RVA: 0x000D4804 File Offset: 0x000D2A04
			public unsafe IdentifiableType sprinkleType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0.NativeFieldInfoPtr_sprinkleType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneSourceProgramOutsidePlots.__c__DisplayClass0_0.NativeFieldInfoPtr_sprinkleType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040106DA RID: 67290
			private static readonly IntPtr NativeFieldInfoPtr_plortGroup;

			// Token: 0x040106DB RID: 67291
			private static readonly IntPtr NativeFieldInfoPtr_sprinkleType;

			// Token: 0x040106DC RID: 67292
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040106DD RID: 67293
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__0_Internal_Boolean_DroneTaskTarget_0;
		}
	}
}
