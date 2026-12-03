using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008A5 RID: 2213
	[Serializable]
	public class DroneUIProgramDefinition<TEnumType> : Il2CppSystem.Object where TEnumType : Enum
	{
		// Token: 0x0600B390 RID: 45968 RVA: 0x00324380 File Offset: 0x00322580
		// Note: this type is marked as 'beforefieldinit'.
		static DroneUIProgramDefinition()
		{
			Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneUIProgramDefinition`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnumType>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr);
			DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, "_type");
			DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__displayName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, "_displayName");
			DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__icon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, "_icon");
			DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__sortIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, "_sortIndex");
			DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685343);
			DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_set_Icon_Public_set_Void_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685344);
			DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685345);
			DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_set_DisplayName_Public_set_Void_LocalizedString_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685346);
			DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_New_get_TEnumType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685347);
			DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_set_Type_Public_set_Void_TEnumType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685348);
			DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685349);
			DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_set_SortIndex_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685350);
			DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685351);
			DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr__ctor_Public_Void_TEnumType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr, 100685352);
		}

		// Token: 0x17003864 RID: 14436
		// (get) Token: 0x0600B391 RID: 45969 RVA: 0x00324504 File Offset: 0x00322704
		// (set) Token: 0x0600B392 RID: 45970 RVA: 0x00324544 File Offset: 0x00322744
		public unsafe virtual Sprite Icon
		{
			[CallerCount(731)]
			[CachedScanResults(RefRangeStart = 276, RefRangeEnd = 1007, XrefRangeStart = 276, XrefRangeEnd = 1007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 47699, RefRangeEnd = 47708, XrefRangeStart = 47699, XrefRangeEnd = 47708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_set_Icon_Public_set_Void_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17003865 RID: 14437
		// (get) Token: 0x0600B393 RID: 45971 RVA: 0x00324588 File Offset: 0x00322788
		// (set) Token: 0x0600B394 RID: 45972 RVA: 0x003245C8 File Offset: 0x003227C8
		public unsafe virtual LocalizedString DisplayName
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr3) : null;
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 112187, RefRangeEnd = 112198, XrefRangeStart = 112187, XrefRangeEnd = 112198, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_set_DisplayName_Public_set_Void_LocalizedString_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17003866 RID: 14438
		// (get) Token: 0x0600B395 RID: 45973 RVA: 0x0032460C File Offset: 0x0032280C
		// (set) Token: 0x0600B396 RID: 45974 RVA: 0x00324648 File Offset: 0x00322848
		public unsafe virtual TEnumType Type
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 1045, RefRangeEnd = 1058, XrefRangeStart = 1045, XrefRangeEnd = 1058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_get_Type_Public_Virtual_Final_New_get_TEnumType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<TEnumType>(intPtr, false, true);
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 80669, RefRangeEnd = 80677, XrefRangeStart = 80669, XrefRangeEnd = 80677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				TEnumType ptr4;
				if (!typeof(TEnumType).IsValueType)
				{
					TEnumType tenumType = value;
					if (!(tenumType is string))
					{
						ref TEnumType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tenumType as Il2CppObjectBase);
						if (ref ptr3 != null)
						{
							ptr4 = ref ptr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
							{
								ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
							}
						}
					}
					else
					{
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(tenumType as string);
					}
				}
				else
				{
					ptr4 = ref value;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_set_Type_Public_set_Void_TEnumType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17003867 RID: 14439
		// (get) Token: 0x0600B397 RID: 45975 RVA: 0x003246D8 File Offset: 0x003228D8
		// (set) Token: 0x0600B398 RID: 45976 RVA: 0x00324714 File Offset: 0x00322914
		public unsafe virtual int SortIndex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29212, RefRangeEnd = 29213, XrefRangeStart = 29212, XrefRangeEnd = 29213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 99420, RefRangeEnd = 99426, XrefRangeStart = 99420, XrefRangeEnd = 99426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr_set_SortIndex_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B399 RID: 45977 RVA: 0x00324754 File Offset: 0x00322954
		[CallerCount(3616)]
		[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneUIProgramDefinition() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B39A RID: 45978 RVA: 0x00324790 File Offset: 0x00322990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 228284, XrefRangeEnd = 228292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneUIProgramDefinition(TEnumType type) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneUIProgramDefinition<TEnumType>>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			IntPtr* ptr2 = ptr;
			TEnumType ptr4;
			if (!typeof(TEnumType).IsValueType)
			{
				TEnumType tenumType = type;
				if (!(tenumType is string))
				{
					ref TEnumType ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(tenumType as Il2CppObjectBase);
					if (ref ptr3 != null)
					{
						ptr4 = ref ptr3;
						if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(ref ptr3)))
						{
							ptr4 = IL2CPP.il2cpp_object_unbox(ref ptr3);
						}
					}
				}
				else
				{
					ptr4 = IL2CPP.ManagedStringToIl2Cpp(tenumType as string);
				}
			}
			else
			{
				ptr4 = ref type;
			}
			*ptr2 = ref ptr4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinition<TEnumType>.NativeMethodInfoPtr__ctor_Public_Void_TEnumType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B39B RID: 45979 RVA: 0x0005FDA1 File Offset: 0x0005DFA1
		public DroneUIProgramDefinition(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17003860 RID: 14432
		// (get) Token: 0x0600B39C RID: 45980 RVA: 0x00324828 File Offset: 0x00322A28
		// (set) Token: 0x0600B39D RID: 45981 RVA: 0x00324850 File Offset: 0x00322A50
		public unsafe TEnumType _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__type);
				return IL2CPP.PointerToValueGeneric<TEnumType>(intPtr, true, false);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__type);
				Type typeFromHandle = typeof(TEnumType);
				if (!typeFromHandle.IsValueType)
				{
					if (!string.Equals(typeFromHandle.FullName, "System.String"))
					{
						IntPtr intPtr4;
						IntPtr intPtr3 = intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase);
						if (intPtr3 != 0)
						{
							intPtr4 = intPtr3;
							if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
							{
								IntPtr intPtr5 = intPtr3;
								cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
								return;
							}
						}
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
					}
					else
					{
						IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
					}
				}
				else
				{
					*intPtr2 = value;
				}
			}
		}

		// Token: 0x17003861 RID: 14433
		// (get) Token: 0x0600B39E RID: 45982 RVA: 0x003248F8 File Offset: 0x00322AF8
		// (set) Token: 0x0600B39F RID: 45983 RVA: 0x0005FDAA File Offset: 0x0005DFAA
		public unsafe LocalizedString _displayName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__displayName);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LocalizedString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__displayName), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003862 RID: 14434
		// (get) Token: 0x0600B3A0 RID: 45984 RVA: 0x00324928 File Offset: 0x00322B28
		// (set) Token: 0x0600B3A1 RID: 45985 RVA: 0x0005FDC9 File Offset: 0x0005DFC9
		public unsafe Sprite _icon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__icon);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__icon), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17003863 RID: 14435
		// (get) Token: 0x0600B3A2 RID: 45986 RVA: 0x00324958 File Offset: 0x00322B58
		// (set) Token: 0x0600B3A3 RID: 45987 RVA: 0x0005FDE8 File Offset: 0x0005DFE8
		public unsafe int _sortIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__sortIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneUIProgramDefinition<TEnumType>.NativeFieldInfoPtr__sortIndex)) = value;
			}
		}

		// Token: 0x0400759A RID: 30106
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x0400759B RID: 30107
		private static readonly IntPtr NativeFieldInfoPtr__displayName;

		// Token: 0x0400759C RID: 30108
		private static readonly IntPtr NativeFieldInfoPtr__icon;

		// Token: 0x0400759D RID: 30109
		private static readonly IntPtr NativeFieldInfoPtr__sortIndex;

		// Token: 0x0400759E RID: 30110
		private static readonly IntPtr NativeMethodInfoPtr_get_Icon_Public_Virtual_Final_New_get_Sprite_0;

		// Token: 0x0400759F RID: 30111
		private static readonly IntPtr NativeMethodInfoPtr_set_Icon_Public_set_Void_Sprite_0;

		// Token: 0x040075A0 RID: 30112
		private static readonly IntPtr NativeMethodInfoPtr_get_DisplayName_Public_Virtual_Final_New_get_LocalizedString_0;

		// Token: 0x040075A1 RID: 30113
		private static readonly IntPtr NativeMethodInfoPtr_set_DisplayName_Public_set_Void_LocalizedString_0;

		// Token: 0x040075A2 RID: 30114
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_Virtual_Final_New_get_TEnumType_0;

		// Token: 0x040075A3 RID: 30115
		private static readonly IntPtr NativeMethodInfoPtr_set_Type_Public_set_Void_TEnumType_0;

		// Token: 0x040075A4 RID: 30116
		private static readonly IntPtr NativeMethodInfoPtr_get_SortIndex_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x040075A5 RID: 30117
		private static readonly IntPtr NativeMethodInfoPtr_set_SortIndex_Public_set_Void_Int32_0;

		// Token: 0x040075A6 RID: 30118
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040075A7 RID: 30119
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TEnumType_0;
	}
}
