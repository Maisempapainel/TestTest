using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000C11 RID: 3089
	public class QuantumDroneAnimator : MonoBehaviour
	{
		// Token: 0x0600FC2B RID: 64555 RVA: 0x0040C250 File Offset: 0x0040A450
		// Note: this type is marked as 'beforefieldinit'.
		static QuantumDroneAnimator()
		{
			Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "QuantumDroneAnimator");
			QuantumDroneAnimator.NativeFieldInfoPtr__flourishMetadata = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "_flourishMetadata");
			QuantumDroneAnimator.NativeFieldInfoPtr__idleFlourishesQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "_idleFlourishesQueue");
			QuantumDroneAnimator.NativeFieldInfoPtr__movementFlourishesQueue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "_movementFlourishesQueue");
			QuantumDroneAnimator.NativeFieldInfoPtr__floatParametersDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "_floatParametersDict");
			QuantumDroneAnimator.NativeFieldInfoPtr__booleanParametersDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "_booleanParametersDict");
			QuantumDroneAnimator.NativeFieldInfoPtr__triggerParametersDict = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "_triggerParametersDict");
			QuantumDroneAnimator.NativeFieldInfoPtr__currentStateHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "_currentStateHash");
			QuantumDroneAnimator.NativeFieldInfoPtr__animator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "_animator");
			QuantumDroneAnimator.NativeMethodInfoPtr_ResetStaticStateBetweenRuns_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694249);
			QuantumDroneAnimator.NativeMethodInfoPtr_SetupParameterDictionary_Private_Static_Void_Dictionary_2_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694251);
			QuantumDroneAnimator.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694252);
			QuantumDroneAnimator.NativeMethodInfoPtr_SetAnimationParameter_Public_Void_FloatParameter_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694253);
			QuantumDroneAnimator.NativeMethodInfoPtr_SetAnimationParameter_Public_Void_BooleanParameter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694254);
			QuantumDroneAnimator.NativeMethodInfoPtr_SetAnimationParameter_Public_Void_TriggerParameter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694255);
			QuantumDroneAnimator.NativeMethodInfoPtr_GetCurrentStateHash_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694256);
			QuantumDroneAnimator.NativeMethodInfoPtr_PlayIdleFlourish_Public_Boolean_EnergyMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694257);
			QuantumDroneAnimator.NativeMethodInfoPtr_PlayMovementFlourish_Public_Boolean_EnergyMode_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694258);
			QuantumDroneAnimator.NativeMethodInfoPtr_PlayFlourish_Private_Boolean_FlourishType_EnergyMode_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694259);
			QuantumDroneAnimator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, 100694260);
		}

		// Token: 0x0600FC2C RID: 64556 RVA: 0x0040C3F4 File Offset: 0x0040A5F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320012, XrefRangeEnd = 320019, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ResetStaticStateBetweenRuns()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.NativeMethodInfoPtr_ResetStaticStateBetweenRuns_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC2D RID: 64557 RVA: 0x0040C41C File Offset: 0x0040A61C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320019, XrefRangeEnd = 320051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetupParameterDictionary<T>(Dictionary<T, int> dictionary)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(dictionary);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.MethodInfoStoreGeneric_SetupParameterDictionary_Private_Static_Void_Dictionary_2_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC2E RID: 64558 RVA: 0x0040C454 File Offset: 0x0040A654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320051, XrefRangeEnd = 320058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC2F RID: 64559 RVA: 0x0040C488 File Offset: 0x0040A688
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 320080, RefRangeEnd = 320085, XrefRangeStart = 320058, XrefRangeEnd = 320080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAnimationParameter(QuantumDroneAnimator.FloatParameter param, float newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref param;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.NativeMethodInfoPtr_SetAnimationParameter_Public_Void_FloatParameter_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC30 RID: 64560 RVA: 0x0040C4D4 File Offset: 0x0040A6D4
		[CallerCount(102)]
		[CachedScanResults(RefRangeStart = 320107, RefRangeEnd = 320209, XrefRangeStart = 320085, XrefRangeEnd = 320107, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAnimationParameter(QuantumDroneAnimator.BooleanParameter param, bool newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref param;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.NativeMethodInfoPtr_SetAnimationParameter_Public_Void_BooleanParameter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC31 RID: 64561 RVA: 0x0040C520 File Offset: 0x0040A720
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 320231, RefRangeEnd = 320233, XrefRangeStart = 320209, XrefRangeEnd = 320231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAnimationParameter(QuantumDroneAnimator.TriggerParameter param)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref param;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.NativeMethodInfoPtr_SetAnimationParameter_Public_Void_TriggerParameter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC32 RID: 64562 RVA: 0x0040C560 File Offset: 0x0040A760
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 320239, RefRangeEnd = 320253, XrefRangeStart = 320233, XrefRangeEnd = 320239, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetCurrentStateHash()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.NativeMethodInfoPtr_GetCurrentStateHash_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC33 RID: 64563 RVA: 0x0040C59C File Offset: 0x0040A79C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320253, XrefRangeEnd = 320254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PlayIdleFlourish(EnergyMode energyMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref energyMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.NativeMethodInfoPtr_PlayIdleFlourish_Public_Boolean_EnergyMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC34 RID: 64564 RVA: 0x0040C5E8 File Offset: 0x0040A7E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320254, XrefRangeEnd = 320255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PlayMovementFlourish(EnergyMode energyMode, float distanceSquared)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref energyMode;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distanceSquared;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.NativeMethodInfoPtr_PlayMovementFlourish_Public_Boolean_EnergyMode_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC35 RID: 64565 RVA: 0x0040C640 File Offset: 0x0040A840
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 320410, RefRangeEnd = 320414, XrefRangeStart = 320255, XrefRangeEnd = 320410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool PlayFlourish(QuantumDroneAnimator.FlourishType flourishType, EnergyMode energyMode, float distanceSquared = 0f)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = ref flourishType;
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref energyMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref distanceSquared;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.NativeMethodInfoPtr_PlayFlourish_Private_Boolean_FlourishType_EnergyMode_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FC36 RID: 64566 RVA: 0x0040C6A8 File Offset: 0x0040A8A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320414, XrefRangeEnd = 320427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe QuantumDroneAnimator() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FC37 RID: 64567 RVA: 0x0008776B File Offset: 0x0008596B
		public QuantumDroneAnimator(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005163 RID: 20835
		// (get) Token: 0x0600FC38 RID: 64568 RVA: 0x0040C6E4 File Offset: 0x0040A8E4
		// (set) Token: 0x0600FC39 RID: 64569 RVA: 0x00087774 File Offset: 0x00085974
		public unsafe QuantumDroneFlourishMetadata _flourishMetadata
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.NativeFieldInfoPtr__flourishMetadata);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneFlourishMetadata>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.NativeFieldInfoPtr__flourishMetadata), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005164 RID: 20836
		// (get) Token: 0x0600FC3A RID: 64570 RVA: 0x0040C714 File Offset: 0x0040A914
		// (set) Token: 0x0600FC3B RID: 64571 RVA: 0x00087793 File Offset: 0x00085993
		public unsafe Queue<QuantumDroneAnimator.Flourish> _idleFlourishesQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.NativeFieldInfoPtr__idleFlourishesQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<QuantumDroneAnimator.Flourish>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.NativeFieldInfoPtr__idleFlourishesQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005165 RID: 20837
		// (get) Token: 0x0600FC3C RID: 64572 RVA: 0x0040C744 File Offset: 0x0040A944
		// (set) Token: 0x0600FC3D RID: 64573 RVA: 0x000877B2 File Offset: 0x000859B2
		public unsafe Queue<QuantumDroneAnimator.Flourish> _movementFlourishesQueue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.NativeFieldInfoPtr__movementFlourishesQueue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Queue<QuantumDroneAnimator.Flourish>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.NativeFieldInfoPtr__movementFlourishesQueue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005166 RID: 20838
		// (get) Token: 0x0600FC3E RID: 64574 RVA: 0x0040C774 File Offset: 0x0040A974
		// (set) Token: 0x0600FC3F RID: 64575 RVA: 0x000877D1 File Offset: 0x000859D1
		public unsafe static Dictionary<QuantumDroneAnimator.FloatParameter, int> _floatParametersDict
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(QuantumDroneAnimator.NativeFieldInfoPtr__floatParametersDict, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<QuantumDroneAnimator.FloatParameter, int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(QuantumDroneAnimator.NativeFieldInfoPtr__floatParametersDict, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005167 RID: 20839
		// (get) Token: 0x0600FC40 RID: 64576 RVA: 0x0040C79C File Offset: 0x0040A99C
		// (set) Token: 0x0600FC41 RID: 64577 RVA: 0x000877E3 File Offset: 0x000859E3
		public unsafe static Dictionary<QuantumDroneAnimator.BooleanParameter, int> _booleanParametersDict
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(QuantumDroneAnimator.NativeFieldInfoPtr__booleanParametersDict, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<QuantumDroneAnimator.BooleanParameter, int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(QuantumDroneAnimator.NativeFieldInfoPtr__booleanParametersDict, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005168 RID: 20840
		// (get) Token: 0x0600FC42 RID: 64578 RVA: 0x0040C7C4 File Offset: 0x0040A9C4
		// (set) Token: 0x0600FC43 RID: 64579 RVA: 0x000877F5 File Offset: 0x000859F5
		public unsafe static Dictionary<QuantumDroneAnimator.TriggerParameter, int> _triggerParametersDict
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(QuantumDroneAnimator.NativeFieldInfoPtr__triggerParametersDict, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<QuantumDroneAnimator.TriggerParameter, int>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(QuantumDroneAnimator.NativeFieldInfoPtr__triggerParametersDict, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005169 RID: 20841
		// (get) Token: 0x0600FC44 RID: 64580 RVA: 0x0040C7EC File Offset: 0x0040A9EC
		// (set) Token: 0x0600FC45 RID: 64581 RVA: 0x00087807 File Offset: 0x00085A07
		public unsafe static int _currentStateHash
		{
			get
			{
				int result;
				IL2CPP.il2cpp_field_static_get_value(QuantumDroneAnimator.NativeFieldInfoPtr__currentStateHash, (void*)(&result));
				return result;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(QuantumDroneAnimator.NativeFieldInfoPtr__currentStateHash, (void*)(&value));
			}
		}

		// Token: 0x1700516A RID: 20842
		// (get) Token: 0x0600FC46 RID: 64582 RVA: 0x0040C808 File Offset: 0x0040AA08
		// (set) Token: 0x0600FC47 RID: 64583 RVA: 0x00087815 File Offset: 0x00085A15
		public unsafe Animator _animator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.NativeFieldInfoPtr__animator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Animator>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.NativeFieldInfoPtr__animator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A3BC RID: 41916
		private static readonly IntPtr NativeFieldInfoPtr__flourishMetadata;

		// Token: 0x0400A3BD RID: 41917
		private static readonly IntPtr NativeFieldInfoPtr__idleFlourishesQueue;

		// Token: 0x0400A3BE RID: 41918
		private static readonly IntPtr NativeFieldInfoPtr__movementFlourishesQueue;

		// Token: 0x0400A3BF RID: 41919
		private static readonly IntPtr NativeFieldInfoPtr__floatParametersDict;

		// Token: 0x0400A3C0 RID: 41920
		private static readonly IntPtr NativeFieldInfoPtr__booleanParametersDict;

		// Token: 0x0400A3C1 RID: 41921
		private static readonly IntPtr NativeFieldInfoPtr__triggerParametersDict;

		// Token: 0x0400A3C2 RID: 41922
		private static readonly IntPtr NativeFieldInfoPtr__currentStateHash;

		// Token: 0x0400A3C3 RID: 41923
		private static readonly IntPtr NativeFieldInfoPtr__animator;

		// Token: 0x0400A3C4 RID: 41924
		private static readonly IntPtr NativeMethodInfoPtr_ResetStaticStateBetweenRuns_Private_Static_Void_0;

		// Token: 0x0400A3C5 RID: 41925
		private static readonly IntPtr NativeMethodInfoPtr_SetupParameterDictionary_Private_Static_Void_Dictionary_2_T_Int32_0;

		// Token: 0x0400A3C6 RID: 41926
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400A3C7 RID: 41927
		private static readonly IntPtr NativeMethodInfoPtr_SetAnimationParameter_Public_Void_FloatParameter_Single_0;

		// Token: 0x0400A3C8 RID: 41928
		private static readonly IntPtr NativeMethodInfoPtr_SetAnimationParameter_Public_Void_BooleanParameter_Boolean_0;

		// Token: 0x0400A3C9 RID: 41929
		private static readonly IntPtr NativeMethodInfoPtr_SetAnimationParameter_Public_Void_TriggerParameter_0;

		// Token: 0x0400A3CA RID: 41930
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentStateHash_Public_Int32_0;

		// Token: 0x0400A3CB RID: 41931
		private static readonly IntPtr NativeMethodInfoPtr_PlayIdleFlourish_Public_Boolean_EnergyMode_0;

		// Token: 0x0400A3CC RID: 41932
		private static readonly IntPtr NativeMethodInfoPtr_PlayMovementFlourish_Public_Boolean_EnergyMode_Single_0;

		// Token: 0x0400A3CD RID: 41933
		private static readonly IntPtr NativeMethodInfoPtr_PlayFlourish_Private_Boolean_FlourishType_EnergyMode_Single_0;

		// Token: 0x0400A3CE RID: 41934
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200179B RID: 6043
		[Serializable]
		public class Flourish : Il2CppSystem.Object
		{
			// Token: 0x06019416 RID: 103446 RVA: 0x005E56CC File Offset: 0x005E38CC
			// Note: this type is marked as 'beforefieldinit'.
			static Flourish()
			{
				Il2CppClassPointerStore<QuantumDroneAnimator.Flourish>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "Flourish");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneAnimator.Flourish>.NativeClassPtr);
				QuantumDroneAnimator.Flourish.NativeFieldInfoPtr_FlourishTrigger = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator.Flourish>.NativeClassPtr, "FlourishTrigger");
				QuantumDroneAnimator.Flourish.NativeFieldInfoPtr_ChanceWeighting = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator.Flourish>.NativeClassPtr, "ChanceWeighting");
				QuantumDroneAnimator.Flourish.NativeFieldInfoPtr_EnergyLevelFilter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator.Flourish>.NativeClassPtr, "EnergyLevelFilter");
				QuantumDroneAnimator.Flourish.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator.Flourish>.NativeClassPtr, 100694261);
				QuantumDroneAnimator.Flourish.NativeMethodInfoPtr__ctor_Public_Void_TriggerParameter_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator.Flourish>.NativeClassPtr, 100694262);
			}

			// Token: 0x06019417 RID: 103447 RVA: 0x005E575C File Offset: 0x005E395C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320002, XrefRangeEnd = 320003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Flourish() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAnimator.Flourish>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.Flourish.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019418 RID: 103448 RVA: 0x005E5798 File Offset: 0x005E3998
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 320004, RefRangeEnd = 320011, XrefRangeStart = 320003, XrefRangeEnd = 320004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Flourish(QuantumDroneAnimator.TriggerParameter triggerParameter, int chanceWeighting) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAnimator.Flourish>.NativeClassPtr))
			{
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref triggerParameter;
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref chanceWeighting;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.Flourish.NativeMethodInfoPtr__ctor_Public_Void_TriggerParameter_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019419 RID: 103449 RVA: 0x000D32F4 File Offset: 0x000D14F4
			public Flourish(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008121 RID: 33057
			// (get) Token: 0x0601941A RID: 103450 RVA: 0x005E57F0 File Offset: 0x005E39F0
			// (set) Token: 0x0601941B RID: 103451 RVA: 0x000D32FD File Offset: 0x000D14FD
			public unsafe QuantumDroneAnimator.TriggerParameter FlourishTrigger
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.Flourish.NativeFieldInfoPtr_FlourishTrigger);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.Flourish.NativeFieldInfoPtr_FlourishTrigger)) = value;
				}
			}

			// Token: 0x17008122 RID: 33058
			// (get) Token: 0x0601941C RID: 103452 RVA: 0x005E5818 File Offset: 0x005E3A18
			// (set) Token: 0x0601941D RID: 103453 RVA: 0x000D3318 File Offset: 0x000D1518
			public unsafe int ChanceWeighting
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.Flourish.NativeFieldInfoPtr_ChanceWeighting);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.Flourish.NativeFieldInfoPtr_ChanceWeighting)) = value;
				}
			}

			// Token: 0x17008123 RID: 33059
			// (get) Token: 0x0601941E RID: 103454 RVA: 0x005E5840 File Offset: 0x005E3A40
			// (set) Token: 0x0601941F RID: 103455 RVA: 0x000D3333 File Offset: 0x000D1533
			public unsafe QuantumDroneAnimator.Flourish.EnergyLevel EnergyLevelFilter
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.Flourish.NativeFieldInfoPtr_EnergyLevelFilter);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.Flourish.NativeFieldInfoPtr_EnergyLevelFilter)) = value;
				}
			}

			// Token: 0x04010500 RID: 66816
			private static readonly IntPtr NativeFieldInfoPtr_FlourishTrigger;

			// Token: 0x04010501 RID: 66817
			private static readonly IntPtr NativeFieldInfoPtr_ChanceWeighting;

			// Token: 0x04010502 RID: 66818
			private static readonly IntPtr NativeFieldInfoPtr_EnergyLevelFilter;

			// Token: 0x04010503 RID: 66819
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010504 RID: 66820
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TriggerParameter_Int32_0;

			// Token: 0x020019C9 RID: 6601
			[OriginalName("Assembly-CSharp.dll", "", "EnergyLevel")]
			public enum EnergyLevel
			{
				// Token: 0x0401117C RID: 70012
				ALL,
				// Token: 0x0401117D RID: 70013
				LOW,
				// Token: 0x0401117E RID: 70014
				NORMAL,
				// Token: 0x0401117F RID: 70015
				OVERCHARGED
			}
		}

		// Token: 0x0200179C RID: 6044
		[Serializable]
		public class MovementFlourish : QuantumDroneAnimator.Flourish
		{
			// Token: 0x06019420 RID: 103456 RVA: 0x005E5868 File Offset: 0x005E3A68
			// Note: this type is marked as 'beforefieldinit'.
			static MovementFlourish()
			{
				Il2CppClassPointerStore<QuantumDroneAnimator.MovementFlourish>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "MovementFlourish");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneAnimator.MovementFlourish>.NativeClassPtr);
				QuantumDroneAnimator.MovementFlourish.NativeFieldInfoPtr_MinDistanceSquared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator.MovementFlourish>.NativeClassPtr, "MinDistanceSquared");
				QuantumDroneAnimator.MovementFlourish.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator.MovementFlourish>.NativeClassPtr, 100694263);
			}

			// Token: 0x06019421 RID: 103457 RVA: 0x005E58BC File Offset: 0x005E3ABC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 320011, XrefRangeEnd = 320012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MovementFlourish() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAnimator.MovementFlourish>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.MovementFlourish.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019422 RID: 103458 RVA: 0x000D334E File Offset: 0x000D154E
			public MovementFlourish(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008124 RID: 33060
			// (get) Token: 0x06019423 RID: 103459 RVA: 0x005E58F8 File Offset: 0x005E3AF8
			// (set) Token: 0x06019424 RID: 103460 RVA: 0x000D3357 File Offset: 0x000D1557
			public unsafe float MinDistanceSquared
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.MovementFlourish.NativeFieldInfoPtr_MinDistanceSquared);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(QuantumDroneAnimator.MovementFlourish.NativeFieldInfoPtr_MinDistanceSquared)) = value;
				}
			}

			// Token: 0x04010505 RID: 66821
			private static readonly IntPtr NativeFieldInfoPtr_MinDistanceSquared;

			// Token: 0x04010506 RID: 66822
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200179D RID: 6045
		[OriginalName("Assembly-CSharp.dll", "", "FloatParameter")]
		public enum FloatParameter
		{
			// Token: 0x04010508 RID: 66824
			ENERGY_STATE_BLEND,
			// Token: 0x04010509 RID: 66825
			STATION_ANIM_OFFSET
		}

		// Token: 0x0200179E RID: 6046
		[OriginalName("Assembly-CSharp.dll", "", "BooleanParameter")]
		public enum BooleanParameter
		{
			// Token: 0x0401050B RID: 66827
			NO_PROGRAM,
			// Token: 0x0401050C RID: 66828
			NO_AVAILABLE_WORK,
			// Token: 0x0401050D RID: 66829
			MOVING,
			// Token: 0x0401050E RID: 66830
			TELEPORT,
			// Token: 0x0401050F RID: 66831
			GATHER,
			// Token: 0x04010510 RID: 66832
			BAD_PROGRAM,
			// Token: 0x04010511 RID: 66833
			SCAN,
			// Token: 0x04010512 RID: 66834
			UPLOAD,
			// Token: 0x04010513 RID: 66835
			DEPOSIT,
			// Token: 0x04010514 RID: 66836
			DRONE_AT_STATION,
			// Token: 0x04010515 RID: 66837
			ZERO_ENERGY,
			// Token: 0x04010516 RID: 66838
			DUMPING_CARGO,
			// Token: 0x04010517 RID: 66839
			RANCH_GATHER_DYNAMIC,
			// Token: 0x04010518 RID: 66840
			DRONE_AT_STATION_IDLE,
			// Token: 0x04010519 RID: 66841
			IS_RANCHER
		}

		// Token: 0x0200179F RID: 6047
		[OriginalName("Assembly-CSharp.dll", "", "TriggerParameter")]
		public enum TriggerParameter
		{
			// Token: 0x0401051B RID: 66843
			MOVING_BARREL_ROLL,
			// Token: 0x0401051C RID: 66844
			MOVING_VERTICAL_FLIP,
			// Token: 0x0401051D RID: 66845
			MOVING_SOMERSAULT,
			// Token: 0x0401051E RID: 66846
			IDLE_BACKFLIP,
			// Token: 0x0401051F RID: 66847
			IDLE_SPIN,
			// Token: 0x04010520 RID: 66848
			IDLE_CELEBRATE,
			// Token: 0x04010521 RID: 66849
			IDLE_GRUMP,
			// Token: 0x04010522 RID: 66850
			SPAWN
		}

		// Token: 0x020017A0 RID: 6048
		[OriginalName("Assembly-CSharp.dll", "", "FlourishType")]
		public enum FlourishType
		{
			// Token: 0x04010524 RID: 66852
			IDLE,
			// Token: 0x04010525 RID: 66853
			MOVEMENT
		}

		// Token: 0x020017A1 RID: 6049
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.QuantumDroneAnimator+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06019425 RID: 103461 RVA: 0x005E5920 File Offset: 0x005E3B20
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<QuantumDroneAnimator.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<QuantumDroneAnimator.__c>.NativeClassPtr);
				QuantumDroneAnimator.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator.__c>.NativeClassPtr, "<>9");
				QuantumDroneAnimator.__c.NativeFieldInfoPtr___9__24_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<QuantumDroneAnimator.__c>.NativeClassPtr, "<>9__24_0");
				QuantumDroneAnimator.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator.__c>.NativeClassPtr, 100694265);
				QuantumDroneAnimator.__c.NativeMethodInfoPtr__PlayFlourish_b__24_0_Internal_Double_Flourish_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<QuantumDroneAnimator.__c>.NativeClassPtr, 100694266);
			}

			// Token: 0x06019426 RID: 103462 RVA: 0x005E599C File Offset: 0x005E3B9C
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<QuantumDroneAnimator.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019427 RID: 103463 RVA: 0x005E59D8 File Offset: 0x005E3BD8
			[CallerCount(0)]
			public unsafe double _PlayFlourish_b__24_0(QuantumDroneAnimator.Flourish flourish)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(flourish);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(QuantumDroneAnimator.__c.NativeMethodInfoPtr__PlayFlourish_b__24_0_Internal_Double_Flourish_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019428 RID: 103464 RVA: 0x000D3372 File Offset: 0x000D1572
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17008125 RID: 33061
			// (get) Token: 0x06019429 RID: 103465 RVA: 0x005E5A28 File Offset: 0x005E3C28
			// (set) Token: 0x0601942A RID: 103466 RVA: 0x000D337B File Offset: 0x000D157B
			public unsafe static QuantumDroneAnimator.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(QuantumDroneAnimator.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<QuantumDroneAnimator.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(QuantumDroneAnimator.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17008126 RID: 33062
			// (get) Token: 0x0601942B RID: 103467 RVA: 0x005E5A50 File Offset: 0x005E3C50
			// (set) Token: 0x0601942C RID: 103468 RVA: 0x000D338D File Offset: 0x000D158D
			public unsafe static Func<QuantumDroneAnimator.Flourish, double> __9__24_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(QuantumDroneAnimator.__c.NativeFieldInfoPtr___9__24_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<QuantumDroneAnimator.Flourish, double>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(QuantumDroneAnimator.__c.NativeFieldInfoPtr___9__24_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010526 RID: 66854
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010527 RID: 66855
			private static readonly IntPtr NativeFieldInfoPtr___9__24_0;

			// Token: 0x04010528 RID: 66856
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010529 RID: 66857
			private static readonly IntPtr NativeMethodInfoPtr__PlayFlourish_b__24_0_Internal_Double_Flourish_0;
		}

		// Token: 0x020017A2 RID: 6050
		private sealed class MethodInfoStoreGeneric_SetupParameterDictionary_Private_Static_Void_Dictionary_2_T_Int32_0<T>
		{
			// Token: 0x0401052A RID: 66858
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(QuantumDroneAnimator.NativeMethodInfoPtr_SetupParameterDictionary_Private_Static_Void_Dictionary_2_T_Int32_0, Il2CppClassPointerStore<QuantumDroneAnimator>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr))
			}))));
		}
	}
}
