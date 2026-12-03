using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C18 RID: 3096
	public class QuantumDroneFlourishMetadata : ScriptableObject
	{
		// Token: 0x0600FD18 RID: 64792 RVA: 0x0040F24C File Offset: 0x0040D44C
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDroneFlourishMetadata()
		{
			Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDroneFlourishMetadata");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr);
			QuantumDroneFlourishMetadata.NativeFieldInfoPtr__minTimeBetweenFlourishes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, "_minTimeBetweenFlourishes");
			QuantumDroneFlourishMetadata.NativeFieldInfoPtr__idleFlourishes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, "_idleFlourishes");
			QuantumDroneFlourishMetadata.NativeFieldInfoPtr__dontRepeatIdleFlourishes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, "_dontRepeatIdleFlourishes");
			QuantumDroneFlourishMetadata.NativeFieldInfoPtr__afterActionFlourishProbability = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, "_afterActionFlourishProbability");
			QuantumDroneFlourishMetadata.NativeFieldInfoPtr__movementFlourishes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, "_movementFlourishes");
			QuantumDroneFlourishMetadata.NativeFieldInfoPtr__dontRepeatMovementFlourishes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, "_dontRepeatMovementFlourishes");
			QuantumDroneFlourishMetadata.NativeFieldInfoPtr__movementFlourishProbability = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, "_movementFlourishProbability");
			QuantumDroneFlourishMetadata.NativeFieldInfoPtr__minDistanceForMovementFlourish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, "_minDistanceForMovementFlourish");
			QuantumDroneFlourishMetadata.NativeFieldInfoPtr__maxDistanceForMovementFlourish = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, "_maxDistanceForMovementFlourish");
			QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_MinTimeBetweenFlourishes_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, 100694353);
			QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_IdleFlourishes_Public_get_List_1_Flourish_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, 100694354);
			QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_DontRepeatIdleFlourishes_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, 100694355);
			QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_AfterActionFlourishProbability_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, 100694356);
			QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_MovementFlourishes_Public_get_List_1_MovementFlourish_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, 100694357);
			QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_DontRepeatMovementFlourishes_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, 100694358);
			QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_MovementFlourishProbability_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, 100694359);
			QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_MinDistanceForMovementFlourish_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, 100694360);
			QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_MaxDistanceForMovementFlourish_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, 100694361);
			QuantumDroneFlourishMetadata.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr, 100694362);
		}

		// Token: 0x170051C7 RID: 20935
		// (get) Token: 0x0600FD19 RID: 64793 RVA: 0x0040F3F8 File Offset: 0x0040D5F8
		public unsafe float MinTimeBetweenFlourishes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_MinTimeBetweenFlourishes_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170051C8 RID: 20936
		// (get) Token: 0x0600FD1A RID: 64794 RVA: 0x0040F434 File Offset: 0x0040D634
		public unsafe List<QuantumDroneAnimator.Flourish> IdleFlourishes
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_IdleFlourishes_Public_get_List_1_Flourish_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<QuantumDroneAnimator.Flourish>>(intPtr3) : null;
			}
		}

		// Token: 0x170051C9 RID: 20937
		// (get) Token: 0x0600FD1B RID: 64795 RVA: 0x0040F474 File Offset: 0x0040D674
		public unsafe bool DontRepeatIdleFlourishes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_DontRepeatIdleFlourishes_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170051CA RID: 20938
		// (get) Token: 0x0600FD1C RID: 64796 RVA: 0x0040F4B0 File Offset: 0x0040D6B0
		public unsafe float AfterActionFlourishProbability
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_AfterActionFlourishProbability_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170051CB RID: 20939
		// (get) Token: 0x0600FD1D RID: 64797 RVA: 0x0040F4EC File Offset: 0x0040D6EC
		public unsafe List<QuantumDroneAnimator.MovementFlourish> MovementFlourishes
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 46111, RefRangeEnd = 46138, XrefRangeStart = 46111, XrefRangeEnd = 46138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_MovementFlourishes_Public_get_List_1_MovementFlourish_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<QuantumDroneAnimator.MovementFlourish>>(intPtr3) : null;
			}
		}

		// Token: 0x170051CC RID: 20940
		// (get) Token: 0x0600FD1E RID: 64798 RVA: 0x0040F52C File Offset: 0x0040D72C
		public unsafe bool DontRepeatMovementFlourishes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_DontRepeatMovementFlourishes_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170051CD RID: 20941
		// (get) Token: 0x0600FD1F RID: 64799 RVA: 0x0040F568 File Offset: 0x0040D768
		public unsafe float MovementFlourishProbability
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_MovementFlourishProbability_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170051CE RID: 20942
		// (get) Token: 0x0600FD20 RID: 64800 RVA: 0x0040F5A4 File Offset: 0x0040D7A4
		public unsafe float MinDistanceForMovementFlourish
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29050, RefRangeEnd = 29051, XrefRangeStart = 29050, XrefRangeEnd = 29051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_MinDistanceForMovementFlourish_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170051CF RID: 20943
		// (get) Token: 0x0600FD21 RID: 64801 RVA: 0x0040F5E0 File Offset: 0x0040D7E0
		public unsafe float MaxDistanceForMovementFlourish
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 94959, RefRangeEnd = 94960, XrefRangeStart = 94959, XrefRangeEnd = 94960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneFlourishMetadata.NativeMethodInfoPtr_get_MaxDistanceForMovementFlourish_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600FD22 RID: 64802 RVA: 0x0040F61C File Offset: 0x0040D81C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320628, XrefRangeEnd = 320643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDroneFlourishMetadata() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneFlourishMetadata>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneFlourishMetadata.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FD23 RID: 64803 RVA: 0x00087EE7 File Offset: 0x000860E7
		public QuantumDroneFlourishMetadata(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170051BE RID: 20926
		// (get) Token: 0x0600FD24 RID: 64804 RVA: 0x0040F658 File Offset: 0x0040D858
		// (set) Token: 0x0600FD25 RID: 64805 RVA: 0x00087EF0 File Offset: 0x000860F0
		public unsafe float _minTimeBetweenFlourishes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__minTimeBetweenFlourishes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__minTimeBetweenFlourishes)) = value;
			}
		}

		// Token: 0x170051BF RID: 20927
		// (get) Token: 0x0600FD26 RID: 64806 RVA: 0x0040F680 File Offset: 0x0040D880
		// (set) Token: 0x0600FD27 RID: 64807 RVA: 0x00087F0B File Offset: 0x0008610B
		public unsafe List<QuantumDroneAnimator.Flourish> _idleFlourishes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__idleFlourishes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<QuantumDroneAnimator.Flourish>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__idleFlourishes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051C0 RID: 20928
		// (get) Token: 0x0600FD28 RID: 64808 RVA: 0x0040F6B0 File Offset: 0x0040D8B0
		// (set) Token: 0x0600FD29 RID: 64809 RVA: 0x00087F2A File Offset: 0x0008612A
		public unsafe bool _dontRepeatIdleFlourishes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__dontRepeatIdleFlourishes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__dontRepeatIdleFlourishes)) = value;
			}
		}

		// Token: 0x170051C1 RID: 20929
		// (get) Token: 0x0600FD2A RID: 64810 RVA: 0x0040F6D8 File Offset: 0x0040D8D8
		// (set) Token: 0x0600FD2B RID: 64811 RVA: 0x00087F45 File Offset: 0x00086145
		public unsafe float _afterActionFlourishProbability
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__afterActionFlourishProbability);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__afterActionFlourishProbability)) = value;
			}
		}

		// Token: 0x170051C2 RID: 20930
		// (get) Token: 0x0600FD2C RID: 64812 RVA: 0x0040F700 File Offset: 0x0040D900
		// (set) Token: 0x0600FD2D RID: 64813 RVA: 0x00087F60 File Offset: 0x00086160
		public unsafe List<QuantumDroneAnimator.MovementFlourish> _movementFlourishes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__movementFlourishes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<QuantumDroneAnimator.MovementFlourish>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__movementFlourishes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170051C3 RID: 20931
		// (get) Token: 0x0600FD2E RID: 64814 RVA: 0x0040F730 File Offset: 0x0040D930
		// (set) Token: 0x0600FD2F RID: 64815 RVA: 0x00087F7F File Offset: 0x0008617F
		public unsafe bool _dontRepeatMovementFlourishes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__dontRepeatMovementFlourishes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__dontRepeatMovementFlourishes)) = value;
			}
		}

		// Token: 0x170051C4 RID: 20932
		// (get) Token: 0x0600FD30 RID: 64816 RVA: 0x0040F758 File Offset: 0x0040D958
		// (set) Token: 0x0600FD31 RID: 64817 RVA: 0x00087F9A File Offset: 0x0008619A
		public unsafe float _movementFlourishProbability
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__movementFlourishProbability);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__movementFlourishProbability)) = value;
			}
		}

		// Token: 0x170051C5 RID: 20933
		// (get) Token: 0x0600FD32 RID: 64818 RVA: 0x0040F780 File Offset: 0x0040D980
		// (set) Token: 0x0600FD33 RID: 64819 RVA: 0x00087FB5 File Offset: 0x000861B5
		public unsafe float _minDistanceForMovementFlourish
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__minDistanceForMovementFlourish);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__minDistanceForMovementFlourish)) = value;
			}
		}

		// Token: 0x170051C6 RID: 20934
		// (get) Token: 0x0600FD34 RID: 64820 RVA: 0x0040F7A8 File Offset: 0x0040D9A8
		// (set) Token: 0x0600FD35 RID: 64821 RVA: 0x00087FD0 File Offset: 0x000861D0
		public unsafe float _maxDistanceForMovementFlourish
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__maxDistanceForMovementFlourish);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneFlourishMetadata.NativeFieldInfoPtr__maxDistanceForMovementFlourish)) = value;
			}
		}

		// Token: 0x0400A45C RID: 42076
		private static readonly IntPtr NativeFieldInfoPtr__minTimeBetweenFlourishes;

		// Token: 0x0400A45D RID: 42077
		private static readonly IntPtr NativeFieldInfoPtr__idleFlourishes;

		// Token: 0x0400A45E RID: 42078
		private static readonly IntPtr NativeFieldInfoPtr__dontRepeatIdleFlourishes;

		// Token: 0x0400A45F RID: 42079
		private static readonly IntPtr NativeFieldInfoPtr__afterActionFlourishProbability;

		// Token: 0x0400A460 RID: 42080
		private static readonly IntPtr NativeFieldInfoPtr__movementFlourishes;

		// Token: 0x0400A461 RID: 42081
		private static readonly IntPtr NativeFieldInfoPtr__dontRepeatMovementFlourishes;

		// Token: 0x0400A462 RID: 42082
		private static readonly IntPtr NativeFieldInfoPtr__movementFlourishProbability;

		// Token: 0x0400A463 RID: 42083
		private static readonly IntPtr NativeFieldInfoPtr__minDistanceForMovementFlourish;

		// Token: 0x0400A464 RID: 42084
		private static readonly IntPtr NativeFieldInfoPtr__maxDistanceForMovementFlourish;

		// Token: 0x0400A465 RID: 42085
		private static readonly IntPtr NativeMethodInfoPtr_get_MinTimeBetweenFlourishes_Public_get_Single_0;

		// Token: 0x0400A466 RID: 42086
		private static readonly IntPtr NativeMethodInfoPtr_get_IdleFlourishes_Public_get_List_1_Flourish_0;

		// Token: 0x0400A467 RID: 42087
		private static readonly IntPtr NativeMethodInfoPtr_get_DontRepeatIdleFlourishes_Public_get_Boolean_0;

		// Token: 0x0400A468 RID: 42088
		private static readonly IntPtr NativeMethodInfoPtr_get_AfterActionFlourishProbability_Public_get_Single_0;

		// Token: 0x0400A469 RID: 42089
		private static readonly IntPtr NativeMethodInfoPtr_get_MovementFlourishes_Public_get_List_1_MovementFlourish_0;

		// Token: 0x0400A46A RID: 42090
		private static readonly IntPtr NativeMethodInfoPtr_get_DontRepeatMovementFlourishes_Public_get_Boolean_0;

		// Token: 0x0400A46B RID: 42091
		private static readonly IntPtr NativeMethodInfoPtr_get_MovementFlourishProbability_Public_get_Single_0;

		// Token: 0x0400A46C RID: 42092
		private static readonly IntPtr NativeMethodInfoPtr_get_MinDistanceForMovementFlourish_Public_get_Single_0;

		// Token: 0x0400A46D RID: 42093
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxDistanceForMovementFlourish_Public_get_Single_0;

		// Token: 0x0400A46E RID: 42094
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
