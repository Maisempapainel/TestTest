using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppMonomiPark.SlimeRancher.Options
{
	// Token: 0x02000B3D RID: 2877
	public class RuntimeOptionsItemList : Object
	{
		// Token: 0x0600EC31 RID: 60465 RVA: 0x003D8B6C File Offset: 0x003D6D6C
		// Note: this type is marked as 'beforefieldinit'.
		static RuntimeOptionsItemList()
		{
			Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "MonomiPark.SlimeRancher.Options", "RuntimeOptionsItemList");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr);
			RuntimeOptionsItemList.NativeFieldInfoPtr__profileOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, "_profileOptions");
			RuntimeOptionsItemList.NativeFieldInfoPtr__gameOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, "_gameOptions");
			RuntimeOptionsItemList.NativeMethodInfoPtr_get_ProfileBasedDefinitions_Public_get_IReadOnlyList_1_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692404);
			RuntimeOptionsItemList.NativeMethodInfoPtr_get_GameBasedDefinitions_Public_get_IReadOnlyList_1_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692405);
			RuntimeOptionsItemList.NativeMethodInfoPtr__ctor_Public_Void_IReadOnlyList_1_OptionsConfiguration_IReadOnlyList_1_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692406);
			RuntimeOptionsItemList.NativeMethodInfoPtr_PopulateFrom_Private_Void_IReadOnlyList_1_OptionsConfiguration_HashSet_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692407);
			RuntimeOptionsItemList.NativeMethodInfoPtr_PopulateFrom_Private_Void_IReadOnlyList_1_OptionsItemCategory_HashSet_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692408);
			RuntimeOptionsItemList.NativeMethodInfoPtr_PopulateFrom_Private_Void_IReadOnlyList_1_OptionsItemDefinition_HashSet_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692409);
			RuntimeOptionsItemList.NativeMethodInfoPtr_TryAddOption_Private_Void_OptionsItemDefinition_HashSet_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692410);
			RuntimeOptionsItemList.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_OptionsItemDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692411);
			RuntimeOptionsItemList.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692412);
			RuntimeOptionsItemList.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692413);
			RuntimeOptionsItemList.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_OptionsItemDefinition_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, 100692414);
		}

		// Token: 0x17004C08 RID: 19464
		// (get) Token: 0x0600EC32 RID: 60466 RVA: 0x003D8CA0 File Offset: 0x003D6EA0
		public unsafe IReadOnlyList<OptionsItemDefinition> ProfileBasedDefinitions
		{
			[CallerCount(60)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 60, XrefRangeStart = 0, XrefRangeEnd = 60, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr_get_ProfileBasedDefinitions_Public_get_IReadOnlyList_1_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<OptionsItemDefinition>>(intPtr3) : null;
			}
		}

		// Token: 0x17004C09 RID: 19465
		// (get) Token: 0x0600EC33 RID: 60467 RVA: 0x003D8CE0 File Offset: 0x003D6EE0
		public unsafe IReadOnlyList<OptionsItemDefinition> GameBasedDefinitions
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 60, RefRangeEnd = 80, XrefRangeStart = 60, XrefRangeEnd = 80, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr_get_GameBasedDefinitions_Public_get_IReadOnlyList_1_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IReadOnlyList<OptionsItemDefinition>>(intPtr3) : null;
			}
		}

		// Token: 0x0600EC34 RID: 60468 RVA: 0x003D8D20 File Offset: 0x003D6F20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305370, XrefRangeEnd = 305391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuntimeOptionsItemList(IReadOnlyList<OptionsConfiguration> configurations, IReadOnlyList<OptionsItemDefinition> options) : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr))
		{
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(configurations);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(options);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr__ctor_Public_Void_IReadOnlyList_1_OptionsConfiguration_IReadOnlyList_1_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC35 RID: 60469 RVA: 0x003D8D80 File Offset: 0x003D6F80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 305409, RefRangeEnd = 305412, XrefRangeStart = 305391, XrefRangeEnd = 305409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateFrom(IReadOnlyList<OptionsConfiguration> configurations, HashSet<string> visitedOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(configurations);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(visitedOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr_PopulateFrom_Private_Void_IReadOnlyList_1_OptionsConfiguration_HashSet_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC36 RID: 60470 RVA: 0x003D8DD4 File Offset: 0x003D6FD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 305430, RefRangeEnd = 305431, XrefRangeStart = 305412, XrefRangeEnd = 305430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateFrom(IReadOnlyList<OptionsItemCategory> categories, HashSet<string> visitedOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(categories);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(visitedOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr_PopulateFrom_Private_Void_IReadOnlyList_1_OptionsItemCategory_HashSet_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC37 RID: 60471 RVA: 0x003D8E28 File Offset: 0x003D7028
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 305449, RefRangeEnd = 305453, XrefRangeStart = 305431, XrefRangeEnd = 305449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PopulateFrom(IReadOnlyList<OptionsItemDefinition> options, HashSet<string> visitedOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(options);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(visitedOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr_PopulateFrom_Private_Void_IReadOnlyList_1_OptionsItemDefinition_HashSet_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC38 RID: 60472 RVA: 0x003D8E7C File Offset: 0x003D707C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 305502, RefRangeEnd = 305504, XrefRangeStart = 305453, XrefRangeEnd = 305502, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TryAddOption(OptionsItemDefinition option, HashSet<string> visitedOptions)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr))];
			*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(visitedOptions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr_TryAddOption_Private_Void_OptionsItemDefinition_HashSet_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600EC39 RID: 60473 RVA: 0x003D8ED0 File Offset: 0x003D70D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305504, XrefRangeEnd = 305511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<OptionsItemDefinition> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_OptionsItemDefinition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<OptionsItemDefinition>>(intPtr3) : null;
		}

		// Token: 0x0600EC3A RID: 60474 RVA: 0x003D8F10 File Offset: 0x003D7110
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x17004C0A RID: 19466
		// (get) Token: 0x0600EC3B RID: 60475 RVA: 0x003D8F50 File Offset: 0x003D7150
		public unsafe virtual int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305511, XrefRangeEnd = 305512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17004C0B RID: 19467
		public unsafe virtual OptionsItemDefinition this[int index]
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 305512, XrefRangeEnd = 305519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_OptionsItemDefinition_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<OptionsItemDefinition>(intPtr3) : null;
			}
		}

		// Token: 0x0600EC3D RID: 60477 RVA: 0x0007F087 File Offset: 0x0007D287
		public RuntimeOptionsItemList(IntPtr pointer) : base(pointer)
		{
		}

		// Token: 0x17004C06 RID: 19462
		// (get) Token: 0x0600EC3E RID: 60478 RVA: 0x003D8FD8 File Offset: 0x003D71D8
		// (set) Token: 0x0600EC3F RID: 60479 RVA: 0x0007F090 File Offset: 0x0007D290
		public unsafe List<OptionsItemDefinition> _profileOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeOptionsItemList.NativeFieldInfoPtr__profileOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<OptionsItemDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeOptionsItemList.NativeFieldInfoPtr__profileOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17004C07 RID: 19463
		// (get) Token: 0x0600EC40 RID: 60480 RVA: 0x003D9008 File Offset: 0x003D7208
		// (set) Token: 0x0600EC41 RID: 60481 RVA: 0x0007F0AF File Offset: 0x0007D2AF
		public unsafe List<OptionsItemDefinition> _gameOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeOptionsItemList.NativeFieldInfoPtr__gameOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<OptionsItemDefinition>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RuntimeOptionsItemList.NativeFieldInfoPtr__gameOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04009956 RID: 39254
		private static readonly IntPtr NativeFieldInfoPtr__profileOptions;

		// Token: 0x04009957 RID: 39255
		private static readonly IntPtr NativeFieldInfoPtr__gameOptions;

		// Token: 0x04009958 RID: 39256
		private static readonly IntPtr NativeMethodInfoPtr_get_ProfileBasedDefinitions_Public_get_IReadOnlyList_1_OptionsItemDefinition_0;

		// Token: 0x04009959 RID: 39257
		private static readonly IntPtr NativeMethodInfoPtr_get_GameBasedDefinitions_Public_get_IReadOnlyList_1_OptionsItemDefinition_0;

		// Token: 0x0400995A RID: 39258
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IReadOnlyList_1_OptionsConfiguration_IReadOnlyList_1_OptionsItemDefinition_0;

		// Token: 0x0400995B RID: 39259
		private static readonly IntPtr NativeMethodInfoPtr_PopulateFrom_Private_Void_IReadOnlyList_1_OptionsConfiguration_HashSet_1_String_0;

		// Token: 0x0400995C RID: 39260
		private static readonly IntPtr NativeMethodInfoPtr_PopulateFrom_Private_Void_IReadOnlyList_1_OptionsItemCategory_HashSet_1_String_0;

		// Token: 0x0400995D RID: 39261
		private static readonly IntPtr NativeMethodInfoPtr_PopulateFrom_Private_Void_IReadOnlyList_1_OptionsItemDefinition_HashSet_1_String_0;

		// Token: 0x0400995E RID: 39262
		private static readonly IntPtr NativeMethodInfoPtr_TryAddOption_Private_Void_OptionsItemDefinition_HashSet_1_String_0;

		// Token: 0x0400995F RID: 39263
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_OptionsItemDefinition_0;

		// Token: 0x04009960 RID: 39264
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x04009961 RID: 39265
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_Virtual_Final_New_get_Int32_0;

		// Token: 0x04009962 RID: 39266
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Public_Virtual_Final_New_get_OptionsItemDefinition_Int32_0;

		// Token: 0x02001724 RID: 5924
		[ObfuscatedName("MonomiPark.SlimeRancher.Options.RuntimeOptionsItemList+<>c")]
		[Serializable]
		public sealed class __c : Object
		{
			// Token: 0x06018FAD RID: 102317 RVA: 0x005D8FAC File Offset: 0x005D71AC
			// Note: this type is marked as 'beforefieldinit'.
			static __c()
			{
				Il2CppClassPointerStore<RuntimeOptionsItemList.__c>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RuntimeOptionsItemList>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RuntimeOptionsItemList.__c>.NativeClassPtr);
				RuntimeOptionsItemList.__c.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeOptionsItemList.__c>.NativeClassPtr, "<>9");
				RuntimeOptionsItemList.__c.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RuntimeOptionsItemList.__c>.NativeClassPtr, "<>9__10_0");
				RuntimeOptionsItemList.__c.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList.__c>.NativeClassPtr, 100692416);
				RuntimeOptionsItemList.__c.NativeMethodInfoPtr__TryAddOption_b__10_0_Internal_PresetOptionsItemDefinition_OtherOptionSetting_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RuntimeOptionsItemList.__c>.NativeClassPtr, 100692417);
			}

			// Token: 0x06018FAE RID: 102318 RVA: 0x005D9028 File Offset: 0x005D7228
			[CallerCount(3616)]
			[CachedScanResults(RefRangeStart = 3043, RefRangeEnd = 6659, XrefRangeStart = 3043, XrefRangeEnd = 6659, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c() : this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RuntimeOptionsItemList.__c>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.__c.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06018FAF RID: 102319 RVA: 0x005D9064 File Offset: 0x005D7264
			[CallerCount(0)]
			public unsafe PresetOptionsItemDefinition _TryAddOption_b__10_0(OptionGroupPresetOptionDefinition.OtherOptionSetting entry)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = stackalloc IntPtr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr))];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(entry);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RuntimeOptionsItemList.__c.NativeMethodInfoPtr__TryAddOption_b__10_0_Internal_PresetOptionsItemDefinition_OtherOptionSetting_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PresetOptionsItemDefinition>(intPtr3) : null;
			}

			// Token: 0x06018FB0 RID: 102320 RVA: 0x000D0F06 File Offset: 0x000CF106
			public __c(IntPtr pointer) : base(pointer)
			{
			}

			// Token: 0x17007FFA RID: 32762
			// (get) Token: 0x06018FB1 RID: 102321 RVA: 0x005D90B4 File Offset: 0x005D72B4
			// (set) Token: 0x06018FB2 RID: 102322 RVA: 0x000D0F0F File Offset: 0x000CF10F
			public unsafe static RuntimeOptionsItemList.__c __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RuntimeOptionsItemList.__c.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeOptionsItemList.__c>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RuntimeOptionsItemList.__c.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17007FFB RID: 32763
			// (get) Token: 0x06018FB3 RID: 102323 RVA: 0x005D90DC File Offset: 0x005D72DC
			// (set) Token: 0x06018FB4 RID: 102324 RVA: 0x000D0F21 File Offset: 0x000CF121
			public unsafe static Func<OptionGroupPresetOptionDefinition.OtherOptionSetting, PresetOptionsItemDefinition> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RuntimeOptionsItemList.__c.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<OptionGroupPresetOptionDefinition.OtherOptionSetting, PresetOptionsItemDefinition>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RuntimeOptionsItemList.__c.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04010278 RID: 66168
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04010279 RID: 66169
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0401027A RID: 66170
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0401027B RID: 66171
			private static readonly IntPtr NativeMethodInfoPtr__TryAddOption_b__10_0_Internal_PresetOptionsItemDefinition_OtherOptionSetting_0;
		}
	}
}
