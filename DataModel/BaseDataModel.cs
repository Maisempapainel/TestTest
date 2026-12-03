using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.DataModel
{
	// Token: 0x02000D06 RID: 3334
	public class BaseDataModel<T> : Object where T : BaseDataModel<T>
	{
		// Token: 0x0601129A RID: 70298 RVA: 0x0045607C File Offset: 0x0045427C
		// Note: this type is marked as 'beforefieldinit'.
		static BaseDataModel()
		{
			Il2CppClassPointerStore<BaseDataModel<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.DataModel", "BaseDataModel`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			})).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseDataModel<T>>.NativeClassPtr);
			BaseDataModel<T>.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseDataModel<T>>.NativeClassPtr, "id");
			BaseDataModel<T>.NativeFieldInfoPtr_participants = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseDataModel<T>>.NativeClassPtr, "participants");
			BaseDataModel<T>.NativeMethodInfoPtr_RegisterParticipant_Public_Void_IParticipant_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseDataModel<T>>.NativeClassPtr, 100696858);
			BaseDataModel<T>.NativeMethodInfoPtr_UnregisterParticipant_Public_Void_IParticipant_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseDataModel<T>>.NativeClassPtr, 100696859);
			BaseDataModel<T>.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseDataModel<T>>.NativeClassPtr, 100696860);
			BaseDataModel<T>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseDataModel<T>>.NativeClassPtr, 100696861);
		}

		// Token: 0x0601129B RID: 70299 RVA: 0x00456160 File Offset: 0x00454360
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342933, RefRangeEnd = 342935, XrefRangeStart = 342929, XrefRangeEnd = 342933, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterParticipant(BaseDataModel<T>.IParticipant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseDataModel<T>.NativeMethodInfoPtr_RegisterParticipant_Public_Void_IParticipant_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601129C RID: 70300 RVA: 0x004561A4 File Offset: 0x004543A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342937, RefRangeEnd = 342939, XrefRangeStart = 342935, XrefRangeEnd = 342937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterParticipant(BaseDataModel<T>.IParticipant participant)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(participant);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseDataModel<T>.NativeMethodInfoPtr_UnregisterParticipant_Public_Void_IParticipant_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601129D RID: 70301 RVA: 0x004561E8 File Offset: 0x004543E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 342951, RefRangeEnd = 342953, XrefRangeStart = 342939, XrefRangeEnd = 342951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void NotifyParticipants()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseDataModel<T>.NativeMethodInfoPtr_NotifyParticipants_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601129E RID: 70302 RVA: 0x0045621C File Offset: 0x0045441C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 342969, RefRangeEnd = 342972, XrefRangeStart = 342953, XrefRangeEnd = 342969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseDataModel() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseDataModel<T>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseDataModel<T>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0601129F RID: 70303 RVA: 0x000937E7 File Offset: 0x000919E7
		public BaseDataModel(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170058FC RID: 22780
		// (get) Token: 0x060112A0 RID: 70304 RVA: 0x00456258 File Offset: 0x00454458
		// (set) Token: 0x060112A1 RID: 70305 RVA: 0x000937F0 File Offset: 0x000919F0
		public unsafe string id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseDataModel<T>.NativeFieldInfoPtr_id);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseDataModel<T>.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170058FD RID: 22781
		// (get) Token: 0x060112A2 RID: 70306 RVA: 0x00456280 File Offset: 0x00454480
		// (set) Token: 0x060112A3 RID: 70307 RVA: 0x0009380F File Offset: 0x00091A0F
		public unsafe List<BaseDataModel<T>.IParticipant> participants
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseDataModel<T>.NativeFieldInfoPtr_participants);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BaseDataModel<T>.IParticipant>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseDataModel<T>.NativeFieldInfoPtr_participants), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400B21A RID: 45594
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x0400B21B RID: 45595
		private static readonly IntPtr NativeFieldInfoPtr_participants;

		// Token: 0x0400B21C RID: 45596
		private static readonly IntPtr NativeMethodInfoPtr_RegisterParticipant_Public_Void_IParticipant_T_0;

		// Token: 0x0400B21D RID: 45597
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterParticipant_Public_Void_IParticipant_T_0;

		// Token: 0x0400B21E RID: 45598
		private static readonly IntPtr NativeMethodInfoPtr_NotifyParticipants_Public_Void_0;

		// Token: 0x0400B21F RID: 45599
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0200184F RID: 6223
		public class IParticipant : Il2CppObjectBase
		{
			// Token: 0x06019A46 RID: 105030 RVA: 0x005F7A10 File Offset: 0x005F5C10
			// Note: this type is marked as 'beforefieldinit'.
			static IParticipant()
			{
				Il2CppClassPointerStore<BaseDataModel<T>.IParticipant>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BaseDataModel<T>>.NativeClassPtr, "IParticipant"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[]
				{
					Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
				})).TypeHandle.value);
				BaseDataModel<T>.IParticipant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseDataModel<T>.IParticipant>.NativeClassPtr, 100696862);
			}

			// Token: 0x06019A47 RID: 105031 RVA: 0x005F7A80 File Offset: 0x005F5C80
			[CallerCount(0)]
			public unsafe virtual void SetModel(T model)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				IntPtr* ptr2 = ptr;
				T ptr4;
				if (!typeof(T).IsValueType)
				{
					T t = model;
					if (!(t is string))
					{
						ref T ptr3 = ptr4 = IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase);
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
						ptr4 = IL2CPP.ManagedStringToIl2Cpp(t as string);
					}
				}
				else
				{
					ptr4 = ref model;
				}
				*ptr2 = ref ptr4;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseDataModel<T>.IParticipant.NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_T_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019A48 RID: 105032 RVA: 0x000D6330 File Offset: 0x000D4530
			public IParticipant(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x04010904 RID: 67844
			private static readonly IntPtr NativeMethodInfoPtr_SetModel_Public_Abstract_Virtual_New_Void_T_0;
		}
	}
}
