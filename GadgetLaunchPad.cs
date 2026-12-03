using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppSystem;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x0200007C RID: 124
	public class GadgetLaunchPad : SRBehaviour
	{
		// Token: 0x06000AAC RID: 2732 RVA: 0x00101328 File Offset: 0x000FF528
		// Note: this type is marked as 'beforefieldinit'.
		static GadgetLaunchPad()
		{
			Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "GadgetLaunchPad");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr);
			GadgetLaunchPad.NativeFieldInfoPtr_onActivationFX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr, "onActivationFX");
			GadgetLaunchPad.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr, "target");
			GadgetLaunchPad.NativeFieldInfoPtr_jumpHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr, "jumpHeight");
			GadgetLaunchPad.NativeFieldInfoPtr_jumpTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr, "jumpTime");
			GadgetLaunchPad.NativeFieldInfoPtr_animationCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr, "animationCurve");
			GadgetLaunchPad.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr, 100664622);
			GadgetLaunchPad.NativeMethodInfoPtr_BezierPoint_Private_Vector3_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr, 100664623);
			GadgetLaunchPad.NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr, 100664624);
			GadgetLaunchPad.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr, 100664625);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0010140C File Offset: 0x000FF60C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43387, XrefRangeEnd = 43433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnTriggerEnter(Collider other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLaunchPad.NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x00101450 File Offset: 0x000FF650
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 43446, RefRangeEnd = 43448, XrefRangeStart = 43433, XrefRangeEnd = 43446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector3 BezierPoint(float t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLaunchPad.NativeMethodInfoPtr_BezierPoint_Private_Vector3_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0010149C File Offset: 0x000FF69C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43448, XrefRangeEnd = 43478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDrawGizmos()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLaunchPad.NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB0 RID: 2736 RVA: 0x001014D0 File Offset: 0x000FF6D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43478, XrefRangeEnd = 43479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GadgetLaunchPad() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLaunchPad.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000AB1 RID: 2737 RVA: 0x00007223 File Offset: 0x00005423
		public GadgetLaunchPad(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x0010150C File Offset: 0x000FF70C
		// (set) Token: 0x06000AB3 RID: 2739 RVA: 0x0000722C File Offset: 0x0000542C
		public unsafe GameObject onActivationFX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.NativeFieldInfoPtr_onActivationFX);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.NativeFieldInfoPtr_onActivationFX), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x06000AB4 RID: 2740 RVA: 0x0010153C File Offset: 0x000FF73C
		// (set) Token: 0x06000AB5 RID: 2741 RVA: 0x0000724B File Offset: 0x0000544B
		public unsafe Transform target
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.NativeFieldInfoPtr_target);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x06000AB6 RID: 2742 RVA: 0x0010156C File Offset: 0x000FF76C
		// (set) Token: 0x06000AB7 RID: 2743 RVA: 0x0000726A File Offset: 0x0000546A
		public unsafe float jumpHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.NativeFieldInfoPtr_jumpHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.NativeFieldInfoPtr_jumpHeight)) = value;
			}
		}

		// Token: 0x17000374 RID: 884
		// (get) Token: 0x06000AB8 RID: 2744 RVA: 0x00101594 File Offset: 0x000FF794
		// (set) Token: 0x06000AB9 RID: 2745 RVA: 0x00007285 File Offset: 0x00005485
		public unsafe float jumpTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.NativeFieldInfoPtr_jumpTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.NativeFieldInfoPtr_jumpTime)) = value;
			}
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x001015BC File Offset: 0x000FF7BC
		// (set) Token: 0x06000ABB RID: 2747 RVA: 0x000072A0 File Offset: 0x000054A0
		public unsafe AnimationCurve animationCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.NativeFieldInfoPtr_animationCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnimationCurve>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.NativeFieldInfoPtr_animationCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040006DB RID: 1755
		private static readonly IntPtr NativeFieldInfoPtr_onActivationFX;

		// Token: 0x040006DC RID: 1756
		private static readonly IntPtr NativeFieldInfoPtr_target;

		// Token: 0x040006DD RID: 1757
		private static readonly IntPtr NativeFieldInfoPtr_jumpHeight;

		// Token: 0x040006DE RID: 1758
		private static readonly IntPtr NativeFieldInfoPtr_jumpTime;

		// Token: 0x040006DF RID: 1759
		private static readonly IntPtr NativeFieldInfoPtr_animationCurve;

		// Token: 0x040006E0 RID: 1760
		private static readonly IntPtr NativeMethodInfoPtr_OnTriggerEnter_Private_Void_Collider_0;

		// Token: 0x040006E1 RID: 1761
		private static readonly IntPtr NativeMethodInfoPtr_BezierPoint_Private_Vector3_Single_0;

		// Token: 0x040006E2 RID: 1762
		private static readonly IntPtr NativeMethodInfoPtr_OnDrawGizmos_Private_Void_0;

		// Token: 0x040006E3 RID: 1763
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000F45 RID: 3909
		[ObfuscatedName("GadgetLaunchPad+<>c__DisplayClass5_0")]
		public sealed class __c__DisplayClass5_0 : Il2CppSystem.Object
		{
			// Token: 0x06013F7C RID: 81788 RVA: 0x004E2E54 File Offset: 0x004E1054
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass5_0()
			{
				Il2CppClassPointerStore<GadgetLaunchPad.__c__DisplayClass5_0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<GadgetLaunchPad>.NativeClassPtr, "<>c__DisplayClass5_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GadgetLaunchPad.__c__DisplayClass5_0>.NativeClassPtr);
				GadgetLaunchPad.__c__DisplayClass5_0.NativeFieldInfoPtr_playerController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetLaunchPad.__c__DisplayClass5_0>.NativeClassPtr, "playerController");
				GadgetLaunchPad.__c__DisplayClass5_0.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetLaunchPad.__c__DisplayClass5_0>.NativeClassPtr, "<>4__this");
				GadgetLaunchPad.__c__DisplayClass5_0.NativeFieldInfoPtr_tweenVal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GadgetLaunchPad.__c__DisplayClass5_0>.NativeClassPtr, "tweenVal");
				GadgetLaunchPad.__c__DisplayClass5_0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLaunchPad.__c__DisplayClass5_0>.NativeClassPtr, 100664626);
				GadgetLaunchPad.__c__DisplayClass5_0.NativeMethodInfoPtr__OnTriggerEnter_b__0_Internal_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLaunchPad.__c__DisplayClass5_0>.NativeClassPtr, 100664627);
				GadgetLaunchPad.__c__DisplayClass5_0.NativeMethodInfoPtr__OnTriggerEnter_b__1_Internal_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GadgetLaunchPad.__c__DisplayClass5_0>.NativeClassPtr, 100664628);
			}

			// Token: 0x06013F7D RID: 81789 RVA: 0x004E2EF8 File Offset: 0x004E10F8
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass5_0() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GadgetLaunchPad.__c__DisplayClass5_0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLaunchPad.__c__DisplayClass5_0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F7E RID: 81790 RVA: 0x004E2F34 File Offset: 0x004E1134
			[CallerCount(0)]
			public unsafe float _OnTriggerEnter_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLaunchPad.__c__DisplayClass5_0.NativeMethodInfoPtr__OnTriggerEnter_b__0_Internal_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06013F7F RID: 81791 RVA: 0x004E2F70 File Offset: 0x004E1170
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 43383, XrefRangeEnd = 43387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _OnTriggerEnter_b__1(float t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref t;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GadgetLaunchPad.__c__DisplayClass5_0.NativeMethodInfoPtr__OnTriggerEnter_b__1_Internal_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06013F80 RID: 81792 RVA: 0x000ABEF1 File Offset: 0x000AA0F1
			public __c__DisplayClass5_0(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700674F RID: 26447
			// (get) Token: 0x06013F81 RID: 81793 RVA: 0x004E2FB0 File Offset: 0x004E11B0
			// (set) Token: 0x06013F82 RID: 81794 RVA: 0x000ABEFA File Offset: 0x000AA0FA
			public unsafe IPlayerController playerController
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.__c__DisplayClass5_0.NativeFieldInfoPtr_playerController);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPlayerController>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.__c__DisplayClass5_0.NativeFieldInfoPtr_playerController), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006750 RID: 26448
			// (get) Token: 0x06013F83 RID: 81795 RVA: 0x004E2FE0 File Offset: 0x004E11E0
			// (set) Token: 0x06013F84 RID: 81796 RVA: 0x000ABF19 File Offset: 0x000AA119
			public unsafe GadgetLaunchPad __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.__c__DisplayClass5_0.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GadgetLaunchPad>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.__c__DisplayClass5_0.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17006751 RID: 26449
			// (get) Token: 0x06013F85 RID: 81797 RVA: 0x004E3010 File Offset: 0x004E1210
			// (set) Token: 0x06013F86 RID: 81798 RVA: 0x000ABF38 File Offset: 0x000AA138
			public unsafe float tweenVal
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.__c__DisplayClass5_0.NativeFieldInfoPtr_tweenVal);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GadgetLaunchPad.__c__DisplayClass5_0.NativeFieldInfoPtr_tweenVal)) = value;
				}
			}

			// Token: 0x0400CE5E RID: 52830
			private static readonly IntPtr NativeFieldInfoPtr_playerController;

			// Token: 0x0400CE5F RID: 52831
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400CE60 RID: 52832
			private static readonly IntPtr NativeFieldInfoPtr_tweenVal;

			// Token: 0x0400CE61 RID: 52833
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400CE62 RID: 52834
			private static readonly IntPtr NativeMethodInfoPtr__OnTriggerEnter_b__0_Internal_Single_0;

			// Token: 0x0400CE63 RID: 52835
			private static readonly IntPtr NativeMethodInfoPtr__OnTriggerEnter_b__1_Internal_Void_Single_0;
		}
	}
}
