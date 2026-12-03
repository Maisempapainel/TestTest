using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BEB RID: 3051
	public class DroneRanchDataProvider : MonoBehaviour
	{
		// Token: 0x0600F899 RID: 63641 RVA: 0x00400B68 File Offset: 0x003FED68
		// Note: this type is marked as 'beforefieldinit'.
		static DroneRanchDataProvider()
		{
			Il2CppClassPointerStore<DroneRanchDataProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneRanchDataProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneRanchDataProvider>.NativeClassPtr);
			DroneRanchDataProvider.NativeFieldInfoPtr_Graph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRanchDataProvider>.NativeClassPtr, "Graph");
			DroneRanchDataProvider.NativeFieldInfoPtr_RanchMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRanchDataProvider>.NativeClassPtr, "RanchMetadata");
			DroneRanchDataProvider.NativeFieldInfoPtr_Cells = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRanchDataProvider>.NativeClassPtr, "Cells");
			DroneRanchDataProvider.NativeFieldInfoPtr_RanchMainRegion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneRanchDataProvider>.NativeClassPtr, "RanchMainRegion");
			DroneRanchDataProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneRanchDataProvider>.NativeClassPtr, 100693852);
		}

		// Token: 0x0600F89A RID: 63642 RVA: 0x00400BFC File Offset: 0x003FEDFC
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneRanchDataProvider() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneRanchDataProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneRanchDataProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600F89B RID: 63643 RVA: 0x000857DE File Offset: 0x000839DE
		public DroneRanchDataProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005010 RID: 20496
		// (get) Token: 0x0600F89C RID: 63644 RVA: 0x00400C38 File Offset: 0x003FEE38
		// (set) Token: 0x0600F89D RID: 63645 RVA: 0x000857E7 File Offset: 0x000839E7
		public unsafe RanchDroneNavGraph Graph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRanchDataProvider.NativeFieldInfoPtr_Graph);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneNavGraph>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRanchDataProvider.NativeFieldInfoPtr_Graph), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005011 RID: 20497
		// (get) Token: 0x0600F89E RID: 63646 RVA: 0x00400C68 File Offset: 0x003FEE68
		// (set) Token: 0x0600F89F RID: 63647 RVA: 0x00085806 File Offset: 0x00083A06
		public unsafe RanchMetadata RanchMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRanchDataProvider.NativeFieldInfoPtr_RanchMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRanchDataProvider.NativeFieldInfoPtr_RanchMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005012 RID: 20498
		// (get) Token: 0x0600F8A0 RID: 63648 RVA: 0x00400C98 File Offset: 0x003FEE98
		// (set) Token: 0x0600F8A1 RID: 63649 RVA: 0x00085825 File Offset: 0x00083A25
		public unsafe List<CellDirector> Cells
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRanchDataProvider.NativeFieldInfoPtr_Cells);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<CellDirector>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRanchDataProvider.NativeFieldInfoPtr_Cells), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005013 RID: 20499
		// (get) Token: 0x0600F8A2 RID: 63650 RVA: 0x00400CC8 File Offset: 0x003FEEC8
		// (set) Token: 0x0600F8A3 RID: 63651 RVA: 0x00085844 File Offset: 0x00083A44
		public unsafe Region RanchMainRegion
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRanchDataProvider.NativeFieldInfoPtr_RanchMainRegion);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Region>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneRanchDataProvider.NativeFieldInfoPtr_RanchMainRegion), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A157 RID: 41303
		private static readonly IntPtr NativeFieldInfoPtr_Graph;

		// Token: 0x0400A158 RID: 41304
		private static readonly IntPtr NativeFieldInfoPtr_RanchMetadata;

		// Token: 0x0400A159 RID: 41305
		private static readonly IntPtr NativeFieldInfoPtr_Cells;

		// Token: 0x0400A15A RID: 41306
		private static readonly IntPtr NativeFieldInfoPtr_RanchMainRegion;

		// Token: 0x0400A15B RID: 41307
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
