using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008A3 RID: 2211
	public class DroneTargetOptionEntry : Il2CppSystem.Object
	{
		// Token: 0x0600B36E RID: 45934 RVA: 0x00323B30 File Offset: 0x00321D30
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTargetOptionEntry()
		{
			Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneTargetOptionEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr);
			DroneTargetOptionEntry.NativeFieldInfoPtr_Definition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, "Definition");
			DroneTargetOptionEntry.NativeFieldInfoPtr_SingleTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, "SingleTarget");
			DroneTargetOptionEntry.NativeFieldInfoPtr_OverrideSortIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, "OverrideSortIndex");
			DroneTargetOptionEntry.NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685327);
			DroneTargetOptionEntry.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskTargetType_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685328);
			DroneTargetOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_Icon_Private_Virtual_Final_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685329);
			DroneTargetOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685330);
			DroneTargetOptionEntry.NativeMethodInfoPtr_get_Type_Public_get_DroneTaskTargetType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685331);
			DroneTargetOptionEntry.NativeMethodInfoPtr_get_IsAvailable_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685332);
			DroneTargetOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685333);
			DroneTargetOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685334);
			DroneTargetOptionEntry.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685335);
			DroneTargetOptionEntry.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DroneTargetOptionEntry_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685336);
			DroneTargetOptionEntry.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DroneTargetOptionEntry_DroneTargetOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr, 100685337);
		}

		// Token: 0x17003856 RID: 14422
		// (get) Token: 0x0600B36F RID: 45935 RVA: 0x00323C78 File Offset: 0x00321E78
		public unsafe virtual int SortIndex
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 228206, RefRangeEnd = 228208, XrefRangeStart = 228199, XrefRangeEnd = 228206, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTargetOptionEntry.NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B370 RID: 45936 RVA: 0x00323CB4 File Offset: 0x00321EB4
		[CallerCount(121)]
		[CachedScanResults(RefRangeStart = 83, RefRangeEnd = 204, XrefRangeStart = 83, XrefRangeEnd = 204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTargetOptionEntry(IDroneUIProgramDefinition<DroneTaskTargetType> definition, IdentifiableType singleTarget) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTargetOptionEntry>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(singleTarget);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTargetOptionEntry.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskTargetType_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17003857 RID: 14423
		// (get) Token: 0x0600B371 RID: 45937 RVA: 0x00323D14 File Offset: 0x00321F14
		public unsafe virtual Sprite Icon
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228208, XrefRangeEnd = 228215, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTargetOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_Icon_Private_Virtual_Final_New_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x17003858 RID: 14424
		// (get) Token: 0x0600B372 RID: 45938 RVA: 0x00323D54 File Offset: 0x00321F54
		public unsafe virtual LocalizedString DisplayName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228215, XrefRangeEnd = 228219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTargetOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17003859 RID: 14425
		// (get) Token: 0x0600B373 RID: 45939 RVA: 0x00323D94 File Offset: 0x00321F94
		public unsafe DroneTaskTargetType Type
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 228222, RefRangeEnd = 228226, XrefRangeStart = 228219, XrefRangeEnd = 228222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTargetOptionEntry.NativeMethodInfoPtr_get_Type_Public_get_DroneTaskTargetType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700385A RID: 14426
		// (get) Token: 0x0600B374 RID: 45940 RVA: 0x00323DD0 File Offset: 0x00321FD0
		public unsafe virtual bool IsAvailable
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 228232, RefRangeEnd = 228233, XrefRangeStart = 228226, XrefRangeEnd = 228232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTargetOptionEntry.NativeMethodInfoPtr_get_IsAvailable_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B375 RID: 45941 RVA: 0x00323E0C File Offset: 0x0032200C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228233, XrefRangeEnd = 228238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Equals(DroneTargetOptionEntry other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTargetOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DroneTargetOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B376 RID: 45942 RVA: 0x00323E5C File Offset: 0x0032205C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228238, XrefRangeEnd = 228250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Il2CppSystem.Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneTargetOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B377 RID: 45943 RVA: 0x00323EB4 File Offset: 0x003220B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228250, XrefRangeEnd = 228256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneTargetOptionEntry.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B378 RID: 45944 RVA: 0x00323EFC File Offset: 0x003220FC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 127996, RefRangeEnd = 128001, XrefRangeStart = 127996, XrefRangeEnd = 128001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(DroneTargetOptionEntry left, DroneTargetOptionEntry right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTargetOptionEntry.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DroneTargetOptionEntry_DroneTargetOptionEntry_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B379 RID: 45945 RVA: 0x00323F50 File Offset: 0x00322150
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 128002, RefRangeEnd = 128011, XrefRangeStart = 128002, XrefRangeEnd = 128011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(DroneTargetOptionEntry left, DroneTargetOptionEntry right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTargetOptionEntry.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DroneTargetOptionEntry_DroneTargetOptionEntry_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B37A RID: 45946 RVA: 0x0005FCA7 File Offset: 0x0005DEA7
		public DroneTargetOptionEntry(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003853 RID: 14419
		// (get) Token: 0x0600B37B RID: 45947 RVA: 0x00323FA4 File Offset: 0x003221A4
		// (set) Token: 0x0600B37C RID: 45948 RVA: 0x0005FCB0 File Offset: 0x0005DEB0
		public unsafe IDroneUIProgramDefinition<DroneTaskTargetType> Definition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTargetOptionEntry.NativeFieldInfoPtr_Definition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskTargetType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTargetOptionEntry.NativeFieldInfoPtr_Definition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003854 RID: 14420
		// (get) Token: 0x0600B37D RID: 45949 RVA: 0x00323FD4 File Offset: 0x003221D4
		// (set) Token: 0x0600B37E RID: 45950 RVA: 0x0005FCCF File Offset: 0x0005DECF
		public unsafe IdentifiableType SingleTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTargetOptionEntry.NativeFieldInfoPtr_SingleTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTargetOptionEntry.NativeFieldInfoPtr_SingleTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003855 RID: 14421
		// (get) Token: 0x0600B37F RID: 45951 RVA: 0x00324004 File Offset: 0x00322204
		// (set) Token: 0x0600B380 RID: 45952 RVA: 0x0005FCEE File Offset: 0x0005DEEE
		public Nullable<int> OverrideSortIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTargetOptionEntry.NativeFieldInfoPtr_OverrideSortIndex);
				return new Nullable<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTargetOptionEntry.NativeFieldInfoPtr_OverrideSortIndex), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Nullable<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x04007583 RID: 30083
		private static readonly IntPtr NativeFieldInfoPtr_Definition;

		// Token: 0x04007584 RID: 30084
		private static readonly IntPtr NativeFieldInfoPtr_SingleTarget;

		// Token: 0x04007585 RID: 30085
		private static readonly IntPtr NativeFieldInfoPtr_OverrideSortIndex;

		// Token: 0x04007586 RID: 30086
		private static readonly IntPtr NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04007587 RID: 30087
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskTargetType_IdentifiableType_0;

		// Token: 0x04007588 RID: 30088
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_Icon_Private_Virtual_Final_New_get_Sprite_0;

		// Token: 0x04007589 RID: 30089
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x0400758A RID: 30090
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_DroneTaskTargetType_0;

		// Token: 0x0400758B RID: 30091
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAvailable_Public_Virtual_Final_New_get_Boolean_0;

		// Token: 0x0400758C RID: 30092
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DroneTargetOptionEntry_0;

		// Token: 0x0400758D RID: 30093
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400758E RID: 30094
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400758F RID: 30095
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DroneTargetOptionEntry_DroneTargetOptionEntry_0;

		// Token: 0x04007590 RID: 30096
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DroneTargetOptionEntry_DroneTargetOptionEntry_0;
	}
}
