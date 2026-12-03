using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using Unity.Profiling;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher
{
	// Token: 0x0200034C RID: 844
	public class ActorRegistry : MonoBehaviour
	{
		// Token: 0x060049CF RID: 18895 RVA: 0x001CD7F4 File Offset: 0x001CB9F4
		// Note: this type is marked as 'beforefieldinit'.
		static ActorRegistry()
		{
			Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher", "ActorRegistry");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr);
			ActorRegistry.NativeFieldInfoPtr_LOCAL_ARRAY_STARTING_SIZE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "LOCAL_ARRAY_STARTING_SIZE");
			ActorRegistry.NativeFieldInfoPtr_FIXED_UPDATE_TYPES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "FIXED_UPDATE_TYPES");
			ActorRegistry.NativeFieldInfoPtr_UPDATE_TYPES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "UPDATE_TYPES");
			ActorRegistry.NativeFieldInfoPtr_LATE_UPDATE_TYPES = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "LATE_UPDATE_TYPES");
			ActorRegistry.NativeFieldInfoPtr__fixedUpdateActors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "_fixedUpdateActors");
			ActorRegistry.NativeFieldInfoPtr__fixedUpdateActorsList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "_fixedUpdateActorsList");
			ActorRegistry.NativeFieldInfoPtr__updateActors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "_updateActors");
			ActorRegistry.NativeFieldInfoPtr__updateActorsList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "_updateActorsList");
			ActorRegistry.NativeFieldInfoPtr__lateUpdateActors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "_lateUpdateActors");
			ActorRegistry.NativeFieldInfoPtr__lateUpdateActorsList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "_lateUpdateActorsList");
			ActorRegistry.NativeFieldInfoPtr_UPDATE_BY_TYPE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "UPDATE_BY_TYPE");
			ActorRegistry.NativeFieldInfoPtr_FIXED_UPDATE_BY_TYPE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "FIXED_UPDATE_BY_TYPE");
			ActorRegistry.NativeFieldInfoPtr_LATE_UPDATE_BY_TYPE = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "LATE_UPDATE_BY_TYPE");
			ActorRegistry.NativeFieldInfoPtr__fixedUpdateLocalActorsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "_fixedUpdateLocalActorsData");
			ActorRegistry.NativeFieldInfoPtr__updateLocalActorsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "_updateLocalActorsData");
			ActorRegistry.NativeFieldInfoPtr__lateUpdateLocalActorsData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, "_lateUpdateLocalActorsData");
			ActorRegistry.NativeMethodInfoPtr_ClearStaticTypeRegistration_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673695);
			ActorRegistry.NativeMethodInfoPtr_Register_Public_Void_RegisteredActorBehaviour_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673696);
			ActorRegistry.NativeMethodInfoPtr_Deregister_Public_Void_RegisteredActorBehaviour_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673697);
			ActorRegistry.NativeMethodInfoPtr_RegisterFixedUpdateType_Public_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673698);
			ActorRegistry.NativeMethodInfoPtr_FixedUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673699);
			ActorRegistry.NativeMethodInfoPtr_RegisterUpdateType_Public_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673700);
			ActorRegistry.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673701);
			ActorRegistry.NativeMethodInfoPtr_RegisterLateUpdateType_Public_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673702);
			ActorRegistry.NativeMethodInfoPtr_LateUpdate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673703);
			ActorRegistry.NativeMethodInfoPtr_LogException_Private_Static_Void_String_Exception_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673704);
			ActorRegistry.NativeMethodInfoPtr_LogException_Private_Static_Void_String_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673705);
			ActorRegistry.NativeMethodInfoPtr_CopyListToArrayForIteration_Private_Static_Int32_ExposedArrayList_1_T_byref_Il2CppArrayBase_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673706);
			ActorRegistry.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr, 100673707);
		}

		// Token: 0x060049D0 RID: 18896 RVA: 0x001CDA68 File Offset: 0x001CBC68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 121001, XrefRangeEnd = 121011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearStaticTypeRegistration()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_ClearStaticTypeRegistration_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049D1 RID: 18897 RVA: 0x001CDA90 File Offset: 0x001CBC90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 121038, RefRangeEnd = 121039, XrefRangeStart = 121011, XrefRangeEnd = 121038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Register(RegisteredActorBehaviour actor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_Register_Public_Void_RegisteredActorBehaviour_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049D2 RID: 18898 RVA: 0x001CDAD4 File Offset: 0x001CBCD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 121066, RefRangeEnd = 121068, XrefRangeStart = 121039, XrefRangeEnd = 121066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Deregister(RegisteredActorBehaviour actor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(actor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_Deregister_Public_Void_RegisteredActorBehaviour_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049D3 RID: 18899 RVA: 0x001CDB18 File Offset: 0x001CBD18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 121078, RefRangeEnd = 121079, XrefRangeStart = 121068, XrefRangeEnd = 121078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterFixedUpdateType(Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_RegisterFixedUpdateType_Public_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049D4 RID: 18900 RVA: 0x001CDB5C File Offset: 0x001CBD5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 121079, XrefRangeEnd = 121124, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FixedUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_FixedUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049D5 RID: 18901 RVA: 0x001CDB90 File Offset: 0x001CBD90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 121134, RefRangeEnd = 121135, XrefRangeStart = 121124, XrefRangeEnd = 121134, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterUpdateType(Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_RegisterUpdateType_Public_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049D6 RID: 18902 RVA: 0x001CDBD4 File Offset: 0x001CBDD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 121135, XrefRangeEnd = 121180, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049D7 RID: 18903 RVA: 0x001CDC08 File Offset: 0x001CBE08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 121190, RefRangeEnd = 121191, XrefRangeStart = 121180, XrefRangeEnd = 121190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterLateUpdateType(Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_RegisterLateUpdateType_Public_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049D8 RID: 18904 RVA: 0x001CDC4C File Offset: 0x001CBE4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 121191, XrefRangeEnd = 121236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_LateUpdate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049D9 RID: 18905 RVA: 0x001CDC80 File Offset: 0x001CBE80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 121250, RefRangeEnd = 121253, XrefRangeStart = 121236, XrefRangeEnd = 121250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogException(string methodName, Exception ex, UnityEngine.Object actor)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ex);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(actor);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_LogException_Private_Static_Void_String_Exception_Object_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049DA RID: 18906 RVA: 0x001CDCDC File Offset: 0x001CBEDC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 121264, RefRangeEnd = 121267, XrefRangeStart = 121253, XrefRangeEnd = 121264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogException(string methodName, Exception ex)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ex);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr_LogException_Private_Static_Void_String_Exception_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049DB RID: 18907 RVA: 0x001CDD24 File Offset: 0x001CBF24
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 121270, RefRangeEnd = 121273, XrefRangeStart = 121267, XrefRangeEnd = 121270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int CopyListToArrayForIteration<T>(ExposedArrayList<T> list, ref Il2CppArrayBase<T> array)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(array);
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.MethodInfoStoreGeneric_CopyListToArrayForIteration_Private_Static_Int32_ExposedArrayList_1_T_byref_Il2CppArrayBase_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			array = ((intPtr4 == 0) ? null : new Il2CppArrayBase<T>(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060049DC RID: 18908 RVA: 0x001CDD90 File Offset: 0x001CBF90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 121273, XrefRangeEnd = 121328, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ActorRegistry() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ActorRegistry.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060049DD RID: 18909 RVA: 0x00027647 File Offset: 0x00025847
		public ActorRegistry(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17001782 RID: 6018
		// (get) Token: 0x060049DE RID: 18910 RVA: 0x001CDDCC File Offset: 0x001CBFCC
		// (set) Token: 0x060049DF RID: 18911 RVA: 0x00027650 File Offset: 0x00025850
		public unsafe static int LOCAL_ARRAY_STARTING_SIZE
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(ActorRegistry.NativeFieldInfoPtr_LOCAL_ARRAY_STARTING_SIZE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorRegistry.NativeFieldInfoPtr_LOCAL_ARRAY_STARTING_SIZE, (void*)(&value));
			}
		}

		// Token: 0x17001783 RID: 6019
		// (get) Token: 0x060049E0 RID: 18912 RVA: 0x001CDDE8 File Offset: 0x001CBFE8
		// (set) Token: 0x060049E1 RID: 18913 RVA: 0x0002765E File Offset: 0x0002585E
		public unsafe static List<Action> FIXED_UPDATE_TYPES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ActorRegistry.NativeFieldInfoPtr_FIXED_UPDATE_TYPES, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Action>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorRegistry.NativeFieldInfoPtr_FIXED_UPDATE_TYPES, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001784 RID: 6020
		// (get) Token: 0x060049E2 RID: 18914 RVA: 0x001CDE10 File Offset: 0x001CC010
		// (set) Token: 0x060049E3 RID: 18915 RVA: 0x00027670 File Offset: 0x00025870
		public unsafe static List<Action> UPDATE_TYPES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ActorRegistry.NativeFieldInfoPtr_UPDATE_TYPES, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Action>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorRegistry.NativeFieldInfoPtr_UPDATE_TYPES, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001785 RID: 6021
		// (get) Token: 0x060049E4 RID: 18916 RVA: 0x001CDE38 File Offset: 0x001CC038
		// (set) Token: 0x060049E5 RID: 18917 RVA: 0x00027682 File Offset: 0x00025882
		public unsafe static List<Action> LATE_UPDATE_TYPES
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ActorRegistry.NativeFieldInfoPtr_LATE_UPDATE_TYPES, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<Action>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorRegistry.NativeFieldInfoPtr_LATE_UPDATE_TYPES, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001786 RID: 6022
		// (get) Token: 0x060049E6 RID: 18918 RVA: 0x001CDE60 File Offset: 0x001CC060
		// (set) Token: 0x060049E7 RID: 18919 RVA: 0x00027694 File Offset: 0x00025894
		public unsafe HashSet<RegistryFixedUpdateable> _fixedUpdateActors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__fixedUpdateActors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<RegistryFixedUpdateable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__fixedUpdateActors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001787 RID: 6023
		// (get) Token: 0x060049E8 RID: 18920 RVA: 0x001CDE90 File Offset: 0x001CC090
		// (set) Token: 0x060049E9 RID: 18921 RVA: 0x000276B3 File Offset: 0x000258B3
		public unsafe ExposedArrayList<RegistryFixedUpdateable> _fixedUpdateActorsList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__fixedUpdateActorsList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedArrayList<RegistryFixedUpdateable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__fixedUpdateActorsList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001788 RID: 6024
		// (get) Token: 0x060049EA RID: 18922 RVA: 0x001CDEC0 File Offset: 0x001CC0C0
		// (set) Token: 0x060049EB RID: 18923 RVA: 0x000276D2 File Offset: 0x000258D2
		public unsafe HashSet<RegistryUpdateable> _updateActors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__updateActors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<RegistryUpdateable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__updateActors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001789 RID: 6025
		// (get) Token: 0x060049EC RID: 18924 RVA: 0x001CDEF0 File Offset: 0x001CC0F0
		// (set) Token: 0x060049ED RID: 18925 RVA: 0x000276F1 File Offset: 0x000258F1
		public unsafe ExposedArrayList<RegistryUpdateable> _updateActorsList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__updateActorsList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedArrayList<RegistryUpdateable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__updateActorsList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700178A RID: 6026
		// (get) Token: 0x060049EE RID: 18926 RVA: 0x001CDF20 File Offset: 0x001CC120
		// (set) Token: 0x060049EF RID: 18927 RVA: 0x00027710 File Offset: 0x00025910
		public unsafe HashSet<RegistryLateUpdateable> _lateUpdateActors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__lateUpdateActors);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<RegistryLateUpdateable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__lateUpdateActors), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700178B RID: 6027
		// (get) Token: 0x060049F0 RID: 18928 RVA: 0x001CDF50 File Offset: 0x001CC150
		// (set) Token: 0x060049F1 RID: 18929 RVA: 0x0002772F File Offset: 0x0002592F
		public unsafe ExposedArrayList<RegistryLateUpdateable> _lateUpdateActorsList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__lateUpdateActorsList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedArrayList<RegistryLateUpdateable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__lateUpdateActorsList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x060049F2 RID: 18930 RVA: 0x001CDF80 File Offset: 0x001CC180
		// (set) Token: 0x060049F3 RID: 18931 RVA: 0x0002774E File Offset: 0x0002594E
		public unsafe static ProfilerMarker UPDATE_BY_TYPE
		{
			get
			{
				ProfilerMarker result;
				IL2CPP.il2cpp_field_static_get_value(ActorRegistry.NativeFieldInfoPtr_UPDATE_BY_TYPE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorRegistry.NativeFieldInfoPtr_UPDATE_BY_TYPE, (void*)(&value));
			}
		}

		// Token: 0x1700178D RID: 6029
		// (get) Token: 0x060049F4 RID: 18932 RVA: 0x001CDF9C File Offset: 0x001CC19C
		// (set) Token: 0x060049F5 RID: 18933 RVA: 0x0002775C File Offset: 0x0002595C
		public unsafe static ProfilerMarker FIXED_UPDATE_BY_TYPE
		{
			get
			{
				ProfilerMarker result;
				IL2CPP.il2cpp_field_static_get_value(ActorRegistry.NativeFieldInfoPtr_FIXED_UPDATE_BY_TYPE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorRegistry.NativeFieldInfoPtr_FIXED_UPDATE_BY_TYPE, (void*)(&value));
			}
		}

		// Token: 0x1700178E RID: 6030
		// (get) Token: 0x060049F6 RID: 18934 RVA: 0x001CDFB8 File Offset: 0x001CC1B8
		// (set) Token: 0x060049F7 RID: 18935 RVA: 0x0002776A File Offset: 0x0002596A
		public unsafe static ProfilerMarker LATE_UPDATE_BY_TYPE
		{
			get
			{
				ProfilerMarker result;
				IL2CPP.il2cpp_field_static_get_value(ActorRegistry.NativeFieldInfoPtr_LATE_UPDATE_BY_TYPE, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ActorRegistry.NativeFieldInfoPtr_LATE_UPDATE_BY_TYPE, (void*)(&value));
			}
		}

		// Token: 0x1700178F RID: 6031
		// (get) Token: 0x060049F8 RID: 18936 RVA: 0x001CDFD4 File Offset: 0x001CC1D4
		// (set) Token: 0x060049F9 RID: 18937 RVA: 0x00027778 File Offset: 0x00025978
		public unsafe Il2CppReferenceArray<RegistryFixedUpdateable> _fixedUpdateLocalActorsData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__fixedUpdateLocalActorsData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RegistryFixedUpdateable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__fixedUpdateLocalActorsData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001790 RID: 6032
		// (get) Token: 0x060049FA RID: 18938 RVA: 0x001CE004 File Offset: 0x001CC204
		// (set) Token: 0x060049FB RID: 18939 RVA: 0x00027797 File Offset: 0x00025997
		public unsafe Il2CppReferenceArray<RegistryUpdateable> _updateLocalActorsData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__updateLocalActorsData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RegistryUpdateable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__updateLocalActorsData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001791 RID: 6033
		// (get) Token: 0x060049FC RID: 18940 RVA: 0x001CE034 File Offset: 0x001CC234
		// (set) Token: 0x060049FD RID: 18941 RVA: 0x000277B6 File Offset: 0x000259B6
		public unsafe Il2CppReferenceArray<RegistryLateUpdateable> _lateUpdateLocalActorsData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__lateUpdateLocalActorsData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<RegistryLateUpdateable>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ActorRegistry.NativeFieldInfoPtr__lateUpdateLocalActorsData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400315A RID: 12634
		private static readonly IntPtr NativeFieldInfoPtr_LOCAL_ARRAY_STARTING_SIZE;

		// Token: 0x0400315B RID: 12635
		private static readonly IntPtr NativeFieldInfoPtr_FIXED_UPDATE_TYPES;

		// Token: 0x0400315C RID: 12636
		private static readonly IntPtr NativeFieldInfoPtr_UPDATE_TYPES;

		// Token: 0x0400315D RID: 12637
		private static readonly IntPtr NativeFieldInfoPtr_LATE_UPDATE_TYPES;

		// Token: 0x0400315E RID: 12638
		private static readonly IntPtr NativeFieldInfoPtr__fixedUpdateActors;

		// Token: 0x0400315F RID: 12639
		private static readonly IntPtr NativeFieldInfoPtr__fixedUpdateActorsList;

		// Token: 0x04003160 RID: 12640
		private static readonly IntPtr NativeFieldInfoPtr__updateActors;

		// Token: 0x04003161 RID: 12641
		private static readonly IntPtr NativeFieldInfoPtr__updateActorsList;

		// Token: 0x04003162 RID: 12642
		private static readonly IntPtr NativeFieldInfoPtr__lateUpdateActors;

		// Token: 0x04003163 RID: 12643
		private static readonly IntPtr NativeFieldInfoPtr__lateUpdateActorsList;

		// Token: 0x04003164 RID: 12644
		private static readonly IntPtr NativeFieldInfoPtr_UPDATE_BY_TYPE;

		// Token: 0x04003165 RID: 12645
		private static readonly IntPtr NativeFieldInfoPtr_FIXED_UPDATE_BY_TYPE;

		// Token: 0x04003166 RID: 12646
		private static readonly IntPtr NativeFieldInfoPtr_LATE_UPDATE_BY_TYPE;

		// Token: 0x04003167 RID: 12647
		private static readonly IntPtr NativeFieldInfoPtr__fixedUpdateLocalActorsData;

		// Token: 0x04003168 RID: 12648
		private static readonly IntPtr NativeFieldInfoPtr__updateLocalActorsData;

		// Token: 0x04003169 RID: 12649
		private static readonly IntPtr NativeFieldInfoPtr__lateUpdateLocalActorsData;

		// Token: 0x0400316A RID: 12650
		private static readonly IntPtr NativeMethodInfoPtr_ClearStaticTypeRegistration_Private_Static_Void_0;

		// Token: 0x0400316B RID: 12651
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Void_RegisteredActorBehaviour_0;

		// Token: 0x0400316C RID: 12652
		private static readonly IntPtr NativeMethodInfoPtr_Deregister_Public_Void_RegisteredActorBehaviour_0;

		// Token: 0x0400316D RID: 12653
		private static readonly IntPtr NativeMethodInfoPtr_RegisterFixedUpdateType_Public_Void_Action_0;

		// Token: 0x0400316E RID: 12654
		private static readonly IntPtr NativeMethodInfoPtr_FixedUpdate_Public_Void_0;

		// Token: 0x0400316F RID: 12655
		private static readonly IntPtr NativeMethodInfoPtr_RegisterUpdateType_Public_Void_Action_0;

		// Token: 0x04003170 RID: 12656
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x04003171 RID: 12657
		private static readonly IntPtr NativeMethodInfoPtr_RegisterLateUpdateType_Public_Void_Action_0;

		// Token: 0x04003172 RID: 12658
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Public_Void_0;

		// Token: 0x04003173 RID: 12659
		private static readonly IntPtr NativeMethodInfoPtr_LogException_Private_Static_Void_String_Exception_Object_0;

		// Token: 0x04003174 RID: 12660
		private static readonly IntPtr NativeMethodInfoPtr_LogException_Private_Static_Void_String_Exception_0;

		// Token: 0x04003175 RID: 12661
		private static readonly IntPtr NativeMethodInfoPtr_CopyListToArrayForIteration_Private_Static_Int32_ExposedArrayList_1_T_byref_Il2CppArrayBase_1_T_0;

		// Token: 0x04003176 RID: 12662
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020012FB RID: 4859
		private sealed class MethodInfoStoreGeneric_CopyListToArrayForIteration_Private_Static_Int32_ExposedArrayList_1_T_byref_Il2CppArrayBase_1_T_0<T>
		{
			// Token: 0x0400E61B RID: 58907
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ActorRegistry.NativeMethodInfoPtr_CopyListToArrayForIteration_Private_Static_Int32_ExposedArrayList_1_T_byref_Il2CppArrayBase_1_T_0, Il2CppClassPointerStore<ActorRegistry>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}
	}
}
