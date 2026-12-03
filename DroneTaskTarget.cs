using System;
using Il2Cpp;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMonomiPark.SlimeRancher.Drone
{
	// Token: 0x02000BFD RID: 3069
	public class DroneTaskTarget : Object
	{
		// Token: 0x0600FA06 RID: 64006 RVA: 0x00404E40 File Offset: 0x00403040
		// Note: this type is marked as 'beforefieldinit'.
		static DroneTaskTarget()
		{
			Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Drone", "DroneTaskTarget");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr);
			DroneTaskTarget.NativeFieldInfoPtr__targetIdent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, "_targetIdent");
			DroneTaskTarget.NativeFieldInfoPtr__targetIdentGroup = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, "_targetIdentGroup");
			DroneTaskTarget.NativeFieldInfoPtr_TargetType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, "TargetType");
			DroneTaskTarget.NativeFieldInfoPtr__Predicate_k__BackingField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, "<Predicate>k__BackingField");
			DroneTaskTarget.NativeMethodInfoPtr_get_TargetIdent_Public_get_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, 100693973);
			DroneTaskTarget.NativeMethodInfoPtr_get_Predicate_Public_get_Predicate_1_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, 100693974);
			DroneTaskTarget.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskConfig_DroneTaskTargetType_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, 100693975);
			DroneTaskTarget.NativeMethodInfoPtr_IsCompatible_Public_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, 100693976);
			DroneTaskTarget.NativeMethodInfoPtr_IsCompatible_Public_Boolean_IdentifiableTypeGroup_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, 100693977);
			DroneTaskTarget.NativeMethodInfoPtr___ctor_b__8_1_Private_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, 100693978);
			DroneTaskTarget.NativeMethodInfoPtr___ctor_b__8_2_Private_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, 100693979);
		}

		// Token: 0x17005095 RID: 20629
		// (get) Token: 0x0600FA07 RID: 64007 RVA: 0x00404F4C File Offset: 0x0040314C
		public unsafe IdentifiableType TargetIdent
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskTarget.NativeMethodInfoPtr_get_TargetIdent_Public_get_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr3) : null;
			}
		}

		// Token: 0x17005096 RID: 20630
		// (get) Token: 0x0600FA08 RID: 64008 RVA: 0x00404F8C File Offset: 0x0040318C
		public unsafe Predicate<IdentifiableType> Predicate
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 35450, RefRangeEnd = 35457, XrefRangeStart = 35450, XrefRangeEnd = 35457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskTarget.NativeMethodInfoPtr_get_Predicate_Public_get_Predicate_1_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr3) : null;
			}
		}

		// Token: 0x0600FA09 RID: 64009 RVA: 0x00404FCC File Offset: 0x004031CC
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 317905, RefRangeEnd = 317923, XrefRangeStart = 317866, XrefRangeEnd = 317905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DroneTaskTarget(DroneTaskConfig taskConfig, DroneTaskTargetType targetType, IdentifiableType targetIdent = null) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(taskConfig);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref targetType;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetIdent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskTarget.NativeMethodInfoPtr__ctor_Public_Void_DroneTaskConfig_DroneTaskTargetType_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600FA0A RID: 64010 RVA: 0x00405038 File Offset: 0x00403238
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 317925, RefRangeEnd = 317930, XrefRangeStart = 317923, XrefRangeEnd = 317925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCompatible(IdentifiableType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskTarget.NativeMethodInfoPtr_IsCompatible_Public_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FA0B RID: 64011 RVA: 0x00405088 File Offset: 0x00403288
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 317936, RefRangeEnd = 317949, XrefRangeStart = 317930, XrefRangeEnd = 317936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCompatible(IdentifiableTypeGroup typeGroup)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(typeGroup);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskTarget.NativeMethodInfoPtr_IsCompatible_Public_Boolean_IdentifiableTypeGroup_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FA0C RID: 64012 RVA: 0x004050D8 File Offset: 0x004032D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 317949, XrefRangeEnd = 317953, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool __ctor_b__8_1(IdentifiableType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskTarget.NativeMethodInfoPtr___ctor_b__8_1_Private_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FA0D RID: 64013 RVA: 0x00405128 File Offset: 0x00403328
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool __ctor_b__8_2(IdentifiableType type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskTarget.NativeMethodInfoPtr___ctor_b__8_2_Private_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600FA0E RID: 64014 RVA: 0x000865BA File Offset: 0x000847BA
		public DroneTaskTarget(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17005091 RID: 20625
		// (get) Token: 0x0600FA0F RID: 64015 RVA: 0x00405178 File Offset: 0x00403378
		// (set) Token: 0x0600FA10 RID: 64016 RVA: 0x000865C3 File Offset: 0x000847C3
		public unsafe IdentifiableType _targetIdent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskTarget.NativeFieldInfoPtr__targetIdent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskTarget.NativeFieldInfoPtr__targetIdent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005092 RID: 20626
		// (get) Token: 0x0600FA11 RID: 64017 RVA: 0x004051A8 File Offset: 0x004033A8
		// (set) Token: 0x0600FA12 RID: 64018 RVA: 0x000865E2 File Offset: 0x000847E2
		public unsafe IdentifiableTypeGroup _targetIdentGroup
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskTarget.NativeFieldInfoPtr__targetIdentGroup);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IdentifiableTypeGroup>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskTarget.NativeFieldInfoPtr__targetIdentGroup), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17005093 RID: 20627
		// (get) Token: 0x0600FA13 RID: 64019 RVA: 0x004051D8 File Offset: 0x004033D8
		// (set) Token: 0x0600FA14 RID: 64020 RVA: 0x00086601 File Offset: 0x00084801
		public unsafe DroneTaskTargetType TargetType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskTarget.NativeFieldInfoPtr_TargetType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskTarget.NativeFieldInfoPtr_TargetType)) = value;
			}
		}

		// Token: 0x17005094 RID: 20628
		// (get) Token: 0x0600FA15 RID: 64021 RVA: 0x00405200 File Offset: 0x00403400
		// (set) Token: 0x0600FA16 RID: 64022 RVA: 0x0008661C File Offset: 0x0008481C
		public unsafe Predicate<IdentifiableType> _Predicate_k__BackingField
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskTarget.NativeFieldInfoPtr__Predicate_k__BackingField);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DroneTaskTarget.NativeFieldInfoPtr__Predicate_k__BackingField), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400A256 RID: 41558
		private static readonly IntPtr NativeFieldInfoPtr__targetIdent;

		// Token: 0x0400A257 RID: 41559
		private static readonly IntPtr NativeFieldInfoPtr__targetIdentGroup;

		// Token: 0x0400A258 RID: 41560
		private static readonly IntPtr NativeFieldInfoPtr_TargetType;

		// Token: 0x0400A259 RID: 41561
		private static readonly IntPtr NativeFieldInfoPtr__Predicate_k__BackingField;

		// Token: 0x0400A25A RID: 41562
		private static readonly IntPtr NativeMethodInfoPtr_get_TargetIdent_Public_get_IdentifiableType_0;

		// Token: 0x0400A25B RID: 41563
		private static readonly IntPtr NativeMethodInfoPtr_get_Predicate_Public_get_Predicate_1_IdentifiableType_0;

		// Token: 0x0400A25C RID: 41564
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_DroneTaskConfig_DroneTaskTargetType_IdentifiableType_0;

		// Token: 0x0400A25D RID: 41565
		private static readonly IntPtr NativeMethodInfoPtr_IsCompatible_Public_Boolean_IdentifiableType_0;

		// Token: 0x0400A25E RID: 41566
		private static readonly IntPtr NativeMethodInfoPtr_IsCompatible_Public_Boolean_IdentifiableTypeGroup_0;

		// Token: 0x0400A25F RID: 41567
		private static readonly IntPtr NativeMethodInfoPtr___ctor_b__8_1_Private_Boolean_IdentifiableType_0;

		// Token: 0x0400A260 RID: 41568
		private static readonly IntPtr NativeMethodInfoPtr___ctor_b__8_2_Private_Boolean_IdentifiableType_0;

		// Token: 0x02001788 RID: 6024
		[ObfuscatedName("MonomiPark.SlimeRancher.Drone.DroneTaskTarget+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06019343 RID: 103235 RVA: 0x005E3184 File Offset: 0x005E1384
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<DroneTaskTarget.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DroneTaskTarget>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DroneTaskTarget.__c>.NativeClassPtr);
				DroneTaskTarget.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskTarget.__c>.NativeClassPtr, "<>9");
				DroneTaskTarget.__c.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DroneTaskTarget.__c>.NativeClassPtr, "<>9__8_0");
				DroneTaskTarget.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskTarget.__c>.NativeClassPtr, 100693981);
				DroneTaskTarget.__c.NativeMethodInfoPtr___ctor_b__8_0_Internal_Boolean_IdentifiableType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DroneTaskTarget.__c>.NativeClassPtr, 100693982);
			}

			// Token: 0x06019344 RID: 103236 RVA: 0x005E3200 File Offset: 0x005E1400
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DroneTaskTarget.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskTarget.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06019345 RID: 103237 RVA: 0x005E323C File Offset: 0x005E143C
			[CallerCount(228)]
			[CachedScanResults(RefRangeStart = 39905, RefRangeEnd = 40133, XrefRangeStart = 39905, XrefRangeEnd = 40133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__8_0(IdentifiableType _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DroneTaskTarget.__c.NativeMethodInfoPtr___ctor_b__8_0_Internal_Boolean_IdentifiableType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06019346 RID: 103238 RVA: 0x000D2C4B File Offset: 0x000D0E4B
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x170080EE RID: 33006
			// (get) Token: 0x06019347 RID: 103239 RVA: 0x005E328C File Offset: 0x005E148C
			// (set) Token: 0x06019348 RID: 103240 RVA: 0x000D2C54 File Offset: 0x000D0E54
			public unsafe static DroneTaskTarget.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneTaskTarget.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DroneTaskTarget.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneTaskTarget.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170080EF RID: 33007
			// (get) Token: 0x06019349 RID: 103241 RVA: 0x005E32B4 File Offset: 0x005E14B4
			// (set) Token: 0x0601934A RID: 103242 RVA: 0x000D2C66 File Offset: 0x000D0E66
			public unsafe static Predicate<IdentifiableType> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DroneTaskTarget.__c.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Predicate<IdentifiableType>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DroneTaskTarget.__c.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010486 RID: 66694
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010487 RID: 66695
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x04010488 RID: 66696
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04010489 RID: 66697
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__8_0_Internal_Boolean_IdentifiableType_0;
		}
	}
}
