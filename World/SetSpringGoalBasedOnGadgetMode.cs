using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Springs;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.World
{
	// Token: 0x02000446 RID: 1094
	public class SetSpringGoalBasedOnGadgetMode : MonoBehaviour
	{
		// Token: 0x06005EE7 RID: 24295 RVA: 0x0020C1CC File Offset: 0x0020A3CC
		// Note: this type is marked as 'beforefieldinit'.
		static SetSpringGoalBasedOnGadgetMode()
		{
			Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.World", "SetSpringGoalBasedOnGadgetMode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr);
			SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__playerState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr, "_playerState");
			SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__spring = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr, "_spring");
			SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__offGoal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr, "_offGoal");
			SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__onGoal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr, "_onGoal");
			SetSpringGoalBasedOnGadgetMode.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr, 100675551);
			SetSpringGoalBasedOnGadgetMode.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr, 100675552);
			SetSpringGoalBasedOnGadgetMode.NativeMethodInfoPtr_OnGadgetModeChanged_Private_Void_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr, 100675553);
			SetSpringGoalBasedOnGadgetMode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr, 100675554);
		}

		// Token: 0x06005EE8 RID: 24296 RVA: 0x0020C29C File Offset: 0x0020A49C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141124, XrefRangeEnd = 141138, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SetSpringGoalBasedOnGadgetMode.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EE9 RID: 24297 RVA: 0x0020C2D0 File Offset: 0x0020A4D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141138, XrefRangeEnd = 141148, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SetSpringGoalBasedOnGadgetMode.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EEA RID: 24298 RVA: 0x0020C304 File Offset: 0x0020A504
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 141148, XrefRangeEnd = 141151, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGadgetModeChanged(bool oldValue, bool newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref oldValue;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SetSpringGoalBasedOnGadgetMode.NativeMethodInfoPtr_OnGadgetModeChanged_Private_Void_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EEB RID: 24299 RVA: 0x0020C350 File Offset: 0x0020A550
		[CallerCount(391)]
		[CachedScanResults(RefRangeStart = 1566, RefRangeEnd = 1957, XrefRangeStart = 1566, XrefRangeEnd = 1957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SetSpringGoalBasedOnGadgetMode() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SetSpringGoalBasedOnGadgetMode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SetSpringGoalBasedOnGadgetMode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06005EEC RID: 24300 RVA: 0x00033A90 File Offset: 0x00031C90
		public SetSpringGoalBasedOnGadgetMode(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001E72 RID: 7794
		// (get) Token: 0x06005EED RID: 24301 RVA: 0x0020C38C File Offset: 0x0020A58C
		// (set) Token: 0x06005EEE RID: 24302 RVA: 0x00033A99 File Offset: 0x00031C99
		public unsafe PlayerState _playerState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__playerState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PlayerState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__playerState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E73 RID: 7795
		// (get) Token: 0x06005EEF RID: 24303 RVA: 0x0020C3BC File Offset: 0x0020A5BC
		// (set) Token: 0x06005EF0 RID: 24304 RVA: 0x00033AB8 File Offset: 0x00031CB8
		public unsafe Spring _spring
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__spring);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Spring>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__spring), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001E74 RID: 7796
		// (get) Token: 0x06005EF1 RID: 24305 RVA: 0x0020C3EC File Offset: 0x0020A5EC
		// (set) Token: 0x06005EF2 RID: 24306 RVA: 0x00033AD7 File Offset: 0x00031CD7
		public unsafe float _offGoal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__offGoal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__offGoal)) = value;
			}
		}

		// Token: 0x17001E75 RID: 7797
		// (get) Token: 0x06005EF3 RID: 24307 RVA: 0x0020C414 File Offset: 0x0020A614
		// (set) Token: 0x06005EF4 RID: 24308 RVA: 0x00033AF2 File Offset: 0x00031CF2
		public unsafe float _onGoal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__onGoal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SetSpringGoalBasedOnGadgetMode.NativeFieldInfoPtr__onGoal)) = value;
			}
		}

		// Token: 0x04003E0C RID: 15884
		private static readonly IntPtr NativeFieldInfoPtr__playerState;

		// Token: 0x04003E0D RID: 15885
		private static readonly IntPtr NativeFieldInfoPtr__spring;

		// Token: 0x04003E0E RID: 15886
		private static readonly IntPtr NativeFieldInfoPtr__offGoal;

		// Token: 0x04003E0F RID: 15887
		private static readonly IntPtr NativeFieldInfoPtr__onGoal;

		// Token: 0x04003E10 RID: 15888
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04003E11 RID: 15889
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04003E12 RID: 15890
		private static readonly IntPtr NativeMethodInfoPtr_OnGadgetModeChanged_Private_Void_Boolean_Boolean_0;

		// Token: 0x04003E13 RID: 15891
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
