using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C2A RID: 3114
	public class RanchDroneProgramPlexer : Object
	{
		// Token: 0x06010040 RID: 65600 RVA: 0x00418090 File Offset: 0x00416290
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneProgramPlexer()
		{
			Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneProgramPlexer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr);
			RanchDroneProgramPlexer.NativeFieldInfoPtr__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, "_state");
			RanchDroneProgramPlexer.NativeFieldInfoPtr__sources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, "_sources");
			RanchDroneProgramPlexer.NativeFieldInfoPtr__sinks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, "_sinks");
			RanchDroneProgramPlexer.NativeMethodInfoPtr_get_Sources_Public_get_IEnumerable_1_IRanchDroneSourceProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, 100694577);
			RanchDroneProgramPlexer.NativeMethodInfoPtr_get_Sinks_Public_get_IEnumerable_1_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, 100694578);
			RanchDroneProgramPlexer.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_IRanchDroneSourceProgram_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, 100694579);
			RanchDroneProgramPlexer.NativeMethodInfoPtr_PickNextBehaviour_Public_IRanchDroneProgramBehaviour_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, 100694580);
			RanchDroneProgramPlexer.NativeMethodInfoPtr_ResetProgram_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, 100694581);
			RanchDroneProgramPlexer.NativeMethodInfoPtr_PickNextGatherBehaviour_Private_IRanchDroneSourceProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, 100694582);
			RanchDroneProgramPlexer.NativeMethodInfoPtr_PickNextDepositBehaviour_Private_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, 100694583);
			RanchDroneProgramPlexer.NativeMethodInfoPtr_MaybeHasNextGatherBehaviour_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, 100694584);
			RanchDroneProgramPlexer.NativeMethodInfoPtr_GetState_Public_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, 100694585);
		}

		// Token: 0x17005316 RID: 21270
		// (get) Token: 0x06010041 RID: 65601 RVA: 0x004181B0 File Offset: 0x004163B0
		public unsafe IEnumerable<IRanchDroneSourceProgram> Sources
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.NativeMethodInfoPtr_get_Sources_Public_get_IEnumerable_1_IRanchDroneSourceProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IRanchDroneSourceProgram>>(intPtr3) : null;
			}
		}

		// Token: 0x17005317 RID: 21271
		// (get) Token: 0x06010042 RID: 65602 RVA: 0x004181F0 File Offset: 0x004163F0
		public unsafe IEnumerable<IRanchDroneSinkProgram> Sinks
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.NativeMethodInfoPtr_get_Sinks_Public_get_IEnumerable_1_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<IRanchDroneSinkProgram>>(intPtr3) : null;
			}
		}

		// Token: 0x06010043 RID: 65603 RVA: 0x00418230 File Offset: 0x00416430
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 322480, RefRangeEnd = 322481, XrefRangeStart = 322477, XrefRangeEnd = 322480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneProgramPlexer(Il2CppReferenceArray<IRanchDroneSourceProgram> sources, Il2CppReferenceArray<IRanchDroneSinkProgram> sinks) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(sources);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sinks);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_IRanchDroneSourceProgram_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010044 RID: 65604 RVA: 0x00418290 File Offset: 0x00416490
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 322517, RefRangeEnd = 322519, XrefRangeStart = 322481, XrefRangeEnd = 322517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IRanchDroneProgramBehaviour PickNextBehaviour()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.NativeMethodInfoPtr_PickNextBehaviour_Public_IRanchDroneProgramBehaviour_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneProgramBehaviour>(intPtr3) : null;
		}

		// Token: 0x06010045 RID: 65605 RVA: 0x004182D0 File Offset: 0x004164D0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 322519, RefRangeEnd = 322522, XrefRangeStart = 322519, XrefRangeEnd = 322519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetProgram()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.NativeMethodInfoPtr_ResetProgram_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010046 RID: 65606 RVA: 0x00418304 File Offset: 0x00416504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322522, XrefRangeEnd = 322540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IRanchDroneSourceProgram PickNextGatherBehaviour()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.NativeMethodInfoPtr_PickNextGatherBehaviour_Private_IRanchDroneSourceProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneSourceProgram>(intPtr3) : null;
		}

		// Token: 0x06010047 RID: 65607 RVA: 0x00418344 File Offset: 0x00416544
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322540, XrefRangeEnd = 322558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IRanchDroneSinkProgram PickNextDepositBehaviour()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.NativeMethodInfoPtr_PickNextDepositBehaviour_Private_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRanchDroneSinkProgram>(intPtr3) : null;
		}

		// Token: 0x06010048 RID: 65608 RVA: 0x00418384 File Offset: 0x00416584
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 322576, RefRangeEnd = 322577, XrefRangeStart = 322558, XrefRangeEnd = 322576, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MaybeHasNextGatherBehaviour()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.NativeMethodInfoPtr_MaybeHasNextGatherBehaviour_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06010049 RID: 65609 RVA: 0x004183C0 File Offset: 0x004165C0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1045, RefRangeEnd = 1058, XrefRangeStart = 1045, XrefRangeEnd = 1058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneProgramPlexer.State GetState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.NativeMethodInfoPtr_GetState_Public_State_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0601004A RID: 65610 RVA: 0x00089FA9 File Offset: 0x000881A9
		public RanchDroneProgramPlexer(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005313 RID: 21267
		// (get) Token: 0x0601004B RID: 65611 RVA: 0x004183FC File Offset: 0x004165FC
		// (set) Token: 0x0601004C RID: 65612 RVA: 0x00089FB2 File Offset: 0x000881B2
		public unsafe RanchDroneProgramPlexer.State _state
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneProgramPlexer.NativeFieldInfoPtr__state);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneProgramPlexer.NativeFieldInfoPtr__state)) = value;
			}
		}

		// Token: 0x17005314 RID: 21268
		// (get) Token: 0x0601004D RID: 65613 RVA: 0x00418424 File Offset: 0x00416624
		// (set) Token: 0x0601004E RID: 65614 RVA: 0x00089FCD File Offset: 0x000881CD
		public unsafe Il2CppReferenceArray<IRanchDroneSourceProgram> _sources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneProgramPlexer.NativeFieldInfoPtr__sources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IRanchDroneSourceProgram>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneProgramPlexer.NativeFieldInfoPtr__sources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005315 RID: 21269
		// (get) Token: 0x0601004F RID: 65615 RVA: 0x00418454 File Offset: 0x00416654
		// (set) Token: 0x06010050 RID: 65616 RVA: 0x00089FEC File Offset: 0x000881EC
		public unsafe Il2CppReferenceArray<IRanchDroneSinkProgram> _sinks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneProgramPlexer.NativeFieldInfoPtr__sinks);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IRanchDroneSinkProgram>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneProgramPlexer.NativeFieldInfoPtr__sinks), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A63F RID: 42559
		private static readonly IntPtr NativeFieldInfoPtr__state;

		// Token: 0x0400A640 RID: 42560
		private static readonly IntPtr NativeFieldInfoPtr__sources;

		// Token: 0x0400A641 RID: 42561
		private static readonly IntPtr NativeFieldInfoPtr__sinks;

		// Token: 0x0400A642 RID: 42562
		private static readonly IntPtr NativeMethodInfoPtr_get_Sources_Public_get_IEnumerable_1_IRanchDroneSourceProgram_0;

		// Token: 0x0400A643 RID: 42563
		private static readonly IntPtr NativeMethodInfoPtr_get_Sinks_Public_get_IEnumerable_1_IRanchDroneSinkProgram_0;

		// Token: 0x0400A644 RID: 42564
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppReferenceArray_1_IRanchDroneSourceProgram_Il2CppReferenceArray_1_IRanchDroneSinkProgram_0;

		// Token: 0x0400A645 RID: 42565
		private static readonly IntPtr NativeMethodInfoPtr_PickNextBehaviour_Public_IRanchDroneProgramBehaviour_0;

		// Token: 0x0400A646 RID: 42566
		private static readonly IntPtr NativeMethodInfoPtr_ResetProgram_Public_Void_0;

		// Token: 0x0400A647 RID: 42567
		private static readonly IntPtr NativeMethodInfoPtr_PickNextGatherBehaviour_Private_IRanchDroneSourceProgram_0;

		// Token: 0x0400A648 RID: 42568
		private static readonly IntPtr NativeMethodInfoPtr_PickNextDepositBehaviour_Private_IRanchDroneSinkProgram_0;

		// Token: 0x0400A649 RID: 42569
		private static readonly IntPtr NativeMethodInfoPtr_MaybeHasNextGatherBehaviour_Public_Boolean_0;

		// Token: 0x0400A64A RID: 42570
		private static readonly IntPtr NativeMethodInfoPtr_GetState_Public_State_0;

		// Token: 0x020017B4 RID: 6068
		[OriginalName("Assembly-CSharp.dll", "", "State")]
		public enum State
		{
			// Token: 0x04010576 RID: 66934
			INACTIVE,
			// Token: 0x04010577 RID: 66935
			GATHER,
			// Token: 0x04010578 RID: 66936
			DEPOSIT
		}

		// Token: 0x020017B5 RID: 6069
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.RanchDroneProgramPlexer+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019484 RID: 103556 RVA: 0x005E6A40 File Offset: 0x005E4C40
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RanchDroneProgramPlexer>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr);
				RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr, "<>9");
				RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr, "<>9__11_0");
				RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9__12_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr, "<>9__12_0");
				RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9__13_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr, "<>9__13_0");
				RanchDroneProgramPlexer.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr, 100694587);
				RanchDroneProgramPlexer.__c.NativeMethodInfoPtr__PickNextGatherBehaviour_b__11_0_Internal_Boolean_IRanchDroneSourceProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr, 100694588);
				RanchDroneProgramPlexer.__c.NativeMethodInfoPtr__PickNextDepositBehaviour_b__12_0_Internal_Boolean_IRanchDroneSinkProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr, 100694589);
				RanchDroneProgramPlexer.__c.NativeMethodInfoPtr__MaybeHasNextGatherBehaviour_b__13_0_Internal_Boolean_IRanchDroneSourceProgram_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr, 100694590);
			}

			// Token: 0x06019485 RID: 103557 RVA: 0x005E6B0C File Offset: 0x005E4D0C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneProgramPlexer.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019486 RID: 103558 RVA: 0x005E6B48 File Offset: 0x005E4D48
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322465, XrefRangeEnd = 322469, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _PickNextGatherBehaviour_b__11_0(IRanchDroneSourceProgram b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.__c.NativeMethodInfoPtr__PickNextGatherBehaviour_b__11_0_Internal_Boolean_IRanchDroneSourceProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019487 RID: 103559 RVA: 0x005E6B98 File Offset: 0x005E4D98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322469, XrefRangeEnd = 322473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _PickNextDepositBehaviour_b__12_0(IRanchDroneSinkProgram b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.__c.NativeMethodInfoPtr__PickNextDepositBehaviour_b__12_0_Internal_Boolean_IRanchDroneSinkProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019488 RID: 103560 RVA: 0x005E6BE8 File Offset: 0x005E4DE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322473, XrefRangeEnd = 322477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _MaybeHasNextGatherBehaviour_b__13_0(IRanchDroneSourceProgram b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneProgramPlexer.__c.NativeMethodInfoPtr__MaybeHasNextGatherBehaviour_b__13_0_Internal_Boolean_IRanchDroneSourceProgram_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019489 RID: 103561 RVA: 0x000D3608 File Offset: 0x000D1808
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700813B RID: 33083
			// (get) Token: 0x0601948A RID: 103562 RVA: 0x005E6C38 File Offset: 0x005E4E38
			// (set) Token: 0x0601948B RID: 103563 RVA: 0x000D3611 File Offset: 0x000D1811
			public unsafe static RanchDroneProgramPlexer.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneProgramPlexer.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700813C RID: 33084
			// (get) Token: 0x0601948C RID: 103564 RVA: 0x005E6C60 File Offset: 0x005E4E60
			// (set) Token: 0x0601948D RID: 103565 RVA: 0x000D3623 File Offset: 0x000D1823
			public unsafe static Func<IRanchDroneSourceProgram, bool> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IRanchDroneSourceProgram, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700813D RID: 33085
			// (get) Token: 0x0601948E RID: 103566 RVA: 0x005E6C88 File Offset: 0x005E4E88
			// (set) Token: 0x0601948F RID: 103567 RVA: 0x000D3635 File Offset: 0x000D1835
			public unsafe static Func<IRanchDroneSinkProgram, bool> __9__12_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9__12_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IRanchDroneSinkProgram, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9__12_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700813E RID: 33086
			// (get) Token: 0x06019490 RID: 103568 RVA: 0x005E6CB0 File Offset: 0x005E4EB0
			// (set) Token: 0x06019491 RID: 103569 RVA: 0x000D3647 File Offset: 0x000D1847
			public unsafe static Func<IRanchDroneSourceProgram, bool> __9__13_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9__13_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<IRanchDroneSourceProgram, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RanchDroneProgramPlexer.__c.NativeFieldInfoPtr___9__13_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010579 RID: 66937
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0401057A RID: 66938
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x0401057B RID: 66939
			private static readonly IntPtr NativeFieldInfoPtr___9__12_0;

			// Token: 0x0401057C RID: 66940
			private static readonly IntPtr NativeFieldInfoPtr___9__13_0;

			// Token: 0x0401057D RID: 66941
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401057E RID: 66942
			private static readonly IntPtr NativeMethodInfoPtr__PickNextGatherBehaviour_b__11_0_Internal_Boolean_IRanchDroneSourceProgram_0;

			// Token: 0x0401057F RID: 66943
			private static readonly IntPtr NativeMethodInfoPtr__PickNextDepositBehaviour_b__12_0_Internal_Boolean_IRanchDroneSinkProgram_0;

			// Token: 0x04010580 RID: 66944
			private static readonly IntPtr NativeMethodInfoPtr__MaybeHasNextGatherBehaviour_b__13_0_Internal_Boolean_IRanchDroneSourceProgram_0;
		}
	}
}
