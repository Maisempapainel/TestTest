using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Drone;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008A1 RID: 2209
	public class DroneSourceOptionEntry : Il2CppSystem.Object
	{
		// Token: 0x0600B35B RID: 45915 RVA: 0x00323684 File Offset: 0x00321884
		// Note: this type is marked as 'beforefieldinit'.
		static DroneSourceOptionEntry()
		{
			Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneSourceOptionEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr);
			DroneSourceOptionEntry.NativeFieldInfoPtr_Definition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, "Definition");
			DroneSourceOptionEntry.NativeFieldInfoPtr_SourceProgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, "SourceProgram");
			DroneSourceOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_Icon_Private_Virtual_Final_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, 100685316);
			DroneSourceOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, 100685317);
			DroneSourceOptionEntry.NativeMethodInfoPtr_get_Type_Public_get_DroneTaskSourceType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, 100685318);
			DroneSourceOptionEntry.NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, 100685319);
			DroneSourceOptionEntry.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, 100685320);
			DroneSourceOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, 100685321);
			DroneSourceOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, 100685322);
			DroneSourceOptionEntry.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, 100685323);
			DroneSourceOptionEntry.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DroneSourceOptionEntry_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, 100685324);
			DroneSourceOptionEntry.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DroneSourceOptionEntry_DroneSourceOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr, 100685325);
		}

		// Token: 0x1700384F RID: 14415
		// (get) Token: 0x0600B35C RID: 45916 RVA: 0x003237A4 File Offset: 0x003219A4
		public unsafe virtual Sprite Icon
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228162, XrefRangeEnd = 228166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneSourceOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_Icon_Private_Virtual_Final_New_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x17003850 RID: 14416
		// (get) Token: 0x0600B35D RID: 45917 RVA: 0x003237E4 File Offset: 0x003219E4
		public unsafe virtual LocalizedString DisplayName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228166, XrefRangeEnd = 228170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneSourceOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x17003851 RID: 14417
		// (get) Token: 0x0600B35E RID: 45918 RVA: 0x00323824 File Offset: 0x00321A24
		public unsafe DroneTaskSourceType Type
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 228173, RefRangeEnd = 228175, XrefRangeStart = 228170, XrefRangeEnd = 228173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneSourceOptionEntry.NativeMethodInfoPtr_get_Type_Public_get_DroneTaskSourceType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17003852 RID: 14418
		// (get) Token: 0x0600B35F RID: 45919 RVA: 0x00323860 File Offset: 0x00321A60
		public unsafe virtual int SortIndex
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228175, XrefRangeEnd = 228179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneSourceOptionEntry.NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B360 RID: 45920 RVA: 0x0032389C File Offset: 0x00321A9C
		[CallerCount(121)]
		[CachedScanResults(RefRangeStart = 83, RefRangeEnd = 204, XrefRangeStart = 83, XrefRangeEnd = 204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneSourceOptionEntry(IDroneUIProgramDefinition<DroneTaskSourceType> definition, DroneTaskSource program) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneSourceOptionEntry>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(program);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneSourceOptionEntry.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B361 RID: 45921 RVA: 0x003238FC File Offset: 0x00321AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Equals(DroneSourceOptionEntry other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneSourceOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DroneSourceOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B362 RID: 45922 RVA: 0x0032394C File Offset: 0x00321B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228179, XrefRangeEnd = 228187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Il2CppSystem.Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneSourceOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B363 RID: 45923 RVA: 0x003239A4 File Offset: 0x00321BA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228187, XrefRangeEnd = 228196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneSourceOptionEntry.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B364 RID: 45924 RVA: 0x003239EC File Offset: 0x00321BEC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 127996, RefRangeEnd = 128001, XrefRangeStart = 127996, XrefRangeEnd = 128001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(DroneSourceOptionEntry left, DroneSourceOptionEntry right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneSourceOptionEntry.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DroneSourceOptionEntry_DroneSourceOptionEntry_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B365 RID: 45925 RVA: 0x00323A40 File Offset: 0x00321C40
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 128002, RefRangeEnd = 128011, XrefRangeStart = 128002, XrefRangeEnd = 128011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(DroneSourceOptionEntry left, DroneSourceOptionEntry right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneSourceOptionEntry.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DroneSourceOptionEntry_DroneSourceOptionEntry_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B366 RID: 45926 RVA: 0x0005FC1E File Offset: 0x0005DE1E
		public DroneSourceOptionEntry(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x1700384D RID: 14413
		// (get) Token: 0x0600B367 RID: 45927 RVA: 0x00323A94 File Offset: 0x00321C94
		// (set) Token: 0x0600B368 RID: 45928 RVA: 0x0005FC27 File Offset: 0x0005DE27
		public unsafe IDroneUIProgramDefinition<DroneTaskSourceType> Definition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneSourceOptionEntry.NativeFieldInfoPtr_Definition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskSourceType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneSourceOptionEntry.NativeFieldInfoPtr_Definition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700384E RID: 14414
		// (get) Token: 0x0600B369 RID: 45929 RVA: 0x00323AC4 File Offset: 0x00321CC4
		// (set) Token: 0x0600B36A RID: 45930 RVA: 0x0005FC46 File Offset: 0x0005DE46
		public unsafe DroneTaskSource SourceProgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneSourceOptionEntry.NativeFieldInfoPtr_SourceProgram);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskSource>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneSourceOptionEntry.NativeFieldInfoPtr_SourceProgram), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04007576 RID: 30070
		private static readonly IntPtr NativeFieldInfoPtr_Definition;

		// Token: 0x04007577 RID: 30071
		private static readonly IntPtr NativeFieldInfoPtr_SourceProgram;

		// Token: 0x04007578 RID: 30072
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_Icon_Private_Virtual_Final_New_get_Sprite_0;

		// Token: 0x04007579 RID: 30073
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x0400757A RID: 30074
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_DroneTaskSourceType_0;

		// Token: 0x0400757B RID: 30075
		private static readonly IntPtr NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x0400757C RID: 30076
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSourceType_DroneTaskSource_0;

		// Token: 0x0400757D RID: 30077
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DroneSourceOptionEntry_0;

		// Token: 0x0400757E RID: 30078
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x0400757F RID: 30079
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04007580 RID: 30080
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DroneSourceOptionEntry_DroneSourceOptionEntry_0;

		// Token: 0x04007581 RID: 30081
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DroneSourceOptionEntry_DroneSourceOptionEntry_0;
	}
}
