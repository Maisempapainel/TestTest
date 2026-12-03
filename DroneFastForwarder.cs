using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200006B RID: 107
	public static class DroneFastForwarder : Il2CppSystem.Object
	{
		// Token: 0x06000969 RID: 2409 RVA: 0x000FCF1C File Offset: 0x000FB11C
		// Note: this type is marked as 'beforefieldinit'.
		static DroneFastForwarder()
		{
			Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "DroneFastForwarder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr);
			DroneFastForwarder.NativeFieldInfoPtr_GATHER_GROUPS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, "GATHER_GROUPS");
			DroneFastForwarder.NativeFieldInfoPtr_ACTIVE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, "ACTIVE");
			DroneFastForwarder.NativeFieldInfoPtr_coinsPopup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, "coinsPopup");
			DroneFastForwarder.NativeMethodInfoPtr_FastForward_Pre_Public_Static_Void_RanchCellFastForwarder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, 100664414);
			DroneFastForwarder.NativeMethodInfoPtr_FastForward_Post_Public_Static_Void_RanchCellFastForwarder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, 100664415);
			DroneFastForwarder.NativeMethodInfoPtr_FastForward_Public_Static_Void_RanchDrone_Double_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, 100664416);
			DroneFastForwarder.NativeMethodInfoPtr_FastForwardGatherDeposit_Private_Static_Void_RanchDrone_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, 100664417);
			DroneFastForwarder.NativeMethodInfoPtr_FastForwardGatherDeposit_Private_Static_Int32_GatherDepositMode_RanchDrone_RanchDroneProgramPlexer_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, 100664418);
			DroneFastForwarder.NativeMethodInfoPtr_FastForward_Deposit_Private_Static_Boolean_RanchDrone_RanchDroneProgramPlexer_GatherGroup_Double_byref_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, 100664419);
			DroneFastForwarder.NativeMethodInfoPtr_GetCatchUpActionTime_Public_Static_Single_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, 100664420);
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x000FD014 File Offset: 0x000FB214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41419, XrefRangeEnd = 41441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FastForward_Pre(RanchCellFastForwarder source)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.NativeMethodInfoPtr_FastForward_Pre_Public_Static_Void_RanchCellFastForwarder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x000FD04C File Offset: 0x000FB24C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41441, XrefRangeEnd = 41460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FastForward_Post(RanchCellFastForwarder source)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(source);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.NativeMethodInfoPtr_FastForward_Post_Public_Static_Void_RanchCellFastForwarder_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x000FD084 File Offset: 0x000FB284
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 41491, RefRangeEnd = 41492, XrefRangeStart = 41460, XrefRangeEnd = 41491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FastForward(RanchDrone drone, double startTime, double endTime)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref startTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.NativeMethodInfoPtr_FastForward_Public_Static_Void_RanchDrone_Double_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x000FD0D8 File Offset: 0x000FB2D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41492, XrefRangeEnd = 41496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FastForwardGatherDeposit(RanchDrone drone, double endTime, ref double remainingTime)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &remainingTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.NativeMethodInfoPtr_FastForwardGatherDeposit_Private_Static_Void_RanchDrone_Double_byref_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x000FD12C File Offset: 0x000FB32C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 41571, RefRangeEnd = 41573, XrefRangeStart = 41496, XrefRangeEnd = 41571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int FastForwardGatherDeposit(DroneFastForwarder.GatherDepositMode mode, RanchDrone drone, RanchDroneProgramPlexer program, double endTime, ref double remainingTime)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref mode;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(program);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &remainingTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.NativeMethodInfoPtr_FastForwardGatherDeposit_Private_Static_Int32_GatherDepositMode_RanchDrone_RanchDroneProgramPlexer_Double_byref_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x000FD1AC File Offset: 0x000FB3AC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 41603, RefRangeEnd = 41606, XrefRangeStart = 41573, XrefRangeEnd = 41603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FastForward_Deposit(RanchDrone drone, RanchDroneProgramPlexer program, DroneFastForwarder.GatherGroup group, double endTime, ref double remainingTime)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(drone);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(program);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(group);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref endTime;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &remainingTime;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.NativeMethodInfoPtr_FastForward_Deposit_Private_Static_Boolean_RanchDrone_RanchDroneProgramPlexer_GatherGroup_Double_byref_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x000FD230 File Offset: 0x000FB430
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 41606, RefRangeEnd = 41607, XrefRangeStart = 41606, XrefRangeEnd = 41606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetCatchUpActionTime(EnergyMode mode)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref mode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.NativeMethodInfoPtr_GetCatchUpActionTime_Public_Static_Single_EnergyMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x00006900 File Offset: 0x00004B00
		public DroneFastForwarder(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x000FD270 File Offset: 0x000FB470
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x00006909 File Offset: 0x00004B09
		public unsafe static List<DroneFastForwarder.GatherGroup> GATHER_GROUPS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DroneFastForwarder.NativeFieldInfoPtr_GATHER_GROUPS, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DroneFastForwarder.GatherGroup>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneFastForwarder.NativeFieldInfoPtr_GATHER_GROUPS, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x000FD298 File Offset: 0x000FB498
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x0000691B File Offset: 0x00004B1B
		public unsafe static HashSet<GameObject> ACTIVE
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DroneFastForwarder.NativeFieldInfoPtr_ACTIVE, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<GameObject>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneFastForwarder.NativeFieldInfoPtr_ACTIVE, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x000FD2C0 File Offset: 0x000FB4C0
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x0000692D File Offset: 0x00004B2D
		public unsafe static int coinsPopup
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(DroneFastForwarder.NativeFieldInfoPtr_coinsPopup, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DroneFastForwarder.NativeFieldInfoPtr_coinsPopup, (void*)(&value));
			}
		}

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeFieldInfoPtr_GATHER_GROUPS;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeFieldInfoPtr_ACTIVE;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeFieldInfoPtr_coinsPopup;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Pre_Public_Static_Void_RanchCellFastForwarder_0;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Post_Public_Static_Void_RanchCellFastForwarder_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Public_Static_Void_RanchDrone_Double_Double_0;

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeMethodInfoPtr_FastForwardGatherDeposit_Private_Static_Void_RanchDrone_Double_byref_Double_0;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeMethodInfoPtr_FastForwardGatherDeposit_Private_Static_Int32_GatherDepositMode_RanchDrone_RanchDroneProgramPlexer_Double_byref_Double_0;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeMethodInfoPtr_FastForward_Deposit_Private_Static_Boolean_RanchDrone_RanchDroneProgramPlexer_GatherGroup_Double_byref_Double_0;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeMethodInfoPtr_GetCatchUpActionTime_Public_Static_Single_EnergyMode_0;

		// Token: 0x02000F3A RID: 3898
		[OriginalName("Assembly-CSharp.dll", "", "GatherDepositMode")]
		public enum GatherDepositMode
		{
			// Token: 0x0400CE22 RID: 52770
			SINGLE,
			// Token: 0x0400CE23 RID: 52771
			MULTIPLE
		}

		// Token: 0x02000F3B RID: 3899
		public class GatherGroup : Il2CppSystem.Object
		{
			// Token: 0x06013F14 RID: 81684 RVA: 0x004E1BA8 File Offset: 0x004DFDA8
			// Note: this type is marked as 'beforefieldinit'.
			static GatherGroup()
			{
				Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, "GatherGroup");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr);
				DroneFastForwarder.GatherGroup.NativeFieldInfoPtr_BLACKLIST = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, "BLACKLIST");
				DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_get_id_Public_Abstract_Virtual_New_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, 100664422);
				DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_get_count_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, 100664423);
				DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_get_overflow_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, 100664424);
				DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_Decrement_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, 100664425);
				DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, 100664426);
				DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_FilterBasedOnTime_Public_Virtual_New_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, 100664427);
				DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_Any_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, 100664428);
				DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_None_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, 100664429);
				DroneFastForwarder.GatherGroup.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, 100664430);
			}

			// Token: 0x17006733 RID: 26419
			// (get) Token: 0x06013F15 RID: 81685 RVA: 0x004E1C9C File Offset: 0x004DFE9C
			public unsafe virtual IdentifiableType id
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_get_id_Public_Abstract_Virtual_New_get_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
				}
			}

			// Token: 0x17006734 RID: 26420
			// (get) Token: 0x06013F16 RID: 81686 RVA: 0x004E1CE8 File Offset: 0x004DFEE8
			public unsafe virtual int count
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_get_count_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17006735 RID: 26421
			// (get) Token: 0x06013F17 RID: 81687 RVA: 0x004E1D30 File Offset: 0x004DFF30
			public unsafe virtual bool overflow
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_get_overflow_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06013F18 RID: 81688 RVA: 0x004E1D78 File Offset: 0x004DFF78
			[CallerCount(0)]
			public unsafe virtual void Decrement(int decrement)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref decrement;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_Decrement_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F19 RID: 81689 RVA: 0x004E1DC4 File Offset: 0x004DFFC4
			[CallerCount(0)]
			public unsafe virtual void Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F1A RID: 81690 RVA: 0x004E1E00 File Offset: 0x004E0000
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual void FilterBasedOnTime(double atTime)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref atTime;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_FilterBasedOnTime_Public_Virtual_New_Void_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F1B RID: 81691 RVA: 0x004E1E4C File Offset: 0x004E004C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 41358, RefRangeEnd = 41359, XrefRangeStart = 41358, XrefRangeEnd = 41358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool Any()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_Any_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06013F1C RID: 81692 RVA: 0x004E1E88 File Offset: 0x004E0088
			[CallerCount(0)]
			public unsafe bool None()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.GatherGroup.NativeMethodInfoPtr_None_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06013F1D RID: 81693 RVA: 0x004E1EC4 File Offset: 0x004E00C4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GatherGroup() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.GatherGroup.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F1E RID: 81694 RVA: 0x000ABBF3 File Offset: 0x000A9DF3
			public GatherGroup(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006732 RID: 26418
			// (get) Token: 0x06013F1F RID: 81695 RVA: 0x004E1F00 File Offset: 0x004E0100
			// (set) Token: 0x06013F20 RID: 81696 RVA: 0x000ABBFC File Offset: 0x000A9DFC
			public unsafe static HashSet<GameObject> BLACKLIST
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneFastForwarder.GatherGroup.NativeFieldInfoPtr_BLACKLIST, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<GameObject>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneFastForwarder.GatherGroup.NativeFieldInfoPtr_BLACKLIST, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CE24 RID: 52772
			private static readonly IntPtr NativeFieldInfoPtr_BLACKLIST;

			// Token: 0x0400CE25 RID: 52773
			private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_Abstract_Virtual_New_get_IdentifiableType_0;

			// Token: 0x0400CE26 RID: 52774
			private static readonly IntPtr NativeMethodInfoPtr_get_count_Public_Abstract_Virtual_New_get_Int32_0;

			// Token: 0x0400CE27 RID: 52775
			private static readonly IntPtr NativeMethodInfoPtr_get_overflow_Public_Abstract_Virtual_New_get_Boolean_0;

			// Token: 0x0400CE28 RID: 52776
			private static readonly IntPtr NativeMethodInfoPtr_Decrement_Public_Abstract_Virtual_New_Void_Int32_0;

			// Token: 0x0400CE29 RID: 52777
			private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Abstract_Virtual_New_Void_0;

			// Token: 0x0400CE2A RID: 52778
			private static readonly IntPtr NativeMethodInfoPtr_FilterBasedOnTime_Public_Virtual_New_Void_Double_0;

			// Token: 0x0400CE2B RID: 52779
			private static readonly IntPtr NativeMethodInfoPtr_Any_Public_Boolean_0;

			// Token: 0x0400CE2C RID: 52780
			private static readonly IntPtr NativeMethodInfoPtr_None_Public_Boolean_0;

			// Token: 0x0400CE2D RID: 52781
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

			// Token: 0x02001997 RID: 6551
			public class Dynamic : DroneFastForwarder.GatherGroup
			{
				// Token: 0x0601A5FC RID: 108028 RVA: 0x006194A0 File Offset: 0x006176A0
				// Note: this type is marked as 'beforefieldinit'.
				static Dynamic()
				{
					Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, "Dynamic");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr);
					DroneFastForwarder.GatherGroup.Dynamic.NativeFieldInfoPtr_sources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr, "sources");
					DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_get_id_Public_Virtual_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr, 100664432);
					DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_get_count_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr, 100664433);
					DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_get_overflow_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr, 100664434);
					DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr, 100664435);
					DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_FilterBasedOnTime_Public_Virtual_Void_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr, 100664436);
					DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_Decrement_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr, 100664437);
					DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr, 100664438);
					DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_FastForwardPredicate_Protected_Static_Boolean_Double_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr, 100664439);
				}

				// Token: 0x170085F8 RID: 34296
				// (get) Token: 0x0601A5FD RID: 108029 RVA: 0x00619580 File Offset: 0x00617780
				public unsafe override IdentifiableType id
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41219, XrefRangeEnd = 41222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_get_id_Public_Virtual_get_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
					}
				}

				// Token: 0x170085F9 RID: 34297
				// (get) Token: 0x0601A5FE RID: 108030 RVA: 0x006195CC File Offset: 0x006177CC
				public unsafe override int count
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41222, XrefRangeEnd = 41223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_get_count_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x170085FA RID: 34298
				// (get) Token: 0x0601A5FF RID: 108031 RVA: 0x00619614 File Offset: 0x00617814
				public unsafe override bool overflow
				{
					[CallerCount(228)]
					[CachedScanResults(RefRangeStart = 39905, RefRangeEnd = 40133, XrefRangeStart = 39905, XrefRangeEnd = 40133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_get_overflow_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x0601A600 RID: 108032 RVA: 0x0061965C File Offset: 0x0061785C
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 41250, RefRangeEnd = 41251, XrefRangeStart = 41223, XrefRangeEnd = 41250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Dynamic(IEnumerable<Identifiable> sources) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr))
				{
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sources);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A601 RID: 108033 RVA: 0x006196A8 File Offset: 0x006178A8
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41251, XrefRangeEnd = 41281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void FilterBasedOnTime(double atTime)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = ref atTime;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_FilterBasedOnTime_Public_Virtual_Void_Double_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A602 RID: 108034 RVA: 0x006196F4 File Offset: 0x006178F4
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41281, XrefRangeEnd = 41295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void Decrement(int decrement)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = ref decrement;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_Decrement_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A603 RID: 108035 RVA: 0x00619740 File Offset: 0x00617940
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41295, XrefRangeEnd = 41321, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A604 RID: 108036 RVA: 0x0061977C File Offset: 0x0061797C
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41321, XrefRangeEnd = 41333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe static bool FastForwardPredicate(double atTime, GameObject obj)
				{
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
					*ptr = ref atTime;
					ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(obj);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.GatherGroup.Dynamic.NativeMethodInfoPtr_FastForwardPredicate_Protected_Static_Boolean_Double_GameObject_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}

				// Token: 0x0601A605 RID: 108037 RVA: 0x000DC27F File Offset: 0x000DA47F
				public Dynamic(IntPtr pointer) : base(pointer)
				{
				}

				// Token: 0x170085F7 RID: 34295
				// (get) Token: 0x0601A606 RID: 108038 RVA: 0x006197CC File Offset: 0x006179CC
				// (set) Token: 0x0601A607 RID: 108039 RVA: 0x000DC288 File Offset: 0x000DA488
				public unsafe List<Identifiable> sources
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.GatherGroup.Dynamic.NativeFieldInfoPtr_sources);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Identifiable>>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.GatherGroup.Dynamic.NativeFieldInfoPtr_sources), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0401102A RID: 69674
				private static readonly IntPtr NativeFieldInfoPtr_sources;

				// Token: 0x0401102B RID: 69675
				private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_Virtual_get_IdentifiableType_0;

				// Token: 0x0401102C RID: 69676
				private static readonly IntPtr NativeMethodInfoPtr_get_count_Public_Virtual_get_Int32_0;

				// Token: 0x0401102D RID: 69677
				private static readonly IntPtr NativeMethodInfoPtr_get_overflow_Public_Virtual_get_Boolean_0;

				// Token: 0x0401102E RID: 69678
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IEnumerable_1_Identifiable_0;

				// Token: 0x0401102F RID: 69679
				private static readonly IntPtr NativeMethodInfoPtr_FilterBasedOnTime_Public_Virtual_Void_Double_0;

				// Token: 0x04011030 RID: 69680
				private static readonly IntPtr NativeMethodInfoPtr_Decrement_Public_Virtual_Void_Int32_0;

				// Token: 0x04011031 RID: 69681
				private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;

				// Token: 0x04011032 RID: 69682
				private static readonly IntPtr NativeMethodInfoPtr_FastForwardPredicate_Protected_Static_Boolean_Double_GameObject_0;

				// Token: 0x020019CE RID: 6606
				[ObfuscatedName("DroneFastForwarder+GatherGroup+Dynamic+<>c")]
				[Serializable]
				public sealed class __c : Il2CppSystem.Object
				{
					// Token: 0x0601A806 RID: 108550 RVA: 0x0061FAB8 File Offset: 0x0061DCB8
					// Note: this type is marked as 'beforefieldinit'.
					static __c()
					{
						Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic>.NativeClassPtr, "<>c");
						IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic.__c>.NativeClassPtr);
						DroneFastForwarder.GatherGroup.Dynamic.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic.__c>.NativeClassPtr, "<>9");
						DroneFastForwarder.GatherGroup.Dynamic.__c.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic.__c>.NativeClassPtr, "<>9__6_0");
						DroneFastForwarder.GatherGroup.Dynamic.__c.NativeFieldInfoPtr___9__9_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic.__c>.NativeClassPtr, "<>9__9_0");
						DroneFastForwarder.GatherGroup.Dynamic.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic.__c>.NativeClassPtr, 100664441);
						DroneFastForwarder.GatherGroup.Dynamic.__c.NativeMethodInfoPtr___ctor_b__6_0_Internal_Boolean_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic.__c>.NativeClassPtr, 100664442);
						DroneFastForwarder.GatherGroup.Dynamic.__c.NativeMethodInfoPtr__Dispose_b__9_0_Internal_GameObject_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic.__c>.NativeClassPtr, 100664443);
					}

					// Token: 0x0601A807 RID: 108551 RVA: 0x0061FB5C File Offset: 0x0061DD5C
					[CallerCount(3616)]
					[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Dynamic.__c>.NativeClassPtr))
					{
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.GatherGroup.Dynamic.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}

					// Token: 0x0601A808 RID: 108552 RVA: 0x0061FB98 File Offset: 0x0061DD98
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41208, XrefRangeEnd = 41217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					public unsafe bool __ctor_b__6_0(Identifiable i)
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.GatherGroup.Dynamic.__c.NativeMethodInfoPtr___ctor_b__6_0_Internal_Boolean_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}

					// Token: 0x0601A809 RID: 108553 RVA: 0x0061FBE8 File Offset: 0x0061DDE8
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41217, XrefRangeEnd = 41219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					public unsafe GameObject _Dispose_b__9_0(Identifiable i)
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
						*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.GatherGroup.Dynamic.__c.NativeMethodInfoPtr__Dispose_b__9_0_Internal_GameObject_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
					}

					// Token: 0x0601A80A RID: 108554 RVA: 0x000DD121 File Offset: 0x000DB321
					public __c(IntPtr pointer) : base(pointer)
					{
					}

					// Token: 0x170086A2 RID: 34466
					// (get) Token: 0x0601A80B RID: 108555 RVA: 0x0061FC38 File Offset: 0x0061DE38
					// (set) Token: 0x0601A80C RID: 108556 RVA: 0x000DD12A File Offset: 0x000DB32A
					public unsafe static DroneFastForwarder.GatherGroup.Dynamic.__c __9
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(DroneFastForwarder.GatherGroup.Dynamic.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
							IntPtr intPtr2 = intPtr;
							return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneFastForwarder.GatherGroup.Dynamic.__c>(intPtr2) : null;
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(DroneFastForwarder.GatherGroup.Dynamic.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
						}
					}

					// Token: 0x170086A3 RID: 34467
					// (get) Token: 0x0601A80D RID: 108557 RVA: 0x0061FC60 File Offset: 0x0061DE60
					// (set) Token: 0x0601A80E RID: 108558 RVA: 0x000DD13C File Offset: 0x000DB33C
					public unsafe static Func<Identifiable, bool> __9__6_0
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(DroneFastForwarder.GatherGroup.Dynamic.__c.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
							IntPtr intPtr2 = intPtr;
							return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Identifiable, bool>>(intPtr2) : null;
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(DroneFastForwarder.GatherGroup.Dynamic.__c.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
						}
					}

					// Token: 0x170086A4 RID: 34468
					// (get) Token: 0x0601A80F RID: 108559 RVA: 0x0061FC88 File Offset: 0x0061DE88
					// (set) Token: 0x0601A810 RID: 108560 RVA: 0x000DD14E File Offset: 0x000DB34E
					public unsafe static Func<Identifiable, GameObject> __9__9_0
					{
						get
						{
							IntPtr intPtr;
							IL2CPP.il2cpp_field_static_get_value(DroneFastForwarder.GatherGroup.Dynamic.__c.NativeFieldInfoPtr___9__9_0, (void*)(&intPtr));
							IntPtr intPtr2 = intPtr;
							return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Identifiable, GameObject>>(intPtr2) : null;
						}
						set
						{
							IL2CPP.il2cpp_field_static_set_value(DroneFastForwarder.GatherGroup.Dynamic.__c.NativeFieldInfoPtr___9__9_0, IL2CPP.Il2CppObjectBaseToPtr(value));
						}
					}

					// Token: 0x04011189 RID: 70025
					private static readonly IntPtr NativeFieldInfoPtr___9;

					// Token: 0x0401118A RID: 70026
					private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

					// Token: 0x0401118B RID: 70027
					private static readonly IntPtr NativeFieldInfoPtr___9__9_0;

					// Token: 0x0401118C RID: 70028
					private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

					// Token: 0x0401118D RID: 70029
					private static readonly IntPtr NativeMethodInfoPtr___ctor_b__6_0_Internal_Boolean_Identifiable_0;

					// Token: 0x0401118E RID: 70030
					private static readonly IntPtr NativeMethodInfoPtr__Dispose_b__9_0_Internal_GameObject_Identifiable_0;
				}
			}

			// Token: 0x02001998 RID: 6552
			public class Storage : DroneFastForwarder.GatherGroup
			{
				// Token: 0x0601A608 RID: 108040 RVA: 0x006197FC File Offset: 0x006179FC
				// Note: this type is marked as 'beforefieldinit'.
				static Storage()
				{
					Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Storage>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, "Storage");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Storage>.NativeClassPtr);
					DroneFastForwarder.GatherGroup.Storage.NativeFieldInfoPtr_storage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Storage>.NativeClassPtr, "storage");
					DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr_get_id_Public_Virtual_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Storage>.NativeClassPtr, 100664444);
					DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr_get_count_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Storage>.NativeClassPtr, 100664445);
					DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr_get_overflow_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Storage>.NativeClassPtr, 100664446);
					DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr__ctor_Public_Void_StorageMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Storage>.NativeClassPtr, 100664447);
					DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr_Decrement_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Storage>.NativeClassPtr, 100664448);
					DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Storage>.NativeClassPtr, 100664449);
				}

				// Token: 0x170085FC RID: 34300
				// (get) Token: 0x0601A609 RID: 108041 RVA: 0x006198B4 File Offset: 0x00617AB4
				public unsafe override IdentifiableType id
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41333, XrefRangeEnd = 41335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr_get_id_Public_Virtual_get_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
					}
				}

				// Token: 0x170085FD RID: 34301
				// (get) Token: 0x0601A60A RID: 108042 RVA: 0x00619900 File Offset: 0x00617B00
				public unsafe override int count
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41335, XrefRangeEnd = 41337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr_get_count_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x170085FE RID: 34302
				// (get) Token: 0x0601A60B RID: 108043 RVA: 0x00619948 File Offset: 0x00617B48
				public unsafe override bool overflow
				{
					[CallerCount(228)]
					[CachedScanResults(RefRangeStart = 39905, RefRangeEnd = 40133, XrefRangeStart = 39905, XrefRangeEnd = 40133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr_get_overflow_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x0601A60C RID: 108044 RVA: 0x00619990 File Offset: 0x00617B90
				[CallerCount(1)]
				[CachedScanResults(RefRangeStart = 41342, RefRangeEnd = 41343, XrefRangeStart = 41337, XrefRangeEnd = 41342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Storage(RanchMetadata.StorageMetadata storage) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Storage>.NativeClassPtr))
				{
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(storage);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr__ctor_Public_Void_StorageMetadata_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A60D RID: 108045 RVA: 0x006199DC File Offset: 0x00617BDC
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41343, XrefRangeEnd = 41345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void Decrement(int decrement)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = ref decrement;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr_Decrement_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A60E RID: 108046 RVA: 0x00619A28 File Offset: 0x00617C28
				[CallerCount(19222)]
				[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Storage.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A60F RID: 108047 RVA: 0x000DC2A7 File Offset: 0x000DA4A7
				public Storage(IntPtr pointer) : base(pointer)
				{
				}

				// Token: 0x170085FB RID: 34299
				// (get) Token: 0x0601A610 RID: 108048 RVA: 0x00619A64 File Offset: 0x00617C64
				// (set) Token: 0x0601A611 RID: 108049 RVA: 0x000DC2B0 File Offset: 0x000DA4B0
				public unsafe RanchMetadata.StorageMetadata storage
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.GatherGroup.Storage.NativeFieldInfoPtr_storage);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchMetadata.StorageMetadata>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.GatherGroup.Storage.NativeFieldInfoPtr_storage), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x04011033 RID: 69683
				private static readonly IntPtr NativeFieldInfoPtr_storage;

				// Token: 0x04011034 RID: 69684
				private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_Virtual_get_IdentifiableType_0;

				// Token: 0x04011035 RID: 69685
				private static readonly IntPtr NativeMethodInfoPtr_get_count_Public_Virtual_get_Int32_0;

				// Token: 0x04011036 RID: 69686
				private static readonly IntPtr NativeMethodInfoPtr_get_overflow_Public_Virtual_get_Boolean_0;

				// Token: 0x04011037 RID: 69687
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_StorageMetadata_0;

				// Token: 0x04011038 RID: 69688
				private static readonly IntPtr NativeMethodInfoPtr_Decrement_Public_Virtual_Void_Int32_0;

				// Token: 0x04011039 RID: 69689
				private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;
			}

			// Token: 0x02001999 RID: 6553
			public class Ammo : DroneFastForwarder.GatherGroup
			{
				// Token: 0x0601A612 RID: 108050 RVA: 0x00619A94 File Offset: 0x00617C94
				// Note: this type is marked as 'beforefieldinit'.
				static Ammo()
				{
					Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Ammo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup>.NativeClassPtr, "Ammo");
					IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Ammo>.NativeClassPtr);
					DroneFastForwarder.GatherGroup.Ammo.NativeFieldInfoPtr_ammo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Ammo>.NativeClassPtr, "ammo");
					DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr_get_id_Public_Virtual_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Ammo>.NativeClassPtr, 100664450);
					DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr_get_count_Public_Virtual_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Ammo>.NativeClassPtr, 100664451);
					DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr_get_overflow_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Ammo>.NativeClassPtr, 100664452);
					DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr__ctor_Public_Void_AmmoSlotManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Ammo>.NativeClassPtr, 100664453);
					DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr_Decrement_Public_Virtual_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Ammo>.NativeClassPtr, 100664454);
					DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Ammo>.NativeClassPtr, 100664455);
				}

				// Token: 0x17008600 RID: 34304
				// (get) Token: 0x0601A613 RID: 108051 RVA: 0x00619B4C File Offset: 0x00617D4C
				public unsafe override IdentifiableType id
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41345, XrefRangeEnd = 41347, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr_get_id_Public_Virtual_get_IdentifiableType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						IntPtr intPtr3 = intPtr;
						return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
					}
				}

				// Token: 0x17008601 RID: 34305
				// (get) Token: 0x0601A614 RID: 108052 RVA: 0x00619B98 File Offset: 0x00617D98
				public unsafe override int count
				{
					[CallerCount(0)]
					[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41347, XrefRangeEnd = 41349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr_get_count_Public_Virtual_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x17008602 RID: 34306
				// (get) Token: 0x0601A615 RID: 108053 RVA: 0x00619BE0 File Offset: 0x00617DE0
				public unsafe override bool overflow
				{
					[CallerCount(22)]
					[CachedScanResults(RefRangeStart = 6957, RefRangeEnd = 6979, XrefRangeStart = 6957, XrefRangeEnd = 6979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
					get
					{
						IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IntPtr* ptr = null;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr_get_overflow_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
						return *IL2CPP.il2cpp_object_unbox(intPtr);
					}
				}

				// Token: 0x0601A616 RID: 108054 RVA: 0x00619C28 File Offset: 0x00617E28
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 41354, RefRangeEnd = 41356, XrefRangeStart = 41349, XrefRangeEnd = 41354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe Ammo(AmmoSlotManager ammo) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFastForwarder.GatherGroup.Ammo>.NativeClassPtr))
				{
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ammo);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr__ctor_Public_Void_AmmoSlotManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A617 RID: 108055 RVA: 0x00619C74 File Offset: 0x00617E74
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41356, XrefRangeEnd = 41358, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void Decrement(int decrement)
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
					*ptr = ref decrement;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr_Decrement_Public_Virtual_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A618 RID: 108056 RVA: 0x00619CC0 File Offset: 0x00617EC0
				[CallerCount(19222)]
				[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				public unsafe override void Dispose()
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneFastForwarder.GatherGroup.Ammo.NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}

				// Token: 0x0601A619 RID: 108057 RVA: 0x000DC2CF File Offset: 0x000DA4CF
				public Ammo(IntPtr pointer) : base(pointer)
				{
				}

				// Token: 0x170085FF RID: 34303
				// (get) Token: 0x0601A61A RID: 108058 RVA: 0x00619CFC File Offset: 0x00617EFC
				// (set) Token: 0x0601A61B RID: 108059 RVA: 0x000DC2D8 File Offset: 0x000DA4D8
				public unsafe AmmoSlotManager ammo
				{
					get
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.GatherGroup.Ammo.NativeFieldInfoPtr_ammo);
						IntPtr intPtr2 = *intPtr;
						return (intPtr2 != 0) ? Il2CppObjectPool.Get<AmmoSlotManager>(intPtr2) : null;
					}
					set
					{
						IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.GatherGroup.Ammo.NativeFieldInfoPtr_ammo), IL2CPP.Il2CppObjectBaseToPtr(value));
					}
				}

				// Token: 0x0401103A RID: 69690
				private static readonly IntPtr NativeFieldInfoPtr_ammo;

				// Token: 0x0401103B RID: 69691
				private static readonly IntPtr NativeMethodInfoPtr_get_id_Public_Virtual_get_IdentifiableType_0;

				// Token: 0x0401103C RID: 69692
				private static readonly IntPtr NativeMethodInfoPtr_get_count_Public_Virtual_get_Int32_0;

				// Token: 0x0401103D RID: 69693
				private static readonly IntPtr NativeMethodInfoPtr_get_overflow_Public_Virtual_get_Boolean_0;

				// Token: 0x0401103E RID: 69694
				private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AmmoSlotManager_0;

				// Token: 0x0401103F RID: 69695
				private static readonly IntPtr NativeMethodInfoPtr_Decrement_Public_Virtual_Void_Int32_0;

				// Token: 0x04011040 RID: 69696
				private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Void_0;
			}
		}

		// Token: 0x02000F3C RID: 3900
		[ObfuscatedName("DroneFastForwarder+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06013F21 RID: 81697 RVA: 0x004E1F28 File Offset: 0x004E0128
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneFastForwarder.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFastForwarder.__c>.NativeClassPtr);
				DroneFastForwarder.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.__c>.NativeClassPtr, "<>9");
				DroneFastForwarder.__c.NativeFieldInfoPtr___9__5_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.__c>.NativeClassPtr, "<>9__5_1");
				DroneFastForwarder.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.__c>.NativeClassPtr, 100664457);
				DroneFastForwarder.__c.NativeMethodInfoPtr__FastForwardGatherDeposit_b__5_1_Internal_Void_GatherGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.__c>.NativeClassPtr, 100664458);
			}

			// Token: 0x06013F22 RID: 81698 RVA: 0x004E1FA4 File Offset: 0x004E01A4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFastForwarder.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F23 RID: 81699 RVA: 0x004E1FE0 File Offset: 0x004E01E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41359, XrefRangeEnd = 41360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _FastForwardGatherDeposit_b__5_1(DroneFastForwarder.GatherGroup g)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(g);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.__c.NativeMethodInfoPtr__FastForwardGatherDeposit_b__5_1_Internal_Void_GatherGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F24 RID: 81700 RVA: 0x000ABC0E File Offset: 0x000A9E0E
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006736 RID: 26422
			// (get) Token: 0x06013F25 RID: 81701 RVA: 0x004E2024 File Offset: 0x004E0224
			// (set) Token: 0x06013F26 RID: 81702 RVA: 0x000ABC17 File Offset: 0x000A9E17
			public unsafe static DroneFastForwarder.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneFastForwarder.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneFastForwarder.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneFastForwarder.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006737 RID: 26423
			// (get) Token: 0x06013F27 RID: 81703 RVA: 0x004E204C File Offset: 0x004E024C
			// (set) Token: 0x06013F28 RID: 81704 RVA: 0x000ABC29 File Offset: 0x000A9E29
			public unsafe static Action<DroneFastForwarder.GatherGroup> __9__5_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneFastForwarder.__c.NativeFieldInfoPtr___9__5_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<DroneFastForwarder.GatherGroup>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneFastForwarder.__c.NativeFieldInfoPtr___9__5_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CE2E RID: 52782
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400CE2F RID: 52783
			private static readonly IntPtr NativeFieldInfoPtr___9__5_1;

			// Token: 0x0400CE30 RID: 52784
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CE31 RID: 52785
			private static readonly IntPtr NativeMethodInfoPtr__FastForwardGatherDeposit_b__5_1_Internal_Void_GatherGroup_0;
		}

		// Token: 0x02000F3D RID: 3901
		[ObfuscatedName("DroneFastForwarder+<>c__DisplayClass5_0")]
		public sealed class __c__DisplayClass5_0 : Il2CppSystem.Object
		{
			// Token: 0x06013F29 RID: 81705 RVA: 0x004E2074 File Offset: 0x004E0274
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass5_0()
			{
				Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass5_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass5_0>.NativeClassPtr);
				DroneFastForwarder.__c__DisplayClass5_0.NativeFieldInfoPtr_currTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass5_0>.NativeClassPtr, "currTime");
				DroneFastForwarder.__c__DisplayClass5_0.NativeFieldInfoPtr_endTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass5_0>.NativeClassPtr, "endTime");
				DroneFastForwarder.__c__DisplayClass5_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass5_0>.NativeClassPtr, 100664459);
				DroneFastForwarder.__c__DisplayClass5_0.NativeMethodInfoPtr__FastForwardGatherDeposit_b__0_Internal_IEnumerable_1_GatherGroup_IRanchDroneSourceProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass5_0>.NativeClassPtr, 100664460);
			}

			// Token: 0x06013F2A RID: 81706 RVA: 0x004E20F0 File Offset: 0x004E02F0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass5_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass5_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.__c__DisplayClass5_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F2B RID: 81707 RVA: 0x004E212C File Offset: 0x004E032C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41360, XrefRangeEnd = 41365, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<DroneFastForwarder.GatherGroup> _FastForwardGatherDeposit_b__0(IRanchDroneSourceProgram s)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.__c__DisplayClass5_0.NativeMethodInfoPtr__FastForwardGatherDeposit_b__0_Internal_IEnumerable_1_GatherGroup_IRanchDroneSourceProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<DroneFastForwarder.GatherGroup>>(intPtr3) : null;
			}

			// Token: 0x06013F2C RID: 81708 RVA: 0x000ABC3B File Offset: 0x000A9E3B
			public __c__DisplayClass5_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17006738 RID: 26424
			// (get) Token: 0x06013F2D RID: 81709 RVA: 0x004E217C File Offset: 0x004E037C
			// (set) Token: 0x06013F2E RID: 81710 RVA: 0x000ABC44 File Offset: 0x000A9E44
			public unsafe double currTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.__c__DisplayClass5_0.NativeFieldInfoPtr_currTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.__c__DisplayClass5_0.NativeFieldInfoPtr_currTime)) = value;
				}
			}

			// Token: 0x17006739 RID: 26425
			// (get) Token: 0x06013F2F RID: 81711 RVA: 0x004E21A4 File Offset: 0x004E03A4
			// (set) Token: 0x06013F30 RID: 81712 RVA: 0x000ABC5F File Offset: 0x000A9E5F
			public unsafe double endTime
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.__c__DisplayClass5_0.NativeFieldInfoPtr_endTime);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.__c__DisplayClass5_0.NativeFieldInfoPtr_endTime)) = value;
				}
			}

			// Token: 0x0400CE32 RID: 52786
			private static readonly IntPtr NativeFieldInfoPtr_currTime;

			// Token: 0x0400CE33 RID: 52787
			private static readonly IntPtr NativeFieldInfoPtr_endTime;

			// Token: 0x0400CE34 RID: 52788
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CE35 RID: 52789
			private static readonly IntPtr NativeMethodInfoPtr__FastForwardGatherDeposit_b__0_Internal_IEnumerable_1_GatherGroup_IRanchDroneSourceProgram_0;
		}

		// Token: 0x02000F3E RID: 3902
		[ObfuscatedName("DroneFastForwarder+<>c__DisplayClass6_0")]
		public sealed class __c__DisplayClass6_0 : Il2CppSystem.Object
		{
			// Token: 0x06013F31 RID: 81713 RVA: 0x004E21CC File Offset: 0x004E03CC
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass6_0()
			{
				Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass6_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneFastForwarder>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass6_0>.NativeClassPtr);
				DroneFastForwarder.__c__DisplayClass6_0.NativeFieldInfoPtr_group = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass6_0>.NativeClassPtr, "group");
				DroneFastForwarder.__c__DisplayClass6_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass6_0>.NativeClassPtr, 100664461);
				DroneFastForwarder.__c__DisplayClass6_0.NativeMethodInfoPtr__FastForward_Deposit_b__0_Internal_Boolean_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass6_0>.NativeClassPtr, 100664462);
			}

			// Token: 0x06013F32 RID: 81714 RVA: 0x004E2234 File Offset: 0x004E0434
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass6_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneFastForwarder.__c__DisplayClass6_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.__c__DisplayClass6_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F33 RID: 81715 RVA: 0x004E2270 File Offset: 0x004E0470
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 41365, XrefRangeEnd = 41419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _FastForward_Deposit_b__0(IRanchDroneSinkProgram d)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(d);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneFastForwarder.__c__DisplayClass6_0.NativeMethodInfoPtr__FastForward_Deposit_b__0_Internal_Boolean_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06013F34 RID: 81716 RVA: 0x000ABC7A File Offset: 0x000A9E7A
			public __c__DisplayClass6_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700673A RID: 26426
			// (get) Token: 0x06013F35 RID: 81717 RVA: 0x004E22C0 File Offset: 0x004E04C0
			// (set) Token: 0x06013F36 RID: 81718 RVA: 0x000ABC83 File Offset: 0x000A9E83
			public unsafe DroneFastForwarder.GatherGroup group
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.__c__DisplayClass6_0.NativeFieldInfoPtr_group);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneFastForwarder.GatherGroup>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneFastForwarder.__c__DisplayClass6_0.NativeFieldInfoPtr_group), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CE36 RID: 52790
			private static readonly IntPtr NativeFieldInfoPtr_group;

			// Token: 0x0400CE37 RID: 52791
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CE38 RID: 52792
			private static readonly IntPtr NativeMethodInfoPtr__FastForward_Deposit_b__0_Internal_Boolean_IRanchDroneSinkProgram_0;
		}
	}
}
