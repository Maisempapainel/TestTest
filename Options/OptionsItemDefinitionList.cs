using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppMonomiPark.SlimeRancher.Validation;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B3A RID: 2874
	public class OptionsItemDefinitionList : ScriptableObject
	{
		// Token: 0x0600EBFF RID: 60415 RVA: 0x003D800C File Offset: 0x003D620C
		// Note: this type is marked as 'beforefieldinit'.
		static OptionsItemDefinitionList()
		{
			Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "OptionsItemDefinitionList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr);
			OptionsItemDefinitionList.NativeFieldInfoPtr__identifier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr, "_identifier");
			OptionsItemDefinitionList.NativeFieldInfoPtr__fromConfigurations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr, "_fromConfigurations");
			OptionsItemDefinitionList.NativeFieldInfoPtr__additionalOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr, "_additionalOptions");
			OptionsItemDefinitionList.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr, 100692371);
			OptionsItemDefinitionList.NativeMethodInfoPtr_GetRuntime_Public_RuntimeOptionsItemList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr, 100692372);
			OptionsItemDefinitionList.NativeMethodInfoPtr_MakeRuntimeImpl_Public_Static_RuntimeOptionsItemList_OptionsItemDefinitionList_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr, 100692373);
			OptionsItemDefinitionList.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Validation_IValidatable_Validate_Private_Virtual_Final_New_Void_IValidatableIssueReporter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr, 100692374);
			OptionsItemDefinitionList.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr, 100692375);
		}

		// Token: 0x17004BFC RID: 19452
		// (get) Token: 0x0600EC00 RID: 60416 RVA: 0x003D80DC File Offset: 0x003D62DC
		public unsafe virtual string ReferenceId
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinitionList.NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600EC01 RID: 60417 RVA: 0x003D8114 File Offset: 0x003D6314
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 305042, RefRangeEnd = 305044, XrefRangeStart = 305041, XrefRangeEnd = 305042, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeOptionsItemList GetRuntime()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinitionList.NativeMethodInfoPtr_GetRuntime_Public_RuntimeOptionsItemList_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeOptionsItemList>(intPtr3) : null;
		}

		// Token: 0x0600EC02 RID: 60418 RVA: 0x003D8154 File Offset: 0x003D6354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305044, XrefRangeEnd = 305068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuntimeOptionsItemList MakeRuntimeImpl(OptionsItemDefinitionList list)
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(list);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinitionList.NativeMethodInfoPtr_MakeRuntimeImpl_Public_Static_RuntimeOptionsItemList_OptionsItemDefinitionList_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuntimeOptionsItemList>(intPtr3) : null;
		}

		// Token: 0x0600EC03 RID: 60419 RVA: 0x003D8198 File Offset: 0x003D6398
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305068, XrefRangeEnd = 305169, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MonomiPark_SlimeRancher_Validation_IValidatable_Validate(IValidatableIssueReporter issues)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(issues);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinitionList.NativeMethodInfoPtr_MonomiPark_SlimeRancher_Validation_IValidatable_Validate_Private_Virtual_Final_New_Void_IValidatableIssueReporter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC04 RID: 60420 RVA: 0x003D81DC File Offset: 0x003D63DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305169, XrefRangeEnd = 305186, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OptionsItemDefinitionList() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinitionList.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC05 RID: 60421 RVA: 0x0007EF42 File Offset: 0x0007D142
		public OptionsItemDefinitionList(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004BF9 RID: 19449
		// (get) Token: 0x0600EC06 RID: 60422 RVA: 0x003D8218 File Offset: 0x003D6418
		// (set) Token: 0x0600EC07 RID: 60423 RVA: 0x0007EF4B File Offset: 0x0007D14B
		public unsafe string _identifier
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinitionList.NativeFieldInfoPtr__identifier);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinitionList.NativeFieldInfoPtr__identifier), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17004BFA RID: 19450
		// (get) Token: 0x0600EC08 RID: 60424 RVA: 0x003D8240 File Offset: 0x003D6440
		// (set) Token: 0x0600EC09 RID: 60425 RVA: 0x0007EF6A File Offset: 0x0007D16A
		public unsafe List<OptionsConfiguration> _fromConfigurations
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinitionList.NativeFieldInfoPtr__fromConfigurations);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<OptionsConfiguration>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinitionList.NativeFieldInfoPtr__fromConfigurations), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004BFB RID: 19451
		// (get) Token: 0x0600EC0A RID: 60426 RVA: 0x003D8270 File Offset: 0x003D6470
		// (set) Token: 0x0600EC0B RID: 60427 RVA: 0x0007EF89 File Offset: 0x0007D189
		public unsafe List<OptionsItemDefinition> _additionalOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinitionList.NativeFieldInfoPtr__additionalOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<OptionsItemDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(OptionsItemDefinitionList.NativeFieldInfoPtr__additionalOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009934 RID: 39220
		private static readonly IntPtr NativeFieldInfoPtr__identifier;

		// Token: 0x04009935 RID: 39221
		private static readonly IntPtr NativeFieldInfoPtr__fromConfigurations;

		// Token: 0x04009936 RID: 39222
		private static readonly IntPtr NativeFieldInfoPtr__additionalOptions;

		// Token: 0x04009937 RID: 39223
		private static readonly IntPtr NativeMethodInfoPtr_get_ReferenceId_Public_Virtual_Final_New_get_String_0;

		// Token: 0x04009938 RID: 39224
		private static readonly IntPtr NativeMethodInfoPtr_GetRuntime_Public_RuntimeOptionsItemList_0;

		// Token: 0x04009939 RID: 39225
		private static readonly IntPtr NativeMethodInfoPtr_MakeRuntimeImpl_Public_Static_RuntimeOptionsItemList_OptionsItemDefinitionList_0;

		// Token: 0x0400993A RID: 39226
		private static readonly IntPtr NativeMethodInfoPtr_MonomiPark_SlimeRancher_Validation_IValidatable_Validate_Private_Virtual_Final_New_Void_IValidatableIssueReporter_0;

		// Token: 0x0400993B RID: 39227
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02001720 RID: 5920
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.OptionsItemDefinitionList+<>c")]
		[Serializable]
		public sealed class __c : Il2CppSystem.Object
		{
			// Token: 0x06018F92 RID: 102290 RVA: 0x005D8AFC File Offset: 0x005D6CFC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<OptionsItemDefinitionList.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<OptionsItemDefinitionList>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OptionsItemDefinitionList.__c>.NativeClassPtr);
				OptionsItemDefinitionList.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinitionList.__c>.NativeClassPtr, "<>9");
				OptionsItemDefinitionList.__c.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinitionList.__c>.NativeClassPtr, "<>9__7_0");
				OptionsItemDefinitionList.__c.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OptionsItemDefinitionList.__c>.NativeClassPtr, "<>9__7_1");
				OptionsItemDefinitionList.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinitionList.__c>.NativeClassPtr, 100692377);
				OptionsItemDefinitionList.__c.NativeMethodInfoPtr__MonomiPark_SlimeRancher_Validation_IValidatable_Validate_b__7_0_Internal_IEnumerable_1_OptionsItemCategory_OptionsConfiguration_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinitionList.__c>.NativeClassPtr, 100692378);
				OptionsItemDefinitionList.__c.NativeMethodInfoPtr__MonomiPark_SlimeRancher_Validation_IValidatable_Validate_b__7_1_Internal_IEnumerable_1_OptionsItemDefinition_OptionsItemCategory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OptionsItemDefinitionList.__c>.NativeClassPtr, 100692379);
			}

			// Token: 0x06018F93 RID: 102291 RVA: 0x005D8BA0 File Offset: 0x005D6DA0
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OptionsItemDefinitionList.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinitionList.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018F94 RID: 102292 RVA: 0x005D8BDC File Offset: 0x005D6DDC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<OptionsItemCategory> _MonomiPark_SlimeRancher_Validation_IValidatable_Validate_b__7_0(OptionsConfiguration config)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(config);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinitionList.__c.NativeMethodInfoPtr__MonomiPark_SlimeRancher_Validation_IValidatable_Validate_b__7_0_Internal_IEnumerable_1_OptionsItemCategory_OptionsConfiguration_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<OptionsItemCategory>>(intPtr3) : null;
			}

			// Token: 0x06018F95 RID: 102293 RVA: 0x005D8C2C File Offset: 0x005D6E2C
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 38737, RefRangeEnd = 38739, XrefRangeStart = 38737, XrefRangeEnd = 38739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerable<OptionsItemDefinition> _MonomiPark_SlimeRancher_Validation_IValidatable_Validate_b__7_1(OptionsItemCategory category)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(category);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OptionsItemDefinitionList.__c.NativeMethodInfoPtr__MonomiPark_SlimeRancher_Validation_IValidatable_Validate_b__7_1_Internal_IEnumerable_1_OptionsItemDefinition_OptionsItemCategory_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<OptionsItemDefinition>>(intPtr3) : null;
			}

			// Token: 0x06018F96 RID: 102294 RVA: 0x000D0E64 File Offset: 0x000CF064
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FF4 RID: 32756
			// (get) Token: 0x06018F97 RID: 102295 RVA: 0x005D8C7C File Offset: 0x005D6E7C
			// (set) Token: 0x06018F98 RID: 102296 RVA: 0x000D0E6D File Offset: 0x000CF06D
			public unsafe static OptionsItemDefinitionList.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsItemDefinitionList.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<OptionsItemDefinitionList.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsItemDefinitionList.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FF5 RID: 32757
			// (get) Token: 0x06018F99 RID: 102297 RVA: 0x005D8CA4 File Offset: 0x005D6EA4
			// (set) Token: 0x06018F9A RID: 102298 RVA: 0x000D0E7F File Offset: 0x000CF07F
			public unsafe static Func<OptionsConfiguration, IEnumerable<OptionsItemCategory>> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsItemDefinitionList.__c.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsConfiguration, IEnumerable<OptionsItemCategory>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsItemDefinitionList.__c.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FF6 RID: 32758
			// (get) Token: 0x06018F9B RID: 102299 RVA: 0x005D8CCC File Offset: 0x005D6ECC
			// (set) Token: 0x06018F9C RID: 102300 RVA: 0x000D0E91 File Offset: 0x000CF091
			public unsafe static Func<OptionsItemCategory, IEnumerable<OptionsItemDefinition>> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(OptionsItemDefinitionList.__c.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionsItemCategory, IEnumerable<OptionsItemDefinition>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(OptionsItemDefinitionList.__c.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010267 RID: 66151
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010268 RID: 66152
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x04010269 RID: 66153
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x0401026A RID: 66154
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401026B RID: 66155
			private static readonly IntPtr NativeMethodInfoPtr__MonomiPark_SlimeRancher_Validation_IValidatable_Validate_b__7_0_Internal_IEnumerable_1_OptionsItemCategory_OptionsConfiguration_0;

			// Token: 0x0401026C RID: 66156
			private static readonly IntPtr NativeMethodInfoPtr__MonomiPark_SlimeRancher_Validation_IValidatable_Validate_b__7_1_Internal_IEnumerable_1_OptionsItemDefinition_OptionsItemCategory_0;
		}
	}
}
