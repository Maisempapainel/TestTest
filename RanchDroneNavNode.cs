using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C29 RID: 3113
	[Serializable]
	public class RanchDroneNavNode : Il2CppSystem.Object
	{
		// Token: 0x06010032 RID: 65586 RVA: 0x00417E70 File Offset: 0x00416070
		// Note: this type is marked as 'beforefieldinit'.
		static RanchDroneNavNode()
		{
			Il2CppClassPointerStore<RanchDroneNavNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "RanchDroneNavNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RanchDroneNavNode>.NativeClassPtr);
			RanchDroneNavNode.NativeFieldInfoPtr_Id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavNode>.NativeClassPtr, "Id");
			RanchDroneNavNode.NativeFieldInfoPtr_Position = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavNode>.NativeClassPtr, "Position");
			RanchDroneNavNode.NativeFieldInfoPtr_GCost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavNode>.NativeClassPtr, "GCost");
			RanchDroneNavNode.NativeFieldInfoPtr_HCost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavNode>.NativeClassPtr, "HCost");
			RanchDroneNavNode.NativeFieldInfoPtr_Parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RanchDroneNavNode>.NativeClassPtr, "Parent");
			RanchDroneNavNode.NativeMethodInfoPtr_get_FCost_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavNode>.NativeClassPtr, 100694575);
			RanchDroneNavNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RanchDroneNavNode>.NativeClassPtr, 100694576);
		}

		// Token: 0x17005312 RID: 21266
		// (get) Token: 0x06010033 RID: 65587 RVA: 0x00417F2C File Offset: 0x0041612C
		public unsafe float FCost
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 322459, RefRangeEnd = 322463, XrefRangeStart = 322459, XrefRangeEnd = 322459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavNode.NativeMethodInfoPtr_get_FCost_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06010034 RID: 65588 RVA: 0x00417F68 File Offset: 0x00416168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 322463, XrefRangeEnd = 322465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RanchDroneNavNode(int id, Vector3 position) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RanchDroneNavNode>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref id;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RanchDroneNavNode.NativeMethodInfoPtr__ctor_Public_Void_Int32_Vector3_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06010035 RID: 65589 RVA: 0x00089F15 File Offset: 0x00088115
		public RanchDroneNavNode(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700530D RID: 21261
		// (get) Token: 0x06010036 RID: 65590 RVA: 0x00417FC0 File Offset: 0x004161C0
		// (set) Token: 0x06010037 RID: 65591 RVA: 0x00089F1E File Offset: 0x0008811E
		public unsafe int Id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavNode.NativeFieldInfoPtr_Id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavNode.NativeFieldInfoPtr_Id)) = value;
			}
		}

		// Token: 0x1700530E RID: 21262
		// (get) Token: 0x06010038 RID: 65592 RVA: 0x00417FE8 File Offset: 0x004161E8
		// (set) Token: 0x06010039 RID: 65593 RVA: 0x00089F39 File Offset: 0x00088139
		public unsafe Vector3 Position
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavNode.NativeFieldInfoPtr_Position);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavNode.NativeFieldInfoPtr_Position)) = value;
			}
		}

		// Token: 0x1700530F RID: 21263
		// (get) Token: 0x0601003A RID: 65594 RVA: 0x00418010 File Offset: 0x00416210
		// (set) Token: 0x0601003B RID: 65595 RVA: 0x00089F54 File Offset: 0x00088154
		public unsafe float GCost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavNode.NativeFieldInfoPtr_GCost);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavNode.NativeFieldInfoPtr_GCost)) = value;
			}
		}

		// Token: 0x17005310 RID: 21264
		// (get) Token: 0x0601003C RID: 65596 RVA: 0x00418038 File Offset: 0x00416238
		// (set) Token: 0x0601003D RID: 65597 RVA: 0x00089F6F File Offset: 0x0008816F
		public unsafe float HCost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavNode.NativeFieldInfoPtr_HCost);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavNode.NativeFieldInfoPtr_HCost)) = value;
			}
		}

		// Token: 0x17005311 RID: 21265
		// (get) Token: 0x0601003E RID: 65598 RVA: 0x00418060 File Offset: 0x00416260
		// (set) Token: 0x0601003F RID: 65599 RVA: 0x00089F8A File Offset: 0x0008818A
		public unsafe RanchDroneNavNode Parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavNode.NativeFieldInfoPtr_Parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RanchDroneNavNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RanchDroneNavNode.NativeFieldInfoPtr_Parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A638 RID: 42552
		private static readonly IntPtr NativeFieldInfoPtr_Id;

		// Token: 0x0400A639 RID: 42553
		private static readonly IntPtr NativeFieldInfoPtr_Position;

		// Token: 0x0400A63A RID: 42554
		private static readonly IntPtr NativeFieldInfoPtr_GCost;

		// Token: 0x0400A63B RID: 42555
		private static readonly IntPtr NativeFieldInfoPtr_HCost;

		// Token: 0x0400A63C RID: 42556
		private static readonly IntPtr NativeFieldInfoPtr_Parent;

		// Token: 0x0400A63D RID: 42557
		private static readonly IntPtr NativeMethodInfoPtr_get_FCost_Public_get_Single_0;

		// Token: 0x0400A63E RID: 42558
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Vector3_0;
	}
}
