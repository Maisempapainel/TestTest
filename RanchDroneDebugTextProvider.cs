using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C24 RID: 3108
	public class RanchDroneDebugTextProvider : MonoBehaviour
	{
		// Token: 0x0600FF61 RID: 65377 RVA: 0x0041582C File Offset: 0x00413A2C
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneDebugTextProvider()
		{
			Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneDebugTextProvider");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr);
			RanchDroneDebugTextProvider.NativeFieldInfoPtr__stringBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "_stringBuilder");
			RanchDroneDebugTextProvider.NativeFieldInfoPtr_Title = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "Title");
			RanchDroneDebugTextProvider.NativeFieldInfoPtr_Inventory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "Inventory");
			RanchDroneDebugTextProvider.NativeFieldInfoPtr_TaskTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "TaskTarget");
			RanchDroneDebugTextProvider.NativeFieldInfoPtr_TaskSource = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "TaskSource");
			RanchDroneDebugTextProvider.NativeFieldInfoPtr_TaskSink = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "TaskSink");
			RanchDroneDebugTextProvider.NativeFieldInfoPtr_Behavior = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "Behavior");
			RanchDroneDebugTextProvider.NativeFieldInfoPtr_BehaviorState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "BehaviorState");
			RanchDroneDebugTextProvider.NativeFieldInfoPtr_Energy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "Energy");
			RanchDroneDebugTextProvider.NativeFieldInfoPtr_PathingState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "PathingState");
			RanchDroneDebugTextProvider.NativeFieldInfoPtr_Speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, "Speed");
			RanchDroneDebugTextProvider.NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, 100694507);
			RanchDroneDebugTextProvider.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr, 100694508);
		}

		// Token: 0x0600FF62 RID: 65378 RVA: 0x00415960 File Offset: 0x00413B60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 321997, XrefRangeEnd = 322021, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetDebugHUDText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneDebugTextProvider.NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600FF63 RID: 65379 RVA: 0x00415998 File Offset: 0x00413B98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322021, XrefRangeEnd = 322027, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneDebugTextProvider() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneDebugTextProvider>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneDebugTextProvider.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FF64 RID: 65380 RVA: 0x000896FF File Offset: 0x000878FF
		public RanchDroneDebugTextProvider(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170052B7 RID: 21175
		// (get) Token: 0x0600FF65 RID: 65381 RVA: 0x004159D4 File Offset: 0x00413BD4
		// (set) Token: 0x0600FF66 RID: 65382 RVA: 0x00089708 File Offset: 0x00087908
		public unsafe StringBuilder _stringBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr__stringBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr__stringBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170052B8 RID: 21176
		// (get) Token: 0x0600FF67 RID: 65383 RVA: 0x00415A04 File Offset: 0x00413C04
		// (set) Token: 0x0600FF68 RID: 65384 RVA: 0x00089727 File Offset: 0x00087927
		public unsafe string Title
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_Title);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_Title), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170052B9 RID: 21177
		// (get) Token: 0x0600FF69 RID: 65385 RVA: 0x00415A2C File Offset: 0x00413C2C
		// (set) Token: 0x0600FF6A RID: 65386 RVA: 0x00089746 File Offset: 0x00087946
		public unsafe string Inventory
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_Inventory);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_Inventory), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170052BA RID: 21178
		// (get) Token: 0x0600FF6B RID: 65387 RVA: 0x00415A54 File Offset: 0x00413C54
		// (set) Token: 0x0600FF6C RID: 65388 RVA: 0x00089765 File Offset: 0x00087965
		public unsafe string TaskTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_TaskTarget);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_TaskTarget), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170052BB RID: 21179
		// (get) Token: 0x0600FF6D RID: 65389 RVA: 0x00415A7C File Offset: 0x00413C7C
		// (set) Token: 0x0600FF6E RID: 65390 RVA: 0x00089784 File Offset: 0x00087984
		public unsafe string TaskSource
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_TaskSource);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_TaskSource), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170052BC RID: 21180
		// (get) Token: 0x0600FF6F RID: 65391 RVA: 0x00415AA4 File Offset: 0x00413CA4
		// (set) Token: 0x0600FF70 RID: 65392 RVA: 0x000897A3 File Offset: 0x000879A3
		public unsafe string TaskSink
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_TaskSink);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_TaskSink), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170052BD RID: 21181
		// (get) Token: 0x0600FF71 RID: 65393 RVA: 0x00415ACC File Offset: 0x00413CCC
		// (set) Token: 0x0600FF72 RID: 65394 RVA: 0x000897C2 File Offset: 0x000879C2
		public unsafe string Behavior
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_Behavior);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_Behavior), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170052BE RID: 21182
		// (get) Token: 0x0600FF73 RID: 65395 RVA: 0x00415AF4 File Offset: 0x00413CF4
		// (set) Token: 0x0600FF74 RID: 65396 RVA: 0x000897E1 File Offset: 0x000879E1
		public unsafe string BehaviorState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_BehaviorState);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_BehaviorState), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170052BF RID: 21183
		// (get) Token: 0x0600FF75 RID: 65397 RVA: 0x00415B1C File Offset: 0x00413D1C
		// (set) Token: 0x0600FF76 RID: 65398 RVA: 0x00089800 File Offset: 0x00087A00
		public unsafe string Energy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_Energy);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_Energy), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170052C0 RID: 21184
		// (get) Token: 0x0600FF77 RID: 65399 RVA: 0x00415B44 File Offset: 0x00413D44
		// (set) Token: 0x0600FF78 RID: 65400 RVA: 0x0008981F File Offset: 0x00087A1F
		public unsafe string PathingState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_PathingState);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_PathingState), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170052C1 RID: 21185
		// (get) Token: 0x0600FF79 RID: 65401 RVA: 0x00415B6C File Offset: 0x00413D6C
		// (set) Token: 0x0600FF7A RID: 65402 RVA: 0x0008983E File Offset: 0x00087A3E
		public unsafe string Speed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_Speed);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneDebugTextProvider.NativeFieldInfoPtr_Speed), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400A5B9 RID: 42425
		private static readonly IntPtr NativeFieldInfoPtr__stringBuilder;

		// Token: 0x0400A5BA RID: 42426
		private static readonly IntPtr NativeFieldInfoPtr_Title;

		// Token: 0x0400A5BB RID: 42427
		private static readonly IntPtr NativeFieldInfoPtr_Inventory;

		// Token: 0x0400A5BC RID: 42428
		private static readonly IntPtr NativeFieldInfoPtr_TaskTarget;

		// Token: 0x0400A5BD RID: 42429
		private static readonly IntPtr NativeFieldInfoPtr_TaskSource;

		// Token: 0x0400A5BE RID: 42430
		private static readonly IntPtr NativeFieldInfoPtr_TaskSink;

		// Token: 0x0400A5BF RID: 42431
		private static readonly IntPtr NativeFieldInfoPtr_Behavior;

		// Token: 0x0400A5C0 RID: 42432
		private static readonly IntPtr NativeFieldInfoPtr_BehaviorState;

		// Token: 0x0400A5C1 RID: 42433
		private static readonly IntPtr NativeFieldInfoPtr_Energy;

		// Token: 0x0400A5C2 RID: 42434
		private static readonly IntPtr NativeFieldInfoPtr_PathingState;

		// Token: 0x0400A5C3 RID: 42435
		private static readonly IntPtr NativeFieldInfoPtr_Speed;

		// Token: 0x0400A5C4 RID: 42436
		private static readonly IntPtr NativeMethodInfoPtr_GetDebugHUDText_Public_Virtual_Final_New_String_0;

		// Token: 0x0400A5C5 RID: 42437
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
