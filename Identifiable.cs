using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.DataModel;
using Il2CppMonomiPark.SlimeRancher.Player;
using Il2CppMonomiPark.SlimeRancher.Regions;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2Cpp
{
	// Token: 0x02000095 RID: 149
	public class Identifiable : RegisteredActorBehaviour
	{
		// Token: 0x06000DF9 RID: 3577 RVA: 0x0010A248 File Offset: 0x00108448
		// Note: this type is marked as 'beforefieldinit'.
		static Identifiable()
		{
			Il2CppClassPointerStore<Identifiable>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "", "Identifiable");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Identifiable>.NativeClassPtr);
			Identifiable.NativeFieldInfoPtr_identifiableTypeComparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, "identifiableTypeComparer");
			Identifiable.NativeFieldInfoPtr_identType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, "identType");
			Identifiable.NativeFieldInfoPtr_identifiableRegistry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, "identifiableRegistry");
			Identifiable.NativeFieldInfoPtr__isPhysicsInitialized_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, "<isPhysicsInitialized>k__BackingField");
			Identifiable.NativeFieldInfoPtr_Edible = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, "Edible");
			Identifiable.NativeFieldInfoPtr_NotifyOnDestroy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, "NotifyOnDestroy");
			Identifiable.NativeMethodInfoPtr_get_AmmoMetadata_Public_Virtual_New_get_AmmoMetadata_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664879);
			Identifiable.NativeMethodInfoPtr_get_isPhysicsInitialized_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664880);
			Identifiable.NativeMethodInfoPtr_set_isPhysicsInitialized_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664881);
			Identifiable.NativeMethodInfoPtr_SetPhysicsInitialized_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664882);
			Identifiable.NativeMethodInfoPtr_Awake_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664883);
			Identifiable.NativeMethodInfoPtr_OnEnable_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664884);
			Identifiable.NativeMethodInfoPtr_OnDisable_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664885);
			Identifiable.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664886);
			Identifiable.NativeMethodInfoPtr_add_NotifyOnDestroy_Public_add_Void_OnDestroyListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664887);
			Identifiable.NativeMethodInfoPtr_remove_NotifyOnDestroy_Public_rem_Void_OnDestroyListener_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664888);
			Identifiable.NativeMethodInfoPtr_GetDirector_Protected_Static_CellDirector_Region_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664889);
			Identifiable.NativeMethodInfoPtr_TryGetIdentifiable_Public_Static_Boolean_GameObject_byref_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664890);
			Identifiable.NativeMethodInfoPtr_GetActorId_Public_Static_ActorId_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664891);
			Identifiable.NativeMethodInfoPtr_GetActorId_Public_Abstract_Virtual_New_ActorId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664892);
			Identifiable.NativeMethodInfoPtr_IsEdible_Public_Static_Boolean_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664893);
			Identifiable.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, 100664894);
		}

		// Token: 0x170004AF RID: 1199
		// (get) Token: 0x06000DFA RID: 3578 RVA: 0x0010A430 File Offset: 0x00108630
		public unsafe virtual AmmoSlot.AmmoMetadata AmmoMetadata
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47366, XrefRangeEnd = 47367, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr;
				IntPtr pointer = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Identifiable.NativeMethodInfoPtr_get_AmmoMetadata_Public_Virtual_New_get_AmmoMetadata_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr);
				Il2CppException.RaiseExceptionIfNecessary(intPtr);
				return new AmmoSlot.AmmoMetadata(pointer);
			}
		}

		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x06000DFB RID: 3579 RVA: 0x0010A474 File Offset: 0x00108674
		// (set) Token: 0x06000DFC RID: 3580 RVA: 0x0010A4B0 File Offset: 0x001086B0
		public unsafe bool isPhysicsInitialized
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.NativeMethodInfoPtr_get_isPhysicsInitialized_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.NativeMethodInfoPtr_set_isPhysicsInitialized_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0010A4F0 File Offset: 0x001086F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47367, XrefRangeEnd = 47372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator SetPhysicsInitialized()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.NativeMethodInfoPtr_SetPhysicsInitialized_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0010A530 File Offset: 0x00108730
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 47393, RefRangeEnd = 47396, XrefRangeStart = 47372, XrefRangeEnd = 47393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Identifiable.NativeMethodInfoPtr_Awake_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0010A56C File Offset: 0x0010876C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 47403, RefRangeEnd = 47405, XrefRangeStart = 47396, XrefRangeEnd = 47403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Identifiable.NativeMethodInfoPtr_OnEnable_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0010A5A8 File Offset: 0x001087A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 47406, RefRangeEnd = 47407, XrefRangeStart = 47405, XrefRangeEnd = 47406, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Identifiable.NativeMethodInfoPtr_OnDisable_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0010A5E4 File Offset: 0x001087E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 47426, RefRangeEnd = 47428, XrefRangeStart = 47407, XrefRangeEnd = 47426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Identifiable.NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0010A620 File Offset: 0x00108820
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 47432, RefRangeEnd = 47433, XrefRangeStart = 47428, XrefRangeEnd = 47432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_NotifyOnDestroy(Identifiable.OnDestroyListener value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.NativeMethodInfoPtr_add_NotifyOnDestroy_Public_add_Void_OnDestroyListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0010A664 File Offset: 0x00108864
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 47437, RefRangeEnd = 47438, XrefRangeStart = 47433, XrefRangeEnd = 47437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_NotifyOnDestroy(Identifiable.OnDestroyListener value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.NativeMethodInfoPtr_remove_NotifyOnDestroy_Public_rem_Void_OnDestroyListener_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0010A6A8 File Offset: 0x001088A8
		[CallerCount(0)]
		public unsafe static CellDirector GetDirector(Region region)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(region);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.NativeMethodInfoPtr_GetDirector_Protected_Static_CellDirector_Region_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CellDirector>(intPtr3) : null;
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0010A6EC File Offset: 0x001088EC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 47467, RefRangeEnd = 47480, XrefRangeStart = 47438, XrefRangeEnd = 47467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetIdentifiable(GameObject gameObject, out Identifiable identifiable)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(Identifiable.NativeMethodInfoPtr_TryGetIdentifiable_Public_Static_Boolean_GameObject_byref_Identifiable_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			identifiable = ((intPtr4 == 0) ? null : new Identifiable(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0010A750 File Offset: 0x00108950
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 47490, RefRangeEnd = 47495, XrefRangeStart = 47480, XrefRangeEnd = 47490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ActorId GetActorId(GameObject gameObject)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.NativeMethodInfoPtr_GetActorId_Public_Static_ActorId_GameObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0010A794 File Offset: 0x00108994
		[CallerCount(0)]
		public unsafe virtual ActorId GetActorId()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Identifiable.NativeMethodInfoPtr_GetActorId_Public_Abstract_Virtual_New_ActorId_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0010A7DC File Offset: 0x001089DC
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 47505, RefRangeEnd = 47511, XrefRangeStart = 47495, XrefRangeEnd = 47505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsEdible(GameObject gameObject)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(gameObject);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.NativeMethodInfoPtr_IsEdible_Public_Static_Boolean_GameObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0010A820 File Offset: 0x00108A20
		[CallerCount(125)]
		[CachedScanResults(RefRangeStart = 40248, RefRangeEnd = 40373, XrefRangeStart = 40248, XrefRangeEnd = 40373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Identifiable() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Identifiable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x00009465 File Offset: 0x00007665
		public Identifiable(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x0010A85C File Offset: 0x00108A5C
		// (set) Token: 0x06000E0C RID: 3596 RVA: 0x0000946E File Offset: 0x0000766E
		public unsafe static Identifiable.IdentifiableTypeComparer identifiableTypeComparer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Identifiable.NativeFieldInfoPtr_identifiableTypeComparer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Identifiable.IdentifiableTypeComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Identifiable.NativeFieldInfoPtr_identifiableTypeComparer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x0010A884 File Offset: 0x00108A84
		// (set) Token: 0x06000E0E RID: 3598 RVA: 0x00009480 File Offset: 0x00007680
		public unsafe IdentifiableType identType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable.NativeFieldInfoPtr_identType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable.NativeFieldInfoPtr_identType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AB RID: 1195
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x0010A8B4 File Offset: 0x00108AB4
		// (set) Token: 0x06000E10 RID: 3600 RVA: 0x0000949F File Offset: 0x0000769F
		public unsafe static Dictionary<GameObject, Identifiable> identifiableRegistry
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Identifiable.NativeFieldInfoPtr_identifiableRegistry, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<GameObject, Identifiable>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Identifiable.NativeFieldInfoPtr_identifiableRegistry, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004AC RID: 1196
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x0010A8DC File Offset: 0x00108ADC
		// (set) Token: 0x06000E12 RID: 3602 RVA: 0x000094B1 File Offset: 0x000076B1
		public unsafe bool _isPhysicsInitialized_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable.NativeFieldInfoPtr__isPhysicsInitialized_k__BackingField);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable.NativeFieldInfoPtr__isPhysicsInitialized_k__BackingField)) = value;
			}
		}

		// Token: 0x170004AD RID: 1197
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x0010A904 File Offset: 0x00108B04
		// (set) Token: 0x06000E14 RID: 3604 RVA: 0x000094CC File Offset: 0x000076CC
		public unsafe bool Edible
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable.NativeFieldInfoPtr_Edible);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable.NativeFieldInfoPtr_Edible)) = value;
			}
		}

		// Token: 0x170004AE RID: 1198
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x0010A92C File Offset: 0x00108B2C
		// (set) Token: 0x06000E16 RID: 3606 RVA: 0x000094E7 File Offset: 0x000076E7
		public unsafe Identifiable.OnDestroyListener NotifyOnDestroy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable.NativeFieldInfoPtr_NotifyOnDestroy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Identifiable.OnDestroyListener>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable.NativeFieldInfoPtr_NotifyOnDestroy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040008CB RID: 2251
		private static readonly IntPtr NativeFieldInfoPtr_identifiableTypeComparer;

		// Token: 0x040008CC RID: 2252
		private static readonly IntPtr NativeFieldInfoPtr_identType;

		// Token: 0x040008CD RID: 2253
		private static readonly IntPtr NativeFieldInfoPtr_identifiableRegistry;

		// Token: 0x040008CE RID: 2254
		private static readonly IntPtr NativeFieldInfoPtr__isPhysicsInitialized_k__BackingField;

		// Token: 0x040008CF RID: 2255
		private static readonly IntPtr NativeFieldInfoPtr_Edible;

		// Token: 0x040008D0 RID: 2256
		private static readonly IntPtr NativeFieldInfoPtr_NotifyOnDestroy;

		// Token: 0x040008D1 RID: 2257
		private static readonly IntPtr NativeMethodInfoPtr_get_AmmoMetadata_Public_Virtual_New_get_AmmoMetadata_0;

		// Token: 0x040008D2 RID: 2258
		private static readonly IntPtr NativeMethodInfoPtr_get_isPhysicsInitialized_Public_get_Boolean_0;

		// Token: 0x040008D3 RID: 2259
		private static readonly IntPtr NativeMethodInfoPtr_set_isPhysicsInitialized_Private_set_Void_Boolean_0;

		// Token: 0x040008D4 RID: 2260
		private static readonly IntPtr NativeMethodInfoPtr_SetPhysicsInitialized_Private_IEnumerator_0;

		// Token: 0x040008D5 RID: 2261
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Public_Virtual_New_Void_0;

		// Token: 0x040008D6 RID: 2262
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Public_Virtual_Void_0;

		// Token: 0x040008D7 RID: 2263
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Public_Virtual_Void_0;

		// Token: 0x040008D8 RID: 2264
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Public_Virtual_Void_0;

		// Token: 0x040008D9 RID: 2265
		private static readonly IntPtr NativeMethodInfoPtr_add_NotifyOnDestroy_Public_add_Void_OnDestroyListener_0;

		// Token: 0x040008DA RID: 2266
		private static readonly IntPtr NativeMethodInfoPtr_remove_NotifyOnDestroy_Public_rem_Void_OnDestroyListener_0;

		// Token: 0x040008DB RID: 2267
		private static readonly IntPtr NativeMethodInfoPtr_GetDirector_Protected_Static_CellDirector_Region_0;

		// Token: 0x040008DC RID: 2268
		private static readonly IntPtr NativeMethodInfoPtr_TryGetIdentifiable_Public_Static_Boolean_GameObject_byref_Identifiable_0;

		// Token: 0x040008DD RID: 2269
		private static readonly IntPtr NativeMethodInfoPtr_GetActorId_Public_Static_ActorId_GameObject_0;

		// Token: 0x040008DE RID: 2270
		private static readonly IntPtr NativeMethodInfoPtr_GetActorId_Public_Abstract_Virtual_New_ActorId_0;

		// Token: 0x040008DF RID: 2271
		private static readonly IntPtr NativeMethodInfoPtr_IsEdible_Public_Static_Boolean_GameObject_0;

		// Token: 0x040008E0 RID: 2272
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02000F56 RID: 3926
		public class IdentifiableTypeComparer : Il2CppSystem.Object
		{
			// Token: 0x0601402C RID: 81964 RVA: 0x004E4EBC File Offset: 0x004E30BC
			// Note: this type is marked as 'beforefieldinit'.
			static IdentifiableTypeComparer()
			{
				Il2CppClassPointerStore<Identifiable.IdentifiableTypeComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, "IdentifiableTypeComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Identifiable.IdentifiableTypeComparer>.NativeClassPtr);
				Identifiable.IdentifiableTypeComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_IdentifiableType_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable.IdentifiableTypeComparer>.NativeClassPtr, 100664896);
				Identifiable.IdentifiableTypeComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable.IdentifiableTypeComparer>.NativeClassPtr, 100664897);
				Identifiable.IdentifiableTypeComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable.IdentifiableTypeComparer>.NativeClassPtr, 100664898);
			}

			// Token: 0x0601402D RID: 81965 RVA: 0x004E4F24 File Offset: 0x004E3124
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47055, XrefRangeEnd = 47059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool Equals(IdentifiableType id1, IdentifiableType id2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(id1);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(id2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.IdentifiableTypeComparer.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_IdentifiableType_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601402E RID: 81966 RVA: 0x004E4F84 File Offset: 0x004E3184
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47059, XrefRangeEnd = 47067, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual int GetHashCode(IdentifiableType id)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.IdentifiableTypeComparer.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0601402F RID: 81967 RVA: 0x004E4FD4 File Offset: 0x004E31D4
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IdentifiableTypeComparer() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Identifiable.IdentifiableTypeComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.IdentifiableTypeComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014030 RID: 81968 RVA: 0x000AC4C1 File Offset: 0x000AA6C1
			public IdentifiableTypeComparer(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x0400CEC9 RID: 52937
			private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_IdentifiableType_IdentifiableType_0;

			// Token: 0x0400CECA RID: 52938
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Final_New_Int32_IdentifiableType_0;

			// Token: 0x0400CECB RID: 52939
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000F57 RID: 3927
		public sealed class OnDestroyListener : MulticastDelegate
		{
			// Token: 0x06014031 RID: 81969 RVA: 0x004E5010 File Offset: 0x004E3210
			// Note: this type is marked as 'beforefieldinit'.
			static OnDestroyListener()
			{
				Il2CppClassPointerStore<Identifiable.OnDestroyListener>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, "OnDestroyListener");
				Identifiable.OnDestroyListener.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable.OnDestroyListener>.NativeClassPtr, 100664899);
				Identifiable.OnDestroyListener.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Identifiable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable.OnDestroyListener>.NativeClassPtr, 100664900);
				Identifiable.OnDestroyListener.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Identifiable_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable.OnDestroyListener>.NativeClassPtr, 100664901);
				Identifiable.OnDestroyListener.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable.OnDestroyListener>.NativeClassPtr, 100664902);
			}

			// Token: 0x06014032 RID: 81970 RVA: 0x004E5084 File Offset: 0x004E3284
			[CallerCount(280)]
			[CachedScanResults(RefRangeStart = 47076, RefRangeEnd = 47356, XrefRangeStart = 47067, XrefRangeEnd = 47076, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnDestroyListener(Il2CppSystem.Object @object, IntPtr method) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Identifiable.OnDestroyListener>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.OnDestroyListener.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014033 RID: 81971 RVA: 0x004E50E0 File Offset: 0x004E32E0
			[CallerCount(0)]
			public unsafe void Invoke(Identifiable obj)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.OnDestroyListener.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Identifiable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014034 RID: 81972 RVA: 0x004E5124 File Offset: 0x004E3324
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 7969, RefRangeEnd = 7976, XrefRangeStart = 7969, XrefRangeEnd = 7976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(Identifiable obj, AsyncCallback callback, Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.OnDestroyListener.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Identifiable_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06014035 RID: 81973 RVA: 0x004E5198 File Offset: 0x004E3398
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 7977, RefRangeEnd = 7982, XrefRangeStart = 7977, XrefRangeEnd = 7982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable.OnDestroyListener.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06014036 RID: 81974 RVA: 0x000AC4CA File Offset: 0x000AA6CA
			public OnDestroyListener(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x06014037 RID: 81975 RVA: 0x000AC4D3 File Offset: 0x000AA6D3
			public static implicit operator Identifiable.OnDestroyListener(Action<Identifiable> A_0)
			{
				return DelegateSupport.ConvertDelegate<Identifiable.OnDestroyListener>(A_0);
			}

			// Token: 0x06014038 RID: 81976 RVA: 0x000AC4DB File Offset: 0x000AA6DB
			public static Identifiable.OnDestroyListener operator +(Identifiable.OnDestroyListener A_0, Identifiable.OnDestroyListener A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<Identifiable.OnDestroyListener>();
			}

			// Token: 0x06014039 RID: 81977 RVA: 0x000AC4E9 File Offset: 0x000AA6E9
			public static Identifiable.OnDestroyListener operator -(Identifiable.OnDestroyListener A_0, Identifiable.OnDestroyListener A_1)
			{
				Delegate result;
				Delegate @delegate = result = Delegate.Remove(A_0, A_1);
				if (@delegate != null)
				{
					result = @delegate.Cast<Identifiable.OnDestroyListener>();
				}
				return result;
			}

			// Token: 0x0400CECC RID: 52940
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400CECD RID: 52941
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_Identifiable_0;

			// Token: 0x0400CECE RID: 52942
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_Identifiable_AsyncCallback_Object_0;

			// Token: 0x0400CECF RID: 52943
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x02000F58 RID: 3928
		[ObfuscatedName("Identifiable+<SetPhysicsInitialized>d__11")]
		public sealed class _SetPhysicsInitialized_d__11 : Il2CppSystem.Object
		{
			// Token: 0x0601403A RID: 81978 RVA: 0x004E51DC File Offset: 0x004E33DC
			// Note: this type is marked as 'beforefieldinit'.
			static _SetPhysicsInitialized_d__11()
			{
				Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Identifiable>.NativeClassPtr, "<SetPhysicsInitialized>d__11");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr);
				Identifiable._SetPhysicsInitialized_d__11.NativeFieldInfoPtr___1__state = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr, "<>1__state");
				Identifiable._SetPhysicsInitialized_d__11.NativeFieldInfoPtr___2__current = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr, "<>2__current");
				Identifiable._SetPhysicsInitialized_d__11.NativeFieldInfoPtr___4__this = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr, "<>4__this");
				Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr, 100664903);
				Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr, 100664904);
				Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr, 100664905);
				Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr, 100664906);
				Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr, 100664907);
				Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr, 100664908);
			}

			// Token: 0x0601403B RID: 81979 RVA: 0x004E52BC File Offset: 0x004E34BC
			[CallerCount(42)]
			[CachedScanResults(RefRangeStart = 8867, RefRangeEnd = 8909, XrefRangeStart = 8867, XrefRangeEnd = 8909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _SetPhysicsInitialized_d__11(int <>1__state) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Identifiable._SetPhysicsInitialized_d__11>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref <>1__state;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601403C RID: 81980 RVA: 0x004E5304 File Offset: 0x004E3504
			[CallerCount(19222)]
			[CachedScanResults(RefRangeStart = 8909, RefRangeEnd = 28131, XrefRangeStart = 8909, XrefRangeEnd = 28131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0601403D RID: 81981 RVA: 0x004E5338 File Offset: 0x004E3538
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47356, XrefRangeEnd = 47361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700678D RID: 26509
			// (get) Token: 0x0601403E RID: 81982 RVA: 0x004E5374 File Offset: 0x004E3574
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x0601403F RID: 81983 RVA: 0x004E53B4 File Offset: 0x004E35B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 47361, XrefRangeEnd = 47366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700678E RID: 26510
			// (get) Token: 0x06014040 RID: 81984 RVA: 0x004E53E8 File Offset: 0x004E35E8
			public unsafe Il2CppSystem.Object Current
			{
				[CallerCount(20)]
				[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Identifiable._SetPhysicsInitialized_d__11.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06014041 RID: 81985 RVA: 0x000AC4FA File Offset: 0x000AA6FA
			public _SetPhysicsInitialized_d__11(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x1700678A RID: 26506
			// (get) Token: 0x06014042 RID: 81986 RVA: 0x004E5428 File Offset: 0x004E3628
			// (set) Token: 0x06014043 RID: 81987 RVA: 0x000AC503 File Offset: 0x000AA703
			public unsafe int __1__state
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable._SetPhysicsInitialized_d__11.NativeFieldInfoPtr___1__state);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable._SetPhysicsInitialized_d__11.NativeFieldInfoPtr___1__state)) = value;
				}
			}

			// Token: 0x1700678B RID: 26507
			// (get) Token: 0x06014044 RID: 81988 RVA: 0x004E5450 File Offset: 0x004E3650
			// (set) Token: 0x06014045 RID: 81989 RVA: 0x000AC51E File Offset: 0x000AA71E
			public unsafe Il2CppSystem.Object __2__current
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable._SetPhysicsInitialized_d__11.NativeFieldInfoPtr___2__current);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable._SetPhysicsInitialized_d__11.NativeFieldInfoPtr___2__current), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700678C RID: 26508
			// (get) Token: 0x06014046 RID: 81990 RVA: 0x004E5480 File Offset: 0x004E3680
			// (set) Token: 0x06014047 RID: 81991 RVA: 0x000AC53D File Offset: 0x000AA73D
			public unsafe Identifiable __4__this
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable._SetPhysicsInitialized_d__11.NativeFieldInfoPtr___4__this);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Identifiable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Identifiable._SetPhysicsInitialized_d__11.NativeFieldInfoPtr___4__this), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400CED0 RID: 52944
			private static readonly IntPtr NativeFieldInfoPtr___1__state;

			// Token: 0x0400CED1 RID: 52945
			private static readonly IntPtr NativeFieldInfoPtr___2__current;

			// Token: 0x0400CED2 RID: 52946
			private static readonly IntPtr NativeFieldInfoPtr___4__this;

			// Token: 0x0400CED3 RID: 52947
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400CED4 RID: 52948
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400CED5 RID: 52949
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400CED6 RID: 52950
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400CED7 RID: 52951
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400CED8 RID: 52952
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
