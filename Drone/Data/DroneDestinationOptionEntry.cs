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
	// Token: 0x02000893 RID: 2195
	public class DroneDestinationOptionEntry : Il2CppSystem.Object
	{
		// Token: 0x0600B247 RID: 45639 RVA: 0x0031F100 File Offset: 0x0031D300
		// Note: this type is marked as 'beforefieldinit'.
		static DroneDestinationOptionEntry()
		{
			Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneDestinationOptionEntry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr);
			DroneDestinationOptionEntry.NativeFieldInfoPtr_Definition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, "Definition");
			DroneDestinationOptionEntry.NativeFieldInfoPtr_SinkProgram = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, "SinkProgram");
			DroneDestinationOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_Icon_Private_Virtual_Final_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, 100685134);
			DroneDestinationOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, 100685135);
			DroneDestinationOptionEntry.NativeMethodInfoPtr_get_Type_Public_get_DroneTaskSinkType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, 100685136);
			DroneDestinationOptionEntry.NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, 100685137);
			DroneDestinationOptionEntry.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSink_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, 100685138);
			DroneDestinationOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DroneDestinationOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, 100685139);
			DroneDestinationOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, 100685140);
			DroneDestinationOptionEntry.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, 100685141);
			DroneDestinationOptionEntry.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DroneDestinationOptionEntry_DroneDestinationOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, 100685142);
			DroneDestinationOptionEntry.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DroneDestinationOptionEntry_DroneDestinationOptionEntry_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr, 100685143);
		}

		// Token: 0x170037FD RID: 14333
		// (get) Token: 0x0600B248 RID: 45640 RVA: 0x0031F220 File Offset: 0x0031D420
		public unsafe virtual Sprite Icon
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226666, XrefRangeEnd = 226670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDestinationOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_Icon_Private_Virtual_Final_New_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
		}

		// Token: 0x170037FE RID: 14334
		// (get) Token: 0x0600B249 RID: 45641 RVA: 0x0031F260 File Offset: 0x0031D460
		public unsafe virtual LocalizedString DisplayName
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226670, XrefRangeEnd = 226674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDestinationOptionEntry.NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
		}

		// Token: 0x170037FF RID: 14335
		// (get) Token: 0x0600B24A RID: 45642 RVA: 0x0031F2A0 File Offset: 0x0031D4A0
		public unsafe DroneTaskSinkType Type
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 226677, RefRangeEnd = 226681, XrefRangeStart = 226674, XrefRangeEnd = 226677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDestinationOptionEntry.NativeMethodInfoPtr_get_Type_Public_get_DroneTaskSinkType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17003800 RID: 14336
		// (get) Token: 0x0600B24B RID: 45643 RVA: 0x0031F2DC File Offset: 0x0031D4DC
		public unsafe virtual int SortIndex
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226681, XrefRangeEnd = 226685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDestinationOptionEntry.NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600B24C RID: 45644 RVA: 0x0031F318 File Offset: 0x0031D518
		[CallerCount(121)]
		[CachedScanResults(RefRangeStart = 83, RefRangeEnd = 204, XrefRangeStart = 83, XrefRangeEnd = 204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneDestinationOptionEntry(IDroneUIProgramDefinition<DroneTaskSinkType> definition, DroneTaskSink sinkProgram) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneDestinationOptionEntry>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(definition);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sinkProgram);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDestinationOptionEntry.NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSink_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B24D RID: 45645 RVA: 0x0031F378 File Offset: 0x0031D578
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226685, XrefRangeEnd = 226686, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool Equals(DroneDestinationOptionEntry other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDestinationOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DroneDestinationOptionEntry_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B24E RID: 45646 RVA: 0x0031F3C8 File Offset: 0x0031D5C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226686, XrefRangeEnd = 226694, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Il2CppSystem.Object obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneDestinationOptionEntry.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B24F RID: 45647 RVA: 0x0031F420 File Offset: 0x0031D620
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 226694, XrefRangeEnd = 226703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DroneDestinationOptionEntry.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B250 RID: 45648 RVA: 0x0031F468 File Offset: 0x0031D668
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 127996, RefRangeEnd = 128001, XrefRangeStart = 127996, XrefRangeEnd = 128001, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(DroneDestinationOptionEntry left, DroneDestinationOptionEntry right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDestinationOptionEntry.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DroneDestinationOptionEntry_DroneDestinationOptionEntry_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B251 RID: 45649 RVA: 0x0031F4BC File Offset: 0x0031D6BC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 128002, RefRangeEnd = 128011, XrefRangeStart = 128002, XrefRangeEnd = 128011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(DroneDestinationOptionEntry left, DroneDestinationOptionEntry right)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(left);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(right);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneDestinationOptionEntry.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DroneDestinationOptionEntry_DroneDestinationOptionEntry_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600B252 RID: 45650 RVA: 0x0005F589 File Offset: 0x0005D789
		public DroneDestinationOptionEntry(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170037FB RID: 14331
		// (get) Token: 0x0600B253 RID: 45651 RVA: 0x0031F510 File Offset: 0x0031D710
		// (set) Token: 0x0600B254 RID: 45652 RVA: 0x0005F592 File Offset: 0x0005D792
		public unsafe IDroneUIProgramDefinition<DroneTaskSinkType> Definition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDestinationOptionEntry.NativeFieldInfoPtr_Definition);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDroneUIProgramDefinition<DroneTaskSinkType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDestinationOptionEntry.NativeFieldInfoPtr_Definition), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170037FC RID: 14332
		// (get) Token: 0x0600B255 RID: 45653 RVA: 0x0031F540 File Offset: 0x0031D740
		// (set) Token: 0x0600B256 RID: 45654 RVA: 0x0005F5B1 File Offset: 0x0005D7B1
		public unsafe DroneTaskSink SinkProgram
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDestinationOptionEntry.NativeFieldInfoPtr_SinkProgram);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskSink>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneDestinationOptionEntry.NativeFieldInfoPtr_SinkProgram), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040074AD RID: 29869
		private static readonly IntPtr NativeFieldInfoPtr_Definition;

		// Token: 0x040074AE RID: 29870
		private static readonly IntPtr NativeFieldInfoPtr_SinkProgram;

		// Token: 0x040074AF RID: 29871
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_Icon_Private_Virtual_Final_New_get_Sprite_0;

		// Token: 0x040074B0 RID: 29872
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_UI_Framework_Data_IUIDisplayData_get_DisplayName_Private_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x040074B1 RID: 29873
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_DroneTaskSinkType_0;

		// Token: 0x040074B2 RID: 29874
		private static readonly IntPtr NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040074B3 RID: 29875
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IDroneUIProgramDefinition_1_DroneTaskSinkType_DroneTaskSink_0;

		// Token: 0x040074B4 RID: 29876
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_DroneDestinationOptionEntry_0;

		// Token: 0x040074B5 RID: 29877
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x040074B6 RID: 29878
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x040074B7 RID: 29879
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_DroneDestinationOptionEntry_DroneDestinationOptionEntry_0;

		// Token: 0x040074B8 RID: 29880
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_DroneDestinationOptionEntry_DroneDestinationOptionEntry_0;
	}
}
