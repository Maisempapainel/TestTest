using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.UI.Drone.Data
{
	// Token: 0x020008A6 RID: 2214
	public class DroneUIProgramDefinitionSetBase<TEnumType> : ListAsset<DroneUIProgramDefinition<TEnumType>> where TEnumType : Enum
	{
		// Token: 0x0600B3A4 RID: 45988 RVA: 0x00324980 File Offset: 0x00322B80
		// Note: this type is marked as 'beforefieldinit'.
		static DroneUIProgramDefinitionSetBase()
		{
			Il2CppClassPointerStore<DroneUIProgramDefinitionSetBase<TEnumType>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.UI.Drone.Data", "DroneUIProgramDefinitionSetBase`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnumType>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneUIProgramDefinitionSetBase<TEnumType>>.NativeClassPtr);
			DroneUIProgramDefinitionSetBase<TEnumType>.NativeMethodInfoPtr_FindDefinition_Public_DroneUIProgramDefinition_1_TEnumType_TEnumType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinitionSetBase<TEnumType>>.NativeClassPtr, 100685353);
			DroneUIProgramDefinitionSetBase<TEnumType>.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinitionSetBase<TEnumType>>.NativeClassPtr, 100685354);
			DroneUIProgramDefinitionSetBase<TEnumType>.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinitionSetBase<TEnumType>>.NativeClassPtr, 100685355);
			DroneUIProgramDefinitionSetBase<TEnumType>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneUIProgramDefinitionSetBase<TEnumType>>.NativeClassPtr, 100685356);
		}

		// Token: 0x0600B3A5 RID: 45989 RVA: 0x00324A3C File Offset: 0x00322C3C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 228298, RefRangeEnd = 228302, XrefRangeStart = 228292, XrefRangeEnd = 228298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneUIProgramDefinition<TEnumType> FindDefinition(TEnumType value)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinitionSetBase<TEnumType>.NativeMethodInfoPtr_FindDefinition_Public_DroneUIProgramDefinition_1_TEnumType_TEnumType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DroneUIProgramDefinition<TEnumType>>(intPtr3) : null;
		}

		// Token: 0x0600B3A6 RID: 45990 RVA: 0x00324AD8 File Offset: 0x00322CD8
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinitionSetBase<TEnumType>.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B3A7 RID: 45991 RVA: 0x00324B0C File Offset: 0x00322D0C
		[CallerCount(19222)]
		[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinitionSetBase<TEnumType>.NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B3A8 RID: 45992 RVA: 0x00324B40 File Offset: 0x00322D40
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 228317, RefRangeEnd = 228320, XrefRangeStart = 228302, XrefRangeEnd = 228317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneUIProgramDefinitionSetBase() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneUIProgramDefinitionSetBase<TEnumType>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneUIProgramDefinitionSetBase<TEnumType>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B3A9 RID: 45993 RVA: 0x0005FE03 File Offset: 0x0005E003
		public DroneUIProgramDefinitionSetBase(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x040075A8 RID: 30120
		private static readonly IntPtr NativeMethodInfoPtr_FindDefinition_Public_DroneUIProgramDefinition_1_TEnumType_TEnumType_0;

		// Token: 0x040075A9 RID: 30121
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnBeforeSerialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x040075AA RID: 30122
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_ISerializationCallbackReceiver_OnAfterDeserialize_Private_Virtual_Final_New_Void_0;

		// Token: 0x040075AB RID: 30123
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
